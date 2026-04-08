using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class CountryValidation<T> : AbstractValidator<T> where T : CountryCommand
    {
        protected void ValidateId()
        {
            RuleFor(c => c.Id)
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
        protected void ValidatLocalName()
        {
            RuleFor(c => c.LocalName)
                .Length(0, 255).WithMessage("The LocalName less than 255 characters");
        }
        protected void ValidatNote()
        {
            RuleFor(c => c.Note)
                .Length(0, 500).WithMessage("The LocalName less than 500 characters");
        }
    }
    public class CountryAddCommandValidation : CountryValidation<CountryAddCommand>
    {
        public CountryAddCommandValidation()
        {
            ValidateName();
            ValidateId();
            ValidatCode();
            ValidatShortName();
            ValidatLocalName();
            ValidatNote();
        }
    }
    public class CountryEditCommandValidation : CountryValidation<CountryEditCommand>
    {
        public CountryEditCommandValidation()
        {
            ValidateName();
            ValidateId();
            ValidatCode();
            ValidatShortName();
            ValidatLocalName();
            ValidatNote();
        }
    }

    public class CountryDeleteCommandValidation : CountryValidation<CountryDeleteCommand>
    {
        public CountryDeleteCommandValidation()
        {
            ValidateId();
        }
    }

}
