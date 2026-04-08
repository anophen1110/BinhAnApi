using EA.Application.PO.DTOs;
using EA.Application.PO.Utilities;
using EA.Domain.po.Interfaces;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using EA.NetDevPack.Utilities;
using FluentValidation.Results;
using MediatR;
using Microsoft.CodeAnalysis;
using System;
using System.Text.Json.Serialization;
using System.Text.Json;
using Newtonsoft.Json;

namespace EA.Application.PO.Commands
{

    internal class PurchaseRequestCommandHandler : CommandHandler,
        IRequestHandler<PurchaseRequestAddCommand, ValidationResult>,
        IRequestHandler<PurchaseRequestDeleteCommand, ValidationResult>,
        IRequestHandler<PurchaseRequestEditCommand, ValidationResult>,
        IRequestHandler<PurchaseRequestProcessCommand, ValidationResult>,
        IRequestHandler<PurchaseRequestApprovalCommand, ValidationResult>,
        IRequestHandler<PurchaseRequestDuplicateCommand, ValidationResult>,
        IRequestHandler<PurchaseRequestAddExtCommand, ValidationResult>,
        IRequestHandler<PurchaseRequestUploadFileCommand, ValidationResult>,
        IRequestHandler<PPCancelCommand, ValidationResult>
    {
        private readonly IPurchaseRequestRepository _repository;
        private readonly IPurchaseRequestDetailRepository _purchaseRequestDetailRepository;
        private readonly IContextUser _contextUser;
        private readonly IHrmRepository _hrmRepository;
        private readonly IWorkflowRepository _workflowRepository;
        private readonly IPurchaseRecommendDetailRepository _PurchaseRecommendDetailRepository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IPOContextProcedures _contextProcedures;

        public PurchaseRequestCommandHandler(
            IPurchaseRequestRepository purchaseRequestRepository,
            IPurchaseRequestDetailRepository purchaseRequestDetailRepository,
            IContextUser context,
            IHrmRepository hrmRepository,
            IWorkflowRepository workflowRepository,
            IPurchaseRecommendDetailRepository purchaseRecommendDetailRepository,
            IPurchaseProductRepository purchaseProductRepository,
            IPOContextProcedures contextProcedures
            )
        {
            _PurchaseRecommendDetailRepository = purchaseRecommendDetailRepository;
            _repository = purchaseRequestRepository;
            _purchaseRequestDetailRepository = purchaseRequestDetailRepository;
            _contextUser = context;
            _hrmRepository = hrmRepository;
            _workflowRepository = workflowRepository;
            _purchaseProductRepository = purchaseProductRepository;
            _contextProcedures = contextProcedures;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }
        public class _ValidationResult : ValidationResult
        {
            public string? ReturnCode { get; set; }
            public int? NoVendorLines { get; set; }
            public bool IsValid { get; set; }
        }
        public async Task<ValidationResult> Handle(PurchaseRequestDuplicateCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseRequest(_repository)) return request.ValidationResult;
            var actionBy = _contextUser.GetUserId();
            var actionByName = _contextUser.UserClaims.FullName;
            var actionDate = DateTime.Now;
            var item = await _repository.GetById(request.PurchaseRequestId);

            item.Id = request.Id;
            item.Code = request.Code;
            item.Status = 0;
            item.IsTransferProcess = false;
            item.QuantityApproved = 0;
            item.WatcherId = actionBy.ToString();
            item.RequestBy = actionBy;
            item.RequestByName = actionByName;
            item.RequestDate = actionDate;
            item.RequestByEmail = _contextUser.UserClaims.Email;
            item.CreatedBy = actionBy;
            item.CreatedByName = actionByName;
            item.CreatedDate = actionDate;

            _repository.Add(item);

            var details = await _purchaseRequestDetailRepository.GetByParentId(request.PurchaseRequestId);
            var newdetail = details.Select(x => new
            {
                PurchaseRequestDetailId = x.PurchaseRequestDetailId,
                QuantityRequest = x.Quantity,
                QuantityApproved = x.QuantityApproved,
                PurchaseRequestMappingOrders = x.PurchaseRequestMappingOrders
            })
            .GroupBy(x => x.PurchaseRequestDetailId)
            .Select(x =>
            {
                var i = details.FirstOrDefault(t => t.Id == x.Key);
                return new PurchaseRequestDetail()
                {
                    Id = (Guid)x.Key,
                    PurchaseRequestId = i.PurchaseRequestId,
                    ProductId = i.ProductId,
                    ProductCode = i.ProductCode,
                    ProductName = i.ProductName,
                    ProductImage = i.ProductImage,
                    ProductCodeNcc = i.ProductCodeNcc,
                    ProductNameNcc = i.ProductNameNcc,
                    FinishedProductName = i.FinishedProductName,
                    Origin = i.Origin,
                    SubUnitCode = i.SubUnitCode,
                    SubUnitName = i.SubUnitName,
                    SubQuantity = i.SubQuantity,
                    ExchangeRate = i.ExchangeRate,
                    Calculation = i.Calculation,
                    UnitId = i.UnitId,
                    GroupUnitId = i.GroupUnitId,
                    UnitCode = i.UnitCode,
                    UnitName = i.UnitName,
                    UnitType = i.UnitType,
                    UnitRate = i.UnitRate,
                    Quantity = x.Sum(y => y.QuantityRequest),
                    QuantityApproved = x.Sum(y => y.QuantityApproved),
                    UnitPrice = i.UnitPrice,
                    ServiceFee = i.ServiceFee,
                    CurrencyCode = i.CurrencyCode,
                    DeliveryDate = i.DeliveryDate,
                    PriorityLevel = i.PriorityLevel,
                    SaleOrderNumber = i.SaleOrderNumber,
                    SoId = i.SoId,
                    Socode = i.Socode,
                    VendorId = i.VendorId,
                    VendorCode = i.VendorCode,
                    VendorName = i.VendorName,
                    WarehouseCode = i.WarehouseCode,
                    WarehouseId = i.WarehouseId,
                    WarehouseName = i.WarehouseName,
                    Status = i.Status,
                    Description = i.Description,
                    Note = i.Note,
                    StatusPurchase = i.StatusPurchase == null ? 0 : i.StatusPurchase,
                    DisplayOrder = i.DisplayOrder,
                    CreatedBy = i.CreatedBy,
                    CreatedDate = i.CreatedDate,
                    CreatedByName = i.CreatedByName,
                    QuantityPurchase = x.Sum(y => y.PurchaseRequestMappingOrders.Sum(z => z.QuantityPurchase)),
                    QuantityPurchased = x.Sum(y => y.PurchaseRequestMappingOrders.Sum(z => z.QuantityPurchased)),
                    ProductCodeKh = i.ProductCodeKh,
                    ProductNameKh = i.ProductNameKh,
                    SectorId = i.SectorId,
                    SectorCode = i.SectorCode,
                    SectorName = i.SectorName,
                    PurchaseEmployeeId = i.PurchaseEmployeeId,
                    PurchaseEmployeeCode = i.PurchaseEmployeeCode,
                    PurchaseEmployeeName = i.PurchaseEmployeeName,
                };
            }).ToList();
            List<PurchaseRequestDetail> list = new List<PurchaseRequestDetail>();
            if (newdetail?.Count() > 0)
            {
                foreach (PurchaseRequestDetail x in newdetail)
                {
                    var id = Guid.NewGuid();
                    x.Id = id;
                    x.PurchaseRequestDetailId = id;
                    x.PurchaseRequestId = request.Id;
                    x.QuantityApproved = 0;
                    x.CreatedBy = actionBy;
                    x.CreatedByName = actionByName;
                    x.CreatedDate = actionDate;
                    x.UpdatedBy = null;
                    x.UpdatedByName = null;
                    x.UpdatedDate = null;
                    list.Add(x);
                }
                _purchaseRequestDetailRepository.Add(list);
            }
            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(PurchaseRequestAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseRequest(_repository)) return request.ValidationResult;
            var item = ObjectMapper<PurchaseRequestAddCommand, PurchaseRequest>.MapToObject<PurchaseRequest>(request);
            
            await _repository.UnitOfWork.BeginAsync();
            try
            {
                _repository.Add(item);

                if (request.ListPurchaseRequestDetail?.Count > 0)
                {
                    var detail = ObjectMapper<PurchaseRequestDetailDto, PurchaseRequestDetail>.MapToList<PurchaseRequestDetail>(request.ListPurchaseRequestDetail)
                        .Select(x =>
                        {
                            x.SourceType = request.SourceType;
                            x.RequestDate = request.RequestDate;
                            x.PurchaseTypeId = request.PurchaseTypeId;
                            x.PurchaseType = request.PurchaseType;
                            x.Amount = x.Quantity * (x.UnitPrice ?? 0);
                            return x;
                        }).ToList();
                    _purchaseRequestDetailRepository.Add(detail);
                }

                try
                {
                    if (request.HasWorkflow == true)
                    {
                        await WorkflowUtilities.Initialize(item, ResourceCodeDefine.DeNghiMuaHang, request.IsTransferProcess, _contextUser, _workflowRepository);
                    }
                }
                catch (Exception ex)
                {
                    return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
                }

                var jsonInput = System.Text.Json.JsonSerializer.Serialize(new
                {
                    moduleID = "po",
                    table = "PurchaseRequest",
                    data = request.ListPurchaseRequestDetail
                },
                 new JsonSerializerOptions
                 {
                     PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                     DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                 });
                var result = await _contextProcedures.ExecuteTrackingAsync(jsonInput, cancellationToken);
                if (!result.IsSuccess)
                {
                    await _repository.UnitOfWork.RollbackAsync();
                    List<ValidationFailure>? errors = null;

                    if (!string.IsNullOrWhiteSpace(result.Data))
                    {
                        errors = JsonConvert.DeserializeObject<List<ValidationFailure>>(result.Data);
                    }

                    if (errors == null || errors.Count == 0)
                    {
                        errors = new List<ValidationFailure>
                        {
                            new ValidationFailure
                            {
                                PropertyName = "",
                                ErrorCode = result.ErrorCode,
                                ErrorMessage = !string.IsNullOrWhiteSpace(result.ErrorKey)? result.ErrorKey: result.ErrorMessage
                            }
                        };
                    }

                    ValidationResult.Errors = errors;
                    return ValidationResult;
                }
                await _repository.UnitOfWork.CommitAsync();
                return ValidationResult;
            }
            catch (Exception ex)
            {
                await _repository.UnitOfWork.RollbackAsync();
                AddError(ex.Message);
                return ValidationResult;
            }
        }

