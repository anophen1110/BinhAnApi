using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class OrderInvoiceValidation<T> : AbstractValidator<T> where T : OrderInvoiceCommand

    {
        protected readonly IOrderInvoiceRepository _context;
        private Guid Id;

        public OrderInvoiceValidation(IOrderInvoiceRepository context)
        {
            _context = context;
        }
        public OrderInvoiceValidation(IOrderInvoiceRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }

        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }
    }
    public class OrderInvoiceAddCommandValidation : OrderInvoiceValidation<OrderInvoiceAddCommand>
    {
        public OrderInvoiceAddCommandValidation(IOrderInvoiceRepository context) : base(context)
        {
            ValidateId();
        }
    }
    public class OrderInvoiceEditCommandValidation : OrderInvoiceValidation<OrderInvoiceEditCommand>
    {
        public OrderInvoiceEditCommandValidation(IOrderInvoiceRepository context, Guid id) : base(context, id)
        {
            ValidateId();
        }
    }

    public class OrderInvoiceDeleteCommandValidation : OrderInvoiceValidation<OrderInvoiceDeleteCommand>
    {
        public OrderInvoiceDeleteCommandValidation(IOrderInvoiceRepository context) : base(context)
        {
            ValidateId();
        }
    }

}
