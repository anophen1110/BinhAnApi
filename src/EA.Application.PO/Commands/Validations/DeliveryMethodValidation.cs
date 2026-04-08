using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class DeliveryMethodValidation<T> : AbstractValidator<T> where T : DeliveryMethodCommand

    {
        protected readonly IDeliveryMethodRepository _context;
        private Guid Id;

        public DeliveryMethodValidation(IDeliveryMethodRepository context)
        {
            _context = context;
        }
        public DeliveryMethodValidation(IDeliveryMethodRepository context, Guid id)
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
        protected void ValidateCode()
        {
            RuleFor(c => c.Code)
                .NotEmpty().WithMessage("Please ensure you have entered the code")
                .Length(0, 50).WithMessage("The code must have between 0 and 50 characters");
        }
        protected void ValidateName()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Please ensure you have entered the name")
                .Length(2, 50).WithMessage("The name must have between 2 and 50 characters");
        }
    }
    public class DeliveryMethodAddCommandValidation : DeliveryMethodValidation<DeliveryMethodAddCommand>
    {
        public DeliveryMethodAddCommandValidation(IDeliveryMethodRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
            ValidateCode();
            ValidateName();
        }
    }
    public class DeliveryMethodEditCommandValidation : DeliveryMethodValidation<DeliveryMethodEditCommand>
    {
        public DeliveryMethodEditCommandValidation(IDeliveryMethodRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
            ValidateCode();
            ValidateName();
        }
    }

    public class DeliveryMethodDeleteCommandValidation : DeliveryMethodValidation<DeliveryMethodDeleteCommand>
    {
        public DeliveryMethodDeleteCommandValidation(IDeliveryMethodRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
