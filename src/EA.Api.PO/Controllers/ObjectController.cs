using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Numerics;
using System.Reflection.Emit;
using System.Xml.Linq;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObjectController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly IWebHostEnvironment _environment;

        public ObjectController(IMediatorHandler mediator, IContextUser context, IWebHostEnvironment environment)
        {
            _mediator = mediator;
            _context = context;
            _environment = environment;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] ComboBoxRequest request)
        {
            var result = await _mediator.Send(new ObjectQueryComboBox(request.Status));
            return Ok(result);
        }

        [HttpGet("get-by-account-id/{id}")]
        public async Task<IActionResult> GetByAccountId(Guid id)
        {
            var employeeQueryByAccountId = new ObjectQueryByAccountId(id);
            var result = await _mediator.Send(employeeQueryByAccountId);
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] ObjectPagingRequest request)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            if (request.GroupId != null)
            {
                parameters.Add("groupId", request.GroupId);
            }
            var query = new ObjectPagingQuery(request.Keyword, parameters, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-code/{code}")]
        public async Task<IActionResult> GetbyCode(string code)
        {
            var query = new ObjectQueryByCode(code);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var ObjectId = new Guid(id);
            ObjectQueryById queryById = new ObjectQueryById(ObjectId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }


        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddObjectRequest request)
        {
            var Code = request.Code;
            var objectId = request.Id == null || request.Id == System.Guid.Empty ? Guid.NewGuid() : (Guid)request.Id;
            var create = _context.GetUserId();
            var createName = _context.UserClaims.FullName;
            var createdDate = DateTime.Now;

            var groups = request.Groups?.Select(x => new GroupEmployeeMappingDto()
            {
                //
                EmployeeId = objectId,
                //
                ObjectId = objectId,
                GroupEmployeeId = x.GroupEmployeeId,
                IsLeader = x.IsLeader
            }).ToList();

            var listAddress = EA.NetDevPack.Utilities.ObjectMapper<AddObjectAddressRequest, ObjectAddressDto>.MapToList<ObjectAddressDto>(request.ListAddress)
                .Select((x, i) =>
                {
                    x.Id = Guid.NewGuid();
                    x.ObjectId = objectId;
                    x.SortOrder = i;
                    return x;
                }).ToList();
            var listContact = EA.NetDevPack.Utilities.ObjectMapper<AddObjectContactRequest, ObjectContactDto>.MapToList<ObjectContactDto>(request.ListContact)
                .Select((x, i) =>
                {
                    x.Id = Guid.NewGuid();
                    x.ObjectId = objectId;
                    x.SortOrder = i;
                    return x;
                }).ToList();
            var listBank = EA.NetDevPack.Utilities.ObjectMapper<AddObjectBankRequest, ObjectBankDto>.MapToList<ObjectBankDto>(request.ListBank)
                .Select((x, i) =>
                {
                    x.Id = Guid.NewGuid();
                    x.ObjectId = objectId;
                    x.SortOrder = i;
                    return x;
                }).ToList();

            var listWorkProcess = request.ListWorkProcess?.Select((x, i) => new ObjectWorkProcessDto()
            {
                Id = Guid.NewGuid(),
                ObjectId = objectId,
                Title = x.Title,
                Description = x.Description,
                Status = x.Status ?? 1,
                SortOrder = i
            }).ToList();

            var ObjectAddCommand = new ObjectAddCommand(
                objectId,
                request.Scope,
                request.Type,
                request.IsVendor,
                request.IsCustomer,
                request.IsEmployee,
                request.AccountId,
                request.AccountName,
                Code,
                request.ShortName,
                request.Name,
                request.Image,
                request.Phone,
                request.Email,
                request.Fax,
                request.Country,
                request.Province,
                request.District,
                request.Ward,
                request.Address,
                request.ZipCode,
                request.Website,
                request.TaxCode,
                request.BusinessSector,
                request.CompanySize,
                request.Capital,
                request.EstablishedDate,
                request.Tags,
                request.Status,
                request.GroupVendorId,
                request.GroupVendorName,
                request.GroupEmployeeId,
                request.GroupEmployeeName,
                request.GroupEmployee,
                request.Note,
                request.Gender,
                request.Year,
                request.Month,
                request.Day,
                request.IdNumber,
                request.DateOfIssuanceId,
                request.PlaceOfIssuanceId,
                request.Debt,
                request.DebtLimit,
                request.CurrencyCode,
                request.CurrencyName,
                request.PaymentTermId,
                request.PaymentTermName,
                request.OrganizationId,
                request.DeliveryConditionId,
                request.PurchaseEmployeeId,
                request.PurchaseEmployeeCode,
                request.PurchaseEmployeeName,
                request.MainService,
                request.DeliveryDate,
                request.DeliveryDateText,
                request.IsManufacture,
                request.IsCustomsAgency,
                request.IsAgency,
                request.IsAuto,
                request.ModuleCode,
                request.File,
                request.OldCustomerCode,
                groups,
                listAddress,
                listContact,
                listBank,
                listWorkProcess
          );
            var result = await _mediator.SendCommand(ObjectAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditObjectRequest request)
        {
            var objectId = new Guid(request.Id);
            ObjectDto dataObject = await _mediator.Send(new ObjectQueryById(objectId));

            if (dataObject == null) return BadRequest(new ValidationResult("Object not exists"));

            var groups = request.Groups?.Select(x => new GroupEmployeeMappingDto()
            {
                Id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                EmployeeId = objectId,
                ObjectId = objectId,
                GroupEmployeeId = x.GroupEmployeeId,
                IsLeader = x.IsLeader
            }).ToList();

            var listAddress = EA.NetDevPack.Utilities.ObjectMapper<EditObjectAddressRequest, ObjectAddressDto>.MapToList<ObjectAddressDto>(request.ListAddress)
               .Select((x, i) =>
               {
                   x.Id = (Guid)((x.Id == null || x.Id == Guid.Empty) ? Guid.NewGuid() : x.Id);
                   x.ObjectId = objectId;
                   x.SortOrder = i;
                   return x;
               }).ToList();
            var listContact = EA.NetDevPack.Utilities.ObjectMapper<EditObjectContactRequest, ObjectContactDto>.MapToList<ObjectContactDto>(request.ListContact)
               .Select((x, i) =>
               {
                   x.Id = (Guid)((x.Id == null || x.Id == Guid.Empty) ? Guid.NewGuid() : x.Id);
                   x.ObjectId = objectId;
                   x.SortOrder = i;
                   return x;
               }).ToList();
            var listBank = EA.NetDevPack.Utilities.ObjectMapper<EditObjectBankRequest, ObjectBankDto>.MapToList<ObjectBankDto>(request.ListBank)
               .Select((x, i) =>
               {
                   x.Id = (Guid)((x.Id == null || x.Id == Guid.Empty) ? Guid.NewGuid() : x.Id);
                   x.ObjectId = objectId;
                   x.SortOrder = i;
                   return x;
               }).ToList();

            var listWorkProcess = request.ListWorkProcess?.Select((x, i) => new ObjectWorkProcessDto()
            {
                Id = (Guid)((x.Id == null || x.Id == Guid.Empty) ? Guid.NewGuid() : x.Id),
                ObjectId = objectId,
                Title = x.Title,
                Description = x.Description,
                Status = x.Status ?? 1,
                SortOrder = i
            }).ToList();

            var ObjectEditCommand = new ObjectEditCommand(
                objectId,
                request.Scope,
                request.Type,
                request.IsVendor,
                request.IsCustomer,
                request.IsEmployee,
                request.AccountId,
                request.AccountName,
                request.Code,
                request.ShortName,
                request.Name,
                request.Image,
                request.Phone,
                request.Email,
                request.Fax,
                request.Country,
                request.Province,
                request.District,
                request.Ward,
                request.Address,
                request.ZipCode,
                request.Website,
                request.TaxCode,
                request.BusinessSector,
                request.CompanySize,
                request.Capital,
                request.EstablishedDate,
                request.Tags,
                request.Status,
                request.GroupVendorId,
                request.GroupVendorName,
                request.GroupEmployeeId,
                request.GroupEmployeeName,
                request.GroupEmployee,
                request.Note,
                request.Gender,
                request.Year,
                request.Month,
                request.Day,
                request.IdNumber,
                request.DateOfIssuanceId,
                request.PlaceOfIssuanceId,
                request.Debt,
                request.DebtLimit,
                request.CurrencyCode,
                request.CurrencyName,
                request.PaymentTermId,
                request.PaymentTermName,
                request.OrganizationId,
                request.DeliveryConditionId,
                request.PurchaseEmployeeId,
                request.PurchaseEmployeeCode,
                request.PurchaseEmployeeName,
                request.MainService,
                request.DeliveryDate,
                request.DeliveryDateText,
                request.IsManufacture,
                request.IsCustomsAgency,
                request.IsAgency,
                request.File,
                request.OldCustomerCode,
                groups,
                listAddress,
                listContact,
                listBank,
                listWorkProcess
           );

            var result = await _mediator.SendCommand(ObjectEditCommand);

            return Ok(result);
        }

        [HttpPost("add-many")]
        public async Task<IActionResult> AddMany([FromBody] AddVendorManyRequest request)
        {
            var vendor = request.Vendor.Select(x => new ObjectDto()
            {
                Type = x.Type,
                ShortName = x.ShortName,
                IsCustomer = x.IsCustomer,
                IsEmployee = x.IsEmployee,
                IsVendor = x.IsVendor,
                Code = x.Code,
                Name = x.Name,
                Image = x.Image,
                Phone = x.Phone,
                Email = x.Email,
                Fax = x.Fax,
                Country = x.Country,
                Province = x.Province,
                District = x.District,
                Ward = x.Ward,
                Address = x.Address,
                ZipCode = x.ZipCode,
                Website = x.Website,
                TaxCode = x.TaxCode,
                BusinessSector = x.BusinessSector,
                CompanySize = x.CompanySize,
                Capital = x.Capital,
                EstablishedDate = x.EstablishedDate,
                Tags = x.Tags,
                Status = x.Status,
                GroupVendorId = x.GroupVendorId,
                GroupVendorName = x.GroupVendorName,
                GroupEmployeeId = x.GroupEmployeeId,
                GroupEmployeeName = x.GroupEmployeeName,
                Note = x.Note,
                Gender = x.Gender,
                Year = x.Year,
                Month = x.Month,
                Day = x.Day,
                IdNumber = x.IdNumber,
                DateOfIssuanceId = x.DateOfIssuanceId,
                PlaceOfIssuanceId = x.PlaceOfIssuanceId,
                Debt = x.Debt,
                DebtLimit = x.DebtLimit,
                CurrencyCode = x.CurrencyCode,
                CurrencyName = x.CurrencyName,
                PaymentTermId = x.PaymentTermId,
                PaymentTermName = x.PaymentTermName,

            }
            ).ToList();
            var command = new AddObjectManyCommand(
                vendor
                );

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.SendCommand(new ObjectDeleteCommand(id));
            return Ok(result);
        }

        [HttpGet("export-excel")]
        public async Task<IActionResult> ExportExcel([FromQuery] FilterQuery request)
        {
            try
            {
                var query = new ObjectQueryExcel(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);

                var result = await _mediator.Send(query);

                string path = _environment.ContentRootPath;
                string file = path + "/Template/Vendor.xlsx";
                string newfile = path + "/Print/" + "test" + ".xlsx";

                string[] deleteFiles = Directory.GetFiles(path + "/Print/");
                foreach (string deleteFile in deleteFiles)
                {
                    System.IO.File.Delete(deleteFile);
                }
                System.IO.File.Copy(file, newfile);

                string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

                string CellTextTemplate = "Table";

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
                    List<CellReference> cellTemplate = Utilities.Utilities.FindCellByText(file, CellTextTemplate).Where(x => x.Name != "").ToList();
                    List<CellReference> cellExistText = Utilities.Utilities.FindCellExistText(file);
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

                        Utilities.Utilities_Anything.RemoveText(cellExistText, shareStringPart, worksheetPart);
                        CellReference cellTable = cellTemplate.First(x => x.Name == "Table");
                        CellReference _cellTable = Utilities.Utilities.FindOneCellByReference(file, cellTable.PropertyName, true);
                        List<CellReference> cellBeforeTable = copycellExistText.Where(x => x.RowIndex < _cellTable.RowIndex).ToList();
                        List<CellReference> cellAfterTable = copycellExistText.Where(x => x.RowIndex > _cellTable.RowIndex).ToList();

                        ObjectDto objectDto = new ObjectDto();
                        Utilities.Utilities_RenderOutsideTalbe<ObjectDto>.RenderOutsideTalbe(cellBeforeTable, 0, objectDto, shareStringPart, worksheetPart);
                        Utilities.Utilities_RenderTalbe<ObjectDto>.RenderTalbe(_cellTable, file, result.Items, shareStringPart, worksheetPart);
                        Utilities.Utilities_RenderOutsideTalbe<ObjectDto>.RenderOutsideTalbe(cellAfterTable, result.Items.Count(), objectDto, shareStringPart, worksheetPart);

                        List<CellReference> cellMerges = cellTemplate.Where(x => x.Name == "Merge").ToList();
                        Utilities.Utilities_Anything.RenderMerge(cellMerges, file, result.Items.Count(), worksheet, shareStringPart, worksheetPart);
                        Utilities.Utilities_Anything.RemoveText(cellTemplate, shareStringPart, worksheetPart);
                    }

                    worksheetPart.Worksheet.Save();
                }
                var filepath = Path.Combine(path, "Print", newfile);
                return File(System.IO.File.ReadAllBytes(filepath), "application/xlsx", System.IO.Path.GetFileName(filepath));
            }
            catch (Exception ex)
            {
                return BadRequest(new ValidationResult(ex.Message));
            }
        }

    }
}
