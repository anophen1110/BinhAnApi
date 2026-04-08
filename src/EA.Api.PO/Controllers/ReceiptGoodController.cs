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
    public class ReceiptGoodController : Controller
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<ReceiptGoodController> _logger;
        public ReceiptGoodController(IMediatorHandler mediator, IContextUser context, ILogger<ReceiptGoodController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List ShippingMethod</returns>
        [ProducesResponseType(typeof(ReceiptGoodDto), 200)]
        [ProducesResponseType(500)]
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            var _result = await _mediator.Send(new ReceiptGoodQueryAll());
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
        public async Task<IActionResult> Post([FromBody] AddReceiptGoodRequest request)
        {
            var _createName = _context.UserClaims.FullName;
            var _addCommand = new ReceiptGoodAddCommand(
              Guid.NewGuid(),
              request.Code,
            request.Date,
            request.RequestImportWarehouseCode,
            request.DeliveryCondition,
            request.ShippingUnitId,
            request.ShippingUnitCode,
            request.ShippingUnitName,
            request.ShippingMethod,
            request.PackingMethod,
            request.DeparturePortCode,
            request.ArrivalPortCode,
            request.Etd,
            request.Eta,
            request.Atd,
            request.Ata,
            request.BillOfLadingNumber,
            request.DisplayOrder,
              _context.GetUserId(),
              DateTime.Now,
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
        public async Task<IActionResult> Put([FromBody] EditReceiptGoodRequest request)
        {
            var _id = new Guid(request.Id);
            ReceiptGoodDto dataReceiptGood = await _mediator.Send(new ReceiptGoodQueryById(_id));

            if (dataReceiptGood == null) return BadRequest(new ValidationResult("Contract Term not exists"));

            var _createName = _context.UserClaims.FullName;
            var _editCommand = new ReceiptGoodEditCommand(
                _id,
                request.Code,
                request.Date,
                request.RequestImportWarehouseCode,
                request.DeliveryCondition,
                request.ShippingUnitId,
                request.ShippingUnitCode,
                request.ShippingUnitName,
                request.ShippingMethod,
                request.PackingMethod,
                request.DeparturePortCode,
                request.ArrivalPortCode,
                request.Etd,
                request.Eta,
                request.Atd,
                request.Ata,
                request.BillOfLadingNumber,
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
            if (await _mediator.Send(new ReceiptGoodQueryById(_id)) == null) return BadRequest(new ValidationResult("Contract Term not exists"));

            var _result = await _mediator.SendCommand(new ReceiptGoodDeleteCommand(_id));

            return Ok(_result);
        }
    }
}
