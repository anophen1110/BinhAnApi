using EA.NetDevPack.Messaging;
using MediatR;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;

namespace EA.Application.PO.Commands.Handler
{
    internal class AdvanceReimbursementDetailCommandHandler : CommandHandler, 
        IRequestHandler<AdvanceReimbursementDetailAddCommand, ValidationResult>,
        IRequestHandler<AdvanceReimbursementDetailDeleteCommand, ValidationResult>, 
        IRequestHandler<AdvanceReimbursementDetailEditCommand, ValidationResult>
    {
        private readonly IAdvanceReimbursementDetailRepository _AdvanceReimbursementDetailRepository;
        public AdvanceReimbursementDetailCommandHandler(IAdvanceReimbursementDetailRepository AdvanceReimbursementDetailRepository)
        {
            _AdvanceReimbursementDetailRepository = AdvanceReimbursementDetailRepository;
        }
        public void Dispose()
        {
            _AdvanceReimbursementDetailRepository.Dispose();
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(AdvanceReimbursementDetailAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidAdvanceReimbursementDetail(_AdvanceReimbursementDetailRepository)) return request.ValidationResult;
            var AdvanceReimbursementDetail = new AdvanceReimbursementDetail
            {
                AdvanceRequestId = request.AdvanceRequestId,
                AdvanceRequestCode = request.AdvanceRequestCode,
                VendorId = request.VendorId,
                VendorCode = request.VendorCode,
                VendorName = request.VendorName,
                BankId = request.BankId,
                BankCode = request.BankCode,
                BankName = request.BankName,
                AccountNumber = request.AccountNumber,
                AccountName = request.AccountName,
                PaymentMethodId = request.PaymentMethodId,
                PurchaseOrderCode = request.PurchaseOrderCode,
                InvoiceNumber = request.InvoiceNumber,
                InvoiceDate = request.InvoiceDate,
                Description = request.Description,
                AmountAdvance = request.AmountAdvance,
                Amount = request.Amount,
                AmountVariance = request.AmountVariance,
                Note = request.Note,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate,
                CreatedByName = request.CreatedByName,
                UpdatedBy = request.UpdatedBy,
                UpdatedDate = request.UpdatedDate,
                UpdatedByName = request.UpdatedByName,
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
                IntField3 = request.IntField3
            };

            //add domain event
            //AdvanceReimbursementDetail.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _AdvanceReimbursementDetailRepository.Add(AdvanceReimbursementDetail);
            return await Commit(_AdvanceReimbursementDetailRepository.UnitOfWork);
        }   
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(AdvanceReimbursementDetailEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidAdvanceReimbursementDetail(_AdvanceReimbursementDetailRepository)) return request.ValidationResult;
            var AdvanceReimbursementDetail = new AdvanceReimbursementDetail
            {
                AdvanceRequestId = request.AdvanceRequestId,
                AdvanceRequestCode = request.AdvanceRequestCode,
                VendorId = request.VendorId,
                VendorCode = request.VendorCode,
                VendorName = request.VendorName,
                BankId = request.BankId,
                BankCode = request.BankCode,
                BankName = request.BankName,
                AccountNumber = request.AccountNumber,
                AccountName = request.AccountName,
                PaymentMethodId = request.PaymentMethodId,
                PurchaseOrderCode = request.PurchaseOrderCode,
                InvoiceNumber = request.InvoiceNumber,
                InvoiceDate = request.InvoiceDate,
                Description = request.Description,
                AmountAdvance = request.AmountAdvance,
                Amount = request.Amount,
                AmountVariance = request.AmountVariance,
                Note = request.Note,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate,
                CreatedByName = request.CreatedByName,
                UpdatedBy = request.UpdatedBy,
                UpdatedDate = request.UpdatedDate,
                UpdatedByName = request.UpdatedByName,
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
                IntField3 = request.IntField3
            };

            //add domain event
            //AdvanceReimbursementDetail.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _AdvanceReimbursementDetailRepository.Update(AdvanceReimbursementDetail);
            return await Commit(_AdvanceReimbursementDetailRepository.UnitOfWork);
        }
        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(AdvanceReimbursementDetailDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidAdvanceReimbursementDetail(_AdvanceReimbursementDetailRepository)) return request.ValidationResult;
            var AdvanceReimbursementDetail = new AdvanceReimbursementDetail
            {
                Id = request.Id
            };

            //add domain event
            //AdvanceReimbursementDetail.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _AdvanceReimbursementDetailRepository.Remove(AdvanceReimbursementDetail);
            return await Commit(_AdvanceReimbursementDetailRepository.UnitOfWork);
        }
    }
}
