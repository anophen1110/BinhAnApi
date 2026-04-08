using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class ImportWarehouseReceiptValidation<T> : AbstractValidator<T> where T : ImportWarehouseReceiptCommand

    {
        protected readonly IImportWarehouseReceiptRepository _context;
        private Guid Id;

        public ImportWarehouseReceiptValidation(IImportWarehouseReceiptRepository context)
        {
            _context = context;
        }
        public ImportWarehouseReceiptValidation(IImportWarehouseReceiptRepository context, Guid id)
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
    }
    public class ImportWarehouseReceiptAddCommandValidation : ImportWarehouseReceiptValidation<ImportWarehouseReceiptAddCommand>
    {
        public ImportWarehouseReceiptAddCommandValidation(IImportWarehouseReceiptRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
        }
    }
    public class ImportWarehouseReceiptEditCommandValidation : ImportWarehouseReceiptValidation<ImportWarehouseReceiptEditCommand>
    {
        public ImportWarehouseReceiptEditCommandValidation(IImportWarehouseReceiptRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
        }
    }

    public class ImportWarehouseReceiptDeleteCommandValidation : ImportWarehouseReceiptValidation<ImportWarehouseReceiptDeleteCommand>
    {
        public ImportWarehouseReceiptDeleteCommandValidation(IImportWarehouseReceiptRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
