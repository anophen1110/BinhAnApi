using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class RequestAquoteValidation<T> : AbstractValidator<T> where T : RequestAquoteCommand

    {
        protected readonly IRequestAquoteRepository _context;
        private Guid Id;

        public RequestAquoteValidation(IRequestAquoteRepository context)
        {
            _context = context;
        }
        public RequestAquoteValidation(IRequestAquoteRepository context, Guid id)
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
    public class RequestAquoteAddCommandValidation : RequestAquoteValidation<RequestAquoteAddCommand>
    {
        public RequestAquoteAddCommandValidation(IRequestAquoteRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
        }
    }
    public class RequestAquoteEditCommandValidation : RequestAquoteValidation<RequestAquoteEditCommand>
    {
        public RequestAquoteEditCommandValidation(IRequestAquoteRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
        }
    }

    public class RequestAquoteDeleteCommandValidation : RequestAquoteValidation<RequestAquoteDeleteCommand>
    {
        public RequestAquoteDeleteCommandValidation(IRequestAquoteRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
