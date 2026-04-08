using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class PaymentRequestValidation<T> : AbstractValidator<T> where T : PaymentRequestCommand

    {
        protected readonly IPaymentRequestRepository _context;
        private Guid Id;

        public PaymentRequestValidation(IPaymentRequestRepository context)
        {
            _context = context;
        }
        public PaymentRequestValidation(IPaymentRequestRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }
        protected void ValidateAddCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsAddUnique).WithMessage("Code already exists");
        }

        private bool IsAddUnique(string code)
        {
            var model = _context.GetByCode(code).Result;

            if (model == null)
            {
                return true;
            }

            return false;
        }
        private bool IsEditUnique(string code)
        {
            var model = _context.GetByCode(code).Result;

            if (model == null || model.Id == Id)
            {
                return true;
            }

            return false;
        }
        protected void ValidateEditCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsEditUnique).WithMessage("Code already exists");
        }

        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }
    }
    public class PaymentRequestAddCommandValidation : PaymentRequestValidation<PaymentRequestAddCommand>
    {
        public PaymentRequestAddCommandValidation(IPaymentRequestRepository context) : base(context)
        {
            ValidateAddCodeUnique();
            ValidateId();
        }
    }

    public class PaymentRequestEditCommandValidation : PaymentRequestValidation<PaymentRequestEditCommand>
    {
        public PaymentRequestEditCommandValidation(IPaymentRequestRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
        }
    }

    public class PaymentRequestDeleteCommandValidation : PaymentRequestValidation<PaymentRequestDeleteCommand>
    {
        public PaymentRequestDeleteCommandValidation(IPaymentRequestRepository context) : base(context)
        {
            ValidateId();
        }
    }

    public class PaymentRequestUploadFileCommandValidation : PaymentRequestValidation<PaymentRequestUploadFileCommand>
    {
        public PaymentRequestUploadFileCommandValidation(IPaymentRequestRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
