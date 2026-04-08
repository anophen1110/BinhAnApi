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
    public abstract class BankValidation<T> : AbstractValidator<T> where T : BankCommand
    {
        protected readonly IBankRepository _context;

        public BankValidation()
        {
        }

        public BankValidation(IBankRepository context)
        {
            _context = context;
        }

        protected void ValidateId()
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
        }

        private bool IsAddUnique(string code)
        {
            return !_context.CheckExist(code, null).Result;
        }

        private bool IsUpdateUnique(Guid id, string code)
        {
            return !_context.CheckExist(code, id).Result;
        }

    }
     
    public class AddBankValidation : BankValidation<AddBankCommand>
    {
        public AddBankValidation(IBankRepository context) : base(context)
        {
            ValidateId();
            ValidateAddCodeUnique();
        }
    }

    public class EditBankValidation : BankValidation<EditBankCommand>
    {
        public EditBankValidation(IBankRepository context) : base(context)
        {
            ValidateId();
            ValidateUpdateCodeUnique();
        }
    }

    public class DeleteBankValidation : BankValidation<DeleteBankCommand>
    {
        public DeleteBankValidation(IBankRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
