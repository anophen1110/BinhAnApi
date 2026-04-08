using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Domain;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Data;
using EA.NetDevPack.Context;
using EA.NetDevPack.Models;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelpPOController : ControllerBase
    {
        private readonly IPOContextProcedures _pOContextProcedures;
        private readonly ICoreRepository _masterRepository;
        private readonly IContextUser _context;
        public HelpPOController(
            IPOContextProcedures pOContextProcedures, ICoreRepository masterRepository, IContextUser contextUser)
        {
            _pOContextProcedures = pOContextProcedures;
            _masterRepository = masterRepository;
            _context = contextUser;
        }
        public class GetOptionParam
        {
            public string? StateId { get; set; }
        }
        public class GetSettingConfigByGroupRequest
        {
            public Guid GroupId { get; set; }
        }

        /// <summary>
        /// Hàm xem với bảng lưu giá trị sys_help_configs
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost("get-help")]
        public async Task<IActionResult> GetHelp([FromBody] GetHelpRequest obj)
        {
            try
            {
                var _return = await _pOContextProcedures.SYS_SETTING_HELP_GETSAsync(
                    obj.StateId,
                    obj.OrganizationGuid,
                    obj.Version,
                    obj.ModuleCode,
                    obj.Code,
                    obj.Action,
                    obj.Type);

                return Ok(_return);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        public static DataTable ConvertToDataTableHelp(List<HelpItem> items)
        {
            var table = new DataTable();

            table.Columns.Add("Id", typeof(Guid));
            table.Columns.Add("Code", typeof(string));
            table.Columns.Add("OrganizationGuid", typeof(Guid));
            table.Columns.Add("StateId", typeof(string));
            table.Columns.Add("CreatedBy", typeof(Guid));
            table.Columns.Add("CreatedByName", typeof(string));
            table.Columns.Add("CreatedDate", typeof(DateTime));
            table.Columns.Add("UpdatedBy", typeof(Guid));
            table.Columns.Add("UpdatedByName", typeof(string));
            table.Columns.Add("UpdatedDate", typeof(DateTime));
            table.Columns.Add("IsActive", typeof(bool));
            table.Columns.Add("SortOrder", typeof(decimal));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("IsDelete", typeof(bool));
            table.Columns.Add("ParentId", typeof(Guid));
            table.Columns.Add("Title", typeof(string));
            table.Columns.Add("ModuleCode", typeof(string));
            table.Columns.Add("Content", typeof(string));
            table.Columns.Add("Keyword", typeof(string));
            table.Columns.Add("ViewCount", typeof(int));
            table.Columns.Add("FileData", typeof(byte[]));
            table.Columns.Add("ReadMinute", typeof(int));
            table.Columns.Add("Comment", typeof(string));
            table.Columns.Add("Version", typeof(string));
            table.Columns.Add("LanguageCode", typeof(string));
            table.Columns.Add("RefCode", typeof(string));

            foreach (var item in items)
            {
                table.Rows.Add(
                    item.Id,
                    item.Code ?? null,
                    item.OrganizationGuid,
                    item.StateId,
                    item.CreatedBy ?? null,
                    item.CreatedByName ?? null,
                    item.CreatedDate ?? null,
                    item.UpdatedBy ?? null,
                    item.UpdatedByName ?? null,
                    item.UpdatedDate ?? null,
                    item.IsActive ?? true,
                    item.SortOrder ?? null,
                    item.Description ?? null,
                    item.Name ?? null,
                    item.IsDelete ?? false,
                    item.ParentId ?? null,
                    item.Title ?? null,
                    item.ModuleCode ?? null,
                    item.Content ?? null,
                    item.Keyword ?? null,
                    item.ViewCount ?? null,
                    item.FileData ?? null,
                    item.ReadMinute ?? 0,
                    item.Comment ?? null,
                    item.Version ?? null,
                    item.LanguageCode ?? null,
                    item.RefCode ?? null
                );
            }

            return table;
        }
        /// <summary>
        /// Hàm thêm với bảng lưu giá trị cột động sys_help_cofigs
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost("add-help")]
        public async Task<IActionResult> AddHelp([FromBody] HelpRequest obj)
        {
            try
            {
                if (obj.TableColumn.Any(x => string.IsNullOrWhiteSpace(x.Name) || string.IsNullOrWhiteSpace(x.StateId)))
                    return BadRequest(new ValidationResult("Thiếu name hoặc stateId"));

                var createName = _context.UserClaims.FullName;
                var createdBy = _context.GetUserId();
                var createdDate = DateTime.Now;

                var dataTable = ConvertToDataTableHelp(obj.TableColumn);
                var _return = await _pOContextProcedures.SYS_SETTING_HELP_ADDAsync(
                    dataTable,
                    createdBy,
                    createName,
                    createdDate,
                    obj.OrganizationGuid);

                return Ok(_return);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        /// <summary>
        /// Hàm cập nhật với bảng lưu giá trị cột động sys_help_cofigs
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost("update-help")]
        public async Task<IActionResult> UpdateHelp([FromBody] HelpRequest obj)
        {
            try
            {
                if (obj.TableColumn.Any(x => string.IsNullOrWhiteSpace(x.Name) || string.IsNullOrWhiteSpace(x.StateId)))
                    return BadRequest(new ValidationResult("Thiếu name hoặc stateId"));

                var updateName = _context.UserClaims.FullName;
                var updatedBy = _context.GetUserId();
                var updatedDate = DateTime.Now;

                var dataTable = ConvertToDataTableHelp(obj.TableColumn);
                var _return = await _pOContextProcedures.SYS_SETTING_HELP_UPDATEAsync(
                    dataTable,
                    updatedBy,
                    updateName,
                    updatedDate,
                    obj.OrganizationGuid);

                return Ok(_return);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        /// <summary>
        /// Hàm xóa với bảng lưu giá trị cột động sys_help_cofigs
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost("delete-help")]
        public async Task<IActionResult> DeleteHelp([FromBody] HelpRequest obj)
        {
            try
            {
                if (obj.Id == Guid.Empty)
                    return BadRequest(new ValidationResult("Thiếu Id cần xóa"));

                var updateName = _context.UserClaims.FullName;
                var updatedBy = _context.GetUserId();
                var updatedDate = DateTime.Now;

                var _return = await _pOContextProcedures.SYS_SETTING_HELP_DELETEAsync(
                    obj.Id,
                    updatedBy,
                    updateName,
                    updatedDate,
                    obj.OrganizationGuid);

                return Ok(_return);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}