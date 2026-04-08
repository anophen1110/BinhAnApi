using DocumentFormat.OpenXml.Wordprocessing;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;

namespace EA.Api.PO.ViewModels
{
    public class BankRequest
    {
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public string? ShortName { get; set; }
        public string? EnglishName { get; set; }
        public string? Address { get; set; }
        public string? SwiftCode { get; set; }
        public int DisplayOrder { get; set; }
        public int Status { get; set; }
        public string? Note { get; set; }
        public string? Image { get; set; }
    }

    public class ListboxBankRequest : ComboBoxRequest
    {
        [FromQuery(Name = "$keyword")]
        public string? Keyword { get; set; }
        public BankQueryParams ToBaseQuery()
        {
            return new BankQueryParams()
            {
                Status = this.Status
            };
        }
    }

}
