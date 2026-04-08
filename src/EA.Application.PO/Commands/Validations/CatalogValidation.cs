using EA.Domain.PO.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class CatalogValidation<T> : AbstractValidator<T> where T : CatalogCommand
    {
        protected readonly ICatalogRepository _context;
        private Guid Id;


        public CatalogValidation(ICatalogRepository context)
        {
            _context = context;
        }
        public CatalogValidation(ICatalogRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }
        private bool IsEditUnique(string? code, int type, Guid? organizationId)
        {
            var model = _context.GetByCodeAndType(code, type, organizationId).Result;

            if (model == null || (model.Id == Id))
            {
                return true;
            }

            return false;
        }
        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }
        protected void ValidateCode()
        {
            RuleFor(c => c.Code)
                .NotEmpty().WithMessage("Please ensure you have entered the Code")
                .Length(1, 150).WithMessage("The Code must have between 1 and 50 characters");
        }
        protected void ValidateEditCodeUnique()
        {
            RuleFor(x => x.Code).Must((model, code) => IsEditUnique(code, model.Type.GetValueOrDefault(), model.OrganizationId)).WithMessage("Code already exists");
        }
    }
    public class CatalogAddCommandValidation : CatalogValidation<CatalogAddCommand>
    {
        public CatalogAddCommandValidation(ICatalogRepository context) : base(context)
        {
            ValidateId();
            ValidateCode();
            ValidateEditCodeUnique();
        }
    }
   
    public class CatalogEditCommandValidation : CatalogValidation<CatalogEditCommand>
    {
        public CatalogEditCommandValidation(ICatalogRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateCode();
            ValidateEditCodeUnique();
        }
    }

    public class CatalogDeleteCommandValidation : CatalogValidation<CatalogDeleteCommand>
    {
        public CatalogDeleteCommandValidation(ICatalogRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
