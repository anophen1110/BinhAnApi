using DocumentFormat.OpenXml.Office2010.Excel;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using EA.NetDevPack.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseContractController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PurchaseContractController> _logger;
        public PurchaseContractController(IMediatorHandler mediator, IContextUser context, ILogger<PurchaseContractController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] ComboBoxRequest request)
        {
            var result = await _mediator.Send(new PurchaseContractQueryComboBox(request.Status));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] FilterQuery request)
        {
            var query = new PurchaseContractPagingQuery(request.Keyword, request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-po-reference/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var query = new GetPurchaseOrderByContractDetailId(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("get-by-id")]
        public async Task<IActionResult> Get([FromQuery] GetItemRequest rq)
        {
            PurchaseContractQueryById queryById = new PurchaseContractQueryById(rq.Id, rq.CultureName);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddPurchaseContractRequest request)
        {
            var id = Guid.NewGuid();
            int UsedStatus = 1;
            var code = request.Code;
            if (request.IsAuto == 1)
            {
                code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
            }
            else
            {
                var useCodeCommand = new UseCodeCommand(
                    request.ModuleCode,
                    code
                    );
                _mediator.SendCommand(useCodeCommand);
            }
            if (request.SignDate is not null)
            {
                request.SignDate = Convert.ToDateTime(request.SignDate);
            }
            if (request.StartDate is not null)
            {
                request.StartDate = Convert.ToDateTime(request.StartDate);
            }
            if (request.EndDate is not null)
            {
                request.EndDate = Convert.ToDateTime(request.EndDate);
            }
            if (request.DeliveryDate is not null)
            {
                request.DeliveryDate = Convert.ToDateTime(request.DeliveryDate);
            }
            if (request.PaymentDate is not null)
            {
                request.PaymentDate = Convert.ToDateTime(request.PaymentDate);
            }
            if (request.ApproveDate is not null)
            {
                request.ApproveDate = Convert.ToDateTime(request.ApproveDate);
            }
            if (request.FromOrderStartDate is not null)
            {
                request.FromOrderStartDate = Convert.ToDateTime(request.FromOrderStartDate);
            }
            if (request.FromOrderEndDate is not null)
            {
                request.FromOrderEndDate = Convert.ToDateTime(request.FromOrderEndDate);
            }
            if (request.LiquidationDate is not null)
            {
                request.LiquidationDate = Convert.ToDateTime(request.LiquidationDate);
            }
            var listDetail = ObjectMapper<AddPurchaseContractDetailRequest, PurchaseProductDto>.MapToList<PurchaseProductDto>(request.ListDetail?.Select((x, i) =>
            {
                var _id = Guid.NewGuid();
                x.Id = _id;
                x.ContractId = id;
                x.DisplayOrder = i + 1;
                return x;
            }).ToList());
            request.TotalAmount = listDetail.Sum(x=>x.TotalAmount);
            var PurchaseContractAddCommand = new PurchaseContractAddCommand(
                id,
                request.OrganizationId,
                code,
                request.Name,
                request.Type,
                request.ParentId,
                request.ParentCode,
                request.AbstractText,
                request.ContractTypeId,
                request.ContractTypeCode,
                request.ContractTypeName,
                request.SignDate,
                request.StartDate,
                request.EndDate,
                request.TaxCode,
                request.DeliveryDate,
                request.PaymentDate,
                request.VendorId,
                request.VendorName,
                request.VendorCode,
                request.VendorContactId,
                request.VendorContactName,
                request.VendorAddressId,
                request.VendorAddress,
                request.DiscountType,
                request.DiscountPercent,
                request.CurrencyName,
                request.CurrencyCode,
                request.GroupEmployeeId,
                request.GroupEmployeeCode,
                request.GroupEmployeeName,
                request.PurchaseEmployeeId,
                request.PurchaseEmployeeCode,
                request.PurchaseEmployeeName,
                request.DeliveryAddress,
                request.Note,
                request.Status,
                request.ContractTermId,
                request.ContractTermName,
                request.ContractTermContent,
                request.PaymentTermId,
                request.PaymentTermName,
                request.PaymentMethodId,
                request.PaymentMethodName,
                request.FromOrder,
                request.FromOrderStartDate,
                request.FromOrderEndDate,
                request.IsBeforeUsingSoftware,
                request.ValueImplemented,
                request.ValuePaid,
                request.ExchangeRate,
                request.Calculation,
                request.TotalAmount,
                JsonConvert.SerializeObject(request.Files),
                request.RepresentedSale,
                request.RepresentedSaleId,
                request.RepresentedPurchase,
                request.RepresentedPurchaseId,
                request.PurchaseForm,
                request.ObjectDeclareTax,
                request.ObjectDeclareTaxName,
                request.PaymentUnitId,
                request.PaymentUnitName,
                request.AccountNumber,
                request.BankId,
                request.BankCode,
                request.BankName,
                request.BankBranch,
                request.Module,
                request.TextField1,
                request.TextField2,
                request.TextField3,
                request.TextField4,
                request.TextField5,
                request.TextField6,
                request.TextField7,
                request.TextField8,
                request.TextField9,
                request.TextField10,
                request.TextField11,
                request.TextField12,
                request.TextField13,
                request.TextField14,
                request.TextField15,
                request.DecimalField1,
                request.DecimalField2,
                request.DecimalField3,
                request.DecimalField4,
                request.DecimalField5,
                request.DecimalField6,
                request.DecimalField7,
                request.DecimalField8,
                request.DecimalField9,
                request.DecimalField10,
                request.IntField1,
                request.IntField2,
                request.IntField3,
                request.IntField4,
                request.IntField5,
                request.BoolField1,
                request.BoolField2,
                request.BoolField3,
                request.BoolField4,
                request.BoolField5,
                request.DateField1,
                request.DateField2,
                request.DateField3,
                request.DateField4,
                request.DateField5,
                listDetail,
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
request.DataOption31,
request.DataOption32,
request.DataOption33,
request.DataOption34,
request.DataOption35,
request.DataOption36,
request.DataOption37,
request.DataOption38,
request.DataOption39,
request.DataOption40,
request.DataOption41,
request.DataOption42,
request.DataOption43,
request.DataOption44,
request.DataOption45,
request.DataOption46,
request.DataOption47,
request.DataOption48,
request.DataOption49,
request.DataOption50,
request.DataOption51,
request.DataOption52,
request.DataOption53,
request.DataOption54,
request.DataOption55,
request.DataOption56,
request.DataOption57,
request.DataOption58,
request.DataOption59,
request.DataOption60,
request.DataOption61,
request.DataOption62,
request.DataOption63,
request.DataOption64,
request.DataOption65,
request.DataOption66,
request.DataOption67,
request.DataOption68,
request.DataOption69,
request.DataOption70,
request.DataOption71,
request.DataOption72,
request.DataOption73,
request.DataOption74,
request.DataOption75,
request.DataOption76,
request.DataOption77,
request.DataOption78,
request.DataOption79,
request.DataOption80,
request.DataOption81,
request.DataOption82,
request.DataOption83,
request.DataOption84,
request.DataOption85,
request.DataOption86,
request.DataOption87,
request.DataOption88,
request.DataOption89,
request.DataOption90,
request.DataOption91,
request.DataOption92,
request.DataOption93,
request.DataOption94,
request.DataOption95,
request.DataOption96,
request.DataOption97,
request.DataOption98,
request.DataOption99,
request.DataOption100
          );
            var result = await _mediator.SendCommand(PurchaseContractAddCommand);
            if (result.IsValid == false && request.IsAuto == 1 && result.Errors[0].ToString() == "contractNumber AlreadyExists")
            {
                int loopTime = 5;
                for (int i = 0; i < loopTime; i++)
                {
                    PurchaseContractAddCommand.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    var res = await _mediator.SendCommand(PurchaseContractAddCommand);
                    if (res.IsValid == true)
                    {
                        return Ok(res);
                    }
                }
            }
            return Ok(result);
        }

        [HttpPut("edit-a-part")]
        public async Task<IActionResult> PutAPart([FromBody] EditAPartPurchaseContractRequest request)
        {
            var item = new PurchaseContractEditAPartCommand(
                request.Id,
                request.ContractTermId,
                request.ContractTermName,
                request.ContractTermContent
                );
            var result = await _mediator.SendCommand(item);
            return Ok(result);
        }
        [HttpPut("liquidation")]
        public async Task<IActionResult> Put([FromBody] ContractLiquidRequest request)
        {
            var item = new LiquidationContractCommand(request.Id, request.LiquidationReason, request.LiquidationDate, request.ValueLiquidation);
            var ressult = await _mediator.SendCommand(item);
            return Ok(ressult);
        }
        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditPurchaseContractRequest request)
        {
            PurchaseContractDto dataPurchaseContract = await _mediator.Send(new PurchaseContractQueryById(request.Id));

            if (dataPurchaseContract == null) return BadRequest(new ValidationResult("PurchaseContract not exists"));
            if (request.IsUploadFile != null && request.IsUploadFile == true)
            {
                var purchaseContractUploadFileCommand = new PurchaseContractUploadFileCommand(request.Id, JsonConvert.SerializeObject(request.Files));
                var rs = await _mediator.SendCommand(purchaseContractUploadFileCommand);
                return Ok(rs);
            }
            if (request.SignDate is not null)
            {
                request.SignDate = Convert.ToDateTime(request.SignDate).ToLocalTime();
            }
            if (request.StartDate is not null)
            {
                request.StartDate = Convert.ToDateTime(request.StartDate).ToLocalTime();
            }
            if (request.EndDate is not null)
            {
                request.EndDate = Convert.ToDateTime(request.EndDate).ToLocalTime();
            }
            if (request.DeliveryDate is not null)
            {
                request.DeliveryDate = Convert.ToDateTime(request.DeliveryDate).ToLocalTime();
            }
            if (request.PaymentDate is not null)
            {
                request.PaymentDate = Convert.ToDateTime(request.PaymentDate).ToLocalTime();
            }
            if (request.ApproveDate is not null)
            {
                request.ApproveDate = Convert.ToDateTime(request.ApproveDate).ToLocalTime();
            }
            if (request.FromOrderStartDate is not null)
            {
                request.FromOrderStartDate = Convert.ToDateTime(request.FromOrderStartDate).ToLocalTime();
            }
            if (request.FromOrderEndDate is not null)
            {
                request.FromOrderEndDate = Convert.ToDateTime(request.FromOrderEndDate).ToLocalTime();
            }
            if (request.LiquidationDate is not null)
            {
                request.LiquidationDate = Convert.ToDateTime(request.LiquidationDate).ToLocalTime();
            }
            var listDetail = ObjectMapper<EditPurchaseContractDetailRequest, PurchaseProductDto>.MapToList<PurchaseProductDto>(request.ListDetail?.Select((x, i) =>
            {
                x.Id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id);
                x.ContractId = x.Id;
                x.DisplayOrder = i + 1;
                return x;
            }).ToList());
            request.TotalAmount = listDetail.Sum(x => x.TotalAmount);
            var PurchaseContractEditCommand = new PurchaseContractEditCommand(
                request.Id,
                request.Code,
                request.Name,
                request.Type,
                request.ParentId,
                request.ParentCode,
                request.AbstractText,
                request.ContractTypeId,
                request.ContractTypeCode,
                request.ContractTypeName,
                request.SignDate,
                request.StartDate,
                request.EndDate,
                request.TaxCode,
                request.DeliveryDate,
                request.PaymentDate,
                request.VendorId,
                request.VendorName,
                request.VendorCode,
                request.VendorContactId,
                request.VendorContactName,
                request.VendorAddressId,
                request.VendorAddress,
                request.DiscountType,
                request.DiscountPercent,
                request.CurrencyName,
                request.CurrencyCode,
                request.GroupEmployeeId,
                request.GroupEmployeeCode,
                request.GroupEmployeeName,
                request.PurchaseEmployeeId,
                request.PurchaseEmployeeCode,
                request.PurchaseEmployeeName,
                request.DeliveryAddress,
                request.Note,
                request.Status,
                request.ContractTermId,
                request.ContractTermName,
                request.ContractTermContent,
                request.PaymentTermId,
                request.PaymentTermName,
                request.PaymentMethodId,
                request.PaymentMethodName,
                request.FromOrder,
                request.FromOrderStartDate,
                request.FromOrderEndDate,
                request.IsBeforeUsingSoftware,
                request.ValueImplemented,
                request.ValuePaid,
                request.ExchangeRate,
                request.Calculation,
                request.TotalAmount,
                JsonConvert.SerializeObject(request.Files),
                request.RepresentedSale,
                request.RepresentedSaleId,
                request.RepresentedPurchase,
                request.RepresentedPurchaseId,
                request.PurchaseForm,
                request.ObjectDeclareTax,
                request.ObjectDeclareTaxName,
                request.PaymentUnitId,
                request.PaymentUnitName,
                request.AccountNumber,
                request.BankId,
                request.BankCode,
                request.BankName,
                request.BankBranch,
                request.Module,
                request.TextField1,
                request.TextField2,
                request.TextField3,
                request.TextField4,
                request.TextField5,
                request.TextField6,
                request.TextField7,
                request.TextField8,
                request.TextField9,
                request.TextField10,
                request.TextField11,
                request.TextField12,
                request.TextField13,
                request.TextField14,
                request.TextField15,
                request.DecimalField1,
                request.DecimalField2,
                request.DecimalField3,
                request.DecimalField4,
                request.DecimalField5,
                request.DecimalField6,
                request.DecimalField7,
                request.DecimalField8,
                request.DecimalField9,
                request.DecimalField10,
                request.IntField1,
                request.IntField2,
                request.IntField3,
                request.IntField4,
                request.IntField5,
                request.BoolField1,
                request.BoolField2,
                request.BoolField3,
                request.BoolField4,
                request.BoolField5,
                request.DateField1,
                request.DateField2,
                request.DateField3,
                request.DateField4,
                request.DateField5,
                listDetail,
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
request.DataOption31,
request.DataOption32,
request.DataOption33,
request.DataOption34,
request.DataOption35,
request.DataOption36,
request.DataOption37,
request.DataOption38,
request.DataOption39,
request.DataOption40,
request.DataOption41,
request.DataOption42,
request.DataOption43,
request.DataOption44,
request.DataOption45,
request.DataOption46,
request.DataOption47,
request.DataOption48,
request.DataOption49,
request.DataOption50,
request.DataOption51,
request.DataOption52,
request.DataOption53,
request.DataOption54,
request.DataOption55,
request.DataOption56,
request.DataOption57,
request.DataOption58,
request.DataOption59,
request.DataOption60,
request.DataOption61,
request.DataOption62,
request.DataOption63,
request.DataOption64,
request.DataOption65,
request.DataOption66,
request.DataOption67,
request.DataOption68,
request.DataOption69,
request.DataOption70,
request.DataOption71,
request.DataOption72,
request.DataOption73,
request.DataOption74,
request.DataOption75,
request.DataOption76,
request.DataOption77,
request.DataOption78,
request.DataOption79,
request.DataOption80,
request.DataOption81,
request.DataOption82,
request.DataOption83,
request.DataOption84,
request.DataOption85,
request.DataOption86,
request.DataOption87,
request.DataOption88,
request.DataOption89,
request.DataOption90,
request.DataOption91,
request.DataOption92,
request.DataOption93,
request.DataOption94,
request.DataOption95,
request.DataOption96,
request.DataOption97,
request.DataOption98,
request.DataOption99,
request.DataOption100
           );

            var result = await _mediator.SendCommand(PurchaseContractEditCommand);

            return Ok(result);
        }
        [HttpPut("process")]
        public async Task<IActionResult> Put([FromBody] ProcessPurchaseContractRequest request)
        {
            var _id = new Guid(request.Id);
            PurchaseContractDto dataPurchaseRequest = await _mediator.Send(new PurchaseContractQueryById(_id));
            if (dataPurchaseRequest == null) return BadRequest(new ValidationResult("PurchaseContract not exists"));
            var item = new PurchaseContractProcessCommand(
                _id,
                request.Status,
                request.ApproveComment
           );

            var result = await _mediator.SendCommand(item);
            return Ok(result);
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var PurchaseContractId = new Guid(id);
            if (await _mediator.Send(new PurchaseContractQueryById(PurchaseContractId)) == null) return BadRequest(new ValidationResult("PurchaseContract not exists"));

            var result = await _mediator.SendCommand(new PurchaseContractDeleteCommand(PurchaseContractId));

            return Ok(result);
        }
        [HttpPost("validate-excel")]
        public async Task<IActionResult> ValidateExcel([FromForm] ValidateExcelPurchaseContractDetail request)
        {
            List<ExcelValidateField> listField = new List<ExcelValidateField>();

            var stringProps = request
               .GetType()
               .GetProperties()
               .Where(p => p.Name != "HeaderRow" && (Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType) == typeof(int));
            foreach (var item in stringProps)
            {
                listField.Add(new ExcelValidateField() { Field = item.Name, IndexColumn = (int?)item.GetValue(request) });
            };

            var data = new ValidateExcelPurchaseContractDetailQuery(request.File,
                                                        request.SheetId,
                                                        request.HeaderRow,
                                                        request.OrganizationId,
                                                        listField);
            var result = await _mediator.Send(data);
            return Ok(result);
        }
    }
}
