using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class ReasonReturnValidation<T> : AbstractValidator<T> where T : ReasonReturnCommand

    {
        protected readonly IReasonReturnRepository _context;
        private Guid Id;

        public ReasonReturnValidation(IReasonReturnRepository context)
        {
            _context = context;
        }
        public ReasonReturnValidation(IReasonReturnRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }

        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }
    }
    public class ReasonReturnAddCommandValidation : ReasonReturnValidation<ReasonReturnAddCommand>
    {
        public ReasonReturnAddCommandValidation(IReasonReturnRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class ReasonReturnEditCommandValidation : ReasonReturnValidation<ReasonReturnEditCommand>
    {
        public ReasonReturnEditCommandValidation(IReasonReturnRepository context, Guid id) : base(context, id)
        {
            ValidateId();
        }
    }

    public class ReasonReturnDeleteCommandValidation : ReasonReturnValidation<ReasonReturnDeleteCommand>
    {
        public ReasonReturnDeleteCommandValidation(IReasonReturnRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
