using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.VariantTypes;
using DocumentFormat.OpenXml.Wordprocessing;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using Flurl.Util;
using MassTransit.Initializers;
using MassTransit.Util;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using HorizontalAlignmentValues = DocumentFormat.OpenXml.Spreadsheet.HorizontalAlignmentValues;
using EA.NetDevPack.Utilities;

namespace EA.Application.PO.Queries
{
    public class SupplierReviewQueryById : IQuery<SupplierReviewDto>
    {
        public SupplierReviewQueryById(Guid id)
        {
            Id = id;
        }
        public Guid Id { get; set; }
    }
    public class SupplierReviewExcelById : IQuery<string>
    {
        public SupplierReviewExcelById(Guid id)
        {
            Id = id;
        }
        public Guid Id { get; set; }
    }


    public class SupplierReviewPagingQuery : FopQuery, IQuery<PagedResult<IEnumerable<SupplierReviewDto>>>
    {
        public SupplierReviewPagingQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
    }

    public class SupplierReviewQueryHandler :
            IQueryHandler<SupplierReviewPagingQuery, PagedResult<IEnumerable<SupplierReviewDto>>>,
            IQueryHandler<SupplierReviewQueryById, SupplierReviewDto>,
            IQueryHandler<SupplierReviewExcelById, string>
    {
        private readonly ISupplierReviewRepository _supplierReviewRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IHostingEnvironment _environment;
        public SupplierReviewQueryHandler(
            ISupplierReviewRepository supplierReviewRepository
            , IHostingEnvironment environment,
            IPurchaseOrderRepository purchaseOrderRepository)
        {
            _supplierReviewRepository = supplierReviewRepository;
            _environment = environment;
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<PagedResult<IEnumerable<SupplierReviewDto>>> Handle(SupplierReviewPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<IEnumerable<SupplierReviewDto>>();

            var fopRequest = FopExpressionBuilder<SupplierReviewPaging>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _supplierReviewRepository.Filter(request.Keyword, fopRequest);

            var result = ObjectMapper<SupplierReviewPaging, SupplierReviewDto>.MapToList<SupplierReviewDto>(datas);

            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<SupplierReviewDto> Handle(SupplierReviewQueryById request, CancellationToken cancellationToken)
        {
            var item = await _supplierReviewRepository.GetById(request.Id);
            var result = ObjectMapper<SupplierReview, SupplierReviewDto>.MapToObject<SupplierReviewDto>(item);
            result.Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(item.File) ? "" : item.File);
            result.Detail = ObjectMapper<SupplierReviewsDetail, SupplierReviewDetailDataDto>.MapToList<SupplierReviewDetailDataDto>(item.SupplierReviewsDetails);

            return result;
        }

        public async Task<string> Handle(SupplierReviewExcelById request, CancellationToken cancellationToken)
        {
            var columns = new List<ExcelFieldToExportParams>();

            var item = await _supplierReviewRepository.GetById(request.Id);

            var dataVendor = await _purchaseOrderRepository.GetByVendor(item.SupplierReviewsDetails.Select(x => x.Code));

            var sumQuantity = dataVendor.GroupBy(x => x.VendorCode)
                            .Select(group => new SupplierReviewTTDto
                            ()
                            {
                                VendorCode = group.Key,
                                TotalQuantity = group.Count()
                            })
                            .ToList();

            var sumTotalAmount = dataVendor.GroupBy(x => x.VendorCode)
                           .Select(group => new SupplierReviewTTDto
                            ()
                           {
                               VendorCode = group.Key,
                               TotalAmount = group.Sum(x =>
                               {
                                   decimal tt = 0;
                                   if (x.CurrencyCode?.ToLower() == "VND")
                                   {
                                       tt += x.TotalAmount ?? 0;
                                   }
                                   else
                                   {
                                       if (x?.Calculation?.Equals("/") is not null)
                                       {
                                           tt += ((x.TotalAmount ?? 0) / x.ExchangeRate) ?? 0;
                                       }
                                       else
                                       {
                                           tt += ((x.TotalAmount ?? 0) * x.ExchangeRate) ?? 0;
                                       }
                                   }
                                   return tt;
                               })
                           })
                           .ToList();



            var data = new SupplierReviewDto()
            {
                Id = item.Id,
                Month = item.Month,
                EndDate = item.EndDate,
                Name = item.Name,
                Quarterly = item.Quarterly,
                StartDate = item.StartDate,
                EvaluationsType = item.EvaluationsType,
                Status = item.Status,
                Year = item.Year,
                Description = item.Description,
                CreatedBy = item.CreatedBy,
                CreatedByName = item.CreatedByName,
                Detail = item.SupplierReviewsDetails.Select(x =>
                {
                    var children = JsonConvert.DeserializeObject<List<SupplierReviewDetailItemDto>>(string.IsNullOrEmpty(x.DataEvaluete) ? "[]" : x.DataEvaluete);

                    return new SupplierReviewDetailDataDto()
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Email = x.Email,
                        TaxCode = x.TaxCode,
                        Code = x.Code,
                        DataEvaluete = children,
                        Description = x.Description,
                        EvalueteConnet = x.EvalueteConnet,
                        TotalPoint = x.TotalPoint
                    };
                })
            };
            var result = data.Detail.Select(x =>
            {
                var cr = sumTotalAmount.Where(i => i.VendorCode == x.Code.Trim()).Select(x => x.TotalAmount).FirstOrDefault();
                var st = cr != null ? Decimal.ToDouble(Math.Round((decimal)cr, 2)).ToString("#,##0.00") : "0.00";
                var qt = sumQuantity.Where(i => i.VendorCode == x.Code.Trim()).Select(x => x.TotalQuantity).FirstOrDefault() ?? 0;

                var dynamicObject = new Dictionary<string, object>
                {
                    [x.Id.ToString()] = x.TotalPoint?.ToString(),
                    ["Name"] = x.Name,
                    ["TotalPoint"] = x.TotalPoint?.ToString(),
                    ["Supplies"] = "",
                    ["AmountTax"] = st,
                    ["Quantity"] = qt,
                    ["nx"] = "",
                    ["dx"] = "",
                    ["EvalueteConnet"] = x.EvalueteConnet == 0 ? "Trung bình" : x.EvalueteConnet == 1 ? "Kém" : "Tốt",
                    ["Description"] = x.Description
                };
                foreach (var i in x.DataEvaluete)
                {
                    foreach (var it in i.items)
                    {
                        dynamicObject[it.Id.ToString()] = it.PointEvaluation ?? 0;
                        foreach (var c in it?.Children)
                        {
                            dynamicObject[c.Id.ToString()] = c.PointEvaluation ?? 0;
                        }
                    }
                }

                return dynamicObject;
            });

            var detail = data.Detail.SelectMany(x => x.DataEvaluete).ToList();
            if (detail != null)
            {
                columns.Add(new ExcelFieldToExportParams()
                {
                    Field = "Name",
                    HeaderText = "Tên nhà cung cấp",
                    Width = 400,
                    ValueType = 1,
                });
                columns.Add(new ExcelFieldToExportParams()
                {
                    HeaderText = "Thông tin chung",
                    Width = 400,
                    Columns = new List<ExcelFieldToExportParams>()
                    {
                        new ExcelFieldToExportParams() {Field = "Supplies", HeaderText = "Vật tư/ Sản phẩm cung ứng",  ValueType = 1},
                        new ExcelFieldToExportParams() {Field = "AmountTax", HeaderText = "Giá trị cung ứng (VNĐ) kỳ trước",  ValueType = 1},
                        new ExcelFieldToExportParams() {Field = "Quantity", HeaderText = "Khối lượng cung ứng (SL) kỳ trước",  ValueType = 1}
                    }
                });

                var d = mergeTreeRoot(detail);
                foreach (var i in d)
                {
                    var excelField = new ExcelFieldToExportParams
                    {
                        Field = i.Id.ToString(),
                        HeaderText = i.Name,
                        ValueType = 2,
                        Columns = i.items.Select(x => new ExcelFieldToExportParams
                        {
                            Field = x.Id.ToString(),
                            HeaderText = x.Name,
                            ValueType = 2,
                            Columns = x.Children.Count() > 0 ? GetChildColumns(x.Children, 0) : null
                        }).Distinct().ToList()
                    };
                    columns.Add(excelField);
                }

                columns.Add(new ExcelFieldToExportParams()
                {
                    Field = "",
                    HeaderText = "Tổng kết",
                    Width = 400,
                    ValueType = 1,
                    Columns = new List<ExcelFieldToExportParams>()
                    {
                        new ExcelFieldToExportParams() {Field = "TotalPoint", HeaderText = "Tổng điểm", ValueType = 3},
                        new ExcelFieldToExportParams() {Field = "EvalueteConnet", HeaderText = "Kết quả", ValueType = 3},
                        new ExcelFieldToExportParams() {Field = "Description", HeaderText = "Nội dung đánh giá",  ValueType = 1}
                    }
                });
                columns.Add(new ExcelFieldToExportParams()
                {
                    Field = "nx",
                    HeaderText = "Nhận xét khác",
                    Width = 300,
                    ValueType = 1
                });
                columns.Add(new ExcelFieldToExportParams()
                {
                    Field = "dx",
                    HeaderText = "Đề xuất",
                    Width = 300,
                    ValueType = 1
                });
            }

            string path = _environment.ContentRootPath;
            string file = path + "/Template/DGNCC.xlsx";
            string newfile = path + "/Print/" + item.Name + ".xlsx";
            string[] deleteFiles = Directory.GetFiles(path + "/Print/");
            foreach (string deleteFile in deleteFiles)
            {
                System.IO.File.Delete(deleteFile);
            }
            System.IO.File.Copy(file, newfile);


            return ExportToExcelDownload(data, result, columns, 3, newfile);
        }

        private List<SupplierReviewDetailItemDto> mergeTreeRoot(List<SupplierReviewDetailItemDto> source)
        {
            var target = new List<SupplierReviewDetailItemDto>();

            foreach (var s in source)
            {
                bool found = false;
                foreach (var t in target)
                {
                    if (s.Id == t.Id)
                    {
                        found = true;
                        t.items = mergeTrees(s.items?.ToList(), t.items?.ToList());
                        break;
                    }
                }
                if (!found)
                {
                    target.Add(s);
                }
            }


            return target;
        }

        private List<TargetSetupItemDto> mergeTrees(List<TargetSetupItemDto> source, List<TargetSetupItemDto> target)
        {
            if (source == null || source.Count == 0)
            {
                return target;
            }

            foreach (var s in source)
            {
                bool found = false;
                foreach (var t in target)
                {
                    if (s.Id.CompareTo(t.Id) == 0)
                    {
                        found = true;
                        t.Children = mergeTrees(s.Children, t.Children);
                        break;
                    }
                }
                if (!found)
                {
                    target.Add(s);
                }
            }
            return target;
        }

        public string ExportToExcelDownload(SupplierReviewDto payroll,
                                            IEnumerable<Dictionary<string, object>> datas,
                                            List<ExcelFieldToExportParams> columnHeaders,
                                            int countRowHeader,
                                           string contentBytes)
        {

            if (datas is not null && datas.Count() > 0)
            {
                using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(contentBytes, true))
                {
                    SharedStringTablePart shareStringPart;
                    if (spreadSheet?.WorkbookPart?.GetPartsOfType<SharedStringTablePart>().Count() > 0)
                    {
                        shareStringPart = spreadSheet.WorkbookPart.GetPartsOfType<SharedStringTablePart>().First();
                    }
                    else
                    {
                        shareStringPart = spreadSheet.WorkbookPart.AddNewPart<SharedStringTablePart>();
                    }


                    WorkbookPart workbookPart = spreadSheet.WorkbookPart;
                    WorksheetPart worksheetPart = workbookPart.WorksheetParts.First();

                    Worksheet worksheet = worksheetPart.Worksheet;
                    SheetData sheetData = worksheet.GetFirstChild<SheetData>();

                    string CellTextTemplate = "Header, Title, Content, Name, NTN, CreateName, Description";
                    List<CellReferenceEDto> cellTemplate = FindCellByText(workbookPart, CellTextTemplate);

                    CellReferenceEDto? cellHeader = cellTemplate.FirstOrDefault(x => x.Name == "Header");
                    CellReferenceEDto? cellTitle = cellTemplate.FirstOrDefault(x => x.Name == "Title");
                    CellReferenceEDto? cellContent = cellTemplate.FirstOrDefault(x => x.Name == "Content");
                    CellReferenceEDto? cellName = cellTemplate.FirstOrDefault(x => x.Name == "Name");
                    CellReferenceEDto? cellNTN = cellTemplate.FirstOrDefault(x => x.Name == "NTN");
                    CellReferenceEDto? cellCreateName = cellTemplate.FirstOrDefault(x => x.Name == "CreateName");
                    CellReferenceEDto? cellDescription = cellTemplate.FirstOrDefault(x => x.Name == "Description");

                    if (cellHeader is null)
                    {
                        cellHeader = new CellReferenceEDto()
                        {
                            RowIndex = 4
                        };
                    }
                    if (sheetData is not null)
                    {
                        if (datas.Count() == 0)
                        {
                            //if table rows count is 0, create Excel Sheet with default message
                            CreateDefaultWithMessage(cellHeader.RowIndex, sheetData);
                        }
                        else
                        {
                            List<Row> rows = new List<Row>();
                            for (int i = 0; i < countRowHeader; i++)
                            {
                                Row? row = sheetData.Elements<Row>().Where(r => r.RowIndex is not null && r.RowIndex == Convert.ToUInt32(i + cellHeader.RowIndex)).FirstOrDefault();
                                if (row is null)
                                {
                                    row = new Row() { RowIndex = Convert.ToUInt32(i + cellHeader.RowIndex) };
                                    sheetData.Append(row);
                                }

                                if (row is not null && cellHeader.StyleIndex is not null)
                                {
                                    row.CustomFormat = true;
                                    row.StyleIndex = Convert.ToUInt32(cellHeader.StyleIndex);
                                }
                                rows.Add(row);
                            }

                            MergeCells mergeCells = new MergeCells();
                            if (sheetData.Elements<MergeCells>().Count() > 0)
                            {
                                mergeCells = worksheet.Elements<MergeCells>().First();
                            }
                            else
                            {
                                worksheet.InsertAfter(mergeCells, worksheet.Elements<SheetData>().First());
                            }

                            int countColumn = SetData(datas.ToList(),
                                                  shareStringPart,
                                                  sheetData,
                                                  cellHeader,
                                                  cellContent,
                                                  columnHeaders,
                                                  mergeCells,
                                                  countRowHeader + (cellHeader.RowIndex - 1),
                                                  cellHeader.RowIndex - 1,
                                                  0,
                                                  rows);

                            if (cellTitle is not null)
                            {
                                SetTitle(sheetData,
                                 shareStringPart,
                                 cellTitle,
                                 mergeCells,
                                 "PHIẾU ĐÁNH GIÁ NHÀ CUNG CẤP",
                                 countColumn);
                            }
                            if (cellName is not null)
                            {
                                Row? rowTitle = sheetData.Elements<Row>().Where(r => r.RowIndex == Convert.ToUInt32(cellName.RowIndex)).FirstOrDefault();
                                int value = InsertSharedStringItem(payroll.Name, shareStringPart);
                                Cell? cellN = rowTitle.Elements<Cell>().Where(c => c.CellReference.Value.Equals("B" + cellName.RowIndex)).FirstOrDefault();
                                cellN.DataType = CellValues.SharedString;
                                cellN.CellValue = new CellValue(value);
                            }
                            if (cellNTN is not null)
                            {
                                Row? rowTitle = sheetData.Elements<Row>().Where(r => r.RowIndex == Convert.ToUInt32(cellNTN.RowIndex)).FirstOrDefault();
                                int value = InsertSharedStringItem(YearTemplate(payroll), shareStringPart);
                                Cell? cellN = rowTitle.Elements<Cell>().Where(c => c.CellReference.Value.Equals("B" + cellNTN.RowIndex)).FirstOrDefault();
                                cellN.DataType = CellValues.SharedString;
                                cellN.CellValue = new CellValue(value);
                            }
                            if (cellCreateName is not null)
                            {
                                Row? rowTitle = sheetData.Elements<Row>().Where(r => r.RowIndex == Convert.ToUInt32(cellCreateName.RowIndex)).FirstOrDefault();
                                int value = InsertSharedStringItem(payroll.CreatedByName, shareStringPart);
                                Cell? cellN = rowTitle.Elements<Cell>().Where(c => c.CellReference.Value.Equals("B" + cellCreateName.RowIndex)).FirstOrDefault();
                                cellN.DataType = CellValues.SharedString;
                                cellN.CellValue = new CellValue(value);
                            }
                            if(cellDescription is not null)
                            {
                                Row? rowTitle = sheetData.Elements<Row>().Where(r => r.RowIndex == Convert.ToUInt32(cellDescription.RowIndex)).FirstOrDefault();
                                int value = InsertSharedStringItem(payroll.Description, shareStringPart);
                                Cell? cellN = rowTitle.Elements<Cell>().Where(c => c.CellReference.Value.Equals("B" + cellDescription.RowIndex)).FirstOrDefault();
                                cellN.DataType = CellValues.SharedString;
                                cellN.CellValue = new CellValue(value);
                            }
                        }

                    }

                    worksheet.Save();
                }
                //var filepath = Path.Combine(path, "Print", contentBytes);
                return contentBytes;
            }
            return null;
        }
        public static List<CellReferenceEDto> FindCellByText(WorkbookPart workbookPartTemplate, string text)
        {
            SharedStringTablePart sstpart = workbookPartTemplate.GetPartsOfType<SharedStringTablePart>().First();
            SharedStringTable sst = sstpart.SharedStringTable;

            WorksheetPart worksheetPartTemplate = workbookPartTemplate.WorksheetParts.First();
            Worksheet sheetTemplate = worksheetPartTemplate.Worksheet;
            List<CellReferenceEDto> cells = new List<CellReferenceEDto>();
            foreach (var cell in sheetTemplate.Descendants<Cell>())
            {
                if (cell.DataType != null
                    && cell.DataType == CellValues.SharedString
                    && cell.CellValue is not null
                    && sst.ChildElements[int.Parse(cell.CellValue.Text)].InnerText.Contains("$")
                    && cell.CellReference is not null
                    && text.Contains(sst.ChildElements[int.Parse(cell.CellValue.Text)].InnerText.Split("$")[1] ?? ""))
                {
                    cells.Add(new CellReferenceEDto
                    {
                        ColumnCharacter = cell.CellReference.ToString().Replace(Regex.Match(cell.CellReference.ToString(), @"\d+").Value, ""),
                        RowIndex = int.Parse(Regex.Match(cell.CellReference.ToString(), @"\d+").Value),
                        Name = sst.ChildElements[int.Parse(cell.CellValue.Text)].InnerText.Replace("$", ""),
                        StyleIndex = cell.StyleIndex is not null ? Int32.Parse(cell.StyleIndex) : null
                    });
                }
            }
            return cells;
        }
        private int SetData(List<Dictionary<string, object>> datas,
                           SharedStringTablePart shareStringPart,
                           SheetData sheetData,
                           CellReferenceEDto cellHeaderInfo,
                           CellReferenceEDto cellContentInfo,
                           List<ExcelFieldToExportParams> columns,
                           MergeCells mergeCells,
                           int maxRowHeader,
                           int preRow,
                           int currentColumn,
                           List<Row> rows)
        {
            int currentRow = preRow + 1;
            foreach (var column in columns)
            {
                if (column.Columns is null || column.Columns.Count == 0)
                {
                    string firstCell = GetExcelColumnName(currentColumn) + currentRow;
                    string secoundCell = GetExcelColumnName(currentColumn) + maxRowHeader;

                    MergeCell mergeCell = new MergeCell() { Reference = new StringValue(firstCell + ":" + secoundCell) };
                    mergeCells.Append(mergeCell);

                    Cell? cellHeader = rows[currentRow - cellHeaderInfo.RowIndex].Elements<Cell>().Where(c => c.CellReference.Value.Equals(firstCell)).FirstOrDefault();
                    if (cellHeader is null)
                    {
                        cellHeader = GetCellWithDataType(firstCell, column.HeaderText, shareStringPart);

                        rows[currentRow - cellHeaderInfo.RowIndex].Append(cellHeader);
                    }
                    else
                    {
                        int value = InsertSharedStringItem(column.HeaderText, shareStringPart);
                        cellHeader.DataType = CellValues.SharedString;
                        cellHeader.CellValue = new CellValue(value);
                    }

                    if (cellHeader is not null && cellHeaderInfo.StyleIndex is not null)
                    {
                        cellHeader.StyleIndex = Convert.ToUInt32(cellHeaderInfo.StyleIndex);

                    }

                    for (int i = 0; i < datas.Count; i++)
                    {
                        if (!String.IsNullOrEmpty(column.Field))
                        {
                            string field = column.Field;
                            int? valueType = column.ValueType;
                            if (rows.Count <= (maxRowHeader - cellHeaderInfo.RowIndex + (i + 1)))
                            {
                                Row? row = sheetData.Elements<Row>().Where(r => r.RowIndex == Convert.ToUInt32(maxRowHeader + (i + 1))).FirstOrDefault();
                                if (row is null)
                                {
                                    row = new Row() { RowIndex = Convert.ToUInt32(maxRowHeader + (i + 1)) };
                                    sheetData.Append(row);
                                }
                                rows.Add(row);
                            }
                            if (datas[i].ContainsKey(field) && datas[i][field] is not null)
                            {
                                var getExcel = GetExcelColumnName(currentColumn) + (maxRowHeader + (i + 1));
                                Cell? cellContent = rows[maxRowHeader - cellHeaderInfo.RowIndex + (i + 1)].Elements<Cell>().Where(c => c.CellReference?.Value == getExcel).FirstOrDefault();
                                if (cellContent is null)
                                {
                                    cellContent = GetCellWithDataType(GetExcelColumnName(currentColumn) + (maxRowHeader + (i + 1)), datas[i][field], shareStringPart);

                                    rows[maxRowHeader - cellHeaderInfo.RowIndex + (i + 1)].Append(cellContent);
                                }
                                else
                                {
                                    int value = InsertSharedStringItem(datas[i][field] + "", shareStringPart);
                                    cellContent.CellValue = new CellValue(datas[i][field] + "");
                                    cellContent.DataType = GetDataType(value);
                                }
                                if (cellContent is not null && cellContentInfo.StyleIndex is not null)
                                {
                                    cellContent.StyleIndex = Convert.ToUInt32(cellContentInfo.StyleIndex);
                                }
                            }
                            else
                            {
                                var getExcel = GetExcelColumnName(currentColumn) + (maxRowHeader + (i + 1));
                                Cell? cellContent = rows[maxRowHeader - cellHeaderInfo.RowIndex + (i + 1)].Elements<Cell>().Where(c => c.CellReference?.Value == getExcel).FirstOrDefault();
                                if (cellContent is null)
                                {
                                    cellContent = GetCellWithDataType(GetExcelColumnName(currentColumn) + (maxRowHeader + (i + 1)), "", shareStringPart);
                                    rows[maxRowHeader - cellHeaderInfo.RowIndex + (i + 1)].Append(cellContent);
                                }
                                if (cellContent is not null && cellContentInfo.StyleIndex is not null)
                                {
                                    cellContent.StyleIndex = Convert.ToUInt32(cellContentInfo.StyleIndex);
                                }
                            }
                        }
                    }
                    currentColumn++;
                }
                else
                {
                    string firstCell = GetExcelColumnName(currentColumn) + currentRow;

                    int newColumn = SetData(datas, shareStringPart, sheetData, cellHeaderInfo, cellContentInfo, column.Columns, mergeCells, maxRowHeader, currentRow, currentColumn, rows);
                    currentColumn = newColumn + 1;

                    string secoundCell = GetExcelColumnName(newColumn) + currentRow;
                    MergeCell mergeCell = new MergeCell() { Reference = new StringValue(firstCell + ":" + secoundCell) };
                    mergeCells.Append(mergeCell);


                    Cell? cellHeader = rows[currentRow - cellHeaderInfo.RowIndex].Elements<Cell>().Where(c => c.CellReference.Value.Equals(firstCell)).FirstOrDefault();
                    if (cellHeader is null)
                    {
                        cellHeader = GetCellWithDataType(firstCell, column.HeaderText, shareStringPart);
                        rows[currentRow - cellHeaderInfo.RowIndex].Append(cellHeader);
                    }
                    else
                    {
                        int value = InsertSharedStringItem(column.HeaderText, shareStringPart);
                        cellHeader.DataType = CellValues.String;
                        cellHeader.CellValue = new CellValue(value);
                    }
                    if (cellHeader is not null && cellHeaderInfo.StyleIndex is not null)
                    {
                        cellHeader.StyleIndex = Convert.ToUInt32(cellHeaderInfo.StyleIndex);
                    }
                }
            }
            return currentColumn - 1;
        }
        public static int InsertSharedStringItem(string text, SharedStringTablePart shareStringPart)
        {
            // If the part does not contain a SharedStringTable, create one.
            if (shareStringPart.SharedStringTable == null)
            {
                shareStringPart.SharedStringTable = new SharedStringTable();
            }

            int i = 0;

            foreach (SharedStringItem item in shareStringPart.SharedStringTable.Elements<SharedStringItem>())
            {
                if (item.InnerText == text)
                {
                    return i;
                }

                i++;
            }

            shareStringPart.SharedStringTable.AppendChild(new SharedStringItem(new DocumentFormat.OpenXml.Spreadsheet.Text(text)));
            shareStringPart.SharedStringTable.Save();

            return i;
        }

