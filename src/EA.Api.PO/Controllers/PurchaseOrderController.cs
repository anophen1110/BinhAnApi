using Aspose.Words;
using Aspose.Words.Reporting;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.Domain.WMS.Interfaces;
using EA.NetDevPack.Mediator;
using EA.NetDevPack.Utilities;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System.ComponentModel.DataAnnotations;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrderController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly IPurchaseRequestDetailRepository _purchaseRequestDetailRepository;
        private readonly IPurchaseRequestMappingOrderRepository _purchaseRequestMappingOrderRepository;
        private readonly IProductItemListRepository _productItemListRepository;
        private readonly IAdvanceRequestDetailRepository _advanceRequestDetailRepository;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment;
        private readonly IPOContextProcedures _contextProcedures;
        public PurchaseOrderController(
            IMediatorHandler mediator,
            Microsoft.AspNetCore.Hosting.IHostingEnvironment environment,
            IPurchaseRequestDetailRepository purchaseRequestDetailRepository,
            IPurchaseRequestMappingOrderRepository purchaseRequestMappingOrderRepository,
            IProductItemListRepository productItemListRepository,
            IAdvanceRequestDetailRepository advanceRequestDetailRepository,
            IPOContextProcedures contextProcedures
            )
        {
            _mediator = mediator;
            _environment = environment;
            _purchaseRequestDetailRepository = purchaseRequestDetailRepository;
            _purchaseRequestMappingOrderRepository = purchaseRequestMappingOrderRepository;
            _productItemListRepository = productItemListRepository;
            _advanceRequestDetailRepository = advanceRequestDetailRepository;
            _contextProcedures = contextProcedures;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] POGetListBoxRq request)
        {
            try
            {
                if (request.TypeRequest == "Json")
                {
                    List<POGetListBoxRq> _query1 = new List<POGetListBoxRq>();
                    _query1.Add(request);
                    var _result1 = await _contextProcedures.spPurchaseOrderGetDataJson(
                        JsonConvert.SerializeObject(_query1)
                        );
                    var _return1 = _result1.ToList();

                    return Ok(_return1);
                }
                List<POGetListBoxRq> _query = new List<POGetListBoxRq>();
                _query.Add(request);
                var _result = await _contextProcedures.spPurchaseOrderGetData(
                    JsonConvert.SerializeObject(_query)
                    );
                var _return = _result.ToList();

                return Ok(_return);
            } catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] PurchaseOrderPagingRequest request)
        {
            var query = new PurchaseOrderPagingQuery(request.IsCombobox, request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            if (id.Contains(","))
            {
                PurchaseOrderQueryByListId items = new PurchaseOrderQueryByListId(id);
                var result = await _mediator.Send(items);
                return Ok(result);
            }
            else
            {
                var Id = new Guid(id);
                PurchaseOrderQueryById queryById = new PurchaseOrderQueryById(Id);
                var result = await _mediator.Send(queryById);
                return Ok(result);
            }
        }

        [HttpGet("get-item")]
        public async Task<IActionResult> GetItem([FromQuery] GetItemRequest request)
        {
            PurchaseOrderQueryByIdInOrder queryById = new PurchaseOrderQueryByIdInOrder(request.Id, request.CultureName);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }
        [HttpGet("get-related-by-id/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var queryById = new PurchaseOrderQueryRelatedById(id);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }
        [HttpPut("edit-range-invoice")]
        public async Task<IActionResult> PutERI([FromBody] EditPurchaseOrderRequest request)
        {
            var Id = (Guid)request.Id;
            PurchaseOrderDto dataPurchaseOrder = await _mediator.Send(new PurchaseOrderQueryById(Id));

            if (dataPurchaseOrder == null) return BadRequest(new ValidationResult("PurchaseOrder not exists"));

            var listInvoice = request.ListOrderInvoice?.Select((x, i) => new OrderInvoiceDto()
            {
                Id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                OrderId = Id,
                OrderCode = request.Code,
                Serial = x.Serial,
                FormNo = x.FormNo,
                Number = x.Number,
                Date = x.Date,
                Note = x.Note,
                Value = x.Value,
                DisplayOrder = i + 1
            }).ToList();

            var item = new PurchaseOrderEditRangeInvoiceCommand(
                Id,
                listInvoice
           );

            var result = await _mediator.SendCommand(item);

            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddPurchaseOrderRequest request)
        {
            try
            {
                var Code = request.Code;
                if (request.IsAuto == 1)
                {
                    Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, 1));
                }
                var Id = request.Id == null || request.Id == Guid.Empty ? Guid.NewGuid() : (Guid)request.Id;
                var detail = request.Details?.Select((x, i) =>
                {
                    var _id = Guid.NewGuid();
                    x.Id = _id;
                    x.PurchaseOrderId= Id;
                    x.PurchaseOrderCode = Code;
                    x.DisplayOrder = i + 1;
                    return x;
                }).ToList();
                var listDetail = ObjectMapper<EditPurchaseOrderDetailRequest, PurchaseProductDto>.MapToList<PurchaseProductDto>(detail);        

                var listExpectedDelivery = request.ListExpectedDelivery?.ToList();

                var listService = request.ListServiceAdd?.Select((x, i) => new PurchaseOrderServiceAddDto()
                {
                    Id = Guid.NewGuid(),
                    PurchaseOrderId = Id,
                    ServiceAddId = x.ServiceAddId,
                    ServiceAddName = x.ServiceAddName,
                    Price = x.Price,
                    Status = x.Status,
                    DisplayOrder = i
                }).ToList();

                var listInvoice = request.ListOrderInvoice?.Select((x, i) => new OrderInvoiceDto()
                {
                    Id = Guid.NewGuid(),
                    OrderId = Id,
                    OrderCode = Code,
                    Serial = x.Serial,
                    FormNo = x.FormNo,
                    Number = x.Number,
                    Date = x.Date,
                    Note = x.Note,
                    Value = x.Value,
                    DisplayOrder = i
                }).ToList();

                var listPaymentPlan = request.ListPaymentPlan?.Select((x, i) => new PaymentPlanDto()
                {
                    Id = Guid.NewGuid(),
                    PurchaseOrderId= Id,
                    Date= x.Date,
                    TypePayment = x.TypePayment,
                    Percent= x.Percent,
                    Amount= x.Amount,
                    Note= x.Note,
                    DisplayOrder = i
                }).ToList();

                var listPaid = request.ListOrderPaid?.Select((x, i) => new OrderPaidDto()
                {
                    Id = Guid.NewGuid(),
                    OrderId = Id,
                    OrderCode = Code,
                    Type = x.Type,
                    PaymentMethodId = x.PaymentMethodId,
                    Number = x.Number,
                    Date = x.Date,
                    Note = x.Note,
                    Value = x.Value,
                    DisplayOrder = i
                }).ToList();
                var listPurchaseCost = request.ListPurchaseCost?.Select((x, i) =>
                {
                    x.Id = Guid.NewGuid();
                    x.PurchaseOrderId = Id;
                    x.DisplayOrder = i;
                    return x;
                }).ToList();
                var listReceiptGood = request.ListReceiptGoods?.Select((x, i) =>
                {
                    x.Id = Guid.NewGuid();
                    x.PurchaseOrderId = Id;
                    x.DisplayOrder = i;
                    return x;
                }).ToList();

                //List<Guid> listPurchaseRequestId = listDetail?.Where(x => x.PurchaseRequestId != null && x.PurchaseRequestId != Guid.Empty).Select(x => (Guid)x.PurchaseRequestId).Distinct().ToList();
                //var listMapping = listDetail?.Where(x => x.PurchaseRequestId != null && x.PurchaseRequestId != Guid.Empty).ToList();
                //if (listPurchaseRequestId.Count > 0)
                //{
                //    var requestDetail = await _purchaseRequestDetailRepository.GetByParentId(listPurchaseRequestId);
                //    var mappings = await _purchaseRequestMappingOrderRepository.GetByPurchaseRequestId(listPurchaseRequestId);
                //    if (mappings.Count() > 0)
                //    {
                //        foreach (var (u, i) in listMapping.Select((u, i) => (u, i)))
                //        {
                //            var rds = requestDetail.Where(x => x.PurchaseRequestDetailId == u.PurchaseRequestDetailIdOrigin).ToList(); // list request detail
                //            var maps = mappings.Where(x => rds.Select(y => y.Id).Contains((Guid)x.PurchaseRequestDetailId) && x.PurchaseProductId != u.Id).ToList(); // list mapping

                //            var qtyRemain = rds.Sum(x => x.QuantityApproved) - maps.Sum(x => x.QuantityPurchase);
                //            if (qtyRemain == 0)
                //            {
                //                return Ok(new ValidationResult("Row/" + (i + 1) + "/:/" + "/All quantity request has been created"));
                //            }
                //            else if (qtyRemain < u.Quantity)
                //            {
                //                return Ok(new ValidationResult("Row/" + (i + 1) + "/:/" + "/quantity/must<=/" + qtyRemain));
                //            }
                //        }
                //    }
                //}

                var PurchaseOrderAddCommand = new PurchaseOrderAddCommand(
                    Id,
                    request.OrganizationId,
                    Code,
                    request.VendorId,
                    request.VendorCode,
                    request.VendorName,
                    request.VendorAddress,
                    request.VendorAddressId,
                    request.ContractId,
                    request.ContractCode,
                    request.PaymentDate,
                    request.FromContractStartDate,
                    request.FromContractEndDate,
                    request.PurchaseTypeId,
                    request.PurchaseType,
                    request.DiscountType,
                    request.DiscountPercent,
                    request.PurchaseDate,
                    request.Status,
                    request.PaymentTermId,
                    request.PaymentTermName,
                    request.PaymentTermContent,
                    request.TaxCategoryId,
                    request.Tax,
                    request.TaxRate,
                    request.CurrencyCode,
                    request.CurrencyName,
                    request.ExchangeRate,
                    request.Calculation,
                    request.PaymentStatus,
                    request.WarehouseId,
                    request.WarehouseCode,
                    request.WarehouseName,
                    request.ExpectedDate,
                    request.ShippingMethodId,
                    request.ShippingMethodName,
                    request.DeliveryMethodName,
                    request.DeliveryMethodId,
                    request.DeliveryAddress,
                    request.DeliveryCountry,
                    request.DeliveryProvince,
                    request.DeliveryDistrict,
                    request.DeliveryWard,
                    request.ReceiptStatus,
                    request.Note,
                    request.PaymentMethodId,
                    request.PaymentMethodName,
                    request.GroupEmployeeId,
                    request.GroupEmployeeCode,
                    request.GroupEmployeeName,
                    request.PurchaseEmployeeId,
                    request.PurchaseEmployeeCode,
                    request.PurchaseEmployeeName,
                    request.PriceListId,
                    request.PriceListName,
                    request.ApproveDate,
                    request.ApproveBy,
                    request.ApproveByName,
                    request.ApproveComment,
                    request.TotalAmount,
                    JsonConvert.SerializeObject(request.Files),
                    request.PurchaseTermsId,
                    request.PurchaseTermsName,
                    request.PurchaseTermsContent,
                    request.ContractMappingOrderDetail,
                    request.PurchaseContent,
                    request.WatcherId,
                    request.DeliveryCondition,
                    request.ObjectDeclareTaxName,
                    request.ObjectDeclareTax,
                    request.AddressShipping,
                    request.EmployeeContactId,
                    request.EmployeeContactCode,
                    request.EmployeeContactName,
                    request.InvoiceNumber,
                    request.HasInvoice,
                    request.ImportWarehouseForm,
                    request.DebtDay,
                    request.PurchaseForm,
                    request.TypeWorkflow,
                    request.InvoiceDate,
                    request.DeliveryDate,
                    request.IsTransferProcess,
                    request.HasWorkflow,
                    request.TextField1,
                    request.TextField2,
                    request.TextField3,
                    request.TextField4,
                    request.TextField5,
                    request.TextField6,
                    request.TextField7,
                    request.TextField8,
                    request.TextField9,
                    request.TextField10,
                    request.TextField11,
                    request.TextField12,
                    request.TextField13,
                    request.TextField14,
                    request.TextField15,
                    request.DecimalField1,
                    request.DecimalField2,
                    request.DecimalField3,
                    request.DecimalField4,
                    request.DecimalField5,
                    request.DecimalField6,
                    request.DecimalField7,
                    request.DecimalField8,
                    request.DecimalField9,
                    request.DecimalField10,
                    request.IntField1,
                    request.IntField2,
                    request.IntField3,
                    request.IntField4,
                    request.IntField5,
                    request.BoolField1,
                    request.BoolField2,
                    request.BoolField3,
                    request.BoolField4,
                    request.BoolField5,
                    request.DateField1,
                    request.DateField2,
                    request.DateField3,
                    request.DateField4,
                    request.DateField5,
                    request.CreatedDate,
                    listInvoice,
                    listPaid,
                    listDetail,
                    listService,
                    listExpectedDelivery,
                    listPaymentPlan,
                    listPurchaseCost,
                    listReceiptGood,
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
                var result = await _mediator.SendCommand(PurchaseOrderAddCommand);
                if (result.IsValid)
                {
                    var useCodeCommand = new UseCodeCommand(
                    request.ModuleCode,
                    Code
                    );
                    _mediator.SendCommand(useCodeCommand);
                }
                return Ok(result);


            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditPurchaseOrderRequest request)
        {
            var Id = (Guid)request.Id;
            var Code = request.Code;
            PurchaseOrderDto dataPurchaseOrder = await _mediator.Send(new PurchaseOrderQueryById(Id));

            if (dataPurchaseOrder == null) return BadRequest(new ValidationResult("PurchaseOrder not exists"));
            if (request.IsUploadFile != null && request.IsUploadFile == true)
            {
                var purchaseOrderUploadFileCommand = new PurchaseOrderUploadFileCommand(Id, JsonConvert.SerializeObject(request.Files));
                var rs = await _mediator.SendCommand(purchaseOrderUploadFileCommand);
                return Ok(rs);
            }
            var detail = request.Details?.Select((x, i) =>
            {
                x.Id = (Guid)(x.Id == null || x.Id == Guid.Empty ? Guid.NewGuid() : x.Id);
                x.PurchaseOrderId = Id;
                x.PurchaseOrderCode = Code;
                x.DisplayOrder = i + 1;

                return x;
            }).ToList();

            var listDetail = ObjectMapper<EditPurchaseOrderDetailRequest, PurchaseProductDto>
            .MapToList<PurchaseProductDto>(detail);

            //List<Guid> listPurchaseRequestId = listDetail?.Where(x => x.PurchaseRequestId != null && x.PurchaseRequestId != Guid.Empty).Select(x => (Guid)x.PurchaseRequestId).Distinct().ToList();
            //var listMapping = listDetail?.Where(x => x.PurchaseRequestId != null && x.PurchaseRequestId != Guid.Empty).ToList();
            //if (listPurchaseRequestId.Count > 0)
            //{
            //    var requestDetail = await _purchaseRequestDetailRepository.GetByParentId(listPurchaseRequestId);
            //    var mappings = await _purchaseRequestMappingOrderRepository.GetByPurchaseRequestId(listPurchaseRequestId);
            //    foreach (var (u, i) in listMapping.Select((u, i) => (u, i)))
            //    {
            //        var map = mappings?.Where(x => x.PurchaseProductId == u.Id).FirstOrDefault(); //request mapping order
            //        var rds = requestDetail?.Where(x => x.PurchaseRequestDetailId == map?.PurchaseRequestDetailIdOrigin).ToList(); // list request detail
            //        var maps = mappings?.Where(x => rds.Select(y => y.Id).Contains((Guid)x.PurchaseRequestDetailId) && x.PurchaseProductId != u.Id).ToList(); // list mapping

            //        var qtyRemain = rds?.Sum(x => x.QuantityApproved) - maps.Sum(x => x.QuantityPurchase) ?? 0;
            //        if (qtyRemain == 0)
            //        {
            //            return Ok(new ValidationResult("Row/" + i + "/All quantity request has been created"));
            //        }
            //        else if (qtyRemain < u.Quantity)
            //        {
            //            return Ok(new ValidationResult("Row/" + i + "/quantity/must<=/" + qtyRemain));
            //        }
            //    }
            //}
            var listExpectedDelivery = request.ListExpectedDelivery.ToList();
            var listServiceAdd = request.ListServiceAdd?.Select(x => new PurchaseOrderServiceAddDto()
            {
                Id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                PurchaseOrderId = Id,
                ServiceAddId = x.ServiceAddId,
                ServiceAddName = x.ServiceAddName,
                Price = x.Price,
                Status = x.Status,
                DisplayOrder = x.DisplayOrder
            }).ToList();

            var listInvoice = request.ListOrderInvoice?.Select((x, i) => new OrderInvoiceDto()
            {
                Id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                OrderId = Id,
                OrderCode = request.Code,
                Serial = x.Serial,
                FormNo = x.FormNo,
                Number = x.Number,
                Date = x.Date,
                Note = x.Note,
                Value = x.Value,
                DisplayOrder = i + 1
            }).ToList();

            var listPaymentPlan = request.ListPaymentPlan?.Select((x, i) => new PaymentPlanDto()
            {
                Id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                PurchaseOrderId= Id,
                Date= x.Date,
                TypePayment = x.TypePayment,
                Percent= x.Percent,
                Amount= x.Amount,
                Note= x.Note,
                DisplayOrder = i + 1
            }).ToList();

            var listPaid = request.ListOrderPaid?.Select((x, i) => new OrderPaidDto()
            {
                Id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                OrderId = Id,
                OrderCode = request.Code,
                Type = x.Type,
                PaymentMethodId = x.PaymentMethodId,
                Number = x.Number,
                Date = x.Date,
                Note = x.Note,
                Value = x.Value,
                DisplayOrder = i + 1
            }).ToList();

            var listPurchaseCost = request.ListPurchaseCost?.Select((x, i) =>
            {
                x.Id = (Guid)(x.Id == null || x.Id == Guid.Empty ? Guid.NewGuid() : x.Id);
                x.PurchaseOrderId = Id;
                x.DisplayOrder = i;
                return x;
            }).ToList();
            var listReceiptGood = request.ListReceiptGoods?.Select((x, i) =>
            {
                x.Id = (Guid)(x.Id == null || x.Id == Guid.Empty ? Guid.NewGuid() : x.Id);
                x.PurchaseOrderId = Id;
                x.DisplayOrder = i;
                return x;
            }).ToList();

            var PurchaseOrderEditCommand = new PurchaseOrderEditCommand(
                Id,
                request.OrganizationId,
                request.Code,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.VendorAddress,
                request.VendorAddressId,
                request.ContractId,
                request.ContractCode,
                request.PaymentDate,
                request.FromContractStartDate,
                request.FromContractEndDate,
                request.PurchaseTypeId,
                request.PurchaseType,
                request.DiscountType,
                request.DiscountPercent,
                request.PurchaseDate,
                request.Status,
                request.PaymentTermId,
                request.PaymentTermName,
                request.PaymentTermContent,
                request.TaxCategoryId,
                request.Tax,
                request.TaxRate,
                request.CurrencyCode,
                request.CurrencyName,
                request.ExchangeRate,
                request.Calculation,
                request.PaymentStatus,
                request.WarehouseId,
                request.WarehouseCode,
                request.WarehouseName,
                request.ExpectedDate,
                request.ShippingMethodId,
                request.ShippingMethodName,
                request.DeliveryMethodName,
                request.DeliveryMethodId,
                request.DeliveryAddress,
                request.DeliveryCountry,
                request.DeliveryProvince,
                request.DeliveryDistrict,
                request.DeliveryWard,
                request.ReceiptStatus,
                request.Note,
                request.PaymentMethodId,
                request.PaymentMethodName,
                request.GroupEmployeeId,
                request.GroupEmployeeCode,
                request.GroupEmployeeName,
                request.PurchaseEmployeeId,
                request.PurchaseEmployeeCode,
                request.PurchaseEmployeeName,
                request.PriceListId,
                request.PriceListName,
                request.ApproveDate,
                request.ApproveBy,
                request.ApproveByName,
                request.ApproveComment,
                request.TotalAmount,
                JsonConvert.SerializeObject(request.Files),
                request.PurchaseTermsId,
                request.PurchaseTermsName,
                request.PurchaseTermsContent,
                request.ContractMappingOrderDetail,
                request.PurchaseContent,
                request.WatcherId,
                request.DeliveryCondition,
                request.ObjectDeclareTaxName,
                request.ObjectDeclareTax,
                request.AddressShipping,
                request.EmployeeContactId,
                request.EmployeeContactCode,
                request.EmployeeContactName,
                request.InvoiceNumber,
                request.HasInvoice,
                request.ImportWarehouseForm,
                request.DebtDay,
                request.PurchaseForm,
                request.TypeWorkflow,
                request.InvoiceDate,
                request.DeliveryDate,
                request.IsTransferProcess,
                request.TextField1,
                request.TextField2,
                request.TextField3,
                request.TextField4,
                request.TextField5,
                request.TextField6,
                request.TextField7,
                request.TextField8,
                request.TextField9,
                request.TextField10,
                request.TextField11,
                request.TextField12,
                request.TextField13,
                request.TextField14,
                request.TextField15,
                request.DecimalField1,
                request.DecimalField2,
                request.DecimalField3,
                request.DecimalField4,
                request.DecimalField5,
                request.DecimalField6,
                request.DecimalField7,
                request.DecimalField8,
                request.DecimalField9,
                request.DecimalField10,
                request.IntField1,
                request.IntField2,
                request.IntField3,
                request.IntField4,
                request.IntField5,
                request.BoolField1,
                request.BoolField2,
                request.BoolField3,
                request.BoolField4,
                request.BoolField5,
                request.DateField1,
                request.DateField2,
                request.DateField3,
                request.DateField4,
                request.DateField5,
                request.UpdatedDate,
                listInvoice,
                listPaid,
                listDetail,
                listServiceAdd,
                listExpectedDelivery,
                listPaymentPlan,
                listPurchaseCost,
                listReceiptGood,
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

            var result = await _mediator.SendCommand(PurchaseOrderEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.SendCommand(new PurchaseOrderDeleteCommand(id));
            return Ok(result);
        }

        [HttpPut("approval")]
        public async Task<IActionResult> Put([FromBody] ProcessPurchaseOrderRequest request)
        {
            PurchaseOrderDto item = await _mediator.Send(new PurchaseOrderQueryPrint(request.Id));
            if (item == null) return BadRequest(new ValidationResult("PurchaseOrder not exists"));
            var cmd = new POApproveCommand(
                request.Id,
                request.Status,
                request.ApproveComment
           );

            var result = await _mediator.SendCommand(cmd);
            return Ok(result);
        }

        [HttpPut("cancel")]
        public async Task<IActionResult> Put([FromBody] UpdatePOCancelRequest request)
        {
            try
            {
                PurchaseOrderDto item = await _mediator.Send(new PurchaseOrderQueryPrint(request.Id));
                if (item == null) return BadRequest(new ValidationResult("PurchaseOrder not exists"));
                //Kiểm tra đơn mua đã lên yckt đề nghị thanh toán tạm ứng chưa?
                var yckt = await _productItemListRepository.GetByParentId((Guid)request.Id);
                if (yckt.Count() > 0)
                {
                    return Ok(new ValidationResult("Đơn mua hàng đã yêu cầu kiểm tra bạn không được sửa/hủy."));
                }
                var advanceRequest = await _advanceRequestDetailRepository.GetByOrderId((Guid)request.Id);
                if (advanceRequest.Count() > 0&& item.IsStatusCancel==1)
                {
                    return Ok(new ValidationResult("Đơn mua hàng đã đề nghị tạm ứng, thanh toán, chi phí mua hàng bạn không được sửa/hủy."));
                }
                var cmd = new POCancelCommand(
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

        [HttpPut("update-receipt-status")]
        public async Task<IActionResult> Put([FromBody] UpdateReceiptStatusRequest request)
        {
            PurchaseOrderDto item = await _mediator.Send(new PurchaseOrderQueryPrint(request.Id));
            if (item == null) return BadRequest(new ValidationResult("PurchaseOrder not exists"));
            var cmd = new ReceiptStatusCommand(
                request.Id,
                request.ReceiptStatus
           );

            var result = await _mediator.SendCommand(cmd);
            return Ok(result);
        }

        [HttpGet("print/{id}")]
        public async Task<IActionResult> Print(Guid id)
        {
            try
            {
                ApplyLicense();
                var path = _environment.ContentRootPath;
                var item = await _mediator.Send(new PurchaseOrderQueryPrint(id));
                item.TotalAmountText = item.TotalAmount != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)item.TotalAmount, 2), item.CurrencyCode ?? "") : "";
                item.ExportDay = Convert.ToDateTime(DateTime.Now).ToString("dd");
                item.ExportMonth = Convert.ToDateTime(DateTime.Now).ToString("MM");
                item.ExportYear = Convert.ToDateTime(DateTime.Now).ToString("yyyy");

                var doc = new Aspose.Words.Document(path + "/Template/DMH.docx");
                DocumentBuilder builder = new DocumentBuilder(doc);

                ReportingEngine engine = new ReportingEngine();
                engine.BuildReport(doc, item, "data");
                engine.BuildReport(doc, item.PurchaseTermsContent ?? "", "PurchaseTermsContent");
                MemoryStream stream = new MemoryStream();
                doc.Save(stream, SaveFormat.Pdf);
                return File(stream.GetBuffer(), "application/pdf", "DMH" + item.Code + ".pdf");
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
                var rp = await _mediator.Send(new PurchaseOrderQueryPrint(id));
                rp.TotalAmountText = rp.TotalAmount != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)rp.TotalAmount, 2), rp.CurrencyCode ?? "") : "";
                string path = _environment.ContentRootPath;
                string file = path + "/Template/DMH.xlsx";
                string newfile = path + "/Print/" + rp.Code + ".xlsx";

                string[] deleteFiles = Directory.GetFiles(path + "/Print/");
                foreach (string deleteFile in deleteFiles)
                {
                    System.IO.File.Delete(deleteFile);
                }
                System.IO.File.Copy(file, newfile);

                string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

                string CellTextTemplate = "Table, Merge";

                Utilities.Utilities_RenderBodyExcel_1_Table<PurchaseProductDto, PurchaseOrderDto>.RenderBodyExcel_1_Table(rp.Details.ToList(), rp, newfile, file, CellTextTemplate);
                var filepath = Path.Combine(path, "Print", newfile);
                return File(System.IO.File.ReadAllBytes(filepath), "application/xlsx", System.IO.Path.GetFileName(filepath));
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [HttpGet("get-quantity-purchased")]
        public async Task<IActionResult> Get([FromQuery] PurchaseProductRequest request)
        {
            var result = await _mediator.Send(new PurchaseOrderQueryQuantityPurchased(request.ToBaseQuery()));
            return Ok(result);
        }

    }
}
