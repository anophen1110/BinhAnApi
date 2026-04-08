using EA.NetDevPack.Messaging;
using MediatR;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Application.PO.Utilities;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;

namespace EA.Application.PO.Commands.Handler
{
    internal class AdvanceReimbursementCommandHandler : CommandHandler,
        IRequestHandler<AdvanceReimbursementAddCommand, ValidationResult>,
        IRequestHandler<AdvanceReimbursementDeleteCommand, ValidationResult>,
        IRequestHandler<AdvanceReimbursementEditCommand, ValidationResult>,
        IRequestHandler<AdvanceReimbursementStatusCommand, ValidationResult>
    {
        private readonly IAdvanceReimbursementRepository _AdvanceReimbursementRepository;
        private readonly IAdvanceReimbursementDetailRepository _AdvanceReimbursementDetailRepository;
        private readonly IAdvanceRequestRepository _AdvanceRequestRepository;
        private readonly IAdvanceRequestDetailRepository _AdvanceRequestDetailRepository;
        private readonly ISyntaxCodeRepository _syntaxCodeRepository;
        private readonly IWorkflowRepository _workflowRepository;
        private readonly IContextUser _context;
        public AdvanceReimbursementCommandHandler(
            IAdvanceReimbursementRepository AdvanceReimbursementRepository,
            IAdvanceReimbursementDetailRepository AdvanceReimbursementDetailRepository,
            IAdvanceRequestRepository advanceRequestRepository,
            IAdvanceRequestDetailRepository advanceRequestDetailRepository,
            ISyntaxCodeRepository syntaxCodeRepository,
            IWorkflowRepository workflowRepository,
            IContextUser context)
        {
            _AdvanceReimbursementRepository = AdvanceReimbursementRepository;
            _AdvanceReimbursementDetailRepository = AdvanceReimbursementDetailRepository;
            _AdvanceRequestRepository = advanceRequestRepository;
            _AdvanceRequestDetailRepository = advanceRequestDetailRepository;
            _syntaxCodeRepository = syntaxCodeRepository;
            _workflowRepository = workflowRepository;
            _context = context;
        }
        public void Dispose()
        {
            _AdvanceReimbursementRepository.Dispose();
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(AdvanceReimbursementAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidAdvanceReimbursement(_AdvanceReimbursementRepository)) return request.ValidationResult;
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var create = _context.GetUserId();
            var createdDate = DateTime.Now;
            var createdName = _context.UserClaims.FullName;
            List<AdvanceReimbursementDetail> listAdd = new List<AdvanceReimbursementDetail>();
            if (request.Detail?.Count > 0)
            {
                var i = 1;
                foreach (var x in request.Detail)
                {
                    listAdd.Add(new AdvanceReimbursementDetail()
                    {
                        Id = x.Id,
                        AdvanceReimbursementId = x.AdvanceReimbursementId,
                        AdvanceRequestId = x.AdvanceRequestId,
                        AdvanceRequestCode = x.AdvanceRequestCode,
                        AdvanceRequestDetailId = x.AdvanceRequestDetailId,
                        VendorId = x.VendorId,
                        VendorCode = x.VendorCode,
                        VendorName = x.VendorName,
                        BankId = x.BankId,
                        BankCode = x.BankCode,
                        BankName = x.BankName,
                        AccountNumber = x.AccountNumber,
                        AccountName = x.AccountName,
                        PaymentMethodId = x.PaymentMethodId,
                        PaymentMethodName = x.PaymentMethodName,
                        PurchaseOrderCode = x.PurchaseOrderCode,
                        InvoiceNumber = x.InvoiceNumber,
                        InvoiceDate = x.InvoiceDate,
                        Description = x.Description,
                        AmountAdvance = x.AmountAdvance,
                        Amount = x.Amount,
                        AmountVariance = x.AmountVariance,
                        Note = x.Note,
                        CreatedBy = create,
                        CreatedDate = createdDate,
                        CreatedByName = createdName,
                        UpdatedBy = create,
                        UpdatedDate = createdDate,
                        UpdatedByName = createdName,
                        TextField1 = x.TextField1,
                        TextField2 = x.TextField2,
                        TextField3 = x.TextField3,
                        TextField4 = x.TextField4,
                        TextField5 = x.TextField5,
                        TextField6 = x.TextField6,
                        TextField7 = x.TextField7,
                        TextField8 = x.TextField8,
                        TextField9 = x.TextField9,
                        TextField10 = x.TextField10,
                        DecimalField1 = x.DecimalField1,
                        DecimalField2 = x.DecimalField2,
                        DecimalField3 = x.DecimalField3,
                        DecimalField4 = x.DecimalField4,
                        DecimalField5 = x.DecimalField5,
                        IntField1 = x.IntField1,
                        IntField2 = x.IntField2,
                        IntField3 = x.IntField3,
                        DisplayOrder = i,
                    });
                    i++;
                }
            }
            var AdvanceReimbursement = new AdvanceReimbursement
            {
                Id = request.Id,
                OrganizationId = organizationId,
                Code = request.Code,
                EmployeeId = request.EmployeeId,
                EmployeeCode = request.EmployeeCode,
                EmployeeName = request.EmployeeName,
                CurrencyCode = request.CurrencyCode,
                ExchangeRate = request.ExchangeRate,
                Calculation = request.Calculation,
                AmountAdvance = request.AmountAdvance,
                Date = request.Date,
                Amount = request.Amount,
                Description = request.Description,
                Note = request.Note,
                Status = request.Status,
                CreatedBy = create,
                CreatedDate = createdDate,
                CreatedByName = createdName,
                UpdatedBy = create,
                UpdatedDate = createdDate,
                UpdatedByName = createdName,
                File = request.File,
                CurrentProcessCode = request.CurrentProcessCode,
                CurrentProcessName = request.CurrentProcessName,
                Approver = request.Approver,
                ApproverId = request.ApproverId,
                WatcherId = request.WatcherId,
                TextField1 = request.TextField1,
                TextField2 = request.TextField2,
                TextField3 = request.TextField3,
                TextField4 = request.TextField4,
                TextField5 = request.TextField5,
                TextField6 = request.TextField6,
                TextField7 = request.TextField7,
                TextField8 = request.TextField8,
                TextField9 = request.TextField9,
                TextField10 = request.TextField10,
                DecimalField1 = request.DecimalField1,
                DecimalField2 = request.DecimalField2,
                DecimalField3 = request.DecimalField3,
                DecimalField4 = request.DecimalField4,
                DecimalField5 = request.DecimalField5,
                IntField1 = request.IntField1,
                IntField2 = request.IntField2,
                IntField3 = request.IntField3,
                BitField1 = request.BitField1,
                BitField2 = request.BitField2,
                BitField3 = request.BitField3,
                AdvanceReimbursementDetails = listAdd
            };
            _AdvanceReimbursementRepository.Add(AdvanceReimbursement);
            var result = await Commit(_AdvanceReimbursementRepository.UnitOfWork);
            if (!result.IsValid) return result;
            var advanceRequestDetail = await _AdvanceRequestDetailRepository.GetById(request.Detail.Where(x => x.AdvanceRequestDetailId is not null).Select(x => (Guid)x.AdvanceRequestDetailId).ToList());
            if (advanceRequestDetail.Count() > 0)
            {
                foreach (var o in advanceRequestDetail)
                {
                    o.Status = 2;
                }
                _AdvanceRequestDetailRepository.Update(advanceRequestDetail);
                await Commit(_AdvanceRequestDetailRepository.UnitOfWork);

                var listEditAdvanceRequest = new List<AdvanceRequest>();
                var advanceRequestDetailAll = await _AdvanceRequestDetailRepository.GetByParentId(advanceRequestDetail.Select(x=>(Guid)x.AdvanceRequestId).ToList());
                if (advanceRequestDetailAll.Count() > 0)
                {
                    var advanceRequest = await _AdvanceRequestRepository.GetById(advanceRequestDetailAll.Select(x => (Guid)x.AdvanceRequestId).ToList());
                    foreach (var o in advanceRequest)
                    {
                        if (advanceRequestDetailAll.Where(x => x.AdvanceRequestId == o.Id && (x.Status??0)==0).Count()==0)
                        {
                            o.Complete = 2;
                        }
                        else if(advanceRequestDetailAll.Where(x => x.AdvanceRequestId == o.Id && (x.Status ?? 0) == 1).Count()>0)
                        {
                            o.Complete = 1;
                        }
                        else
                        {
                            o.Complete = 0;
                        }
                        listEditAdvanceRequest.Add(o);
                    }
                    if (listEditAdvanceRequest.Count()>0)
                    {
                        _AdvanceRequestRepository.Update(listEditAdvanceRequest);
                        await Commit(_AdvanceRequestRepository.UnitOfWork);
                    }
                }
            }
            try
            {
                if (request.HasWorkflow == true)
                {
                    await WorkflowUtilities.Initialize(AdvanceReimbursement, ResourceCodeDefine.HoanUng, request.IsTransferProcess, _context, _workflowRepository);
                }
            }
            catch (Exception ex)
            {
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
            }
            return result;
        }
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(AdvanceReimbursementEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidAdvanceReimbursement(_AdvanceReimbursementRepository)) return request.ValidationResult;
            var create = _context.GetUserId();
            var createdDate = DateTime.Now;
            var createdName = _context.UserClaims.FullName;
            var item = await _AdvanceReimbursementRepository.GetById(request.Id);

            List<AdvanceReimbursementDetail> listAdd = new List<AdvanceReimbursementDetail>();
            List<AdvanceReimbursementDetail> listEdit = new List<AdvanceReimbursementDetail>();
            List<AdvanceReimbursementDetail> listDelete = new List<AdvanceReimbursementDetail>();
            if (request.Detail?.Count > 0)
            {
                var litDelete = item.AdvanceReimbursementDetails.Where(x => request?.Detail.Select(f => f.Id).Contains(x.Id) == false);
                if (litDelete.Count() > 0)
                {
                    listDelete.AddRange(litDelete);
                    _AdvanceReimbursementDetailRepository.Remove(litDelete);
                }
                var i = 1;
                foreach (var x in request.Detail)
                {
                    var data = item.AdvanceReimbursementDetails.Where(f => f.Id == x.Id).SingleOrDefault();
                    if (data is null)
                    {
                        listAdd.Add(new AdvanceReimbursementDetail()
                        {
                            Id = x.Id,
                            AdvanceReimbursementId = x.AdvanceReimbursementId,
                            AdvanceRequestId = x.AdvanceRequestId,
                            AdvanceRequestCode = x.AdvanceRequestCode,
                            AdvanceRequestDetailId = x.AdvanceRequestDetailId,
                            VendorId = x.VendorId,
                            VendorCode = x.VendorCode,
                            VendorName = x.VendorName,
                            BankId = x.BankId,
                            BankCode = x.BankCode,
                            BankName = x.BankName,
                            AccountNumber = x.AccountNumber,
                            AccountName = x.AccountName,
                            PaymentMethodId = x.PaymentMethodId,
                            PaymentMethodName = x.PaymentMethodName,
                            PurchaseOrderCode = x.PurchaseOrderCode,
                            InvoiceNumber = x.InvoiceNumber,
                            InvoiceDate = x.InvoiceDate,
                            Description = x.Description,
                            AmountAdvance = x.AmountAdvance,
                            Amount = x.Amount,
                            AmountVariance = x.AmountVariance,
                            Note = x.Note,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createdName,
                            UpdatedBy = create,
                            UpdatedDate = createdDate,
                            UpdatedByName = createdName,
                            TextField1 = x.TextField1,
                            TextField2 = x.TextField2,
                            TextField3 = x.TextField3,
                            TextField4 = x.TextField4,
                            TextField5 = x.TextField5,
                            TextField6 = x.TextField6,
                            TextField7 = x.TextField7,
                            TextField8 = x.TextField8,
                            TextField9 = x.TextField9,
                            TextField10 = x.TextField10,
                            DecimalField1 = x.DecimalField1,
                            DecimalField2 = x.DecimalField2,
                            DecimalField3 = x.DecimalField3,
                            DecimalField4 = x.DecimalField4,
                            DecimalField5 = x.DecimalField5,
                            IntField1 = x.IntField1,
                            IntField2 = x.IntField2,
                            IntField3 = x.IntField3,
                            DisplayOrder = i,
                        });
                    }
                    else
                    {
                        data.InvoiceNumber = x.InvoiceNumber;
                        data.InvoiceDate = x.InvoiceDate;
                        data.Description = x.Description;
                        data.AmountAdvance = x.AmountAdvance;
                        data.Amount = x.Amount;
                        data.AmountVariance = x.AmountVariance;
                        data.Note = x.Note;
                        data.UpdatedBy = create;
                        data.UpdatedByName = createdName;
                        data.UpdatedDate = createdDate;
                        data.TextField1 = x.TextField1;
                        data.TextField2 = x.TextField2;
                        data.TextField3 = x.TextField3;
                        data.TextField4 = x.TextField4;
                        data.TextField5 = x.TextField5;
                        data.TextField6 = x.TextField6;
                        data.TextField7 = x.TextField7;
                        data.TextField8 = x.TextField8;
                        data.TextField9 = x.TextField9;
                        data.TextField10 = x.TextField10;
                        data.DecimalField1 = x.DecimalField1;
                        data.DecimalField2 = x.DecimalField2;
                        data.DecimalField3 = x.DecimalField3;
                        data.DecimalField4 = x.DecimalField4;
                        data.DecimalField5 = x.DecimalField5;
                        data.IntField1 = x.IntField1;
                        data.IntField2 = x.IntField2;
                        data.IntField3 = x.IntField3;
                        data.DisplayOrder = i;
                        listEdit.Add(data);
                    }
                    i++;
                }
            }
            if (listAdd.Count > 0)
            {
                _AdvanceReimbursementDetailRepository.Add(listAdd);
            }
            if (listEdit.Count > 0)
            {
                _AdvanceReimbursementDetailRepository.Update(listEdit);
            }
            item.Code = request.Code;
            item.EmployeeId = request.EmployeeId;
            item.EmployeeCode = request.EmployeeCode;
            item.EmployeeName = request.EmployeeName;
            item.CurrencyCode = request.CurrencyCode;
            item.ExchangeRate = request.ExchangeRate;
            item.Calculation = request.Calculation;
            item.AmountAdvance = request.AmountAdvance;
            item.Date = request.Date;
            item.Amount = request.Amount;
            item.Description = request.Description;
            item.Note = request.Note;
            item.Status = request.Status;
            item.UpdatedBy = request.UpdatedBy;
            item.UpdatedDate = request.UpdatedDate;
            item.UpdatedByName = request.UpdatedByName;
            item.File = request.File;
            item.CurrentProcessCode = request.CurrentProcessCode;
            item.CurrentProcessName = request.CurrentProcessName;
            item.Approver = request.Approver;
            item.ApproverId = request.ApproverId;
            item.WatcherId = request.WatcherId;
            item.TextField1 = request.TextField1;
            item.TextField2 = request.TextField2;
            item.TextField3 = request.TextField3;
            item.TextField4 = request.TextField4;
            item.TextField5 = request.TextField5;
            item.TextField6 = request.TextField6;
            item.TextField7 = request.TextField7;
            item.TextField8 = request.TextField8;
            item.TextField9 = request.TextField9;
            item.TextField10 = request.TextField10;
            item.DecimalField1 = request.DecimalField1;
            item.DecimalField2 = request.DecimalField2;
            item.DecimalField3 = request.DecimalField3;
            item.DecimalField4 = request.DecimalField4;
            item.DecimalField5 = request.DecimalField5;
            item.IntField1 = request.IntField1;
            item.IntField2 = request.IntField2;
            item.IntField3 = request.IntField3;
            item.BitField1 = request.BitField1;
            item.BitField2 = request.BitField2;
            item.BitField3 = request.BitField3;
            item.AdvanceReimbursementDetails = null;
            _AdvanceReimbursementRepository.Update(item);
            var result = await Commit(_AdvanceReimbursementRepository.UnitOfWork);
            if (!result.IsValid) return result;
            var advanceRequestDetail = await _AdvanceRequestDetailRepository.GetById(listDelete.Where(x => x.AdvanceRequestDetailId is not null).Select(x => (Guid)x.AdvanceRequestDetailId).ToList());
            if (advanceRequestDetail.Count() > 0)
            {
                foreach (var o in advanceRequestDetail)
                {
                    o.Status = 0;
                }
                _AdvanceRequestDetailRepository.Update(advanceRequestDetail);
                await Commit(_AdvanceRequestDetailRepository.UnitOfWork);

                var listEditAdvanceRequest = new List<AdvanceRequest>();
                var advanceRequestDetailAll = await _AdvanceRequestDetailRepository.GetByParentId(advanceRequestDetail.Select(x => (Guid)x.AdvanceRequestId).ToList());
                if (advanceRequestDetailAll.Count() > 0)
                {
                    var advanceRequest = await _AdvanceRequestRepository.GetById(advanceRequestDetailAll.Select(x => (Guid)x.AdvanceRequestId).ToList());
                    foreach (var o in advanceRequest)
                    {
                        if (advanceRequestDetailAll.Where(x => x.AdvanceRequestId == o.Id && (x.Status ?? 0) == 0).Count() == 0)
                        {
                            o.Complete = 2;
                        }
                        else if (advanceRequestDetailAll.Where(x => x.AdvanceRequestId == o.Id && (x.Status ?? 0) == 1).Count() > 0)
                        {
                            o.Complete = 1;
                        }
                        else
                        {
                            o.Complete = 0;
                        }
                        listEditAdvanceRequest.Add(o);
                    }
                    if (listEditAdvanceRequest.Count() > 0)
                    {
                        _AdvanceRequestRepository.Update(listEditAdvanceRequest);
                        await Commit(_AdvanceRequestRepository.UnitOfWork);
                    }
                }
            }
            try
            {
                if (request.IsTransferProcess == true)
                {
                    await WorkflowUtilities.Approve(item, _context, _workflowRepository);
                }
            }
            catch (Exception ex)
            {
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
            }

            return result;
        }
        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(AdvanceReimbursementDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidAdvanceReimbursement(_AdvanceReimbursementRepository)) return request.ValidationResult;
            var AdvanceReimbursement = new AdvanceReimbursement
            {
                Id = request.Id
            };

