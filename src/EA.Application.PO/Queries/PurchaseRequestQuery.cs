using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Application.PO.DTOs;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.MasterModels;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using MassTransit.Initializers;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
namespace EA.Application.PO.Queries
{
    public class PurchaseRequestQueryAll : IQuery<IEnumerable<PurchaseRequestDto>>
    {
        public PurchaseRequestQueryAll() { }
    }
    public class PurchaseRequestQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public PurchaseRequestQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status
        {
            get;
            set;
        }
    }
    public class PurchaseRequestQueryCheckCode : IQuery<bool>
    {
        public PurchaseRequestQueryCheckCode(string code)
        {
            Number = code;
        }
        public string Number
        {
            get;
            set;
        }
    }
    public class PurchaseRequestQueryById : IQuery<PurchaseRequestDto>
    {
        public PurchaseRequestQueryById(Guid Id)
        {
            PurchaseRequestId = Id;
        }
        public Guid PurchaseRequestId
        {
            get;
            set;
        }
    }
    public class ValidateExcelPurchaseRequestQuery : IQuery<List<PurchaseRequestValidateDto>>
    {
        public ValidateExcelPurchaseRequestQuery(IFormFile file, string sheetId, int headerRow, List<ExcelValidateField> listField)
        {
            File = file;
            ListField = listField;
            SheetId = sheetId;
            HeaderRow = headerRow;
        }
        public string SheetId
        {
            get;
            set;
        } = null!;
        public IFormFile File
        {
            get;
            set;
        }
        public int HeaderRow
        {
            get;
            set;
        }
        public List<ExcelValidateField> ListField
        {
            get;
            set;
        }
    }
    public class PurchaseRequestPagingQuery : FopQuery, IQuery<PagedResult<List<PurchaseRequestDto>>>
    {
        public PurchaseRequestPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize, bool? isPurchaseDone, bool? fullControl)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
            IsPurchaseDone = isPurchaseDone;
            FullControl= fullControl;
        }
        public string? Keyword
        {
            get;
            set;
        }
        public string? Filter
        {
            get;
            set;
        }
        public string? Order
        {
            get;
            set;
        }
        public bool? IsPurchaseDone
        {
            get;
            set;
        }
        public bool? FullControl
        {
            get;
            set;
        }
    }
    public class PurchaseRequestQueryHandler : IQueryHandler<PurchaseRequestQueryComboBox, IEnumerable<ComboBoxDto>>,
        IQueryHandler<PurchaseRequestQueryAll, IEnumerable<PurchaseRequestDto>>,
        IQueryHandler<PurchaseRequestQueryCheckCode, bool>,
        IQueryHandler<PurchaseRequestQueryById, PurchaseRequestDto>,
        IQueryHandler<PurchaseRequestPagingQuery, PagedResult<List<PurchaseRequestDto>>>,
        IQueryHandler<ValidateExcelPurchaseRequestQuery, List<PurchaseRequestValidateDto>>
    {
        private readonly IPurchaseRequestRepository _repository;
        private readonly IPurchaseRequestDetailRepository _purchaseRequestDetailRepository;
        private readonly IPurchaseRequestMappingOrderRepository _mapping;
        private readonly IProductRepository _productRepository;
        private readonly IUnitRepository _unitRepository;
        private readonly IObjectRepository _vendorRepository;
        private readonly IContextUser _context;
        private readonly IWorkflowRepository _workflowRepository;
        public PurchaseRequestQueryHandler(
            IPurchaseRequestRepository purchaseRequestRepository, IPurchaseRequestDetailRepository purchaseRequestDetailRepository, IPurchaseRequestMappingOrderRepository mapping, IProductRepository productRepository, IUnitRepository unitRepository, IObjectRepository vendorRepository,
            IContextUser context, IWorkflowRepository workflowRepository)
        {
            _repository = purchaseRequestRepository;
            _purchaseRequestDetailRepository = purchaseRequestDetailRepository;
            _mapping = mapping;
            _productRepository = productRepository;
            _unitRepository = unitRepository;
            _vendorRepository = vendorRepository;
            _context = context;
            _workflowRepository=workflowRepository;
        }
        public async Task<bool> Handle(PurchaseRequestQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetByCode(request.Number);
            if (data is null)
            {
                return false;
            }
            return true;
        }
        public async Task<PurchaseRequestDto> Handle(PurchaseRequestQueryById request, CancellationToken cancellationToken)
        {
            var loginId = _context.GetUserId();
            var purchaseRequest = await _repository.GetByIdQuery(request.PurchaseRequestId);
            var details = await _purchaseRequestDetailRepository.GetByParentId(purchaseRequest.Id);
            var newdetail = details.Select(x => new
            {
                PurchaseRequestDetailId = x.PurchaseRequestDetailId,
                Quantity = x.Quantity,
                QuantityPurchase = x.QuantityPurchase,
                QuantityPurchased = x.QuantityPurchased,
                QuantityApproved = x.QuantityApproved,
            })
                .GroupBy(x => x.PurchaseRequestDetailId)
                .Select((x, index) =>
                {
                    var i = details.FirstOrDefault(t => t.Id == x.Key);
                    return new PurchaseRequestDetailDto()
                    {
                        Id = (Guid)x.Key,
                        PurchaseRequestId = i.PurchaseRequestId,
                        PurchaseRequestDetailId = i.PurchaseRequestDetailId,
                        SourceType = i.SourceType,
                        RequestDate = i.RequestDate,
                        PurchaseTypeId = i.PurchaseTypeId,
                        PurchaseType = i.PurchaseType,
                        ProductId = i.ProductId,
                        ProductCode = i.ProductCode,
                        ProductName = i.ProductName,
                        ProductImage = i.ProductImage,
                        ProductCodeNcc= i.ProductCodeNcc,
                        ProductNameNcc= i.ProductNameNcc,
                        FinishedProductName = i.FinishedProductName,
                        Origin = i.Origin,
                        SubUnitCode = i.SubUnitCode,
                        SubUnitName= i.SubUnitName,
                        SubQuantity = i.SubQuantity,
                        ExchangeRate= i.ExchangeRate,
                        Calculation = i.Calculation,
                        UnitId = i.UnitId,
                        GroupUnitId = i.GroupUnitId,
                        UnitCode = i.UnitCode,
                        UnitName = i.UnitName,
                        UnitType = i.UnitType,
                        UnitRate = i.UnitRate,
                        QuantityStandard = i.QuantityStandard,
                        StockQuantity = i.StockQuantity,
                        AvailableStockQuantity = i.AvailableStockQuantity,
                        ProjectCode = i.ProjectCode,
                        ProjectName = i.ProjectName,
                        ProjectId = i.ProjectId,
                        ManufacturerCode = i.ManufacturerCode,
                        ManufacturerId = i.ManufacturerId,
                        ManufacturerName = i.ManufacturerName,
                        Classify= i.Classify,
                        Quantity = x.Sum(y => y.Quantity),
                        QuantityApproved = x.Sum(y => y.Quantity),
                        QuantityRemaining = (x.Sum(y => y.Quantity) ?? 0) - x.Sum(y => y.QuantityPurchase),
                        UnitPrice = i.UnitPrice,
                        Amount = (i.UnitPrice ?? 0) * x.Sum(y => y.Quantity),
                        ServiceFee = i.ServiceFee,
                        CurrencyCode = i.CurrencyCode,
                        DeliveryDate = i.DeliveryDate,
                        PriorityLevel = i.PriorityLevel,
                        SaleOrderNumber = i.SaleOrderNumber,
                        Socode = i.Socode,
                        SoId= i.SoId,
                        VendorId = i.VendorId,
                        VendorCode = i.VendorCode,
                        VendorName = i.VendorName,
                        CustomerCode = i.CustomerCode,
                        CustomerName = i.CustomerName,
                        CustomerId= i.CustomerId,
                        WarehouseCode= i.WarehouseCode,
                        WarehouseId= i.WarehouseId,
                        WarehouseName= i.WarehouseName,
                        Status = i.Status,
                        Note = i.Note,
                        Description = i.Description,
                        StatusPurchase = i.StatusPurchase,
                        DisplayOrder = i.DisplayOrder,
                        CreatedBy = i.CreatedBy,
                        CreatedDate = i.CreatedDate,
                        CreatedByName = i.CreatedByName,
                        QuantityPurchase = x.Sum(y => y.QuantityPurchase),
                        QuantityPurchased = x.Sum(y => y.QuantityPurchased),
                        ProductCodeKh = i.ProductCodeKh,
                        ProductNameKh = i.ProductNameKh,
                        SectorId = i.SectorId,
                        SectorCode = i.SectorCode,
                        SectorName = i.SectorName,
                        PurchaseEmployeeId = i.PurchaseEmployeeId,
                        PurchaseEmployeeCode = i.PurchaseEmployeeCode,
                        PurchaseEmployeeName = i.PurchaseEmployeeName,
                        SpecificationCode = i.SpecificationCode,
                        File = i.File,
                        STT = index + 1
                    };
                }).ToList();
            var result = ObjectMapper<PurchaseRequest, PurchaseRequestDto>.MapToObject<PurchaseRequestDto>(purchaseRequest);
            result.Employee = purchaseRequest.EmployeeId is not null ? string.Format("{0} - {1}", purchaseRequest.EmployeeCode, purchaseRequest.EmployeeName) : "";
            result.QuantityRemaining = (purchaseRequest.QuantityApproved ?? 0) - (purchaseRequest.QuantityPurchase ?? 0);
            result.Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(purchaseRequest.File) ? "" : purchaseRequest.File);
            result.PurchaseRequestDetail = newdetail;
            return await WorkflowUtilities.GetAndMapWorkflowProcess(result, _context.UserId, _workflowRepository);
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
        public async Task<List<PurchaseRequestValidateDto>> Handle(ValidateExcelPurchaseRequestQuery request, CancellationToken cancellationToken)
        {
            List<PurchaseRequestValidateDto> result = new List<PurchaseRequestValidateDto>();
            try
            {
                var getlistunti = await _unitRepository.GetUnitPaging(1, 10000, null, null);
                var getlistproduct = await _productRepository.GetProductPaging(1, 10000, null, "deleted==false;status==1");
                var getlistvendor = await _vendorRepository.GetAll();
                using (MemoryStream stream = new MemoryStream())
                {
                    request.File.CopyTo(stream);
                    using (SpreadsheetDocument doc = SpreadsheetDocument.Open(stream, false))
                    {
                        WorkbookPart workbookPart = doc.WorkbookPart;
                        Worksheet theWorksheet = ((WorksheetPart)workbookPart.GetPartById(request.SheetId)).Worksheet;
                        SheetData? thesheetdata = (SheetData?)theWorksheet?.GetFirstChild<SheetData>();
                        for (int i = (request.HeaderRow); thesheetdata is not null && i < thesheetdata.ChildElements.Count; i++)
                        {
                            Row thecurrentRow = (Row)thesheetdata.ChildElements[i];
                            PurchaseRequestValidateDto PurchaseRequestValidateDto = new PurchaseRequestValidateDto()
                            {
                                Row = thecurrentRow.RowIndex
                            };
                            foreach (ExcelValidateField field in request.ListField)
                            {
                                if (field.IndexColumn >= 0 && field.IndexColumn < thecurrentRow.ChildElements.Count)
                                {
                                    Cell thecurrentCell = thecurrentRow.Elements<Cell>().FirstOrDefault(cell => GetColumnIndex(cell.CellReference) == field.IndexColumn);
                                    if (thecurrentCell != null)
                                    {
                                        string cellValue = "";
                                        if (thecurrentCell.DataType != null && thecurrentCell.DataType == CellValues.SharedString)
                                        {
                                            int id;
                                            if (Int32.TryParse(thecurrentCell.InnerText, out id))
                                            {
                                                SharedStringItem item = workbookPart.SharedStringTablePart.SharedStringTable.Elements<SharedStringItem>().ElementAt(id);
                                                if (item != null && item.Text != null)
                                                {
                                                    cellValue = item.Text.Text;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            cellValue = (thecurrentCell.CellValue == null) ? thecurrentCell.InnerText : thecurrentCell.CellValue.Text;
                                        }
                                        switch (field.Field)
                                        {
                                            case "ProductCode":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                    PurchaseRequestValidateDto.Errors.Add("productCode isRequired");
                                                }
                                                else
                                                {
                                                    var getproduct = getlistproduct?.Where(x => x.Code.ToLower().Trim().Equals(cellValue.ToLower().Trim())).FirstOrDefault();
                                                    if (getproduct != null)
                                                    {
                                                        PurchaseRequestValidateDto.ProductId = getproduct?.Id;
                                                        PurchaseRequestValidateDto.ProductName = getproduct?.Name;
                                                        PurchaseRequestValidateDto.UnitType = getproduct?.UnitType;
                                                    }
                                                    else
                                                    {
                                                        PurchaseRequestValidateDto.Errors.Add("productCode IsNotExist");
                                                    }
                                                }
                                                PurchaseRequestValidateDto.ProductCode = cellValue;
                                                break;
                                            case "ProductName":
                                                if (PurchaseRequestValidateDto.ProductName != null && !PurchaseRequestValidateDto.ProductName.ToLower().Trim().Equals(cellValue.ToLower().Trim()))
                                                {
                                                    PurchaseRequestValidateDto.Errors.Add("productName donotmatch");
                                                    PurchaseRequestValidateDto.ProductName = cellValue;

                                                }
                                                break;
                                            case "UnitCode":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                    PurchaseRequestValidateDto.Errors.Add("unitCode isRequired");
                                                }
                                                else
                                                {
                                                    var unit = getlistunti.FirstOrDefault(a => PurchaseRequestValidateDto.ProductCode != null && PurchaseRequestValidateDto.UnitType != null && cellValue != null &&
                                                        a.GroupUnitCode != null &&
                                                        a.GroupUnitCode.ToLower() == PurchaseRequestValidateDto.UnitType.ToLower() && cellValue.ToLower() == a.Code.ToLower());
                                                    if (unit == null)
                                                    {
                                                        PurchaseRequestValidateDto.Errors.Add("unitCode incorrect");
                                                    }
                                                    else
                                                    {
                                                        PurchaseRequestValidateDto.UnitId = unit.Id;
                                                        PurchaseRequestValidateDto.UnitName = unit.Name;
                                                        PurchaseRequestValidateDto.UnitRate = unit.Rate;
                                                    }
                                                }
                                                PurchaseRequestValidateDto.UnitCode = cellValue;
                                                break;
                                            case "UnitName":
                                                if (PurchaseRequestValidateDto.UnitName != null && !PurchaseRequestValidateDto.UnitName.ToLower().Trim().Equals(cellValue.ToLower().Trim()))
                                                {
                                                    PurchaseRequestValidateDto.Errors.Add("UnitName donotmatch");
                                                    PurchaseRequestValidateDto.UnitName = cellValue;

                                                }
                                                break;
                                            case "VendorCode":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                    //PurchaseRequestValidateDto.Errors.Add("vendorCode isRequired");
                                                }
                                                else
                                                {
                                                    var getvendor = getlistvendor.Where(x => x.Code.ToLower().Trim().Equals(cellValue.ToLower().Trim())).FirstOrDefault();
                                                    if (getvendor != null)
                                                    {
                                                        PurchaseRequestValidateDto.VendorId = getvendor?.Id;
                                                        PurchaseRequestValidateDto.VendorName = getvendor?.Name;
                                                    }
                                                    else
                                                    {
                                                        PurchaseRequestValidateDto.Errors.Add("vendorCode incorrect");
                                                    }
                                                }
                                                PurchaseRequestValidateDto.VendorCode = cellValue;
                                                break;
                                            case "QuantityRequest":
                                                try
                                                {
                                                    double quantityRequest;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out quantityRequest))
                                                        {
                                                            PurchaseRequestValidateDto.Errors.Add("quantityRequest notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (quantityRequest <= 0)
                                                            {
                                                                PurchaseRequestValidateDto.Errors.Add("quantityRequest mustbegreaterthan0");
                                                            }
                                                        }

                                                    }
                                                    //else
                                                    //{
                                                    //    PurchaseRequestValidateDto.Errors.Add("quantityRequest isRequired");
                                                    //}
                                                }
                                                catch (Exception ex)
                                                {
                                                    PurchaseRequestValidateDto.Errors.Add("" + ex + "");
                                                }

                                                PurchaseRequestValidateDto.Quantity = ((cellValue ?? "") == "" ? "0" : cellValue).Replace(",", ".");
                                                break;
                                            case "UnitPrice":
                                                try
                                                {
                                                    double amount;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out amount))
                                                        {
                                                            PurchaseRequestValidateDto.Errors.Add("UnitPriceExpected notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (amount < 0)
                                                            {
                                                                PurchaseRequestValidateDto.Errors.Add("UnitPriceExpected mustbegreaterorequalthan0");
                                                            }
                                                        }
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    PurchaseRequestValidateDto.Errors.Add("" + ex + "");
                                                }
                                                PurchaseRequestValidateDto.UnitPrice = cellValue.Replace(",", ".");
                                                break;
                                            case "DeliveryDate":
                                                double excelDateValue;
                                                if (double.TryParse(cellValue, out excelDateValue))
                                                {
                                                    PurchaseRequestValidateDto.DeliveryDate = DateTime.FromOADate(excelDateValue).ToString("yyyy-MM-dd");
                                                }
                                                else if (cellValue == "")
                                                {
                                                    PurchaseRequestValidateDto.Errors.Add("DateNeed isRequired");
                                                    PurchaseRequestValidateDto.DeliveryDate = null;
                                                }
                                                else
                                                {
                                                    PurchaseRequestValidateDto.DeliveryDate = cellValue;
                                                    PurchaseRequestValidateDto.Errors.Add("DateNeed notincorrectformat");
                                                }

                                                break;
                                            case "PriorityLevel":
                                                switch (cellValue.ToLower().Trim())
                                                {
                                                    case "":
                                                        PurchaseRequestValidateDto.PriorityLevel = null;
                                                        break;
                                                    case "gấp":
                                                        PurchaseRequestValidateDto.PriorityLevel = "1";
                                                        break;
                                                    case "bình thường":
                                                        PurchaseRequestValidateDto.PriorityLevel = "0";
                                                        break;
                                                    default:
                                                        PurchaseRequestValidateDto.Errors.Add("priorityLevel notincorrectformat");
                                                        PurchaseRequestValidateDto.PriorityLevel = cellValue;
                                                        break;
                                                }
                                                break;
                                            case "Note":
                                                PurchaseRequestValidateDto.Note = cellValue.Replace("\r\n", ". ").Replace("\n", ". ");
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                            }
                            if (!String.IsNullOrEmpty(PurchaseRequestValidateDto.ProductCode))
                            {
                                result.Add(PurchaseRequestValidateDto);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var mess = ex.Message;
            }
            return result;
        }
        public async Task<IEnumerable<PurchaseRequestDto>> Handle(PurchaseRequestQueryAll request, CancellationToken cancellationToken)
        {
            var purchaseRequests = await _repository.GetAll();
            var details = await _purchaseRequestDetailRepository.GetAll();
            var result = purchaseRequests.Select(a => new PurchaseRequestDto()
            {
                Id = a.Id,
                Code = a.Code,
                RequestBy = a.RequestBy,
                RequestByName = a.RequestByName,
                RequestByEmail = a.RequestByEmail,
                RequestDate = a.RequestDate,
                CurrencyCode = a.CurrencyCode,
                CurrencyName = a.CurrencyName,
                Proposal = a.Proposal,
                Status = a.Status,
                CreatedBy = a.CreatedBy,
                CreatedDate = a.CreatedDate,
                UpdatedBy = a.UpdatedBy,
                UpdatedDate = a.UpdatedDate,
                CreatedByName = a.CreatedByName,
                UpdatedByName = a.UpdatedByName,
                Quantity = a.Quantity,
                QuantityApproved = a.QuantityApproved,
                StatusPurchase = a.StatusPurchase,
                QuantityPurchase = a.QuantityPurchase,
                QuantityPurchased = a.QuantityPurchased,
                DepartmentUseName= a.DepartmentUseName,
            });
            return result;
        }
        public async Task<PagedResult<List<PurchaseRequestDto>>> Handle(PurchaseRequestPagingQuery request, CancellationToken cancellationToken)
        {
            var loginId = _context.GetUserId();
            // Hiển thị phiếu mà người dùng có quyền

            var response = new PagedResult<List<PurchaseRequestDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseRequest>.Build(
                request.Filter,
                request.Order,
                request.PageNumber,
                request.PageSize);
 
            var (datas, count) = await _repository.Filter(request.Keyword, request.IsPurchaseDone, loginId, fopRequest);
            var listWorkflowProcess = new List<WorkflowProcess>();
            if (datas.Any())
            {
                string filter = $"status==0;and$" + string.Join(";", datas.Select(item => $"ticketId=={item.Id}")) + ";or";
                listWorkflowProcess = await _workflowRepository.PostWorkflowProcessPaging("", filter, "", 1, datas.Count());
            }

            var mapping = await _mapping.GetByPurchaseRequestId(datas?.Select(x => x.Id).ToList());
            var data = datas.Select(a =>
            {
                //Quy trình hiện tại của phiếu
                var currentProcess = listWorkflowProcess?.FirstOrDefault(y => y.TicketId == a.Id);
                return new PurchaseRequestDto()
                {
                    Id = a.Id,
                    Code = a.Code,
                    RequestBy = a.RequestBy,
                    RequestByName = a.RequestByName,
                    RequestByEmail = a.RequestByEmail,
                    EmployeeId = a.EmployeeId,
                    Employee = string.Format("{0} - {1}", a.EmployeeCode, a.EmployeeName),
                    RequestDate = a.RequestDate,
                    ExchangeRate = a.ExchangeRate,
                    Calculation = a.Calculation,
                    CurrencyCode = a.CurrencyCode,
                    CurrencyName = a.CurrencyName,
                    Proposal = a.Proposal,
                    Status = a.Status,
                    IsTransferProcess = a.IsTransferProcess,
                    TypeWorkflow = a.TypeWorkflow,
                    CreatedBy = a.CreatedBy,
                    CreatedDate = a.CreatedDate,
                    UpdatedBy = a.UpdatedBy,
                    UpdatedDate = a.UpdatedDate,
                    CreatedByName = a.CreatedByName,
                    UpdatedByName = a.UpdatedByName,
                    PurchaseType = a.PurchaseType,
                    PurchaseTypeId = a.PurchaseTypeId,
                    Socode = a.Socode,
                    Quantity = a.Quantity,
                    QuantityApproved = a.QuantityApproved,
                    StatusPurchase = a.StatusPurchase,
                    QuantityPurchase = mapping.Where(x => x.PurchaseRequestId == a.Id).Sum(x => x.QuantityPurchase),
                    QuantityPurchased = mapping.Where(x => x.PurchaseRequestId == a.Id).Sum(x => x.QuantityPurchased),
                    QuantityRemaining = (a.QuantityApproved ?? 0) - (mapping.Where(x => x.PurchaseRequestId == a.Id).Sum(x => x.QuantityPurchase) ?? 0),
                    CurrentProcessCode = currentProcess?.WorkflowStateCode,
                    CurrentProcess = currentProcess?.ProcessStatus ?? "Không xác định",
                    Approver = currentProcess?.ApproverName,
                    DeadlineStatus = currentProcess?.DeadlineStatus,
                    TimeLeft = currentProcess?.TimeLeft,
                    DurationUnit = currentProcess?.DurationUnit,
                    HasPermissionApprove = currentProcess?.ApproverId?.Contains(loginId.ToString()) ?? false,
                    DepartmentName = a.DepartmentName
                };
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<IEnumerable<ComboBoxDto>> Handle(PurchaseRequestQueryComboBox request, CancellationToken cancellationToken)
        {
            var PurchaseRequests = await _repository.GetListCbx(request.Status);
            var result = PurchaseRequests.Where(x => x.Status == 1).Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Code
            });
            return result;
        }
    }
}