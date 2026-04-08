using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class DistrictValidation<T> : AbstractValidator<T> where T : DistrictCommand

    {
        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }
        protected void ValidateStateProvinceId()
        {
            RuleFor(c => c.StateProvinceId)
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
    public class DistrictAddCommandValidation : DistrictValidation<DistrictAddCommand>
    {
        public DistrictAddCommandValidation()
        {
            ValidateName();
            ValidateId();
            ValidatCode();
            ValidatShortName();
            ValidateStateProvinceId();
            ValidatNote();
        }
    }
    public class DistrictEditCommandValidation : DistrictValidation<DistrictEditCommand>
    {
        public DistrictEditCommandValidation()
        {
            ValidateName();
            ValidateId();
            ValidatCode();
            ValidatShortName();
            ValidateStateProvinceId();
            ValidatNote();
        }
    }

    public class DistrictDeleteCommandValidation : DistrictValidation<DistrictDeleteCommand>
    {
        public DistrictDeleteCommandValidation()
        {
            ValidateId();
        }
    }

}
