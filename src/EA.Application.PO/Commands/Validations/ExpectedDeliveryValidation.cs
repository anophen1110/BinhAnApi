using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class ExpectedDeliveryValidation<T> : AbstractValidator<T> where T : ExpectedDeliveryCommand

    {
        protected readonly IExpectedDeliveryRepository _context;
        private Guid Id;

        public ExpectedDeliveryValidation(IExpectedDeliveryRepository context)
        {
            _context = context;
        }
        public ExpectedDeliveryValidation(IExpectedDeliveryRepository context, Guid id)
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
    public class ExpectedDeliveryAddCommandValidation : ExpectedDeliveryValidation<ExpectedDeliveryAddCommand>
    {
        public ExpectedDeliveryAddCommandValidation(IExpectedDeliveryRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class ExpectedDeliveryEditCommandValidation : ExpectedDeliveryValidation<ExpectedDeliveryEditCommand>
    {
        public ExpectedDeliveryEditCommandValidation(IExpectedDeliveryRepository context, Guid id) : base(context, id)
        {
            ValidateId();
        }
    }

    public class ExpectedDeliveryDeleteCommandValidation : ExpectedDeliveryValidation<ExpectedDeliveryDeleteCommand>
    {
        public ExpectedDeliveryDeleteCommandValidation(IExpectedDeliveryRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
