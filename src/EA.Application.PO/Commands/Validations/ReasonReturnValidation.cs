using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class ReasonImportValidation<T> : AbstractValidator<T> where T : ReasonImportCommand

    {
        protected readonly IReasonImportRepository _context;
        private Guid Id;

        public ReasonImportValidation(IReasonImportRepository context)
        {
            _context = context;
        }
        public ReasonImportValidation(IReasonImportRepository context, Guid id)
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
    public class ReasonImportAddCommandValidation : ReasonImportValidation<ReasonImportAddCommand>
    {
        public ReasonImportAddCommandValidation(IReasonImportRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class ReasonImportEditCommandValidation : ReasonImportValidation<ReasonImportEditCommand>
    {
        public ReasonImportEditCommandValidation(IReasonImportRepository context, Guid id) : base(context, id)
        {
            ValidateId();
        }
    }

    public class ReasonImportDeleteCommandValidation : ReasonImportValidation<ReasonImportDeleteCommand>
    {
        public ReasonImportDeleteCommandValidation(IReasonImportRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
