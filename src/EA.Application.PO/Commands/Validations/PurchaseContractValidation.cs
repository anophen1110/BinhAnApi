using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using FluentValidation;
using MediatR;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class PurchaseContractValidation<T> : AbstractValidator<T> where T : PurchaseContractCommand

    {
        protected readonly IPurchaseContractRepository _context;
        protected readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private Guid Id;

        public PurchaseContractValidation(IPurchaseContractRepository context)
        {
            _context = context;
        }
        public PurchaseContractValidation(IPurchaseContractRepository context, IPurchaseOrderRepository purchaseOrderRepository)
        {
            _context = context;
            _purchaseOrderRepository=purchaseOrderRepository;
        }
        public PurchaseContractValidation(IPurchaseContractRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }
        protected void ValidateAddCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsAddUnique).WithMessage("contractNumber AlreadyExists");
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
    public class PurchaseContractAddCommandValidation : PurchaseContractValidation<PurchaseContractAddCommand>
    {
        public PurchaseContractAddCommandValidation(IPurchaseContractRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
        }
    }
    public class PurchaseContractEditCommandValidation : PurchaseContractValidation<PurchaseContractEditCommand>
    {
        public PurchaseContractEditCommandValidation(IPurchaseContractRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
        }
    }

    public class PurchaseContractDeleteCommandValidation : PurchaseContractValidation<PurchaseContractDeleteCommand>
    {
        public PurchaseContractDeleteCommandValidation(IPurchaseContractRepository context, IPurchaseOrderRepository purchaseOrderRepository) : base(context, purchaseOrderRepository)
        {
            ValidateId();
        }
    }

    public class PurchaseContractUploadFileCommandValidation : PurchaseContractValidation<PurchaseContractUploadFileCommand>
    {
        public PurchaseContractUploadFileCommandValidation(IPurchaseContractRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
