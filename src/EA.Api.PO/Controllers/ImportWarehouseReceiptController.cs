using AutoMapper.Execution;
using Consul;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Net;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImportWarehouseReceiptController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<ImportWarehouseReceiptController> _logger;
        public ImportWarehouseReceiptController(IMediatorHandler mediator, ILogger<ImportWarehouseReceiptController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] ImportWarehouseReceiptPagingRequest request)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            if (request.ImportWarehouseId is not null)
            {
                parameters.Add("importWarehouseId", request.ImportWarehouseId);
            }
            var query = new ImportWarehouseReceiptPagingQuery(parameters, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var Id = new Guid(id);
            ImportWarehouseReceiptQueryById queryById = new ImportWarehouseReceiptQueryById(Id);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddImportWarehouseReceiptRequest request)
        {
            var importWarehouseReceiptId = Guid.NewGuid();

            int UsedStatus = 1;
            var Code = request.Code;
            if ((bool)request.IsAuto)
            {
                Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
            }
            else
            {
                var useCodeCommand = new UseCodeCommand(
                    request.ModuleCode,
                    Code
                    );
                _mediator.SendCommand(useCodeCommand);
            }

            var listDetail = request.ListDetail?.Select(x => new ImportWarehouseReceiptProduct()
            {
                Id = Guid.NewGuid(),
                ImportWarehouseReceiptId = importWarehouseReceiptId,
                ImportWarehouseProductId = x.ImportWarehouseProductId,
                //ProductName = x.ProductName,
                //ProductCode = x.ProductCode,
                //ProductId = x.ProductId,
                //ProductImage = x.ProductImage,          
                //Origin = x.Origin,
                //UnitName = x.UnitName,
                //UnitCode = x.UnitCode,
                //UnitType = x.UnitType,
                QuantityImport = x.QuantityImport,
                DisplayOrder = x.DisplayOrder,
                Note = x.Note
            }).ToList();

            var ImportWarehouseReceiptAddCommand = new ImportWarehouseReceiptAddCommand(
                importWarehouseReceiptId,
                Code,
                request.ImportWarehouseId,
                request.ImportDate,
                request.EmployeeId,
                request.EmployeeCode,
                request.EmployeeName,
                request.Status,
                request.Note,
                request.TotalQuantityImport,
                listDetail
          )
            {

            };
            var result = await _mediator.SendCommand(ImportWarehouseReceiptAddCommand);
            if (result.IsValid == false && request.IsAuto == true && result.Errors[0].ToString() == "Code already exists")
            {
                int loopTime = 5;
                for (int i = 0; i < loopTime; i++)
                {
                    ImportWarehouseReceiptAddCommand.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    var res = await _mediator.SendCommand(ImportWarehouseReceiptAddCommand);
                    if (res.IsValid == true)
                    {
                        return Ok(new { errors = res.Errors, isValid = res.IsValid, ruleSetsExecuted = res.RuleSetsExecuted, returnCode = Code, returnId = importWarehouseReceiptId });
                    }
                }
            }
            return Ok(new { errors = result.Errors, isValid = result.IsValid, ruleSetsExecuted = result.RuleSetsExecuted, returnCode = Code, returnId = importWarehouseReceiptId });
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditImportWarehouseReceiptRequest request)
        {
            var importWarehouseReceiptId = new Guid(request.Id);
            ImportWarehouseReceiptDto dataImportWarehouseReceipt = await _mediator.Send(new ImportWarehouseReceiptQueryById(importWarehouseReceiptId));

            if (dataImportWarehouseReceipt == null) return BadRequest(new ValidationResult("ImportWarehouseReceipt not exists"));

            var listDetail = request.ListDetail?.Select(x => new ImportWarehouseReceiptProduct()
            {
                Id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                ImportWarehouseReceiptId = importWarehouseReceiptId,
                ImportWarehouseProductId = x.ImportWarehouseProductId,
                //ProductName = x.ProductName,
                //ProductCode = x.ProductCode,
                //ProductId = x.ProductId,
                //ProductImage = x.ProductImage,
                //Origin = x.Origin,
                //UnitName = x.UnitName,
                //UnitCode = x.UnitCode,
                //UnitType = x.UnitType,
                QuantityImport = x.QuantityImport,
                DisplayOrder = x.DisplayOrder,
                Note = x.Note
            }).ToList();

            var listDeleteDetail = request.ListDeleteDetail?.Select(x => new DeleteByIdDto()
            {
                Id = x.Id
            }).ToList();

            var ImportWarehouseReceiptEditCommand = new ImportWarehouseReceiptEditCommand(
                importWarehouseReceiptId,
                request.Code,
                request.ImportWarehouseId,
                request.ImportDate,
                request.EmployeeId,
                request.EmployeeCode,
                request.EmployeeName,
                request.Status,
                request.Note,
                request.TotalQuantityImport,
                listDetail,
                listDeleteDetail
           );

            var result = await _mediator.SendCommand(ImportWarehouseReceiptEditCommand);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var ImportWarehouseReceiptId = new Guid(id);
            if (await _mediator.Send(new ImportWarehouseReceiptQueryById(ImportWarehouseReceiptId)) == null) return BadRequest(new ValidationResult("ImportWarehouseReceipt not exists"));

            var result = await _mediator.SendCommand(new ImportWarehouseReceiptDeleteCommand(ImportWarehouseReceiptId));

            return Ok(result);
        }
    }
}
