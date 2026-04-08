using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using EA.Application.PO.DTOs;
using System.Linq;
using EA.Infra.PO.Repository;
using Newtonsoft.Json;
using static EA.Application.PO.Queries.PurchaseOrderDetailQueryHandler;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.VariantTypes;

namespace EA.Application.PO.Commands
{
    internal class ReportCommandHandler : CommandHandler, IRequestHandler<ReportAddCommand, ValidationResult>
        , IRequestHandler<ReportEditCommand, ValidationResult>
        , IRequestHandler<ReportDeleteCommand, ValidationResult>
        , IRequestHandler<RptLoadDataTHMHTMHVNCCCommand, ValidationResult> //Tổng hợp mua hàng theo mặt hàng và nhà cung cấp
        , IRequestHandler<RptLoadDataSCTMHCommand, ValidationResult> //Sổ chi tiết mua hàng
        , IRequestHandler<RptLoadDataTHTHDMHCommand, ValidationResult> //Tình hình thực hiện đơn mua
        , IRequestHandler<RptLoadDataTHTHHDCommand, ValidationResult> //tình hình thực hiện hợp đồng
        , IRequestHandler<RptLoadDataTHMHTMHCommand, ValidationResult> //tổng hợp mua hàng theo mặt hàng
        , IRequestHandler<RptLoadDataTHMHTNCCCommand, ValidationResult> //tổng hợp mua hàng theo nhà cung cấp
        , IRequestHandler<RptLoadDataTHMHTMHVNVCommand, ValidationResult> //tổng hợp mua hàng theo mặt hàng và nhân viên
        , IRequestHandler<RptLoadDataTDTDTTDHCommand, ValidationResult> //Theo dõi tiến độ thanh toán đơn hàng
        , IRequestHandler<RptLoadDataMHTLDCommand, ValidationResult> //mua hàng theo loại đơn
        , IRequestHandler<RptLoadDataTHDNTUTDHCommand, ValidationResult> //Tổng hợp đề nghị tạm ứng theo đơn hàng
        , IRequestHandler<RptLoadDataTDDMHCommand, ValidationResult> //Theo dõi đơn mua hàng
        , IRequestHandler<RptLoadDataTDMHCommand, ValidationResult> //Tiến độ mua hàng
    {
        private readonly IReportRepository _ReportRepository;
        private readonly IRptTheoDoiTienDoTTDHRepository _rptTheoDoiTienDoTTDHRepository;
        private readonly IRptMuaHangTheoLoaiDonRepository _rptMuaHangTheoLoaiDonRepository;
        private readonly IRptThmutheoMhvaNvRepository _RptThmutheoMhvaNvRepository;
        private readonly IRptThmhtheoMhvaNccRepository _rptThmhtheoMhvaNccRepository;
        private readonly IRptThmhtheoNccRepository _rptThmhtheoNccRepository;
        private readonly IRptThmhtheoMhRepository _rptThmhtheoMhRepository;
        private readonly IRptTongHopDNTUTheoDonHangRepository _RptTongHopDNTUTheoDonHangRepository;
        private readonly IRptSoChiTietMuaHangRepository _RptSoChiTietMuaHangRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IContextUser _contextUser;
        private readonly IRptTinhHinhThucHienDMHRepository _rptTinhHinhThucHienDMHRepository;
        private readonly IRptTinhHinhThucHienHopDongRepository _rptTinhHinhThucHienHopDongRepository;
        private readonly IPaymentInfomationRepository _paymentInfomationRepository;
        private readonly IReturnOrderRepository _returnOrderRepository;
        private readonly IPurchaseDiscountRepository _purchaseDiscountRepository;
        private readonly IPurchaseContractRepository _PurchaseContractRepository;
        private readonly IRptTheoDoiMuaHangRepository _RptTheoDoiMuaHangRepository;
        private readonly IRptTienDoMuaHangRepository _rptTienDoMuaHangRepository;

        public ReportCommandHandler(
            IReportRepository ReportRepository,
            IRptThmutheoMhvaNvRepository rptThmutheoMhvaNvRepository,
            IRptThmhtheoMhvaNccRepository rptThmhtheoMhvaNccRepository,
            IRptThmhtheoMhRepository rptThmhtheoMhRepository,
            IRptThmhtheoNccRepository rptThmhtheoNccRepository,
            IRptSoChiTietMuaHangRepository RptSoChiTietMuaHangRepository,
            IPurchaseOrderRepository purchaseOrderRepository,
            IContextUser contextUser,
            IPurchaseProductRepository purchaseProductRepository,
            IRptMuaHangTheoLoaiDonRepository rptMuaHangTheoLoaiDonRepository,
            IRptTheoDoiTienDoTTDHRepository rptTheoDoiTienDoTTDHRepository,
            IRptTinhHinhThucHienDMHRepository rptTinhHinhThucHienDMHRepository,
            IPaymentInfomationRepository paymentInfomationRepository,
            IReturnOrderRepository returnOrderRepository,
            IPurchaseDiscountRepository purchaseDiscountRepository,
            IRptTinhHinhThucHienHopDongRepository rptTinhHinhThucHienHopDongRepository,
            IPurchaseContractRepository purchaseContractRepository,
            IRptTongHopDNTUTheoDonHangRepository rptTongHopDNTUTheoDonHangRepository,
            IRptTheoDoiMuaHangRepository rptTheoDoiMuaHangRepository,
            IRptTienDoMuaHangRepository rptTienDoMuaHangRepository)
        {
            _ReportRepository = ReportRepository;
            _rptThmhtheoMhvaNccRepository = rptThmhtheoMhvaNccRepository;
            _rptThmhtheoMhRepository = rptThmhtheoMhRepository;
            _rptThmhtheoNccRepository = rptThmhtheoNccRepository;
            _RptSoChiTietMuaHangRepository = RptSoChiTietMuaHangRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _contextUser = contextUser;
            _purchaseProductRepository = purchaseProductRepository;
            _RptThmutheoMhvaNvRepository = rptThmutheoMhvaNvRepository;
            _rptMuaHangTheoLoaiDonRepository = rptMuaHangTheoLoaiDonRepository;
            _rptTheoDoiTienDoTTDHRepository = rptTheoDoiTienDoTTDHRepository;
            _rptTinhHinhThucHienDMHRepository = rptTinhHinhThucHienDMHRepository;
            _paymentInfomationRepository = paymentInfomationRepository;
            _returnOrderRepository = returnOrderRepository;
            _purchaseDiscountRepository = purchaseDiscountRepository;
            _rptTinhHinhThucHienHopDongRepository = rptTinhHinhThucHienHopDongRepository;
            _PurchaseContractRepository = purchaseContractRepository;
            _RptTongHopDNTUTheoDonHangRepository = rptTongHopDNTUTheoDonHangRepository;
            _RptTheoDoiMuaHangRepository = rptTheoDoiMuaHangRepository;
            _rptTienDoMuaHangRepository = rptTienDoMuaHangRepository;
        }
        public void Dispose()
        {
            _ReportRepository.Dispose();
        }
        private decimal RenderExchangeRate(string? caculation, decimal? rate)
        {
            return Convert.ToDecimal(rate == null ? 1 : (caculation == "/" ? 1 / rate : rate));
        }

        //Tiến độ mua hàng
        public async Task<ValidationResult> Handle(RptLoadDataTDMHCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _rptTienDoMuaHangRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _rptTienDoMuaHangRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("listProduct", report.ProductId ?? "");
                filterOrder.Add("listPurchaseType", report.PurchaseTypeId ?? "");
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("status", 2);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "");
                var listPoIds = purchaseOrders.Select(x => x.Id).ToList();
                var poDetails = await _purchaseProductRepository.GetByParentId(listPoIds, report.ProductId, "ImportWarehouse,ExpectedDelivery,PurchaseRequestDetail");

                if (poDetails.Count() > 0)
                {
                    List<RptTienDoMuaHang> list = new List<RptTienDoMuaHang>();
                    foreach (var x in poDetails)
                    {
                        var po = purchaseOrders.Where(p => p.Id == x.PurchaseOrderId).FirstOrDefault();
                        decimal qtyReceive = (decimal)(x.ImportWarehouseProducts?.SelectMany(y => y.ImportWarehouseReceiptProducts).Where(z => z.ImportWarehouseReceipt.Status == 1).Sum(z => z.QuantityImport) ?? 0);
                        decimal qtyRequest = (decimal)(x?.PurchaseRequestMappingOrders.FirstOrDefault()?.PurchaseRequestDetail.Quantity ?? 0);
                        DateTime? expectedDate = x.ExpectedDelivery == null ? null : x.ExpectedDelivery.OrderBy(y => y.ExpectedDate).FirstOrDefault()?.ExpectedDate;
                        DateTime? importDate = x.ImportWarehouseProducts?.SelectMany(y => y.ImportWarehouseReceiptProducts).Where(z => z.ImportWarehouseReceipt.Status == 1)
                            .Select(y => y.ImportWarehouseReceipt).OrderBy(y => y.ImportDate).FirstOrDefault()?.ImportDate;
                        list.Add(new RptTienDoMuaHang()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            PurchaseOrderId = po.Id,
                            PurchaseOrderCode = po.Code,
                            PurchaseOrderDate = po.PurchaseDate,
                            ContractCode = po.ContractCode,
                            CurrencyCode = po.CurrencyCode,
                            PurchaseTypeId = po.PurchaseTypeId,
                            PurchaseTypeName = po.PurchaseType,
                            ProductCode = x.ProductCode,
                            ProductName = x.ProductName,
                            UnitType = x.UnitType,
                            UnitCode = x.UnitCode,
                            UnitName = x.UnitName,
                            Quantity = x.Quantity,
                            QuantityRequest = qtyRequest,
                            QuantityImport = qtyReceive,
                            ExpectedDate = expectedDate,
                            ImportDate = importDate,
                            ImportStatus = qtyReceive == 0 ? 0 : ((x.Quantity ?? 0) - qtyReceive <= 0 ? 2 : 1),
                            EmployeeCode = po.PurchaseEmployeeCode,
                            EmployeeName = po.PurchaseEmployeeName
                        });
                    }

                    _rptTienDoMuaHangRepository.Add(list);
                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }

