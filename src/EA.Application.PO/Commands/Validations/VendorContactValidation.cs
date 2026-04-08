using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class VendorContactValidation<T> : AbstractValidator<T> where T : VendorContactCommand

    {
        protected readonly IVendorContactRepository _context;
        private Guid Id;

        public VendorContactValidation(IVendorContactRepository context)
        {
            _context = context;
        }
        public VendorContactValidation(IVendorContactRepository context, Guid id)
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
    public class VendorContactAddCommandValidation : VendorContactValidation<VendorContactAddCommand>
    {
        public VendorContactAddCommandValidation(IVendorContactRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class VendorContactEditCommandValidation : VendorContactValidation<VendorContactEditCommand>
    {
        public VendorContactEditCommandValidation(IVendorContactRepository context, Guid id) : base(context, id)
        {
            ValidateId();
        }
    }

    public class VendorContactDeleteCommandValidation : VendorContactValidation<VendorContactDeleteCommand>
    {
        public VendorContactDeleteCommandValidation(IVendorContactRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
