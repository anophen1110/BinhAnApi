using EA.Domain.PO.Interfaces;
using EA.Infra.PO.Repository;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class RequestInspectionValidation<T> : AbstractValidator<T> where T : RequestInspectionCommand
    {
        protected readonly IRequestInspectionRepository _context;
        private Guid Id;
        public RequestInspectionValidation(IRequestInspectionRepository context)
        {
            _context = context;
        }
        public RequestInspectionValidation(IRequestInspectionRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }

        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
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
    }
    public class RequestInspectionAddCommandValidation : RequestInspectionValidation<RequestInspectionAddCommand>
    {
        public RequestInspectionAddCommandValidation(IRequestInspectionRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
            //ValidateCode();
            //ValidateName();
        }
    }
    public class RequestInspectionEditCommandValidation : RequestInspectionValidation<RequestInspectionEditCommand>
    {
        public RequestInspectionEditCommandValidation(IRequestInspectionRepository context, Guid id) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
            //ValidateCode();
            //ValidateName();
            //IsEditUnique();
        }
    }
    public class RequestInspectionDeleteCommandValidation : RequestInspectionValidation<RequestInspectionDeleteCommand>
    {
        public RequestInspectionDeleteCommandValidation(IRequestInspectionRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
