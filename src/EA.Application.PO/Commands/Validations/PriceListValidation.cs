using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class PriceListValidation<T> : AbstractValidator<T> where T : PriceListCommand

    {
        protected readonly IPriceListRepository _context;

        public PriceListValidation(IPriceListRepository context)
        {
            _context = context;
        }
        public PriceListValidation()
        {
        }
        protected void ValidateAddCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsAddUnique).WithMessage("Code already exists");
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
      /*  private bool IsEditUnique(string code)
        {
            var model = _context.GetByCode(code).Result;

            if (model == null || model.Id == Id)
            {
                return true;
            }

            return false;
        }*/
        /*protected void ValidateEditCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsEditUnique).WithMessage("Code already exists");
        }*/

        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }

        protected void ValidateVendorId()
        {
            RuleFor(c => c.ObjectId)
                .NotEmpty().WithMessage("Please ensure you have entered the VendorId");
        }
        protected void ValidateDeleteBeingUsed()
        {
            RuleFor(x => x.Id).Must(id => _context.IsNotBeingUsed(id).Result).WithMessage("In use, cannot be deleted");
        }
    }
    public class PriceListAddCommandValidation : PriceListValidation<PriceListAddCommand>
    {
        public PriceListAddCommandValidation(IPriceListRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
            //ValidateVendorId();
        }
    }
    public class PriceListEditCommandValidation : PriceListValidation<PriceListEditCommand>
    {
        public PriceListEditCommandValidation(IPriceListRepository context) : base(context)
        {
            ValidateId();
            //ValidateVendorId();
        }
    }

    public class PriceListDeleteCommandValidation : PriceListValidation<PriceListDeleteCommand>
    {
        public PriceListDeleteCommandValidation(IPriceListRepository context) : base(context)
        {
            ValidateId();
            ValidateDeleteBeingUsed();
        }
    }

    public class PriceListUploadFileCommandValidation : PriceListValidation<PriceListUploadFileCommand>
    {
        public PriceListUploadFileCommandValidation(IPriceListRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
