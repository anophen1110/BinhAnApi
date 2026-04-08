using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class ReturnOrderValidation<T> : AbstractValidator<T> where T : ReturnOrderCommand

    {
        protected readonly IReturnOrderRepository _context;
        private Guid Id;

        public ReturnOrderValidation(IReturnOrderRepository context)
        {
            _context = context;
        }
        public ReturnOrderValidation(IReturnOrderRepository context, Guid id)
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
    public class ReturnOrderAddCommandValidation : ReturnOrderValidation<ReturnOrderAddCommand>
    {
        public ReturnOrderAddCommandValidation(IReturnOrderRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
        }
    }
    public class ReturnOrderEditCommandValidation : ReturnOrderValidation<ReturnOrderEditCommand>
    {
        public ReturnOrderEditCommandValidation(IReturnOrderRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
        }
    }

    public class ReturnOrderDuplicateCommandValidation : ReturnOrderValidation<ReturnOrderDuplicateCommand>
    {
        public ReturnOrderDuplicateCommandValidation(IReturnOrderRepository context) : base(context)
        {
            ValidateAddCodeUnique();
            ValidateId();
        }
    }

    public class ReturnOrderDeleteCommandValidation : ReturnOrderValidation<ReturnOrderDeleteCommand>
    {
        public ReturnOrderDeleteCommandValidation(IReturnOrderRepository context) : base(context)
        {
            ValidateId();
        }
    }

    public class ReturnOrderUploadFileCommandValidation : ReturnOrderValidation<ReturnOrderUploadFileCommand>
    {
        public ReturnOrderUploadFileCommandValidation(IReturnOrderRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
