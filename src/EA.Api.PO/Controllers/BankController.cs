using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.Queries;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;

        public BankController(IContextUser context, IMediatorHandler mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        /// <summary>
        /// Lấy thông tin 
        /// </summary>
        /// <param name="id">Thông tin</param>
        /// <returns>Asset</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var rs = await _mediator.Send(new BankQueryById(id));
            return Ok(rs);
        }

        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List Asset</returns>
        [HttpGet("get-listbox")]
        public async Task<IActionResult> GetList([FromQuery] ListboxBankRequest request)
        {
            var result = await _mediator.Send(new BankListboxQuery(request.Keyword ?? "", request.ToBaseQuery()));
            return Ok(result);
        }

        /// <summary>
        /// Lấy danh sách  theo phân trang
        /// </summary>
        /// <param name="request"> phân trang</param>
        /// <returns>List Asset</returns>
        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] FilterQuery request)
        {
            var query = new BankPagingQuery(
               request.Keyword ?? "",
               request.Filter ?? "",
               request.Order ?? "",
               request.PageNumber,
               request.PageSize);

            var result = await _mediator.Send(query);
            return Ok(result);

        }

        /// <summary>
        /// Nhập thông tin
        /// </summary>
        /// <param name="request">thông tin</param>
        /// <returns>notification</returns>
        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] BankRequest request)
        {
            var command = new AddBankCommand(Guid.NewGuid(),
                                             request.Code,
                                             request.Name,
                                             request.ShortName,
                                             request.EnglishName,
                                             request.Address,
                                             request.DisplayOrder,
                                             request.Status,
                                             request.Note,
                                             request.SwiftCode,
                                             request.Image);

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
        /// <summary>
        /// Cập nhật thông tin
        /// </summary>
        /// <param name="request">Thông  tin</param>
        /// <returns>notification</returns>
        [HttpPut("edit/{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] BankRequest request)
        {
            var command = new EditBankCommand(id,
                                              request.Code,
                                              request.Name,
                                              request.ShortName,
                                              request.EnglishName,
                                              request.Address,
                                              request.DisplayOrder,
                                              request.Status,
                                              request.Note,
                                             request.SwiftCode,
                                              request.Image);

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
        /// <summary>
        /// xoá
        /// </summary>
        /// <param name="id">Mã</param  >
        /// <returns>notification</returns>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteBankCommand(id);

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
    }
}
