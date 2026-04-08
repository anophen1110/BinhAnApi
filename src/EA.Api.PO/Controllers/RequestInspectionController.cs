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
using Newtonsoft.Json;

namespace EA.Api.PO.Controllers
{
    /// <summary>
    /// Khai báo CRUD cho các danh mục trạng thái dùng cho hệ thống PO
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class RequestInspectionController : Controller
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<RequestInspectionController> _logger;
        public RequestInspectionController(IMediatorHandler mediator, IContextUser context, ILogger<RequestInspectionController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List ShippingMethod</returns>
        [ProducesResponseType(typeof(RequestInspectionDto), 200)]
        [ProducesResponseType(500)]
        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] FilterQuery request)
        {
            var query = new RequestInspectionQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ResValidationResult), 200)]
        [ProducesResponseType(500)]
        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] AddRequestInspectionRequest request)
        {
            Guid id = Guid.NewGuid();
            var details = request.Details.Select(x =>
            {
                x.Id =Guid.NewGuid();
                x.RequestInspectionId = id;
                return x;
            }).ToList();
            var _addCommand = new RequestInspectionAddCommand(
                id,
                request.OrganizationId,
                request.Code,
                request.PurchaseOrderId,
                request.Type,
                request.RequestEmployeeId,
                request.RequestEmployeeCode,
                request.RequestEmployeeName,
                request.ObjectId,
                request.ObjectCode,
                request.ObjectName,
                request.RequestDate,
                request.Status,
                request.DeliveryEmployee,
                request.InvoiceNumber,
                request.InvoiceDate,
                request.WarehouseId,
                request.WarehouseCode,
                request.WarehouseName,
                request.CurrencyCode,
                request.ExchangeRate,
                request.Calculation,
                request.DeclarationNumber,
                request.Priority,
                request.ObjectDeclareTax,
                request.Note,
                request.CheckAll,
                JsonConvert.SerializeObject(request.Files),
                details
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
        public async Task<IActionResult> Put([FromBody] EditRequestInspectionRequest request)
        {
            var _id = new Guid(request.Id);
            RequestInspectionDto dataRequestInspection = await _mediator.Send(new RequestInspectionQueryById(_id));

            if (dataRequestInspection == null) return BadRequest(new ValidationResult("Contract Term not exists"));

            var details = request.Details.Select(x =>
            {
                x.Id = x.Id == null || x.Id == Guid.Empty ? Guid.NewGuid() : x.Id;
                x.RequestInspectionId = _id;
                return x;
            }).ToList();

            var _createName = _context.UserClaims.FullName;
            var _editCommand = new RequestInspectionEditCommand(
                _id,
                request.OrganizationId,
                request.Code,
                request.PurchaseOrderId,
                request.Type,
                request.RequestEmployeeId,
                request.RequestEmployeeCode,
                request.RequestEmployeeName,
                request.ObjectId,
                request.ObjectCode,
                request.ObjectName,
                request.RequestDate,
                request.Status,
                request.DeliveryEmployee,
                request.InvoiceNumber,
                request.InvoiceDate,
                request.WarehouseId,
                request.WarehouseCode,
                request.WarehouseName,
                request.CurrencyCode,
                request.ExchangeRate,
                request.Calculation,
                request.DeclarationNumber,
                request.Priority,
                request.ObjectDeclareTax,
                request.Note,
                request.CheckAll,
                JsonConvert.SerializeObject(request.Files),
                details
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
            if (await _mediator.Send(new RequestInspectionQueryById(_id)) == null) return BadRequest(new ValidationResult("Contract Term not exists"));

            var _result = await _mediator.SendCommand(new RequestInspectionDeleteCommand(_id));

            return Ok(_result);
        }
    }
}
