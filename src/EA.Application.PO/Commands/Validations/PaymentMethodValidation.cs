using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class PaymentMethodValidation<T> : AbstractValidator<T> where T : PaymentMethodCommand

    {
        protected readonly IPaymentMethodRepository _context;
        private Guid Id;
        public PaymentMethodValidation(IPaymentMethodRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }
        public PaymentMethodValidation(IPaymentMethodRepository context)
        {
            _context = context;
        }

        protected void ValidateAddCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsAddUnique).WithMessage("Code already exists");
        }

        private bool IsAddUnique(string? code)
        {
            return !_context.CheckExist(code, null).Result;
        }
        protected void ValidateEditCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsEditUnique).WithMessage("Code already exists");
        }
        private bool IsEditUnique(string? code)
        {
            return !_context.CheckExist(code, Id).Result;
        }
        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty).WithMessage("Please ensure you have entered the Id");
        }
      
        protected void ValidateDisplayOrder()
        {
            RuleFor(c => c.DisplayOrder)
                      .NotNull().WithMessage("Please ensure you have entered the displayOrder");
        }
        protected void ValidateDeleteBeingUsed()
        {
            RuleFor(x => x.Id).Must(id => _context.IsNotBeingUsed(id).Result).WithMessage("In use, cannot be deleted");
        }
    }
    public class PaymentMethodAddCommandValidation : PaymentMethodValidation<PaymentMethodAddCommand>
    {
        public PaymentMethodAddCommandValidation(IPaymentMethodRepository context) : base(context)
        {
            ValidateId();
            ValidateDisplayOrder();
            ValidateAddCodeUnique();
        }
    }
    public class PaymentMethodEditCommandValidation : PaymentMethodValidation<PaymentMethodEditCommand>
    {
        public PaymentMethodEditCommandValidation(IPaymentMethodRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
            ValidateDisplayOrder();
        }
    }

    public class PaymentMethodDeleteCommandValidation : PaymentMethodValidation<PaymentMethodDeleteCommand>
    {
        public PaymentMethodDeleteCommandValidation(IPaymentMethodRepository context) : base(context)
        {
            ValidateId();
            ValidateDeleteBeingUsed();
        }
    }

}
