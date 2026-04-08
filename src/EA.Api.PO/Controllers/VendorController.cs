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
    public class VendorController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly IWebHostEnvironment _environment;
        private readonly IPurchaseRequestDetailRepository _purchaseRequestDetailRepository;
        private readonly IPurchaseContractRepository _purchaseContractRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IImportWarehouseRepository _importWarehouseRepository;
        private readonly IReturnOrderRepository _returnOrderRepository;
        private readonly IAdvanceRequestRepository _advanceRequestRepository;
        private readonly IPriceListRepository _priceListRepository;
        private readonly IVendorRepository _vendorRepository;

        public VendorController(IMediatorHandler mediator, IContextUser context,
            IWebHostEnvironment environment,
            IPurchaseRequestDetailRepository purchaseRequestDetailRepository,
            IPurchaseContractRepository purchaseContractRepository,
            IPurchaseOrderRepository purchaseOrderRepository,
            IImportWarehouseRepository importWarehouseRepository,
            IReturnOrderRepository returnOrderRepository,
            IAdvanceRequestRepository advanceRequestRepository,
            IPriceListRepository priceListRepository,
            IVendorRepository vendorRepository)
        {
            _mediator = mediator;
            _context = context;
            _environment = environment;
            _purchaseRequestDetailRepository = purchaseRequestDetailRepository;
            _purchaseContractRepository = purchaseContractRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _returnOrderRepository = returnOrderRepository;
            _advanceRequestRepository = advanceRequestRepository;
            _priceListRepository = priceListRepository;
            _importWarehouseRepository = importWarehouseRepository;
            _vendorRepository = vendorRepository;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] ComboBoxRequest request)
        {
            var result = await _mediator.Send(new VendorQueryComboBox(request.Status));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] VendorFilterQuery request)
        {
            if (request.WithEmployee == true)
            {
                var query = new VendorPagingWithEmployeeQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            } else
            {
                var query = new VendorPagingQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var VendorId = new Guid(id);
            VendorQueryById queryById = new VendorQueryById(VendorId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpGet("get-by-code/{code}")]
        public async Task<IActionResult> GetbyCode(string code)
        {
            var item = new VendorQueryByCode(code);
            var result = await _mediator.Send(item);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddVendorRequest request)
        {
            int UsedStatus = 1;
            var Code = request.Code;
            if (request.IsAuto == 1)
            {
                Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
            }
            else
            {
                var useCodeCommand = new UseCodeCommand(
                    request.ModuleCode,
                    Code
                    );
                _mediator.SendCommand(useCodeCommand);
            }

            var vendorId = Guid.NewGuid();
            var create = _context.GetUserId();
            var createName = _context.UserClaims.FullName;
            var createdDate = DateTime.Now;

            var listAddress = request.ListAddress?.Select(x => new VendorAddressDto()
            {
                Id = Guid.NewGuid(),
                VendorId = vendorId,
                Name = x.Name,
                Country = x.Country,
                Province = x.Province,
                District = x.District,
                Ward = x.Ward,
                Address = x.Address,
                BillingDefault = x.BillingDefault,
                ShippingDefault = x.ShippingDefault,
                Email = x.Email,
                Phone = x.Phone,
                ZipCode = x.ZipCode,
                Note = x.Note,
                DisplayOrder = x.DisplayOrder,
                Status = x.Status ?? 1
            }).ToList();

            var ListContact = request.ListContact?.Select(x => new VendorContactDto()
            {
                Id = Guid.NewGuid(),
                VendorId = vendorId,
                Gender = x.Gender,
                Facebook = x.Facebook,
                Tags = x.Tags,
                Address = x.Address,
                Name = x.Name,
                JobTitle = x.JobTitle,
                Phone = x.Phone,
                Email = x.Email,
                Note = x.Note,
                Status = x.Status ?? 1,
                DisplayOrder = x.DisplayOrder
            }).ToList();

            var listBank = request.ListBank?.Select(x => new VendorBankDto()
            {
                Id = Guid.NewGuid(),
                VendorId = vendorId,
                BankId = x.BankId,
                BankCode= x.BankCode,
                BankName= x.BankName,
                BankShortName= x.BankShortName,
                BankBranch = x.BankBranch,
                AccountName = x.AccountName,
                AccountNumber = x.AccountNumber,
                IsDefault = x.IsDefault,
                Status = x.Status ?? 1,
                SortOrder = x.SortOrder
            }).ToList();

            var VendorAddCommand = new VendorAddCommand(
                vendorId,
                request.Type,
                request.IsCustomer,
                Code,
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
                listAddress,
                ListContact,
                listBank
          );
            var result = await _mediator.SendCommand(VendorAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditVendorRequest request)
        {
            var vendorId = new Guid(request.Id);
            VendorDto dataVendor = await _mediator.Send(new VendorQueryById(vendorId));

            if (dataVendor == null) return BadRequest(new ValidationResult("Vendor not exists"));

            var listAddress = request.ListAddress?.Select(x => new VendorAddressDto()
            {
                Id = (Guid)((x.Id == null || x.Id == Guid.Empty) ? Guid.NewGuid() : x.Id),
                VendorId = vendorId,
                Name = x.Name,
                Country = x.Country,
                Province = x.Province,
                District = x.District,
                Ward = x.Ward,
                Address = x.Address,
                BillingDefault = x.BillingDefault,
                ShippingDefault = x.ShippingDefault,
                Email = x.Email,
                Phone = x.Phone,
                ZipCode = x.ZipCode,
                Note = x.Note,
                DisplayOrder = x.DisplayOrder,
                Status = x.Status ?? 1
            }).ToList();
            var ListContact = request.ListContact?.Select(x => new VendorContactDto()
            {
                Id = (Guid)((x.Id == null || x.Id == Guid.Empty) ? Guid.NewGuid() : x.Id),
                VendorId = vendorId,
                Gender = x.Gender,
                Facebook = x.Facebook,
                Tags = x.Tags,
                Address = x.Address,
                Name = x.Name,
                JobTitle = x.JobTitle,
                Phone = x.Phone,
                Email = x.Email,
                Note = x.Note,
                Status = x.Status ?? 1,
                DisplayOrder = x.DisplayOrder
            }).ToList();
            var listBank = request.ListBank?.Select(x => new VendorBankDto()
            {
                Id = (Guid)((x.Id == null || x.Id == Guid.Empty) ? Guid.NewGuid() : x.Id),
                VendorId = vendorId,
                BankId = x.BankId,
                BankCode= x.BankCode,
                BankName= x.BankName,
                BankShortName= x.BankShortName,
                BankBranch = x.BankBranch,
                AccountName = x.AccountName,
                AccountNumber = x.AccountNumber,
                IsDefault = x.IsDefault,
                Status = x.Status ?? 1,
                SortOrder = x.SortOrder
            }).ToList();

            var listDeleteAddress = request.ListDeleteAddress?.Select(x => new DeleteByIdDto()
            {
                Id = x.Id
            }).ToList();
            var listDeleteContactInfo = request.ListDeleteContactInfo?.Select(x => new DeleteByIdDto()
            {
                Id = x.Id
            }).ToList();
            var listDeleteBank = request.ListDeleteBank?.Select(x => new DeleteByIdDto()
            {
                Id = x.Id
            }).ToList();

            var VendorEditCommand = new VendorEditCommand(
                vendorId,
                request.Type,
                request.IsCustomer,
                request.Code,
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
                listAddress,
                ListContact,
                listBank,
                listDeleteAddress,
                listDeleteContactInfo,
                listDeleteBank
           );

            var result = await _mediator.SendCommand(VendorEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var vendor = await _vendorRepository.GetById(id);
            if (vendor is null)
            {
                return BadRequest(new ValidationResult("Vendor not exists"));
            } else
            {
                var rq = await _purchaseRequestDetailRepository.GetByVendor(vendor.Code);
                if (rq.Count() > 0)
                {
                    return BadRequest(new ValidationResult("Vendor has been used, cannot delete"));
                }
                var ct = await _purchaseContractRepository.GetByVendor(vendor.Code);
                if (ct.Count() > 0)
                {
                    return BadRequest(new ValidationResult("Vendor has been used, cannot delete"));
                }
                var po = await _purchaseOrderRepository.GetByVendor(vendor.Code);
                if (po.Count() > 0)
                {
                    return BadRequest(new ValidationResult("Vendor has been used, cannot delete"));
                }
                var iw = await _importWarehouseRepository.GetByVendor(vendor.Code);
                if (iw.Count() > 0)
                {
                    return BadRequest(new ValidationResult("Vendor has been used, cannot delete"));
                }
                var ro = await _returnOrderRepository.GetByVendor(vendor.Code);
                if (ro.Count() > 0)
                {
                    return BadRequest(new ValidationResult("Vendor has been used, cannot delete"));
                }
                var ad = await _advanceRequestRepository.GetByVendor(vendor.Code);
                if (ad.Count() > 0)
                {
                    return BadRequest(new ValidationResult("Vendor has been used, cannot delete"));
                }
                var pl = await _priceListRepository.GetByVendor(vendor.Code);
                if (pl.Count() > 0)
                {
                    return BadRequest(new ValidationResult("Vendor has been used, cannot delete"));
                }
            }

            var result = await _mediator.SendCommand(new VendorDeleteCommand(id));

            return Ok(result);
        }

        [HttpGet("export-excel")]
        public async Task<IActionResult> ExportExcel([FromQuery] FilterQuery request)
        {
            try
            {
                var query = new VendorQueryExcel(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);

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

                VendorDto vendorDto = new VendorDto();  
                Utilities.Utilities_RenderBodyExcel_1_Table<VendorDto, VendorDto>.RenderBodyExcel_1_Table(result.Items.ToList(), vendorDto, newfile, file, CellTextTemplate);
                var filepath = Path.Combine(path, "Print", newfile);
                return File(System.IO.File.ReadAllBytes(filepath), "application/xlsx", System.IO.Path.GetFileName(filepath));
            }
            catch (Exception ex)
            {
                return BadRequest(new ValidationResult(ex.Message));
            }
        }
        [HttpPost("add-many")]
        public async Task<IActionResult> AddMany([FromBody] AddVendorManyRequest request)
        {
            var vendor = request.Vendor.Select(x => new VendorDto()
            {
                Type = x.Type,
                //VendorType = x.Type,
                IsCustomer = x.IsCustomer,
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
            var vendorAdress = request.ListAddress.Select(x => new VendorAddressDto()
            {
                VendorId = x.VendorId,
                VendorName = x.Name,
                EmployeeId = x.EmployeeId,
                Name = x.Name,
                Country = x.Country,
                Province = x.Province,
                District = x.District,
                Ward = x.Ward,
                Address = x.Address,
                Email = x.Email,
                Phone = x.Phone,
                ZipCode = x.ZipCode,
                BillingDefault = x.BillingDefault,
                ShippingDefault = x.ShippingDefault,
                Note = x.Note,
                Status = x.Status,
                DisplayOrder = x.DisplayOrder,
            }).ToList();
            var listContact = request.ListContact.Select(x => new VendorContactDto()
            {
                VendorId = x.VendorId,
                EmployeeId = x.EmployeeId,
                Gender = x.Gender,
                Facebook = x.Facebook,
                Tags = x.Tags,
                Address = x.Address,
                Name = x.Name,
                JobTitle = x.JobTitle,
                Phone = x.Phone,
                Email = x.Email,
                Note = x.Note
            }).ToList();
            var listBank = request.ListBank.Select(x => new VendorBankDto()
            {
                VendorId = x.VendorId,
                EmployeeId = x.EmployeeId,
                BankId = x.BankId,
                BankCode= x.BankCode,
                BankShortName= x.BankShortName,
                BankName= x.BankName,
                BankBranch = x.BankBranch,
                AccountName = x.AccountName,
                AccountNumber = x.AccountNumber,
                IsDefault = x.IsDefault,
                Status = x.Status,
                SortOrder = x.SortOrder,
            }).ToList();
            var command = new AddVendorManyCommand(
                vendor,
                vendorAdress,
                listContact,
                listBank
                );

            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
       
    }
}
        