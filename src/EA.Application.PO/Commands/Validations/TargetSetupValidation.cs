using EA.Domain.PO.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class TargetSetupValidation<T> : AbstractValidator<T> where T : TargetSetupCommand
    {
        protected readonly ITargetSetupRepository _context;

        public TargetSetupValidation()
        {
        }

        public TargetSetupValidation(ITargetSetupRepository context)
        {
            _context = context;
        }

        /*protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }

        protected void ValidateAddCodeUnique()
        {
            RuleFor(x => x.Code).Must(IsAddUnique)
                                .WithMessage("Code already exists");
        }

        protected void ValidateUpdateCodeUnique()
        {
            RuleFor(x => x.Code)
                .Must((m, x) => IsUpdateUnique(m.Id, m.Code))
                .WithMessage("Code already exists");
        }*/

       /* private bool IsAddUnique(string code)
        {
            return !_context.CheckExist(code, null).Result;
        }

        private bool IsUpdateUnique(Guid id, string code)
        {
            return !_context.CheckExist(code, id).Result;
        }*/

    }
     
    public class AddTargetSetupValidation : TargetSetupValidation<AddTargetSetupCommand>
    {
        public AddTargetSetupValidation(ITargetSetupRepository context) : base(context)
        {
            //ValidateId();
            //ValidateAddCodeUnique();
        }
    }

    public class EditTargetSetupValidation : TargetSetupValidation<EditTargetSetupCommand>
    {
        public EditTargetSetupValidation(ITargetSetupRepository context) : base(context)
        {
            //ValidateId();
           // ValidateUpdateCodeUnique();
        }
    }

    public class TargetSetupSortValidation : TargetSetupValidation<TargetSetupSortCommand>
    {
        public TargetSetupSortValidation()
        {
            //ValidateId();
            // ValidateUpdateCodeUnique();
        }
    }

    public class DeleteTargetSetupValidation : TargetSetupValidation<DeleteTargetSetupCommand>
    {
        public DeleteTargetSetupValidation(ITargetSetupRepository context) : base(context)
        {
            //ValidateId();
        }
    }
}
