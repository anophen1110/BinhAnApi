using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;

namespace EA.Api.PO.ViewModels
{
  public class AddPriceListRequest
    {
        public Guid OrganizationId { get; set; }
        public bool? IsAuto { get; set; }
        public string? ModuleCode { get; set; }
        public string? Code { get; set; }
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
        public List<FileRequest>? Files { get; set; }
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
        public List<AddPriceListDetailRequest>? details { get; set; }
    }

    public class EditPriceListRequest : AddPriceListRequest
    {
        public string Id { get; set; }
        public bool? IsUploadFile { get; set; }
        public List<DeletePriceListDetailRequest>? deletes { get; set; }
    }
    public class PLPagingQuyeryRequest : FilterQuery
    {
        public DateTime? Date { get; set; }
        public bool? GetDetail { get; set; } = false;
    }
    public class ValidateExcelPLDetail
    {
        public IFormFile File { get; set; } = null!;
        public string SheetId { get; set; } = null!;
        public int HeaderRow { get; set; }
        public int? ProductCode { get; set; }
        public int? ProductName { get; set; }
        public int? UnitCode { get; set; }
        public int? UnitName { get; set; }
        public int? QuantityMin { get; set; }
        public int? UnitPrice { get; set; }
        public int? Note { get; set; }


    }

    public class PriceListComboBoxRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
        [FromQuery(Name = "$objectId")]
        public Guid? ObjectId { get; set; }

        public PriceListQueryParams ToBaseQuery()
        {
            return new PriceListQueryParams()
            {
                Status = this.Status,
                ObjectId = this.ObjectId,
            };
        }
    }
}