        private void SetTitle(SheetData sheetData,
                             SharedStringTablePart shareStringPart,
                             CellReferenceEDto cellTitleInfo,
                             MergeCells mergeCells,
                             string name,
                             int countColumn)
        {
            MergeCell mergeCell = new MergeCell() { Reference = new StringValue("A" + cellTitleInfo.RowIndex + ":" + GetExcelColumnName(countColumn) + cellTitleInfo.RowIndex) };
            mergeCells.Append(mergeCell);

            Row? rowTitle = sheetData.Elements<Row>().Where(r => r.RowIndex == Convert.ToUInt32(cellTitleInfo.RowIndex)).FirstOrDefault();
            if (rowTitle is null)
            {
                rowTitle = new Row() { RowIndex = Convert.ToUInt32(cellTitleInfo.RowIndex) };
                sheetData.Append(rowTitle);
            }

            Cell? cellTitle = rowTitle.Elements<Cell>().Where(c => c.CellReference.Value.Equals("A" + cellTitleInfo.RowIndex)).FirstOrDefault();
            if (cellTitle is null)
            {
                cellTitle = GetCellWithDataType("A" + cellTitleInfo.RowIndex, name, shareStringPart);
                cellTitle.AppendChild(new Alignment() { Horizontal = HorizontalAlignmentValues.Right });
                rowTitle.Append(cellTitle);
            }
            else
            {
                int value = InsertSharedStringItem(name, shareStringPart);
                cellTitle.DataType = CellValues.SharedString;
                cellTitle.CellValue = new CellValue(value);
            }

            if (cellTitle is not null && cellTitleInfo.StyleIndex is not null)
            {
                cellTitle.StyleIndex = Convert.ToUInt32(cellTitleInfo.StyleIndex);
            }
        }

