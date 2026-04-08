using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class ObjectContactValidation<T> : AbstractValidator<T> where T : ObjectContactCommand

    {
        protected readonly IObjectContactRepository _context;
        private Guid Id;

        public ObjectContactValidation(IObjectContactRepository context)
        {
            _context = context;
        }
        public ObjectContactValidation(IObjectContactRepository context, Guid id)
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
    public class ObjectContactAddCommandValidation : ObjectContactValidation<ObjectContactAddCommand>
    {
        public ObjectContactAddCommandValidation(IObjectContactRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class ObjectContactEditCommandValidation : ObjectContactValidation<ObjectContactEditCommand>
    {
        public ObjectContactEditCommandValidation(IObjectContactRepository context, Guid id) : base(context, id)
        {
            ValidateId();
        }
    }

    public class ObjectContactDeleteCommandValidation : ObjectContactValidation<ObjectContactDeleteCommand>
    {
        public ObjectContactDeleteCommandValidation(IObjectContactRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
