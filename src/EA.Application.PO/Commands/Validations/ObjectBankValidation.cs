using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class ObjectBankValidation<T> : AbstractValidator<T> where T : ObjectBankCommand

    {
        protected readonly IObjectBankRepository _context;
        private Guid Id;

        public ObjectBankValidation(IObjectBankRepository context)
        {
            _context = context;
        }
        public ObjectBankValidation(IObjectBankRepository context, Guid id)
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
    public class ObjectBankAddCommandValidation : ObjectBankValidation<ObjectBankAddCommand>
    {
        public ObjectBankAddCommandValidation(IObjectBankRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class ObjectBankEditCommandValidation : ObjectBankValidation<ObjectBankEditCommand>
    {
        public ObjectBankEditCommandValidation(IObjectBankRepository context, Guid id) : base(context, id)
        {
            ValidateId();
        }
    }

    public class ObjectBankDeleteCommandValidation : ObjectBankValidation<ObjectBankDeleteCommand>
    {
        public ObjectBankDeleteCommandValidation(IObjectBankRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
