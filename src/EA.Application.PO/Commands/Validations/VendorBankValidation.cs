using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class VendorBankValidation<T> : AbstractValidator<T> where T : VendorBankCommand

    {
        protected readonly IVendorBankRepository _context;
        private Guid Id;

        public VendorBankValidation(IVendorBankRepository context)
        {
            _context = context;
        }
        public VendorBankValidation(IVendorBankRepository context, Guid id)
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
    public class VendorBankAddCommandValidation : VendorBankValidation<VendorBankAddCommand>
    {
        public VendorBankAddCommandValidation(IVendorBankRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class VendorBankEditCommandValidation : VendorBankValidation<VendorBankEditCommand>
    {
        public VendorBankEditCommandValidation(IVendorBankRepository context, Guid id) : base(context, id)
        {
            ValidateId();
        }
    }

    public class VendorBankDeleteCommandValidation : VendorBankValidation<VendorBankDeleteCommand>
    {
        public VendorBankDeleteCommandValidation(IVendorBankRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
