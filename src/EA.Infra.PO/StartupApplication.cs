using EA.Infra.PO.Context;
using EA.Infra.PO.EventSourcing;
using EA.Infra.PO.Repository.EventSourcing;
using EA.NetDevPack.Events;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EA.NetDevPack;
using EA.NetDevPack.Mediator;
using EA.Infra.PO.Consul;
using EA.NetDevPack.Context;
using EA.Infra.PO.Repository;
using EA.Domain.PO.Interfaces;
using Flurl.Http.Configuration;
using EA.Infra.WMS.Context;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.Domain.po.Interfaces;
using EA.Infra.po.Repository;
using EA.Domain.WMS.Interfaces;

namespace EA.Infra.PO
{
    public class StartupApplication : IStartupApplication
    {
        public int Priority => 2;
        public bool BeforeConfigure => true;

        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddConsul(configuration);
            //services.AddDbContext<SqlCoreContext>(options =>options.UseSqlServer(configuration.GetConnectionString("CoreConnection")));
            var connectionStringPlaceHolder = configuration.GetConnectionString("POConnection");

            services.AddDbContext<SqlCoreContext>((serviceProvider, dbContextBuilder) =>
            {
                var context = serviceProvider.GetRequiredService<IContextUser>();
                var connectionString = connectionStringPlaceHolder
                    .Replace("{data_zone}", context.Data_Zone)
                    .Replace("{data}", context.Data);

                dbContextBuilder.UseSqlServer(connectionString, options =>
                {
                    options.CommandTimeout(600); // 10 phút
                });
            });

            var connectionEventPlaceHolder = configuration.GetConnectionString("POEventConnection");

            services.AddDbContext<EventStoreSqlContext>((serviceProvider, dbContextBuilder) =>
            {
                var context = serviceProvider.GetRequiredService<IContextUser>();
                var connectionString = connectionEventPlaceHolder
                    .Replace("{data_zone}", context.Data_Zone)
                    .Replace("{data}", context.Data);

                dbContextBuilder.UseSqlServer(connectionString, options =>
                {
                    options.CommandTimeout(600); // 10 phút
                });
            });
            services.AddSingleton<IFlurlClientFactory, PerBaseUrlFlurlClientFactory>();
            services.AddSingleton<MasterApiContext>();
            services.AddSingleton<WmsApiContext>();
            services.AddSingleton<PimApiContext>();
            services.AddSingleton<SOApiContext>();
            services.AddSingleton<HrmApiContext>();
            services.AddSingleton<CoreApiContext>();

            services.AddScoped<Publisher>();
            services.AddScoped<IMediatorHandler, EA.Infra.PO.Bus.MediatorHandler>();
            services.AddScoped<IEventStoreRepository, EventStoreSqlRepository>();
            services.AddScoped<IEventStore, SqlEventStore>();
            services.AddScoped<EventStoreSqlContext>();
            // Infra - Data

