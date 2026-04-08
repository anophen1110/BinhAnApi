using Consul;
using DocumentFormat.OpenXml.Presentation;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using EA.NetDevPack.Utilities;
using FluentValidation.Results;
using MassTransit.Internals.GraphValidation;
using MediatR;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using System.Diagnostics.Contracts;
using System.Net;
using System.Xml.Linq;

namespace EA.Application.PO.Commands
{
    internal class PurchaseContractCommandHandler : CommandHandler,
        IRequestHandler<PurchaseContractAddCommand, ValidationResult>,
        IRequestHandler<PurchaseContractDeleteCommand, ValidationResult>,
        IRequestHandler<PurchaseContractEditCommand, ValidationResult>,
        IRequestHandler<PurchaseContractProcessCommand, ValidationResult>,
        IRequestHandler<LiquidationContractCommand, ValidationResult>,
        IRequestHandler<PurchaseContractEditAPartCommand, ValidationResult>,
        IRequestHandler<PurchaseContractUploadFileCommand, ValidationResult>
    {
        private readonly IPurchaseContractRepository _repository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IOrderMappingContractRepository _orderMappingContractRepository;
        private readonly ISyntaxCodeRepository _syntaxCodeRepository;
        private readonly IContextUser _context;
        private readonly IPOContextProcedures _contextProcedures;

        public PurchaseContractCommandHandler(
            IPurchaseContractRepository purchaseContractRepository,
            IPurchaseProductRepository purchaseOrderDetailRepository,
            IContextUser contextUser,
            IPurchaseOrderRepository purchaseOrderRepository,
            IOrderMappingContractRepository orderMappingContractRepository,
            ISyntaxCodeRepository syntaxCodeRepository,
            IPOContextProcedures contextProcedures)
        {
            _repository = purchaseContractRepository;
            _purchaseProductRepository = purchaseOrderDetailRepository;
            _context = contextUser;
            _purchaseOrderRepository = purchaseOrderRepository;
            _orderMappingContractRepository = orderMappingContractRepository;
            _syntaxCodeRepository = syntaxCodeRepository;
            _contextProcedures = contextProcedures;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(PurchaseContractEditAPartCommand request, CancellationToken cancellationToken)
        {
            var actionBy = _context.GetUserId();
            var actionDate = DateTime.Now;
            var actionName = _context.UserClaims.FullName;
            var item = await _repository.GetById(request.Id);
            item.ContractTermId = request.ContractTermId;
            item.ContractTermName = request.ContractTermName;
            item.ContractTermContent= request.ContractTermContent;
            item.UpdatedBy = actionBy;
            item.UpdatedDate = actionDate;
            item.UpdatedByName= actionName;

            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(LiquidationContractCommand request, CancellationToken cancellationToken)
        {
            var actionBy = _context.GetUserId();
            var actionDate = DateTime.Now;
            var actionName = _context.UserClaims.FullName;
            var item = await _repository.GetById(request.Id);
            item.ValueLiquidation = request.ValueLiquidation;
            item.LiquidationDate = request.LiquidationDate;
            item.LiquidationReason= request.LiquidationReason;
            item.Status =2;
            item.UpdatedBy = actionBy;
            item.UpdatedDate = actionDate;
            item.UpdatedByName= actionName;

            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(PurchaseContractProcessCommand request, CancellationToken cancellationToken)
        {
            var actionBy = _context.GetUserId();
            var actionDate = DateTime.Now;
            var actionName = _context.UserClaims.FullName;
            var item = await _repository.GetById(request.Id);
            item.Status = request.Status;
            item.ApproveComment = request.ApproveComment;
            item.ApproveBy= actionBy;
            item.ApproveByName= actionName;
            item.ApproveDate= actionDate;

            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PurchaseContractAddCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var organizationId = await _syntaxCodeRepository.GetOrganization();
                var userId = _context.GetUserId();
                var fullName = _context.UserClaims.FullName;
                var currentDate = DateTime.Now;

                // Validate hợp đồng trước khi thêm
                if (!request.IsValidPurchaseContract(_repository))
                    return request.ValidationResult;

                // Mapping hợp đồng
                var contract = ObjectMapper<PurchaseContractAddCommand, PurchaseContract>.MapToObject<PurchaseContract>(request);
                contract.OrganizationId = request.OrganizationId;
                contract.CreatedBy = userId;
                contract.CreatedDate = currentDate;
                contract.CreatedByName = fullName;
                contract.OrganizationId = organizationId;
                contract.IsCreatedByPurchaseOrder = !string.IsNullOrEmpty(request.FromOrder);

                // Thêm hợp đồng
                _repository.Add(contract); // Nếu là async => await _repository.AddAsync(contract);

                // Mapping đơn hàng liên kết
                if (!string.IsNullOrEmpty(request.FromOrder))
                {
                    var orderMappings = JsonConvert.DeserializeObject<List<IdCodeDto>>(request.FromOrder);
                    if (orderMappings?.Count > 0)
                    {
                        var orderMapEntities = orderMappings.Select(x => new OrderMappingContract
                        {
                            Id = Guid.NewGuid(),
                            ContractId = request.Id,
                            ContractCode = request.Code,
                            OrderId = x.Id,
                            OrderCode = x.Code,
                            Type = 2,
                            Detail = JsonConvert.SerializeObject(
                                request.ListPurchaseContractDetail?
                                    .Where(y => y.PurchaseOrderId == x.Id)
                                    .Select(y => new
                                    {
                                        OId = y.OrderDetailId,
                                        CId = y.Id,
                                        Qty = y.Quantity
                                    }).ToList()
                            )
                        }).ToList();

                        _orderMappingContractRepository.Add(orderMapEntities); // async nếu cần
                    }
                }

                // Thêm chi tiết sản phẩm trong hợp đồng
                if (request.ListPurchaseContractDetail?.Count > 0)
                {
                    var productDetails = request.ListPurchaseContractDetail.Select(x =>
                    {
                        var detail = ObjectMapper<PurchaseProductDto, PurchaseProduct>.MapToObject<PurchaseProduct>(x);
                        detail.CreatedBy = userId;
                        detail.CreatedDate = currentDate;
                        detail.CreatedByName = fullName;
                        return detail;
                    }).ToList();

                    _purchaseProductRepository.Add(productDetails); // async nếu cần

                    // Cập nhật trạng thái PO đã tạo hợp đồng
                    var poIds = productDetails
                        .Where(x => x.PurchaseOrderId.HasValue)
                        .Select(x => x.PurchaseOrderId.Value)
                        .Distinct()
                        .ToList();

                    if (poIds.Count > 0)
                    {
                        var poList = await _purchaseOrderRepository.GetById(poIds, new List<string>());

                        foreach (var po in poList.Where(p => p.IsCreatedContract != true))
                        {
                            po.IsCreatedContract = true;
                            po.ContractId = request.Id;
                            po.ContractCode = request.Code;
                        }

                        _purchaseOrderRepository.Update(poList); // async nếu cần
                    }
                }

                // Commit thay đổi vào DB
                var res = await Commit(_repository.UnitOfWork);

                var Action = "UpdateContract";
                var Screen = "PurchaseContract";
                var obj = new { id = contract.Id };
                var JData = JsonConvert.SerializeObject(obj, new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });

                var JDetail = JsonConvert.SerializeObject(request.ListPurchaseContractDetail, new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
                NetDevPack.Domain.OutputParameter<string> output = new NetDevPack.Domain.OutputParameter<string>();
                var result = await _contextProcedures.spUpdateAction(
                    Action,
                        Screen,
                        JData,
                        JDetail,
                        output
                );
                return res;

            }
            catch (Exception ex)
            {
                return new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("errorMessage", ex.Message) } };
            }
        }

        public async Task<ValidationResult> Handle(PurchaseContractDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseContract(_repository, _purchaseOrderRepository)) return request.ValidationResult;
            var orderCreatedByContract = await _orderMappingContractRepository.GetListById(request.Id, 1);
            if (orderCreatedByContract.Any())
            {
                return new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("errorMessage", "Contract created order. Cannot delete") } };
            }
            var item = new PurchaseContract
            {
                Id = request.Id
            };

            var mapping = await _orderMappingContractRepository.GetListById(request.Id, 2);
            if (mapping.Count() > 0)
            {
                _orderMappingContractRepository.Remove(mapping);
            }
            var listDetail = await _purchaseProductRepository.GetByParentId(request.Id);
            if (listDetail.Count()>0)
            {
                _purchaseProductRepository.Remove(listDetail);
                //Cập nhật đơn mua hàng
                var listPOEdit = await _purchaseOrderRepository.GetById(listDetail.Where(x => x.PurchaseOrderId is not null).Select(t => (Guid)t.PurchaseOrderId).Distinct().ToList(), new List<string>());
                listPOEdit.Where(x => x.IsCreatedContract==true).Select(t =>
                {
                    t.IsCreatedContract = false;
                    t.ContractId = null;
                    t.ContractCode = null;
                    return t;
                }).ToList();
                if (listPOEdit.Count() > 0)
                {
                    _purchaseOrderRepository.Update(listPOEdit);
                }
            }

            _repository.Remove(item);

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PurchaseContractEditCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var actionBy = _context.GetUserId();
                var actionDate = DateTime.Now;
                var actionName = _context.UserClaims.FullName;

                if (!request.IsValidPurchaseContract(_repository)) return request.ValidationResult;
                var pc = await _repository.GetById(request.Id);


                var _ = ObjectMapper<PurchaseContractEditCommand, PurchaseContract>.MapToObject<PurchaseContract>(request);
                _.IsCreatedByPurchaseOrder = (request.FromOrder is null || request.FromOrder == "") ? false : true;
                _.CreatedBy = pc.CreatedBy;
                _.CreatedDate = pc.CreatedDate;
                _.CreatedByName = pc.CreatedByName;
                _.OrganizationId = pc.OrganizationId;
                _.UpdatedBy = actionBy;
                _.UpdatedDate = actionDate;
                _.UpdatedByName = actionName;
                _.Id = pc.Id;

                _repository.Update(_);
                List<Guid> listFO_Old = new List<Guid>();
                List<Guid> listFO_New = new List<Guid>();
                List<Guid> listPO = new List<Guid>();

                //Xoá mapping
                var mapping = await _orderMappingContractRepository.GetListById(request.Id, 2);
                if (mapping.Count() > 0)
                {
                    _orderMappingContractRepository.Remove(mapping);
                }

                if (!(request.FromOrder is null || request.FromOrder == ""))
                {
                    var fromorder = JsonConvert.DeserializeObject<List<IdCodeDto>>(request.FromOrder);
                    var fo = fromorder?.Select(t => t.Id).ToList();
                    if (fo.Count > 0)
                    {
                        listFO_New.AddRange(fo);
                    }

                    //Thêm mapping
                    var list = fromorder.Select(x => new OrderMappingContract()
                    {
                        Id = Guid.NewGuid(),
                        ContractId = request.Id,
                        ContractCode = request.Code,
                        OrderId = x.Id,
                        OrderCode = x.Code,
                        Type = 2,
                        Detail = JsonConvert.SerializeObject(request.ListPurchaseContractDetail.Where(y => y.PurchaseOrderId == x.Id).Select(y => new
                        {
                            OId = y.OrderDetailId,
                            CId = y.Id,
                            Qty = y.Quantity
                        }).ToList())
                    }).ToList();
                    _orderMappingContractRepository.Add(list);
                }
                if (!(pc.FromOrder is null || pc.FromOrder == ""))
                {
                    var fo = JsonConvert.DeserializeObject<List<IdCodeDto>>(pc.FromOrder)?.Select(t => t.Id).ToList();
                    if (fo.Count > 0)
                    {
                        listFO_Old.AddRange(fo);
                    }
                }
                var listFO_uncheck = listFO_Old?.Where(t => !listFO_New.Contains(t)).ToList();
                var listFO_checknew = listFO_New?.Where(t => !listFO_Old.Contains(t)).ToList();
                if (listFO_uncheck.Count > 0)
                {
                    listPO.AddRange(listFO_uncheck);
                }
                if (listFO_checknew.Count > 0)
                {
                    listPO.AddRange(listFO_checknew);
                }
                var details = await _purchaseProductRepository.GetByParentId(request.Id);

                List<PurchaseProduct> listDetailAdd = new List<PurchaseProduct>();
                List<PurchaseProduct> listDetailEdit = new List<PurchaseProduct>();
                List<PurchaseOrder> listPOEdit = new List<PurchaseOrder>();

                if (request.ListPurchaseContractDetail?.Count > 0)
                {
                    foreach (var x in request.ListPurchaseContractDetail)
                    {
                        var record = details?.FirstOrDefault(a => a.Id == x.Id);
                        if (record is null)
                        {

                            var detail = ObjectMapper<PurchaseProductDto, PurchaseProduct>.MapToObject<PurchaseProduct>(x);
                            detail.CreatedByName = actionName;
                            detail.CreatedBy = actionBy;
                            detail.CreatedDate = actionDate;
                            detail.ContractId = request.Id;
                            listDetailAdd.Add(detail);
                        }
                        else
                        {
                            PurchaseProduct _detail = ObjectMapper<PurchaseProductDto, PurchaseProduct>.MapToObject<PurchaseProduct>(x);
                            _detail.UpdatedBy = actionBy;
                            _detail.UpdatedDate = actionDate;
                            _detail.UpdatedByName = actionName;
                            _detail.CreatedBy = record.CreatedBy;
                            _detail.CreatedDate = record.CreatedDate;
                            _detail.CreatedByName = record.CreatedByName;
                            _detail.Id = record.Id;
                            _detail.ContractId = request.Id;
                            listDetailEdit.Add(_detail);
                        }
                    }
                }

                if (listDetailAdd.Count > 0)
                {
                    _purchaseProductRepository.Add(listDetailAdd);
                    var po = await _purchaseOrderRepository.GetById(listDetailAdd.Where(x => x.PurchaseOrderId is not null).Select(t => (Guid)t.PurchaseOrderId).Distinct().ToList(), new List<string>());
                    po.Where(x => x.IsCreatedContract != true).Select(t =>
                    {
                        t.IsCreatedContract = true;
                        t.ContractId = request.Id;
                        t.ContractCode = request.Code;
                        t.PurchaseProducts = null;
                        t.PurchaseRequestMappingOrders = null;
                        return t;
                    }).ToList();
                    foreach (var i in po)
                    {
                        listPOEdit.Add(i);
                    }
                }
                if (listDetailEdit.Count > 0)
                {
                    _purchaseProductRepository.Update(listDetailEdit);
                    var po = await _purchaseOrderRepository.GetById(listDetailEdit.Where(x => x.PurchaseOrderId is not null).Select(t => (Guid)t.PurchaseOrderId).Distinct().ToList(), new List<string>());
                    po.Where(x => x.IsCreatedContract != true).Select(t =>
                    {
                        t.IsCreatedContract = true;
                        t.ContractId = request.Id;
                        t.ContractCode = request.Code;
                        return t;
                    }).ToList();
                    foreach (var i in po)
                    {
                        listPOEdit.Add(i);
                    }
                }
                if (listPOEdit.Count() > 0)
                {
                    _purchaseOrderRepository.Update(listPOEdit);
                }
                var listDetailDelete = details.Where(x => listDetailEdit.Count == 0 || !listDetailEdit.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
                if (listDetailDelete.Count > 0)
                {
                    _purchaseProductRepository.Remove(listDetailDelete);
                    var po = await _purchaseOrderRepository.GetById(listDetailDelete.Where(x => x.PurchaseOrderId is not null).Select(t => (Guid)t.PurchaseOrderId).Distinct().ToList(), new List<string>());
                    po.Where(x => x.IsCreatedContract == true && listPOEdit.Select(f => f.Id).Contains(x.Id)==false).Select(t =>
                    {
                        t.IsCreatedContract = false;
                        t.ContractId = null;
                        t.ContractCode = null;
                        return t;
                    }).ToList();
                    if (po.Count() > 0)
                    {
                        _purchaseOrderRepository.Update(po);
                    }
                }

                // Commit thay đổi vào DB
                var res = await Commit(_repository.UnitOfWork);

                var Action = "UpdateContract";
                var Screen = "PurchaseContract";
                var obj = new { id = _.Id };
                var JData = JsonConvert.SerializeObject(obj, new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });

                var JDetail = JsonConvert.SerializeObject(request.ListPurchaseContractDetail, new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
                NetDevPack.Domain.OutputParameter<string> output = new NetDevPack.Domain.OutputParameter<string>();
                var result = await _contextProcedures.spUpdateAction(
                    Action,
                        Screen,
                        JData,
                        JDetail,
                        output
                );
                return res;
            }
            catch (Exception ex)
            {
                return new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("errorMessage", ex.Message) } };
            }
        }

        public async Task<ValidationResult> Handle(PurchaseContractUploadFileCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            item.File = request.File;
            item.UpdatedBy = _context.GetUserId();
            item.UpdatedByName = _context.UserClaims.FullName;
            item.UpdatedDate = DateTime.Now;
            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }
    }
}