        //Theo dõi đơn mua hàng
        public async Task<ValidationResult> Handle(RptLoadDataTDDMHCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _RptTheoDoiMuaHangRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _RptTheoDoiMuaHangRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("listProduct", report.ProductId ?? "");
                filterOrder.Add("listPurchaseType", report.PurchaseTypeId ?? "");
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("status", 2);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "");
                var listPoIds = purchaseOrders.Select(x => x.Id).ToList();
                var poDetails = await _purchaseProductRepository.GetByParentId(listPoIds, report.ProductId, "ImportWarehouse,ExpectedDelivery,PurchaseRequestDetail");

                if (poDetails.Count() > 0)
                {
                    List<RptTheoDoiMuaHang> list = new List<RptTheoDoiMuaHang>();
                    foreach (var x in poDetails)
                    {
                        var po = purchaseOrders.Where(p => p.Id == x.PurchaseOrderId).FirstOrDefault();

                        decimal qtyReceive = (decimal)(x.ImportWarehouseProducts?.SelectMany(y => y.ImportWarehouseReceiptProducts).Where(z => z.ImportWarehouseReceipt.Status == 1).Sum(z => z.QuantityImport) ?? 0);
                        decimal qtyRequest = (decimal)(x?.PurchaseRequestMappingOrders.FirstOrDefault()?.PurchaseRequestDetail.Quantity ?? 0);
                        DateTime? expectedDate = x.ExpectedDelivery == null ? null : x.ExpectedDelivery.OrderBy(y => y.ExpectedDate).FirstOrDefault()?.ExpectedDate;
                        DateTime? importDate = x.ImportWarehouseProducts?.SelectMany(y => y.ImportWarehouseReceiptProducts).Where(z => z.ImportWarehouseReceipt.Status == 1)
                            .Select(y => y.ImportWarehouseReceipt).OrderBy(y => y.ImportDate).FirstOrDefault()?.ImportDate;
                        list.Add(new RptTheoDoiMuaHang()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            PurchaseProductId = x.Id,
                            PurchaseOrderId = po.Id,
                            PurchaseOrderCode = po.Code,
                            PurchaseOrderDate = po.PurchaseDate,
                            ContractCode = po.ContractCode,
                            CurrencyCode = po.CurrencyCode,
                            PurchaseTypeId = po.PurchaseTypeId,
                            PurchaseTypeName = po.PurchaseType,
                            ProductCode = x.ProductCode,
                            ProductName = x.ProductName,
                            UnitType = x.UnitType,
                            UnitCode = x.UnitCode,
                            UnitName = x.UnitName,
                            Quantity = x.Quantity,
                            QuantityRequest = qtyRequest,
                            QuantityImport = qtyReceive,
                            UnitPrice = x.UnitPrice,
                            TotalAmount = x.TotalAmount,
                            ExpectedDate = expectedDate,
                            ImportDate = importDate,
                            PaymentStatus = po.PaymentStatus,
                            PurchaseEmployeeCode = po.PurchaseEmployeeCode,
                            PurchaseEmployeeName = po.PurchaseEmployeeName
                        });
                    }

