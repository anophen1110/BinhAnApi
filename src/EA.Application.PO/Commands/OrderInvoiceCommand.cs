using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class OrderInvoiceCommand : Command
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public string OrderCode { get; set; }
        public string? FormNo { get; set; }
        public string? Serial { get; set; }
        public string? Number { get; set; }
        public decimal? Value { get; set; }
        public DateTime? Date { get; set; }
        public string? Note { get; set; }
    }

    public class OrderInvoiceAddCommand : OrderInvoiceCommand
    {
        public OrderInvoiceAddCommand(
            Guid id,
            Guid orderId,
            string orderCode,
            string? formNo,
            string? serial,
            string? number,
            string? note,
            DateTime? date,
            decimal? value
            )
        {
            Id = id;
            OrderCode= orderCode;
            OrderId = orderId;
            FormNo= formNo;
            Serial= serial;
            Number= number;
            Date= date;
            Note = note;
            Value= value;
        }
        public bool IsValid(IOrderInvoiceRepository _context)
        {
            ValidationResult = new OrderInvoiceAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class OrderInvoiceEditCommand : OrderInvoiceCommand
    {
        public OrderInvoiceEditCommand(
            Guid id,
            Guid orderId,
            string orderCode,
            string? formNo,
            string? serial,
            string? number,
            string? note,
            DateTime? date,
            decimal? value)
        {
            Id = id;
            OrderCode= orderCode;
            OrderId = orderId;
            FormNo= formNo;
            Serial= serial;
            Number= number;
            Date= date;
            Note = note;
            Value= value;
        }
        public bool IsValid(IOrderInvoiceRepository _context)
        {
            ValidationResult = new OrderInvoiceEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class OrderInvoiceDeleteCommand : OrderInvoiceCommand
    {
        public OrderInvoiceDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(IOrderInvoiceRepository _context)
        {
            ValidationResult = new OrderInvoiceDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
