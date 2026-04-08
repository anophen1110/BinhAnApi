using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class GroupVendorValidation<T> : AbstractValidator<T> where T : GroupVendorCommand

    {
        protected readonly IGroupVendorRepository _context;
        private Guid Id;

        public GroupVendorValidation(IGroupVendorRepository context)
        {
            _context = context;
        }
        public GroupVendorValidation(IGroupVendorRepository context, Guid id)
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
        private bool IsUsing(Guid id)
        {
            return _context.CheckUsing(id);
        }
        protected void ValidateDeleteUsing()
        {
            RuleFor(x => x.Id).Must(IsUsing).WithMessage("Group vendor has been used, cannot delete");
        }
    }
    public class GroupVendorAddCommandValidation : GroupVendorValidation<GroupVendorAddCommand>
    {
        public GroupVendorAddCommandValidation(IGroupVendorRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
        }
    }
    public class GroupVendorEditCommandValidation : GroupVendorValidation<GroupVendorEditCommand>
    {
        public GroupVendorEditCommandValidation(IGroupVendorRepository context, Guid id) : base(context, id)
        {
            ValidateId();
            ValidateEditCodeUnique();
        }
    }

    public class GroupVendorDeleteCommandValidation : GroupVendorValidation<GroupVendorDeleteCommand>
    {
        public GroupVendorDeleteCommandValidation(IGroupVendorRepository context) : base(context)
        {
            ValidateId();
            ValidateDeleteUsing();
        }
    }

}