            _AdvanceReimbursementRepository.Remove(AdvanceReimbursement);
            var advanceReimbursementDetail = await _AdvanceReimbursementDetailRepository.GetByParentId(request.Id);
            if (advanceReimbursementDetail is not null)
            {
                var advanceRequestDetail = await _AdvanceRequestDetailRepository.GetById(advanceReimbursementDetail.Where(x => x.AdvanceRequestDetailId is not null).Select(x => (Guid)x.AdvanceRequestDetailId).ToList());
                if (advanceRequestDetail.Count() > 0)
                {
                    foreach (var o in advanceRequestDetail)
                    {
                        o.Status = 0;
                    }
                    _AdvanceRequestDetailRepository.Update(advanceRequestDetail);
                    await Commit(_AdvanceRequestDetailRepository.UnitOfWork);

                    var listEditAdvanceRequest = new List<AdvanceRequest>();
                    var advanceRequestDetailAll = await _AdvanceRequestDetailRepository.GetByParentId(advanceRequestDetail.Select(x => (Guid)x.AdvanceRequestId).ToList());
                    if (advanceRequestDetailAll.Count() > 0)
                    {
                        var advanceRequest = await _AdvanceRequestRepository.GetById(advanceRequestDetailAll.Select(x => (Guid)x.AdvanceRequestId).ToList());
                        foreach (var o in advanceRequest)
                        {
                            if (advanceRequestDetailAll.Where(x => x.AdvanceRequestId == o.Id && (x.Status ?? 0) == 0).Count() == 0)
                            {
                                o.Complete = 2;
                            }
                            else if (advanceRequestDetailAll.Where(x => x.AdvanceRequestId == o.Id && (x.Status ?? 0) == 1).Count() > 0)
                            {
                                o.Complete = 1;
                            }
                            else
                            {
                                o.Complete = 0;
                            }
                            listEditAdvanceRequest.Add(o);
                        }
                        if (listEditAdvanceRequest.Count() > 0)
                        {
                            _AdvanceRequestRepository.Update(listEditAdvanceRequest);
                            await Commit(_AdvanceRequestRepository.UnitOfWork);
                        }
                    }
                }
            }
            
            return await Commit(_AdvanceReimbursementRepository.UnitOfWork);
        }
        /// <summary>
        /// Cập nhật trạng thái
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(AdvanceReimbursementStatusCommand request, CancellationToken cancellationToken)
        {
            var item = await _AdvanceReimbursementRepository.GetById(request.Id);
            if (item is not null)
            {
                item.Status = request.Status;
                _AdvanceReimbursementRepository.Update(item);
            }
            return await Commit(_AdvanceReimbursementRepository.UnitOfWork);
        }
    }
}
