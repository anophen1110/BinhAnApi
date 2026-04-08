using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentInfomationController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PaymentInfomationController> _logger;
        public PaymentInfomationController(IMediatorHandler mediator, ILogger<PaymentInfomationController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public class QueryPaymentInfo: FilterQuery
        {
            public string? TypeSumAmount { get; set; }
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] QueryPaymentInfo request)
        {
            var query = new PaymentInfomationPagingQuery(request.Keyword, request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize, request.TypeSumAmount);
            var result = await _mediator.Send(query);
            return Ok(result);
        }


        [HttpGet("get-by-order/{id}")]
        public async Task<IActionResult> Paging(Guid id)
        {
            var result = await _mediator.Send(new PaymentInfomationQueryByOrder(id));
            return Ok(result);
        }
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new PaymentInfomationQueryById(id));
            return Ok(result);
        }
        
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] PaymentInfomationRequest request)
        {
            var id = Guid.NewGuid();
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
            List<PaymentInfomationDto> childs = new List<PaymentInfomationDto>();
            if (request.Child.Count >0)
            {
                foreach (var x in request.Child)
                {
                    var a = new PaymentInfomationDto();
                    a.Id = Guid.NewGuid();
                    a.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    a.RecordCode= x.RecordCode;
                    a.RecordId= x.RecordId;
                    a.Type= x.Type;
                    a.Amount= x.Amount;
                    a.Date= request.Date;
                    a.PaymentMethodId = request.PaymentMethodId;
                    a.PaymentMethodCode = request.PaymentMethodCode;
                    a.PaymentMethodName = request.PaymentMethodName;
                    a.VendorId = request.VendorId;
                    a.VendorCode = request.VendorCode;
                    a.VendorName = request.VendorName;
                    a.AccBankReceiveId = request.AccBankReceiveId;
                    a.AccBankReceiveName = request.AccBankReceiveName;
                    a.AccBankReceiveNumber = request.AccBankReceiveNumber;
                    a.BankId = request.BankId;
                    a.BankCode = request.BankCode;
                    a.BankName = request.BankName;
                    a.BankBranch = request.BankBranch;
                    a.BankShortName = request.BankShortName;
                    a.EmployeeId = request.EmployeeId;
                    a.EmployeeCode = request.EmployeeCode;
                    a.EmployeeName = request.EmployeeName;
                    a.CurrencyCode = request.CurrencyCode;
                    a.Calculation = request.Calculation;
                    a.ExchangeRate = request.ExchangeRate;
                    a.Reason = request.Reason;
                    a.Status = request.Status;
                    a.PaymentInfomationId = id;
                    childs.Add(a);
                }
            }

            var result = await _mediator.SendCommand(new PaymentInfomationAddCommand(
                id,
                Code,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.RecordId,
                request.RecordCode,
                request.TypeRecord,
                request.Type,
                request.Date,
                request.PaymentMethodId,
                request.PaymentMethodCode,
                request.PaymentMethodName,
                request.AccBankReceiveId,
                request.AccBankReceiveName,
                request.AccBankReceiveNumber,
                request.BankId,
                request.BankCode,
                request.BankName,
                request.BankBranch,
                request.BankShortName,
                request.EmployeeId,
                request.EmployeeCode,
                request.EmployeeName,
                request.CurrencyCode,
                request.Calculation,
                request.ExchangeRate,
                request.Reason,
                request.Amount,
                request.Status,
                JsonConvert.SerializeObject(request.Files),
                childs
            ));
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] PaymentInfomationRequest request)
        {
            if (request.IsUploadFile != null && request.IsUploadFile == true)
            {
                var rs = await _mediator.SendCommand(new PaymentInfomationUploadFileCommand((Guid)request.Id, JsonConvert.SerializeObject(request.Files)));
                return Ok(rs);
            }
            List<PaymentInfomationDto> childs = new List<PaymentInfomationDto>();
            if (request.Child.Count >0)
            {
                foreach (var x in request.Child)
                {
                    var a = new PaymentInfomationDto();
                    a.Id = (Guid)((x.Id == null || x.Id == Guid.Empty) ? Guid.NewGuid() : x.Id);
                    a.Code = (x.Id == null || x.Id == Guid.Empty) ? await _mediator.Send(new GetCodeQuery(request.ModuleCode, 1)) : x.Code;
                    a.RecordCode= x.RecordCode;
                    a.RecordId= x.RecordId;
                    a.Type= x.Type;
                    a.Amount= x.Amount;
                    a.Date= request.Date;
                    a.PaymentMethodId = request.PaymentMethodId;
                    a.PaymentMethodCode = request.PaymentMethodCode;
                    a.PaymentMethodName = request.PaymentMethodName;
                    a.VendorId = request.VendorId;
                    a.VendorCode = request.VendorCode;
                    a.VendorName = request.VendorName;
                    a.AccBankReceiveId = request.AccBankReceiveId;
                    a.AccBankReceiveName = request.AccBankReceiveName;
                    a.AccBankReceiveNumber = request.AccBankReceiveNumber;
                    a.BankId = request.BankId;
                    a.BankCode = request.BankCode;
                    a.BankName = request.BankName;
                    a.BankBranch = request.BankBranch;
                    a.BankShortName = request.BankShortName;
                    a.EmployeeId = request.EmployeeId;
                    a.EmployeeCode = request.EmployeeCode;
                    a.EmployeeName = request.EmployeeName;
                    a.CurrencyCode = request.CurrencyCode;
                    a.Calculation = request.Calculation;
                    a.ExchangeRate = request.ExchangeRate;
                    a.Reason = request.Reason;
                    a.Status = request.Status;
                    a.PaymentInfomationId = request.Id;
                    childs.Add(a);
                }
            }
            var result = await _mediator.SendCommand(new PaymentInfomationEditCommand(
                (Guid)request.Id,
                request.Code,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.RecordId,
                request.RecordCode,
                request.TypeRecord,
                request.Type,
                request.Date,
                request.PaymentMethodId,
                request.PaymentMethodCode,
                request.PaymentMethodName,
                request.AccBankReceiveId,
                request.AccBankReceiveName,
                request.AccBankReceiveNumber,
                request.BankId,
                request.BankCode,
                request.BankName,
                request.BankBranch,
                request.BankShortName,
                request.EmployeeId,
                request.EmployeeCode,
                request.EmployeeName,
                request.CurrencyCode,
                request.Calculation,
                request.ExchangeRate,
                request.Reason,
                request.Amount,
                request.Status,
                JsonConvert.SerializeObject(request.Files),
                childs
            ));
            return Ok(result);
        }
        
        [HttpPost("add-range")]
        public async Task<IActionResult> Add([FromBody] EditPaymentInfomationRequest request)
        {
            List<PaymentInfomationDto> item = new List<PaymentInfomationDto>();
            if (request.List.Count > 0)
            {
                foreach(var x in request.List)
                {
                    x.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, 1));
                    x.Id = Guid.NewGuid();
                    item.Add(x);
                }

            }
            var result = await _mediator.SendCommand(new PaymentInfomationAddRangeCommand(item));
            return Ok(result);
        }

        [HttpPut("edit-range")]
        public async Task<IActionResult> Put([FromBody] EditPaymentInfomationRequest request)
        {
            List<PaymentInfomationDto> item = new List<PaymentInfomationDto>();
            if (request.List.Count > 0)
            {
                foreach (var x in request.List)
                {
                    x.Code = (x.Id == null || x.Id == Guid.Empty) ?  await _mediator.Send(new GetCodeQuery(request.ModuleCode, 1)) : x.Code;
                    x.Id = (x.Id == null || x.Id == Guid.Empty) ? Guid.NewGuid() : x.Id;
                    item.Add(x);
                }

            }
            var result = await _mediator.SendCommand(new PaymentInfomationEditRangeCommand(request.Id, item));
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.SendCommand(new PaymentInfomationDeleteCommand(id));

            return Ok(result);
        }
    }
}