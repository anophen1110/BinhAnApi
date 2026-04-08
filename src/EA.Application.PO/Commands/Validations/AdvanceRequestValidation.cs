using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class AdvanceRequestValidation<T> : AbstractValidator<T> where T : AdvanceRequestCommand

    {
        protected readonly IAdvanceRequestRepository _context;

        public AdvanceRequestValidation(IAdvanceRequestRepository context)
        {
            _context = context;
        }
        public AdvanceRequestValidation()
        {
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
      /*  private bool IsEditUnique(string code)
        {
            var model = _context.GetByCode(code).Result;

            if (model == null || model.Id == Id)
            {
                return true;
            }

            return false;
        }*/
        /*protected void ValidateEditCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsEditUnique).WithMessage("Code already exists");
        }*/

        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }

    }
    public class AdvanceRequestAddCommandValidation : AdvanceRequestValidation<AdvanceRequestAddCommand>
    {
        public AdvanceRequestAddCommandValidation(IAdvanceRequestRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
        }
    }
    public class AdvanceRequestEditCommandValidation : AdvanceRequestValidation<AdvanceRequestEditCommand>
    {
        public AdvanceRequestEditCommandValidation(IAdvanceRequestRepository context) : base(context)
        {
            ValidateId();
        }
    }

    public class AdvanceRequestDeleteCommandValidation : AdvanceRequestValidation<AdvanceRequestDeleteCommand>
    {
        public AdvanceRequestDeleteCommandValidation(IAdvanceRequestRepository context) : base(context)
        {
            ValidateId();
        }
    }

    public class AdvanceRequestUploadFileCommandValidation : AdvanceRequestValidation<AdvanceRequestUploadFileCommand>
    {
        public AdvanceRequestUploadFileCommandValidation(IAdvanceRequestRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
