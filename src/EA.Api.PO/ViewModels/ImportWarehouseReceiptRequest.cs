using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using System.Data.SqlTypes;

namespace EA.Api.PO.ViewModels
{
    public class ImportWarehouseReceiptPagingRequest : FilterQuery
    {
        public string? ImportWarehouseId { get; set; }
    }

    public class ImportWarehouseReceiptRequest
    {
        public Guid? ImportWarehouseId { get; set; }
        public string? Code { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? ImportDate { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public decimal? TotalQuantityImport { get; set; }
        //public Guid? ApproveBy { get; set; }
        //public DateTime? ApproveDate { get; set; }
        //public string ApproveByName { get; set; }
        //public string ApproveComment { get; set; }
        public string? ModuleCode { get; set; }
        public bool? IsAuto { get; set; }
    }
    public class AddImportWarehouseReceiptRequest : ImportWarehouseReceiptRequest
    {
        public List<AddImportWarehouseReceiptProductRequest>? ListDetail { get; set; }
    }
    public class EditImportWarehouseReceiptRequest : ImportWarehouseReceiptRequest
    {
        public string Id { get; set; }
        public List<EditImportWarehouseReceiptProductRequest>? ListDetail { get; set; }
        public List<IdRequest>? ListDeleteDetail { get; set; }
    }
    public class ProcessImportWarehouseReceiptRequest
    {
        public string Id { get; set; }
        public string? ApproveComment { get; set; }
        public int? Status { get; set; }
    }
    public class DuplicateImportWarehouseReceipt
    {
        public Guid ImportWarehouseReceiptId { get; set; }
        public string? Code { get; set; }
        public bool? IsAuto { get; set; }
        public string? ModuleCode { get; set; }
    }

}
