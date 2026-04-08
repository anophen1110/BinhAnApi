using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class PurchaseRequestValidation<T> : AbstractValidator<T> where T : PurchaseRequestCommand

    {
        protected readonly IPurchaseRequestRepository _context;
        private Guid Id;

        public PurchaseRequestValidation(IPurchaseRequestRepository context)
        {
            _context = context;
        }
        public PurchaseRequestValidation(IPurchaseRequestRepository context, Guid id)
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
    public class PurchaseRequestAddCommandValidation : PurchaseRequestValidation<PurchaseRequestAddCommand>
    {
        public PurchaseRequestAddCommandValidation(IPurchaseRequestRepository context) : base(context)
        {
            ValidateAddCodeUnique();
            ValidateId();
        }
    }
    public class PurchaseRequestDuplicateCommandValidation : PurchaseRequestValidation<PurchaseRequestDuplicateCommand>
    {
        public PurchaseRequestDuplicateCommandValidation(IPurchaseRequestRepository context) : base(context)
        {
            ValidateAddCodeUnique();
            ValidateId();
        }
    }
    public class PurchaseRequestEditCommandValidation : PurchaseRequestValidation<PurchaseRequestEditCommand>
    {
        public PurchaseRequestEditCommandValidation(IPurchaseRequestRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
        }
    }

    public class PurchaseRequestDeleteCommandValidation : PurchaseRequestValidation<PurchaseRequestDeleteCommand>
    {
        public PurchaseRequestDeleteCommandValidation(IPurchaseRequestRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class PurchaseRequestAddExtCommandValidation : AbstractValidator<PurchaseRequestAddExtCommand>
    {
        protected readonly IPurchaseRequestRepository _context;
        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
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
        protected void ValidateAddCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsAddUnique).WithMessage("requestNumber AlreadyExists");
        }
        public PurchaseRequestAddExtCommandValidation(IPurchaseRequestRepository context)
        {
            _context = context;
            ValidateAddCodeUnique();
            ValidateId();
        }
    }
    public class PurchaseRequestUploadFileCommandValidation : PurchaseRequestValidation<PurchaseRequestUploadFileCommand>
    {
        public PurchaseRequestUploadFileCommandValidation(IPurchaseRequestRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
