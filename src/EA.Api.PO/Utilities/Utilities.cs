using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;
using System.Data;
using System.Text.RegularExpressions;
using System.Reflection;
using Syncfusion.EJ2.Linq;
using EA.Api.PO.ViewModels;
using EA.Application.PO.DTOs;

namespace EA.Api.PO.Utilities
{
    public class Utilities
    {
        public static string[] GetCellReferenceArray()
        {
            string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX", "AY", "AZ" };
            return CellReferenceArray;
        }
        public static string GetCharacterInText(string text)
        {
            string pattern = @"([A-Z]+)";
            Match match = Regex.Match(text, pattern);
            if (match.Success)
            {
                return match.Groups[1].Value;
            }
            else
            {
                return "";
            }
        }
        public static uint GetNumberInText(string text)
        {
            string pattern = @"(\d+)";
            Match match = Regex.Match(text, pattern);
            if (match.Success)
            {
                return uint.Parse(match.Groups[1].Value);
            }
            else
            {
                return uint.Parse("");
            }
        }
        public static List<CellReference> FindCellExistText(string file)
        {
            using (SpreadsheetDocument spreadSheetTemplate = SpreadsheetDocument.Open(file, true))
            {

                WorkbookPart workbookPartTemplate = spreadSheetTemplate.WorkbookPart;
                SharedStringTablePart sstpart = workbookPartTemplate.GetPartsOfType<SharedStringTablePart>().First();
                SharedStringTable sst = sstpart.SharedStringTable;

                WorksheetPart worksheetPartTemplate = workbookPartTemplate.WorksheetParts.First();
                Worksheet sheetTemplate = worksheetPartTemplate.Worksheet;

                var cellss = sheetTemplate.Descendants<Cell>()
                    .Where(x =>
                        x.DataType != null
                        && x.DataType == CellValues.SharedString
                        && x.CellValue != null
                        && sst.ChildElements[int.Parse(x.CellValue?.Text)]?.InnerText != null
                        && sst.ChildElements[int.Parse(x.CellValue?.Text)]?.InnerText != ""
                    ).ToList();
                var cells = cellss.Select(x => new CellReference()
                {
                    ColumnCharacter = GetCharacterInText(x.CellReference.ToString()),
                    RowIndex = GetNumberInText(x.CellReference.ToString()),
                    StyleIndex = x.StyleIndex ?? 0,
                    Name = sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText != null ? (sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Contains("^") ? sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Split("^")[0] : "") : "",
                    Text = sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText ?? "",
                    PropertyName = sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText != null ? (sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Contains("^") ? sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Split("^")[1] : "") : "",
                }
                 ).ToList();
                return cells == null ? null : cells;
            }
        }
        public static List<CellReference> FindCellByText(string file, string text)
        {
            using (SpreadsheetDocument spreadSheetTemplate = SpreadsheetDocument.Open(file, true))
            {
                WorkbookPart workbookPartTemplate = spreadSheetTemplate.WorkbookPart;
                SharedStringTablePart sstpart = workbookPartTemplate.GetPartsOfType<SharedStringTablePart>().First();
                SharedStringTable sst = sstpart.SharedStringTable;

                WorksheetPart worksheetPartTemplate = workbookPartTemplate.WorksheetParts.First();
                Worksheet sheetTemplate = worksheetPartTemplate.Worksheet;

                var cells = sheetTemplate.Descendants<Cell>()
                    .Where(x =>
                    x.DataType != null
                    && x.DataType == CellValues.SharedString
                    && sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Contains("^")
                    && text.Contains(sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Split("^")[0]))
                    .Select(x =>
                    {
                        return new CellReference
                        {
                            ColumnCharacter = GetCharacterInText(x.CellReference.ToString()),
                            RowIndex = GetNumberInText(x.CellReference.ToString()),
                            Name = sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText != null ? (sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Contains("^") ? sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Split("^")[0] : "") : "",
                            Text = sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText ?? "",
                            PropertyName = sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText != null ? (sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Contains("^") ? sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Split("^")[1] : "") : "",
                            StyleIndex = x.StyleIndex ?? 0
                        };
                    }).ToList();

                return cells == null ? null : cells;
            }
        }
        public static List<CellReference> FindCellByReference(string file, string text, uint rowFrom)
        {
            using (SpreadsheetDocument spreadSheetTemplate = SpreadsheetDocument.Open(file, true))
            {

                WorkbookPart workbookPartTemplate = spreadSheetTemplate.WorkbookPart;
                SharedStringTablePart sstpart = workbookPartTemplate.GetPartsOfType<SharedStringTablePart>().First();
                SharedStringTable sst = sstpart.SharedStringTable;

                WorksheetPart worksheetPartTemplate = workbookPartTemplate.WorksheetParts.First();
                Worksheet sheetTemplate = worksheetPartTemplate.Worksheet;

                var cells = sheetTemplate.Descendants<Cell>()
                    .Where(x => text.Contains(x.CellReference.Value) && GetNumberInText(x.CellReference.ToString()) >= rowFrom && x.DataType != null && x.DataType == CellValues.SharedString)
                    .Select(x => new CellReference
                    {
                        ColumnCharacter = GetCharacterInText(x.CellReference.ToString()),
                        RowIndex = GetNumberInText(x.CellReference.ToString()),
                        Name = sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText != null ? (sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Contains("^") ? sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Split("^")[0] : "") : "",
                        Text = sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText != null ? (sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Contains("^") ? sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText.Split("^")[1] : sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText) : "",
                        StyleIndex = x.StyleIndex
                    })
                    .ToList();
                return cells == null ? null : cells;
            }
        }

