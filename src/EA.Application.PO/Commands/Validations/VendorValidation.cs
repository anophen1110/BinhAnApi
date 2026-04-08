using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class VendorValidation<T> : AbstractValidator<T> where T : VendorCommand

    {
        protected readonly IVendorRepository _context;
        private Guid Id;

        public VendorValidation(IVendorRepository context)
        {
            _context = context;
        }
        public VendorValidation(IVendorRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }
        protected void ValidateAddCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsAddUnique).WithMessage("Code already exists");
        }
        protected void ValidateAddTaxCodeUnique()
        {
            RuleFor(x => x.TaxCode).Must(IsAddTaxCodeUnique).WithMessage("TaxCode already exists");
        }
        protected void ValidateAddFaxUnique()
        {
            RuleFor(x => x.Fax).Must(IsAddFaxUnique).WithMessage("Fax already exists");
        }
        protected void ValidateEditFaxUnique()
        {
            RuleFor(x => x.Fax).Must(IsEditFaxUnique).WithMessage("Fax already exists");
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
        private bool IsAddTaxCodeUnique(string TaxCode)
        {
            var model = _context.GetByTaxCode(TaxCode).Result;

            if (model == null)
            {
                return true;
            }

            return false;
        }
        private bool IsEditTaxCodeUnique(string TaxCode)
        {
            var model = _context.GetByTaxCode(TaxCode).Result;

            if (model == null || model.Id == Id)
            {
                return true;
            }

            return false;
        }
        private bool IsAddFaxUnique(string Fax)
        {
            var model = _context.GetByFax(Fax).Result;

            if (model == null)
            {
                return true;
            }

            return false;
        }
        private bool IsEditFaxUnique(string Fax)
        {
            var model = _context.GetByFax(Fax).Result;

            if (model == null || model.Id == Id)
            {
                return true;
            }

            return false;
        }
        private bool IsEditUnique(string code)
        {
            var model = _context.GetByCode(code).Result;

            if (model == null || model.Id == Id)
            {
                return true;
            }

            return false;
        }
        protected void ValidateEditCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsEditUnique).WithMessage("Code already exists");
        }
        protected void ValidateEditTaxCodeUnique()
        {
            RuleFor(x => x.TaxCode).Must(IsEditTaxCodeUnique).WithMessage("TaxCode already exists");
        }
        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }
    }
    public class VendorAddCommandValidation : VendorValidation<VendorAddCommand>
    {
        public VendorAddCommandValidation(IVendorRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
            ValidateAddTaxCodeUnique();
            ValidateAddFaxUnique();
        }
    }
    public class VendorEditCommandValidation : VendorValidation<VendorEditCommand>
    {
        public VendorEditCommandValidation(IVendorRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
            ValidateEditTaxCodeUnique();
            ValidateEditFaxUnique();
        }
    }

    public class VendorDeleteCommandValidation : VendorValidation<VendorDeleteCommand>
    {
        public VendorDeleteCommandValidation(IVendorRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
