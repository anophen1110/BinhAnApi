using EA.Api.PO.ViewModels;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.MasterModels;
using EA.NetDevPack.Context;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IPOContextProcedures _contextProcedures;
        private readonly ISyntaxCodeRepository _syntaxCodeRepository;
        private readonly IPushNotificationRepository _pushNotificationRepository;
        private readonly IContextUser _contextUser;
        public DashboardController(IPOContextProcedures contextProcedures, ISyntaxCodeRepository syntaxCodeRepository, IPushNotificationRepository pushNotificationRepository, IContextUser contextUser)
        {
            _contextProcedures = contextProcedures;
            _syntaxCodeRepository = syntaxCodeRepository;
            _pushNotificationRepository = pushNotificationRepository;
            _contextUser = contextUser;
        }

        [ProducesResponseType(500)]
        [HttpPost("get-data")]
        public async Task<IActionResult> GETDATA([FromBody] GetDataStore2 requestData)
        {
            var OrganizationId = await _syntaxCodeRepository.GetOrganization();
            OptionData optionData = new OptionData();
            optionData.OrganizationId = OrganizationId;
            optionData.ActionByName = _contextUser.UserClaims.FullName;
            optionData.ActionBy = _contextUser.UserId;
            optionData.ActionDate = DateTime.Now;
            try
            {
                string err = "";
                if (string.IsNullOrEmpty(requestData.S))
                {
                    err = $"Yêu cầu nhập S";
                    return BadRequest(err);
                }
                else if (string.IsNullOrEmpty(requestData.N))
                {
                    err = $"Yêu cầu nhập N";
                    return BadRequest(err);
                }
                string nameStore = "["+requestData.S+"].["+requestData.N+"]";

                var result = await _contextProcedures.SP_GET_DATA_STORE(requestData.JData, nameStore, JsonSerializer.Serialize(optionData));

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi hệ thống:\n [{ex.Message}]");
            }
        }
        public class Ob
        {
            public Guid UserId { get; set; }
        }
        [HttpPut("update-action")]
        public async Task<IActionResult> UpdateAction([FromBody] UpdateActionRequest obj)
        {
            
            NetDevPack.Domain.OutputParameter<string> output = new();
            await _contextProcedures.spUpdateAction(
                obj.Action,
                    obj.Screen,
                    obj.JData,
                    obj.JDetail,
                    output
            );
            var _err = (output.Value ?? "").Split(";");
            var _errText = _err.Length == 2 ? _err[1] : _err[0];
            var _errKey = _err.Length == 2 ? _err[0] : "";
            var _return = new { errors = _errText, key = _errKey, isValid = output.Value == null || output.Value == "" };
            if (_return.isValid)
            {
                if (obj.Action == "AssignedTechnical" && obj.Screen == "PurchaseItem")
                {
                    List<Guid> guids = new()
                    {
                        Guid.Parse(obj.JData)
                    };
                    var notifi = new PushNotification()
                    {
                        Heading = "Yêu cầu bản vẽ",
                        Content = _contextUser.UserClaims.FullName + " yêu cầu bản vẽ từ phân hệ Mua hàng!",
                        Subtitle = "",
                        ItemId = Guid.NewGuid(),
                        FuctionCode = "PurchaseItem",
                        Product = "PO",
                        ListAccountId = guids,
                        Tenant = _contextUser.Tenant
                    };

                    await _pushNotificationRepository.Send(notifi);
                }
                if (obj.Action == "AssignedWork" && obj.Screen == "PurchaseItem")
                {
                    if (!string.IsNullOrEmpty(obj.JData))
                    {
                        List<Guid> guids = new()
                        {
                            Guid.Parse(obj.JData)
                        };

                        var notifi = new PushNotification()
                        {
                            Heading = "Giao việc mua hàng",
                            Content = _contextUser.UserClaims.FullName + " giao việc mua hàng từ phân hệ Mua hàng!",
                            Subtitle = "",
                            ItemId = Guid.NewGuid(),
                            FuctionCode = "PurchaseItem",
                            Product = "PO",
                            ListAccountId = guids,
                            Tenant = _contextUser.Tenant
                        };

                        await _pushNotificationRepository.Send(notifi);
                    }
                }
            }
            return Ok(_return);
        }
        //đếm nhà cung cấp
        [HttpGet("count-vendor")]
        public async Task<IActionResult> CountVendor()
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var result = await _contextProcedures.SP_COUNT_VENDOR_Async(organizationId);
            return Ok(result);
        }
        //số lượng đơn mua theo loại
        [HttpGet("count-po-by-type")]
        public async Task<IActionResult> CountPoByType([FromQuery] DashboardRequest req)
        {
            var result = await _contextProcedures.SP_COUNT_ORDER_BY_TYPE_Async(req.OrganizationId, req.StartDate, req.EndDate);
            return Ok(result);
        }
        //Số lượng sản phẩm chờ mua
        [HttpGet("count-waiting-purchase")]
        public async Task<IActionResult> CountWaitingPurchase()
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var result = await _contextProcedures.SP_COUNT_PRODUCT_WATING_PURCHASE_Async(organizationId);
            return Ok(result);
        }
        //Tổng quan
        [HttpGet("count-overview")]
        public async Task<IActionResult> CountOverview([FromQuery] DashboardRequest req)
        {
            var result = await _contextProcedures.SP_COUNT_OVERVIEW_Async(req.OrganizationId, req.StartDate, req.EndDate);
            return Ok(result);
        }
        //giá trị mua hàng theo thời gian
        [HttpGet("count-purchasevalue")]
        public async Task<IActionResult> CountPurchasevalue([FromQuery] DashboardRequest req)
        {
            var result = await _contextProcedures.SP_COUNT_PURCHASEVALUE_Async(req.OrganizationId, req.CurrencyCode, req.Year);
            return Ok(result);
        }
        //số lượng đơn mua theo sản phẩm
        [HttpGet("top-product-purchase-qty")]
        public async Task<IActionResult> TopProductPurchaseQty([FromQuery] DashboardRequest req)
        {
            var result = await _contextProcedures.SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY_Async(req.StartDate, req.EndDate);
            return Ok(result);
        }
        // top ncc có Giá trị trả hàng lớn nhất
        [HttpGet("top-vendor-return-value")]
        public async Task<IActionResult> SP_TOP_VENDOR_RETURN_VALUE([FromQuery] DashboardRequest req)
        {
            var result = await _contextProcedures.SP_TOP_VENDOR_RETURN_VALUE_Async(req.OrganizationId, req.StartDate, req.EndDate, req.CurrencyCode);
            return Ok(result);
        }
        //Số lượng hợp đồng theo loại
        [HttpGet("count-pc-by-type")]
        public async Task<IActionResult> SP_COUNT_CONTRACT_BY_TYPE_Async([FromQuery] DashboardRequest req)
        {
            var result = await _contextProcedures.SP_COUNT_CONTRACT_BY_TYPE_Async(req.StartDate, req.EndDate);
            return Ok(result);
        }
        //Giá trị mua hàng trong tháng
        [HttpGet("get-value-purchase-month")]
        public async Task<IActionResult> SP_GET_VALUE_PURCHASE_PER_MONTH_Async([FromQuery] DashboardRequest req)
        {
            var result = await _contextProcedures.SP_GET_VALUE_PURCHASE_PER_MONTH_Async(req.OrganizationId,(int)req.Month, (int)req.Year, req.CurrencyCode);
            return Ok(result);
        }
        //tình hình thanh toán 10 đơn giá trị cao nhất
        [HttpGet("situationpayment-month")]
        public async Task<IActionResult> SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO_Async([FromQuery] DashboardRequest req)
        {
            var result = await _contextProcedures.SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO_Async((int)req.Month, (int)req.Year, req.CurrencyCode);
            return Ok(result);
        }
        [HttpPost("dashboard-overview")]
        public async Task<IActionResult> GetDashboardOverview([FromBody] DashboardRequest request)
        {
            if (request.TypeDashboard == "dashboard-seller")
            {
                var data = await _contextProcedures.SP_GET_DATA_DASHBOARD(request.JData ?? "{}");
                return Ok(data);
            }
            switch (request.Type)
            {
                case "overview-summary": // Tổng quan hệ thống
                    var overview = await _contextProcedures.SP_COUNT_OVERVIEW_Async(request.OrganizationId,request.StartDate, request.EndDate);
                    return Ok(new { dataOverviewSummary = overview });

                case "vendor-count": // Số lượng nhà cung cấp
                    var vendorCount = await _contextProcedures.SP_COUNT_VENDOR_Async(request.OrganizationId);
                    return Ok(new { dataVendorCount = vendorCount });
                case "count-waiting-purchase": // Số lượng sản phẩm chờ mua
                    var countwaitingpurchase = await _contextProcedures.SP_COUNT_PRODUCT_WATING_PURCHASE_Async(request.OrganizationId);
                    return Ok(new { dataCountWaitingPurchase = countwaitingpurchase });

                case "po-count-by-type": // Số lượng đơn mua theo loại
                    var poCountByType = await _contextProcedures.SP_COUNT_ORDER_BY_TYPE_Async(request.OrganizationId, request.StartDate, request.EndDate);
                    return Ok(new { dataPoCountByType = poCountByType });
                case "po-purchaseForm-by-type": // Số lượng đơn mua theo hình thức mua
                    var poPurchaseFormByType = await _contextProcedures.SP_COUNT_PURCHASEFORM_BY_TYPE(request.OrganizationId, request.StartDate, request.EndDate);
                    return Ok(new { dataPoPurchaseForm = poPurchaseFormByType });

                case "purchase-purchasevalue": // Giá trị mua hàng theo thời gian
                    var purchasevalue = await _contextProcedures.SP_COUNT_PURCHASEVALUE_Async(request.OrganizationId, request.CurrencyCode, request.Year);
                    return Ok(new { dataPurchaseValueYear = purchasevalue });

                case "top-product-by-qty": // số lượng đơn mua theo sản phẩm
                    var topProductByQty = await _contextProcedures.SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY_Async(request.StartDate, request.EndDate);
                    return Ok(new { dataTopProductByQty = topProductByQty });

                case "top-vendor-by-return": // top ncc có Giá trị trả hàng lớn nhất
                    var topVendorByReturn = await _contextProcedures.SP_TOP_VENDOR_RETURN_VALUE_Async(request.OrganizationId, request.StartDate, request.EndDate, request.CurrencyCode);
                    return Ok(new { dataTopVendorByReturn = topVendorByReturn });

                case "purchase-value-month": // Giá trị mua hàng trong tháng
                    var purchaseValueMonth = await _contextProcedures.SP_GET_VALUE_PURCHASE_PER_MONTH_Async(request.OrganizationId,(int)request.Month, (int)request.Year, request.CurrencyCode);
                    return Ok(new { dataPurchaseValueMonth = purchaseValueMonth });

                case "top10-po-by-payment": // Tình hình thanh toán của 10 đơn mua giá trị cao nhất
                    var top10PoByPayment = await _contextProcedures.SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO_Async((int)request.Month, (int)request.Year, request.CurrencyCode);
                    return Ok(new { dataTop10PoByPayment = top10PoByPayment });

                case "count-pc-by-type": ////Số lượng hợp đồng theo loại
                    var countTypeContact = await _contextProcedures.SP_COUNT_CONTRACT_BY_TYPE_Async(request.StartDate, request.EndDate);
                    return Ok(new { dataCountTypeContact = countTypeContact });
                case "purchaseOrder-ten-day": ////Đơn đặt dự kiến
                    var purchaseOrdertenday = await _contextProcedures.SP_PURCHARSEORDER_TEN_DAY(request.OrganizationId);
                    return Ok(new { datapurchaseOrdertenday = purchaseOrdertenday });
                case "vendor-ten-day": ////Đơn đặt dự kiến
                    var vendortenday = await _contextProcedures.SP_VENDOR_TEN_DAY(request.OrganizationId, request.StartDate, request.EndDate);
                    return Ok(new { datavendortenday = vendortenday });
                case "supplier-reviews": ////Đơn đặt dự kiến
                    var supplierreviews = await _contextProcedures.SP_SUPPLIERREVIEW(request.OrganizationId, request.EvaluationsType, (int)request.Month, (int)request.Quarter, (int)request.Year);
                    return Ok(new { datasupplierreviews = supplierreviews });

                default:
                    // Nếu không truyền Type hoặc Type không khớp → trả về toàn bộ dữ liệu tổng hợp
                    var result_1 = await _contextProcedures.SP_COUNT_OVERVIEW_Async(request.OrganizationId, request.StartDate, request.EndDate);
                    var result_2 = await _contextProcedures.SP_COUNT_VENDOR_Async(request.OrganizationId);
                    var result_3 = await _contextProcedures.SP_COUNT_ORDER_BY_TYPE_Async(request.OrganizationId, request.StartDate, request.EndDate);
                    var result_4 = await _contextProcedures.SP_COUNT_PURCHASEVALUE_Async(request.OrganizationId, request.CurrencyCode, request.Year);
                    //var result_5 = await _contextProcedures.SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY_Async(request.StartDate, request.EndDate);
                    //var result_6 = await _contextProcedures.SP_TOP_VENDOR_RETURN_VALUE_Async(request.OrganizationId, request.StartDate, request.EndDate, request.CurrencyCode);
                    var result_7 = await _contextProcedures.SP_GET_VALUE_PURCHASE_PER_MONTH_Async(request.OrganizationId, (int)request.Month, (int)request.Year, request.CurrencyCode);
                    //var result_8 = await _contextProcedures.SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO_Async((int)request.Month, (int)request.Year, request.CurrencyCode);
                    var result_9 = await _contextProcedures.SP_COUNT_PRODUCT_WATING_PURCHASE_Async(request.OrganizationId);
                    //var result_10 = await _contextProcedures.SP_COUNT_CONTRACT_BY_TYPE_Async(request.StartDate, request.EndDate);
                    var result_11 = await _contextProcedures.SP_COUNT_PURCHASEFORM_BY_TYPE(request.OrganizationId, request.StartDate, request.EndDate);
                    var result_12 = await _contextProcedures.SP_PURCHARSEORDER_TEN_DAY(request.OrganizationId);
                    var result_13 = await _contextProcedures.SP_VENDOR_TEN_DAY(request.OrganizationId, request.StartDate, request.EndDate);
                    var result_14 = await _contextProcedures.SP_SUPPLIERREVIEW(request.OrganizationId, request.EvaluationsType, (int)request.Month, (int)request.Quarter, (int)request.Year);

                    return Ok(new
                    {
                        dataOverviewSummary = result_1, //Tổng quan
                        dataVendorCount = result_2,     //Đếm NCC
                        dataPoCountByType = result_3,   //ĐƠn hàng theo loại
                        dataPurchaseValueYear = result_4, //Giá trị mua hàng theo thời gian
                        //dataTopProductByQty = result_5,
                        //dataTopVendorByReturn = result_6,
                        dataPurchaseValueMonth = result_7, //Giá trị mua hàng trong tháng
                        //dataTop10PoByPayment = result_8,
                        dataCountWaitingPurchase = result_9, //Chờ mua
                        //dataCountTypeContact = result_10,
                        dataPoPurchaseForm = result_11,   //Đơn mua theo hình thức
                        datapurchaseOrdertenday = result_12, //Hàng về dữ kiến
                        datavendortenday = result_13,   //Nhà cung cấp trả hàng
                        datasupplierreviews = result_14 //Đánh giá NCC
                    });
            }
        }
    }
}
