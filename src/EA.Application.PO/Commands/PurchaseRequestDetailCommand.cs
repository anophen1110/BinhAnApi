using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class PurchaseRequestDetailCommand : Command
    {

        public Guid Id { get; set; }
        public Guid PurchaseRequestId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string? Origin { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? QuantityRequest { get; set; }
        public decimal? QuantityApproved { get; set; }
        public decimal? UnitPrice { get; set; }
        public string? ServiceFee { get; set; }
        public string? CurrencyCode { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int? PriorityLevel { get; set; }
        public string? Socode { get; set; }
        public Guid? SoId { get; set; }
        public string? Note { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedByName { get; set; }
        public string? CreatedByName { get; set; }
        public int? Status { get; set; }
        public string? ChooseVendorCode { get; set; }
        public string? ChooseVendorName { get; set; }
        public decimal? ChooseQuantity { get; set; }
        public decimal? ChoosePrice { get; set; }
        public decimal? ChooseServiceFee { get; set; }
        public string? ChooseCurrency { get; set; }
        public Guid? ChooseBy { get; set; }
        public string? ChooseByName { get; set; }
        public DateTime? ChooseByDate { get; set; }
    }
    public class EditMultiPRDCommand : Command
    {
        public string? TypeEdit { get; set; }
        public List<PurchaseRequestDetailDto> ListEditMulti { get; set; }
        public List<PurchaseRequestDetailDto> ListAddMulti { get; set; }
    }

    public class PurchaseRequestDetailEditMultiCommand : EditMultiPRDCommand
    {
        public PurchaseRequestDetailEditMultiCommand(
            List<PurchaseRequestDetailDto>? listEdit,
            List<PurchaseRequestDetailDto>? listAdd,
                        string? typeEdit)
        {
            ListEditMulti = listEdit;
            ListAddMulti = listAdd;
            TypeEdit = typeEdit;
        }
        public bool IsValidPurchaseRequestDetail(IPurchaseRequestDetailRepository _context)
        {
            return true;
        }
    }   
    public class ApprovalPRDCommand : PurchaseRequestDetailCommand
    {
        public Guid Id { get; set; }
        public int? StatusPurchase { get; set; }
        public decimal? QuantityPurchase { get; set; }
        public decimal? QuantityPurchased { get; set; }
        public ApprovalPRDCommand(
             Guid id,
             DateTime? updatedDate,
             Guid? updatedBy,
             string? updatedByName,
             int? statusPurchase ,
             decimal? quantityPurchase ,
             decimal? quantityPurchased
             )
        {
            Id = id;
            UpdatedDate = updatedDate;
            UpdatedBy = updatedBy;
            UpdatedByName = updatedByName;
            StatusPurchase = statusPurchase;
            QuantityPurchase = quantityPurchase;
            QuantityPurchased = quantityPurchased;
        }
    }
}
