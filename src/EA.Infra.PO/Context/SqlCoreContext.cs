using System.Linq;
using System.Threading.Tasks;
using EA.Infra.PO.Mappings;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using EA.NetDevPack.Data;
using EA.NetDevPack.Domain;
using EA.NetDevPack.Mediator;
using EA.NetDevPack.Messaging;
using EA.Domain.PO.Models;
using EA.Domain.PO.Interfaces;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using EA.Infra.PO.Mappings.Configurations;
using EA.Domain.po.Models;
using EA.Infra.PO.Bus;
using Microsoft.EntityFrameworkCore.Storage;

namespace EA.Infra.PO.Context
{
    public partial class SqlCoreContext : DbContext, IUnitOfWork
    {
        private readonly IMediatorHandler _mediatorHandler;
        private IPOContextProcedures _procedures;
        private IDbContextTransaction? _tx;
        public SqlCoreContext(DbContextOptions<SqlCoreContext> options, IMediatorHandler mediatorHandler) : base(options)
        {
            _mediatorHandler = mediatorHandler;
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
            ChangeTracker.AutoDetectChangesEnabled = false;
        }

        public DbSet<SP_GET_COUNT_RECORD_MENU> SP_GET_COUNT_RECORD_MENU { get; set; }
        public DbSet<ConfigOption> ConfigOption { get; set; }
        public DbSet<AdvanceRequest> AdvanceRequest { get; set; }
        public DbSet<AdvanceRequestDetail> AdvanceRequestDetail { get; set; }
        public DbSet<AdvanceRequestAttach> AdvanceRequestAttach { get; set; }
        public DbSet<AdvanceRequestDeduction> AdvanceRequestDeduction { get; set; }
        public DbSet<AdvanceRequestInvoice> AdvanceRequestInvoice { get; set; }
        public DbSet<AdvanceReimbursement> AdvanceReimbursement { get; set; }
        public DbSet<AdvanceReimbursementDetail> AdvanceReimbursementDetail { get; set; }
        public DbSet<Bank> Bank { get; set; }
        public DbSet<Terms> Terms { get; set; }
        public DbSet<ContractType> ContractType { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<DeliveryMethod> DeliveryMethod { get; set; }
        public DbSet<District> District { get; set; }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<ExpectedDelivery> ExpectedDelivery { get; set; }
        public DbSet<GroupEmployee> GroupEmployee { get; set; }
        public DbSet<GroupEmployeeMapping> GroupEmployeeMapping { get; set; }
        public DbSet<GroupVendor> GroupVendor { get; set; }
        public DbSet<ImportWarehouse> ImportWarehouse { get; set; }
        public DbSet<ImportWarehouseProduct> ImportWarehouseProduct { get; set; }
        public virtual DbSet<ImportWarehouseReceipt> ImportWarehouseReceipt { get; set; }
        public virtual DbSet<ImportWarehouseReceiptProduct> ImportWarehouseReceiptProduct { get; set; }
        public DbSet<OrderInvoice> OrderInvoice { get; set; }
        public DbSet<OrderPaid> OrderPaid { get; set; }
        public DbSet<OrganizationInfo> OrganizationInfo { get; set; }
        public DbSet<PaymentMethod> PaymentMethod { get; set; }
        public DbSet<PaymentRequest> PaymentRequest { get; set; }
        public DbSet<PaymentRequestDetail> PaymentRequestDetail { get; set; }
        public DbSet<PaymentTerm> PaymentTerm { get; set; }
        public DbSet<PaymentTermDetail> PaymentTermDetail { get; set; }
        public DbSet<PriceList> PriceList { get; set; }
        public DbSet<PriceListDetail> PriceListDetail { get; set; }
        public DbSet<PurchaseContract> PurchaseContract { get; set; }
        public DbSet<PurchaseDiscount> PurchaseDiscount { get; set; }
        public DbSet<PurchaseDiscountProduct> PurchaseDiscountProduct { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrder { get; set; }
        public DbSet<PurchaseOrderServiceAdd> PurchaseOrderServiceAdd { get; set; }
        public DbSet<PurchaseProduct> PurchaseProduct { get; set; }
        public DbSet<PurchaseRequest> PurchaseRequest { get; set; }
        public DbSet<PurchaseRequestDetail> PurchaseRequestDetail { get; set; }
        public DbSet<PurchaseRequestMappingOrder> PurchaseRequestMappingOrder { get; set; }
        public DbSet<PurchaseType> PurchaseType { get; set; }
        public DbSet<ReasonImport> ReasonImport { get; set; }
        public DbSet<ReasonReturn> ReasonReturn { get; set; }
        public DbSet<Report> Report { get; set; }
        public DbSet<ReportType> ReportType { get; set; }
        public DbSet<ReturnOrder> ReturnOrder { get; set; }
        public DbSet<ReturnOrderProduct> ReturnOrderProduct { get; set; }
        public DbSet<RptMuaHangTheoLoaiDon> RptMuaHangTheoLoaiDon { get; set; }
        public DbSet<RptSoChiTietMuaHang> RptSoChiTietMuaHang { get; set; }
        public DbSet<RptThmhtheoMh> RptThmhtheoMh { get; set; }
        public DbSet<RptThmhtheoMhvaNcc> RptThmhtheoMhvaNcc { get; set; }
        public DbSet<RptThmhtheoNcc> RptThmhtheoNcc { get; set; }
        public DbSet<RptThmutheoMhvaNv> RptThmutheoMhvaNv { get; set; }
        public DbSet<Rpt_NhaCungCapTheoNhomVatTu> Rpt_NhaCungCapTheoNhomVatTu { get; set; }
        public DbSet<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa { get; set; }
        public DbSet<Rpt_ChiTietMuaHangTheoMatHang> Rpt_ChiTietMuaHangTheoMatHang { get; set; }
        public DbSet<Rpt_ChiTietMuaHangTheoLinhVuc> Rpt_ChiTietMuaHangTheoLinhVuc { get; set; }
        public DbSet<Rpt_TheoLinhVuc> Rpt_TheoLinhVuc { get; set; }
        public DbSet<Rpt_ChiTietMuaHangTheoNam> Rpt_ChiTietMuaHangTheoNam { get; set; }
        public DbSet<ServiceAdd> ServiceAdd { get; set; }
        public DbSet<ShippingMethod> ShippingMethod { get; set; }
        public DbSet<StateProvince> StateProvince { get; set; }
        public DbSet<Status> Status { get; set; }
        public DbSet<TaxCategory> TaxCategory { get; set; }
        public DbSet<Vendor> Vendor { get; set; }
        public DbSet<VendorAddress> VendorAddress { get; set; }
        public DbSet<VendorBank> VendorBank { get; set; }
        public DbSet<VendorContact> VendorContact { get; set; }
        public DbSet<Ward> Ward { get; set; }
        public DbSet<SP_COUNT_VENDOR> SP_COUNT_VENDOR { get; set; }
        public DbSet<SP_COUNT_PURCHASEVALUE> SP_COUNT_PURCHASEVALUE { get; set; }
        public DbSet<SP_PURCHARSEORDER_TEN_DAY> SP_PURCHARSEORDER_TEN_DAY { get; set; }
        public DbSet<SP_SUPPLIERREVIEW> SP_SUPPLIERREVIEW { get; set; }
        public DbSet<SP_VENDOR_TEN_DAY> SP_VENDOR_TEN_DAY { get; set; }
        public DbSet<SP_TOP_VENDOR> SP_TOP_VENDOR { get; set; }
        public DbSet<SP_GET_VALUE_PURCHASE_PER_MONTH> SP_GET_VALUE_PURCHASE_PER_MONTH { get; set; }
        public DbSet<SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO> SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO { get; set; }
        public DbSet<SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY> SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY { get; set; }
        public DbSet<SYS_SETTING_DYNAMIC_COLUMN_GETSResult> SYS_SETTING_DYNAMIC_COLUMN_GETSAsync { get; set; }
        public DbSet<SYS_SETTING_DYNAMIC_CHECK_DATA_OPTION_COLUMNResult> SYS_SETTING_DYNAMIC_CHECK_DATA_OPTION_COLUMNResult { get; set; }
        public DbSet<SYS_SETTING_DYNAMIC_GENERATE_DATA_OPTION_COLUMNResult> SYS_SETTING_DYNAMIC_GENERATE_DATA_OPTION_COLUMNResult { get; set; }
        public DbSet<SYS_API_SOURCE_GET_COMBOBOXResult> SYS_API_SOURCE_GET_COMBOBOXResult { get; set; }
        public DbSet<SYS_SP_GET_Table_DataViewsResult> SYS_SP_GET_Table_ColumnsAsync { get; set; }
        public DbSet<SYS_SETTING_HELP_GETSResult> SYS_SETTING_HELP_GETSResult { get; set; }
        public DbSet<SYS_SP_GET_Table_DataViewsResult> SYS_SP_GET_OptionConfigsAsync { get; set; }
        public DbSet<SYS_SP_GET_Table_DataViewsResult> SYS_SP_GET_Table_DataViewsAsync { get; set; }
        public DbSet<PurchaseDiscountProductPlus> PurchaseDiscountProductPlus { get; set; }
        public DbSet<ReturnOrderProductPlus> ReturnOrderProductPlus { get; set; }
        public DbSet<TargetSetup> TargetSetups { get; set; }
        public DbSet<SupplierReview> SupplierReviews { get; set; }
        public DbSet<SupplierReviewPaging> SupplierReviewPaging { get; set; }
        public DbSet<SupplierReviewsDetail> SupplierReviewsDetails { get; set; }
        public DbSet<RptTienDoMuaHangPaging> RptTienDoMuaHangPaging { get; set; }
        public DbSet<PurchaseProductPaging> PurchaseProductPaging { get; set; }
        public DbSet<CriteriaGroup> CriteriaGroups { get; set; }
        public DbSet<PurchaseContractPaging> PurchaseContractPaging { get; set; }
        public virtual DbSet<Domain.PO.Models.Object> Object { get; set; }
        public virtual DbSet<ObjectAddress> ObjectAddress { get; set; }
        public virtual DbSet<ObjectBank> ObjectBank { get; set; }
        public virtual DbSet<ObjectContact> ObjectContact { get; set; }
        public virtual DbSet<ObjectWorkProcess> ObjectWorkProcess { get; set; }
        public virtual DbSet<RptSoChiTietMuaHangPaging> RptSoChiTietMuaHangPaging { get; set; }
        public virtual DbSet<RptMuaHangTheoLoaiDonPaging> RptMuaHangTheoLoaiDonPaging { get; set; }
        public virtual DbSet<PurchaseCost> PurchaseCost { get; set; }
        public virtual DbSet<ReceiptGood> ReceiptGood { get; set; }
        public virtual DbSet<PurchaseRecommend> PurchaseRecommend { get; set; }
        public virtual DbSet<PurchaseRecommendDetail> PurchaseRecommendDetail { get; set; }
        public virtual DbSet<RequestInspection> RequestInspection { get; set; }
        public virtual DbSet<RequestInspectionDetail> RequestInspectionDetail { get; set; }
        public virtual DbSet<SpPurchaseOrderGetData> SpPurchaseOrderGetData { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<ValidationResult>();
            modelBuilder.Ignore<Event>();

            //foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(
            //    e => e.GetProperties().Where(p => p.ClrType == typeof(string))))
            //    property.SetColumnType("nvarchar(100)");

            modelBuilder.ApplyConfiguration(new RequestAquoteMap());
            modelBuilder.ApplyConfiguration(new RequestAquoteProductMap());
            modelBuilder.ApplyConfiguration(new BankMap());
            modelBuilder.ApplyConfiguration(new ConfigurationMap());
            modelBuilder.ApplyConfiguration(new GroupVendorMap());
            modelBuilder.ApplyConfiguration(new PriceListMap());
            modelBuilder.ApplyConfiguration(new PriceListDetailMap());
            modelBuilder.ApplyConfiguration(new ContractTypeMap());
            modelBuilder.ApplyConfiguration(new VendorMap());
            modelBuilder.ApplyConfiguration(new OrganizationInfoMap());
            modelBuilder.ApplyConfiguration(new DeliveryMethodMap());
            modelBuilder.ApplyConfiguration(new CountryMap());
            modelBuilder.ApplyConfiguration(new PaymentTermMap());
            modelBuilder.ApplyConfiguration(new PaymentTermDetailMap());
            modelBuilder.ApplyConfiguration(new PaymentMethodMap());
            modelBuilder.ApplyConfiguration(new PurchaseOrderServiceAddMap());
            modelBuilder.ApplyConfiguration(new PurchaseRequestMappingOrderMap());
            modelBuilder.ApplyConfiguration(new PurchaseRequestMap());
            modelBuilder.ApplyConfiguration(new PurchaseRequestDetailMap());
            modelBuilder.ApplyConfiguration(new ServiceAddMap());
            modelBuilder.ApplyConfiguration(new StateProvinceMap());
            modelBuilder.ApplyConfiguration(new DistrictMap());
            modelBuilder.ApplyConfiguration(new WardMap());
            modelBuilder.ApplyConfiguration(new PurchaseContractMap());
            modelBuilder.ApplyConfiguration(new TermsMap());
            modelBuilder.ApplyConfiguration(new PurchaseOrderMap());
            modelBuilder.ApplyConfiguration(new PurchaseProductMap());
            modelBuilder.ApplyConfiguration(new EmployeeMap());
            modelBuilder.ApplyConfiguration(new GroupEmployeeMappingMap());
            modelBuilder.ApplyConfiguration(new GroupEmployeeMap());
            modelBuilder.ApplyConfiguration(new PurchaseTypeMap());
            modelBuilder.ApplyConfiguration(new ServiceAddMap());
            modelBuilder.ApplyConfiguration(new ShippingMethodMap());
            modelBuilder.ApplyConfiguration(new StatusMap());
            modelBuilder.ApplyConfiguration(new TaxCategoryMap());
            modelBuilder.ApplyConfiguration(new VendorAddressMap());
            modelBuilder.ApplyConfiguration(new VendorContactMap());
            modelBuilder.ApplyConfiguration(new ReturnOrderMap());
            modelBuilder.ApplyConfiguration(new ReturnOrderProductMap());
            modelBuilder.ApplyConfiguration(new ImportWarehouseProductMap());
            modelBuilder.ApplyConfiguration(new ImportWarehouseMap());
            modelBuilder.ApplyConfiguration(new ImportWarehouseReceiptMap());
            modelBuilder.ApplyConfiguration(new ImportWarehouseReceiptProductMap());
            modelBuilder.ApplyConfiguration(new ReasonImportMap());
            modelBuilder.ApplyConfiguration(new ReasonReturnMap());
            modelBuilder.ApplyConfiguration(new PaymentRequestMap());
            modelBuilder.ApplyConfiguration(new PaymentRequestDetailMap());
            modelBuilder.ApplyConfiguration(new OrderInvoiceMap());
            modelBuilder.ApplyConfiguration(new OrderPaidMap());
            modelBuilder.ApplyConfiguration(new VendorBankMap());
            modelBuilder.ApplyConfiguration(new ExpectedDeliveryMap());
            modelBuilder.ApplyConfiguration(new AdvanceRequestMap());
            modelBuilder.ApplyConfiguration(new AdvanceRequestAttachMap());
            modelBuilder.ApplyConfiguration(new AdvanceRequestDeductionMap());
            modelBuilder.ApplyConfiguration(new AdvanceRequestInvoiceMap());
            modelBuilder.ApplyConfiguration(new CatalogMap());
            modelBuilder.ApplyConfiguration(new AdvanceRequestDetailMap());
            modelBuilder.ApplyConfiguration(new ReportMap());
            modelBuilder.ApplyConfiguration(new Rpt_SoChiTietMuaHangMap());
            modelBuilder.ApplyConfiguration(new RptThmhtheoMhvaNccMap());
            modelBuilder.ApplyConfiguration(new RptThmhtheoMhMap());
            modelBuilder.ApplyConfiguration(new RptThmhtheoNccMap());
            modelBuilder.ApplyConfiguration(new RptThmutheoMhvaNvMap());
            modelBuilder.ApplyConfiguration(new RptMuaHangTheoLoaiDonMap());
            modelBuilder.ApplyConfiguration(new PurchaseDiscountMap());
            modelBuilder.ApplyConfiguration(new PurchaseDiscountProductMap());
            modelBuilder.ApplyConfiguration(new RptTheoDoiTienDoTTDHMap());
            modelBuilder.ApplyConfiguration(new PaymentInfomationMap());
            modelBuilder.ApplyConfiguration(new RptTinhHinhThucHienDMHMap());
            modelBuilder.ApplyConfiguration(new RptTinhHinhThucHienHopDongMap());
            modelBuilder.ApplyConfiguration(new RptTongHopDNTUTheoDonHangMap());
            modelBuilder.ApplyConfiguration(new RptTienDoMuaHangMap());
            modelBuilder.ApplyConfiguration(new RptTheoDoiMuaHangMap());
            modelBuilder.ApplyConfiguration(new Rpt_TDTTTTGMap());
            modelBuilder.ApplyConfiguration(new Rpt_ThongKePheDuyetMap());
            modelBuilder.ApplyConfiguration(new Rpt_NhaCungCapTheoNhomVatTuMap());
            modelBuilder.ApplyConfiguration(new Rpt_ChiTietMuaHangTheoNhomVatTuHangHoaMap());
            modelBuilder.ApplyConfiguration(new Rpt_ChiTietMuaHangTheoMatHangMap());
            modelBuilder.ApplyConfiguration(new Rpt_ChiTietMuaHangTheoLinhVucMap());
            modelBuilder.ApplyConfiguration(new Rpt_TheoLinhVucMap());
            modelBuilder.ApplyConfiguration(new Rpt_ChiTietMuaHangTheoNamMap());
            modelBuilder.ApplyConfiguration(new TargetSetupMap());
            modelBuilder.ApplyConfiguration(new SupplierReviewMap());
            modelBuilder.ApplyConfiguration(new SupplierReviewsDetailMap());
            modelBuilder.ApplyConfiguration(new CriteriaGroupMap());
            modelBuilder.ApplyConfiguration(new OrderMappingContractMap());
            modelBuilder.ApplyConfiguration(new ObjectMap());
            modelBuilder.ApplyConfiguration(new ObjectAddressMap());
            modelBuilder.ApplyConfiguration(new ObjectBankMap());
            modelBuilder.ApplyConfiguration(new ObjectWorkProcessMap());
            modelBuilder.ApplyConfiguration(new ObjectContactMap());
            modelBuilder.ApplyConfiguration(new PaymentPlanMap());
            modelBuilder.ApplyConfiguration(new ProductItemListMap());

            modelBuilder.Entity<SYS_SP_GET_Table_DataViewsResult>().HasNoKey().ToView(null);
            modelBuilder.Entity<SYS_SETTING_HELP_GETSResult>().HasNoKey().ToView(null);
            modelBuilder.ApplyConfiguration(new PurchaseCostConfiguration());
            modelBuilder.ApplyConfiguration(new ReceiptGoodConfiguration());
            modelBuilder.ApplyConfiguration(new PurchaseRecommendMap());
            modelBuilder.ApplyConfiguration(new PurchaseRecommendDetailMap());
            modelBuilder.ApplyConfiguration(new RequestInspectionConfiguration());
            modelBuilder.ApplyConfiguration(new RequestInspectionDetailConfiguration());
            modelBuilder.ApplyConfiguration(new AdvanceReimbursementConfiguration());
            modelBuilder.ApplyConfiguration(new AdvanceReimbursementDetailConfiguration());

            base.OnModelCreating(modelBuilder);
        }

        public async Task<bool> Commit()
        {
            try
            {
                Console.WriteLine("1. Before PublishDomainEvents");
                await _mediatorHandler.PublishDomainEvents(this).ConfigureAwait(false);
                Console.WriteLine("2. After PublishDomainEvents");

                var entries = ChangeTracker.Entries()
                    .Where(x => x.State == EntityState.Added || x.State == EntityState.Modified || x.State == EntityState.Deleted)
                    .ToList();

                foreach (var entry in entries)
                {
                    Console.WriteLine($"Entity: {entry.Entity.GetType().Name}, State: {entry.State}");
                    foreach (var prop in entry.Properties)
                    {
                        Console.WriteLine($"  {prop.Metadata.Name} = {prop.CurrentValue}");
                    }
                }

                Console.WriteLine("3. Before SaveChangesAsync");

                var saveTask = SaveChangesAsync();
                var completed = await Task.WhenAny(saveTask, Task.Delay(TimeSpan.FromSeconds(15)));

                if (completed != saveTask)
                    throw new TimeoutException("SaveChangesAsync bị treo quá 15 giây");

                var rows = await saveTask;
                Console.WriteLine($"4. After SaveChangesAsync. Rows = {rows}");

                return rows > 0;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("DbUpdateException:");
                Console.WriteLine(ex.ToString());
                Console.WriteLine("Inner: " + ex.InnerException?.ToString());
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception:");
                Console.WriteLine(ex.ToString());
                Console.WriteLine("Inner: " + ex.InnerException?.ToString());
                throw;
            }
        }
        public async Task BeginAsync(CancellationToken ct = default)
        {
            if (_tx != null) return;

            _tx = await Database.BeginTransactionAsync(ct);
        }
        public async Task SaveChanges(CancellationToken ct = default)
        {
            await SaveChangesAsync(ct);
        }

        public async Task<ValidationResult> CommitAsync(CancellationToken ct = default)
        {
            var validationResult = new ValidationResult();

            if (_tx == null)
            {
                validationResult.Errors.Add(
                    new ValidationFailure("", "Transaction has not been started.")
                );
                return validationResult;
            }

            try
            {
                await _mediatorHandler.PublishDomainEvents(this);

                var result = await SaveChangesAsync(ct);

                await _tx.CommitAsync(ct);

                if (result <= 0)
                {
                    validationResult.Errors.Add(
                        new ValidationFailure("", "No changes were saved.")
                    );
                }
            }
            catch (Exception ex)
            {
                await RollbackAsync();

                validationResult.Errors.Add(
                    new ValidationFailure("", ex.InnerException?.Message ?? ex.Message)
                );
            }
            finally
            {
                if (_tx != null)
                {
                    await _tx.DisposeAsync();
                    _tx = null;
                }
            }

            return validationResult;
        }

        public async Task RollbackAsync()
        {
            if (_tx == null) return;

            try
            {
                await _tx.RollbackAsync();
            }
            finally
            {
                await _tx.DisposeAsync();
                _tx = null;
            }
        }
        public virtual IPOContextProcedures Procedures
        {
            get
            {
                if (_procedures is null) _procedures = new POContextProcedures(this);
                return _procedures;
            }
            set
            {
                _procedures = value;
            }
        }

        public IPOContextProcedures GetProcedures()
        {
            return Procedures;
        }
    }

    public static class MediatorExtension
    {
        public static async Task PublishDomainEvents<T>(this IMediatorHandler mediator, T ctx) where T : DbContext
        {
            var domainEntities = ctx.ChangeTracker
                .Entries<Entity>()
                .Where(x => x.Entity.DomainEvents != null && x.Entity.DomainEvents.Any());

            var domainEvents = domainEntities
                .SelectMany(x => x.Entity.DomainEvents)
                .ToList();

            domainEntities.ToList()
                .ForEach(entity => entity.Entity.ClearDomainEvents());

            var tasks = domainEvents
                .Select(async (domainEvent) =>
                {
                    await mediator.PublishEvent(domainEvent);
                });

            await Task.WhenAll(tasks);
        }
    }
}
