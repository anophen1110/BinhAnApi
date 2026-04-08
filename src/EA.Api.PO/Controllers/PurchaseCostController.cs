using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using EA.Application.PO.Queries;
using DocumentFormat.OpenXml.Office2010.Excel;
using EA.Application.PO.Commands;
using EA.NetDevPack.Context;
using EA.Api.PO.ViewModels;
using EA.Application.PO.DTOs;
using System.ComponentModel.DataAnnotations;
using ResValidationResult = FluentValidation.Results.ValidationResult;

namespace EA.Api.PO.Controllers
{
    /// <summary>
    /// Khai báo CRUD cho các danh mục trạng thái dùng cho hệ thống PO
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseCostController : Controller
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PurchaseCostController> _logger;
        public PurchaseCostController(IMediatorHandler mediator, IContextUser context, ILogger<PurchaseCostController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List ShippingMethod</returns>
        [ProducesResponseType(typeof(PurchaseCostDto), 200)]
        [ProducesResponseType(500)]
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            var _result = await _mediator.Send(new PurchaseCostQueryAll());
            return Ok(_result);
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ResValidationResult), 200)]
        [ProducesResponseType(500)]
        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] AddPurchaseCostRequest request)
        {
            var _createName = _context.UserClaims.FullName;
            var _addCommand = new PurchaseCostAddCommand(
              Guid.NewGuid(),
              request.CostId,
            request.CostCode,
            request.CostName,
            request.AmountCost,
            request.AmountCostQd,
            request.CurrencyCode,
            request.Calculation,
            request.ExchangeRate,
            request.TaxId,
            request.Tax,
            request.TaxRate,
            request.AmountTax,
            request.CustomsDeclarationNumber,
            request.BillOfLadingNumber,
            request.InvoiceCode,
            request.InvoiceDate,
            request.InvoiceForm,
            request.InvoiceSymbol,
            request.ServiceProviderId,
            request.ServiceProviderCode,
            request.ServiceProviderName,
            request.ShippingUnitId,
            request.ShippingUnitCode,
            request.ShippingUnitName,
            request.ShippingDate,
            request.Note,
            request.DisplayOrder,
              DateTime.Now,
              _context.GetUserId(),
              _createName
          );
            var _result = await _mediator.SendCommand(_addCommand);
            return Ok(_result);
        }
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ResValidationResult), 200)]
        [ProducesResponseType(500)]
        [HttpPut("update")]
        public async Task<IActionResult> Put([FromBody] EditPurchaseCostRequest request)
        {
            var _id = new Guid(request.Id);
            PurchaseCostDto dataPurchaseCost = await _mediator.Send(new PurchaseCostQueryById(_id));

            if (dataPurchaseCost == null) return BadRequest(new ValidationResult("Contract Term not exists"));

            var _createName = _context.UserClaims.FullName;
            var _editCommand = new PurchaseCostEditCommand(
                _id,
                request.CostId,
                request.CostCode,
                request.CostName,
                request.AmountCost,
                request.AmountCostQd,
                request.CurrencyCode,
                request.Calculation,
                request.ExchangeRate,
                request.TaxId,
                request.Tax,
                request.TaxRate,
                request.AmountTax,
                request.CustomsDeclarationNumber,
                request.BillOfLadingNumber,
                request.InvoiceCode,
                request.InvoiceDate,
                request.InvoiceForm,
                request.InvoiceSymbol,
                request.ServiceProviderId,
                request.ServiceProviderCode,
                request.ServiceProviderName,
                request.ShippingUnitId,
                request.ShippingUnitCode,
                request.ShippingUnitName,
                request.ShippingDate,
                request.Note,
                request.DisplayOrder,
               _context.GetUserId(),
               DateTime.Now,
               _createName
           );

            var _result = await _mediator.SendCommand(_editCommand);

            return Ok(_result);
        }
        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ResValidationResult), 200)]
        [ProducesResponseType(500)]
        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(string id)
        {
            var _id = new Guid(id);
            if (await _mediator.Send(new PurchaseCostQueryById(_id)) == null) return BadRequest(new ValidationResult("Contract Term not exists"));

            var _result = await _mediator.SendCommand(new PurchaseCostDeleteCommand(_id));

            return Ok(_result);
        }
    }
}
