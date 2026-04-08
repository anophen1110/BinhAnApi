using Aspose.Words;
using Aspose.Words.Reporting;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using EA.NetDevPack.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System.ComponentModel.DataAnnotations;
using EA.Domain.PO.MasterModels;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public partial class PurchaseRequestController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment;
        private readonly IPurchaseTypeRepository _purchaseTypeRepository;
        private readonly IPushNotificationRepository _pushNotificationRepository;
        public PurchaseRequestController(
            IMediatorHandler mediator,
            IContextUser context,
            Microsoft.AspNetCore.Hosting.IHostingEnvironment environment,
            IPurchaseRequestRepository purchaseRequestRepository,
            IPurchaseProductRepository purchaseProductRepository,
            IPurchaseTypeRepository purchaseTypeRepository,
            IPushNotificationRepository pushNotificationRepository
        )
        {
            _mediator = mediator;
            _context = context;
            _environment = environment;
            _purchaseRequestRepository = purchaseRequestRepository;
            _purchaseProductRepository = purchaseProductRepository;
            _purchaseTypeRepository = purchaseTypeRepository;
            _pushNotificationRepository = pushNotificationRepository;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] ComboBoxRequest request)
        {
            var result = await _mediator.Send(new PurchaseRequestQueryComboBox(request.Status));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] PurchaseRequestFilterQuery request)
        {
            var query = new PurchaseRequestPagingQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize, request.IsPurchaseDone, request.FullControl);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var PurchaseRequestId = new Guid(id);
            PurchaseRequestQueryById queryById = new PurchaseRequestQueryById(PurchaseRequestId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("duplicate")]
        public async Task<IActionResult> Duplicate([FromBody] DuplicatePurchaseRequest request)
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
            var item = new PurchaseRequestDuplicateCommand(
                Guid.NewGuid(),
                request.PurchaseRequestId,
                Code
                );
            var result = await _mediator.SendCommand(item);

            if (result.IsValid == false && request.IsAuto == 1 && result.Errors[0].ToString() == "Code already exists")
            {
                int loopTime = 5;
                for (int i = 0; i < loopTime; i++)
                {
                    item.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    var res = await _mediator.SendCommand(item);
                    if (res.IsValid == true)
                    {
                        return Ok(new { errors = res.Errors, isValid = res.IsValid, ruleSetsExecuted = res.RuleSetsExecuted, returnCode = Code });
                    }
                }
            }
            return Ok(new { errors = result.Errors, isValid = result.IsValid, ruleSetsExecuted = result.RuleSetsExecuted, returnCode = Code });
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddPurchaseRequestRequest request)
        {
            var purchaseRequestId = Guid.NewGuid();
            var create = _context.GetUserId();
            var createName = _context.UserClaims.FullName;
            var createdDate = DateTime.Now;
            int UsedStatus = 1;
            var Code = request.Code;
            if ((bool)request.IsAuto)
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
            var details = ObjectMapper<AddPurchaseRequestDetailRequest, PurchaseRequestDetailDto>.MapToList<PurchaseRequestDetailDto>(request.ListDetail?.Select(x =>
            {
                var _id = Guid.NewGuid();
                x.Id = _id;
                x.PurchaseRequestDetailId= _id;
                x.PurchaseRequestId = purchaseRequestId;
                x.CreatedDate = createdDate;
                x.CreatedBy = create;
                x.CreatedByName = createName;
                return x;
            }).ToList()
            );
            var sumQtyRequest = request.ListDetail.Sum(x => x.Quantity);
            var sumQtyApproved = request.ListDetail.Sum(x => x.QuantityApproved);

            var PurchaseRequestAddCommand = new PurchaseRequestAddCommand(
              purchaseRequestId,
              Code,
              request.OrganizationId,
              request.SourceType,
              request.RequestBy,
              request.RequestByName,
              request.RequestByEmail,
              request.EmployeeId,
              request.EmployeeCode,
              request.EmployeeName,
              request.RequestDate,
              request.CurrencyCode,
              request.CurrencyName,
              request.ExchangeRate,
              request.Calculation,
              request.Proposal,
              request.Note,
              request.PurchaseTypeId,
              request.PurchaseType,
              request.PurchaseContentId,
              request.PurchaseContent,
              request.ObjectDeclareTax,
              request.DepartmentUseId,
              request.DepartmentUseCode,
              request.DepartmentUseName,
              request.DepartmentId,
              request.DepartmentCode,
              request.DepartmentName,
              request.SoStatus,
              request.Socode,
              request.Status,
              sumQtyRequest,
              sumQtyApproved,
              _context.GetUserId(),
              DateTime.Now,
              createName,
              JsonConvert.SerializeObject(request.Files),
              request.TypeWorkflow,
              request.IsTransferProcess,
              request.HasWorkflow,
              request.RequestByPhone,
              request.Project,
              request.DepartmentPurchaseConfirm,
              details,
              request.DataOption1,
            request.DataOption2,
            request.DataOption3,
            request.DataOption4,
            request.DataOption5,
            request.DataOption6,
            request.DataOption7,
            request.DataOption8,
            request.DataOption9,
            request.DataOption10,
            request.DataOption11,
            request.DataOption12,
            request.DataOption13,
            request.DataOption14,
            request.DataOption15,
            request.DataOption16,
            request.DataOption17,
            request.DataOption18,
            request.DataOption19,
            request.DataOption20,
            request.DataOption21,
            request.DataOption22,
            request.DataOption23,
            request.DataOption24,
            request.DataOption25,
            request.DataOption26,
            request.DataOption27,
            request.DataOption28,
            request.DataOption29,
            request.DataOption30,
            request.DataOption31,
            request.DataOption32,
            request.DataOption33,
            request.DataOption34,
            request.DataOption35,
            request.DataOption36,
            request.DataOption37,
            request.DataOption38,
            request.DataOption39,
            request.DataOption40,
            request.DataOption41,
            request.DataOption42,
            request.DataOption43,
            request.DataOption44,
            request.DataOption45,
            request.DataOption46,
            request.DataOption47,
            request.DataOption48,
            request.DataOption49,
            request.DataOption50,
            request.DataOption51,
            request.DataOption52,
            request.DataOption53,
            request.DataOption54,
            request.DataOption55,
            request.DataOption56,
            request.DataOption57,
            request.DataOption58,
            request.DataOption59,
            request.DataOption60,
            request.DataOption61,
            request.DataOption62,
            request.DataOption63,
            request.DataOption64,
            request.DataOption65,
            request.DataOption66,
            request.DataOption67,
            request.DataOption68,
            request.DataOption69,
            request.DataOption70,
            request.DataOption71,
            request.DataOption72,
            request.DataOption73,
            request.DataOption74,
            request.DataOption75,
            request.DataOption76,
            request.DataOption77,
            request.DataOption78,
            request.DataOption79,
            request.DataOption80,
            request.DataOption81,
            request.DataOption82,
            request.DataOption83,
            request.DataOption84,
            request.DataOption85,
            request.DataOption86,
            request.DataOption87,
            request.DataOption88,
            request.DataOption89,
            request.DataOption90,
            request.DataOption91,
            request.DataOption92,
            request.DataOption93,
            request.DataOption94,
            request.DataOption95,
            request.DataOption96,
            request.DataOption97,
            request.DataOption98,
            request.DataOption99,
            request.DataOption100
          );
            var result = await _mediator.SendCommand(PurchaseRequestAddCommand);
            if (result.IsValid == false && request.IsAuto == true && result.Errors[0].ToString() == "requestNumber AlreadyExists")
            {
                int loopTime = 5;
                for (int i = 0; i < loopTime; i++)
                {
                    PurchaseRequestAddCommand.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    var res = await _mediator.SendCommand(PurchaseRequestAddCommand);
                    if (res.IsValid == true)
                    {
                        return Ok(new { errors = res.Errors, isValid = res.IsValid, ruleSetsExecuted = res.RuleSetsExecuted, returnCode = Code, returnId = purchaseRequestId });
                    }
                }
            }
            return Ok(new { errors = result.Errors, isValid = result.IsValid, ruleSetsExecuted = result.RuleSetsExecuted, returnCode = Code, returnId = purchaseRequestId });
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditPurchaseRequestRequest request)
        {
            var dataPurchaseRequest = await _purchaseRequestRepository.GetById(request.Id);
            var create = _context.GetUserId();
            var createdDate = DateTime.Now;
            var createName = _context.UserClaims.FullName;
            if (dataPurchaseRequest == null) return BadRequest(new ValidationResult("PurchaseRequest not exists"));
            if (request.IsUploadFile != null && request.IsUploadFile == true)
            {
                var purchaseRequestUploadFileCommand = new PurchaseRequestUploadFileCommand(request.Id, JsonConvert.SerializeObject(request.Files));
                var rs = await _mediator.SendCommand(purchaseRequestUploadFileCommand);
                return Ok(rs);
            }
            var details = ObjectMapper<EditPurchaseRequestDetailRequest, PurchaseRequestDetailDto>.MapToList<PurchaseRequestDetailDto>(request.ListDetail?.Select(x =>
                {
                    var _id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id);
                    x.Id = _id;
                    x.PurchaseRequestDetailId= _id;
                    x.PurchaseRequestId = request.Id;
                    x.CreatedDate = createdDate;
                    x.CreatedBy = create;
                    x.CreatedByName = createName;
                    return x;
                }).ToList()
            );

            var sumQtyRequest = request.ListDetail.Sum(x => x.Quantity);
            var sumQtyApproved = request.ListDetail.Sum(x => x.QuantityApproved);

            var PurchaseRequestEditCommand = new PurchaseRequestEditCommand(
               request.Id,
               request.Code,
               request.OrganizationId,
               request.SourceType,
               request.RequestBy,
               request.RequestByName,
               request.RequestByEmail,
               request.EmployeeId,
               request.EmployeeCode,
               request.EmployeeName,
               request.RequestDate,
               request.CurrencyCode,
               request.CurrencyName,
               request.ExchangeRate,
               request.Calculation,
               request.Proposal,
               request.Note,
               request.PurchaseTypeId,
               request.PurchaseType,
               request.PurchaseContentId,
               request.PurchaseContent,
               request.ObjectDeclareTax,
               request.DepartmentUseId,
               request.DepartmentUseCode,
               request.DepartmentUseName,
               request.DepartmentId,
               request.DepartmentCode,
               request.DepartmentName,
               request.Socode,
               request.Status,
               sumQtyRequest,
               sumQtyApproved,
               dataPurchaseRequest.CreatedBy,
               dataPurchaseRequest.CreatedDate,
               _context.GetUserId(),
               DateTime.Now,
               createName,
               JsonConvert.SerializeObject(request.Files),
               request.TypeWorkflow,
               request.IsTransferProcess,
               request.HasWorkflow,
              request.RequestByPhone,
              request.Project,
              request.DepartmentPurchaseConfirm,
               details,
               request.DataOption1,
                request.DataOption2,
                request.DataOption3,
                request.DataOption4,
                request.DataOption5,
                request.DataOption6,
                request.DataOption7,
                request.DataOption8,
                request.DataOption9,
                request.DataOption10,
                request.DataOption11,
                request.DataOption12,
                request.DataOption13,
                request.DataOption14,
                request.DataOption15,
                request.DataOption16,
                request.DataOption17,
                request.DataOption18,
                request.DataOption19,
                request.DataOption20,
                request.DataOption21,
                request.DataOption22,
                request.DataOption23,
                request.DataOption24,
                request.DataOption25,
                request.DataOption26,
                request.DataOption27,
                request.DataOption28,
                request.DataOption29,
                request.DataOption30,
                request.DataOption31,
                request.DataOption32,
                request.DataOption33,
                request.DataOption34,
                request.DataOption35,
                request.DataOption36,
                request.DataOption37,
                request.DataOption38,
                request.DataOption39,
                request.DataOption40,
                request.DataOption41,
                request.DataOption42,
                request.DataOption43,
                request.DataOption44,
                request.DataOption45,
                request.DataOption46,
                request.DataOption47,
                request.DataOption48,
                request.DataOption49,
                request.DataOption50,
                request.DataOption51,
                request.DataOption52,
                request.DataOption53,
                request.DataOption54,
                request.DataOption55,
                request.DataOption56,
                request.DataOption57,
                request.DataOption58,
                request.DataOption59,
                request.DataOption60,
                request.DataOption61,
                request.DataOption62,
                request.DataOption63,
                request.DataOption64,
                request.DataOption65,
                request.DataOption66,
                request.DataOption67,
                request.DataOption68,
                request.DataOption69,
                request.DataOption70,
                request.DataOption71,
                request.DataOption72,
                request.DataOption73,
                request.DataOption74,
                request.DataOption75,
                request.DataOption76,
                request.DataOption77,
                request.DataOption78,
                request.DataOption79,
                request.DataOption80,
                request.DataOption81,
                request.DataOption82,
                request.DataOption83,
                request.DataOption84,
                request.DataOption85,
                request.DataOption86,
                request.DataOption87,
                request.DataOption88,
                request.DataOption89,
                request.DataOption90,
                request.DataOption91,
                request.DataOption92,
                request.DataOption93,
                request.DataOption94,
                request.DataOption95,
                request.DataOption96,
                request.DataOption97,
                request.DataOption98,
                request.DataOption99,
                request.DataOption100
           );

            var result = await _mediator.SendCommand(PurchaseRequestEditCommand);

            return Ok(result);
        }
        [HttpPut("process")]
        public async Task<IActionResult> Put([FromBody] ProcessPurchaseRequestRequest request)
        {
            var _id = new Guid(request.Id);
            var dataPurchaseRequest = await _purchaseRequestRepository.GetById(_id);

            if (dataPurchaseRequest == null) return BadRequest(new ValidationResult("PurchaseRequest not exists"));
            var PurchaseRequestEditCommand = new PurchaseRequestProcessCommand(
                _id,
                request.Type,
                request.ActionDate,
                request.ActionBy,
                request.ActionByName,
                request.ActionComment,
                request.ActionReason,
                request.ActionType,
                request.ActionStatus,
                0
           );

            var result = await _mediator.SendCommand(PurchaseRequestEditCommand);
            return Ok(result);
        }
        [HttpPut("cancel")]
        public async Task<IActionResult> Put([FromBody] UpdatePPCancelRequest request)
        {
            try
            {
                PurchaseRequestDto item = await _mediator.Send(new PurchaseRequestQueryById(request.Id));
                if (item == null) return BadRequest(new ValidationResult("PurchaseRequest not exists"));
                //Kiểm tra đề nghị đã lên đơn mua chưa?
                var purchaseDetail = await _purchaseProductRepository.GetByPurchaseRequestId((Guid)request.Id);
                if (purchaseDetail.Count() > 0&& item.IsStatusCancel == 1)
                {
                    return Ok(new ValidationResult("Đề nghị đã lên đơn hàng bạn không được yêu cầu sửa hủy."));
                }
                var cmd = new PPCancelCommand(
                    request.Id,
                    request.StatusCancel,
                    request.IsStatusCancel,
                    request.Reason,
                    request.ContentCancel,
                    request.CommentCancel,
                    request.UserIdCancel,
                    request.UserNameCancel,
                    request.DepartmentIdCancel,
                    request.DepartmentNameCancel
               );

                var result = await _mediator.SendCommand(cmd);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }
        [HttpPut("approval")]
        public async Task<IActionResult> Put([FromBody] ApprovalPurchaseRequestRequest request)
        {
            if (request.TypeApproval == "OnCompleted")
            {
                var notifi = new PushNotification()
                {
                    Heading = "Yêu cầu mua hàng",
                    Content = _context.UserClaims.FullName + " yêu cầu mua hàng cho đề nghị mua [" + request.Code +"]!",
                    Subtitle = "",
                    ItemId = Guid.Parse(request.Id),
                    FuctionCode = "PurchaseRequest",
                    Product = "PO",
                    ListAccountId = request.Employee.ToList(),
                    Tenant = _context.Tenant
                };

                var rs = await _pushNotificationRepository.Send(notifi);
                return Ok(rs);
            }
            var _id = new Guid(request.Id);
            PurchaseRequestDto dataPurchaseRequest = await _mediator.Send(new PurchaseRequestQueryById(_id));
            var create = _context.GetUserId();
            var createdDate = DateTime.Now;
            var createName = _context.UserClaims.FullName;
            if (dataPurchaseRequest == null) return BadRequest(new ValidationResult("PurchaseRequest not exists"));
            var listDetail = request.ListDetail?.Select(x => new PurchaseRequestDetailDto()
            {
                Id = (Guid)(x.Id),
                PurchaseRequestId = _id,
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                ProductImage = x.ProductImage,
                ProductCodeNcc= x.ProductCodeNcc,
                ProductNameNcc= x.ProductNameNcc,
                Origin = x.Origin,
                SubUnitCode = x.SubUnitCode,
                SubUnitName= x.SubUnitName,
                SubQuantity = x.SubQuantity,
                ExchangeRate= x.ExchangeRate,
                Calculation = x.Calculation,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                UnitRate = x.UnitRate,
                Quantity = x.Quantity,
                QuantityApproved = x.QuantityApproved,
                UnitPrice = x.UnitPrice,
                ServiceFee = x.ServiceFee,
                CurrencyCode = x.CurrencyCode,
                DeliveryDate = x.DeliveryDate,
                PriorityLevel = x.PriorityLevel,
                Socode = x.Socode,
                Note = x.Note,
                Description = x.Description,
                VendorId = x.VendorId,
                VendorCode = x.VendorCode,
                VendorName = x.VendorName,
                WarehouseCode= x.WarehouseCode,
                WarehouseId= x.WarehouseId,
                WarehouseName= x.WarehouseName,
                DisplayOrder = x.DisplayOrder,
                QuantityPurchase = x.QuantityPurchase,
                QuantityPurchased = x.QuantityPurchased,
                StatusPurchase = x.StatusPurchase,
                Status = x.Status,
                CreatedDate = createdDate,
                CreatedBy = create,
                CreatedByName = createName
            }).ToList();
            var PurchaseRequestEditCommand = new PurchaseRequestApprovalCommand(
                _id,
             createdDate,
              create,
              createName,
             listDetail
           );

            var result = await _mediator.SendCommand(PurchaseRequestEditCommand);
            return Ok(result);
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var _id = new Guid(id);
            if (await _purchaseRequestRepository.GetById(_id) == null) return BadRequest(new ValidationResult("PurchaseRequest not exists"));

            var result = await _mediator.SendCommand(new PurchaseRequestDeleteCommand(_id));
            return Ok(result);
        }

        [HttpGet("print/{id}")]
        public async Task<IActionResult> Print(Guid id)
        {
            try
            {
                ApplyLicense();
                var path = _environment.ContentRootPath;
                var item = await _mediator.Send(new PurchaseRequestQueryById(id));
                item.ExportDay = Convert.ToDateTime(DateTime.Now).ToString("dd");
                item.ExportMonth = Convert.ToDateTime(DateTime.Now).ToString("MM");
                item.ExportYear = Convert.ToDateTime(DateTime.Now).ToString("yyyy");
                var doc = new Document(path + "/Template/DNMH.docx");
                ReportingEngine engine = new ReportingEngine();
                engine.BuildReport(doc, item, "data");
                MemoryStream stream = new MemoryStream();
                doc.Save(stream, SaveFormat.Pdf);
                return File(stream.GetBuffer(), "application/pdf", "DNMH" + item.Code + ".pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        private void ApplyLicense()
        {
            string licenseFile = _environment.ContentRootPath + "/Data/Aspose.lic";
            if (System.IO.File.Exists(licenseFile))
            {
                License license = new License();
                license.SetLicense(licenseFile);
            }
        }
        [HttpGet("export-excel/{id}")]
        public async Task<IActionResult> ExportCTNK(Guid id)
        {
            try
            {
                var rp = await _mediator.Send(new PurchaseRequestQueryById(id));
                string path = _environment.ContentRootPath;
                string file = path + "/Template/DNMH.xlsx";
                string newfile = path + "/Print/" + rp.Code + ".xlsx";

                string[] deleteFiles = Directory.GetFiles(path + "/Print/");
                foreach (string deleteFile in deleteFiles)
                {
                    System.IO.File.Delete(deleteFile);
                }
                System.IO.File.Copy(file, newfile);

                string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

                string CellTextTemplate = "Table";

                Utilities.Utilities_RenderBodyExcel_1_Table<PurchaseRequestDetailDto, PurchaseRequestDto>.RenderBodyExcel_1_Table(rp.PurchaseRequestDetail.ToList(), rp, newfile, file, CellTextTemplate);
                var filepath = Path.Combine(path, "Print", newfile);
                return File(System.IO.File.ReadAllBytes(filepath), "application/xlsx", System.IO.Path.GetFileName(filepath));
            }
            catch (Exception ex)
            {
                return BadRequest(new ValidationResult(ex.Message));
            }
        }

        [HttpPost("validate-excel")]
        public async Task<IActionResult> ValidateExcel([FromForm] ValidateExcelPurchaseRequest request)
        {

            List<ExcelValidateField> listField = new List<ExcelValidateField>();

            var stringProps = request
               .GetType()
               .GetProperties()
               .Where(p => p.Name != "HeaderRow" && (Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType) == typeof(int));
            foreach (var item in stringProps)
            {
                listField.Add(new ExcelValidateField() { Field = item.Name, IndexColumn = (int?)item.GetValue(request) });
            };
            var data = new ValidateExcelPurchaseRequestQuery(request.File,
                                                        request.SheetId,
                                                        request.HeaderRow,
                                                        listField);

            var result = await _mediator.Send(data);
            return Ok(result);
        }
    }
}
