using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class PurchaseDiscountValidation<T> : AbstractValidator<T> where T : PurchaseDiscountCommand

    {
        protected readonly IPurchaseDiscountRepository _context;
        private Guid Id;

        public PurchaseDiscountValidation(IPurchaseDiscountRepository context)
        {
            _context = context;
        }
        public PurchaseDiscountValidation(IPurchaseDiscountRepository context, Guid id)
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
    public class PurchaseDiscountAddCommandValidation : PurchaseDiscountValidation<PurchaseDiscountAddCommand>
    {
        public PurchaseDiscountAddCommandValidation(IPurchaseDiscountRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
        }
    }
    public class PurchaseDiscountEditCommandValidation : PurchaseDiscountValidation<PurchaseDiscountEditCommand>
    {
        public PurchaseDiscountEditCommandValidation(IPurchaseDiscountRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
        }
    }

    public class PurchaseDiscountDuplicateCommandValidation : PurchaseDiscountValidation<PurchaseDiscountDuplicateCommand>
    {
        public PurchaseDiscountDuplicateCommandValidation(IPurchaseDiscountRepository context) : base(context)
        {
            ValidateAddCodeUnique();
            ValidateId();
        }
    }

    public class PurchaseDiscountDeleteCommandValidation : PurchaseDiscountValidation<PurchaseDiscountDeleteCommand>
    {
        public PurchaseDiscountDeleteCommandValidation(IPurchaseDiscountRepository context) : base(context)
        {
            ValidateId();
        }
    }

    public class PurchaseDiscountUploadFileCommandValidation : PurchaseDiscountValidation<PurchaseDiscountUploadFileCommand>
    {
        public PurchaseDiscountUploadFileCommandValidation(IPurchaseDiscountRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
