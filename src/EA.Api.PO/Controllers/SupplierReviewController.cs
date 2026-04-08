using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using EA.NetDevPack.Utilities;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierReviewController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly IContextUser _context;
        public SupplierReviewController(IMediatorHandler mediator, IContextUser context)
        {
            _mediator = mediator;
            _context = context;
        }

        /// <summary>
        /// Lấy thông tin 
        /// </summary>
        /// <param name="id">Thông tin</param>
        /// <returns>Asset</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var rs = await _mediator.Send(new SupplierReviewQueryById(id));
            return Ok(rs);
        }

        /// <summary>
        /// Lấy danh sách  theo phân trang
        /// </summary>
        /// <param name="request"> phân trang</param>
        /// <returns>List Asset</returns>
        [HttpGet("export/{id}")]
        public async Task<IActionResult> Excel(Guid id)
        {
            var query = new SupplierReviewExcelById(id);

            var rs = await _mediator.Send(query);
            if (rs != null)
            {
                return File(System.IO.File.ReadAllBytes(rs), "application/xlsx", System.IO.Path.GetFileName(rs));
            }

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
            var query = new SupplierReviewPagingQuery(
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
        /// <param name="request">thông tin</param>SupplierReview
        /// <returns>notification</returns>
        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] SupplierReviewRequest request)
        {
            var id = Guid.NewGuid();
            var createdBy = _context.GetUserId();
            var createdByName = _context.UserName;
            var createdDate = DateTime.Now;
            var detail = ObjectMapper<SupplierReviewDetailRequest, SupplierReviewDetailDto>.MapToList<SupplierReviewDetailDto>(request.Detail)
                .Select(x =>
                {
                    x.Id = Guid.NewGuid();
                    x.SupplierReviewsId = id;
                    x.DataEvaluete = JsonConvert.SerializeObject(x.DataEvaluete);
                    return x;
                }).ToList();

            var command = new AddSupplierReviewCommand(
                id,
                request.OrganizationId,
                request.Name,
                request.EvaluationsType,
                request.Status,
                request.Month,
                request.Quarterly,
                request.Year,
                request.StartDate,
                request.EndDate,
                request.Description,
                createdBy,
                createdByName,
                createdDate,
                JsonConvert.SerializeObject(request.Files),
                request.ObjectId,
                request.ObjectCode,
                request.ObjectName,
                request.TotalMark,
                request.TextField1,
                request.TextField2,
                request.TextField3,
                request.TextField4,
                request.TextField5,
                detail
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
        public async Task<IActionResult> Put(Guid id, [FromBody] SupplierReviewRequest request)
        {
            if (request.IsUploadFile != null && request.IsUploadFile == true)
            {
                var rs = await _mediator.SendCommand(new SupplierReviewUploadFileCommand(id, JsonConvert.SerializeObject(request.Files)));
                return Ok(rs);
            }
            var updatedBy = _context.GetUserId();
            var updatedByName = _context.UserName;
            var updatedDate = DateTime.Now;

            var detail = ObjectMapper<SupplierReviewDetailRequest, SupplierReviewDetailDto>.MapToList<SupplierReviewDetailDto>(request.Detail)
                .Select(x =>
                {
                    x.SupplierReviewsId = id;
                    x.DataEvaluete = JsonConvert.SerializeObject(x.DataEvaluete);
                    return x;
                }).ToList();

            var command = new EditSupplierReviewCommand(
                id,
                request.OrganizationId,
                request.Name,
                request.EvaluationsType,
                request.Status,
                request.Month,
                request.Quarterly,
                request.Year,
                request.StartDate,
                request.EndDate,
                request.Description,
                updatedBy,
                updatedByName,
                updatedDate,
                 JsonConvert.SerializeObject(request.Files),
                request.ObjectId,
                request.ObjectCode,
                request.ObjectName,
                request.TotalMark,
                request.TextField1,
                request.TextField2,
                request.TextField3,
                request.TextField4,
                request.TextField5,
                detail,
                request.Deletes
                );

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
        /*[HttpPut("sort")]
        public async Task<IActionResult> Sort([FromBody] SupplierReviewSortRequest request)
        {
            var datas = request.ListGuid.Select(x => new SupplierReviewSortDto
            {
                Id = x.Id,
                SortOrder = x.SortOrder
            });

            var command = new SupplierReviewSortCommand(datas);

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
*/
        /// <summary>
        /// xoá
        /// </summary>
        /// <param name="id">Mã</param  >
        /// <returns>notification</returns>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteSupplierReviewCommand(id);

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
    }
}
