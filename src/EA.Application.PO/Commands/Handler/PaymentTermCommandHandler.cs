using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class PaymentTermCommandHandler : CommandHandler, IRequestHandler<AddPaymentTermCommand, ValidationResult>, IRequestHandler<DeletePaymentTermCommand, ValidationResult>, IRequestHandler<EditPaymentTermCommand, ValidationResult>
    {
        private readonly IPaymentTermRepository _paymentTermRepository;
        private readonly IContextUser _context;

        public PaymentTermCommandHandler(IContextUser contextUser, IPaymentTermRepository paymentTermRepository)
        {
            _context = contextUser;
            _paymentTermRepository = paymentTermRepository;
        }
        public void Dispose()
        {
            _paymentTermRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(AddPaymentTermCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_paymentTermRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var PaymentTerm = new PaymentTerm
            {
                Id = request.Id,
                OrganizationId= request.OrganizationId,
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Day = request.Day,
                Percent = request.Percent,
                Value = request.Value,
                Status = request.Status,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,
            };

            _paymentTermRepository.Add(PaymentTerm);

            return await Commit(_paymentTermRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(DeletePaymentTermCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_paymentTermRepository)) return request.ValidationResult;
            var PaymentTerm = new PaymentTerm
            {
                Id = request.Id
            };

            _paymentTermRepository.Remove(PaymentTerm);
            return await Commit(_paymentTermRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(EditPaymentTermCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_paymentTermRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var paymentTerm = await _paymentTermRepository.GetById(request.Id);
            paymentTerm.Code = request.Code;
            paymentTerm.Name = request.Name;
            paymentTerm.Description = request.Description;
            paymentTerm.Day = request.Day;
            paymentTerm.Percent = request.Percent;
            paymentTerm.Value = request.Value;
            paymentTerm.Status = request.Status;
            paymentTerm.UpdatedDate = updatedDate;
            paymentTerm.UpdatedBy = updatedBy;
            paymentTerm.UpdatedByName = updateName;

            _paymentTermRepository.Update(paymentTerm);

            return await Commit(_paymentTermRepository.UnitOfWork);
        }
    }
}
