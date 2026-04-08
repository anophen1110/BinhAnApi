using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using EA.Domain.PO.Interfaces;
using EA.Infra.PO.Context;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestEditCancelController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly IPOContextProcedures _pOContextProcedures;

        public RequestEditCancelController(IContextUser context, IMediatorHandler mediator, IPOContextProcedures pOContextProcedures)
        {
            _context = context;
            _mediator = mediator;
            _pOContextProcedures= pOContextProcedures;
        }

        /// <summary>
        /// Nhập thông tin
        /// </summary>
        /// <param name="request">thông tin</param>
        /// <returns>notification</returns>
        public class AcctionRequest
        {
            public string Action { get; set; }
            public string DataJson { get; set; }
        }
        [HttpPost("action")]
        public async Task<IActionResult> Post([FromBody] AcctionRequest request)
        {
            var create = _context.GetUserId();
            var createName = _context.UserClaims.FullName;
            var createdDate = DateTime.Now;
            NetDevPack.Domain.OutputParameter<string> output = new NetDevPack.Domain.OutputParameter<string>();
            JObject x  = JObject.Parse(request.DataJson);
            x["createdBy"] = create;
            x["createdByName"] = createName;
            x["createdDate"] = createdDate;
            x["updatedBy"] = create;
            x["updatedByName"] = createName;
            x["updatedDate"] = createdDate;
            var result = await _pOContextProcedures.RequestEditCancelAction(request.Action, x.ToString(Formatting.None), output);
            var _err = (output.Value ?? "").Split(";");
            var _errText = _err.Length == 2 ? _err[1] : _err[0];
            var _errKey = _err.Length == 2 ? _err[0] : "";
            var _return = new { errors = _errText, key = _errKey, isValid = output.Value == null || output.Value == "" };
            return Ok(_return);
        }
    }
}
