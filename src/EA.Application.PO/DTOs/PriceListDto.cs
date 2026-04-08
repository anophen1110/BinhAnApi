

using EA.Domain.PO.Models;

namespace EA.Application.PO.DTOs
{
    public class PriceListDto
    {
        public Guid? Id { get; set; }
        public Guid OrganizationId { get; set; }
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Currency { get; set; }
        public string? CurrencyName { get; set; }
        public int? DisplayOrder { get; set; }
        public int? Type { get; set; }
        public Guid? ObjectGroupId { get; set; }
        public string? ObjectGroupCode { get; set; }
        public string? ObjectGroupName { get; set; }
        public Guid? ObjectId { get; set; }
        public string? ObjectCode { get; set; }
        public string? ObjectName { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public List<FileDto>? Files { get; set; }
        public string? DataOption1 { get; set; }
        public string? DataOption2 { get; set; }
        public string? DataOption3 { get; set; }
        public string? DataOption4 { get; set; }
        public string? DataOption5 { get; set; }
        public string? DataOption6 { get; set; }
        public string? DataOption7 { get; set; }
        public string? DataOption8 { get; set; }
        public string? DataOption9 { get; set; }
        public string? DataOption10 { get; set; }
        public string? DataOption11 { get; set; }
        public string? DataOption12 { get; set; }
        public string? DataOption13 { get; set; }
        public string? DataOption14 { get; set; }
        public string? DataOption15 { get; set; }
        public string? DataOption16 { get; set; }
        public string? DataOption17 { get; set; }
        public string? DataOption18 { get; set; }
        public string? DataOption19 { get; set; }
        public string? DataOption20 { get; set; }
        public string? DataOption21 { get; set; }
        public string? DataOption22 { get; set; }
        public string? DataOption23 { get; set; }
        public string? DataOption24 { get; set; }
        public string? DataOption25 { get; set; }
        public string? DataOption26 { get; set; }
        public string? DataOption27 { get; set; }
        public string? DataOption28 { get; set; }
        public string? DataOption29 { get; set; }
        public string? DataOption30 { get; set; }
        public List<PriceListDetailDto> Details { get; set; }
    }

    public class PriceListComboBoxDto
    {
        public Guid Value { get; set; }
        public string Label { get; set; }
        public string Key { get; set; }
        public int? Status { get; set; }
        public Guid? ObjectId { get; set; }
        public string? ObjectName { get; set; }
        public DateTime? StartDate { get; set; }
    }

    public class PriceListQueryParams
    {
        public int? Status { get; set; }
        public Guid? ObjectId { get; set; }

    }
}
