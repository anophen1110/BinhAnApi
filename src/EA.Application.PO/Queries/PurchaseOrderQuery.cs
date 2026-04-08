using DocumentFormat.OpenXml.VariantTypes;
using EA.Application.PO.DTOs;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using Humanizer;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Net;
using System.Runtime.Versioning;
using System.Security.Cryptography.Xml;

namespace EA.Application.PO.Queries
{

    public class PurchaseOrderQueryAll : IQuery<IEnumerable<PurchaseOrderDto>>
    {
        public PurchaseOrderQueryAll()
        {
        }
    }

    public class PurchaseOrderQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public PurchaseOrderQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class PurchaseOrderQueryCheckCode : IQuery<bool>
    {
        public PurchaseOrderQueryCheckCode(string code)
        {
            Code = code;
        }
        public string Code { get; set; }
    }
    public class PurchaseOrderQueryById : IQuery<PurchaseOrderDto>
    {
        public PurchaseOrderQueryById(Guid Id)
        {
            PurchaseOrderId = Id;
        }
        public Guid PurchaseOrderId { get; set; }
    }
    public class PurchaseOrderQueryByListId : IQuery<List<PurchaseOrderDto>>
    {
        public PurchaseOrderQueryByListId(string listId)
        {
            ListPurchaseOrderId = listId;
        }
        public string ListPurchaseOrderId { get; set; }
    }
    public class PurchaseOrderQueryByIdInOrder : IQuery<PurchaseOrderDto>
    {
        public PurchaseOrderQueryByIdInOrder(Guid Id, string? cultureName = null)
        {
            PurchaseOrderId = Id;
            CultureName = cultureName;
        }

        public string? CultureName { get; set; }
        public Guid PurchaseOrderId { get; set; }
    }
    public class PurchaseOrderQueryPrint : IQuery<PurchaseOrderDto>
    {
        public PurchaseOrderQueryPrint(Guid Id)
        {
            PurchaseOrderId = Id;
        }
        public Guid PurchaseOrderId { get; set; }
    }
    public class PurchaseOrderQueryRelatedById : IQuery<List<Relate>>
    {
        public PurchaseOrderQueryRelatedById(Guid Id)
        {
            PurchaseOrderId = Id;
        }
        public Guid PurchaseOrderId { get; set; }
    }

    public class PurchaseOrderPagingQuery : FopQuery, IQuery<PagedResult<List<PurchaseOrderDto>>>
    {
        public PurchaseOrderPagingQuery(string filter, string order, int pageNumber, int pageSize)
        {
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }

        public PurchaseOrderPagingQuery(Boolean? isCombobox, string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            IsCombobox = isCombobox;
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }

        public string? Keyword { get; set; }
        public Boolean? IsCombobox { get; set; }
    }

