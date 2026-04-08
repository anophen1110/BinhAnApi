using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands.Validations
{
    public class CriteriaGroupValidation<T> : AbstractValidator<T> where T : CriteriaGroupCommand
    {
        public CriteriaGroupValidation()
        {
        }
    }
    public class AddCriteriaGroupValidation : CriteriaGroupValidation<AddCriteriaGroupCommand>
    {
        public AddCriteriaGroupValidation()
        {

        }
    }

    public class EditCriteriaGroupValidation : CriteriaGroupValidation<EditCriteriaGroupCommand>
    {
        public EditCriteriaGroupValidation()
        {

        }
    }

    public class DeleteCriteriaGroupValidation : CriteriaGroupValidation<DeleteCriteriaGroupCommand>
    {
        public DeleteCriteriaGroupValidation()
        {
            //ValidateId();
        }
    }

}
