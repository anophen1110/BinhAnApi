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
    public class TargetSetupController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;

        public TargetSetupController(IContextUser context, IMediatorHandler mediator)
        {
            _context = context;
            _mediator = mediator;
        }
        /// <summary>
        /// Lấy thông tin 
        /// </summary>
        /// <param name="id">Thông tin</param>
        /// <returns>Asset</returns>
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            var rs = await _mediator.Send(new TargetSetupQueryAll());
            return Ok(rs);
        }

        /// <summary>
        /// Lấy thông tin 
        /// </summary>
        /// <param name="id">Thông tin</param>
        /// <returns>Asset</returns>
        [HttpPost("get")]
        public async Task<IActionResult> Get(IEnumerable<Guid> ids)
        {
            var rs = await _mediator.Send(new TargetSetupQueryById(ids));
            return Ok(rs);
        }

        [HttpGet("get-by-parentid")]
        public async Task<IActionResult> Get([FromQuery] Guid? id)
        {
            var rs = await _mediator.Send(new TargetSetupQueryByParentId(id));
            return Ok(rs);
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List Asset</returns>
        [HttpGet("get-listbox")]
        public async Task<IActionResult> GetList()
        {

            var result = await _mediator.Send(new TargetSetupListboxQuery());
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
            var query = new TargetSetupQuery(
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
        public async Task<IActionResult> Post([FromBody] IEnumerable<TargetSetupRequest> request)
        {
            var createdBy = _context.GetUserId();
            var createdByName = _context.UserName;
            var createdDate = DateTime.Now;
            var detail = request?.Select(x => new TargetSetupDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Formula = x.Formula,
                ParentId = x.ParentId,
                Description = x.Description,
                MaximumScore = x.MaximumScore,
                SortOrder = x.SortOrder,
                Status = x.Status,
                MethodEvaluete = x.MethodEvaluete,
                CriteriaGroupId = x.CriteriaGroupId,
                PassingScore = x.PassingScore,
                CreatedBy = createdBy,
                CreatedByName = createdByName,
                CreatedDate = createdDate

            });

            var command = new AddTargetSetupCommand(detail);

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
        /// <summary>
        /// Cập nhật thông tin
        /// </summary>
        /// <param name="request">Thông  tin</param>
        /// <returns>notification</returns>
        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditTargetSetupRequest request)
        {
            var updatedBy = _context.GetUserId();
            var updatedByName = _context.UserName;
            var updatedDate = DateTime.Now;
            var detail = request.Detail?.Select(x => new TargetSetupDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Formula = x.Formula,
                ParentId = x.ParentId,
                Description = x.Description,
                MaximumScore = x.MaximumScore,
                SortOrder = x.SortOrder,
                Status = x.Status,
                MethodEvaluete = x.MethodEvaluete,
                CriteriaGroupId = x.CriteriaGroupId,
                PassingScore = x.PassingScore,
                UpdatedBy = updatedBy,
                UpdatedByName = updatedByName,
                UpdatedDate = updatedDate
            });

            var command = new EditTargetSetupCommand(detail, request.Deletes);

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
        [HttpPut("sort")]
        public async Task<IActionResult> Sort([FromBody] TargetSetupSortRequest request)
        {
            var datas = request.ListGuid.Select(x => new TargetSetupSortDto
            {
                Id = x.Id,
                SortOrder = x.SortOrder
            });

            var command = new TargetSetupSortCommand(datas);

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }

        /// <summary>
        /// xoá
        /// </summary>
        /// <param name="id">Mã</param  >
        /// <returns>notification</returns>
        [HttpPost("delete")]
        public async Task<IActionResult> Delete(IEnumerable<Guid> id)
        {
            var command = new DeleteTargetSetupCommand(id);

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
    }
}