        private static void CreateDefaultWithMessage(int rowIndexCount, SheetData sheetData)
        {
            Row Sheetrow = new Row() { RowIndex = Convert.ToUInt32(rowIndexCount) };
            Cell cellHeader = new Cell() { CellReference = "A1", CellValue = new CellValue(""), DataType = CellValues.SharedString };
            cellHeader.StyleIndex = 1;

            Sheetrow.Append(cellHeader);
            sheetData.Append(Sheetrow);
        }

        private static string GetExcelColumnName(int columnIndex)
        {
            if (columnIndex < 26)
            {
                return ((char)('A' + columnIndex)).ToString();
            }

            char firstChar = (char)('A' + (columnIndex / 26) - 1);
            char secondChar = (char)('A' + (columnIndex % 26));

            return string.Format(CultureInfo.CurrentCulture, "{0}{1}", firstChar, secondChar);
        }
        private static Cell GetCellWithDataType(string cellRef, object text, SharedStringTablePart shareStringPart)
        {
            if (text.GetType() == typeof(DateTime))
            {
                var cell = new Cell()
                {
                    DataType = new EnumValue<CellValues>(CellValues.Number),
                };

                if (text != DBNull.Value)
                {
                    System.Globalization.CultureInfo cultureinfo = new System.Globalization.CultureInfo("en-US");
                    DateTime valueDate = (DateTime)text;
                    string valueString = valueDate.ToOADate().ToString(cultureinfo);
                    CellValue cellValue = new CellValue(valueString);
                    cell.Append(cellValue);
                }

                return cell;
            }
            if (text.GetType() == typeof(long) || text.GetType() == typeof(int) || text.GetType() == typeof(short) || text.GetType() == typeof(double))
            {
                var cell = new Cell()
                {
                    CellReference = cellRef,
                    CellValue = new CellValue(text.ToString() ?? ""),
                    DataType = CellValues.Number,
                    
                };
                return cell;
            }
            if (text.GetType() == typeof(decimal))
            {
                var cell = new Cell()
                {
                    CellReference = cellRef,
                    CellValue = new CellValue(text.ToString() ?? ""),
                    DataType = CellValues.Number
                };
                return cell;
            }
            else
            {
                int value = InsertSharedStringItem(text.ToString() ?? "", shareStringPart);
                var cell = new Cell()
                {
                    CellReference = cellRef,
                    CellValue = new CellValue(value.ToString() ?? "0"),
                    DataType = CellValues.SharedString,
                    StyleIndex = 0
                };
                return cell;
            }
        }

