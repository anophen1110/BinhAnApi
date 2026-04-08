using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class VendorAddressValidation<T> : AbstractValidator<T> where T : VendorAddressCommand

    {
        protected readonly IVendorAddressRepository _context;
        private Guid Id;

        public VendorAddressValidation(IVendorAddressRepository context)
        {
            _context = context;
        }
        public VendorAddressValidation(IVendorAddressRepository context, Guid id)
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
    public class VendorAddressAddCommandValidation : VendorAddressValidation<VendorAddressAddCommand>
    {
        public VendorAddressAddCommandValidation(IVendorAddressRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class VendorAddressEditCommandValidation : VendorAddressValidation<VendorAddressEditCommand>
    {
        public VendorAddressEditCommandValidation(IVendorAddressRepository context, Guid id) : base(context, id)
        {
            ValidateId();
        }
    }

    public class VendorAddressDeleteCommandValidation : VendorAddressValidation<VendorAddressDeleteCommand>
    {
        public VendorAddressDeleteCommandValidation(IVendorAddressRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
