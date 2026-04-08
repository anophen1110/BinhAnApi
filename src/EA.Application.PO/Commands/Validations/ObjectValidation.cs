using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class ObjectValidation<T> : AbstractValidator<T> where T : ObjectCommand

    {
        protected readonly IObjectRepository _context;
        private Guid Id;

        public ObjectValidation(IObjectRepository context)
        {
            _context = context;
        }
        public ObjectValidation(IObjectRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }
        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }

        protected void ValidateAddUnique()
        {
            RuleFor(x => x.Code).Must(IsAddCodeUnique).WithMessage("Code already exists");
            RuleFor(x => x.ShortName).Must((m, x) => IsShortNameUnique(m.ShortName, null, null)).WithMessage("ShortName already exists");
            RuleFor(x => x.AccountId).Must(IsAddAccountIdUnique).WithMessage("Account has created an employee");
            RuleFor(x => x.TaxCode).Must(IsAddTaxCodeUnique).WithMessage("TaxCode already exists");
            RuleFor(x => x.Fax).Must(IsAddFaxUnique).WithMessage("Fax already exists");
        }

        protected void ValidateEditUnique()
        {
            RuleFor(x => x.Code).Must((m, x) => IsEditCodeUnique(m.Id, m.Code)).WithMessage("Code already exists");
            RuleFor(x => x.ShortName).Must((m, x) => IsShortNameUnique(m.ShortName, m.Id, m.OrganizationId)).WithMessage("ShortName already exists");
            RuleFor(x => x.AccountId).Must((m, x) => IsEditAccountIdUnique(m.Id, m.AccountId)).WithMessage("Account has created an employee");
            RuleFor(x => x.TaxCode).Must((m, x) => IsEditTaxCodeUnique(m.Id, m.TaxCode)).WithMessage("TaxCode already exists");
            RuleFor(x => x.Fax).Must((m, x) => IsEditFaxUnique(m.Id, m.Fax)).WithMessage("Fax already exists");
        }

        private bool IsShortNameUnique(string? code, Guid? id, Guid? organizationId)
        {
            return !_context.CheckShortNameExist(code, id, organizationId).Result;
        }
        private bool IsAddCodeUnique(string? code)
        {
            return !_context.CheckExist(code, null).Result;
        }

        private bool IsEditCodeUnique(Guid id, string? code)
        {
            return !_context.CheckExist(code, id).Result;
        }

        private bool IsAddAccountIdUnique(Guid? accountId)
        {
            return !_context.CheckAccountIdExist(accountId, null).Result;
        }

        private bool IsEditAccountIdUnique(Guid id, Guid? accountId)
        {
            return !_context.CheckAccountIdExist(accountId, id).Result;
        }

        private bool IsAddTaxCodeUnique(string? taxCode)
        {
            return !_context.CheckTaxCodeExist(taxCode, null).Result;
        }

        private bool IsEditTaxCodeUnique(Guid id, string? taxCode)
        {
            return !_context.CheckTaxCodeExist(taxCode, id).Result;
        }
        private bool IsAddFaxUnique(string? fax)
        {
            return !_context.CheckFaxExist(fax, null).Result;
        }

        private bool IsEditFaxUnique(Guid id, string? fax)
        {
            return !_context.CheckFaxExist(fax, id).Result;
        }
        protected void ValidateDeleteBeingUsed()
        {
            RuleFor(x => x.Id).Must(id => _context.IsNotBeingUsed(id).Result).WithMessage("In use, cannot be deleted");
        }
    }
    public class ObjectAddCommandValidation : ObjectValidation<ObjectAddCommand>
    {
        public ObjectAddCommandValidation(IObjectRepository context) : base(context)
        {
            ValidateId();
            ValidateAddUnique();
        }
    }
    public class ObjectEditCommandValidation : ObjectValidation<ObjectEditCommand>
    {
        public ObjectEditCommandValidation(IObjectRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditUnique();
        }
    }

    public class ObjectDeleteCommandValidation : ObjectValidation<ObjectDeleteCommand>
    {
        public ObjectDeleteCommandValidation(IObjectRepository context) : base(context)
        {
            ValidateId();
            ValidateDeleteBeingUsed();
        }
    }
}
