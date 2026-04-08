using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class ImportWarehouseValidation<T> : AbstractValidator<T> where T : ImportWarehouseCommand

    {
        protected readonly IImportWarehouseRepository _context;
        private Guid Id;

        public ImportWarehouseValidation(IImportWarehouseRepository context)
        {
            _context = context;
        }
        public ImportWarehouseValidation(IImportWarehouseRepository context, Guid id)
        {
            _context = context;
            Id = id;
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

        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }
        protected void ValidateCode()
        {
            RuleFor(c => c.Code)
                .NotEmpty().WithMessage("Please ensure you have entered the code")
                .Length(0, 25).WithMessage("The Code must have between 0 and 25 characters");
        }
       
    }
    public class ImportWarehouseAddCommandValidation : ImportWarehouseValidation<ImportWarehouseAddCommand>
    {
        public ImportWarehouseAddCommandValidation(IImportWarehouseRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
            ValidateCode();
        }
    }
    public class ImportWarehouseEditCommandValidation : ImportWarehouseValidation<ImportWarehouseEditCommand>
    {
        public ImportWarehouseEditCommandValidation(IImportWarehouseRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
            ValidateCode();
        }
    }

    public class ImportWarehouseDeleteCommandValidation : ImportWarehouseValidation<ImportWarehouseDeleteCommand>
    {
        public ImportWarehouseDeleteCommandValidation(IImportWarehouseRepository context) : base(context)
        {
            ValidateId();
        }
    }

    public class ImportWarehouseUploadFileCommandValidation : ImportWarehouseValidation<ImportWarehouseUploadFileCommand>
    {
        public ImportWarehouseUploadFileCommandValidation(IImportWarehouseRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
