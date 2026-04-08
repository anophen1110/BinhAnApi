using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class PriceListDetailCommand : Command
    {

        public Guid Id { get; set; }
        public Guid PriceListId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal? MinQuantity { get; set; }
        public decimal? Price { get; set; }
        public string? CurrencyCode { get; set; }
        public string? TaxCode { get; set; }
        public string? Note { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class PriceListDetailAddCommand : PriceListDetailCommand
    {
        public PriceListDetailAddCommand(
            Guid id,
            Guid priceListId,
            Guid productId,
            string productCode,
            string productName,
            decimal? minQuantity,
            decimal? price,
            string? currency,
            string? taxCode,
            string? note,
            Guid? createdBy,
            DateTime createdDate)
        {
            Id = id;
            PriceListId = priceListId;
            ProductId = productId;
            ProductCode = productCode;
            ProductName = productName;
            MinQuantity = minQuantity;
            Price = price;
            CurrencyCode = currency;
            TaxCode = taxCode;
            Note = note;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
        }
    }

    public class PriceListDetailEditCommand : PriceListDetailCommand
    {
        public PriceListDetailEditCommand(
            Guid id,
            Guid priceListId,
            Guid productId,
            string productCode,
            string productName,
            decimal? minQuantity,
            decimal? price,
            string? currency,
            string? taxCode,
            string? note,
            Guid? createdBy,
            DateTime createdDate,
            Guid? updatedBy,
            DateTime? updatedDate)
        {
            Id = id;
            PriceListId = priceListId;
            ProductId = productId;
            ProductCode = productCode;
            ProductName = productName;
            MinQuantity = minQuantity;
            Price = price;
            CurrencyCode = currency;
            TaxCode = taxCode;
            Note = note;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
        }
    }

    public class PriceListDetailDeleteCommand : PriceListDetailCommand
    {
        public PriceListDetailDeleteCommand(Guid id)
        {
            Id = id;
        }
    }
}