        public static CellReference FindOneCellByReference(string file, string text, bool? getText = false)
        {
            using (SpreadsheetDocument spreadSheetTemplate = SpreadsheetDocument.Open(file, true))
            {

                WorkbookPart workbookPartTemplate = spreadSheetTemplate.WorkbookPart;
                SharedStringTablePart sstpart = workbookPartTemplate.GetPartsOfType<SharedStringTablePart>().First();
                SharedStringTable sst = sstpart.SharedStringTable;

                WorksheetPart worksheetPartTemplate = workbookPartTemplate.WorksheetParts.First();
                Worksheet sheetTemplate = worksheetPartTemplate.Worksheet;

                var cells = sheetTemplate.Descendants<Cell>()
                    .Where(x => x.CellReference == text)
                    .Select(x => new CellReference
                    {
                        ColumnCharacter = GetCharacterInText(x.CellReference.ToString()),
                        RowIndex = GetNumberInText(x.CellReference.ToString()),
                        Name = "",
                        Text = getText == true ? (x.CellValue != null ? sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText != null ? sst.ChildElements[int.Parse(x.CellValue.Text)].InnerText : "" : "") : "",
                        StyleIndex = x.StyleIndex
                    })
                    .First();
                return cells == null ? null : cells;
            }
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
        public static Row InsertRow(SheetData sheetData, uint rowIndex)
        {
            Row row;
            if (sheetData.Elements<Row>().Where(r => r.RowIndex == rowIndex).Count() != 0)
            {
                row = sheetData.Elements<Row>().Where(r => r.RowIndex == rowIndex).First();
            }
            else
            {
                row = new Row() { RowIndex = rowIndex };
                sheetData.Append(row);
            }
            return row;
        }
        public static Cell InsertCell(string columnName, uint rowIndex, Row row)
        {
            string cellReference = columnName + rowIndex;
            if (row.Elements<Cell>().Where(c => c.CellReference.Value == columnName + rowIndex).Count() > 0)
            {
                return row.Elements<Cell>().Where(c => c.CellReference.Value == cellReference).First();
            }
            else
            {
                Cell refCell = null;
                foreach (Cell cell in row.Elements<Cell>())
                {
                    if (string.Compare(cell.CellReference.Value, cellReference, true) > 0)
                    {
                        refCell = cell;
                        break;
                    }
                }

                Cell newCell = new Cell() { CellReference = cellReference };
                row.InsertBefore(newCell, refCell);
                return newCell;
            }
        }

        public static Cell InsertCellInWorksheet(string columnName, uint rowIndex, WorksheetPart worksheetPart)
        {
            Worksheet worksheet = worksheetPart.Worksheet;
            SheetData sheetData = worksheet.GetFirstChild<SheetData>();
            string cellReference = columnName + rowIndex;

            Row row;
            if (sheetData.Elements<Row>().Where(r => r.RowIndex == rowIndex).Count() != 0)
            {
                row = sheetData.Elements<Row>().Where(r => r.RowIndex == rowIndex).First();
            }
            else
            {
                row = new Row() { RowIndex = rowIndex };
                sheetData.Append(row);
            }
            var rows = row.Elements<Cell>().Where(c => c.CellReference.Value == cellReference).ToList();
            if (rows.Count() > 0)
            {
                return rows.First();
            }
            else
            {
                Cell refCell = null;
                var aaa = row.Elements<Cell>().ToList();
                foreach (Cell cell in aaa)
                {
                    string char_1 = GetCharacterInText(cell.CellReference.Value);
                    string char_2 = columnName;
                    if (char_1.Count() > 1 || char_2.Count() > 1)
                    {
                        char_1 = char_1.Substring(1);
                        char_2 = char_2.Substring(1);
                    }
                    if (string.Compare(char_1, char_2, true) > 0)
                    {
                        refCell = cell;
                        break;
                    }
                }

                Cell newCell = new Cell() { CellReference = cellReference };
                row.InsertBefore(newCell, refCell);
                return newCell;
            }
        }
        public static void SetDataCell(CellReference c, string text, SharedStringTablePart shareStringPart, WorksheetPart worksheetPart)
        {
            if (c != null)
            {
                int index = InsertSharedStringItem(c.Text == "" ? text : c.Text + " " + text, shareStringPart);
                Cell cell = InsertCellInWorksheet(c.ColumnCharacter, c.RowIndex, worksheetPart);
                cell.CellValue = new CellValue(index.ToString());
                cell.DataType = new EnumValue<CellValues>(CellValues.SharedString);
                cell.StyleIndex = c.StyleIndex;
            }
        }
        public static void SetDataCell(CellReference c, string text, uint rowindex, SharedStringTablePart shareStringPart, WorksheetPart worksheetPart)
        {
            if (c != null)
            {
                int index = InsertSharedStringItem(c.Text == "" ? text : c.Text + " " + text, shareStringPart);
                Cell cell = InsertCellInWorksheet(c.ColumnCharacter, rowindex, worksheetPart);
                cell.CellValue = new CellValue(index.ToString());
                cell.DataType = new EnumValue<CellValues>(CellValues.SharedString);
                cell.StyleIndex = c.StyleIndex;
            }
        }
        public static void SetDataCell(string text, string character, uint rowindex, UInt32Value style, SharedStringTablePart shareStringPart, WorksheetPart worksheetPart)
        {
            int index = InsertSharedStringItem(text, shareStringPart);
            Cell cell = InsertCellInWorksheet(character, rowindex, worksheetPart);
            cell.CellValue = new CellValue(index.ToString());
            cell.DataType = new EnumValue<CellValues>(CellValues.SharedString);
            cell.StyleIndex = style;
        }
        public static void SetDataCellGeneral<T>(CellReference c, T text, uint rowindex, SharedStringTablePart shareStringPart, WorksheetPart worksheetPart)
        {
            if (c != null)
            {
                string text_1 = c.Name == null || c.Name.Trim() == "^" ? "" : c.Name;
                Cell cell = InsertCellInWorksheet(c.ColumnCharacter, rowindex, worksheetPart);
                int index = InsertSharedStringItem(text_1 == "" ? (text != null ? text.ToString() : "") : text_1 + " " + text, shareStringPart);

                if (text is int || text is double || text is float || text is decimal)
                {
                    cell.CellValue = new CellValue(text.ToString());
                    cell.DataType = new EnumValue<CellValues>(CellValues.Number);
                }
                else
                {
                    cell.CellValue = new CellValue(index.ToString());
                    cell.DataType = new EnumValue<CellValues>(CellValues.SharedString);
                }
                cell.StyleIndex = c.StyleIndex;
            }
        }

        public static void MergeCellInRange(Worksheet worksheet, string range, string? characterLeft, string? numberLeft, string? characterRight, string? numberRight)
        {
            string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
                    "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX", "AY", "AZ"};

            if (characterLeft != characterRight && numberLeft != numberRight)
            {

            }
            if (characterLeft != characterRight && numberLeft == numberRight)
            {
                for (var x = CellReferenceArray.IndexOf(characterLeft); x <= CellReferenceArray.IndexOf(characterRight); x++)
                {
                    CreateSpreadsheetCellIfNotExist(worksheet, CellReferenceArray[x] + numberLeft);
                }
            }
            if (characterLeft == characterRight && numberLeft != numberRight)
            {

            }

            MergeCells mergeCells;
            if (worksheet.Elements<MergeCells>().Count() > 0)
            {
                mergeCells = worksheet.Elements<MergeCells>().First();
            }
            else
            {
                mergeCells = new MergeCells();
                worksheet.InsertAfter(mergeCells, worksheet.Elements<SheetData>().First());
            }
            MergeCell mergeCell = new MergeCell() { Reference = new StringValue(range) };

            mergeCells.Append(mergeCell);
            worksheet.Save();
            //Row r = sheetData.Elements<Row>().Where(a => a.RowIndex == rowIndex).First();
            //Cell c1 = r.Descendants<Cell>().Where(a => a.CellReference == range.Split(":")[0]).First();
            //c1.CellValue = new CellValue(text);
            //c1.DataType = new EnumValue<CellValues>(CellValues.String);
        }

