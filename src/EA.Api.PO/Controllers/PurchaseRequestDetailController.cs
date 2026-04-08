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
using System.Net;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseRequestDetailController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PurchaseRequestDetailController> _logger;
        public PurchaseRequestDetailController(IMediatorHandler mediator, IContextUser context, ILogger<PurchaseRequestDetailController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] FilterQuery request)
        {
            var query = new PurchaseRequestDetailPagingQuery(request.Keyword, request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("paging")]
        public async Task<IActionResult> Filter([FromBody] FilterQuery request)
        {
            var query = new PurchaseRequestDetailFilterQuery(request.Keyword, request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-po-reference/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var query = new GetPurchaseOrderById(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpPut("edit-multi")]
        public async Task<IActionResult> Put([FromBody] EditMultiPRDRequest request)
        {
            var create = _context.GetUserId();
            var createName = _context.UserClaims.FullName;
            var createdDate = DateTime.Now;

            if (request.TypeEdit == "AssignedWork")
            {
                var _ = request.ListEditMulti?.Where(x => x.Id != null).Select(x => new PurchaseRequestDetailDto()
                {
                    Id =  (Guid)x.Id,
                    AsignedEmployeeId = x.AsignedEmployeeId,
                    AsignedEmployeeCode= x.AsignedEmployeeCode,
                    AsignedEmployeeName= x.AsignedEmployeeName
                }).ToList();

                return Ok(await _mediator.SendCommand(new PurchaseRequestDetailEditMultiCommand(_, new List<PurchaseRequestDetailDto>(), request.TypeEdit)));
            }
            if (request.TypeEdit == "UpdateStatusPurchase")
            {
                var _ = request.ListEditMulti?.Where(x => x.Id != null).Select(x => new PurchaseRequestDetailDto()
                {
                    Id =  (Guid)x.Id,
                    StatusPurchase = x.StatusPurchase
                }).ToList();

                return Ok(await _mediator.SendCommand(new PurchaseRequestDetailEditMultiCommand(_, new List<PurchaseRequestDetailDto>(), request.TypeEdit)));
            }
            var listEdit = request.ListEditMulti?.Where(x => x.Id != null).Select(x => new PurchaseRequestDetailDto()
            {
                Id =  (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                PurchaseRequestDetailId = (Guid)x.PurchaseRequestDetailId,
                PurchaseRequestId = (Guid)x.PurchaseRequestId,
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                ProductCodeNcc= x.ProductCodeNcc,
                ProductNameNcc= x.ProductNameNcc,
                Origin = x.Origin,
                SubUnitCode = x.SubUnitCode,
                SubUnitName= x.SubUnitName,
                SubQuantity = x.SubQuantity,
                ExchangeRate= x.ExchangeRate,
                Calculation = x.Calculation,
                UnitType = x.UnitType,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                UnitRate = x.UnitRate,
                Quantity = x.Quantity,
                QuantityApproved = x.QuantityApproved,
                UnitPrice = x.UnitPrice,
                ServiceFee= x.ServiceFee,
                CurrencyCode= x.CurrencyCode,
                DeliveryDate = x.DeliveryDate,
                PriorityLevel = x.PriorityLevel,
                Socode = x.Socode,
                SaleOrderNumber = x.SaleOrderNumber,
                SoId= x.SoId,
                Note = x.Note,
                Description = x.Description,
                DisplayOrder = x.DisplayOrder,
                VendorId= x.VendorId,
                VendorName= x.VendorName,
                VendorCode= x.VendorCode,
                WarehouseCode= x.WarehouseCode,
                WarehouseId= x.WarehouseId,
                WarehouseName= x.WarehouseName,
                Status = x.Status,
                ChooseVendorId= x.ChooseVendorId,
                ChooseVendorCode=x.ChooseVendorCode,
                ChooseVendorName=x.ChooseVendorName,
                ChooseQuantity=x.ChooseQuantity,
                ChoosePrice=x.ChoosePrice,
                ChooseServiceFee=x.ChooseServiceFee,
                ChooseCurrency=x.ChooseCurrency,
                PriceListDetailId=x.PriceListDetailId,
                PriceListName=x.PriceListName,
                ChooseBy=create,
                ChooseByName=createName,
                ChooseByDate=createdDate
            }).ToList();
            
            var listAdd = request.ListEditMulti?.Where(x => x.Id == null).Select(x => new PurchaseRequestDetailDto()
            {
                Id =  (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                PurchaseRequestDetailId = (Guid)x.PurchaseRequestDetailId,
                PurchaseRequestId = (Guid)x.PurchaseRequestId,
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                ProductCodeNcc= x.ProductCodeNcc,
                ProductNameNcc= x.ProductNameNcc,
                Origin = x.Origin,
                SubUnitCode = x.SubUnitCode,
                SubUnitName= x.SubUnitName,
                SubQuantity = x.SubQuantity,
                ExchangeRate= x.ExchangeRate,
                Calculation = x.Calculation,
                UnitType = x.UnitType,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                UnitRate = x.UnitRate,
                Quantity = x.Quantity,
                QuantityApproved = x.QuantityApproved,
                UnitPrice = x.UnitPrice,
                ServiceFee= x.ServiceFee,
                CurrencyCode= x.CurrencyCode,
                DeliveryDate = x.DeliveryDate,
                PriorityLevel = x.PriorityLevel,
                SaleOrderNumber = x.SaleOrderNumber,
                Socode = x.Socode,
                SoId= x.SoId,
                Note = x.Note,
                Description = x.Description,
                DisplayOrder = x.DisplayOrder,
                VendorId= x.VendorId,
                VendorName= x.VendorName,
                VendorCode= x.VendorCode,
                WarehouseCode= x.WarehouseCode,
                WarehouseId= x.WarehouseId,
                WarehouseName= x.WarehouseName,
                Status = x.Status,
                ChooseVendorId= x.ChooseVendorId,
                ChooseVendorCode=x.ChooseVendorCode,
                ChooseVendorName=x.ChooseVendorName,
                ChooseQuantity=x.ChooseQuantity,
                ChoosePrice=x.ChoosePrice,
                ChooseServiceFee=x.ChooseServiceFee,
                ChooseCurrency=x.ChooseCurrency,
                PriceListDetailId=x.PriceListDetailId,
                PriceListName=x.PriceListName,
                ChooseBy=create,
                ChooseByName=createName,
                ChooseByDate=createdDate
            }).ToList();

            var PurchaseRequestEditCommand = new PurchaseRequestDetailEditMultiCommand(listEdit, listAdd, "");

            var result = await _mediator.SendCommand(PurchaseRequestEditCommand);

            return Ok(result);
        }
        [HttpPut("approval")]
        public async Task<IActionResult> Put([FromBody] ApprovalPRDRequest request)
        {
            var _id = new Guid(request.Id);
            var create = _context.GetUserId();
            var createdDate = DateTime.Now;
            var createName = _context.UserClaims.FullName;
            var PRDApprovalCommand = new ApprovalPRDCommand(
                _id,
             createdDate,
              create,
              createName,
             request.StatusPurchase,
             request.QuantityPurchase,
             request.QuantityPurchased
           );
            var result = await _mediator.SendCommand(PRDApprovalCommand);
            return Ok(result);
        }
    }
}
