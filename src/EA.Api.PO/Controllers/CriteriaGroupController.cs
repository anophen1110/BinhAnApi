using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CriteriaGroupController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;

        public CriteriaGroupController(IContextUser context, IMediatorHandler mediator)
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
            var rs = await _mediator.Send(new CriteriaGroupQueryById(id));
            return Ok(rs);
        }

        /// <summary>
        /// Lấy danh sách  theo phân trang
        /// </summary>
        /// <param name="request"> phân trang</param>
        /// <returns>List Asset</returns>
        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] FilterQuery request)
        {
            var query = new CriteriaGroupQueryPage(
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
        public async Task<IActionResult> Post([FromBody] CriteriaGroupRequest request)
        {
            var createdBy = _context.GetUserId();
            var createdByName = _context.UserName;
            var createdDate = DateTime.Now;
            var command = new AddCriteriaGroupCommand(
                Guid.NewGuid(),
                request.Code,
                request.Name,
                request.Status,
                request.SortOrder,
                request.Description,
                createdBy,
                createdByName,
                createdDate
                );
            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
        /// <summary>
        /// Cập nhật thông tin
        /// </summary>
        /// <param name="request">Thông  tin</param>
        /// <returns>notification</returns>
        [HttpPut("edit/{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] CriteriaGroupRequest request)
        {
            var updatedBy = _context.GetUserId();
            var updatedByName = _context.UserName;
            var updatedDate = DateTime.Now;
            var command = new EditCriteriaGroupCommand(
                 id,
                 request.Code,
                 request.Name,
                 request.Description,
                 request.Status,
                 request.SortOrder,
                 updatedBy,
                 updatedByName,
                 updatedDate
                 );

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }

        [HttpGet("combobox")]
        public async Task<IActionResult> ComboBox()
        {
            var query = new CriteriaGroupQueryCombobox();
            var result = await _mediator.Send(query);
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
            var command = new DeleteCriteriaGroupCommand(id);

            var result = await _mediator.SendCommand(command);

            return Ok(result);
        }
    }
}
