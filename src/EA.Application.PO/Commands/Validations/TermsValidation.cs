using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class TermsValidation<T> : AbstractValidator<T> where T : TermsCommand

    {
        protected readonly ITermsRepository _context;
        private Guid Id;

        public TermsValidation(ITermsRepository context)
        {
            _context = context;
        }
        public TermsValidation(ITermsRepository context, Guid id)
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
        protected void ValidateDeleteBeingUsed()
        {
            RuleFor(x => x.Id).Must(id => _context.IsNotBeingUsed(id).Result).WithMessage("In use, cannot be deleted");
        }
    }
    public class TermsAddCommandValidation : TermsValidation<TermsAddCommand>
    {
        public TermsAddCommandValidation(ITermsRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
        }
    }
    public class TermsEditCommandValidation : TermsValidation<TermsEditCommand>
    {
        public TermsEditCommandValidation(ITermsRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
        }
    }

    public class TermsDeleteCommandValidation : TermsValidation<TermsDeleteCommand>
    {
        public TermsDeleteCommandValidation(ITermsRepository context) : base(context)
        {
            ValidateId();
            ValidateDeleteBeingUsed();
        }
    }

}
