using Consul;
using EA.Application.PO.DTOs;
using EA.Application.PO.Events;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Domain.WMS.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using EA.NetDevPack.Messaging;
using EA.NetDevPack.Utilities;
using FluentValidation.Results;
using MassTransit.Internals.GraphValidation;
using MediatR;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net;
using System.Xml.Linq;

namespace EA.Application.PO.Commands
{
    internal class ImportWarehouseCommandHandler : CommandHandler,
        IRequestHandler<ImportWarehouseAddCommand, ValidationResult>,
        IRequestHandler<ImportWarehouseDeleteCommand, ValidationResult>,
        IRequestHandler<ImportWarehouseEditCommand, ValidationResult>,
        IRequestHandler<ImportWarehouseProcessCommand, ValidationResult>,
        IRequestHandler<ImportWarehouseUploadFileCommand, ValidationResult>
    {
        private readonly IImportWarehouseRepository _repository;
        private readonly IImportWarehouseProductRepository _importWarehouseProductRepository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IContextUser _context;
        private readonly IObjectRepository _objectRepository;
        private readonly IMediatorHandler _mediatorHandler;

        public ImportWarehouseCommandHandler(
            IImportWarehouseRepository importWarehouseRepository,
            IImportWarehouseProductRepository importWarehouseProductRepository,
            IPurchaseProductRepository purchaseProductRepository,
            IContextUser contextUser,
            IObjectRepository objectRepository,
            IMediatorHandler mediatorHandler
            )
        {
            _repository = importWarehouseRepository;
            _importWarehouseProductRepository = importWarehouseProductRepository;
            _purchaseProductRepository = purchaseProductRepository;
            _context = contextUser;
            _objectRepository= objectRepository;
            _mediatorHandler = mediatorHandler;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }


        public async Task<ValidationResult> Handle(ImportWarehouseProcessCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);

            if (request.Status == 2)
            {

                var iwDeatil = await _importWarehouseProductRepository.GetByParentId(request.Id, "PurchaseOrder");
                var vendor = await _objectRepository.GetById((Guid)item.VendorId);
                int type = vendor.Scope == 1 ? 0 : 1;
                var addAsnReq = new AddAdvanceShippingNoteRequest()
                {
                    Type = type,
                    WarehouseCode = item.WarehouseCode,
                    VendorId = item.VendorId,
                    VendorCode = item.VendorCode,
                    VendorName = item.VendorName,
                    CustomerId = item.VendorId,
                    CustomerCode = item.VendorCode,
                    CustomerName = item.VendorName,
                    PlanStatus = 0,
                    Ponumber = iwDeatil.FirstOrDefault().PurchaseOrderCode,
                    Description = item.Description,
                    DeliveryMethodId = item.DeliveryMethodId,
                    DeliveryMethodName = item.DeliveryMethodName,
                    Note = item.Note,
                    Files = new List<Domain.PO.Models.FileRequest>(),
                    ExpectedDate = item.ExpectedDate,
                    ShippingMethodId = item.ShippingMethodId,
                    ShippingMethodName = item.ShippingMethodName,
                    Status = 1,
                    IsAuto = 0,
                    Code = item.Code,
                    ModuleCode = "ASN",
                    Detail = iwDeatil.Select(x => new ProductItemListRequest()
                    {
                        ProductId = x.ProductId,
                        ProductCode = x.ProductCode,
                        ProductName = x.ProductName,
                        ProductImage = x.ProductImage,
                        Origin = x.Origin,
                        UnitType = x.UnitType,
                        UnitCode = x.UnitCode,
                        UnitName = x.UnitName,
                        Quantity = x.QuantityRequest,
                        PONumber = x.PurchaseOrderCode,
                        Note = x.Note
                    }).ToList()
                };
                var obj = new AddAdvanceShippingNoteRequestEvent
                {
                    Id = request.Id,
                    Tenant = _context.Tenant,
                    Data = _context.Data,
                    Data_Zone = _context.Data_Zone,
                    ItemData = addAsnReq,

                };
              _ = _mediatorHandler.PublishEvent(obj, PublishStrategy.ParallelNoWait, cancellationToken);

            }
            item.Status = request.Status;
            item.ApproveBy = _context.GetUserId();
            item.ApproveByName = _context.UserClaims.FullName;
            item.ApproveComment = request.ApproveComment;
            item.ApproveDate = DateTime.Now;
            item.AsnCode = item.Code;
            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ImportWarehouseAddCommand request, CancellationToken cancellationToken)
        {
            var actionBy = _context.GetUserId();
            var actionDate = DateTime.Now;
            var actionName = _context.UserClaims.FullName;
            if (!request.IsValidImportWarehouse(_repository)) return request.ValidationResult;

            var i = ObjectMapper<ImportWarehouseAddCommand, ImportWarehouse>.MapToObject<ImportWarehouse>(request);
            i.CreatedBy = actionBy;
            i.CreatedDate = actionDate;
            i.CreatedByName = actionName;
            _repository.Add(i);

            if (request.ListAdd?.Count > 0)
            {
                List<ImportWarehouseProduct> list = ObjectMapper<ImportWarehouseProductDto, ImportWarehouseProduct>.MapToList<ImportWarehouseProduct>(request.ListAdd);
                _importWarehouseProductRepository.Add(list);
                //Cập nhật số lượng đề nghị nhập kho(bao gồm chưa được duyệt) của chi tiết đơn mua
                if (request.ListAdd.All(x => x.PurchaseProductId != null))
                {
                    List<PurchaseProduct> listUpdate = new List<PurchaseProduct>();
                    foreach (var x in request.ListAdd)
                    {
                        var product = await _purchaseProductRepository.GetById((Guid)x.PurchaseProductId);
                        if (product is not null)
                        {
                            product.QuantityImported = (product.QuantityImported ?? 0) + (x.QuantityRequest ?? 0);
                            listUpdate.Add(product);
                        }
                    }
                    _purchaseProductRepository.Update(listUpdate);
                }
            }

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ImportWarehouseDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidImportWarehouse(_repository)) return request.ValidationResult;
            var ImportWarehouse = new ImportWarehouse
            {
                Id = request.Id
            };
            var details = await _importWarehouseProductRepository.GetByParentId(request.Id);
            if (details.All(x => x.PurchaseProductId != null))
            {
                List<PurchaseProduct> listUpdate = new List<PurchaseProduct>();
                foreach (var x in details)
                {
                    var product = await _purchaseProductRepository.GetById((Guid)x.PurchaseProductId);
                    if (product is not null)
                    {
                        product.QuantityImported = (product.QuantityImported ?? 0) - (x.QuantityRequest ?? 0);
                        listUpdate.Add(product);
                    }
                }

                _purchaseProductRepository.Update(listUpdate);
            }
            _repository.Remove(ImportWarehouse);

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ImportWarehouseEditCommand request, CancellationToken cancellationToken)
        {
            var actionBy = _context.GetUserId();
            var actionDate = DateTime.Now;
            var actionName = _context.UserClaims.FullName;
            if (!request.IsValidImportWarehouse(_repository)) return request.ValidationResult;
            var details = await _importWarehouseProductRepository.GetByParentId(request.Id);

            var item = await _repository.GetById(request.Id);
            var i = ObjectMapper<ImportWarehouseEditCommand, ImportWarehouse>.MapToObject<ImportWarehouse>(request);
            i.CreatedBy = item.CreatedBy;
            i.CreatedDate = item.CreatedDate;
            i.CreatedByName = item.CreatedByName;
            i.UpdatedBy = actionBy;
            i.UpdatedDate = actionDate;
            i.UpdatedByName = actionName;
            _repository.Update(i);

            List<ImportWarehouseProduct> listAdd = ObjectMapper<ImportWarehouseProductDto, ImportWarehouseProduct>.MapToList<ImportWarehouseProduct>(request.ListAdd);

            List<ImportWarehouseProduct> listEdit = new List<ImportWarehouseProduct>();
            var listEditId = request.ListEdit.Select(x => x.Id).ToList();
            List<ImportWarehouseProduct> listDelete = details.Where(x => !listEditId.Contains(x.Id)).ToList();
            if (request.ListEdit?.Count > 0)
            {
                foreach (var x in request.ListEdit)
                {
                    var record = await _importWarehouseProductRepository.GetById(x.Id);
                    if (record != null)
                    {
                        ImportWarehouseProduct r = ObjectMapper<ImportWarehouseProductDto, ImportWarehouseProduct>.MapToObject<ImportWarehouseProduct>(x);
                        listEdit.Add(r);
                    }
                }
            }

            List<PurchaseProduct> listUpdateProduct = new List<PurchaseProduct>();
            if (listAdd.All(x => x.PurchaseProductId != null))
            {
                foreach (var x in listAdd)
                {
                    var product = await _purchaseProductRepository.GetById((Guid)x.PurchaseProductId);
                    if (product is not null)
                    {
                        product.QuantityImported = (product.QuantityImported ?? 0) + (x.QuantityRequest ?? 0);
                        listUpdateProduct.Add(product);
                    }
                }
            }

            if (listEdit.All(x => x.PurchaseProductId != null))
            {
                foreach (var x in listEdit)
                {
                    var product = await _purchaseProductRepository.GetById((Guid)x.PurchaseProductId);
                    if (product is not null)
                    {
                        decimal oldQuantityRequest = details.Where(a => a.Id == x.Id).Select(a => a.QuantityRequest ?? 0).FirstOrDefault();
                        product.QuantityImported = (product.QuantityImported ?? 0) - oldQuantityRequest + (x.QuantityRequest ?? 0);
                        listUpdateProduct.Add(product);
                    }
                }
            }
            if (listEdit.Any())
            {
                _importWarehouseProductRepository.Update(listEdit);
            }
            if (listAdd.Any())
            {
                _importWarehouseProductRepository.Add(listAdd);
            }
            if (listDelete.Any())
            {
                _importWarehouseProductRepository.Remove(listDelete);
            }
            _purchaseProductRepository.Update(listUpdateProduct);


            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ImportWarehouseUploadFileCommand request, CancellationToken cancellationToken)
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
