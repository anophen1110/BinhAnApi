using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class PaymentInfomationValidation<T> : AbstractValidator<T> where T : PaymentInfomationCommand

    {
        protected readonly IPaymentInfomationRepository _context;
        private Guid Id;

        public PaymentInfomationValidation(IPaymentInfomationRepository context)
        {
            _context = context;
        }
        public PaymentInfomationValidation(IPaymentInfomationRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }

        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }
    }

    public class PaymentInfomationDeleteCommandValidation : PaymentInfomationValidation<PaymentInfomationDeleteCommand>
    {
        public PaymentInfomationDeleteCommandValidation(IPaymentInfomationRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
