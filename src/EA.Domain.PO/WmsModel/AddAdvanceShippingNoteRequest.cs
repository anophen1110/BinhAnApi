#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;
using EA.Domain.WMS.Models;

namespace EA.Domain.PO.Models
{
    public class AdvanceShippingNoteRequest
    {
        public int? Type { get; set; }
        public Guid? WarehouseId { get; set; }
        /// <summary>
        /// Kho
        /// </summary>
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public string? Code { get; set; }
        public string? Ponumber { get; set; }
        public string? Sonumber { get; set; }
        public string? Prodnumber { get; set; }
        public string? ExportNumber { get; set; }
        public string? Reference { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerCode { get; set; }
        /// <summary>
        /// Kho
        /// </summary>
        public string? FromWarehouseId { get; set; }
        /// <summary>
        /// Kho
        /// </summary>
        public string? FromWarehouseCode { get; set; }
        public string? FromWarehouseName { get; set; }
        public string? Description { get; set; }
        public string? Reason { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public Guid? DeliveryMethodId { get; set; }
        public string? DeliveryMethodName { get; set; }
        public Guid? ShippingMethodId { get; set; }
        public string? ShippingMethodName { get; set; }
        public string? CarrierCode { get; set; }
        public string? CarrierName { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public string? Note { get; set; }
        public Guid? UnloadingOwerId { get; set; }
        public string? UnloadingOwnerName { get; set; }
        public string? UnloadingMemberId { get; set; }
        public string? UnloadingMemberName { get; set; }
        public Guid? QcowerId { get; set; }
        public string? QcownerName { get; set; }
        public string? QcmemberId { get; set; }
        public string? QcmemberName { get; set; }
        public int? PlanStatus { get; set; }
        public string? ModuleCode { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public int? IsAuto { get; set; }
        public int? NumberPackage { get; set; }
        public List<FileRequest>? Files { get; set; }
    }
    public class AddAdvanceShippingNoteRequest : AdvanceShippingNoteRequest
    {
        public List<ProductItemListRequest>? Detail { get; set; }
    }
    public class FileRequest
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Path { get; set; }
        public decimal? Size { get; set; }
        public bool? Status { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
        public string? VirtualPath { get; set; }
    }
}
