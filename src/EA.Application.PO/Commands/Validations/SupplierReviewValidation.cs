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
    public abstract class SupplierReviewValidation<T> : AbstractValidator<T> where T : SupplierReviewCommand
    {
        public SupplierReviewValidation()
        {
        }
    }
     
    public class AddSupplierReviewValidation : SupplierReviewValidation<AddSupplierReviewCommand>
    {
        public AddSupplierReviewValidation() 
        {
            
        }
    }

    public class EditSupplierReviewValidation : SupplierReviewValidation<EditSupplierReviewCommand>
    {
        public EditSupplierReviewValidation() 
        {
           
        }
    }

    public class DeleteSupplierReviewValidation : SupplierReviewValidation<DeleteSupplierReviewCommand>
    {
        public DeleteSupplierReviewValidation()
        {
            //ValidateId();
        }
    }
}
