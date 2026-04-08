using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class PurchaseOrderValidation<T> : AbstractValidator<T> where T : PurchaseOrderCommand

    {
        protected readonly IPurchaseOrderRepository _context;
        private Guid Id;

        public PurchaseOrderValidation(IPurchaseOrderRepository context)
        {
            _context = context;
        }
        public PurchaseOrderValidation(IPurchaseOrderRepository context, Guid id)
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
    public class PurchaseOrderAddCommandValidation : PurchaseOrderValidation<PurchaseOrderAddCommand>
    {
        public PurchaseOrderAddCommandValidation(IPurchaseOrderRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
        }
    }
    public class PurchaseOrderEditCommandValidation : PurchaseOrderValidation<PurchaseOrderEditCommand>
    {
        public PurchaseOrderEditCommandValidation(IPurchaseOrderRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
        }
    }

    public class PurchaseOrderDeleteCommandValidation : PurchaseOrderValidation<PurchaseOrderDeleteCommand>
    {
        public PurchaseOrderDeleteCommandValidation(IPurchaseOrderRepository context) : base(context)
        {
            ValidateId();
        }
    }

    public class PurchaseOrderUploadFileCommandValidation : PurchaseOrderValidation<PurchaseOrderUploadFileCommand>
    {
        public PurchaseOrderUploadFileCommandValidation(IPurchaseOrderRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