                    _RptTheoDoiMuaHangRepository.Add(list);
                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }

        //TỔng hợp mua hàng theo mặt hàng và nhà cung cấp
        public async Task<ValidationResult> Handle(RptLoadDataTHMHTMHVNCCCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _rptThmhtheoMhvaNccRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _rptThmhtheoMhvaNccRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("listProduct", report.ProductId ?? "");
                filterOrder.Add("listVendor", report.VendorId ?? "");
                filterOrder.Add("listEmp", report.EmployeePurchaseId ?? "");
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("notWithOrder", true);
                filterOrder.Add("status", 2);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "");
                var listPoIds = purchaseOrders.Select(x => x.Id).ToList();
                var poDetails = await _purchaseProductRepository.GetByParentId(listPoIds, report.ProductId, "ReturnOrder,PurchaseDiscount");

                // lấy chi tiết trả hàng ko gắn với đơn mua hàng
                var returnDetailNotWithOrders = await _returnOrderRepository.Filter(filterOrder);
                // lấy chi tiết giảm giá ko gắn với đơn mua hàng
                var discountDetailNotWithOrders = await _purchaseDiscountRepository.Filter(filterOrder);

                if (poDetails.Count() > 0)
                {
                    List<RptThmhtheoMhvaNcc> list = new List<RptThmhtheoMhvaNcc>();
                    foreach (var x in poDetails)
                    {
                        var po = purchaseOrders.Where(p => p.Id == x.PurchaseOrderId).FirstOrDefault();
                        var discountAmountWithTax = x.PurchaseDiscountProducts?.Where(s => s.PurchaseDiscount.Status == 2).Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.PurchaseDiscount.Calculation, s.PurchaseDiscount.ExchangeRate));
                        var returnAmountWithTax = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.ReturnOrder.Calculation, s.ReturnOrder.ExchangeRate));
                        var exchange = RenderExchangeRate(po.Calculation, po.ExchangeRate);
                        list.Add(new RptThmhtheoMhvaNcc()
                        {
                            VendorId = po.VendorId,
                            VendorCode = po.VendorCode,
                            VendorName = po.VendorName,
                            ProductId = x.ProductId,
                            ProductCode = x.ProductCode,
                            ProductName = x.ProductName,
                            UnitType = x.UnitType,
                            UnitCode = x.UnitCode,
                            UnitName = x.UnitName,
                            Quantity = x.Quantity,
                            PurchaseAmount = x.Amount * exchange,
                            DiscountAmount = x.TotalDiscountAmount * exchange,
                            TaxAmount = x.AmountTax * exchange,
                            TotalAmountWithTax = x.TotalAmount * exchange,
                            ReturnQuantity = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => s.QuantityReturn),
                            ReturnAmountWithTax = (returnAmountWithTax ?? 0),
                            DiscountAmountWithTax = (discountAmountWithTax ?? 0),
                        });
                    }
                    var newlist = list.GroupBy(x => new
                    {
                        x.VendorId,
                        x.VendorCode,
                        x.VendorName,
                        x.ProductId,
                        x.ProductCode,
                        x.ProductName,
                        x.UnitType,
                        x.UnitCode,
                        x.UnitName,
                    }).Select(x =>
                    {
                        var returnAmountNotWithOrder = returnDetailNotWithOrders?.Where(y => y.ProductId == x.Key.ProductId && y.UnitCode == x.Key.UnitCode && y.VendorId == x.Key.VendorId)
                            .Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.Calculation, s.ExchangeRate));
                        var discountAmountNotWithOrder = discountDetailNotWithOrders?.Where(y => y.ProductId == x.Key.ProductId && y.UnitCode == x.Key.UnitCode && y.VendorId == x.Key.VendorId)
                            .Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.Calculation, s.ExchangeRate));
                        return new RptThmhtheoMhvaNcc()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            VendorId = x.Key.VendorId,
                            VendorCode = x.Key.VendorCode,
                            VendorName = x.Key.VendorName,
                            ProductId = x.Key.ProductId,
                            ProductCode = x.Key.ProductCode,
                            ProductName = x.Key.ProductName,
                            UnitType = x.Key.UnitType,
                            UnitCode = x.Key.UnitCode,
                            UnitName = x.Key.UnitName,
                            Quantity = x.Sum(y => y.Quantity),
                            PurchaseAmount = x.Sum(y => y.PurchaseAmount),
                            DiscountAmount = x.Sum(y => y.DiscountAmount),
                            TaxAmount = x.Sum(y => y.TaxAmount),
                            TotalAmountWithTax = x.Sum(y => y.TotalAmountWithTax),
                            ReturnQuantity = x.Sum(y => y.ReturnQuantity),
                            ReturnAmountWithTax = x.Sum(y => y.ReturnAmountWithTax) + (returnAmountNotWithOrder ?? 0),
                            DiscountAmountWithTax = x.Sum(y => y.DiscountAmountWithTax) + (discountAmountNotWithOrder ?? 0),
                            TotalAmount = x.Sum(y => y.TotalAmountWithTax ?? 0) - x.Sum(y => y.ReturnAmountWithTax ?? 0) - (returnAmountNotWithOrder ?? 0) - x.Sum(y => y.DiscountAmountWithTax ?? 0) - (discountAmountNotWithOrder ?? 0)
                        };
                    });
                    _rptThmhtheoMhvaNccRepository.Add(newlist);
                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }

        //Sổ chi tiết mua hàng
        public async Task<ValidationResult> Handle(RptLoadDataSCTMHCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _RptSoChiTietMuaHangRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _RptSoChiTietMuaHangRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("listVendor", report.VendorId ?? "");
                filterOrder.Add("listEmp", report.EmployeePurchaseId ?? "");
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("notWithOrder", true);
                filterOrder.Add("status", 2);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "");
                var listPoIds = purchaseOrders.Select(x => x.Id).ToList();
                var poDetails = await _purchaseProductRepository.GetByParentId(listPoIds, report.ProductId, "ReturnOrder,PurchaseDiscount");
                if (poDetails.Count() > 0)
                {
                    List<RptSoChiTietMuaHang> list = new List<RptSoChiTietMuaHang>();
                    foreach (var x in poDetails)
                    {
                        var po = purchaseOrders.Where(p => p.Id == x.PurchaseOrderId).FirstOrDefault();
                        var returnAMount = x.ReturnOrderProducts?
                            .Where(s => s.ReturnOrder.Status == 2)
                            .Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100));
                        var returnAMountExchange = x.ReturnOrderProducts?
                            .Where(s => s.ReturnOrder.Status == 2)
                            .Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.ReturnOrder.Calculation, s.ReturnOrder.ExchangeRate ?? 1));
                        var discountAmount = x.PurchaseDiscountProducts?
                            .Where(s => s.PurchaseDiscount.Status == 2)
                            .Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100));
                        var discountAmountExchange = x.PurchaseDiscountProducts?
                            .Where(s => s.PurchaseDiscount.Status == 2)
                            .Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.PurchaseDiscount.Calculation, s.PurchaseDiscount.ExchangeRate ?? 1));
                        list.Add(new RptSoChiTietMuaHang()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            ContractCode = po.ContractCode,
                            PurchaseOrderId = po.Id,
                            PurchaseOrderCode = po.Code,
                            PurchaseOrderDate = po.PurchaseDate,
                            VendorCode = po.VendorCode,
                            VendorName = po.VendorName,
                            ProductCode = x.ProductCode,
                            ProductName = x.ProductName,
                            UnitCode = x.UnitCode,
                            UnitName = x.UnitName,
                            UnitPrice = x.UnitPrice,
                            Quantity = x.Quantity,
                            DiscountAmount = x.TotalDiscountAmount,
                            TaxRate = x.TaxRate,
                            ReturnQuantity = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => s.QuantityReturn),
                            ReturnAmount = (returnAMount ?? 0),
                            ReturnAmountExchange = (returnAMountExchange ?? 0),
                            DiscountValue = (discountAmount ?? 0),
                            DiscountValueExchange = (discountAmountExchange ?? 0),
                            ExchangeRate = po.ExchangeRate ?? 1,
                            Calculation = po.Calculation,
                            CurrencyCode = po.CurrencyCode,
                            PurchaseEmployeeCode = po.PurchaseEmployeeCode,
                            PurchaseEmployeeName = po.PurchaseEmployeeName
                        });
                    }
                    _RptSoChiTietMuaHangRepository.Add(list);
                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }
        //Tổng hợp đề nghị tạm ứng theo đơn hàng
        public async Task<ValidationResult> Handle(RptLoadDataTHDNTUTDHCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _RptTongHopDNTUTheoDonHangRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _RptTongHopDNTUTheoDonHangRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("listVendor", report.VendorId ?? "");
                filterOrder.Add("listEmp", report.EmployeePurchaseId ?? "");
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("notWithOrder", true);
                filterOrder.Add("status", 2);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "PurchaseDiscount,ReturnOrder,AdvanceRequest");
                if (purchaseOrders.Count() > 0)
                {
                    List<RptTongHopDNTUTheoDonHang> list = new List<RptTongHopDNTUTheoDonHang>();
                    foreach (var x in purchaseOrders)
                    {
                        var orderAmount = x.PurchaseProducts.Sum(s => s.TotalAmount ?? 0);
                        var discountAmount = x.PurchaseDiscounts?.Where(y => y.Status == 2)
                                .Sum(y => y.PurchaseDiscountProducts?.Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(y.Calculation, y.ExchangeRate)));
                        var returnAmount = x.PurchaseProducts?.Sum(y => y.ReturnOrderProducts?.Where(z => z.ReturnOrder.Status == 2)?.Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.ReturnOrder.Calculation, s.ReturnOrder.ExchangeRate)));
                        var totalAmount = orderAmount - (discountAmount ?? 0) - (returnAmount ?? 0);
                        var advanceRequestDetails = x.AdvanceRequestDetails.Where(x => x.AdvanceRequest.Type == 0).ToList();
                        if (advanceRequestDetails.Count > 0)
                        {
                            foreach (var adv in advanceRequestDetails)
                            {
                                var advanceRequest = adv.AdvanceRequest;
                                decimal? requestAmount = advanceRequest.Status == 2 ? (adv.RequestAmount ?? 0) * RenderExchangeRate(advanceRequest.Calculation, advanceRequest.ExchangeRate) : 0;
                                list.Add(new RptTongHopDNTUTheoDonHang()
                                {
                                    Id = Guid.NewGuid(),
                                    ReportId = report.Id,
                                    PurchaseOrderId = x.Id,
                                    PurchaseOrderCode = x.Code,
                                    OrderAmount = orderAmount,
                                    DiscountAmount = discountAmount ?? 0,
                                    ReturnAmount = returnAmount ?? 0,
                                    TotalAmount = totalAmount,
                                    AdvanceAmount = requestAmount ?? 0,
                                    RemainingAmount = totalAmount - (requestAmount ?? 0),
                                    RequestId = advanceRequest?.Id,
                                    RequestCode = advanceRequest?.Code,
                                    RequestDate = advanceRequest?.RequestDate,
                                    VendorId = advanceRequest?.VendorId,
                                    VendorCode = advanceRequest?.VendorCode,
                                    VendorName = advanceRequest?.VendorName,
                                    ExpireDate = x.PaymentDate
                                });
                            }
                        }
                    }
                    _RptTongHopDNTUTheoDonHangRepository.Add(list);

                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }
        //Tình hình thực hiện đơn mua hàng
        public async Task<ValidationResult> Handle(RptLoadDataTHTHDMHCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _rptTinhHinhThucHienDMHRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _rptTinhHinhThucHienDMHRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("listCurrency", report.CurrencyCode.ToString() ?? "");
                filterOrder.Add("listVendor", report.VendorId ?? "");
                filterOrder.Add("listEmp", report.EmployeePurchaseId ?? "");
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("status", 2);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "");
                var listPoIds = purchaseOrders.Select(x => x.Id).ToList();
                var poDetails = await _purchaseProductRepository.GetByParentId(listPoIds, report.ProductId, "ImportWarehouse,PurchaseDiscount,ReturnOrder");

                if (poDetails.Count() > 0)
                {
                    List<RptTinhHinhThucHienDMH> list = new List<RptTinhHinhThucHienDMH>();
                    foreach (var x in poDetails)
                    {
                        var po = purchaseOrders.Where(p => p.Id == x.PurchaseOrderId).FirstOrDefault();
                        decimal quantity = (decimal)x.Quantity;
                        decimal qtyReceive = x.ImportWarehouseProducts?.SelectMany(y => y.ImportWarehouseReceiptProducts).Where(z => z.ImportWarehouseReceipt.Status == 1).Sum(z => z.QuantityImport) ?? 0;
                        decimal qtyReturn = (decimal)(x.ReturnOrderProducts?.Where(y => y.ReturnOrder.Status == 2).Sum(y => y.QuantityReturn) ?? 0);
                        decimal discountAmount = (decimal)(x.PurchaseDiscountProducts.Where(y => y.PurchaseDiscount.Status == 2).Sum(y => y.TotalAmount * RenderExchangeRate(y.PurchaseDiscount.Calculation, y.PurchaseDiscount.ExchangeRate)) ?? 0);
                        decimal exchange = RenderExchangeRate(po.Calculation, po.ExchangeRate);
                        decimal amountReturn = (decimal)(x.ReturnOrderProducts?.Where(y => y.ReturnOrder.Status == 2).Sum(y => y.TotalAmount) ?? 0);
                        decimal amount = (decimal)x.TotalAmount * exchange - discountAmount - amountReturn;
                        decimal amountRealizied = amount * qtyReceive / quantity;
                        decimal amountUnrealizied = amount - (amount * qtyReceive / quantity);

                        list.Add(new RptTinhHinhThucHienDMH()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            PurchaseOrderId = po.Id,
                            PurchaseOrderCode = po.Code,
                            PurchaseOrderDate = po.PurchaseDate,
                            VendorId = po.VendorId,
                            VendorCode = po.VendorCode,
                            VendorName = po.VendorName,
                            ContractCode = po.ContractCode,
                            ProductId = x.ProductId,
                            ProductCode = x.ProductCode,
                            ProductName = x.ProductName,
                            UnitType = x.UnitType,
                            UnitCode = x.UnitCode,
                            UnitName = x.UnitName,
                            CurrencyCode = po.CurrencyCode,
                            Calculation = po.Calculation,
                            ExchangeRate = po.ExchangeRate,
                            QuantityReturn = qtyReturn,
                            Quantity = quantity,
                            Amount = amount,
                            QuantityReceive = qtyReceive,
                            QuantityRemaining = quantity - qtyReturn - qtyReceive,
                            AmountRealizied = amountRealizied,
                            AmountUnrealizied = amountUnrealizied
                        });
                    }
                    _rptTinhHinhThucHienDMHRepository.Add(list);

                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }
        //Tình hình thực hiện hợp đồng
        public async Task<ValidationResult> Handle(RptLoadDataTHTHHDCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _rptTinhHinhThucHienHopDongRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _rptTinhHinhThucHienHopDongRepository.Remove(listdetail);
                }

                var filter = new Dictionary<string, object>();
                filter.Add("listCurrency", report.CurrencyCode.ToString() ?? "");
                filter.Add("listVendor", report.VendorId ?? "");
                filter.Add("listEmp", report.EmployeePurchaseId ?? "");
                filter.Add("fromDate", report.FromDate);
                filter.Add("toDate", report.ToDate);
                filter.Add("status", "1,2");

                var contracts = await _PurchaseContractRepository.Filter(filter, "Order,MappingOrder");
                var listIds = contracts?.Select(x => x.Id).ToList();
                var details = await _purchaseProductRepository.GetByParentId(listIds, report.ProductId, "");
                var mappingAll = contracts.SelectMany(x => x.OrderMappingContracts).ToList();
                var detailMappingAll = mappingAll?.SelectMany(x => JsonConvert.DeserializeObject<List<ListDetailOrderMappingContractDto>>(string.IsNullOrEmpty(x.Detail) ? "" : x.Detail)).ToList();
                var listOrderDetailAll = await _purchaseProductRepository.GetById(detailMappingAll?.Where(x => x?.OId != null).Select(x => (Guid)x?.OId).Distinct().ToList(), "ImportWarehouse");
                if (details.Count() > 0)
                {
                    List<RptTinhHinhThucHienHopDong> list = new List<RptTinhHinhThucHienHopDong>();
                    foreach (var x in details)
                    {
                        var pc = contracts.Where(p => p.Id == x.ContractId).FirstOrDefault();

                        var detailMapping = detailMappingAll.Where(y => y.CId == x.Id).ToList();

                        var orderDetail = listOrderDetailAll.Where(y => detailMapping.Select(z => z.OId).ToList().Contains(y.Id)).ToList();
                        //SL đã nhập kho
                        var qtyReceive = orderDetail.Sum(a => a.ImportWarehouseProducts?.SelectMany(y => y.ImportWarehouseReceiptProducts).Where(z => z.ImportWarehouseReceipt.Status == 1).Sum(y => y.QuantityImport) ?? 0);
                        //Giá trị đơn mua gắn với hợp đồng
                        var amountReceiveDetailOrder = orderDetail?.Select(a =>
                        {
                            //Sl đã tạo đơn mua
                            decimal qty = (decimal)(detailMapping.Where(y => y.OId == a.Id).FirstOrDefault()?.Qty ?? 0);
                            //Sl đã nhập kho
                            decimal qtyImport = (decimal)(a.ImportWarehouseProducts?.SelectMany(y => y.ImportWarehouseReceiptProducts).Where(z => z.ImportWarehouseReceipt.Status == 1).Sum(y => y.QuantityImport) ?? 0);
                            return qty == 0 ? 0 : (qtyImport * a.TotalAmount / qty);
                        }).Sum(s => s);

                        //Giá trị đã thực hiện khi tạo hợp đồng trước khi sử dụng phần mềm
                        var amountBefore = (pc.ValueImplemented ?? 0) * x.TotalAmount / details.Where(y => y.ContractId == pc.Id).Sum(s => s.TotalAmount);

                        list.Add(new RptTinhHinhThucHienHopDong()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            ContractDate = pc.SignDate,
                            ExpireDate = pc.DeliveryDate,
                            ContractId = pc.Id,
                            ContractCode = pc.Code,
                            VendorCode = pc.VendorCode,
                            VendorId = pc.VendorId,
                            VendorName = pc.VendorName,
                            ProductCode = x.ProductCode,
                            ProductId = x.ProductId,
                            ProductName = x.ProductName,
                            UnitCode = x.UnitCode,
                            UnitName = x.UnitName,
                            UnitType = x.UnitType,
                            Quantity = x.Quantity,
                            QuantityOrder = detailMapping?.Sum(y => y.Qty) ?? 0,
                            QuantityReceive = qtyReceive,
                            Amount = x.TotalAmount,
                            AmountRealizied = amountReceiveDetailOrder + amountBefore,
                            AmountUnrealizied = x.TotalAmount - amountReceiveDetailOrder - amountBefore,
                            StartDate = pc.StartDate,
                            EndDate = pc.EndDate,
                            CurrencyCode = pc.CurrencyCode,
                            Calculation = pc.Calculation,
                            ExchangeRate = pc.ExchangeRate
                        });
                    }
                    _rptTinhHinhThucHienHopDongRepository.Add(list);

                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }
        //Tổng hợp mua hàng theo mặt hàng
        public async Task<ValidationResult> Handle(RptLoadDataTHMHTMHCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _rptThmhtheoMhRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _rptThmhtheoMhRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("notWithOrder", true);
                filterOrder.Add("status", 2);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "");
                var listPoIds = purchaseOrders.Select(x => x.Id).ToList();
                var poDetails = await _purchaseProductRepository.GetByParentId(listPoIds, report.ProductId, "ReturnOrder,PurchaseDiscount");

                // lấy chi tiết trả hàng ko gắn với đơn mua hàng
                var returnDetailNotWithOrders = await _returnOrderRepository.Filter(filterOrder);
                // lấy chi tiết giảm giá ko gắn với đơn mua hàng
                var discountDetailNotWithOrders = await _purchaseDiscountRepository.Filter(filterOrder);
                if (poDetails.Count() > 0)
                {
                    List<RptThmhtheoMh> list = new List<RptThmhtheoMh>();
                    foreach (var x in poDetails)
                    {
                        var po = purchaseOrders.Where(p => p.Id == x.PurchaseOrderId).FirstOrDefault();
                        var exchange = RenderExchangeRate(po.Calculation, po.ExchangeRate);
                        list.Add(new RptThmhtheoMh()
                        {
                            ProductId = x.ProductId,
                            ProductCode = x.ProductCode,
                            ProductName = x.ProductName,
                            UnitType = x.UnitType,
                            UnitCode = x.UnitCode,
                            UnitName = x.UnitName,
                            Quantity = x.Quantity,
                            PurchaseAmount = x.Amount * exchange,
                            DiscountAmount = x.TotalDiscountAmount * exchange,
                            TaxAmount = x.AmountTax * exchange,
                            TotalAmountWithTax = x.TotalAmount * exchange,
                            ReturnQuantity = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => s.QuantityReturn ?? 0),
                            ReturnAmountWithTax = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.ReturnOrder.Calculation, s.ReturnOrder.ExchangeRate)),
                            DiscountAmountWithTax = x.PurchaseDiscountProducts?.Where(s => s.PurchaseDiscount.Status == 2).Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.PurchaseDiscount.Calculation, s.PurchaseDiscount.ExchangeRate)),
                        });
                    }
                    var newlist = list.GroupBy(x => new
                    {
                        x.ProductId,
                        x.ProductCode,
                        x.ProductName,
                        x.UnitType,
                        x.UnitCode,
                        x.UnitName
                    }).Select(x =>
                    {
                        var returnAmountNotWithOrder = returnDetailNotWithOrders?.Where(y => y.ProductId == x.Key.ProductId && y.UnitCode == x.Key.UnitCode)
                            .Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.Calculation, s.ExchangeRate));
                        var discountAmountNotWithOrder = discountDetailNotWithOrders?.Where(y => y.ProductId == x.Key.ProductId && y.UnitCode == x.Key.UnitCode)
                            .Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.Calculation, s.ExchangeRate));

                        return new RptThmhtheoMh()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            ProductId = x.Key.ProductId,
                            ProductCode = x.Key.ProductCode,
                            ProductName = x.Key.ProductName,
                            UnitType = x.Key.UnitType,
                            UnitCode = x.Key.UnitCode,
                            UnitName = x.Key.UnitName,
                            Quantity = x.Sum(y => y.Quantity),
                            PurchaseAmount = x.Sum(y => y.PurchaseAmount),
                            DiscountAmount = x.Sum(y => y.DiscountAmount),
                            TaxAmount = x.Sum(y => y.TaxAmount),
                            TotalAmountWithTax = x.Sum(y => y.TotalAmountWithTax),
                            ReturnQuantity = x.Sum(y => y.ReturnQuantity),
                            ReturnAmountWithTax = x.Sum(y => y.ReturnAmountWithTax ?? 0) + (returnAmountNotWithOrder ?? 0),
                            DiscountAmountWithTax = x.Sum(y => y.DiscountAmountWithTax ?? 0) + (discountAmountNotWithOrder ?? 0),
                            TotalAmount = x.Sum(y => y.TotalAmountWithTax ?? 0) - x.Sum(y => y.ReturnAmountWithTax ?? 0) - (returnAmountNotWithOrder ?? 0) - x.Sum(y => y.DiscountAmountWithTax ?? 0) - (discountAmountNotWithOrder ?? 0)
                        };
                    });
                    _rptThmhtheoMhRepository.Add(newlist);
                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }
        //Theo dõi mua theo nhà cung cấp
        public async Task<ValidationResult> Handle(RptLoadDataTHMHTNCCCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _rptThmhtheoNccRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _rptThmhtheoNccRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("listVendor", report.VendorId ?? "");
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("status", 2);
                filterOrder.Add("notWithOrder", true);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "");
                var listPoIds = purchaseOrders.Select(x => x.Id).ToList();
                var poDetails = await _purchaseProductRepository.GetByParentId(listPoIds, report.ProductId, "ReturnOrder,PurchaseDiscount");

                // lấy chi tiết trả hàng ko gắn với đơn mua hàng
                var returnDetailNotWithOrders = await _returnOrderRepository.Filter(filterOrder);
                // lấy chi tiết giảm giá ko gắn với đơn mua hàng
                var discountDetailNotWithOrders = await _purchaseDiscountRepository.Filter(filterOrder);

                if (poDetails.Count() > 0)
                {
                    List<RptThmhtheoNcc> list = new List<RptThmhtheoNcc>();
                    foreach (var x in poDetails)
                    {
                        var po = purchaseOrders.Where(p => p.Id == x.PurchaseOrderId).FirstOrDefault();
                        list.Add(new RptThmhtheoNcc()
                        {
                            VendorId = po.VendorId,
                            VendorCode = po.VendorCode,
                            VendorName = po.VendorName,
                            Quantity = x.Quantity,
                            PurchaseAmount = x.Amount * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            DiscountAmount = x.TotalDiscountAmount * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            TaxAmount = x.AmountTax * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            TotalAmountWithTax = x.TotalAmount * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            ReturnQuantity = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => s.QuantityReturn ?? 0),
                            ReturnAmountWithTax = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.ReturnOrder.Calculation, s.ReturnOrder.ExchangeRate)),
                            DiscountAmountWithTax = x.PurchaseDiscountProducts?.Where(s => s.PurchaseDiscount.Status == 2).Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.PurchaseDiscount.Calculation, s.PurchaseDiscount.ExchangeRate)),
                        });
                    }
                    var newlist = list.GroupBy(x => new
                    {
                        x.VendorId,
                        x.VendorCode,
                        x.VendorName
                    }).Select(x =>
                    {
                        var returnAmountNotWithOrder = returnDetailNotWithOrders?.Where(y => y.VendorId == x.Key.VendorId)
                            .Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.Calculation, s.ExchangeRate));
                        var discountAmountNotWithOrder = discountDetailNotWithOrders?.Where(y => y.VendorId == x.Key.VendorId)
                            .Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.Calculation, s.ExchangeRate));

                        return new RptThmhtheoNcc()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            VendorId = x.Key.VendorId,
                            VendorCode = x.Key.VendorCode,
                            VendorName = x.Key.VendorName,
                            Quantity = x.Sum(y => y.Quantity),
                            PurchaseAmount = x.Sum(y => y.PurchaseAmount),
                            DiscountAmount = x.Sum(y => y.DiscountAmount),
                            TaxAmount = x.Sum(y => y.TaxAmount),
                            TotalAmountWithTax = x.Sum(y => y.TotalAmountWithTax),
                            ReturnQuantity = x.Sum(y => y.ReturnQuantity),
                            ReturnAmountWithTax = x.Sum(y => y.ReturnAmountWithTax ?? 0) + (returnAmountNotWithOrder ?? 0),
                            DiscountAmountWithTax = x.Sum(y => y.DiscountAmountWithTax ?? 0) + (discountAmountNotWithOrder ?? 0),
                            TotalAmount = x.Sum(y => y.TotalAmountWithTax ?? 0) - x.Sum(y => y.ReturnAmountWithTax ?? 0) - (returnAmountNotWithOrder ?? 0) - x.Sum(y => y.DiscountAmountWithTax ?? 0) - (discountAmountNotWithOrder ?? 0)
                        };
                    });
                    _rptThmhtheoNccRepository.Add(newlist);

                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }
        //Theo dõi mua theo mặt hàng và nhân viên
        public async Task<ValidationResult> Handle(RptLoadDataTHMHTMHVNVCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _RptThmutheoMhvaNvRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _RptThmutheoMhvaNvRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("listEmp", report.EmployeePurchaseId ?? "");
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("status", 2);
                filterOrder.Add("notWithOrder", true);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "");
                var listPoIds = purchaseOrders.Select(x => x.Id).ToList();
                var poDetails = await _purchaseProductRepository.GetByParentId(listPoIds, report.ProductId, "ReturnOrder,PurchaseDiscount");
                // lấy chi tiết trả hàng ko gắn với đơn mua hàng
                var returnDetailNotWithOrders = await _returnOrderRepository.Filter(filterOrder);
                // lấy chi tiết giảm giá ko gắn với đơn mua hàng
                var discountDetailNotWithOrders = await _purchaseDiscountRepository.Filter(filterOrder);

                if (poDetails.Count() > 0)
                {
                    List<RptThmutheoMhvaNv> list = new List<RptThmutheoMhvaNv>();
                    foreach (var x in poDetails)
                    {
                        var po = purchaseOrders.Where(p => p.Id == x.PurchaseOrderId).FirstOrDefault();
                        list.Add(new RptThmutheoMhvaNv()
                        {
                            EmployeeId = po?.PurchaseEmployeeId,
                            EmployeeCode = po?.PurchaseEmployeeCode,
                            EmployeeName = po?.PurchaseEmployeeName,
                            ProductId = x.ProductId,
                            ProductCode = x.ProductCode,
                            ProductName = x.ProductName,
                            UnitName = x.UnitName,
                            UnitCode = x.UnitCode,
                            Quantity = x.Quantity,
                            PurchaseAmount = x.Amount * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            DiscountAmount = x.TotalDiscountAmount * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            TaxAmount = x.AmountTax * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            TotalAmountWithTax = x.TotalAmount * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            ReturnQuantity = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => s.QuantityReturn ?? 0),
                            ReturnAmountWithTax = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.ReturnOrder.Calculation, s.ReturnOrder.ExchangeRate)),
                            DiscountAmountWithTax = x.PurchaseDiscountProducts?.Where(s => s.PurchaseDiscount.Status == 2).Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.PurchaseDiscount.Calculation, s.PurchaseDiscount.ExchangeRate)),
                        });
                    }
                    var newlist = list.GroupBy(x => new
                    {
                        x.EmployeeId,
                        x.EmployeeCode,
                        x.EmployeeName,
                        x.ProductId,
                        x.ProductCode,
                        x.ProductName,
                        x.UnitName,
                        x.UnitCode,
                        x.UnitType
                    }).Select(x =>
                    {
                        var returnAmountNotWithOrder = returnDetailNotWithOrders?.Where(y => y.ProductId == x.Key.ProductId && y.UnitCode == x.Key.UnitCode && y.EmployeeId == x.Key.EmployeeId)
                            .Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.Calculation, s.ExchangeRate));
                        var discountAmountNotWithOrder = discountDetailNotWithOrders?.Where(y => y.ProductId == x.Key.ProductId && y.UnitCode == x.Key.UnitCode && y.EmployeeId == x.Key.EmployeeId)
                            .Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.Calculation, s.ExchangeRate));

                        return new RptThmutheoMhvaNv()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            EmployeeId = x.Key.EmployeeId,
                            EmployeeCode = x.Key.EmployeeCode,
                            EmployeeName = x.Key.EmployeeName,
                            ProductId = x.Key.ProductId,
                            ProductCode = x.Key.ProductCode,
                            ProductName = x.Key.ProductName,
                            UnitName = x.Key.UnitName,
                            UnitCode = x.Key.UnitCode,
                            UnitType = x.Key.UnitType,
                            Quantity = x.Sum(y => y.Quantity),
                            PurchaseAmount = x.Sum(y => y.PurchaseAmount),
                            DiscountAmount = x.Sum(y => y.DiscountAmount),
                            TaxAmount = x.Sum(y => y.TaxAmount),
                            TotalAmountWithTax = x.Sum(y => y.TotalAmountWithTax),
                            ReturnQuantity = x.Sum(y => y.ReturnQuantity),
                            ReturnAmountWithTax = x.Sum(y => y.ReturnAmountWithTax ?? 0) + (returnAmountNotWithOrder ?? 0),
                            DiscountAmountWithTax = x.Sum(y => y.DiscountAmountWithTax ?? 0) + (discountAmountNotWithOrder ?? 0),
                            TotalAmount = x.Sum(y => y.TotalAmountWithTax ?? 0) - x.Sum(y => y.ReturnAmountWithTax ?? 0) - (returnAmountNotWithOrder ?? 0) - x.Sum(y => y.DiscountAmountWithTax ?? 0) - (discountAmountNotWithOrder ?? 0)
                        };
                    });
                    _RptThmutheoMhvaNvRepository.Add(newlist);

                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }
        //Theo dõi tiến độ thanh toán đơn hàng
        public async Task<ValidationResult> Handle(RptLoadDataTDTDTTDHCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _rptTheoDoiTienDoTTDHRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _rptTheoDoiTienDoTTDHRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("listVendor", report.VendorId ?? "");
                filterOrder.Add("listEmpl", report.EmployeePurchaseId ?? "");
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("notWithOrder", true);
                filterOrder.Add("status", 2);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "PurchaseDiscount,AdvanceRequest,PaymentRequest");

                // lấy chi tiết trả hàng ko gắn với đơn mua hàng
                var returnDetailNotWithOrders = await _returnOrderRepository.Filter(filterOrder);
                // lấy chi tiết giảm giá ko gắn với đơn mua hàng
                var discountDetailNotWithOrders = await _purchaseDiscountRepository.Filter(filterOrder);

                if (purchaseOrders.Count() > 0)
                {
                    var listPoIds = purchaseOrders.Select(x => x.Id).ToList();
                    var poDetails = await _purchaseProductRepository.GetByParentId(listPoIds, "", "ReturnOrder");
                    var listPaymentInfo = await _paymentInfomationRepository.GetByListRecordId(purchaseOrders.Select(x => x.Id).ToList());

                    List<RptTheoDoiTienDoTTDH> list = new List<RptTheoDoiTienDoTTDH>();
                    foreach (var x in purchaseOrders)
                    {
                        var listDetail = poDetails.Where(d => d.PurchaseOrderId == x.Id).ToList();
                        decimal? purchaseAmount = listDetail?.Sum(s => (s.TotalAmount ?? 0) * RenderExchangeRate(x.Calculation, x.ExchangeRate));
                        decimal? discount = x.PurchaseDiscounts?.Where(y => y.Status == 2).Select(y => new
                        {
                            Amount = (decimal)(y.PurchaseDiscountProducts?.Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100)) * RenderExchangeRate(y.Calculation, y.ExchangeRate))
                        }).Sum(s => s.Amount);
                        decimal? returnAmount = listDetail.Select(y => new
                        {
                            Amount = y.ReturnOrderProducts.Where(z => z.ReturnOrder.Status == 2).Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * RenderExchangeRate(s.ReturnOrder.Calculation, s.ReturnOrder.ExchangeRate))
                        }).Sum(s => s.Amount);
                        decimal? requestAdvance = x.AdvanceRequestDetails.Where(y => y.AdvanceRequest.Status == 2 && y.AdvanceRequest.Type == 0).Sum(s => s.RequestAmount * RenderExchangeRate(s.AdvanceRequest.Calculation, s.AdvanceRequest.ExchangeRate));
                        decimal? requestPayment = x.AdvanceRequestDetails.Where(y => y.AdvanceRequest.Status == 2 && y.AdvanceRequest.Type == 1).Sum(s => s.RequestAmount * RenderExchangeRate(s.AdvanceRequest.Calculation, s.AdvanceRequest.ExchangeRate));

                        decimal? paidAmount = listPaymentInfo?.Where(y => y.RecordId == x.Id && y.Status == 2 && (y.Type == 1 || y.Type == 2 || y.Type == 3)).Sum(s => s.Amount * RenderExchangeRate(s.Calculation, s.ExchangeRate));
                        decimal? refundAmount = listPaymentInfo?.Where(y => y.RecordId == x.Id && y.Status == 2 && (y.Type == 4 || y.Type == 5)).Sum(s => s.Amount * RenderExchangeRate(s.Calculation, s.ExchangeRate));
                        var total = (purchaseAmount ?? 0) - (discount ?? 0) - (returnAmount ?? 0);
                        var remain = (purchaseAmount ?? 0) - (discount ?? 0) - (returnAmount ?? 0) - (paidAmount ?? 0) + (refundAmount ?? 0);

                        list.Add(new RptTheoDoiTienDoTTDH()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            PurchaseOrderId = x.Id,
                            PurchaseOrderCode = x.Code,
                            PurchaseOrderDate = x.PurchaseDate,
                            VendorId = x.VendorId,
                            VendorCode = x.VendorCode,
                            VendorName = x.VendorName,
                            ContractId = x.ContractId,
                            CurrencyCode = x.CurrencyCode,
                            ExchangeRate = x.ExchangeRate,
                            PurchaseEmployeeCode = x.PurchaseEmployeeCode,
                            PurchaseEmployeeName = x.PurchaseEmployeeName,
                            ContractCode = x.ContractCode,
                            PaymentDate = x.PaymentDate,
                            PurchaseAmount = purchaseAmount ?? 0,
                            DiscountAmount = discount ?? 0,
                            ReturnAmount = returnAmount ?? 0,
                            TotalAmount = total,
                            RequestAmount = (requestPayment ?? 0) + (requestAdvance ?? 0),
                            PaidAmount = paidAmount ?? 0,
                            RefundAmount = refundAmount ?? 0,
                            RemainingAmount = remain,
                            PaymentStatus = (paidAmount ?? 0) == 0 ? 0 : remain <= 0 ? 2 : 1,
                        });
                    };
                    _rptTheoDoiTienDoTTDHRepository.Add(list);
                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }
        //mua hàng theo loại đơn
        public async Task<ValidationResult> Handle(RptLoadDataMHTLDCommand request, CancellationToken cancellationToken)
        {
            var report = request.Report;
            try
            {
                var listdetail = await _rptMuaHangTheoLoaiDonRepository.GetByParentId(report.Id);
                if (listdetail.Count() > 0)
                {
                    _rptMuaHangTheoLoaiDonRepository.Remove(listdetail);
                }

                var filterOrder = new Dictionary<string, object>();
                filterOrder.Add("listPurchaseType", report.PurchaseTypeId ?? "");
                filterOrder.Add("listEmpl", report.EmployeePurchaseId ?? "");
                filterOrder.Add("fromDate", report.FromDate);
                filterOrder.Add("toDate", report.ToDate);
                filterOrder.Add("status", 2);
                filterOrder.Add("notWithOrder", true);

                var purchaseOrders = await _purchaseOrderRepository.Filter(filterOrder, "");
                var listPoIds = purchaseOrders.Select(x => x.Id).ToList();
                var poDetails = await _purchaseProductRepository.GetByParentId(listPoIds, report.ProductId, "ReturnOrder,PurchaseDiscount");

                if (poDetails.Count() > 0)
                {
                    List<RptMuaHangTheoLoaiDon> list = new List<RptMuaHangTheoLoaiDon>();
                    foreach (var x in poDetails)
                    {
                        var po = purchaseOrders.Where(p => p.Id == x.PurchaseOrderId).FirstOrDefault();
                        var returnAmount = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => ((decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * (s.ReturnOrder.ExchangeRate ?? 1));
                        var discountAmount = x.PurchaseDiscountProducts?.Where(s => s.PurchaseDiscount.Status == 2).Sum(s => ((decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100) * (s.PurchaseDiscount.ExchangeRate ?? 1));
                        list.Add(new RptMuaHangTheoLoaiDon()
                        {
                            Id = Guid.NewGuid(),
                            ReportId = report.Id,
                            ProductId = x.ProductId,
                            ProductCode = x.ProductCode,
                            ProductName = x.ProductName,
                            UnitName = x.UnitName,
                            UnitCode = x.UnitCode,
                            UnitPrice = x.UnitPrice,
                            Quantity = x.Quantity,
                            Amount = x.Amount * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            DiscountAmount = x.TotalDiscountAmount * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            TaxAmount = x.AmountTax * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            TotalAmountWithTax = x.TotalAmount * RenderExchangeRate(po.Calculation, po.ExchangeRate),
                            ReturnQuantity = x.ReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2).Sum(s => s.QuantityReturn ?? 0),
                            ReturnAmountWithTax = (returnAmount ?? 0),
                            DiscountAmountWithTax = (discountAmount ?? 0),
                            PurchaseOrderCode = po.Code,
                            PurchaseOrderId = po.Id,
                            PurchaseOrderDate = po.PurchaseDate,
                            PurchaseTypeId = po.PurchaseTypeId,
                            PurchaseTypeName = po.PurchaseType,
                            ContractCode = po.ContractCode,
                            VendorCode = po.VendorCode,
                            VendorId = po.VendorId,
                            VendorName = po.VendorName,
                            CurrencyCode = po.CurrencyCode,
                            Calculation = po.Calculation,
                            PurchaseEmployeeCode = po.PurchaseEmployeeCode,
                            PurchaseEmployeeName = po.PurchaseEmployeeName,
                            ExchangeRate = po.ExchangeRate
                        });
                    };
                    _rptMuaHangTheoLoaiDonRepository.Add(list);
                }
            }
            catch (Exception e)
            {
                report.Status = 2;
                report.LoadDate = DateTime.Now;
                _ReportRepository.Update(report);
                await Commit(_ReportRepository.UnitOfWork);
            }

            report.Status = 0;
            report.LoadDate = DateTime.Now;
            _ReportRepository.Update(report);
            return await Commit(_ReportRepository.UnitOfWork);
        }


        public async Task<ValidationResult> Handle(ReportAddCommand request, CancellationToken cancellationToken)
        {
            var item = new Report
            {
                Id = request.Id,
                Name = request.Name,
                ReportTypeId = request.ReportTypeId,
                ContractTypeName = request.ContractTypeName,
                ContractTypeId = request.ContractTypeId,
                PurchaseTypeName = request.PurchaseTypeName,
                PurchaseTypeId = request.PurchaseTypeId,
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                VendorId = request.VendorId,
                VendorCode = request.VendorCode,
                VendorName = request.VendorName,
                EmployeePurchaseCode = request.EmployeePurchaseCode,
                EmployeePurchaseId = request.EmployeePurchaseId,
                EmployeePurchaseName = request.EmployeePurchaseName,
                CategoryRootId = request.CategoryRootId,
                CategoryRootName = request.CategoryRootName,
                ProductCode = request.ProductCode,
                ProductId = request.ProductId,
                ProductName = request.ProductName,
                CurrencyCode = request.CurrencyCode,
                Status = 0,
                CreatedBy = _contextUser.GetUserId(),
                CreatedDate = DateTime.Now,
                CreatedByName = _contextUser.UserClaims.FullName
            };

            _ReportRepository.Add(item);

            return await Commit(_ReportRepository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(ReportEditCommand request, CancellationToken cancellationToken)
        {
            var item = await _ReportRepository.GetById(request.Id);
            if (item != null)
            {
                item.Id = request.Id;
                item.Name = request.Name;
                item.ReportTypeId = request.ReportTypeId;
                item.ContractTypeName = request.ContractTypeName;
                item.ContractTypeId = request.ContractTypeId;
                item.PurchaseTypeName = request.PurchaseTypeName;
                item.PurchaseTypeId = request.PurchaseTypeId;
                item.FromDate = request.FromDate;
                item.ToDate = request.ToDate;
                item.VendorId = request.VendorId;
                item.VendorCode = request.VendorCode;
                item.VendorName = request.VendorName;
                item.EmployeePurchaseCode = request.EmployeePurchaseCode;
                item.EmployeePurchaseId = request.EmployeePurchaseId;
                item.EmployeePurchaseName = request.EmployeePurchaseName;
                item.CategoryRootId = request.CategoryRootId;
                item.CategoryRootName = request.CategoryRootName;
                item.ProductCode = request.ProductCode;
                item.ProductId = request.ProductId;
                item.ProductName = request.ProductName;
                item.CurrencyCode = request.CurrencyCode;
                item.UpdatedBy = _contextUser.GetUserId();
                item.UpdatedDate = DateTime.Now;
                item.UpdatedByName = _contextUser.UserClaims.FullName;

                _ReportRepository.Update(item);
            }

            return await Commit(_ReportRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ReportDeleteCommand request, CancellationToken cancellationToken)
        {
            var item = new Report
            {
                Id = request.Id
            };

            _ReportRepository.Remove(item);
            return await Commit(_ReportRepository.UnitOfWork);
        }
    }
}
