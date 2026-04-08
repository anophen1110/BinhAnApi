using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class PurchaseRequestDetailValidation<T> : AbstractValidator<T> where T : PurchaseRequestDetailCommand

    {
        protected readonly IPurchaseRequestDetailRepository _context;
        private Guid Id;

        public PurchaseRequestDetailValidation(IPurchaseRequestDetailRepository context)
        {
            _context = context;
        }
        public PurchaseRequestDetailValidation(IPurchaseRequestDetailRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }
       
    }

}