    public class PurchaseOrderQueryQuantityPurchased : IQuery<IEnumerable<QuantityPuchasedDto>>
    {
        public PurchaseOrderQueryQuantityPurchased(PurchaseProductParams queryParams)
        {
            QueryParams = queryParams;
        }
        public PurchaseProductParams QueryParams { get; set; }
    }
    public class PurchaseOrderQueryHandler : IQueryHandler<PurchaseOrderQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<PurchaseOrderQueryAll, IEnumerable<PurchaseOrderDto>>,
                                             IQueryHandler<PurchaseOrderQueryCheckCode, bool>,
                                             IQueryHandler<PurchaseOrderQueryById, PurchaseOrderDto>,
                                             IQueryHandler<PurchaseOrderQueryByListId, List<PurchaseOrderDto>>,
                                             IQueryHandler<PurchaseOrderQueryByIdInOrder, PurchaseOrderDto>,
                                             IQueryHandler<PurchaseOrderQueryPrint, PurchaseOrderDto>,
                                             IQueryHandler<PurchaseOrderQueryRelatedById, List<Relate>>,
                                             IQueryHandler<PurchaseOrderPagingQuery, PagedResult<List<PurchaseOrderDto>>>,
                                             IQueryHandler<PurchaseOrderQueryQuantityPurchased, IEnumerable<QuantityPuchasedDto>>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IImportWarehouseRepository _importWarehouseRepository;
        private readonly IImportWarehouseProductRepository _importWarehouseProductRepository;
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        private readonly IPurchaseContractRepository _purchaseContractRepository;
        private readonly IPurchaseRequestMappingOrderRepository _mapping;
        private readonly IOrderInvoiceRepository _orderInvoiceRepository;
        //private readonly IPaymentRequestRepository _paymentRequestRepository;
        private readonly IAdvanceRequestDetailRepository _advanceRequestDetailRepository;
        //private readonly IPaymentRequestDetailRepository _paymentRequestDetailRepository;
        private readonly IPurchaseDiscountRepository _purchaseDiscountRepository;
        private readonly IPurchaseRequestDetailRepository _purchaseRequestDetailRepository;
        private readonly IPaymentInfomationRepository _paymentInfomationRepository;
        private readonly IReturnOrderProductRepository _returnOrderProductRepository;
        private readonly IObjectRepository _objectRepository;
        private readonly IPaymentPlanRepository _paymentPlanRepository;
        private readonly IContextUser _context;
        private readonly IWorkflowRepository _workflowRepository;
        private readonly ICatalogRepository _catalogRepository;
        private readonly IPOContextProcedures _contextProcedures;
        public PurchaseOrderQueryHandler(
            IPurchaseOrderRepository purchaseOrderRepository,
            IPurchaseProductRepository purchaseOrderDetailRepository,
            IImportWarehouseRepository importWarehouseRepository,
            IImportWarehouseProductRepository importWarehouseProductRepository,
            IPurchaseRequestRepository purchaseRequestRepository,
            IPurchaseContractRepository purchaseContractRepository,
            IPurchaseRequestMappingOrderRepository mapping,
            IOrderInvoiceRepository orderInvoiceRepository,
            //IPaymentRequestRepository paymentRequestRepository,
            //IPaymentRequestDetailRepository paymentRequestDetailRepository,
            IAdvanceRequestDetailRepository advanceRequestDetailRepository,
            IPurchaseDiscountRepository purchaseDiscountRepository,
            IPurchaseRequestDetailRepository purchaseRequestDetailRepository,
            IPaymentInfomationRepository paymentInfomationRepository,
            IReturnOrderProductRepository returnOrderProductRepository,
            IObjectRepository objectRepository,
            IPaymentPlanRepository paymentPlanRepository,
            IContextUser context,
            IWorkflowRepository workflowRepository,
            ICatalogRepository catalogRepository,
            IPOContextProcedures contextProcedures)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _purchaseProductRepository = purchaseOrderDetailRepository;
            _importWarehouseRepository = importWarehouseRepository;
            _importWarehouseProductRepository = importWarehouseProductRepository;
            _purchaseRequestRepository = purchaseRequestRepository;
            _purchaseContractRepository = purchaseContractRepository;
            _mapping = mapping;
            _orderInvoiceRepository = orderInvoiceRepository;
            //_paymentRequestRepository = paymentRequestRepository;
            //_paymentRequestDetailRepository = paymentRequestDetailRepository;
            _advanceRequestDetailRepository = advanceRequestDetailRepository;
            _purchaseDiscountRepository = purchaseDiscountRepository;
            _purchaseRequestDetailRepository = purchaseRequestDetailRepository;
            _paymentInfomationRepository = paymentInfomationRepository;
            _returnOrderProductRepository = returnOrderProductRepository;
            _objectRepository = objectRepository;
            _paymentPlanRepository = paymentPlanRepository;
            _context = context;
            _workflowRepository = workflowRepository;
            _catalogRepository = catalogRepository;
            _contextProcedures = contextProcedures;
        }
        public async Task<bool> Handle(PurchaseOrderQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _purchaseOrderRepository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<List<Relate>> Handle(PurchaseOrderQueryRelatedById request, CancellationToken cancellationToken)
        {
            List<Relate> rela = new List<Relate>();
            var item = await _purchaseOrderRepository.GetById(request.PurchaseOrderId);
            // danh sách trả hàng
            IEnumerable<ReturnOrderProduct> returnOrderProducts = await _returnOrderProductRepository.GetByOrderCode(item.Code);
            //danh sách Đề nghị
            IEnumerable<PurchaseRequestMappingOrder> orderMappingRequest = await _mapping.GetByPurchaseOrder(request.PurchaseOrderId);
            List<Guid> reqIds = orderMappingRequest.Select(x => (Guid)x.PurchaseRequestId).ToList();
            IEnumerable<PurchaseRequest> purchaseRequests = await _purchaseRequestRepository.GetByIds(reqIds);
            //danh sách nhập kho
            IEnumerable<ImportWarehouse> importWh = await _importWarehouseRepository.GetByOrderCode(item.Code);
            //ghi chú: đã gộp DN thanh toán và DN tạm ứng và bảng DN tạm ứng
            IEnumerable<AdvanceRequestDetail> advanceRequestDetails = await _advanceRequestDetailRepository.GetByOrderId(request.PurchaseOrderId);

            //danh sách đề nghị thanh toán
            var paymentRequest = advanceRequestDetails.Where(x => x.AdvanceRequest.Type == 0);
            //IEnumerable<PaymentRequest> paymentRequest = await _paymentRequestRepository.GetByOrderId(request.PurchaseOrderId);
            //danh sách đề nghị tạm ứng
            var advanceRequest = advanceRequestDetails.Where(x => x.AdvanceRequest.Type == 1);
            //danh sách giảm giá
            IEnumerable<PurchaseDiscount> purchaseDiscounts = await _purchaseDiscountRepository.GetByOrder(item.Code, false);

            //hợp đồng mua tạo đơn
            PurchaseContract contract_1 = item.ContractId != null ? await _purchaseContractRepository.GetById((Guid)item.ContractId) : null;
            //hợp đồng mua tạo bởi đơn
            IEnumerable<PurchaseContract> contract_2 = await _purchaseContractRepository.GetByOrderId((Guid)item.Id);


            if (returnOrderProducts.Count() > 0)
            {
                List<Relate> relates = returnOrderProducts.Select(x => new Relate() { Code = x.ReturnOrder.Code, Id = x.ReturnOrder.Id, Type = "tlhm" }).ToList();
                rela.AddRange(relates);
            }
            if (advanceRequest.Count() > 0)
            {
                List<Relate> relates = advanceRequest.Select(x => new Relate() { Code = x.AdvanceRequest.Code, Id = x.AdvanceRequest.Id, Type = "dntu" }).ToList();
                rela.AddRange(relates);
            }
            if (purchaseRequests.Count() > 0)
            {
                List<Relate> relates = purchaseRequests.Select(x => new Relate() { Code = x.Code, Id = x.Id, Type = "dnm" }).ToList();
                rela.AddRange(relates);
            }
            if (paymentRequest.Count() > 0)
            {
                List<Relate> relates = paymentRequest.Select(x => new Relate() { Code = x.AdvanceRequest.Code, Id = x.AdvanceRequest.Id, Type = "dntt" }).ToList();
                rela.AddRange(relates);
            }
            if (importWh.Count() > 0)
            {
                List<Relate> relates = importWh.Select(x => new Relate() { Code = x.Code, Id = x.Id, Type = "dnnk" }).ToList();
                rela.AddRange(relates);
            }
            if (purchaseDiscounts.Count() > 0)
            {
                List<Relate> relates = purchaseDiscounts.Select(x => new Relate() { Code = x.Code, Id = x.Id, Type = "gghm" }).ToList();
                rela.AddRange(relates);
            }
            if (contract_2.Count() > 0)
            {
                List<Relate> relates = contract_2.Select(x => new Relate() { Code = x.Code, Id = x.Id, Type = "hd" }).ToList();
                rela.AddRange(relates);
            }
            if (contract_1 != null)
            {
                Relate relates = new Relate() { Code = contract_1.Code, Id = contract_1.Id, Type = "hd" };
                rela.Add(relates);
            }

            return rela.Distinct().ToList();
        }
        public async Task<List<PurchaseOrderDto>> Handle(PurchaseOrderQueryByListId request, CancellationToken cancellationToken)
        {
            var listPO = await _purchaseOrderRepository.GetListById(request.ListPurchaseOrderId);
            
            var result = listPO?.Select(a => new PurchaseOrderDto()
            {
                Id = a.Id,
                Code = a.Code,
                VendorId = a.VendorId,
                VendorCode = a.VendorCode,
                VendorName = a.VendorName,
                PurchaseDate = a.PurchaseDate,
                PaymentDate = a.PaymentDate,
                Status = a.Status,
                CurrencyCode = a.CurrencyCode,
                ExchangeRate = a.ExchangeRate ?? 1,
                Calculation = a.Calculation,
                CurrencyName = a.CurrencyName,
                GroupEmployeeId = a.GroupEmployeeId,
                GroupEmployeeName = a.GroupEmployeeName,
                GroupEmployeeCode = a.GroupEmployeeCode,
                PurchaseEmployeeId = a.PurchaseEmployeeId,
                PurchaseEmployeeName = a.PurchaseEmployeeName,
                PurchaseEmployeeCode = a.PurchaseEmployeeCode,
                TotalAmount = a.TotalAmount,
                DiscountPercent = a.DiscountPercent,
                DiscountType = a.DiscountType,
                DateCancel = a.DateCancel,
                UserIdCancel = a.UserIdCancel,
                UserNameCancel = a.UserNameCancel,
                DepartmentIdCancel = a.DepartmentIdCancel,
                DepartmentNameCancel = a.DepartmentNameCancel,
                StatusCancel = a.StatusCancel,
                IsStatusCancel = a.IsStatusCancel,
                Reason = a.Reason,
                ContentCancel = a.ContentCancel,
                CommentCancel = a.CommentCancel,
                Details = a.PurchaseProducts?.Select((x, i) => new PurchaseProductDto()
                {
                    STT = i + 1,
                    PurchaseProductId = x.Id,
                    Id = x.Id,
                    PurchaseOrderId = x.PurchaseOrderId,
                    PurchaseOrderCode = a.Code,
                    ContractId = x.ContractId,
                    ProductId = x.ProductId,
                    ProductCode = x.ProductCode,
                    ProductName = x.ProductName,
                    ProductImage = x.ProductImage,
                    Origin = x.Origin,
                    UnitType = x.UnitType,
                    UnitId = x.UnitId,
                    GroupUnitId = x.GroupUnitId,
                    UnitCode = x.UnitCode,
                    UnitName = x.UnitName,
                    UnitRate = x.UnitRate,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    DiscountType = x.DiscountType,
                    DiscountPercent = x.DiscountPercent,
                    DiscountAmount = x.DiscountAmount,
                    DiscountAmountDistribution = x.DiscountAmountDistribution,
                    TaxCategoryId = x.TaxCategoryId,
                    TaxRate = x.TaxRate,
                    Tax = x.Tax,
                    ExpectedDate = x.ExpectedDate,
                    Note = x.Note,
                    DisplayOrder = x.DisplayOrder,
                    Amount = x.Amount,
                    TotalDiscountAmount = x.TotalDiscountAmount,
                    AmountNoTax = x.AmountNoTax,
                    AmountTax = x.AmountTax,
                    TotalAmount = x.TotalAmount
                }).OrderBy(x => x.DisplayOrder).ToList()
            }).ToList();
            return result;
        }

        public async Task<PurchaseOrderDto> Handle(PurchaseOrderQueryById request, CancellationToken cancellationToken)
        {
            var a = await _purchaseOrderRepository.GetById(request.PurchaseOrderId);
            var details = await _purchaseProductRepository.GetByParentId(a.Id, "PurchaseRequestMappingOrders");

            var _details = details?.Select((x, i) =>
            {
                var r = ObjectMapper<PurchaseProduct, PurchaseProductDto>.MapToObject<PurchaseProductDto>(x);
                r.STT = i + 1;
                r.PurchaseRequestDetailId = x.PurchaseRequestMappingOrders.FirstOrDefault()?.PurchaseRequestDetailId;
                r.PurchaseRequestDetailIdOrigin = x.PurchaseRequestMappingOrders.FirstOrDefault()?.PurchaseRequestDetailIdOrigin;
                return r;
            }).OrderBy(x => x.DisplayOrder).ToList();

            var result = ObjectMapper<PurchaseOrder, PurchaseOrderDto>.MapToObject<PurchaseOrderDto>(a);

            result.AmountDiscount = details.Sum(x => x.TotalDiscountAmount);
            result.Amount = _details.Sum(x => x.Amount);
            result.AmountTax = _details.Sum(x => x.AmountTax);
            result.TotalAmount = _details.Sum(x => x.TotalAmount);
            result.TotalQuantity = _details.Sum(x => x.Quantity);
            result.Files = JsonConvert.DeserializeObject<List<FilePermissionDto>>(string.IsNullOrEmpty(a.File) ? "" : a.File);
            result.Details = _details;
            result.ListPurchaseCost = ObjectMapper<PurchaseCost, PurchaseCostDto>.MapToList<PurchaseCostDto>(a.PurchaseCosts);
            result.ListReceiptGoods = ObjectMapper<ReceiptGood, ReceiptGoodDto>.MapToList<ReceiptGoodDto>(a.ReceiptGoods);
            return result;
        }
        public async Task<PurchaseOrderDto> Handle(PurchaseOrderQueryPrint request, CancellationToken cancellationToken)
        {
            var a = await _purchaseOrderRepository.GetById(request.PurchaseOrderId);
            var details = await _purchaseProductRepository.GetByParentId(a.Id);
            var employee = a.PurchaseEmployeeId == null ? null : await _objectRepository.GetById((Guid)a.PurchaseEmployeeId);
            var _details = details?.Select((x, i) => new PurchaseProductDto()
            {
                STT = i + 1,
                Id = x.Id,
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                Quantity = x.Quantity,
                UnitPrice = a.CurrencyCode == "VND" ? Math.Round(Convert.ToDecimal(x.UnitPrice), 0) : x.UnitPrice,
                DiscountAmount = a.CurrencyCode == "VND" ? Math.Round(Convert.ToDecimal(x.DiscountAmount), 0) : x.DiscountAmount,
                DiscountAmountDistribution = a.CurrencyCode == "VND" ? Math.Round(Convert.ToDecimal(x.DiscountAmountDistribution), 0) : x.DiscountAmountDistribution,
                TaxCategoryId = x.TaxCategoryId,
                TaxRate = x.TaxRate,
                Tax = x.Tax,
                Note = x.Note,
                Amount = a.CurrencyCode == "VND" ? Math.Round(Convert.ToDecimal(x.Amount), 0) : x.Amount,
                TotalDiscountAmount = a.CurrencyCode == "VND" ? Math.Round(Convert.ToDecimal(x.TotalDiscountAmount), 0) : x.TotalDiscountAmount,
                AmountNoTax = a.CurrencyCode == "VND" ? Math.Round(Convert.ToDecimal(x.AmountNoTax), 0) : x.AmountNoTax,
                AmountTax = a.CurrencyCode == "VND" ? Math.Round(Convert.ToDecimal(x.AmountTax), 0) : x.AmountTax,
                TotalAmount = a.CurrencyCode == "VND" ? Math.Round(Convert.ToDecimal(x.TotalAmount), 0) : x.TotalAmount
            }).OrderBy(x => x.DisplayOrder).ToList();

            var result = new PurchaseOrderDto()
            {
                Id = a.Id,
                Code = a.Code,
                VendorCode = a.VendorCode,
                VendorName = a.VendorName,
                VendorAddress = a.VendorAddress,
                ContractId = a.ContractId,
                ContractCode = a.ContractCode,
                PurchaseType = a.PurchaseType,
                PurchaseDate = a.PurchaseDate,
                Status = a.Status,
                PaymentTermName = a.PaymentTermName,
                CurrencyCode = a.CurrencyCode,
                CurrencyName = a.CurrencyName,
                ExchangeRate = a.ExchangeRate,
                Calculation = a.Calculation,
                Note = a.Note,
                PurchaseTermsName = a.PurchaseTermsName,
                PurchaseTermsContent = a.PurchaseTermsContent,
                PurchaseEmployeeName = a.PurchaseEmployeeName,
                PurchaseEmployeeCode = a.PurchaseEmployeeCode,
                PurchaseEmployeePhone = employee?.Phone,
                AmountDiscount = details.Sum(x => x.TotalDiscountAmount),
                Amount = _details.Sum(x => x.Amount),
                AmountTax = _details.Sum(x => x.AmountTax),
                TotalAmount = _details.Sum(x => x.TotalAmount),
                TotalQuantity = _details.Sum(x => x.Quantity),
                Details = _details
            };
            return result;
        }
        public static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1);
        }
        public async Task<PurchaseOrderDto> Handle(PurchaseOrderQueryByIdInOrder request, CancellationToken cancellationToken)
        {
            var a = await _purchaseOrderRepository.GetById(request.PurchaseOrderId);

            if (a == null) return null;

            var details = await _purchaseProductRepository.GetByParentId(a.Id, "PurchaseRequestMappingOrders,ExpectedDelivery,ImportWarehouse");
            var dataResult = new NetDevPack.Domain.OutputParameter<string>();

            var jData = JsonConvert.SerializeObject(new
            {
                id = request.PurchaseOrderId
            });

            // lấy kết quả THAM CHIẾU
            var reference = await _contextProcedures.SP_GET_Reference_PurchaseOrderAsync(jData,dataResult);
           
            var references = JsonConvert.DeserializeObject<List<ReferenceDto>>(reference);

            var invoices = await _orderInvoiceRepository.GetByParentId(a.Id);
            //danh sách giảm giá
            IEnumerable<PurchaseDiscount> purchaseDiscounts = await _purchaseDiscountRepository.GetByOrder(a.Code, true);
            //danh sách thanh toán
            IEnumerable<PaymentInfomation> PaymentInfomations = await _paymentInfomationRepository.GetByRecordId(request.PurchaseOrderId);
            //giam gia
            IEnumerable<ReturnOrderProduct> returnOrderProducts = await _returnOrderProductRepository.GetByOrderCode(a.Code);
            //kế hoạch thanh toán
            IEnumerable<PaymentPlan> paymentPlans = await _paymentPlanRepository.GetByParentId(a.Id);
            var catalog = await _catalogRepository.GetAll();

            var _paymentPlan = ObjectMapper<PaymentPlan, PaymentPlanDto>.MapToList<PaymentPlanDto>(paymentPlans);
            var _PaymentInfomations = PaymentInfomations?.Select(x => new PaymentInfomationDto()
            {
                AccBankReceiveId = x.AccBankReceiveId,
                AccBankReceiveName = x.AccBankReceiveName,
                AccBankReceiveNumber = x.AccBankReceiveNumber,
                BankShortName = x.BankShortName,
                BankBranch = x.BankBranch,
                BankId = x.BankId,
                BankName = x.BankName,
                BankCode = x.BankCode,
                Amount = x.Amount,
                Date = x.Date,
                Code = x.Code,
                EmployeeCode = x.EmployeeCode,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.EmployeeName,
                Id = x.Id,
                PaymentMethodId = x.PaymentMethodId,
                PaymentMethodName = x.PaymentMethodName,
                RecordCode = x.RecordCode,
                TypeRecord = x.TypeRecord,
                RecordId = x.RecordId,
                Status = x.Status,
                Reason = x.Reason,
                Type = x.Type,
                PaymentInfomationId = x.PaymentInfomationId,
                ParentType = x.PaymentInfo == null ? x.Type : x.PaymentInfo?.Type,
                ParentCode = x.PaymentInfo == null ? x.Code : x.PaymentInfo?.Code,
                ReferenceId = x.PaymentInfo == null ? x.RecordId : x.PaymentInfo?.RecordId,
                ReferenceCode = x.PaymentInfo == null ? x.RecordCode : x.PaymentInfo?.RecordCode,
                ReferenceLink = x.PaymentInfo == null ? x.TypeRecord : x.PaymentInfo?.TypeRecord
            }).ToList();

            var _purchaseDiscounts = purchaseDiscounts?.Select(x => new PurchaseDiscountDto()
            {
                Id = x.Id,
                Status = x.Status,
                PurchaseOrderId = x.PurchaseOrderId,
                PurchaseOrderCode = x.PurchaseOrderCode,
                DiscountDate = x.DiscountDate,
                Code = x.Code,
                CurrencyCode = x.CurrencyCode,
                Amount = x.PurchaseDiscountProducts?.Sum(s => (decimal)s.Quantity * s.UnitPrice + (decimal)s.Quantity * s.UnitPrice * (decimal)(s.TaxRate ?? 0) / 100)
            }).ToList();

            var _invoices = invoices?.Select(x => new OrderInvoiceDto()
            {
                CreatedBy = x.Id,
                CreatedByName = x.CreatedByName,
                CreatedDate = x.CreatedDate,
                Date = x.Date,
                Id = x.Id,
                Note = x.Note,
                Number = x.Number,
                OrderCode = x.OrderCode,
                DisplayOrder = x.DisplayOrder,
                OrderId = x.OrderId,
                FormNo = x.FormNo,
                Serial = x.Serial,
                UpdatedBy = x.UpdatedBy,
                UpdatedByName = x.UpdatedByName,
                UpdatedDate = x.UpdatedDate,
                Value = x.Value
            }).OrderBy(x => x.DisplayOrder).ToList();

            var _details = details?.Select((x, i) =>
            {
                decimal quantityPurchase = x.PurchaseRequestMappingOrders.Sum(s => s.QuantityPurchase) ?? 0;
                decimal quantityApproved = x.PurchaseRequestMappingOrders.Sum(s => s.PurchaseRequestDetail.Quantity) ?? 0;
                var r = ObjectMapper<PurchaseProduct, PurchaseProductDto>.MapToObject<PurchaseProductDto>(x);
                r.STT = i + 1;
                r.QuantityPurchase = quantityPurchase;
                r.QuantityRemaining = quantityApproved - quantityPurchase + x.Quantity;
                r.PurchaseRequestDetailId = x.PurchaseRequestMappingOrders.FirstOrDefault()?.PurchaseRequestDetailId;
                r.PurchaseRequestDetailIdOrigin = x.PurchaseRequestMappingOrders.FirstOrDefault()?.PurchaseRequestDetailIdOrigin;
                r.ActualQuantityImported = x.ImportWarehouseProducts?.Where(y => y.PurchaseProductId == x.Id).SelectMany(y => y.ImportWarehouseReceiptProducts).Where(z => z.ImportWarehouseReceipt.Status == 1).Sum(z => z.QuantityImport) ?? 0;
                r.ImportWarehouseProduct = x.ImportWarehouseProducts?.Where(y => y.PurchaseProductId == x.Id).Select(y => new ImportWarehouseProductDto()
                {
                    Id = y.Id,
                    ExpectedDate = y.ExpectedDate,
                    QuantityImported = (decimal)(y.ImportWarehouseReceiptProducts?.Where(z => z.ImportWarehouseReceipt.Status == 1)?.Sum(z => z.QuantityImport) ?? 0)
                }).ToList();
                r.ExpectedDelivery = x.ExpectedDelivery.OrderBy(y => y.ExpectedDate).Select(y => new ExpectedDeliveryDto()
                {
                    ExpectedDate = y.ExpectedDate,
                    Id = y.Id,
                    Note = y.Note,
                    PurchaseProductId = y.PurchaseProductId,
                    QuantityExpected = y.QuantityExpected
                }).ToList();
                return r;
            }).OrderBy(x => x.DisplayOrder).ToList();

            var _reference = references?
             .Where(x => x.Type == "PurchaseRequest")
             .Select(x => new ReferenceDto
             {
                 RefId = x.RefId,
                 RefCode = x.RefCode,
                 Type = x.Type,
                 Link = x.Link,
                 Ind = x.Ind,
                 Product = x.Product
             })
             .ToList();
            var result = ObjectMapper<PurchaseOrder, PurchaseOrderDto>.MapToObject<PurchaseOrderDto>(a);
            result.Files = JsonConvert.DeserializeObject<List<FilePermissionDto>>(string.IsNullOrEmpty(a.File) ? "" : a.File);
            result.AmountDiscount = details.Sum(x => x.TotalDiscountAmount);
            result.Amount = _details.Sum(x => x.Amount);
            result.AmountTax = _details.Sum(x => x.AmountTax);
            result.TotalAmount = _details.Sum(x => x.TotalAmount);
            result.TotalAmountText = CapitalizeFirstLetter(((long)(result.TotalAmount ?? 0)).ToWords(new CultureInfo(request.CultureName ?? "vi-VN"))) + "." ?? "";
            result.TotalQuantity = _details.Sum(x => x.Quantity);
            result.PurchaseContentName = catalog.FirstOrDefault(c => c.Id == result.PurchaseContent && c.Type == 4)?.Name;
            result.DeliveryConditionName = catalog.FirstOrDefault(c => c.Code == result.DeliveryCondition && c.Type == 1)?.Name;
            result.Details = _details;
            result.RefDocument = _reference;
            result.Invoices = _invoices;
            result.PurchaseDiscount = _purchaseDiscounts;
            result.PaymentInfomation = _PaymentInfomations;
            result.PaymentPlan = _paymentPlan;
            result.ListPurchaseCost = ObjectMapper<PurchaseCost, PurchaseCostDto>.MapToList<PurchaseCostDto>(a.PurchaseCosts).OrderBy(x => x.DisplayOrder).ToList();
            result.ListReceiptGoods = ObjectMapper<ReceiptGood, ReceiptGoodDto>.MapToList<ReceiptGoodDto>(a.ReceiptGoods).OrderBy(x => x.DisplayOrder).ToList();
            result.ReturnAmount = returnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => (decimal)s.QuantityReturn * s.UnitPrice + (decimal)s.QuantityReturn * s.UnitPrice * (decimal)(s.TaxRate ?? 0) / 100);
            return await WorkflowUtilities.GetAndMapWorkflowProcess(result, _context.UserId, _workflowRepository);
        }

        public async Task<IEnumerable<PurchaseOrderDto>> Handle(PurchaseOrderQueryAll request, CancellationToken cancellationToken)
        {
            var items = await _purchaseOrderRepository.GetAll();

            var result = items.Select(a => new PurchaseOrderDto()
            {
                Id = a.Id,
                Code = a.Code,
                VendorId = a.VendorId,
                VendorCode = a.VendorCode,
                VendorName = a.VendorName,
                VendorAddressId = a.VendorAddressId,
                VendorAddress = a.VendorAddress,
                ContractId = a.ContractId,
                ContractCode = a.ContractCode,
                PaymentDate = a.PaymentDate,
                FromContractStartDate = a.FromContractStartDate,
                FromContractEndDate = a.FromContractEndDate,
                PurchaseTypeId = a.PurchaseTypeId,
                PurchaseType = a.PurchaseType,
                DiscountType = a.DiscountType,
                DiscountPercent = a.DiscountPercent,
                PurchaseDate = a.PurchaseDate,
                Status = a.Status,
                PaymentTermId = a.PaymentTermId,
                PaymentTermName = a.PaymentTermName,
                CurrencyCode = a.CurrencyCode,
                CurrencyName = a.CurrencyName,
                ExchangeRate = a.ExchangeRate,
                Calculation = a.Calculation,
                PaymentStatus = a.PaymentStatus,
                WarehouseId = a.WarehouseId,
                WarehouseCode = a.WarehouseCode,
                WarehouseName = a.WarehouseName,
                ExpectedDate = a.ExpectedDate,
                ShippingMethodId = a.ShippingMethodId,
                ShippingMethodName = a.ShippingMethodName,
                DeliveryMethodName = a.DeliveryMethodName,
                DeliveryMethodId = a.DeliveryMethodId,
                DeliveryAddress = a.DeliveryAddress,
                DeliveryCountry = a.DeliveryCountry,
                DeliveryProvince = a.DeliveryProvince,
                DeliveryDistrict = a.DeliveryDistrict,
                DeliveryWard = a.DeliveryWard,
                ReceiptStatus = a.ReceiptStatus,
                Note = a.Note,
                PaymentMethodId = a.PaymentMethodId,
                PaymentMethodName = a.PaymentMethodName,
                GroupEmployeeId = a.GroupEmployeeId,
                GroupEmployeeName = a.GroupEmployeeName,
                GroupEmployeeCode = a.GroupEmployeeCode,
                PurchaseEmployeeId = a.PurchaseEmployeeId,
                PurchaseEmployeeName = a.PurchaseEmployeeName,
                PurchaseEmployeeCode = a.PurchaseEmployeeCode,
                PriceListId = a.PriceListId,
                PriceListName = a.PriceListName,
                ApproveDate = a.ApproveDate,
                ApproveBy = a.ApproveBy,
                ApproveByName = a.ApproveByName,
                ApproveComment = a.ApproveComment,
                CreatedByName = a.CreatedByName,
                UpdatedByName = a.UpdatedByName,
                CreatedBy = a.CreatedBy,
                CreatedDate = a.CreatedDate,
                UpdatedBy = a.UpdatedBy,
                UpdatedDate = a.UpdatedDate,
                PurchaseRequestCode = a.PurchaseRequestCode,
                TotalAmount = a.TotalAmount

            });
            return result;
        }

        public async Task<PagedResult<List<PurchaseOrderDto>>> Handle(PurchaseOrderPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PurchaseOrderDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseOrder>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            Guid? accountId = null;
            if (_context.QueryMyData())
            {
                accountId = _objectRepository.GetByAccountId(_context.GetUserId()).Result.Id;
            }
            var (datas, count) = await _purchaseOrderRepository.Filter(request.Keyword, accountId, fopRequest);
            var data = new List<PurchaseOrderDto>();
            //get for combobox select
            if (request.IsCombobox != null && request.IsCombobox == true)
            {
                var listOrderId = datas.Select(x => x.Id).ToList();
                var paymentInfos = await _paymentInfomationRepository.GetByListRecordId(listOrderId);
                //var paymentRequestDetail = await _paymentRequestDetailRepository.GetByOrderId(listOrderId);
                var advanceRequestDetail = await _advanceRequestDetailRepository.GetByOrderId(listOrderId);
                var importWarehouseDetail = await _importWarehouseProductRepository.GetByListParentId(listOrderId);

                data = datas.Select(a =>
                {
                    //var requestAmountPayment = paymentRequestDetail.Where(x => x.PurchaseOrderId == a.Id && x.PaymentRequest.Status != 3).Sum(x => x.RequestAmount);
                    //Tổng tiền đã đề nghị tạm ứng và thanh toàn của đơn
                    var totalRequestedAmount = advanceRequestDetail.Where(x => x.PurchaseOrderId == a.Id && x.AdvanceRequest.Status != 3).Sum(x => x.RequestAmount);
                    //Tổng tiền của các sản phẩn đã nhập kho của đơn
                    var totalImportedAmount = importWarehouseDetail.Where(x => x.PurchaseOrderId == a.Id).Sum(x => (decimal)(x.QuantityImported ?? 0) * (x.PurchaseProduct?.UnitPrice ?? 0));
                    return new PurchaseOrderDto()
                    {
                        Id = a.Id,
                        Code = a.Code,
                        VendorId = a.VendorId,
                        VendorCode = a.VendorCode,
                        VendorName = a.VendorName,
                        ContractId = a.ContractId,
                        ContractCode = a.ContractCode,
                        PurchaseTypeId = a.PurchaseTypeId,
                        PurchaseType = a.PurchaseType,
                        PurchaseDate = a.PurchaseDate,
                        Status = a.Status,
                        PaymentTermId = a.PaymentTermId,
                        PaymentTermName = a.PaymentTermName,
                        CurrencyCode = a.CurrencyCode,
                        ExchangeRate = a.ExchangeRate ?? 1,
                        Calculation = a.Calculation,
                        CurrencyName = a.CurrencyName,
                        PaymentStatus = a.PaymentStatus,
                        WarehouseId = a.WarehouseId,
                        WarehouseCode = a.WarehouseCode,
                        WarehouseName = a.WarehouseName,
                        PaymentDate = a.PaymentDate,
                        ExpectedDate = a.ExpectedDate,
                        ShippingMethodId = a.ShippingMethodId,
                        ShippingMethodName = a.ShippingMethodName,
                        DeliveryMethodName = a.DeliveryMethodName,
                        DeliveryMethodId = a.DeliveryMethodId,
                        DeliveryAddress = a.DeliveryAddress,
                        DeliveryCountry = a.DeliveryCountry,
                        DeliveryProvince = a.DeliveryProvince,
                        DeliveryDistrict = a.DeliveryDistrict,
                        DeliveryWard = a.DeliveryWard,
                        ReceiptStatus = a.ReceiptStatus,
                        Note = a.Note,
                        PaymentMethodId = a.PaymentMethodId,
                        PaymentMethodName = a.PaymentMethodName,
                        GroupEmployeeId = a.GroupEmployeeId,
                        GroupEmployeeName = a.GroupEmployeeName,
                        GroupEmployeeCode = a.GroupEmployeeCode,
                        PurchaseEmployeeId = a.PurchaseEmployeeId,
                        PurchaseEmployeeName = a.PurchaseEmployeeName,
                        PurchaseEmployeeCode = a.PurchaseEmployeeCode,
                        PriceListId = a.PriceListId,
                        PriceListName = a.PriceListName,
                        ApproveDate = a.ApproveDate,
                        ApproveBy = a.ApproveBy,
                        ApproveByName = a.ApproveByName,
                        ApproveComment = a.ApproveComment,
                        CreatedByName = a.CreatedByName,
                        UpdatedByName = a.UpdatedByName,
                        CreatedBy = a.CreatedBy,
                        CreatedDate = a.CreatedDate,
                        UpdatedBy = a.UpdatedBy,
                        UpdatedDate = a.UpdatedDate,
                        TotalImportedAmount = totalImportedAmount,
                        RequestedAmount = totalRequestedAmount,
                        TotalAmountPaid = paymentInfos.Where(x => x.Status == 2 && x.Type == 1 && x.RecordId == a.Id).Sum(x => x.Amount),
                        TotalAmount = a.PurchaseProducts?.Sum(x => x.TotalAmount)
                    };
                }).ToList();
            }
            else
            {
                data = datas.Select(a => new PurchaseOrderDto()
                {
                    Id = a.Id,
                    Code = a.Code,
                    VendorId = a.VendorId,
                    VendorCode = a.VendorCode,
                    VendorName = a.VendorName,
                    ContractId = a.ContractId,
                    ContractCode = a.ContractCode,
                    PurchaseTypeId = a.PurchaseTypeId,
                    PurchaseType = a.PurchaseType,
                    PurchaseDate = a.PurchaseDate,
                    Status = a.Status,
                    PaymentTermId = a.PaymentTermId,
                    PaymentTermName = a.PaymentTermName,
                    CurrencyCode = a.CurrencyCode,
                    ExchangeRate = a.ExchangeRate ?? 1,
                    Calculation = a.Calculation,
                    CurrencyName = a.CurrencyName,
                    PaymentStatus = a.PaymentStatus,
                    WarehouseId = a.WarehouseId,
                    WarehouseCode = a.WarehouseCode,
                    WarehouseName = a.WarehouseName,
                    PaymentDate = a.PaymentDate,
                    ExpectedDate = a.ExpectedDate,
                    ShippingMethodId = a.ShippingMethodId,
                    ShippingMethodName = a.ShippingMethodName,
                    DeliveryMethodName = a.DeliveryMethodName,
                    DeliveryMethodId = a.DeliveryMethodId,
                    DeliveryAddress = a.DeliveryAddress,
                    DeliveryCountry = a.DeliveryCountry,
                    DeliveryProvince = a.DeliveryProvince,
                    DeliveryDistrict = a.DeliveryDistrict,
                    DeliveryWard = a.DeliveryWard,
                    ReceiptStatus = a.ReceiptStatus,
                    Note = a.Note,
                    PaymentMethodId = a.PaymentMethodId,
                    PaymentMethodName = a.PaymentMethodName,
                    GroupEmployeeId = a.GroupEmployeeId,
                    GroupEmployeeName = a.GroupEmployeeName,
                    GroupEmployeeCode = a.GroupEmployeeCode,
                    PurchaseEmployeeId = a.PurchaseEmployeeId,
                    PurchaseEmployeeName = a.PurchaseEmployeeName,
                    PurchaseEmployeeCode = a.PurchaseEmployeeCode,
                    PriceListId = a.PriceListId,
                    PriceListName = a.PriceListName,
                    ApproveDate = a.ApproveDate,
                    ApproveBy = a.ApproveBy,
                    ApproveByName = a.ApproveByName,
                    ApproveComment = a.ApproveComment,
                    CreatedByName = a.CreatedByName,
                    UpdatedByName = a.UpdatedByName,
                    CreatedBy = a.CreatedBy,
                    CreatedDate = a.CreatedDate,
                    UpdatedBy = a.UpdatedBy,
                    UpdatedDate = a.UpdatedDate,
                    IsReturned = a?.PurchaseProducts?.All(x => x.Quantity == (x.ActualQuantityReturned ?? 0) && x.PurchaseOrderId == a.Id),
                    PurchaseRequestCode = a.PurchaseRequestCode,
                    ObjectDeclareTax = a.ObjectDeclareTax,
                    ObjectDeclareTaxName = a.ObjectDeclareTaxName,
                    PurchaseForm = a.PurchaseForm,
                    TotalAmount = a.PurchaseProducts?.Sum(x => x.TotalAmount)
                }).ToList();
            }

            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<IEnumerable<ComboBoxDto>> Handle(PurchaseOrderQueryComboBox request, CancellationToken cancellationToken)
        {

            var PurchaseOrders = await _purchaseOrderRepository.GetListCbx(request.Status);
            var result = PurchaseOrders.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Code
            });
            return result;
        }

        public async Task<IEnumerable<QuantityPuchasedDto>> Handle(PurchaseOrderQueryQuantityPurchased request, CancellationToken cancellationToken)
        {
            var filter = new Dictionary<string, object>();
            if (request.QueryParams.NotCancel != null)
            {
                filter.Add("notCancel", request.QueryParams.NotCancel);
            }
            if (request.QueryParams.PurchaseRequestCode != null)
            {
                filter.Add("purchaseRequestCode", request.QueryParams.PurchaseRequestCode);
            }
            var data = await _purchaseRequestDetailRepository.Filter(filter);

            var result = data.Select(x => new QuantityPuchasedDto()
            {
                Id = x.Id,
                ProductId = x.ProductId,
                UnitType = x.UnitType,
                UnitCode = x.UnitCode,
                QuantityPurchased = x.PurchaseRequestMappingOrders.Sum(y => y.PurchaseProduct.Quantity),
                QuantityApproved = x.QuantityApproved,
                PurchaseRequestCode = x.PurchaseRequest.Code

            });
            return result;
        }
    }
}