        private static uint GetRowIndex(string cellName)
        {
            Regex regex = new Regex(@"\d+");
            Match match = regex.Match(cellName);

            return uint.Parse(match.Value);
        }

        public static int? GetColumnIndex(string cellRef)
        {
            if (string.IsNullOrEmpty(cellRef))
                return null;

            cellRef = cellRef.ToUpper();

            int columnIndex = -1;
            int mulitplier = 1;

            foreach (char c in cellRef.ToCharArray().Reverse())
            {
                if (char.IsLetter(c))
                {
                    columnIndex += mulitplier * ((int)c - 64);
                    mulitplier = mulitplier * 26;
                }
            }

            return columnIndex;
        }

        private static string GetColumnName(string cellName)
        {
            Regex regex = new Regex("[A-Za-z]+");
            Match match = regex.Match(cellName);

            return match.Value;
        }

        private static void CreateSpreadsheetCellIfNotExist(Worksheet worksheet, string cellName)
        {
            string columnName = GetColumnName(cellName);
            uint rowIndex = GetRowIndex(cellName);

            IEnumerable<Row> rows = worksheet.Descendants<Row>().Where(r => r.RowIndex.Value == rowIndex);

            if (rows.Count() == 0)
            {
                Row row = new Row() { RowIndex = new UInt32Value(rowIndex) };
                Cell cell = new Cell() { CellReference = new StringValue(cellName) };
                row.Append(cell);
                worksheet.Descendants<SheetData>().First().Append(row);
                worksheet.Save();
            }
            else
            {
                Row row = rows.First();

                IEnumerable<Cell> cells = row.Elements<Cell>().Where(c => c.CellReference.Value == cellName);

                if (cells.Count() == 0)
                {
                    Cell cell = new Cell() { CellReference = new StringValue(cellName) };
                    row.Append(cell);
                    worksheet.Save();
                }
            }
        }
    }
    public class Utilities<T>
    {
        public static string GetValueByKey(T data, string expression)
        {
            if (expression == null || expression == "")
            {
                return null;
            }
            var upper = char.ToUpper(expression[0]) + expression.Substring(1);
            Type objectType = data.GetType();
            PropertyInfo property = objectType.GetProperty(upper);

            if (property != null)
            {
                string value = property.GetValue(data)?.ToString() ?? "";
                return value;
            }
            return null;

        }
        public static object GetValueByKeyGeneral(object data, string typeName)
        {
            string expression = typeName.Trim();
            if (expression == null || expression == "")
            {
                return null;
            }
            Type objectType = data.GetType();
            var upper = char.ToUpper(expression[0]) + expression.Substring(1);
            PropertyInfo property = objectType.GetProperty(upper);

