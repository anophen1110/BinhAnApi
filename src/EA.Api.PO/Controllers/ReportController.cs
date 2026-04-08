using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.EJ2.Linq;
using System.ComponentModel.DataAnnotations;
using EA.NetDevPack.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Drawing;
using EA.Application.PO.Events;
using System.Dynamic;
using es.core.func.Setting;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly IReportRepository _reportRepository;
        private readonly IWebHostEnvironment _environment;
        private readonly IPOContextProcedures _pOContextProcedures;
        public ReportController(IMediatorHandler mediator, IContextUser context, IReportRepository reportRepository, IWebHostEnvironment environment, IPOContextProcedures pOContextProcedures)
        {
            _mediator = mediator;
            _context = context;
            _reportRepository = reportRepository;
            _environment=environment;
            _pOContextProcedures = pOContextProcedures;
        }
        #region api report
        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] FilterQuery request)
        {
            var query = new ReportPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var query = new ReportQueryById(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddReport([FromBody] ReportRequest request)
        {

            var report = new ReportAddCommand(
                Guid.NewGuid(),
                request.Name,
                request.ReportTypeId,
                request.ContractTypeId,
                request.ContractTypeName,
                request.PurchaseTypeId,
                request.PurchaseTypeName,
                request.FromDate,
                request.ToDate,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.EmployeePurchaseId,
                request.EmployeePurchaseCode,
                request.EmployeePurchaseName,
                request.CategoryRootId,
                request.CategoryRootName,
                request.ProductId,
                request.ProductCode,
                request.ProductName,
                request.CurrencyCode
            );
            var result = await _mediator.SendCommand(report);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> EditReport([FromBody] EditReportRequest request)
        {

            var report = new ReportEditCommand(
                request.Id,
                request.Name,
                request.ReportTypeId,
                request.ContractTypeId,
                request.ContractTypeName,
                request.PurchaseTypeId,
                request.PurchaseTypeName,
                request.FromDate,
                request.ToDate,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.EmployeePurchaseId,
                request.EmployeePurchaseCode,
                request.EmployeePurchaseName,
                request.CategoryRootId,
                request.CategoryRootName,
                request.ProductId,
                request.ProductCode,
                request.ProductName,
                request.CurrencyCode
            );
            var result = await _mediator.SendCommand(report);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (await _mediator.Send(new ReportQueryById(id)) == null) return BadRequest(new ValidationResult("Report not exists"));

            var result = await _mediator.SendCommand(new ReportDeleteCommand(id));

            return Ok(result);
        }
        [HttpPut("update-detail")]
        public async Task<IActionResult> Update_Rpt_THTHDMH([FromBody] ReportUpdateDetailRequest request)
        {

            Report report = await _reportRepository.GetById(request.Id);

            if (report is not null)
            {
                report.Status = 1;
                report.LoadDate = DateTime.Now;
                _reportRepository.Update(report);
                await _reportRepository.UnitOfWork.Commit();

                if (request.TypeReport == "TDTDTTDH") //Theo dõi tiến độ thanh toán đơn hàng
                {
                    var result = await _mediator.SendCommand(new RptLoadDataTDTDTTDHCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "MHTLD") //mua hàng theo loại đơn
                {
                    var result = await _mediator.SendCommand(new RptLoadDataMHTLDCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "THMHTMHVNV") //Theo dõi mua theo mặt hàng và nhân viên
                {
                    var result = await _mediator.SendCommand(new RptLoadDataTHMHTMHVNVCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "THMHTNCC")//Theo dõi mua theo nhà cung cấp
                {
                    var result = await _mediator.SendCommand(new RptLoadDataTHMHTNCCCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "THMHTMH") //Tổng hợp mua hàng theo mặt hàng
                {
                    var result = await _mediator.SendCommand(new RptLoadDataTHMHTMHCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "THMHTMHVNCC") //TỔng hợp mua hàng theo mặt hàng và nhà cung cấp
                {
                    var result = await _mediator.SendCommand(new RptLoadDataTHMHTMHVNCCCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "SCTMH") //Sổ chi tiết mua hàng
                {
                    var result = await _mediator.SendCommand(new RptLoadDataSCTMHCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "THTHDMH") //Tình hình thực hiện đơn mua hàng
                {
                    var result = await _mediator.SendCommand(new RptLoadDataTHTHDMHCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "THTHHDM") //Tình hình thực hiện hợp đồng
                {
                    var result = await _mediator.SendCommand(new RptLoadDataTHTHHDCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "THDNTUTDH")//Tổng hợp đề nghị tạm ứng theo đơn hàng
                {
                    var result = await _mediator.SendCommand(new RptLoadDataTHDNTUTDHCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "TDDMH") //Theo dõi đơn mua hàng
                {
                    var result = await _mediator.SendCommand(new RptLoadDataTDDMHCommand(report));
                    return Ok(result);
                }
                else if (request.TypeReport == "TDMH") //Tiến độ mua hàng
                {
                    var result = await _mediator.SendCommand(new RptLoadDataTDMHCommand(report));
                    return Ok(result);
                }
                else
                {
                    return Ok();
                }
            }
            else
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("id", "Report not exists") }) { });
            }
        }
        [HttpGet("paging-detail")]
        public async Task<IActionResult> RP_Detail_Paging([FromQuery] ReportDetailFilterQueryRequest request)
        {

            if (request.TypeReport == "TDTDTTDH") //Theo dõi tiến độ thanh toán đơn hàng
            {
                var query = new RptTheoDoiTienDoTTDHPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "MHTLD") //mua hàng theo loại đơn
            {
                var query = new RptMuaHangTheoLoaiDonPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "THMHTMHVNV") //Theo dõi mua theo mặt hàng và nhân viên
            {
                var query = new RptThmutheoMhvaNvPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "THMHTNCC")//Theo dõi mua theo nhà cung cấp
            {
                var query = new RP_THMHTNCC_PagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "THMHTMH") //Tổng hợp mua hàng theo mặt hàng
            {
                var query = new RP_THMHTMH_PagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "THMHTMHVNCC") //TỔng hợp mua hàng theo mặt hàng và nhà cung cấp
            {
                var query = new RP_THMHTMHVNCC_PagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "SCTMH") //Sổ chi tiết mua hàng
            {
                var query = new RP_SCTMH_PagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "THTHDMH") //Tình hình thực hiện đơn mua hàng
            {
                var query = new RptTinhHinhThucHienDMHPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "THTHHDM") //Tình hình thực hiện hợp đồng
            {
                var query = new RptTinhHinhThucHienHopDongPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "THDNTUTDH") //Tổng hợp đề nghị tạm ứng theo đơn hàng
            {
                var query = new RptTongHopDNTUTheoDonHangPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "TDDMH") //Theo dõi đơn mua hàng
            {
                var query = new RptTheoDoiMuaHangPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "TDMH") //Tiến độ mua hàng
            {
                var query = new RptTienDoMuaHangPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.TypeReport == "CTMHTN") //Báo cáo chi tiết mua hàng theo năm
            {
                var query = new Rpt_ChiTietMuaHangTheoNamPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else
            {
                return Ok();
            }
        }

        [HttpPut("loadnow")]
        public async Task<IActionResult> LoadNow_Rpt([FromBody] ReportLoadNowRequest request)
        {

            if (!string.IsNullOrEmpty(request.TypeReport))
            {
                var eventMessage = new ReportStoreLoadNowEvent
                {
                    Tenant = _context.Tenant,
                    Data = _context.Data,
                    Data_Zone = _context.Data_Zone,
                    DataPara = JsonConvert.SerializeObject(request),
                    StoreName = ""
                };
                if (request.TypeReport == "SCTMH") // Sổ chi tiết mua hàng
                {
                    eventMessage.StoreName = "SP_REPORT_SO_CHI_TIET_MUA_HANG_Load_Now";
                }
                if (request.TypeReport == "TDMH") //Tiến độ mua hàng
                {
                    eventMessage.StoreName = "SP_REPORT_TIEN_DO_MUA_HANG_Load_Now";
                }
                if (request.TypeReport == "TDTDTTDH") //Theo dõi tiến độ thanh toán đơn hàng
                {
                    eventMessage.StoreName = "SP_REPORT_THEO_DOI_TIEN_DO_THANH_TOAN_DON_HANG_Load_Now";
                }
                if (request.TypeReport == "THTHDMH") //Tình hình thực hiện đơn mua hàng
                {
                    eventMessage.StoreName = "SP_REPORT_TINH_HINH_THUC_HIEN_DON_MUA_HANG_Load_Now";
                }
                if (request.TypeReport == "MHTLD") // Mua hàng theo loại đơn 
                {
                    eventMessage.StoreName = "SP_REPORT_MUA_HANG_THEO_LOAI_DON_Load_Now";
                }
                if (request.TypeReport == "TDDMH") //Theo dõi mua hàng
                {
                    eventMessage.StoreName = "SP_REPORT_THEO_DOI_MUA_HANG_Load_Now";
                }
                if (request.TypeReport == "THMHTMHVNCC") //Tổng hợp mua hàng theo mặt hàng và NCC
                {
                    eventMessage.StoreName = "SP_REPORT_TH_MUA_HANG_THEO_MAT_HANG_VA_NCC_Load_Now";
                }
                if (request.TypeReport == "THMHTNCC") //Tổng hợp mua hàng theo  NCC
                {
                    eventMessage.StoreName = "SP_REPORT_TH_MUA_HANG_THEO_NCC_Load_Now";
                }
                if (request.TypeReport == "THMHTMH") //Tổng hợp mua hàng theo mặt hàng
                {
                    eventMessage.StoreName = "SP_REPORT_TH_MUA_HANG_THEO_MAT_HANG_Load_Now";
                }
                if (request.TypeReport == "THMHTMHVNV") //Tổng hợp mua hàng theo mặt hàng và nhân viên
                {
                    eventMessage.StoreName = "SP_REPORT_TH_MUA_HANG_THEO_MAT_HANG_VA_NV_Load_Now";
                }
                if (request.TypeReport == "TDTTTTG") //Tổng hợp mua hàng theo mặt hàng và nhân viên
                {
                    eventMessage.StoreName = "SP_REPORT_TIEN_DO_THANH_TOAN_THEO_THOI_GIAN_Load_Now";
                }
                if (request.TypeReport == "ThongKePD") //Tổng hợp mua hàng theo mặt hàng và nhân viên
                {
                    eventMessage.StoreName = "SP_REPORT_THONG_KE_PHE_DUYET_Load_Now";
                }
                if (request.TypeReport == "NCCTNVT") //Báo cáo nhà cung cấp theo nhóm vật tư
                {
                    eventMessage.StoreName = "SP_REPORT_NHA_CUNG_CAP_THEO_NHOM_VAT_TU_Load_Now";
                }
                if (request.TypeReport == "CTMHTNVTHH") //Báo cáo chi tiết mua hàng theo nhóm vật tư hàng hóa
                {
                    eventMessage.StoreName = "SP_REPORT_CHI_TIET_MUA_HANG_THEO_NHOM_VAT_TU_HANG_HOA_Load_Now";
                }
                if (request.TypeReport == "CTMHTMH") //Báo cáo chi tiết mua hàng theo mặt hàng
                {
                    eventMessage.StoreName = "SP_REPORT_CHI_TIET_MUA_HANG_THEO_MAT_HANG_Load_Now";
                }
                if (request.TypeReport == "CTMHTLV") //Báo cáo chi tiết mua hàng theo lĩnh vực
                {
                    eventMessage.StoreName = "SP_REPORT_CHI_TIET_MUA_HANG_THEO_LINH_VUC_Load_Now";
                }
                if (request.TypeReport == "TLV") //Báo cáo theo lĩnh vực
                {
                    eventMessage.StoreName = "SP_REPORT_THEO_LINH_VUC_Load_Now";
                }
                if (request.TypeReport == "CTMHTN") //Báo cáo chi tiết mua hàng theo năm
                {
                    eventMessage.StoreName = "SP_REPORT_CHI_TIET_MUA_HANG_THEO_NAM_Load_Now";
                }
                if (request.TypeReport == "CPDH") //Báo cáo Chi phí đơn hàng
                {
                    eventMessage.StoreName = "SP_REPORT_CHI_PHI_DON_HANG_Load_Now";
                }
                if (request.TypeReport == "HNG") //Báo cáo hàng NG
                {
                    eventMessage.StoreName = "SP_REPORT_HANG_NG_Load_Now";
                }
                _ = _mediator.PublishEvent(eventMessage, PublishStrategy.ParallelNoWait, CancellationToken.None);
                return Ok(new { ErrorMessage = "", IsValid = true });
            }
            return Ok();
        }

        #endregion

        #region Sổ chi tiết mua hàng
        public class Export<T>
        {
            public static string ExportContent(List<T> detail, ReportDto? rp, ReportDetailExportRequest request, string path)
            {
                var countDetail = detail.Count;
                string file = path + "/Template/Report.xlsx";
                string newfile = path + "/Print/"+ rp.Name.Replace("/", "_") +".xlsx";

                string[] deleteFiles = Directory.GetFiles(path + "/Print/");
                foreach (string deleteFile in deleteFiles)
                {
                    System.IO.File.Delete(deleteFile);
                }
                System.IO.File.Copy(file, newfile);

                string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX", "AY", "AZ" };

                string CellTextTemplate = "Header, Title, Date, Table, Footer";

                using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(newfile, true))
                {
                    SharedStringTablePart shareStringPart;
                    if (spreadSheet.WorkbookPart.GetPartsOfType<SharedStringTablePart>().Count() > 0)
                    {
                        shareStringPart = spreadSheet.WorkbookPart.GetPartsOfType<SharedStringTablePart>().First();
                    }
                    else
                    {
                        shareStringPart = spreadSheet.WorkbookPart.AddNewPart<SharedStringTablePart>();
                    }
                    WorkbookStylesPart workbookStylesPart = spreadSheet.WorkbookPart.WorkbookStylesPart;
                    WorksheetPart worksheetPart = spreadSheet.WorkbookPart.WorksheetParts.First();
                    Worksheet worksheet = worksheetPart.Worksheet;
                    SheetData sheetData = worksheet.GetFirstChild<SheetData>();
                    List<CellReference> cellTemplate = Utilities.Utilities.FindCellByText(file, CellTextTemplate);

                    CellReference cellTitle = cellTemplate.First(x => x.Name == "Title");
                    if (cellTitle != null)
                    {
                        int index = Utilities.Utilities.InsertSharedStringItem(rp.Name, shareStringPart);
                        Cell cell = Utilities.Utilities.InsertCellInWorksheet(cellTitle.ColumnCharacter, cellTitle.RowIndex, worksheetPart);
                        cell.CellValue = new CellValue(index.ToString());
                        cell.DataType = new EnumValue<CellValues>(CellValues.SharedString);
                        cell.StyleIndex = cellTitle.StyleIndex;
                    }
                    CellReference cellDate = cellTemplate.First(x => x.Name == "Date");
                    if (cellDate != null)
                    {
                        var date = rp.FromDate.Value.ToString("dd/MM/yyyy") + " - " + rp.ToDate.Value.ToString("dd/MM/yyyy");
                        int index = Utilities.Utilities.InsertSharedStringItem(date, shareStringPart);
                        Cell cell = Utilities.Utilities.InsertCellInWorksheet(cellDate.ColumnCharacter, cellDate.RowIndex, worksheetPart);
                        cell.CellValue = new CellValue(index.ToString());
                        cell.DataType = new EnumValue<CellValues>(CellValues.SharedString);
                        cell.StyleIndex = cellDate.StyleIndex;

                    }

                    CellReference cellHeader = cellTemplate.First(x => x.Name == "Header");
                    if (cellHeader != null)
                    {
                        UInt32 indexHeader = cellHeader.RowIndex;
                        int indexCharHeader = CellReferenceArray.IndexOf(cellHeader.ColumnCharacter);
                        var row = Utilities.Utilities.InsertRow(sheetData, indexHeader);
                        for (int i = 0; i<  request.Header.Count; i++)
                        {
                            CellReference c = new CellReference();
                            c.ColumnCharacter = CellReferenceArray[i + indexCharHeader];
                            c.Text = request.Header[i].Text;
                            c.StyleIndex = cellHeader.StyleIndex;
                            Utilities.Utilities.SetDataCellGeneral(c, c.Text, indexHeader, shareStringPart, worksheetPart);
                        }
                    }
                    CellReference cellTable = cellTemplate.First(x => x.Name == "Table");
                    if (cellTable != null && countDetail > 0)
                    {
                        UInt32 indexTable = cellTable.RowIndex;
                        int indexCharTable = CellReferenceArray.IndexOf(cellTable.ColumnCharacter);
                        foreach (var item in detail)
                        {
                            var row = Utilities.Utilities.InsertRow(sheetData, indexTable);
                            for (int i = 0; i<  request.Header.Count; i++)
                            {
                                HeaderColumnRequest header = request.Header[i];
                                var text = Utilities.Utilities<T>.GetValueByKeyGeneral(item, header.Field);
                                if (header.Type == "datetime")
                                {
                                    text = text == "" || text == null ? "" : Convert.ToDateTime(text).ToString("dd/MM/yyyy HH:mm");
                                }
                                if (header.Type == "date")
                                {
                                    text = text == "" || text == null ? "" : Convert.ToDateTime(text).ToString("dd/MM/yyyy");
                                }
                                if (header.Type == "option")
                                {
                                    text = text == "" || text == null || header.Options == null ? "" : header.Options.FirstOrDefault(x => x.Value == Convert.ToInt16(text)).Label;
                                }
                                CellReference c = new CellReference();
                                c.ColumnCharacter = CellReferenceArray[i + indexCharTable];
                                c.StyleIndex = cellTable.StyleIndex;
                                Utilities.Utilities.SetDataCellGeneral(c, text, indexTable, shareStringPart, worksheetPart);
                            }
                            indexTable += 1;
                        }
                        worksheet.Save();
                    }
                    CellReference cellFooter = cellTemplate.First(x => x.Name == "Footer");
                    if (cellFooter != null && countDetail > 0)
                    {
                        UInt32 indexFooter = cellFooter.RowIndex + (countDetail == 0 ? 0 : Convert.ToUInt32(countDetail - 1));
                        int indexCharFooter = CellReferenceArray.IndexOf(cellFooter.ColumnCharacter);
                        var row = Utilities.Utilities.InsertRow(sheetData, indexFooter);
                        for (int i = 0; i<  request.Header.Count; i++)
                        {
                            string text = request.Footer.Select(s => s.Field).ToList().Contains(request.Header[i].Field) ? request.Header[i].Field : "";

                            Cell cell = Utilities.Utilities.InsertCellInWorksheet(CellReferenceArray[i + indexCharFooter], indexFooter, worksheetPart);

                            if (text == "")
                            {
                                cell.CellValue = new CellValue(i == 0 ? "Tổng" : i == 1 ? FormatNumber.AddComma(countDetail) + " bản ghi" : "");
                                cell.DataType = new EnumValue<CellValues>(CellValues.SharedString);
                            }
                            else
                            {
                                var sum = detail.Select(s => new { Sum = Convert.ToDecimal(Utilities.Utilities<T>.GetValueByKeyGeneral(s, text) ?? 0) }).ToList().Sum(s => s.Sum);
                                cell.CellValue = new CellValue(sum.ToString());
                                cell.DataType = new EnumValue<CellValues>(CellValues.Number);
                            }
                            cell.StyleIndex = cellFooter.StyleIndex;
                        }
                    }
                    if (countDetail == 0)
                    {
                        Utilities.Utilities.SetDataCell("", cellTable.ColumnCharacter, cellTable.RowIndex, 0, shareStringPart, worksheetPart);
                        Utilities.Utilities.SetDataCell("", cellFooter.ColumnCharacter, cellFooter.RowIndex, 0, shareStringPart, worksheetPart);
                    }
                    worksheetPart.Worksheet.Save();
                }
                var filepath = Path.Combine(path, "Print", newfile);
                return filepath;
            }
        }
        [HttpPost("export")]
        public async Task<IActionResult> sctmh_Export([FromBody] ReportDetailExportRequest request)
        {
            try
            {
                string path = _environment.ContentRootPath;
                string filepath = "";
                if (request.TypeReport == "TDTDTTDH") //Theo dõi tiến độ thanh toán đơn hàng
                {
                    var query = new RptTheoDoiTienDoTTDHPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptTheoDoiTienDoTTDHDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "MHTLD") //mua hàng theo loại đơn
                {
                    var query = new RptMuaHangTheoLoaiDonPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptMuaHangTheoLoaiDonDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "THMHTMHVNV") //Theo dõi mua theo mặt hàng và nhân viên
                {
                    var query = new RptThmutheoMhvaNvPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptThmutheoMhvaNvDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "THMHTNCC")//Theo dõi mua theo nhà cung cấp
                {
                    var query = new RP_THMHTNCC_PagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptThmhtheoNccDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "THMHTMH") //Tổng hợp mua hàng theo mặt hàng
                {
                    var query = new RP_THMHTMH_PagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptThmhtheoMhDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "THMHTMHVNCC") //TỔng hợp mua hàng theo mặt hàng và nhà cung cấp
                {
                    var query = new RP_THMHTMHVNCC_PagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptThmhtheoMhvaNccDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "SCTMH") //Sổ chi tiết mua hàng
                {
                    var query = new RP_SCTMH_PagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptSoChiTietMuaHangDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "THTHDMH") //Tình hình thực hiện đơn mua hàng
                {
                    var query = new RptTinhHinhThucHienDMHPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptTinhHinhThucHienDMHDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "THTHHDM") //Tình hình thực hiện hợp đồng
                {
                    var query = new RptTinhHinhThucHienHopDongPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptTinhHinhThucHienHopDongDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "THDNTUTDH") //Tổng hợp đề nghị tạm ứng theo đơn hàng
                {
                    var query = new RptTongHopDNTUTheoDonHangPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptTongHopDNTUTheoDonHangDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "TDDMH") //Theo dõi đơn mua hàng
                {
                    var query = new RptTheoDoiMuaHangPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptTheoDoiMuaHangDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                else if (request.TypeReport == "TDMH") //Tiến độ mua hàng
                {
                    var query = new RptTienDoMuaHangPagingFilterQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                    var result = await _mediator.Send(query);
                    var rp = await _mediator.Send(new ReportQueryById(request.Id));
                    filepath =  Export<RptTienDoMuaHangDto>.ExportContent(result.Items.ToList(), rp, request, path);
                }
                return File(System.IO.File.ReadAllBytes(filepath), "application/xlsx", System.IO.Path.GetFileName(filepath));
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }
        #endregion

        [ProducesResponseType(500)]
        [HttpPost("get-data")]
        public async Task<IActionResult> GETDATA([FromBody] GetDataStore requestData)
        {
            try
            {
                var result = await _pOContextProcedures.SP_GET_DATA_STORE(requestData.JData, requestData.NameStoreProcedure, "{}");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi hệ thống:\n [{ex.Message}]");
            }
        }
        public class FilterOptionDto
        {
            public string? Keyword { get; set; }
            public string? Filter { get; set; }
            public string? Order { get; set; }
            public int PageNumber { get; set; }
            public int PageSize { get; set; }
        }
        public class RsMore
        {
            public bool? tree_isTree { get; set; }
            public bool? tree_isGetParent { get; set; }
            public bool? isExport { get; set; }
            public string? tree_ChildField { get; set; }
            public string? tree_ParentField { get; set; }
        }
        public class Node
        {
            public Dictionary<string, object?> Data { get; set; } = new();
            public List<Node>? Children { get; set; }
            public string? Stt { get; set; }   // ← thêm STT
        }
        public static List<Dictionary<string, object>> BuildTree(
            List<Dictionary<string, object>> list,
            string? parentValue,
            string fieldParent,
            string fieldChild,
            bool isGetParent = false,
            string? parentStt = null
        )
        {
            // Lọc node con
            var filtered = list.Where(item =>
            {
                item.TryGetValue(fieldParent, out var parentObj);
                item.TryGetValue(fieldChild, out var childObj);

                // chặn self reference
                if (childObj != null && childObj.Equals(parentValue))
                    return false;

                // ROOT NODE
                if (parentValue == null)
                {
                    return parentObj == null
                        || parentObj == DBNull.Value
                        || string.IsNullOrEmpty(parentObj.ToString());
                }

                return parentObj?.ToString() == parentValue;
            }).ToList();


            var result = new List<Dictionary<string, object>>();

            for (int i = 0; i < filtered.Count; i++)
            {
                var item = filtered[i];

                var currentId = item.ContainsKey(fieldChild)
                    ? item[fieldChild]?.ToString()
                    : null;

                // 👉 STT
                var currentStt = parentStt == null
                    ? (i + 1).ToString()
                    : $"{parentStt}.{i + 1}";

                List<Dictionary<string, object>>? children;

                if (isGetParent)
                {
                    children = item.ContainsKey("children")
                        ? BuildTree(list, currentId, fieldParent, fieldChild, isGetParent, currentStt)
                        : null;
                }
                else
                {
                    children = BuildTree(list, currentId, fieldParent, fieldChild, isGetParent, currentStt);
                }

                // Clone dictionary để không mutate list gốc
                var newItem = new Dictionary<string, object>(item)
                {
                    ["stt"] = currentStt
                };

                if (isGetParent)
                {
                    newItem["children"] = children;
                }
                else if (children != null && children.Count > 0)
                {
                    newItem["children"] = children;
                }

                result.Add(newItem);
            }

            return result;
        }

        public static List<Dictionary<string, object>> SortLikeTree(
            List<Dictionary<string, object>> list,
            string fieldParent,
            string fieldChild,
            string? parentValue = null
        )
        {
            var result = new List<Dictionary<string, object>>();

            void Dfs(string? currentParent)
            {
                var nodes = list.Where(item =>
                {
                    item.TryGetValue(fieldParent, out var parentObj);
                    item.TryGetValue(fieldChild, out var childObj);

                    // chặn self reference
                    if (childObj != null && childObj.Equals(currentParent))
                        return false;

                    if (currentParent == null)
                    {
                        return parentObj == null
                            || parentObj == DBNull.Value
                            || string.IsNullOrEmpty(parentObj.ToString());
                    }

                    return parentObj?.ToString() == currentParent;
                });

                foreach (var node in nodes)
                {
                    result.Add(node);

                    var id = node.ContainsKey(fieldChild)
                        ? node[fieldChild]?.ToString()
                        : null;

                    Dfs(id);
                }
            }

            Dfs(parentValue);

            return result;
        }

        [ProducesResponseType(500)]
        [HttpPost("export-excel")]
        public async Task<IActionResult> ExportExcel([FromBody] ExportModel requestData)
        {
            try
            {
                if (requestData == null)
                    return BadRequest("Request data is null");

                string path = _environment.ContentRootPath;
                string stateId = requestData.Stateid;

                string filePath = Path.Combine(
                    path,
                    "Template",
                    $"{stateId}_{DateTime.Now:yyyy_MM_dd_HH_mm_ss}.xlsx"
                );

                // ===== CASE 1: DATA OPTION =====
                if (!string.IsNullOrEmpty(requestData.DataOption))
                {
                    var _list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(requestData.DataOption);

                    var _updatedList = _list.Select(dict =>
                    {
                        var newDict = new Dictionary<string, object>(dict.Count);
                        foreach (var kv in dict)
                        {
                            var key = char.ToUpper(kv.Key[0]) + kv.Key.Substring(1);
                            newDict[key] = kv.Value;
                        }
                        return newDict;
                    }).ToList();

                    CreateExcelFromConfig(requestData, filePath, _updatedList);

                    var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                    return File(stream,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        Path.GetFileName(filePath));
                }

                // ===== CASE 2: STATE ID =====
                if (stateId == "RpCTMHTN")
                {
                    var para = JsonConvert.DeserializeObject<FilterOptionDto>(requestData.FilterOption);

                    if (para == null)
                        throw new ArgumentException("Yêu cầu truyền các tham số truy vấn!");

                    var query = new Rpt_ChiTietMuaHangTheoNamPagingFilterQuery(
                        para.Keyword, para.Filter, para.Order, para.PageNumber, para.PageSize);

                    var rs = await _mediator.Send(query);

                    if (rs?.Items?.Any() == true)
                    {
                        var month = new[] { 8, 9 };

                        var resultList = rs.Items.Select(a =>
                        {
                            var parsedValues = string.IsNullOrEmpty(a.StringValue)
                                ? new Dictionary<string, decimal>()
                                : JsonConvert.DeserializeObject<Dictionary<string, decimal>>(a.StringValue);

                            var combined = new Dictionary<string, object>();

                            // copy DTO
                            foreach (var prop in a.GetType().GetProperties())
                            {
                                combined[prop.Name] = prop.GetValue(a);
                            }

                            decimal totalAmount = 0;
                            decimal totalAmountQd = 0;
                            decimal totalRate = 0;

                            foreach (var m in month)
                            {
                                string prefix = $"M{m}";

                                parsedValues.TryGetValue($"Amount_{prefix}", out var amount);
                                parsedValues.TryGetValue($"AmountQd_{prefix}", out var amountQd);
                                parsedValues.TryGetValue($"Rate_{prefix}", out var rate);

                                combined[$"Amount_{prefix}"] = amount;
                                combined[$"AmountQd_{prefix}"] = amountQd;
                                combined[$"Rate_{prefix}"] = rate;
                            }

                            parsedValues.TryGetValue("TotalAmount", out totalAmount);
                            parsedValues.TryGetValue("TotalAmountQd", out totalAmountQd);
                            parsedValues.TryGetValue("TotalRate", out totalRate);

                            combined["TotalAmount"] = totalAmount;
                            combined["TotalAmountQd"] = totalAmountQd;
                            combined["TotalRate"] = totalRate;

                            return combined;
                        }).ToList();

                        CreateExcelFromConfig(requestData, filePath, resultList);

                        var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                        return File(stream,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            Path.GetFileName(filePath));
                    }
                }

                // ===== CASE 3: STORE PROCEDURE =====
                var result = await _pOContextProcedures.SYS_SP_GET_Table_DataViewsAsync(
                    jsonInput: requestData.FilterOption);

                var rawList = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(
                    JsonConvert.SerializeObject(result));

                var first = rawList.FirstOrDefault(x =>
                    x.TryGetValue("DataJson", out var dataJson) && dataJson != null);

                if (first == null)
                    return BadRequest("Không tìm thấy DataJson");

                var innerList = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(
                    first["DataJson"].ToString());

                var moreStr = innerList[0].GetValueOrDefault("More")?.ToString();
                var dataStr = innerList[0].GetValueOrDefault("Data")?.ToString();

                var more = moreStr == null
                    ? null
                    : JsonConvert.DeserializeObject<List<RsMore>>(moreStr).FirstOrDefault();

                var list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dataStr);

                var updatedList = list.Select(dict =>
                {
                    var newDict = new Dictionary<string, object>(dict.Count);
                    foreach (var kv in dict)
                    {
                        var key = char.ToUpper(kv.Key[0]) + kv.Key.Substring(1);
                        newDict[key] = kv.Value;
                    }
                    return newDict;
                }).ToList();

                if (more?.isExport == true && more?.tree_isTree == true)
                {
                    updatedList = SortLikeTree(
                        updatedList,
                        char.ToUpper(more.tree_ParentField[0]) + more.tree_ParentField.Substring(1),
                        char.ToUpper(more.tree_ChildField[0]) + more.tree_ChildField.Substring(1),
                        "00000000-0000-0000-0000-000000000000");
                }

                CreateExcelFromConfig(requestData, filePath, updatedList);

                var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

                return File(fileStream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    Path.GetFileName(filePath));
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi hệ thống: {ex.Message}");
            }
        }

        #region class
        /// <summary>
        /// Cấu hình định dạng văn bản cho từng vùng (font, màu sắc, căn lề, v.v.)
        /// </summary>
        public class TextStyle
        {
            /// <summary>
            /// Màu chữ (hex)
            /// </summary>
            public string? Color { get; set; }

            /// <summary>
            /// Màu nền (hex)
            /// </summary>
            public string? BackgroundColor { get; set; }

            /// <summary>
            /// Tên font chữ (ví dụ: Times New Roman)
            /// </summary>
            public string? FontFamily { get; set; }

            /// <summary>
            /// Cỡ chữ
            /// </summary>
            public int? FontSize { get; set; }

            /// <summary>
            /// Chữ in đậm
            /// </summary>
            public bool? Bold { get; set; }

            /// <summary>
            /// Chữ in nghiêng
            /// </summary>
            public bool? Italic { get; set; }

            /// <summary>
            /// Gạch chân
            /// </summary>
            public bool? Underline { get; set; }

            /// <summary>
            /// Dòng hiển thị trên Excel (chỉ áp dụng cho title/subtitle/header)
            /// </summary>
            public int? Row { get; set; }
        }

        /// <summary>
        /// Cấu hình style cho từng vùng trong Excel
        /// </summary>
        public class Style
        {
            public TextStyle? Title { get; set; }

            public TextStyle? Subtitle { get; set; }

            public TextStyle? Header { get; set; }

            public TextStyle? Group1 { get; set; }

            public TextStyle? Group2 { get; set; }

            public TextStyle? Group3 { get; set; }

            public TextStyle? Content { get; set; }

            public TextStyle? Summary { get; set; }
        }

        /// <summary>
        /// Cấu hình cho một cột trong Excel
        /// </summary>
        public class SourceOption
        {
            public object Value { get; set; }
            public string Label { get; set; }
            public string Text { get; set; }
        }
        public class Column
        {
            /// <summary>
            /// Cột này có phải là khóa chính không
            /// </summary>
            public bool? IsPrimaryKey { get; set; }

            /// <summary>
            /// Tên trường dữ liệu (có thể rỗng)
            /// </summary>
            public string? Field { get; set; }
            public string? FieldOriginal { get; set; }

            /// <summary>
            /// Tiêu đề hiển thị của cột
            /// </summary>
            public string? HeaderText { get; set; }

            /// <summary>
            /// Cột này có hiển thị không
            /// </summary>
            public bool? Visible { get; set; }

            /// <summary>
            /// Căn lề văn bản trong ô ("left", "right", "center")
            /// </summary>
            public string? TextAlign { get; set; }

            /// <summary>
            /// Chiều rộng mặc định của cột
            /// </summary>
            public int? Width { get; set; }

            /// <summary>
            /// Chiều rộng nhỏ nhất của cột
            /// </summary>
            public int? MinWidth { get; set; }

            /// <summary>
            /// Chiều rộng lớn nhất của cột
            /// </summary>
            public int? MaxWidth { get; set; }

            /// <summary>
            /// Ẩn thanh chọn toán tử trong filter
            /// </summary>
            public bool? HideOperator { get; set; }

            /// <summary>
            /// Vị trí cố định của cột ("Left", "Right")
            /// </summary>
            public string? Freeze { get; set; }

            /// <summary>
            /// Loại filter (ví dụ: "DateRange")
            /// </summary>
            public string? TypeFilter { get; set; }
            public List<SourceOption>? Source { get; set; }

            /// <summary>
            /// Kiểu dữ liệu hiển thị (ví dụ: "number", "text")
            /// </summary>
            public string? Type { get; set; }
            public List<Column>? Children { get; set; }
        }

        /// <summary>
        /// Root object chứa toàn bộ cấu hình Excel
        /// </summary>
        public class ExportModel
        {
            /// <summary>
            /// Mã trạng thái giao diện
            /// </summary>
            public string Stateid { get; set; }

            /// <summary>
            /// Danh sách các cột hiển thị
            /// </summary>
            public List<Column>? Columns { get; set; }

            /// <summary>
            /// Cấu hình style cho từng phần của Excel
            /// </summary>
            public Style? Style { get; set; }

            /// <summary>
            /// Tiêu đề của file Excel
            /// </summary>
            public string? Title { get; set; }

            /// <summary>
            /// Phụ đề của file Excel
            /// </summary>
            public string? Subtitle { get; set; }

            /// <summary>
            /// Phụ đề của file Excel
            /// </summary>
            public string? FilterOption { get; set; }
            public string? DataOption { get; set; }
        }
        #endregion
        static object NormalizeBoolToInt(object token)
        {
            if (token == null)
                return null;

            // Nếu là bool
            if (token is bool b)
                return b ? 1 : 0;

            // Nếu là JToken
            if (token is JToken jt)
            {
                return jt.Type switch
                {
                    JTokenType.Boolean => jt.Value<bool>() ? 1 : 0,
                    JTokenType.Integer => jt.Value<long>(),
                    JTokenType.String => jt.Value<string>(),
                    _ => jt.ToObject<object>()
                };
            }

            // Các kiểu khác giữ nguyên
            return token;
        }
        private void CreateExcelFromConfig(ExportModel config, string filePath, List<Dictionary<string, object>> data)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

            int totalColumns = config.Columns?.Count ?? 0;
            int currentRow = 1;

            // TITLE
            if (config.Style?.Title != null)
            {
                var titleRow = config.Style.Title.Row ?? currentRow++;
                worksheet.Cells[titleRow, 1].Value = config.Title ?? "";
                worksheet.Cells[titleRow, 1, titleRow, totalColumns].Merge = true;
                ApplyTextStyle(worksheet.Cells[titleRow, 1], config.Style.Title);
            }

            // SUBTITLE
            if (config.Style?.Subtitle != null)
            {
                var subRow = config.Style.Subtitle.Row ?? ++currentRow;
                worksheet.Cells[subRow, 1].Value = config.Subtitle ?? "";
                worksheet.Cells[subRow, 1, subRow, totalColumns].Merge = true;
                ApplyTextStyle(worksheet.Cells[subRow, 1], config.Style.Subtitle);
            }

            // HEADER
            int headerRow = config.Style?.Header?.Row ?? ++currentRow;

            for (int i = 0; i < config.Columns.Count; i++)
            {
                var column = config.Columns[i];
                var cell = worksheet.Cells[headerRow, i + 1];

                cell.Value = column.HeaderText;
                ApplyTextStyle(cell, config.Style.Header);
                cell.Style.HorizontalAlignment = GetAlignment(column.TextAlign);

                if (double.TryParse(column.Width?.ToString(), out double width))
                {
                    worksheet.Column(i + 1).Width = (width - 5) / 7;
                }
            }

            int row = headerRow + 1;
            int rowIndex = 1;

            foreach (var record in data)
            {
                for (int col = 0; col < config.Columns.Count; col++)
                {
                    var column = config.Columns[col];
                    var cell = worksheet.Cells[row, col + 1];

                    ApplyTextStyle(cell, config.Style.Content);

                    if (string.IsNullOrEmpty(column.Field))
                        continue;

                    string key = column.Field;
                    if (!string.IsNullOrEmpty(key) && key.Length > 1)
                    {
                        key = $"{char.ToUpper(key[0])}{key.Substring(1) ?? ""}";
                    }
                    record.TryGetValue(key, out var value);
                    var _text = value ?? "";

                    string keyOrigin = column.FieldOriginal ?? "";
                    if (!string.IsNullOrEmpty(keyOrigin) && keyOrigin.Length > 1)
                    {
                        keyOrigin = $"{char.ToUpper(keyOrigin[0])}{keyOrigin.Substring(1) ?? ""}";
                    }
                    record.TryGetValue(keyOrigin, out var valueOrigin);
                    var _text_Original = valueOrigin ?? "";

  
                    if (column.Source != null && column.Source.Count() > 0 && _text_Original.ToString() != "")
                    {
                        cell.Value = column.Source.FirstOrDefault(z => z.Value.ToString().ToLower() == (NormalizeBoolToInt(_text_Original)).ToString().ToLower())?.Text;
                    } else if (column.Field == "#")
                    {
                        cell.Value = rowIndex;
                        continue;
                    } else
                    {
                        record.TryGetValue(
                            char.ToUpper(column.Field[0]) + column.Field.Substring(1),
                            out var _value
                        );

                        switch (column.Type)
                        {
                            case "number":
                                if (decimal.TryParse(value?.ToString(), out var num))
                                {
                                    cell.Value = num;
                                    cell.Style.Numberformat.Format = "#,##0.00";
                                }
                                break;

                            case "date":
                                if (DateTime.TryParse(value?.ToString(), out var date))
                                    cell.Value = date.ToString("dd/MM/yyyy");
                                break;

                            case "datetime":
                                if (DateTime.TryParse(value?.ToString(), out var dt))
                                    cell.Value = dt.ToString("dd/MM/yyyy HH:mm");
                                break;

                            default:
                                cell.Value = value?.ToString();
                                cell.Style.WrapText = true;
                                break;
                        }
                    }
                }

                rowIndex++;
                row++;
            }

            using (var range = worksheet.Cells[headerRow, 1, row - 1, totalColumns])
            {
                range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }

            package.SaveAs(new FileInfo(filePath));
        }
        /// <summary>
        /// Export for config
        /// </summary>
        /// <param name="config"></param>
        /// <param name="filePath"></param>
        private void CreateExcelFromConfig(ExportModel config, string filePath, string obj)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                int totalColumns = config.Columns?.Count ?? 0;
                int currentRow = 1;

                // 1. Tiêu đề
                if (config.Style?.Title != null)
                {
                    var title = config.Title ?? "";
                    int titleRow = config.Style.Title.Row ?? currentRow++;
                    worksheet.Cells[titleRow, 1].Value = title;
                    worksheet.Cells[titleRow, 1, titleRow, totalColumns].Merge = true;
                    ApplyTextStyle(worksheet.Cells[titleRow, 1], config.Style.Title);
                }

                // 2. Phụ đề
                if (config.Style?.Subtitle != null)
                {
                    var subtitle = config.Subtitle ?? "";
                    int subtitleRow = config.Style.Subtitle.Row ?? ++currentRow;
                    worksheet.Cells[subtitleRow, 1].Value = subtitle;
                    worksheet.Cells[subtitleRow, 1, subtitleRow, totalColumns].Merge = true;
                    ApplyTextStyle(worksheet.Cells[subtitleRow, 1], config.Style.Subtitle);
                }

                // 3. Header
                int headerRow = config.Style?.Header?.Row ?? ++currentRow;
                int colIndex = 1;
                foreach (var column in config.Columns)
                {
                    //if (!(column.Visible ?? true)) continue;

                    var cell = worksheet.Cells[headerRow, colIndex];
                    cell.Value = column.HeaderText;
                    ApplyTextStyle(cell, config.Style.Header);
                    cell.Style.HorizontalAlignment = GetAlignment(column.TextAlign);

                    // Set column width (string or numeric)
                    if (double.TryParse(column.Width?.ToString(), out double width))
                    {
                        worksheet.Column(colIndex).Width = (width - 5) / 7;
                    }

                    colIndex++;
                }
                var eee = Para.KeyStr(_context, "overseaMoney");
                #region using for binding data dynamic
                int _r = headerRow + 1;
                try
                {
                    JArray _ = JArray.Parse(obj);
                    if (_ != null)
                    {
                        int rowInd = 1;
                        int _i = 1;
                        foreach (JObject ___ in _)
                        {
                            _i = 1;
                            foreach (var _c in config.Columns)
                            {
                                try
                                {
                                    //if (!(_c.Visible ?? true)) continue;
                                    var _ce = worksheet.Cells[_r, _i];
                                    ApplyTextStyle(_ce, config.Style.Content);
                                    if (!string.IsNullOrEmpty(_c.Field))
                                    {
                                        var _text = ___[$"{char.ToUpper(_c.Field[0])}{_c.Field.Substring(1)}"] ?? "";
                                        var _text_Original = string.IsNullOrEmpty(_c.FieldOriginal) ? "" : ___[$"{char.ToUpper(_c.FieldOriginal[0])}{_c.FieldOriginal.Substring(1)}"] ?? "";
                                        if (_c.Field == "#")
                                        {
                                            _ce.Value = rowInd.ToString();
                                        }
                                        else if (_c.Source != null && _c.Source.Count() > 0 && _text_Original.ToString() != "")
                                        {
                                            _ce.Value = _c.Source.FirstOrDefault(z => z.Value.ToString().ToLower() == (NormalizeBoolToInt(_text_Original)).ToString().ToLower())?.Text;
                                        }
                                        else
                                        {
                                            switch (_c.Type)
                                            {
                                                case "text":
                                                    _ce.Value = _text.ToString();
                                                    _ce.Style.WrapText = true;
                                                    break;
                                                case "number":
                                                    _ce.Value = Convert.ToDecimal(_text ?? 0);
                                                    _ce.Style.Numberformat.Format = "#,##0.00";
                                                    break;
                                                case "date":
                                                    if (!string.IsNullOrWhiteSpace(_text.ToString()) && DateTime.TryParse(_text.ToString(), out DateTime date))
                                                    {
                                                        _ce.Value = date.ToString("dd/MM/yyyy");
                                                    }
                                                    else
                                                    {
                                                        // Trường hợp input rỗng hoặc không đúng định dạng
                                                        _ce.Value = ""; // hoặc gán giá trị mặc định khác nếu cần
                                                    }
                                                    break;
                                                case "datetime":
                                                    if (!string.IsNullOrWhiteSpace(_text.ToString()) && DateTime.TryParse(_text.ToString(), out DateTime dateTime))
                                                    {
                                                        _ce.Value = dateTime.ToString("dd/MM/yyyy HH:mm");
                                                    }
                                                    else
                                                    {
                                                        // Trường hợp input rỗng hoặc không đúng định dạng
                                                        _ce.Value = ""; // hoặc gán giá trị mặc định khác nếu cần
                                                    }
                                                    break;
                                                default:
                                                    _ce.Value = _text?.ToString() ?? "";
                                                    _ce.Style.WrapText = true;
                                                    break;
                                            }
                                        }
                                    }
                                } catch(Exception e)
                                {
                                    Console.WriteLine(e + " exception");
                                }
                                _i++;
                            }
                            rowInd++;
                            _r++;
                        }
                    }
                }
                catch (Exception ex)
                {
                }
                #endregion

                // 4. Định dạng border cho hàng header
                using (var range = worksheet.Cells[headerRow, 1, _r, totalColumns])
                {
                    range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                }

                // 5. Save
                package.SaveAs(new FileInfo(filePath));
            }
        }

        private void ApplyTextStyle(ExcelRange cell, TextStyle style)
        {
            var s = cell.Style;

            if (!string.IsNullOrEmpty(style.FontFamily)) s.Font.Name = style.FontFamily;
            s.Font.Size = style.FontSize ?? 11;
            s.Font.Bold = style.Bold ?? false;
            s.Font.Italic = style.Italic ?? false;
            s.Font.UnderLine = style.Underline ?? false;

            if (!string.IsNullOrEmpty(style.Color))
                s.Font.Color.SetColor(ColorTranslator.FromHtml(style.Color));

            if (!string.IsNullOrEmpty(style.BackgroundColor))
            {
                s.Fill.PatternType = ExcelFillStyle.Solid;
                s.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml(style.BackgroundColor));
            }
        }

        private ExcelHorizontalAlignment GetAlignment(string align)
        {
            return align?.ToLower() switch
            {
                "center" => ExcelHorizontalAlignment.Center,
                "right" => ExcelHorizontalAlignment.Right,
                _ => ExcelHorizontalAlignment.Left,
            };
        }
    }
}
