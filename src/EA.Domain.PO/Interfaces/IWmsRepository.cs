using EA.Domain.PO.Models;
using FluentValidation.Results;
using Flurl.Http;
using Microsoft.AspNetCore.Mvc;

namespace EA.Domain.PO.Interfaces
{
    public interface IWmsRepository
    {
        Task<dynamic> ImportWarehouseAddAsn(AddAdvanceShippingNoteRequest request);
        Task<ValidationResult> ImportWarehouseAddAsnEndPoint(AddAdvanceShippingNoteRequest request);

    }
}
