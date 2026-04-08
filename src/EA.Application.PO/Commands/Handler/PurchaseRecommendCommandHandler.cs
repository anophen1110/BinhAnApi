using EA.NetDevPack.Messaging;
using MediatR;
using FluentValidation.Results;
using EA.Domain.po.Interfaces;
using EA.Domain.po.Models;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Interfaces;

namespace EA.Application.po.Commands.Handler
{
    internal class PurchaseRecommendCommandHandler : CommandHandler, 
        IRequestHandler<PurchaseRecommendAddCommand, ValidationResult>,
        IRequestHandler<PurchaseRecommendDeleteCommand, ValidationResult>, 
        IRequestHandler<PurchaseRecommendEditCommand, ValidationResult>
    {
        private readonly IPurchaseRecommendRepository _PurchaseRecommendRepository;
        private readonly IPurchaseRecommendDetailRepository _PurchaseRecommendDetailRepository;
        private readonly IContextUser _context;
        private readonly IWorkflowRepository _workflowRepository;
        public PurchaseRecommendCommandHandler(
            IPurchaseRecommendRepository PurchaseRecommendRepository,
            IPurchaseRecommendDetailRepository PurchaseRecommendDetailRepository,
            IContextUser context,
            IWorkflowRepository workflowRepository
            )
        {
            _PurchaseRecommendRepository = PurchaseRecommendRepository;
            _PurchaseRecommendDetailRepository = PurchaseRecommendDetailRepository;
            _context = context;
            _workflowRepository = workflowRepository;
        }
        public void Dispose()
        {
            _PurchaseRecommendRepository.Dispose();
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(PurchaseRecommendAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseRecommend(_PurchaseRecommendRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdByname = _context.UserClaims.FullName;
            var createdDate = DateTime.Now;
            var PurchaseRecommend = new PurchaseRecommend
            {
                Id = request.Id,
                Code = request.Code,
                Date = request.Date,
                CurrencyCode = request.CurrencyCode,
                CurrencyName = request.CurrencyName,
                TypeWorkflow = request.TypeWorkflow,
                Status = request.Status,
                Note = request.Note,
                OrganizationId = request.OrganizationId,
                File = request.File,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createdByname,
            };
            _PurchaseRecommendRepository.Add(PurchaseRecommend);
            if (request.PurchaseRecommendDetail?.Count > 0)
            {
                List<PurchaseRecommendDetail> list = new List<PurchaseRecommendDetail>();
                foreach (var x in request.PurchaseRecommendDetail)
                {
                    var detail = new PurchaseRecommendDetail()
                    {
                        Id = Guid.NewGuid(),
                        PurchaseRecommendId = x.PurchaseRecommendId,
                        PurchaseRequestDetailId = x.PurchaseRequestDetailId,
                        QuantityRecommende = x.QuantityRecommende,
                        Note = x.Note,
                        VendorId1 = x.VendorId1,
                        VendorName1 = x.VendorName1,
                        UnitPrice1 = x.UnitPrice1,
                        Note1 = x.Note1,
                        VendorId2 = x.VendorId2,
                        VendorName2 = x.VendorName2,
                        UnitPrice2 = x.UnitPrice2,
                        Note2 = x.Note2,
                        VendorId3 = x.VendorId3,
                        VendorName3 = x.VendorName3,
                        UnitPrice3 = x.UnitPrice3,
                        Note3 = x.Note3,
                        Checkbox1 = x.Checkbox1,
                        Checkbox2 = x.Checkbox2,
                        Checkbox3 = x.Checkbox3,
                        CreatedBy = x.CreatedBy,
                        CreatedDate = x.CreatedDate,
                        UpdatedBy = x.UpdatedBy,
                        UpdatedDate = x.UpdatedDate,
                        CreatedByName = x.CreatedByName,
                        UpdatedByName = x.UpdatedByName,
                        DisplayOrder = x.DisplayOrder
                    };
                    list.Add(detail);
                }
                _PurchaseRecommendDetailRepository.Add(list);
            }
            try
            {
                if (request.HasWorkflow == true)
                {
                    await WorkflowUtilities.Initialize(PurchaseRecommend, ResourceCodeDefine.DEXUATMUAHANG, request.IsTransferProcess, _context, _workflowRepository);
                }
            }
            catch (Exception ex)
            {
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
            }
            return await Commit(_PurchaseRecommendRepository.UnitOfWork);
            //add domain event
            //PurchaseRecommend.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));
        }   
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(PurchaseRecommendEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseRecommend(_PurchaseRecommendRepository)) return request.ValidationResult;
            var obj = await _PurchaseRecommendRepository.GetById(request.Id);
            obj.Code = request.Code;
            obj.Date = request.Date;
            obj.CurrencyCode = request.CurrencyCode;
            obj.CurrencyName = request.CurrencyName;
            obj.TypeWorkflow = request.TypeWorkflow;
            obj.Status = request.Status;
            obj.Note = request.Note;
            obj.File = request.File;
            obj.CreatedBy = request.CreatedBy;
            obj.CreatedDate = request.CreatedDate;
            obj.UpdatedBy = request.UpdatedBy;
            obj.UpdatedDate = request.UpdatedDate;
            obj.CreatedByName = request.CreatedByName;
            obj.UpdatedByName = request.UpdatedByName;
            _PurchaseRecommendRepository.Update(obj);
            if (request.DeletePurchaseRecommendDetail?.Count > 0)
            {
                foreach (var d in request.DeletePurchaseRecommendDetail)
                {
                    var itemDel = await _PurchaseRecommendDetailRepository.GetById(d.Id);
                    if (itemDel is not null)
                    {
                        _PurchaseRecommendDetailRepository.Remove(itemDel);
                    }
                }
            }

            if (request.PurchaseRecommendDetail?.Count > 0)
            {
                foreach (var x in request.PurchaseRecommendDetail)
                {
                    var detail = await _PurchaseRecommendDetailRepository.GetById(x.Id);
                    if (detail is null)
                    {
                        var data = new PurchaseRecommendDetail()
                        {
                            Id = Guid.NewGuid(),
                            PurchaseRecommendId = x.PurchaseRecommendId,
                            PurchaseRequestDetailId = x.PurchaseRequestDetailId,
                            QuantityRecommende = x.QuantityRecommende,
                            Note = x.Note,
                            VendorId1 = x.VendorId1,
                            VendorName1 = x.VendorName1,
                            UnitPrice1 = x.UnitPrice1,
                            Note1 = x.Note1,
                            VendorId2 = x.VendorId2,
                            VendorName2 = x.VendorName2,
                            UnitPrice2 = x.UnitPrice2,
                            Note2 = x.Note2,
                            VendorId3 = x.VendorId3,
                            VendorName3 = x.VendorName3,
                            UnitPrice3 = x.UnitPrice3,
                            Note3 = x.Note3,
                            Checkbox1 = x.Checkbox1,
                            Checkbox2 = x.Checkbox2,
                            Checkbox3 = x.Checkbox3,
                            CreatedBy = x.CreatedBy,
                            CreatedDate = x.CreatedDate,
                            UpdatedBy = x.UpdatedBy,
                            UpdatedDate = x.UpdatedDate,
                            CreatedByName = x.CreatedByName,
                            UpdatedByName = x.UpdatedByName,
                            DisplayOrder = x.DisplayOrder

                        };
                        _PurchaseRecommendDetailRepository.Add(data);
                    }
                    else
                    {
                        detail.QuantityRecommende = x.QuantityRecommende;
                        detail.Note = x.Note;
                        detail.VendorId1 = x.VendorId1;
                        detail.VendorName1 = x.VendorName1;
                        detail.UnitPrice1 = x.UnitPrice1;
                        detail.Note1 = x.Note1;
                        detail.VendorId2 = x.VendorId2;
                        detail.VendorName2 = x.VendorName2;
                        detail.UnitPrice2 = x.UnitPrice2;
                        detail.Note2 = x.Note2;
                        detail.VendorId3 = x.VendorId3;
                        detail.VendorName3 = x.VendorName3;
                        detail.UnitPrice3 = x.UnitPrice3;
                        detail.Note3 = x.Note3;
                        detail.Checkbox1 = x.Checkbox1;
                        detail.Checkbox2 = x.Checkbox2;
                        detail.Checkbox3 = x.Checkbox3;
                        detail.UpdatedBy = x.UpdatedBy;
                        detail.UpdatedDate = x.UpdatedDate;
                        detail.UpdatedByName = x.UpdatedByName;
                        detail.DisplayOrder = x.DisplayOrder;
                        _PurchaseRecommendDetailRepository.Update(detail);
                    }
                }
            }
            try
            {
                if (request.IsTransferProcess == true)
                {
                    await WorkflowUtilities.Approve(obj, _context, _workflowRepository);
                }
            }
            catch (Exception ex)
            {
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
            }
            return await Commit(_PurchaseRecommendRepository.UnitOfWork);
        }
        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(PurchaseRecommendDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseRecommend(_PurchaseRecommendRepository)) return request.ValidationResult;
            var PurchaseRecommend = new PurchaseRecommend
            {
                Id = request.Id
            };

            //add domain event
            //PurchaseRecommend.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _PurchaseRecommendRepository.Remove(PurchaseRecommend);
            return await Commit(_PurchaseRecommendRepository.UnitOfWork);
        }
    }
}
