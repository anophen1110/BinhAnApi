using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class StateProvinceValidation<T> : AbstractValidator<T> where T : StateProvinceCommand
    {
        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }
        protected void ValidateCountryId()
        {
            RuleFor(c => c.CountryId)
                .NotEqual(Guid.Empty);
        }
        protected void ValidateName()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Please ensure you have entered the UserName")
                .Length(2, 150).WithMessage("The Name must have between 2 and 150 characters");
        }
        protected void ValidatCode()
        {
            RuleFor(c => c.Code)
                .NotEmpty().WithMessage("Please ensure you have entered the UserName")
                .Length(2, 150).WithMessage("The Code must have between 2 and 50 characters");
        }
        protected void ValidatShortName()
        {
            RuleFor(c => c.ShortName)
                .Length(0, 100).WithMessage("The ShortName less than 100 characters");
        }
        protected void ValidatNote()
        {
            RuleFor(c => c.Note)
                .Length(0, 500).WithMessage("The LocalName less than 500 characters");
        }
    }
    public class StateProvinceAddCommandValidation : StateProvinceValidation<StateProvinceAddCommand>
    {
        public StateProvinceAddCommandValidation()
        {
            ValidateName();
            ValidateId();
            ValidatCode();
            ValidatShortName();
            ValidateCountryId();
            ValidatNote();
        }
    }
    public class StateProvinceEditCommandValidation : StateProvinceValidation<StateProvinceEditCommand>
    {
        public StateProvinceEditCommandValidation()
        {
            ValidateName();
            ValidateId();
            ValidatCode();
            ValidatShortName();
            ValidateCountryId();
            ValidatNote();
        }
    }

    public class StateProvinceDeleteCommandValidation : StateProvinceValidation<StateProvinceDeleteCommand>
    {
        public StateProvinceDeleteCommandValidation()
        {
            ValidateId();
        }
    }

}
