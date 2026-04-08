using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class RelatedRecordRequest
    {
        public Guid VoucherId { get; set; }
        public string VoucherCode { get; set; }
        public DateTime? Date { get; set; }
        public int? TypeRecord { get; set; }
        public int? Type { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? EmployeeId { get; set; }
        public int? Status { get; set; }
        public string? Note { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
    public class AddRelatedRecordRequest : RelatedRecordRequest
    {
    }
    public class EditRelatedRecordRequest : RelatedRecordRequest
    {
        public Guid? Id { get; set; }
        public Guid RecordId { get; set; }
    }
    public class DeleteRelatedRecordRequest
    {
        public Guid Id { get; set; }
    }
    public class PaggingRelatedRecordRequest : PagingRequest
    {
    }
}