        public async Task<ValidationResult> Handle(PurchaseRequestDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseRequest(_repository)) return request.ValidationResult;
            var details = await _purchaseRequestDetailRepository.GetByParentId(request.Id);
            await _repository.UnitOfWork.BeginAsync();
            try
            {
                List<Guid> guids = details.Where(x => x.PurchaseRequestDetailId != null).Select(x => (Guid)x.PurchaseRequestDetailId).ToList();
                var countPR = await _PurchaseRecommendDetailRepository.CountRecord(guids);
                if (countPR > 0) return new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("errorMessage", "Đề nghị mua đã được sử dụng không được xóa") } };
                var countPO = await _PurchaseRecommendDetailRepository.CountRecord(guids);
                if (countPO > 0) return new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("errorMessage", "Đề nghị mua đã được sử dụng không được xóa") } };

                _purchaseRequestDetailRepository.Remove(details);
                var PurchaseRequest = new PurchaseRequest
                {
                    Id = request.Id
                };

                _repository.Remove(PurchaseRequest);

                var jsonInput = System.Text.Json.JsonSerializer.Serialize(new
                {
                    moduleID = "po",
                    table = "PurchaseRequest",
                    data = details.Select(x => new PurchaseRequestDetailDto()
                    {
                        Id = x.Id,
                        PurchaseRequestId = x.PurchaseRequestId,
                        SoId = x.SoId,
                        OrderProductId = x.OrderProductId,
                        Quantity = 0
                    }).ToList()
                },
                  new JsonSerializerOptions
                  {
                      PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                      DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                  });
                var result = await _contextProcedures.ExecuteTrackingAsync(jsonInput, cancellationToken);
                if (!result.IsSuccess)
                {
                    await _repository.UnitOfWork.RollbackAsync();
                    List<ValidationFailure>? errors = null;

                    if (!string.IsNullOrWhiteSpace(result.Data))
                    {
                        errors = JsonConvert.DeserializeObject<List<ValidationFailure>>(result.Data);
                    }

                    if (errors == null || errors.Count == 0)
                    {
                        errors = new List<ValidationFailure>
                        {
                            new ValidationFailure
                            {
                                PropertyName = "",
                                ErrorCode = result.ErrorCode,
                                ErrorMessage = !string.IsNullOrWhiteSpace(result.ErrorKey)? result.ErrorKey: result.ErrorMessage
                            }
                        };
                    }

                    ValidationResult.Errors = errors;
                    return ValidationResult;
                }
                var rs = await _repository.UnitOfWork.CommitAsync();
                if (!rs.IsValid)
                {
                    ValidationResult.Errors.AddRange(rs.Errors);
                }
                return ValidationResult;
            }
            catch (Exception ex)
            {
                await _repository.UnitOfWork.RollbackAsync();
                AddError(ex.Message);
                return ValidationResult;
            }
        }

        public async Task<ValidationResult> Handle(PurchaseRequestEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseRequest(_repository)) return request.ValidationResult;
            var pr = await _repository.GetById(request.Id);
            await _repository.UnitOfWork.BeginAsync();
            try
            {
                pr.RequestBy = request.RequestBy;
                pr.RequestByName = request.RequestByName;
                pr.RequestByEmail = request.RequestByEmail;
                pr.RequestByPhone = request.RequestByPhone;
                pr.Project = request.Project;
                pr.DepartmentPurchaseConfirm = request.DepartmentPurchaseConfirm;
                pr.EmployeeId = request.EmployeeId;
                pr.EmployeeCode = request.EmployeeCode;
                pr.EmployeeName = request.EmployeeName;
                pr.RequestDate = request.RequestDate;
                pr.CurrencyCode = request.CurrencyCode;
                pr.CurrencyName = request.CurrencyName;
                pr.ExchangeRate = request.ExchangeRate;
                pr.Calculation = request.Calculation;
                pr.Proposal = request.Proposal;
                pr.Note = request.Note;
                pr.PurchaseTypeId = request.PurchaseTypeId;
                pr.PurchaseType = request.PurchaseType;
                pr.PurchaseContentId = request.PurchaseContentId;
                pr.PurchaseContent = request.PurchaseContent;
                pr.ObjectDeclareTax = request.ObjectDeclareTax;
                pr.DepartmentUseName = request.DepartmentUseName;
                pr.DepartmentUseId = request.DepartmentUseId;
                pr.DepartmentUseCode = request.DepartmentUseCode;
                pr.DepartmentName = request.DepartmentName;
                pr.DepartmentId = request.DepartmentId;
                pr.DepartmentCode = request.DepartmentCode;
                pr.Socode = request.Socode;
                pr.Status = request.Status;
                pr.IsTransferProcess = request.IsTransferProcess;
                pr.TypeWorkflow = request.TypeWorkflow;
                pr.File = request.File;
                pr.Quantity = request.Quantity;
                pr.QuantityApproved = request.QuantityApproved;
                pr.UpdatedBy = request.UpdatedBy;
                pr.UpdatedDate = request.UpdatedDate;
                pr.UpdatedByName = request.UpdatedByName;
                MapData.MapDataOptions(request, pr);
                _repository.Update(pr);

                var details = await _purchaseRequestDetailRepository.GetByParentId(request.Id);

                if (request.ListPurchaseRequestDetail?.Count > 0)
                {
                    List<PurchaseRequestDetail> listAdd = new List<PurchaseRequestDetail>();
                    List<PurchaseRequestDetail> listEdit = new List<PurchaseRequestDetail>();
                    List<PurchaseRequestDetail> listDel = new List<PurchaseRequestDetail>();
                    foreach (var x in request.ListPurchaseRequestDetail)
                    {
                        var item = details.FirstOrDefault(y => y.Id == x.Id);
                        var detail = new PurchaseRequestDetail();
                        detail = ObjectMapper<PurchaseRequestDetailDto, PurchaseRequestDetail>.MapToObject<PurchaseRequestDetail>(x);
                        detail.Amount = detail.Quantity * (detail.UnitPrice ?? 0);
                        if (item is null)
                        {
                            detail.RequestDate = request.RequestDate;
                            detail.PurchaseTypeId = request.PurchaseTypeId;
                            detail.PurchaseType = request.PurchaseType;
                            detail.StatusPurchase = detail.StatusPurchase == null ? 0 : detail.StatusPurchase;
                            listAdd.Add(detail);
                        }
                        else
                        {
                            detail.SourceType = request.SourceType;
                            detail.RequestDate = request.RequestDate;
                            detail.PurchaseTypeId = request.PurchaseTypeId;
                            detail.PurchaseType = request.PurchaseType;
                            detail.StatusPurchase = item.StatusPurchase == null ? 0 : item.StatusPurchase;
                            detail.Id = item.Id;
                            detail.CreatedBy = item.CreatedBy;
                            detail.CreatedDate = item.CreatedDate;
                            detail.CreatedByName = item.CreatedByName;
                            detail.UpdatedBy = x.UpdatedBy;
                            detail.UpdatedDate = x.UpdatedDate;
                            detail.UpdatedByName = x.UpdatedByName;
                            listEdit.Add(detail);
                        }
                    }
                    if (listAdd.Count > 0)
                    {
                        _purchaseRequestDetailRepository.Add(listAdd);

                    }
                    if (listEdit.Count > 0)
                    {
                        _purchaseRequestDetailRepository.Update(listEdit);
                    }
                    listDel = details.Where(x => listEdit.Count == 0 || !listEdit.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
                    if (listDel.Count > 0)
                    {
                        _purchaseRequestDetailRepository.Remove(listDel);
                    }
                }

                try
                {
                    if (request.IsTransferProcess == true)
                    {
                        await WorkflowUtilities.Approve(pr, _contextUser, _workflowRepository);
                    }
                }
                catch (Exception ex)
                {
                    return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
                }

                var jsonInput = System.Text.Json.JsonSerializer.Serialize(new
                {
                    moduleID = "po",
                    table = "PurchaseRequest",
                    data = request.ListPurchaseRequestDetail
                },
                 new JsonSerializerOptions
                 {
                     PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                     DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                 });
                var result = await _contextProcedures.ExecuteTrackingAsync(jsonInput, cancellationToken);
                if (!result.IsSuccess)
                {
                    await _repository.UnitOfWork.RollbackAsync();
                    List<ValidationFailure>? errors = null;

                    if (!string.IsNullOrWhiteSpace(result.Data))
                    {
                        errors = JsonConvert.DeserializeObject<List<ValidationFailure>>(result.Data);
                    }

                    if (errors == null || errors.Count == 0)
                    {
                        errors = new List<ValidationFailure>
                        {
                            new ValidationFailure
                            {
                                PropertyName = "",
                                ErrorCode = result.ErrorCode,
                                ErrorMessage = !string.IsNullOrWhiteSpace(result.ErrorKey)? result.ErrorKey: result.ErrorMessage
                            }
                        };
                    }

                    ValidationResult.Errors = errors;
                    return ValidationResult;
                }
                await _repository.UnitOfWork.CommitAsync();
                return ValidationResult;
            }
            catch (Exception ex)
            {
                await _repository.UnitOfWork.RollbackAsync();
                AddError(ex.Message);
                return ValidationResult;
            }
        }
        public async Task<ValidationResult> Handle(PurchaseRequestProcessCommand request, CancellationToken cancellationToken)
        {

            var item = await _repository.GetById(request.Id);

            //Yêu cầu sửa/hủy
            var actionBy = _contextUser.GetUserId();
            var actionByName = _contextUser.UserClaims.FullName;
            var actionDate = DateTime.Now;
            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(PurchaseRequestApprovalCommand request, CancellationToken cancellationToken)
        {
            List<PurchaseRequestDetail> listDetail = new List<PurchaseRequestDetail>();
            foreach (var x in request.ListPurchaseRequestDetail)
            {
                var _purchaseRequestDT = await _purchaseRequestDetailRepository.GetById(x.Id);
                if (_purchaseRequestDT != null)
                {
                    _purchaseRequestDT.QuantityPurchase = x.QuantityPurchase;
                    _purchaseRequestDT.QuantityPurchased = x.QuantityPurchased;
                    _purchaseRequestDT.StatusPurchase = x.StatusPurchase == null ? 0 : x.StatusPurchase;
                    _purchaseRequestDT.UpdatedBy = x.UpdatedBy;
                    _purchaseRequestDT.UpdatedDate = x.UpdatedDate;
                    _purchaseRequestDT.UpdatedByName = x.UpdatedByName;
                    listDetail.Add(_purchaseRequestDT);
                }
            }
            _purchaseRequestDetailRepository.Update(listDetail);
            return await Commit(_purchaseRequestDetailRepository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(PurchaseRequestAddExtCommand cmd, CancellationToken cancellationToken)
        {
            if (!cmd.IsValidPurchaseRequest(_repository)) return cmd.ValidationResult;
            var createdBy = _contextUser.GetUserId();
            var createdByname = _contextUser.UserClaims.FullName;
            var createdDate = DateTime.Now;
            var PurchaseRequest = new PurchaseRequest
            {
                Id = cmd.Id,
                Code = cmd.Code,
                RequestBy = cmd.RequestBy,
                RequestByName = cmd.RequestByName,
                RequestByEmail = cmd.RequestByEmail,
                //Employee đã chuyển sang Employee
                EmployeeId = cmd.EmployeeId,
                RequestDate = cmd.RequestDate,
                CurrencyCode = cmd.CurrencyCode,
                CurrencyName = cmd.CurrencyName,
                ExchangeRate = cmd.ExchangeRate,
                Calculation = cmd.Calculation,
                Proposal = cmd.Proposal,
                Note = cmd.Note,
                PurchaseTypeId = cmd.PurchaseTypeId,
                PurchaseType = cmd.PurchaseType,
                SoStatus = cmd.SoStatus,
                Socode = cmd.Socode,
                Status = cmd.Status,
                QuantityApproved = cmd.QuantityApproved,
                Quantity = cmd.QuantityRequest,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createdByname
            };
            _repository.Add(PurchaseRequest);

            if (cmd.ListPurchaseRequestDetail?.Count > 0)
            {
                foreach (var x in cmd.ListPurchaseRequestDetail)
                {
                    var detail = new PurchaseRequestDetail()
                    {
                        Id = x.Id,
                        PurchaseRequestDetailId = x.Id,
                        PurchaseRequestId = x.PurchaseRequestId,
                        ProductId = x.ProductId,
                        ProductCode = x.ProductCode,
                        ProductName = x.ProductName,
                        ProductImage = x.ProductImage,
                        Origin = x.Origin,
                        UnitId = x.UnitId,
                        GroupUnitId = x.GroupUnitId,
                        UnitCode = x.UnitCode,
                        UnitName = x.UnitName,
                        UnitType = x.UnitType,
                        Quantity = x.Quantity,
                        QuantityApproved = x.QuantityApproved,
                        UnitPrice = x.UnitPrice,
                        ServiceFee = x.ServiceFee,
                        CurrencyCode = x.CurrencyCode,
                        DeliveryDate = x.DeliveryDate,
                        PriorityLevel = x.PriorityLevel,
                        Socode = x.Socode,
                        Status = x.Status,
                        Note = x.Note,
                        VendorId = x.VendorId,
                        VendorCode = x.VendorCode,
                        VendorName = x.VendorName,
                        DisplayOrder = x.DisplayOrder,
                        CreatedBy = createdBy,
                        CreatedDate = createdDate,
                        CreatedByName = createdByname
                    };
                    _purchaseRequestDetailRepository.Add(detail);
                }
            }

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PurchaseRequestUploadFileCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            item.File = request.File;
            item.UpdatedBy = _contextUser.GetUserId();
            item.UpdatedByName = _contextUser.UserClaims.FullName;
            item.UpdatedDate = DateTime.Now;
            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(PPCancelCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            var createdBy = _contextUser.GetUserId();
            var createdByname = _contextUser.UserClaims.FullName;
            // var em = await _hrmRepository.GetEmployeeByUserId(createdBy);

            if (request.IsStatusCancel == 0 || request.IsStatusCancel is null)
            {
                item.DateCancel = DateTime.Now;
                item.StatusCancel = request.StatusCancel;
                item.IsStatusCancel = request.IsStatusCancel;
                item.Reason = request.Reason;
                item.ContentCancel = request.ContentCancel;
                item.UserIdCancel = request.UserIdCancel;
                item.UserNameCancel = request.UserNameCancel;
                item.DepartmentIdCancel = request.DepartmentIdCancel;
                item.DepartmentNameCancel = request.DepartmentNameCancel;
            }
            else
            {
                if (item.StatusCancel == 1 && request.IsStatusCancel == 1)
                {
                    item.Status = 0;
                }
                else
                if (item.StatusCancel == 2 && request.IsStatusCancel == 1)
                {
                    item.Status = 3;
                }
                item.IsStatusCancel = request.IsStatusCancel;
                item.CommentCancel = request.CommentCancel;
            }
            _repository.Update(item);
            return await Commit(_repository.UnitOfWork);
        }
    }
}