        private static EnumValue<CellValues> GetDataType(object value)
        {
            if (value.GetType() == typeof(DateTime))
            {
                return new EnumValue<CellValues>(CellValues.Number);
            }
            if (value.GetType() == typeof(long) || value.GetType() == typeof(int) || value.GetType() == typeof(short) || value.GetType() == typeof(double))
            {
                return CellValues.Number;
            }
            if (value.GetType() == typeof(decimal))
            {
                return CellValues.Number;
            }
            else
            {
                return CellValues.SharedString;
            }
        }
        private static string YearTemplate(SupplierReviewDto props)
        {
            if (props.EvaluationsType == 1)
            {
                return $"Tháng {(props.Month)} năm {(props.Year)}";
            }
            if (props.EvaluationsType == 2)
            {
                return $"Quý {(props.Quarterly)} năm {(props.Year)}";
            }
            if (props.EvaluationsType == 3)
            {
                return $"Năm {(props.Year)}";
            }
            if (props.EvaluationsType == 4)
            {
                var startDate = props.StartDate?.ToString("dd/MM/yyyy");
                var endDate = props.StartDate?.ToString("dd/MM/yyyy");
                return $"{startDate} - {endDate}";
            }
            return string.Empty;
        }
        private List<ExcelFieldToExportParams> GetChildColumns(IEnumerable<TargetSetupItemDto> children, int h)
        {
            if (children == null)
                return null;

            return children.Select(child => new ExcelFieldToExportParams
            {
                Field = child.Id.ToString(),
                HeaderText = child.Name,
                Columns = GetChildColumns(child.Children, h + 1),
                HeightChild = h + 1,
            }).DistinctBy(child => new { child.Field, child.HeightChild }).ToList();
        }
    }
}