            if (property != null)
            {
                return property.GetValue(data);
            }
            return null;
        }
    }
    public class Utilities_RenderOutsideTalbe<T>
    {
        public static void RenderOutsideTalbe(List<CellReference> cells, int rowPlus, T report, SharedStringTablePart shareStringPart, WorksheetPart worksheetPart)
        {
            if (cells.Count() > 0)
            {
                foreach (CellReference cell in cells)
                {
                    var row = cell.RowIndex + Convert.ToUInt32(rowPlus == 0 ? 0 : rowPlus - 1);
                    if (!cell.Text.Contains("^"))
                    {
                        Utilities.SetDataCell(cell.Text, cell.ColumnCharacter, row, cell.StyleIndex, shareStringPart, worksheetPart);
                    }
                    else
                    {
                        var text = cell.Name;
                        var property = cell.PropertyName;
                        var value = Utilities<T>.GetValueByKeyGeneral(report, property); ;
                        if ((text ?? "") == "")
                        {
                            Utilities.SetDataCellGeneral(cell, value, row, shareStringPart, worksheetPart);
                        }
                        else
                        {
                            text = text + Utilities<T>.GetValueByKeyGeneral(report, property);
                            Utilities.SetDataCell(text, cell.ColumnCharacter, row, cell.StyleIndex, shareStringPart, worksheetPart);
                        }
                    }
                }
            }
        }
    }
    public class Utilities_RenderTalbe<T>
    {
        public static void RenderTalbe(CellReference cell, string file, List<T> detail, SharedStringTablePart shareStringPart, WorksheetPart worksheetPart)
        {
            if (cell != null)
            {
                string[] cellReferenceArray = Utilities.GetCellReferenceArray();
                string[] columns = cell.Text.Split(",");
                UInt32 indexTable = cell.RowIndex;
                int indexCharTable = cellReferenceArray.IndexOf(cell.ColumnCharacter);
                List<CellReference> listBody = new List<CellReference>();
                for (int i = 0; i < columns.Count(); i++)
                {
                    var c = Utilities.FindOneCellByReference(file, cellReferenceArray[i + indexCharTable] + indexTable.ToString(), false);
                    listBody.Add(c);
                }
                foreach (var item in detail)
                {
                    for (int i = 0; i < columns.Count(); i++)
                    {
                        var c = listBody[i];
                        var text = Utilities<T>.GetValueByKeyGeneral(item, columns[i]);
                        Utilities.SetDataCellGeneral(c, text, indexTable, shareStringPart, worksheetPart);
                    }
                    indexTable += 1;
                }
            }
        }
    }
    public class Utilities_Anything
    {
        public static void RenderMerge(List<CellReference> cells, string file, int rowplus, Worksheet worksheet, SharedStringTablePart shareStringPart, WorksheetPart worksheetPart)
        {
            if (cells.Count > 0)
            {
                foreach (var cellMerge in cells)
                {
                    var range = cellMerge.PropertyName;
                    var cellStart = range.Split(":")[0];
                    var cellEnd = range.Split(":")[1];
                    var rowStart = UInt32.Parse(cellStart.Substring(1)) + Convert.ToUInt32(rowplus == 0 ? 0 : rowplus - 1);
                    var characterLeft = cellStart.Substring(0, 1);
                    var numberLeft = rowStart.ToString();
                    var characterRight = cellEnd.Substring(0, 1);
                    var numberRight = rowStart.ToString();

                    var cellStartTo = characterLeft + numberLeft;
                    var cellEndTo = characterRight + numberRight;
                    var rangeTo = cellStartTo + ":" + cellEndTo;
                    CellReference ce = Utilities.FindOneCellByReference(file, cellStart, true);
                    Utilities.MergeCellInRange(worksheet, rangeTo, characterLeft, numberLeft, characterRight, numberRight);
                }
            }
        }
        public static void RemoveText(List<CellReference> cells, SharedStringTablePart shareStringPart, WorksheetPart worksheetPart)
        {
            if (cells.Count > 0)
            {
                foreach (var cell in cells)
                {
                    UInt32 rowindex = cell.RowIndex;
                    var c = cell;
                    c.Text = "";
                    Utilities.SetDataCell(c, "", rowindex, shareStringPart, worksheetPart);
                }
            }
        }
    }
    public class Utilities_RenderBodyExcel_1_Table<TChild, IParent>
    {
        public static void RenderBodyExcel_1_Table(List<TChild> detail, IParent rp, string newfile, string file, string CellTextTemplate)
        {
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
                WorksheetPart worksheetPart = spreadSheet.WorkbookPart.WorksheetParts.First();

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                Worksheet worksheet = worksheetPart.Worksheet;
                SheetData sheetData = worksheet.GetFirstChild<SheetData>();
                List<CellReference> cellTemplate = Utilities.FindCellByText(file, CellTextTemplate).Where(x => x.Name != "").ToList();
                List<CellReference> cellExistText = Utilities.FindCellExistText(file);
                if (cellExistText.Count() > 0)
                {
                    var copycellExistText = cellExistText.Select(x => new CellReference()
                    {
                        RowIndex = x.RowIndex,
                        Text = x.Text,
                        PropertyName= x.PropertyName,
                        ColumnCharacter = x.ColumnCharacter,
                        Name = x.Name,
                        StyleIndex = x.StyleIndex,
                        TextCopy = x.TextCopy
                    }).ToList();

                    Utilities_Anything.RemoveText(cellExistText, shareStringPart, worksheetPart);

                    CellReference cellTable = cellTemplate.First(x => x.Name == "Table");
                    CellReference _cellTable = Utilities.FindOneCellByReference(file, cellTable.PropertyName, true);
                    List<CellReference> cellBeforeTable = copycellExistText.Where(x => x.RowIndex < _cellTable.RowIndex).ToList();
                    List<CellReference> cellAfterTable = copycellExistText.Where(x => x.RowIndex > _cellTable.RowIndex).ToList();

                    Utilities_RenderOutsideTalbe<IParent>.RenderOutsideTalbe(cellBeforeTable, 0, rp, shareStringPart, worksheetPart);
                    Utilities_RenderTalbe<TChild>.RenderTalbe(_cellTable, file, detail.ToList(), shareStringPart, worksheetPart);
                    Utilities_RenderOutsideTalbe<IParent>.RenderOutsideTalbe(cellAfterTable, detail.Count(), rp, shareStringPart, worksheetPart);

                    List<CellReference> cellMerges = cellTemplate.Where(x => x.Name == "Merge").ToList();
                    Utilities_Anything.RenderMerge(cellMerges, file, detail.Count(), worksheet, shareStringPart, worksheetPart);
                    Utilities_Anything.RemoveText(cellTemplate, shareStringPart, worksheetPart);
                }

                worksheetPart.Worksheet.Save();
            }
        }
    }
}
