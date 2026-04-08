using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class ObjectAddressValidation<T> : AbstractValidator<T> where T : ObjectAddressCommand

    {
        protected readonly IObjectAddressRepository _context;
        private Guid Id;

        public ObjectAddressValidation(IObjectAddressRepository context)
        {
            _context = context;
        }
        public ObjectAddressValidation(IObjectAddressRepository context, Guid id)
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
    public class ObjectAddressAddCommandValidation : ObjectAddressValidation<ObjectAddressAddCommand>
    {
        public ObjectAddressAddCommandValidation(IObjectAddressRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class ObjectAddressEditCommandValidation : ObjectAddressValidation<ObjectAddressEditCommand>
    {
        public ObjectAddressEditCommandValidation(IObjectAddressRepository context, Guid id) : base(context, id)
        {
            ValidateId();
        }
    }

    public class ObjectAddressDeleteCommandValidation : ObjectAddressValidation<ObjectAddressDeleteCommand>
    {
        public ObjectAddressDeleteCommandValidation(IObjectAddressRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