            services.AddScoped<ICoreRepository, CoreRepository>();
            services.AddScoped<IWorkflowRepository, WorkflowRepository>();
            services.AddScoped<IRequestAquoteRepository, RequestAquoteRepository>();
            services.AddScoped<IRequestAquoteProductRepository, RequestAquoteProductRepository>();
            services.AddScoped<IOrderMappingContractRepository, OrderMappingContractRepository>();
            services.AddScoped<IBankRepository, BankRepository>();
            services.AddScoped<ITermsRepository, TermsRepository>();
            services.AddScoped<IContractTypeRepository, ContractTypeRepository>();
            services.AddScoped<IDeliveryMethodRepository, DeliveryMethodRepository>();
            services.AddScoped<IPaymentTermDetailRepository, PaymentTermDetailRepository>();
            services.AddScoped<IPaymentTermRepository, PaymentTermRepository>();
            services.AddScoped<IGroupVendorRepository, GroupVendorRepository>();
            services.AddScoped<IPriceListRepository, PriceListRepository>();
            services.AddScoped<IPriceListDetailRepository, PriceListDetailRepository>();
            services.AddScoped<IVendorRepository, VendorRepository>();
            services.AddScoped<IOrganizationInfoRepository, OrganizationInfoRepository>();
            services.AddScoped<ICountryRepository, CountryRepository>();
            services.AddScoped<ICatalogRepository, CatalogRepository>();
            services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();
            services.AddScoped<IPurchaseRequestRepository, PurchaseRequestRepository>();
            services.AddScoped<IPurchaseRequestMappingOrderRepository, PurchaseRequestMappingOrderRepository>();
            services.AddScoped<IPurchaseRequestDetailRepository, PurchaseRequestDetailRepository>();
            services.AddScoped<IStateProvinceRepository, StateProvinceRepository>();
            services.AddScoped<IDistrictRepository, DistrictRepository>();
            services.AddScoped<IWardRepository, WardRepository>();
            services.AddScoped<IPurchaseContractRepository, PurchaseContractRepository>();
            services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
            services.AddScoped<IPurchaseOrderServiceAddRepository, PurchaseOrderServiceAddRepository>();
            services.AddScoped<IPurchaseProductRepository, PurchaseProductRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IGroupEmployeeMappingRepository, GroupEmployeeMappingRepository>();
            services.AddScoped<IGroupEmployeeRepository, GroupEmployeeRepository>();
            services.AddScoped<IUnitRepository, UnitRepository>();
            services.AddScoped<ISyntaxCodeRepository, SyntaxCodeRepository>();
            services.AddScoped<IPurchaseTypeRepository, PurchaseTypeRepository>();
            services.AddScoped<IServiceAddRepository, ServiceAddRepository>();
            services.AddScoped<IShippingMethodRepository, ShippingMethodRepository>();
            services.AddScoped<IStatusRepository, StatusRepository>();
            services.AddScoped<ITaxCategoryRepository, TaxCategoryRepository>();
            services.AddScoped<IVendorAddressRepository, VendorAddressRepository>();
            services.AddScoped<IVendorContactRepository, VendorContactRepository>();
            services.AddScoped<IReturnOrderRepository, ReturnOrderRepository>();
            services.AddScoped<IReturnOrderProductRepository, ReturnOrderProductRepository>();
            services.AddScoped<IImportWarehouseRepository, ImportWarehouseRepository>();
            services.AddScoped<IImportWarehouseProductRepository, ImportWarehouseProductRepository>();
            services.AddScoped<IReasonImportRepository, ReasonImportRepository>();
            services.AddScoped<IReasonReturnRepository, ReasonReturnRepository>();
            services.AddScoped<IPaymentRequestRepository, PaymentRequestRepository>();
            services.AddScoped<IPaymentRequestDetailRepository, PaymentRequestDetailRepository>();
            services.AddScoped<IPOContextProcedures, POContextProcedures>();
            services.AddScoped<IWmsRepository, WmsRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IWareHouseRepository, WareHouseRepository>();
            services.AddScoped<IReportRepository, ReportRepository>();
            services.AddScoped<IOrderInvoiceRepository, OrderInvoiceRepository>();
            services.AddScoped<IOrderPaidRepository, OrderPaidRepository>();
            services.AddScoped<IVendorBankRepository, VendorBankRepository>();
            services.AddScoped<IExpectedDeliveryRepository, ExpectedDeliveryRepository>();
            services.AddScoped<IAdvanceRequestRepository, AdvanceRequestRepository>();
            services.AddScoped<IAdvanceRequestDetailRepository, AdvanceRequestDetailRepository>();
            services.AddScoped<IAdvanceRequestAttachRepository, AdvanceRequestAttachRepository>();
            services.AddScoped<IAdvanceRequestDeductionRepository, AdvanceRequestDeductionRepository>();
            services.AddScoped<IAdvanceRequestInvoiceRepository, AdvanceRequestInvoiceRepository>();
            services.AddScoped<IAdvanceReimbursementRepository, AdvanceReimbursementRepository>();
            services.AddScoped<IAdvanceReimbursementDetailRepository, AdvanceReimbursementDetailRepository>();
            services.AddScoped<ISORepository, SORepository>();
            services.AddScoped<IRptSoChiTietMuaHangRepository, RptSoChiTietMuaHangRepository>();
            services.AddScoped<IRptThmhtheoMhvaNccRepository, RptThmhtheoMhvaNccRepository>();
            services.AddScoped<IRptThmhtheoMhRepository, RptThmhtheoMhRepository>();
            services.AddScoped<IRptThmhtheoNccRepository, RptThmhtheoNccRepository>();
            services.AddScoped<IRptThmutheoMhvaNvRepository, RptThmutheoMhvaNvRepository>();
            services.AddScoped<IRptMuaHangTheoLoaiDonRepository, RptMuaHangTheoLoaiDonRepository>();
            services.AddScoped<IPurchaseDiscountRepository, PurchaseDiscountRepository>();
            services.AddScoped<IPurchaseDiscountProductRepository, PurchaseDiscountProductRepository>();
            services.AddScoped<IRptTheoDoiTienDoTTDHRepository, RptTheoDoiTienDoTTDHRepository>();
            services.AddScoped<IPaymentInfomationRepository, PaymentInfomationRepository>();
            services.AddScoped<IImportWarehouseReceiptRepository, ImportWarehouseReceiptRepository>();
            services.AddScoped<IImportWarehouseReceiptProductRepository, ImportWarehouseReceiptProductRepository>();
            services.AddScoped<IRptTinhHinhThucHienDMHRepository, RptTinhHinhThucHienDMHRepository>();
            services.AddScoped<IRptTinhHinhThucHienHopDongRepository, RptTinhHinhThucHienHopDongRepository>();
            services.AddScoped<IRptTongHopDNTUTheoDonHangRepository, RptTongHopDNTUTheoDonHangRepository>();
            services.AddScoped<IRptTheoDoiMuaHangRepository, RptTheoDoiMuaHangRepository>();
            services.AddScoped<IRptTienDoMuaHangRepository, RptTienDoMuaHangRepository>();
            services.AddScoped<IRpt_TDTTTTGRepository, Rpt_TDTTTTGRepository>();
            services.AddScoped<IRpt_ThongKePheDuyetRepository, Rpt_ThongKePheDuyetRepository>();
            services.AddScoped<IRpt_NhaCungCapTheoNhomVatTuRepository, Rpt_NhaCungCapTheoNhomVatTuRepository>();
            services.AddScoped<IRpt_ChiTietMuaHangTheoNhomVatTuHangHoaRepository, Rpt_ChiTietMuaHangTheoNhomVatTuHangHoaRepository>();
            services.AddScoped<IRpt_ChiTietMuaHangTheoMatHangRepository, Rpt_ChiTietMuaHangTheoMatHangRepository>();
            services.AddScoped<IRpt_ChiTietMuaHangTheoLinhVucRepository, Rpt_ChiTietMuaHangTheoLinhVucRepository>();
            services.AddScoped<IRpt_TheoLinhVucRepository, Rpt_TheoLinhVucRepository>();
            services.AddScoped<IRpt_ChiTietMuaHangTheoNamRepository, Rpt_ChiTietMuaHangTheoNamRepository>();
            services.AddScoped<ITargetSetupRepository, TargetSetupRepository>();
            services.AddScoped<ISupplierReviewRepository, SupplierReviewRepository>();
            services.AddScoped<ISupplierReviewsDetailRepository, SupplierReviewsDetailRepository>();
            services.AddScoped<ICriteriaGroupRepository, CriteriaGroupRepository>();
            services.AddScoped<IObjectAddressRepository, ObjectAddressRepository>();
            services.AddScoped<IObjectBankRepository, ObjectBankRepository>();
            services.AddScoped<IObjectContactRepository, ObjectContactRepository>();
            services.AddScoped<IObjectWorkProcessRepository, ObjectWorkProcessRepository>();
            services.AddScoped<IObjectRepository, ObjectRepository>();
            services.AddScoped<IPaymentPlanRepository, PaymentPlanRepository>();
            services.AddScoped<IHrmRepository, HrmRepository>();
            services.AddScoped<IProductItemListRepository, ProductItemListRepository>();

            services.AddTransient<IPushNotificationRepository, PushNotificationRepository>();

            services.AddScoped<IPurchaseCostRepository, PurchaseCostRepository>();
            services.AddScoped<IReceiptGoodRepository, ReceiptGoodRepository>();
            services.AddScoped<IPurchaseRecommendRepository, PurchaseRecommendRepository>();
            services.AddScoped<IPurchaseRecommendDetailRepository, PurchaseRecommendDetailRepository>();
            services.AddScoped<IRequestInspectionRepository, RequestInspectionRepository>();
            services.AddScoped<IRequestInspectionDetailRepository, RequestInspectionDetailRepository>();

            //----------------------
            services.AddScoped<IEventRepository, EventRepository>();
            services.AddScoped<SqlCoreContext>();
            services.AddRabbitMQ(configuration);
            //-----------------------
        }

        public void Configure(WebApplication application, IWebHostEnvironment webHostEnvironment)
        {
            try
            {
                application.UseConsul(application.Lifetime);
            }
            catch (Exception)
            {
            }
        }
    }
}
