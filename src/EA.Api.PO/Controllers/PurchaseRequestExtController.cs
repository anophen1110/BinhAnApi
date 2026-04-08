using Aspose.Words;
using Aspose.Words.Fields;
using Aspose.Words.Reporting;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace EA.Api.PO.Controllers
{
    public partial class PurchaseRequestController : ControllerBase
    {
        [HttpPost("add-ext")]
        public async Task<IActionResult> AddExt([FromBody] AddExtPurchaseRequestRequest request)
        {
            var purchaseRequestId = Guid.NewGuid();

            var purchaseType = _purchaseTypeRepository.GetByCode(request.PurchaseTypeCode).Result;

            var listDetail = request.ListDetail?.Select(x => new PurchaseRequestDetailDto()
            {
                Id = Guid.NewGuid(),
                PurchaseRequestId = purchaseRequestId,
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                ProductImage = x.ProductImage,
                Origin = x.Origin,
                UnitType = x.UnitType,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                UnitPrice = x.UnitPrice,
                CurrencyCode = x.CurrencyCode,
                DeliveryDate = x.DeliveryDate,
                PriorityLevel = x.PriorityLevel,
                VendorCode = x.VendorCode,
                VendorName = x.VendorName,
                Status = x.Status,
                Quantity = x.QuantityRequest,
                Note = x.Note,
                QuantityApproved = x.QuantityApproved
            }).ToList();

            var sumQtyRequest = request.ListDetail.Sum(x => x.QuantityRequest);
            var sumQtyApproved = request.ListDetail.Sum(x => x.QuantityApproved);

            var cmd = new PurchaseRequestAddExtCommand(
              purchaseRequestId,
              request.Code,
              request.RequestBy,
              request.RequestByName,
              _context.GetUserEmail(),
              request.EmployeeId,
              DateTime.Now,
              request.CurrencyCode,
              request.CurrencyName,
              request.ExchangeRate,
              request.Calculation,
              request.Proposal,
              request.Note,
              purchaseType?.Id,
              purchaseType?.Name,
              request.Status,
              request.Code,
              0,
              sumQtyRequest,
              sumQtyApproved,
              listDetail
          );
            var result = await _mediator.SendCommand(cmd);
            if (result.IsValid)
            {
                result.RuleSetsExecuted = new string[] { request.Code };
            }
            return Ok(result);
        }
    }
}
