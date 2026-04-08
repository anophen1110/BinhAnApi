using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System.ComponentModel.DataAnnotations;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PriceListController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly IWebHostEnvironment _environment;
        private readonly IPurchaseRequestDetailRepository _purchaseRequestDetailRepository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        public PriceListController(
            IMediatorHandler mediator,
            IContextUser context,
            IWebHostEnvironment environment,
            IPurchaseRequestDetailRepository purchaseRequestDetailRepository,
            IPurchaseProductRepository purchaseProductRepository)
        {
            _mediator = mediator;
            _context = context;
            _environment = environment;
            _purchaseRequestDetailRepository = purchaseRequestDetailRepository;
            _purchaseProductRepository = purchaseProductRepository;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] PriceListComboBoxRequest request)
        {
            var result = await _mediator.Send(new PriceListQueryComboBox(request.Status, request.ObjectId));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] PLPagingQuyeryRequest request)
        {
            var query = new PriceListPagingQuery(request.Keyword, request.Filter ?? "", request.Order ?? "", request.GetDetail, request.PageNumber, request.PageSize, request.Date);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var PriceListId = new Guid(id);
            PriceListQueryById queryById = new PriceListQueryById(PriceListId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpGet("getdetail-by-itemid/{id}")]
        public async Task<IActionResult> GetDetail(string id)
        {
            var Id = new Guid(id);
            PriceListDetailQueryByItemId queryById = new PriceListDetailQueryByItemId(Id);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddPriceListRequest request)
        {
            var priceListId = Guid.NewGuid();
            var create = _context.GetUserId();
            var Id = Guid.NewGuid();
            var createdDate = DateTime.Now;
            var createdName = _context.UserClaims.FullName;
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
            var addDetail = request.details?.Select(x => new PriceListDetailDto()
            {
                Id = Id,
                ProductId = x.ProductId,
                PriceListId = priceListId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                UnitType = x.UnitType,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                CurrencyCode = x.CurrencyCode,
                CurrencyName = x.CurrencyName,
                QuantityMin = x.QuantityMin,
                Type = x.Type,
                FixPrice = x.FixPrice,
                TypeDiscount = x.TypeDiscount,
                DiscountRate = x.DiscountRate,
                DiscountValue = x.DiscountValue,
                DisplayOrder = x.DisplayOrder,
                Moq = x.Moq,
                IsMoq = x.IsMoq,
                UnitPriceBuy = x.UnitPriceBuy,
                Ratio = x.Ratio,
                ShippingCostsPercent = x.ShippingCostsPercent,
                TaxImportPercent = x.TaxImportPercent,
                TaxTTDBPercent = x.TaxTTDBPercent,
                TaxBVMTPercent = x.TaxBVMTPercent,
                TaxOtherPercent1 = x.TaxOtherPercent1,
                TaxOtherPercent2 = x.TaxOtherPercent2,
                Price = x.Price,
                Note = x.Note
            }).ToList();

            var PriceListAddCommand = new PriceListAddCommand(
              priceListId,
              request.OrganizationId,
                Code,
                request.Name,
                request.Description,
                request.Status,
                request.StartDate,
                request.EndDate,
                request.Currency,
                request.CurrencyName,
                request.DisplayOrder,
                request.Type,
                request.ObjectGroupId,
                request.ObjectGroupCode,
                request.ObjectGroupName,
                request.ObjectId,
                request.ObjectCode,
                request.ObjectName,
                request.ParentId,
                JsonConvert.SerializeObject(request.Files),
                request.DataOption1,
                request.DataOption2,
                request.DataOption3,
                request.DataOption4,
                request.DataOption5,
                request.DataOption6,
                request.DataOption7,
                request.DataOption8,
                request.DataOption9,
                request.DataOption10,
                request.DataOption11,
                request.DataOption12,
                request.DataOption13,
                request.DataOption14,
                request.DataOption15,
                request.DataOption16,
                request.DataOption17,
                request.DataOption18,
                request.DataOption19,
                request.DataOption20,
                request.DataOption21,
                request.DataOption22,
                request.DataOption23,
                request.DataOption24,
                request.DataOption25,
                request.DataOption26,
                request.DataOption27,
                request.DataOption28,
                request.DataOption29,
                request.DataOption30,
            addDetail
          );
            var result = await _mediator.SendCommand(PriceListAddCommand);
            if (result.IsValid == false && request.IsAuto == true && result.Errors[0].ToString() == "Code already exists")
            {
                int loopTime = 5;
                for (int i = 0; i < loopTime; i++)
                {
                    PriceListAddCommand.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    var res = await _mediator.SendCommand(PriceListAddCommand);
                    if (res.IsValid == true)
                    {
                        return Ok(res);
                    }
                }
            }
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditPriceListRequest request)
        {
            var priceListId = new Guid(request.Id);
            PriceListDto dataPriceList = await _mediator.Send(new PriceListQueryById(priceListId));
            if (dataPriceList == null) return BadRequest(new ValidationResult("Price list not exists"));
            var addDetail = request.details?.Select(x => new PriceListDetailDto()
            {
                Id = !string.IsNullOrEmpty(x.Id) ? new Guid(x.Id) : Guid.Empty,
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                UnitType = x.UnitType,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                CurrencyCode = x.CurrencyCode,
                CurrencyName = x.CurrencyName,
                QuantityMin = x.QuantityMin,
                Type = x.Type,
                FixPrice = x.FixPrice,
                TypeDiscount = x.TypeDiscount,
                DiscountRate = x.DiscountRate,
                DiscountValue = x.DiscountValue,
                DisplayOrder = x.DisplayOrder,
                Moq = x.Moq,
                IsMoq = x.IsMoq,
                UnitPriceBuy = x.UnitPriceBuy,
                Ratio = x.Ratio,
                ShippingCostsPercent = x.ShippingCostsPercent,
                TaxImportPercent = x.TaxImportPercent,
                TaxTTDBPercent = x.TaxTTDBPercent,
                TaxBVMTPercent = x.TaxBVMTPercent,
                TaxOtherPercent1 = x.TaxOtherPercent1,
                TaxOtherPercent2 = x.TaxOtherPercent2,
                Price = x.Price,
                Note = x.Note
            }).ToList();
            var detailIds = request.details?.Where(f => !string.IsNullOrEmpty(f.Id))
                                .Select(f => f.Id)
                                .ToList() ?? new List<string>();

            var deleteDetail = dataPriceList.Details
    .Where(x => !detailIds.Contains(x.Id.ToString()))
    .Select(x => new DeleteByIdDto { Id = x.Id })
    .ToList();

            var PriceListEditCommand = new PriceListEditCommand(
               priceListId,
              request.OrganizationId,
            request.Code,
                request.Name,
                request.Description,
                request.Status,
                request.StartDate,
                request.EndDate,
                request.Currency,
                request.CurrencyName,
                request.DisplayOrder,
                request.Type,
                request.ObjectGroupId,
                request.ObjectGroupCode,
                request.ObjectGroupName,
                request.ObjectId,
                request.ObjectCode,
                request.ObjectName,
                request.ParentId,
                JsonConvert.SerializeObject(request.Files),
                request.IsUploadFile,
                request.DataOption1,
                request.DataOption2,
                request.DataOption3,
                request.DataOption4,
                request.DataOption5,
                request.DataOption6,
                request.DataOption7,
                request.DataOption8,
                request.DataOption9,
                request.DataOption10,
                request.DataOption11,
                request.DataOption12,
                request.DataOption13,
                request.DataOption14,
                request.DataOption15,
                request.DataOption16,
                request.DataOption17,
                request.DataOption18,
                request.DataOption19,
                request.DataOption20,
                request.DataOption21,
                request.DataOption22,
                request.DataOption23,
                request.DataOption24,
                request.DataOption25,
                request.DataOption26,
                request.DataOption27,
                request.DataOption28,
                request.DataOption29,
                request.DataOption30,
              addDetail,
              deleteDetail
           );

            var result = await _mediator.SendCommand(PriceListEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (await _mediator.Send(new PriceListQueryById(id)) == null) return BadRequest(new ValidationResult("Group vendor not exists"));
          
            var result = await _mediator.SendCommand(new PriceListDeleteCommand(id));

            return Ok(result);
        }

        [HttpGet("export-excel/{id}")]
        public async Task<IActionResult> ExportExcel(Guid id)
        {
            try
            {
                var item = await _mediator.Send(new PriceListQueryById(id));

                string path = _environment.ContentRootPath;
                string file = path + "/Template/VendorPriceList.xlsx";
                string newfile = path + "/Print/" + "test" + ".xlsx";

                string[] deleteFiles = Directory.GetFiles(path + "/Print/");
                foreach (string deleteFile in deleteFiles)
                {
                    System.IO.File.Delete(deleteFile);
                }
                System.IO.File.Copy(file, newfile);

                string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

                string CellTextTemplate = "Table";

                Utilities.Utilities_RenderBodyExcel_1_Table<PriceListDetailDto, PriceListDto>.RenderBodyExcel_1_Table(item.Details.ToList(), item, newfile, file, CellTextTemplate);

                var filepath = Path.Combine(path, "Print", newfile);
                return File(System.IO.File.ReadAllBytes(filepath), "application/xlsx", System.IO.Path.GetFileName(filepath));
            }
            catch (Exception ex)
            {
                return BadRequest(new ValidationResult(ex.Message));
            }
        }
    }
}
