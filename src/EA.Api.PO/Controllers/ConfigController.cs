using EA.Api.PO.ViewModels;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.MasterModels;
using EA.NetDevPack.Context;
using EA.NetDevPack.Domain;
using EA.NetDevPack.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Syncfusion.DocIO.DLS;
using Syncfusion.EJ2.Spreadsheet;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        private readonly IPOContextProcedures _pOContextProcedures;
        private readonly IWorkflowRepository _workflowRepository;
        private readonly ICoreRepository _masterRepository;
        private readonly IContextUser _context;
        private readonly ISyntaxCodeRepository _syntaxCodeRepository;
        public ConfigController(
            IPOContextProcedures pOContextProcedures, 
            IWorkflowRepository workflowRepository, 
            ICoreRepository masterRepository, 
            IContextUser contextUser,
            ISyntaxCodeRepository syntaxCodeRepository)
        {
            _pOContextProcedures = pOContextProcedures;
            _workflowRepository = workflowRepository;
            _masterRepository=masterRepository;
            _context = contextUser;
            _syntaxCodeRepository= syntaxCodeRepository;
        }

        public class OpenOptions
        {
            public string File { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Extension { get; set; } = string.Empty;
        }
        [HttpPost("spreadsheet/open")]
        public IActionResult Open([FromBody] OpenOptions openOptions)
        {
            if (string.IsNullOrWhiteSpace(openOptions.File))
                return BadRequest("Missing file");

            // Nếu là data URL thì cắt prefix "data:...;base64,"
            var fileStr = openOptions.File.Trim();
            var commaIndex = fileStr.IndexOf(',');
            var base64 = commaIndex >= 0 ? fileStr[(commaIndex + 1)..] : fileStr;

            // Loại bỏ khoảng trắng / xuống dòng nếu có
            base64 = base64.Replace("\r", "").Replace("\n", "").Trim();

            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(base64);
            }
            catch (FormatException ex)
            {
                return BadRequest($"Invalid base64: {ex.Message}");
            }
            // Loading the bytes array to stream.
            MemoryStream stream = new MemoryStream(bytes);
            OpenRequest open = new OpenRequest();
            // Converting the stream into FormFile.
            open.File = new FormFile(stream, 0, bytes.Length, "Sample", "Sample." + openOptions.Extension);
            if (string.IsNullOrEmpty(openOptions.Password))
                open.Password = openOptions.Password;
            var result = Workbook.Open(open);
            return Content(result);
        }

        // POST: /api/spreadsheet/save
        // Spreadsheet sẽ gửi SaveSettings (thường là form post)
        [HttpPost("spreadsheet/save")]
        public IActionResult Save([FromForm] SaveSettings saveSettings)
        {
            // Trả file download response (xlsx/xls/csv/pdf theo saveSettings)
            // (đúng theo mẫu docs)
            return Workbook.Save(saveSettings);
        }

        [HttpPost("doc/import")]
        public async Task<IActionResult> ImportFromUrl([FromBody] ImportUrlRequest req)
        {
            using var http = new HttpClient();
            var bytes = await http.GetByteArrayAsync(req.Url);

            using var stream = new MemoryStream(bytes);
            var document = new WordDocument(stream, Syncfusion.DocIO.FormatType.Docx);

            string sfdt = Newtonsoft.Json.JsonConvert.SerializeObject(document);
            document.Dispose();

            return Ok(sfdt);
        }

        public class ImportUrlRequest
        {
            public string Url { get; set; }
        }
        /// <summary>
        /// Lấy danh sách dữ liệu cấu hình cho giao diện theo nhóm
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpGet("get-setting-group")]
        public async Task<IActionResult> GetSettingGroup()
        {
            try
            {
                var _result = await _pOContextProcedures.SYS_SETTING_GROUP_GETS();
                return Ok(_result);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Lỗi chưa xác định, liên hệ quản trị viên hỗ trợ", "EXCEPTION"));
            }
        }
        /// <summary>
        /// Lấy danh sách dữ liệu cấu hình cho chi tiết từ nhóm được chọn
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost("get-setting-config-by-group")]
        public async Task<IActionResult> GetSettingConfigByGroup([FromBody] GetSettingConfigByGroupRequest obj)
        {
            try
            {
                var _return = await _pOContextProcedures.SYS_SETTING_CONFIG_BY_GROUP_GETS(obj.GroupId);
                return Ok(_return);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Lỗi chưa xác định, liên hệ quản trị viên hỗ trợ", "EXCEPTION"));
            }
        }
        /// <summary>
        /// Lấy danh sách dữ liệu cấu hình cho chi tiết từ nhóm được chọn
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpGet("get-setting-config")]
        public async Task<IActionResult> GetSettingConfig()
        {
            try
            {
                var _return = await _pOContextProcedures.SYS_SETTING_CONFIG_GETS();
                return Ok(_return);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Lỗi chưa xác định, liên hệ quản trị viên hỗ trợ", "EXCEPTION"));
            }
        }

        [HttpGet("get-option")]
        public async Task<IActionResult> GetOption([FromQuery] GetOptionParam rq)
        {
            var result = await _pOContextProcedures.SYS_SP_GET_Option_Fixed(JsonConvert.SerializeObject(rq));
            return Ok(result);
        }
        [HttpGet("get-code-manual")]
        public async Task<IActionResult> GetCode([FromQuery] GetCodeParam rq)
        {
            var result = await _pOContextProcedures.Get_Code(rq.Data);
            return Ok(result);
        }

        [HttpPost("get-table-config")]
        public async Task<IActionResult> GetTableConfig([FromBody] PORuntimeRequest obj)
        {
            var result = await _pOContextProcedures.SYS_SP_GET_Table_ColumnsAsync(jsonInput: obj?.ParaJson);
            return Ok(result);
        }

        [HttpPost("get-count-menu")]
        public async Task<IActionResult> GetCountMenu()
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var obj = new GetCountMenuRequest();
            obj.DepartmentId = Guid.Empty;
            obj.UserId = _context.UserId;
            obj.OrganizationId = organizationId;
            obj.Product = "PO";
            
            var result = await _pOContextProcedures.SP_GET_COUNT_RECORD_MENU(jsonInput: JsonConvert.SerializeObject(obj));
            return Ok(result);
        }

        [HttpPost("get-dataview")]
        public async Task<IActionResult> GetRuntime([FromBody] PORuntimeRequest obj)
        {
            if (!string.IsNullOrEmpty(obj.ParaView) && obj.IsGetView != true)
            {
                ParaViewObj _ = JsonConvert.DeserializeObject<ParaViewObj>(obj.ParaView);
                var x = await _masterRepository.GetViewPermission(_?.ProductCode ?? "", _?.Code ?? "", _?.OrganizationId ?? "", "OPEN");
                return Ok(x);
            }
            if (!string.IsNullOrEmpty(obj.ParaView) && obj.IsGetView == true)
            {
                ParaViewObj _ = JsonConvert.DeserializeObject<ParaViewObj>(obj.ParaView);
                var x = await _masterRepository.GetViewPermission(_?.ProductCode ?? "", _?.Code ?? "", _?.OrganizationId ?? "", "OPEN");
                try
                {
                    var ___ = JsonConvert.DeserializeObject<List<ViewObj>>(x);
                    if (!___.Any(y => y.Code == _?.ViewId) && ___?.Count() > 0)
                    {
                        return Ok(new ValidationResult("Bạn không có quyền truy cập View"));
                    }
                }
                catch
                {

                }
                finally
                {

                }
            }
            var result = await _pOContextProcedures.SYS_SP_GET_Table_DataViewsAsync(jsonInput: obj?.ParaJson);
            var _jsonData = JsonConvert.SerializeObject(result);

            var _rawList = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(_jsonData);

            var __ = _rawList.FirstOrDefault(item => item.TryGetValue("DataJson", out var dataJson) && dataJson != null);
            if (__ == null) return BadRequest("Không tìm thấy DataJson");

            var status = JsonConvert.DeserializeObject<string>(__["Status"].ToString());

            var _innerList = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(__["DataJson"].ToString());
            if (_innerList == null || !_innerList.Any()) return BadRequest("DataJson rỗng hoặc không hợp lệ");

            var moreStr = _innerList[0].GetValueOrDefault("More")?.ToString();
            var dataStr = _innerList[0].GetValueOrDefault("Data")?.ToString() ?? "[]";
            var sumTotalStr = _innerList[0].GetValueOrDefault("SumTotal")?.ToString() ?? "[]";
            var totalStr = _innerList[0].GetValueOrDefault("Total")?.ToString() ?? "0";

            var list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dataStr).ToList();
            var listSum = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(sumTotalStr).ToList();
            var total = JsonConvert.DeserializeObject<int>(totalStr);

            var loginId = _context.UserId;
            Dictionary<Guid, WorkflowProcess> workflowProcessDictionary = new Dictionary<Guid, WorkflowProcess>();
            if (obj.HasWorkflow == true)
            {
                var datas = list.Select(x => x.Where(y => y.Key.ToLower().Equals("id", StringComparison.OrdinalIgnoreCase)).FirstOrDefault().Value).Select(x => new { Id = x }).ToList();
                workflowProcessDictionary = await WorkflowUtilities.GetWorkflowProcessDictionary(datas, _workflowRepository);
            }
            static Dictionary<string, object> ConvertObject(Dictionary<string, object> a)
            {
                var newresult = new Dictionary<string, object>(a);

                var keys = newresult.Keys.ToList();
                foreach (var key in keys)
                {
                    var value = newresult[key];
                    if (value is string strValue && Guid.TryParseExact(strValue, "D", out _))
                    {
                        newresult[key] = strValue.ToLower();
                    }
                }

                return newresult;
            }
            Dictionary<string, object> newListSum = new Dictionary<string, object>();
            if (listSum.Any())
            {
                newListSum = ConvertObject(listSum[0]);
            }

            list = list.Select(a =>
            {
                if (obj.HasWorkflow == true)
                {
                    var currentProcess = workflowProcessDictionary.Where(l => l.Value.TicketId.ToString().ToLower() == a["id"].ToString().ToLower()).FirstOrDefault().Value;
                    a["currentProcessCode"] = currentProcess?.WorkflowStateCode;
                    a["currentProcess"] = currentProcess?.ProcessStatus ?? "";
                    a["approverId"] = currentProcess?.ApproverId;
                    a["approver"] = currentProcess?.ApproverName;
                    a["deadlineStatus"] = currentProcess?.DeadlineStatus;
                    a["timeLeft"] = currentProcess?.TimeLeft;
                    a["durationUnit"] = currentProcess?.DurationUnit;
                    a["hasPermissionApprove"] = (currentProcess?.ApproverId as string)?.Contains(loginId.ToString() ?? "") ?? false;
                    a["numberOfComments"] = currentProcess?.NumberOfComments;
                }
                Dictionary<string, object> newrs = ConvertObject(a);
                return newrs;
            }).ToList();

            return Ok(new
            {
                Data = list,
                Total = total,
                SumTotal = newListSum,
                Status = status,
                More = moreStr
            });
        }
        [HttpPost("get-option-config")]
        public async Task<IActionResult> GetOptionConfig([FromBody] PORuntimeRequest obj)
        {
            var result = await _pOContextProcedures.SYS_SP_GET_OptionConfigsAsync(jsonInput: obj?.ParaJson);
            var jsonData = JsonConvert.SerializeObject(result);
            var rawList = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(jsonData);
            return Ok(rawList);
        }

        [HttpPost("tableconfig-add-edit-delete")]
        public async Task<IActionResult> Tableconfig([FromBody] TableconfigRequest obj)
        {

            OutputParameter<string> output = new OutputParameter<string>();
            await _pOContextProcedures.sys_tableconfig_Insert_Update_DeleteAsync(obj.Action, obj.JData, obj.JDetail, output);
            var _err = (output.Value ?? "").Split(";");
            var _errText = _err.Length == 2 ? _err[1] : _err[0];
            var _errKey = _err.Length == 2 ? _err[0] : "";
            var _return = new { errors = _errText, key = _errKey, isValid = output.Value == null || output.Value == "" };
            return Ok(_return);
        }

        [HttpPost("optionconfig-add-edit-delete")]
        public async Task<IActionResult> Optionconfig([FromBody] TableconfigRequest obj)
        {

            OutputParameter<string> output = new OutputParameter<string>();
            await _pOContextProcedures.sys_optionconfig_Insert_Update_DeleteAsync(obj.Action, obj.JData, output);
            var _err = (output.Value ?? "").Split(";");
            var _errText = _err.Length == 2 ? _err[1] : _err[0];
            var _errKey = _err.Length == 2 ? _err[0] : "";
            var _return = new { errors = _errText, key = _errKey, isValid = output.Value == null || output.Value == "" };
            return Ok(_return);
        }

        public static DataTable ConvertToDataTable(List<DynamicColumnItem> items)
        {
            var table = new DataTable();
            table.Columns.Add("Id", typeof(Guid));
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
            table.Columns.Add("ColumnName", typeof(string));
            table.Columns.Add("ColumnLabel", typeof(string));
            table.Columns.Add("ColumnType", typeof(string));
            table.Columns.Add("ColumnOptionId", typeof(string));
            table.Columns.Add("ColumnDefault", typeof(string));
            table.Columns.Add("ColumnRequired", typeof(bool));
            table.Columns.Add("ColumnColor", typeof(string));
            table.Columns.Add("ColumnWidth", typeof(int));

            foreach (var item in items)
            {
                table.Rows.Add(
                    item.Id,
                    item.StateId,
                    item.CreatedBy ?? Guid.Empty,
                    item.CreatedByName ?? string.Empty,
                    item.CreatedDate ?? DateTime.Now,
                    item.UpdatedBy ?? Guid.Empty,
                    item.UpdatedByName ?? string.Empty,
                    item.UpdatedDate ?? DateTime.Now,
                    item.IsActive ?? true,
                    item.SortOrder ?? 0m,
                    item.Description ?? string.Empty,
                    item.Name ?? string.Empty,
                    item.ColumnName ?? string.Empty,
                    item.ColumnLabel ?? string.Empty,
                    item.ColumnType ?? string.Empty,
                    item.ColumnOptionId ?? string.Empty,
                    item.ColumnDefault ?? string.Empty,
                    item.ColumnRequired ?? false,
                    item.ColumnColor ?? string.Empty,
                    item.ColumnWidth ?? 3
                );
            }
            return table;
        }

        [HttpPost("dynamic-column")]
        public async Task<IActionResult> DynamicColumn([FromBody] DynaminColumnRequest obj)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(obj.StateId))
                    return BadRequest(new ValidationResult("Thiếu mã chức năng (StateId)"));

                var dataTable = ConvertToDataTable(obj.TableColumn);
                var _return = await _pOContextProcedures.SYS_SETTING_DYNAMIC_COLUMN_INOUTAsync(
                    dataTable,
                    obj.CreatedBy,
                    obj.CreatedByName,
                    obj.CreatedDate,
                    obj.OrganizationGuid,
                    obj.Type);

                return Ok(_return);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("get-dynamic-column")]
        public async Task<IActionResult> GetDynamicColumn([FromBody] GetDynaminColumnRequest obj)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(obj.StateId))
                    return BadRequest(new ValidationResult("Thiếu mã chức năng (StateId)"));

                var _return = await _pOContextProcedures.SYS_SETTING_DYNAMIC_COLUMN_GETSAsync(
                    obj.StateId,
                    obj.OrganizationGuid);

                return Ok(_return);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("check-data-option-column")]
        public async Task<IActionResult> CheckDataOptionColumn([FromBody] CheckDataOptionColumnRequest obj)
        {
            try
            {
                if (obj == null || string.IsNullOrWhiteSpace(obj.StateId))
                    return BadRequest(new ValidationResult("Thiếu mã chức năng (StateId). Ví dụ: PurchaseRequest"));

                var result = await _pOContextProcedures.SYS_SETTING_DYNAMIC_CHECK_DATA_OPTION_COLUMN_FIRSTAsync(
                    obj.StateId);

                return Ok(result.FirstOrDefault());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("generate-data-option-column")]
        public async Task<IActionResult> GenerateDataOptionColumn([FromBody] GenerateDataOptionColumnRequest obj)
        {
            try
            {
                if (obj == null || string.IsNullOrWhiteSpace(obj.StateId))
                    return BadRequest(new ValidationResult("Thiếu mã chức năng (StateId). Ví dụ: PurchaseRequest"));

                var result = await _pOContextProcedures.SYS_SETTING_DYNAMIC_GENERATE_DATA_OPTION_COLUMNAsync(
                    obj.StateId);

                return Ok(result.FirstOrDefault());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("dynamic-column-sync")]
        public async Task<IActionResult> DynamicColumnSync([FromBody] DynaminColumnSyncRequest obj)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(obj.StateId))
                    return BadRequest(new ValidationResult("Thiếu mã chức năng (StateId)"));


                var _return = await _pOContextProcedures.SYS_SETTING_DYNAMIC_COLUMN_SYNC_JSONAsync(
                    obj.JData,
                    obj.CreatedBy,
                    obj.CreatedByName,
                    obj.CreatedDate,
                    obj.OrganizationGuid,
                    obj.StateId);

                return Ok(_return);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-api-source-combobox")]
        public async Task<IActionResult> GetApiSourceCombobox()
        {
            try
            {
                var _return = await _pOContextProcedures.SYS_API_SOURCE_GET_COMBOBOXAsync();

                return Ok(_return);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
