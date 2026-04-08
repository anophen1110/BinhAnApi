using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EA.Domain.PO.Models;
using MassTransit.Internals;
using Microsoft.Extensions.Configuration;
using EA.Domain.po.Models;
using EA.Domain.WMS.Models;

namespace EA.Infra.PO.Mappings
{
    public class ConfigurationMap : IEntityTypeConfiguration<Configuration>
    {
        public void Configure(EntityTypeBuilder<Configuration> entity)
        {
            entity.ToTable("CONFIGURATION", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Description).HasMaxLength(1000);

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.Value).HasColumnType("ntext");
        }
    }
    public class AdvanceRequestMap : IEntityTypeConfiguration<AdvanceRequest>
    {
        public void Configure(EntityTypeBuilder<AdvanceRequest> entity)
        {
            entity.ToTable("AdvanceRequest", "po");

            entity.HasComment("Đề nghị tạm ứng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.AdvanceDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");

            entity.Property(e => e.ApproveByName).HasMaxLength(150);

            entity.Property(e => e.ApproveComment).HasMaxLength(1000);

            entity.Property(e => e.ApproveDate).HasColumnType("datetime");

            entity.Property(e => e.Calculation)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            //entity.Property(e => e.CurrencyName).HasMaxLength(255);

            entity.Property(e => e.DeclarationNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số tờ khai");

            entity.Property(e => e.EmployeeCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.EmployeeName).HasMaxLength(150);

            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.File).HasColumnType("ntext");

            //entity.Property(e => e.PaymentMethodCode)
            //    .HasMaxLength(50)
            //    .IsUnicode(false);

            //entity.Property(e => e.PaymentMethodName).HasMaxLength(250);

            entity.Property(e => e.Reason).HasMaxLength(1000);

            entity.Property(e => e.RequestDate).HasColumnType("datetime");

            entity.Property(e => e.TotalAmountAdvance).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.TotalAmountRequest).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.Type).HasComment("0: tạm ứng, 1: thanh toán");

            entity.Property(e => e.TypeAdvanceRequest).HasDefaultValueSql("((0))");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.VendorBankId).HasComment("Ngân hàng");

            entity.Property(e => e.VendorBankName)
                .HasMaxLength(250)
                .HasComment("Tên ngân hàng");

            entity.Property(e => e.VendorBankNumber)
                .HasMaxLength(250)
                .HasComment("Số tài khoản");

            entity.Property(e => e.VendorBankOwner)
                .HasMaxLength(250)
                .HasComment("Chủ tài khoản");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(400);

            entity.HasOne(d => d.PaymentMethod)
                .WithMany(p => p.AdvanceRequests)
                .HasForeignKey(d => d.PaymentMethodId)
                .HasConstraintName("FK_AdvanceRequest_PaymentMethod");

        }
    }
    public class AdvanceRequestAttachMap : IEntityTypeConfiguration<AdvanceRequestAttach>
    {
        public void Configure(EntityTypeBuilder<AdvanceRequestAttach> entity)
        {
            entity.ToTable("AdvanceRequestAttach", "po");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.AdvanceRequestCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.Amount)
            .HasComment("Thành tiền")
            .HasColumnType("decimal(30, 10)");
            entity.Property(e => e.AmountImport)
            .HasColumnType("decimal(30, 10)")
            .HasComment("Thành tiền nhập kho");
            entity.Property(e => e.DecimalField1).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField2).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField3).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField4).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField5).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.ProductCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Mã sản phẩm NB");
            entity.Property(e => e.ProductCodeNcc)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("ProductCodeNCC");
            entity.Property(e => e.ProductImage).HasMaxLength(250);
            entity.Property(e => e.ProductName)
            .IsRequired()
            .HasMaxLength(1000)
            .HasComment("Tên sản phẩm NB");
            entity.Property(e => e.ProductNameNcc)
            .HasMaxLength(1000)
            .HasColumnName("ProductNameNCC");
            entity.Property(e => e.PurchaseOrderCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.QuantityActualImport)
            .HasComment("SL hàng về")
            .HasColumnType("decimal(30, 10)");
            entity.Property(e => e.QuantityOk)
            .HasComment("SL OK")
            .HasColumnType("decimal(30, 10)")
            .HasColumnName("QuantityOK");
            entity.Property(e => e.TextField1)
            .HasMaxLength(1000)
            .HasComment("Lý do chọn NCC");
            entity.Property(e => e.TextField10).HasMaxLength(1000);
            entity.Property(e => e.TextField2).HasMaxLength(1000);
            entity.Property(e => e.TextField3).HasMaxLength(1000);
            entity.Property(e => e.TextField4).HasMaxLength(1000);
            entity.Property(e => e.TextField5).HasMaxLength(1000);
            entity.Property(e => e.TextField6).HasMaxLength(1000);
            entity.Property(e => e.TextField7).HasMaxLength(1000);
            entity.Property(e => e.TextField8).HasMaxLength(1000);
            entity.Property(e => e.TextField9).HasMaxLength(1000);
            entity.Property(e => e.UnitPrice)
            .HasComment("Đơn giá")
            .HasColumnType("decimal(30, 10)");

            entity.HasOne(d => d.AdvanceRequest).WithMany(p => p.AdvanceRequestAttaches)
            .HasForeignKey(d => d.AdvanceRequestId)
            .HasConstraintName("FK_AdvanceRequestAttach_AdvanceRequest");
        }
    }
    public class AdvanceRequestDeductionMap : IEntityTypeConfiguration<AdvanceRequestDeduction>
    {
        public void Configure(EntityTypeBuilder<AdvanceRequestDeduction> entity)
        {
            entity.ToTable("AdvanceRequestDeduction", "po");

            entity.HasComment("Chi tiết giảm trừ");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

            entity.Property(e => e.AdvanceRequestCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 5)")
                .HasComment("Số tiền");

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.DateField1).HasColumnType("datetime");

            entity.Property(e => e.DateField2).HasColumnType("datetime");

            entity.Property(e => e.DateField3).HasColumnType("datetime");

            entity.Property(e => e.DateField4).HasColumnType("datetime");

            entity.Property(e => e.DateField5).HasColumnType("datetime");

            entity.Property(e => e.DecimalField1).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField10).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField2).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField3).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField4).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField5).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField6).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField7).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField8).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField9).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.Note)
                .HasMaxLength(1000)
                .HasComment("Ghi chú");

            entity.Property(e => e.TextField1).HasMaxLength(500);

            entity.Property(e => e.TextField10).HasMaxLength(500);

            entity.Property(e => e.TextField11).HasMaxLength(500);

            entity.Property(e => e.TextField12).HasMaxLength(500);

            entity.Property(e => e.TextField13).HasMaxLength(500);

            entity.Property(e => e.TextField14).HasMaxLength(500);

            entity.Property(e => e.TextField15).HasMaxLength(500);

            entity.Property(e => e.TextField2).HasMaxLength(500);

            entity.Property(e => e.TextField3).HasMaxLength(500);

            entity.Property(e => e.TextField4).HasMaxLength(500);

            entity.Property(e => e.TextField5).HasMaxLength(500);

            entity.Property(e => e.TextField6).HasMaxLength(500);

            entity.Property(e => e.TextField7).HasMaxLength(500);

            entity.Property(e => e.TextField8).HasMaxLength(500);

            entity.Property(e => e.TextField9).HasMaxLength(500);

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.VoucherDate)
                .HasColumnType("datetime")
                .HasComment("Ngày chứng từ");

            entity.Property(e => e.VoucherNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số chứng từ");

            entity.Property(e => e.VoucherTypeCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Mã loại chứng từ");

            entity.Property(e => e.VoucherTypeId).HasComment("Mã id loại chứng từ");

            entity.Property(e => e.VoucherTypeName)
                .HasMaxLength(250)
                .HasComment("Tên loại chứng từ");

            entity.HasOne(d => d.AdvanceRequest)
                .WithMany(p => p.AdvanceRequestDeductions)
                .HasForeignKey(d => d.AdvanceRequestId)
                .HasConstraintName("FK_AdvanceRequestDeduction_AdvanceRequest");
        }
    }
    public class AdvanceRequestInvoiceMap : IEntityTypeConfiguration<AdvanceRequestInvoice>
    {
        public void Configure(EntityTypeBuilder<AdvanceRequestInvoice> entity)
        {
            entity.ToTable("AdvanceRequestInvoice", "po");

            entity.HasComment("Chi tiết theo hóa đơn");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

            entity.Property(e => e.AdvanceRequestCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Mã tiền tệ");

            entity.Property(e => e.CurrencyName)
                .HasMaxLength(250)
                .HasComment("Tên tiền tệ");

            entity.Property(e => e.DateField1).HasColumnType("datetime");

            entity.Property(e => e.DateField2).HasColumnType("datetime");

            entity.Property(e => e.DateField3).HasColumnType("datetime");

            entity.Property(e => e.DateField4).HasColumnType("datetime");

            entity.Property(e => e.DateField5).HasColumnType("datetime");

            entity.Property(e => e.DecimalField1).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField10).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField2).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField3).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField4).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField5).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField6).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField7).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField8).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField9).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.InvoiceDate)
                .HasColumnType("datetime")
                .HasComment("Ngày hóa đơn");

            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số hóa đơn");

            entity.Property(e => e.Note)
                .HasMaxLength(1000)
                .HasComment("Ghi chú");

            entity.Property(e => e.TextField1).HasMaxLength(500);

            entity.Property(e => e.TextField10).HasMaxLength(500);

            entity.Property(e => e.TextField11).HasMaxLength(500);

            entity.Property(e => e.TextField12).HasMaxLength(500);

            entity.Property(e => e.TextField13).HasMaxLength(500);

            entity.Property(e => e.TextField14).HasMaxLength(500);

            entity.Property(e => e.TextField15).HasMaxLength(500);

            entity.Property(e => e.TextField2).HasMaxLength(500);

            entity.Property(e => e.TextField3).HasMaxLength(500);

            entity.Property(e => e.TextField4).HasMaxLength(500);

            entity.Property(e => e.TextField5).HasMaxLength(500);

            entity.Property(e => e.TextField6).HasMaxLength(500);

            entity.Property(e => e.TextField7).HasMaxLength(500);

            entity.Property(e => e.TextField8).HasMaxLength(500);

            entity.Property(e => e.TextField9).HasMaxLength(500);

            entity.Property(e => e.TotalAmountInvoice)
                .HasColumnType("decimal(18, 5)")
                .HasComment("Tổng tiền hóa đơn");

            entity.Property(e => e.TotalAmountRequest)
                .HasColumnType("decimal(18, 5)")
                .HasComment("Tổng tiền ĐNTT");

            entity.Property(e => e.TotalValueImport)
                .HasColumnType("decimal(18, 5)")
                .HasComment("Tổng giá trị nhập kho");

            entity.Property(e => e.TotalValueRequest)
                .HasColumnType("decimal(18, 5)")
                .HasComment("Tổng giá trị đã ĐNTT");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.VoucherTypeCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Mã loại chứng từ");

            entity.Property(e => e.VoucherTypeId).HasComment("Mã id loại chứng từ");

            entity.Property(e => e.VoucherTypeName)
                .HasMaxLength(250)
                .HasComment("Tên loại chứng từ");

            entity.HasOne(d => d.AdvanceRequest)
                .WithMany(p => p.AdvanceRequestInvoices)
                .HasForeignKey(d => d.AdvanceRequestId)
                .HasConstraintName("FK_AdvanceRequestInvoice_AdvanceRequest");
        }
    }
    public partial class CatalogMap : IEntityTypeConfiguration<Catalog>
    {
        public void Configure(EntityTypeBuilder<Catalog> entity)
        {
            entity.ToTable("Catalog", "PO");

            entity.HasComment("Bảng Catalog");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Description).HasMaxLength(250);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<Catalog> entity);
    }
    public class AdvanceRequestDetailMap : IEntityTypeConfiguration<AdvanceRequestDetail>
    {
        public void Configure(EntityTypeBuilder<AdvanceRequestDetail> entity)
        {
            entity.ToTable("AdvanceRequestDetail", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.AdvanceAmount)
                .HasColumnType("decimal(18, 5)")
                .HasComment("Số tiền đã thanh toán tại thời điểm tạo");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.Calculation)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.Property(e => e.CostCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Mã chi phí");

            entity.Property(e => e.CostId).HasComment("Mã id của chi phí");

            entity.Property(e => e.CostName)
                .HasMaxLength(250)
                .HasComment("Tên chi phí");

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.DeclarationDate)
                .HasColumnType("datetime")
                .HasComment("Ngày tờ khai");

            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.InvoiceForm)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Mẫu số hóa đơn");

            entity.Property(e => e.InvoiceSymbol)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Ký hiệu hóa đơn");

            entity.Property(e => e.Note).HasMaxLength(500);

            entity.Property(e => e.ObjectCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Mã đối nhận tượng tiền");

            entity.Property(e => e.ObjectId).HasComment("Mã id của đối tượng nhận tiền");

            entity.Property(e => e.ObjectName)
                .HasMaxLength(500)
                .HasComment("Tên đối tượng nhận tiền");

            entity.Property(e => e.PurchaseDate).HasColumnType("datetime");

            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.RequestAmount).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.RequestPercent).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.RequestType).HasComment("1: %, 2: Giá trị");

            entity.Property(e => e.ServiceProviderCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ServiceProviderName).HasMaxLength(250);

            entity.Property(e => e.TypeObject).HasComment("Loại đối tượng (0: NCC/1: Nhân viên)");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.AdvanceRequest)
                .WithMany(p => p.AdvanceRequestDetails)
                .HasForeignKey(d => d.AdvanceRequestId)
                .HasConstraintName("FK_AdvanceRequestDetail_AdvanceRequest");

            entity.HasOne(d => d.PurchaseOrder)
                .WithMany(p => p.AdvanceRequestDetails)
                .HasForeignKey(d => d.PurchaseOrderId)
                .HasConstraintName("FK_AdvanceRequestDetail_PurchaseOrder");

        }
    }
    public class GroupVendorMap : IEntityTypeConfiguration<GroupVendor>
    {
        public void Configure(EntityTypeBuilder<GroupVendor> entity)
        {
            entity.ToTable("GroupVendor", "po");

            entity.Property(e => e.Id).IsRequired(true).ValueGeneratedNever();
            entity.Property(e => e.Code).IsRequired(true).HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.Name).IsRequired(true).HasMaxLength(225);
            entity.Property(e => e.Description).HasMaxLength(400);
            entity.Property(e => e.Status).HasColumnType("int");
            entity.Property(e => e.CreatedBy).HasColumnType("uniqueidentifier");
            entity.Property(e => e.CreatedDate).IsRequired(true).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasColumnType("uniqueidentifier");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class BankMap : IEntityTypeConfiguration<Bank>
    {
        public void Configure(EntityTypeBuilder<Bank> entity)
        {
            entity.ToTable("Bank", "acc");
            entity.HasComment("Danh mục ngân hàng");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasComment("Mã guid tự sinh của bản ghi");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasComment("Địa chỉ (trụ sở chính)");
            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Mã ngân hàng (tên viết tắt)");
            entity.Property(e => e.CreatedBy).HasComment("");
            entity.Property(e => e.CreatedByName)
                .HasMaxLength(255)
                .HasComment("");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasComment("Ngày giờ tạo");
            entity.Property(e => e.DisplayOrder).HasComment("Thứ tự hiển thị trong danh sách");
            entity.Property(e => e.EnglishName)
                .HasMaxLength(255)
                .HasComment("Tên tiếng anh");
            entity.Property(e => e.Image)
                .HasMaxLength(250)
                .HasComment("Ảnh");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasComment("Tên ngân hàng (tên đầy đủ)");
            entity.Property(e => e.ShortName)
                .HasMaxLength(255);
            entity.Property(e => e.Note)
                .HasMaxLength(400)
                .HasComment("Ghi chú/Diễn giải.");
            entity.Property(e => e.Status).HasColumnType("int")
                .HasComment("Trạng thái. = 0 - Ngừng sử dụng, = 1 - Đang sử dụng");
            entity.Property(e => e.UpdatedBy).HasComment("");
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("datetime")
                .HasComment("Ngày giờ sửa");
        }
    }

    public class PriceListMap : IEntityTypeConfiguration<PriceList>
    {
        public void Configure(EntityTypeBuilder<PriceList> entity)
        {
            entity.ToTable("PriceList", "so");

            entity.HasComment("Danh sách bảng giá nhà cung cấp");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasComment("Thời gian kết thúc hiệu lực");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasComment("Thời gian bắt đầu hiệu lực");

            entity.Property(e => e.Status).HasComment("Trạng thái: 1-Sử dụng, 0-Không sử dụng");
            entity.Property(e => e.UpdatedByName).HasMaxLength(150);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");


        }
    }
    public class PriceListDetailMap : IEntityTypeConfiguration<PriceListDetail>
    {
        public void Configure(EntityTypeBuilder<PriceListDetail> entity)
        {
            entity.ToTable("PriceListDetail", "so");

            entity.HasComment("Bảng chi tiết giá");
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.QuantityMin).HasComment("Số lượng tối thiểu");
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.FixPrice)
                .HasColumnType("decimal(18, 5)")
                .HasComment("Giá nguyên tệ");

            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasComment("Đơn giá bộ phận");

            entity.Property(e => e.ProductCode)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(400);

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Đơn vị tính");

            entity.Property(e => e.UnitName).HasMaxLength(150);

            entity.HasOne(d => d.PriceList);
        }
    }
    public class DeliveryMethodMap : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> entity)
        {
            entity.ToTable("DeliveryMethod", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(250);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.UpdatedByName).HasMaxLength(250);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class OrganizationInfoMap : IEntityTypeConfiguration<OrganizationInfo>
    {
        public void Configure(EntityTypeBuilder<OrganizationInfo> entity)
        {
            entity.ToTable("OrganizationInfo", "po");

            entity.HasComment("Thông tin tổ chức");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.Phone)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.Representative)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.VendorName).HasMaxLength(250);

            entity.HasOne(d => d.Vendor)
                .WithMany(p => p.OrganizationInfos)
                .HasForeignKey(d => d.VendorId)
                .HasConstraintName("FK_OrganizationInfo_Vendor");
        }
    }
    public class VendorMap : IEntityTypeConfiguration<Vendor>
    {
        public void Configure(EntityTypeBuilder<Vendor> entity)
        {
            entity.ToTable("Vendor", "po");

            entity.HasComment("Danh mục nhà cung cấp");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Image).HasMaxLength(255);

            entity.Property(e => e.BusinessSector).HasMaxLength(255);

            entity.Property(e => e.Capital).HasColumnType("money");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CompanySize).HasMaxLength(255);

            entity.Property(e => e.Country).HasMaxLength(255);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Currency)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Tiền tệ chính");

            entity.Property(e => e.CurrencyName)
                .HasMaxLength(50)
                .HasComment("Tiền tệ chính");

            entity.Property(e => e.DateOfIssuanceId)
                .HasColumnType("date")
                .HasColumnName("DateOfIssuanceID")
                .HasComment("Ngày cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0");

            entity.Property(e => e.Debt)
                .HasColumnType("money")
                .HasComment("Công nợ");

            entity.Property(e => e.DebtLimit)
                .HasColumnType("money")
                .HasComment("Hạn mức công nợ");

            entity.Property(e => e.District).HasMaxLength(255);

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.EstablishedDate)
                .HasColumnType("date")
                .HasComment("Ngày thành lập. Chỉ hiển thị khi Type = 1");

            entity.Property(e => e.Fax)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.Gender).HasComment("Giới tính. 0-Nam, 1-Nữ, 2-Khác. Chỉ hiện thị khi Type = 0");

            entity.Property(e => e.GroupVendorName).HasMaxLength(1000);
            entity.Property(e => e.GroupEmployeeName).HasMaxLength(250);

            entity.Property(e => e.IdNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số CMT/CCCD.  Chỉ hiện thị khi Type = 0");

            entity.Property(e => e.Name).HasMaxLength(400);

            entity.Property(e => e.Note).HasMaxLength(250);

            entity.Property(e => e.Phone)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.PlaceOfIssuanceId)
                .HasMaxLength(250)
                .HasColumnName("PlaceOfIssuanceID")
                .HasComment("Nơi cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0");

            entity.Property(e => e.Province).HasMaxLength(255);

            entity.Property(e => e.Status).HasComment("Trạng thái: 1-Sử dụng, 0-Không sử dụng");

            entity.Property(e => e.Tags).HasMaxLength(500);

            entity.Property(e => e.TaxCode)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.Type)
                .HasDefaultValueSql("((0))")
                .HasComment("Loại khách hàng: 0_Cá nhân, 1_Doanh nghiệp");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.Ward).HasMaxLength(255);

            entity.Property(e => e.Website).HasMaxLength(1000);

            entity.Property(e => e.ZipCode)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasComment("Mã bưu chính");

            entity.HasOne(d => d.GroupVendor)
                .WithMany(p => p.Vendors)
                .HasForeignKey(d => d.GroupVendorId)
                .HasConstraintName("FK_Vendor_GroupVendor");

            entity.HasOne(d => d.PaymentTerm).WithMany(p => p.Vendors)
                .HasForeignKey(d => d.PaymentTermId)
                .HasConstraintName("FK_Vendor_PaymentTerm");
        }
    }
    public class VendorAddressMap : IEntityTypeConfiguration<VendorAddress>
    {
        public void Configure(EntityTypeBuilder<VendorAddress> entity)
        {
            entity.ToTable("VendorAddress", "po");

            entity.HasComment("Địa chỉ");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Address).HasMaxLength(255);

            entity.Property(e => e.BillingDefault).HasComment("Địa chỉ xuất hóa đơn mặc định");

            entity.Property(e => e.Country).HasMaxLength(50);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.District).HasMaxLength(50);

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.Note).HasMaxLength(400);

            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.Province).HasMaxLength(50);

            entity.Property(e => e.ShippingDefault).HasComment("Địa chỉ giao hàng mặc định");

            entity.Property(e => e.Status).HasComment("Trạng thái: 0-Không sử dụng, 1-Sử dụng");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.Ward).HasMaxLength(50);

            entity.Property(e => e.ZipCode)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Employee).WithMany(p => p.VendorAddress)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VendorAddress_Employee");

            entity.HasOne(d => d.Vendor).WithMany(p => p.VendorAddresses)
                .HasForeignKey(d => d.VendorId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Address_Vendor");
        }
    }
    public class VendorContactMap : IEntityTypeConfiguration<VendorContact>
    {
        public void Configure(EntityTypeBuilder<VendorContact> entity)
        {
            entity.ToTable("VendorContact", "po");

            entity.HasComment("Thông tin liên hệ doanh nghiệp");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Address).HasMaxLength(255);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.Facebook).HasMaxLength(255);

            entity.Property(e => e.JobTitle).HasMaxLength(150);

            entity.Property(e => e.Name).HasMaxLength(150);

            entity.Property(e => e.Note).HasMaxLength(400);

            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.Status).HasComment("Trạng thái: 1-Sử dụng, 0-Không sử dụng");

            entity.Property(e => e.Tags).HasMaxLength(500);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Employee).WithMany(p => p.VendorContact)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VendorContact_Employee");

            entity.HasOne(d => d.Vendor).WithMany(p => p.VendorContacts)
                .HasForeignKey(d => d.VendorId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VendorContact_Vendor");
        }
    }
    public class VendorBankMap : IEntityTypeConfiguration<VendorBank>
    {
        public void Configure(EntityTypeBuilder<VendorBank> entity)
        {
            entity.ToTable("VendorBank", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.BankName).HasMaxLength(250);
            entity.Property(e => e.BankBranch).HasMaxLength(250);
            entity.Property(e => e.BankCode).HasMaxLength(50);
            entity.Property(e => e.BankBranch).HasMaxLength(250);
            entity.Property(e => e.AccountName).HasMaxLength(250);
            entity.Property(e => e.AccountNumber).HasMaxLength(250);
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.UpdatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Employee).WithMany(p => p.VendorBank)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VendorBank_Employee");

            entity.HasOne(d => d.Vendor).WithMany(p => p.VendorBanks)
                .HasForeignKey(d => d.VendorId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VendorBank_Vendor");

            entity.HasOne(d => d.Bank).WithMany(p => p.VendorBanks)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_VendorBank_Bank");
        }
    }
    public class PaymentTermMap : IEntityTypeConfiguration<PaymentTerm>
    {
        public void Configure(EntityTypeBuilder<PaymentTerm> entity)
        {
            entity.ToTable("PaymentTerm", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Value).HasColumnType("decimal");
            entity.Property(e => e.Percent).HasColumnType("decimal");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class PaymentTermDetailMap : IEntityTypeConfiguration<PaymentTermDetail>
    {
        public void Configure(EntityTypeBuilder<PaymentTermDetail> entity)
        {
            entity.ToTable("PaymentTermDetail", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Type).HasColumnType("int");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.Value).HasColumnType("decimal(18, 4)");

            entity.HasOne(d => d.PaymentTerm)
                .WithMany(p => p.PaymentTermDetails)
                .HasForeignKey(d => d.PaymentTermId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PaymentTermDetail_PaymentTerm");
        }
    }
    public class PaymentMethodMap : IEntityTypeConfiguration<PaymentMethod>
    {
        public void Configure(EntityTypeBuilder<PaymentMethod> entity)
        {
            entity.ToTable("PaymentMethod", "po");

            entity.Property(e => e.Id).IsRequired(true).ValueGeneratedNever();
            entity.Property(e => e.Code).IsRequired(true).HasMaxLength(25).IsUnicode(false).HasColumnType("varchar");
            entity.Property(e => e.Name).IsRequired(true).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(400);
            entity.Property(e => e.Status).HasColumnType("int");
            entity.Property(e => e.CreatedBy).HasColumnType("uniqueidentifier");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasColumnType("uniqueidentifier");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class PurchaseOrderServiceAddMap : IEntityTypeConfiguration<PurchaseOrderServiceAdd>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrderServiceAdd> entity)
        {
            entity.ToTable("PurchaseOrderServiceAdd", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.CreatedByName).HasMaxLength(255);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Price).HasColumnType("money");

            entity.Property(e => e.ServiceAddName).HasMaxLength(250);

            entity.Property(e => e.UpdatedByName).HasMaxLength(255);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.PurchaseOrder)
                .WithMany(p => p.PurchaseOrderServiceAdds)
                .HasForeignKey(d => d.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PurchaseOrderServiceAdd_PurchaseOrder");

            entity.HasOne(d => d.ServiceAdd)
                .WithMany(p => p.PurchaseOrderServiceAdds)
                .HasForeignKey(d => d.ServiceAddId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_PurchaseOrderServiceAdd_ServiceAdd");
        }
    }
    public class CountryMap : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> entity)
        {
            entity.ToTable("Country", "po");

            entity.HasComment("PO.C.01_Danh mục quốc gia [po].[Country]");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.LocalName).HasMaxLength(255);

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.Note).HasMaxLength(500);

            entity.Property(e => e.ShortName).HasMaxLength(100);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class DistrictMap : IEntityTypeConfiguration<District>
    {
        public void Configure(EntityTypeBuilder<District> entity)
        {

            entity.ToTable("District", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.Note).HasMaxLength(500);

            entity.Property(e => e.ShortName).HasMaxLength(100);

            entity.Property(e => e.Status).HasDefaultValueSql("((1))");

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.StateProvince)
                .WithMany(p => p.Districts)
                .HasForeignKey(d => d.StateProvinceId)
                .HasConstraintName("FK_Districts_PK_StateProvince");

        }
    }

    public class StateProvinceMap : IEntityTypeConfiguration<StateProvince>
    {
        public void Configure(EntityTypeBuilder<StateProvince> entity)
        {

            entity.ToTable("State_province", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.Note).HasMaxLength(500);

            entity.Property(e => e.ShortName).HasMaxLength(100);

            entity.Property(e => e.Status).HasDefaultValueSql("((1))");

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Country)
                .WithMany(p => p.StateProvinces)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("FK_StateProvinces_PK_Country");
        }
    }


    public class WardMap : IEntityTypeConfiguration<Ward>
    {
        public void Configure(EntityTypeBuilder<Ward> entity)
        {

            entity.ToTable("Ward", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.Note).HasMaxLength(500);

            entity.Property(e => e.ShortName).HasMaxLength(100);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.District)
                .WithMany(p => p.Wards)
                .HasForeignKey(d => d.DistrictId)
                .HasConstraintName("FK_Ward_District");
        }
    }
    public class PurchaseRequestMap : IEntityTypeConfiguration<PurchaseRequest>
    {
        public void Configure(EntityTypeBuilder<PurchaseRequest> entity)
        {
            entity.ToTable("PurchaseRequest", "po");

            entity.HasComment("Danh sách đề nghị mua hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số đề nghị");

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Note).HasMaxLength(1000);
            entity.Property(e => e.CurrencyName).HasMaxLength(50).HasColumnType("nvarchar");
            entity.Property(e => e.CurrencyCode).HasMaxLength(50).HasColumnType("varchar");

            entity.Property(e => e.Proposal)
                .HasMaxLength(1000)
                .HasComment("Mục đích đề nghị");

            entity.Property(e => e.WatcherId).HasMaxLength(1000);
            entity.Property(e => e.PurchaseType).HasMaxLength(255);

            entity.Property(e => e.QuantityApproved).HasComment("Số lượng duyệt");

            entity.Property(e => e.Quantity).HasComment("Số lượng đề nghị");

            entity.Property(e => e.RequestByEmail).HasMaxLength(150);

            entity.Property(e => e.RequestByName).HasMaxLength(150);

            entity.Property(e => e.RequestDate).HasColumnType("datetime");

            entity.Property(e => e.Status).HasComment("Trạng thái: 1-Sử dụng, 0-Không sử dụng");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.PurchaseTypeNavigation)
                .WithMany(p => p.PurchaseRequests)
                .HasForeignKey(d => d.PurchaseTypeId)
                .HasConstraintName("FK_PurchaseRequest_PurchaseType");

        }
    }
    public class PurchaseRequestDetailMap : IEntityTypeConfiguration<PurchaseRequestDetail>
    {
        public void Configure(EntityTypeBuilder<PurchaseRequestDetail> entity)
        {
            entity.ToTable("PurchaseRequestDetail", "po");

            entity.HasComment("Chi tiết đề nghị mua");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.ChooseByDate).HasColumnType("datetime");

            entity.Property(e => e.ChooseByName).HasMaxLength(50);

            entity.Property(e => e.ChooseCurrency)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ChoosePrice).HasColumnType("money");

            entity.Property(e => e.ChooseServiceFee).HasColumnType("money");

            entity.Property(e => e.ChooseVendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ChooseVendorName).HasMaxLength(250);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.DeliveryDate)
                .HasColumnType("date")
                .HasComment("Ngày cần hàng");

            entity.Property(e => e.Note).HasMaxLength(500);

            entity.Property(e => e.Origin).HasMaxLength(250);

            entity.Property(e => e.PriorityLevel).HasComment("Mức độ ưu tiên: 0--Bình thường, 1--Gấp");

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductCodeKh)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Mã sản phẩm Kh");

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.ProductNameKh)
                .HasMaxLength(250)
                .HasComment("Tên sản phẩm Kh");

            entity.Property(e => e.PurchaseEmployeeCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Mã nhân viên mua hàng");

            entity.Property(e => e.PurchaseEmployeeId).HasComment("Mã id nhân viên mua hàng");

            entity.Property(e => e.PurchaseEmployeeName)
                .HasMaxLength(250)
                .HasComment("Tên nhân viên mua hàng");

            entity.Property(e => e.QuantityApproved).HasComment("Số lượng duyệt");

            entity.Property(e => e.Quantity).HasColumnType("decimal(18,5)").HasComment("Số lượng đề nghị");
            entity.Property(e => e.Classify).HasColumnType("int");
            entity.Property(e => e.SubQuantity).HasColumnType("decimal(18,5)").HasComment("Số lượng đề nghị");

            entity.Property(e => e.SectorCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Mã lĩnh vực");

            entity.Property(e => e.SectorId).HasComment("Mã id lĩnh vực");

            entity.Property(e => e.SectorName)
                .HasMaxLength(250)
                .HasComment("Tên lĩnh vực");

            entity.Property(e => e.ServiceFee).HasColumnType("money");

            entity.Property(e => e.Socode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SOCode");

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Đơn vị tính");

            entity.Property(e => e.UnitType).HasMaxLength(50);
            entity.Property(e => e.UnitName).HasMaxLength(50);

            entity.Property(e => e.UnitPrice)
                .HasColumnType("money")
                .HasComment("Đơn giá trước VAT");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(250);
            entity.Property(e => e.PriceListName).HasMaxLength(250);

            entity.HasOne(d => d.PurchaseRequest)
                .WithMany(p => p.PurchaseRequestDetails)
                .HasForeignKey(d => d.PurchaseRequestId)
                .HasConstraintName("FK_PurchaseRequestDetail_PurchaseRequest");
        }
    }
    public class PurchaseRequestMappingOrderMap : IEntityTypeConfiguration<PurchaseRequestMappingOrder>
    {
        public void Configure(EntityTypeBuilder<PurchaseRequestMappingOrder> entity)
        {
            entity.ToTable("PurchaseRequestMappingOrder", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();


            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.PurchaseRequestMappingOrders)
                .HasForeignKey(d => d.PurchaseOrderId)
                .HasConstraintName("FK_PurchaseRequestMappingOrder_PurchaseOrder");

            entity.HasOne(d => d.PurchaseProduct).WithMany(p => p.PurchaseRequestMappingOrders)
                .HasForeignKey(d => d.PurchaseProductId)
                .HasConstraintName("FK_PurchaseRequestMappingOrder_PurchaseProduct");

            entity.HasOne(d => d.PurchaseRequestDetail).WithMany(p => p.PurchaseRequestMappingOrders)
                .HasForeignKey(d => d.PurchaseRequestDetailId)
                .HasConstraintName("FK_PurchaseRequestMappingOrder_PurchaseRequestDetail");
        }
    }
    public class ExpectedDeliveryMap : IEntityTypeConfiguration<ExpectedDelivery>
    {
        public void Configure(EntityTypeBuilder<ExpectedDelivery> entity)
        {
            entity.ToTable("ExpectedDelivery", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ExpectedDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.HasOne(d => d.PurchaseProduct)
                .WithMany(p => p.ExpectedDelivery)
                .HasForeignKey(d => d.PurchaseProductId)
                .HasConstraintName("FK_ExpectedDelivery_PurchaseProduct");
        }
    }
    public class PurchaseTypeMap : IEntityTypeConfiguration<PurchaseType>
    {
        public void Configure(EntityTypeBuilder<PurchaseType> entity)
        {
            entity.ToTable("PurchaseType", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(255);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Description).HasMaxLength(1000);

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.UpdatedByName).HasMaxLength(255);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class PurchaseContractMap : IEntityTypeConfiguration<PurchaseContract>
    {
        public void Configure(EntityTypeBuilder<PurchaseContract> entity)
        {
            entity.ToTable("PurchaseContract", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.AbstractText).HasMaxLength(400);
            entity.Property(e => e.ApproveByName).HasMaxLength(150);

            entity.Property(e => e.ApproveComment).HasMaxLength(1000);

            entity.Property(e => e.ApproveDate).HasColumnType("datetime");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ContractTermContent).HasColumnType("ntext");

            entity.Property(e => e.ContractTermId).HasComment("Điều khoản thanh toán");

            entity.Property(e => e.ContractTermName).HasMaxLength(255);

            entity.Property(e => e.ContractTypeName).HasMaxLength(255);

            entity.Property(e => e.CreatedByName).HasMaxLength(255);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CurrencyName).HasMaxLength(50);

            entity.Property(e => e.DeliveryAddress).HasMaxLength(500);

            entity.Property(e => e.DeliveryDate)
                .HasColumnType("date")
                .HasComment("Hạn giao hàng");

            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.EndDate)
                .HasColumnType("date")
                .HasComment("Thời gian kết thúc hiệu lực");

            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.File).HasColumnType("ntext");

            entity.Property(e => e.FromOrder)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.FromOrderEndDate).HasColumnType("date");

            entity.Property(e => e.FromOrderStartDate).HasColumnType("date");

            entity.Property(e => e.GroupEmployeeName).HasMaxLength(255);

            entity.Property(e => e.LiquidationDate).HasColumnType("datetime");

            entity.Property(e => e.LiquidationReason).HasMaxLength(500);

            entity.Property(e => e.Name).HasMaxLength(250);

            entity.Property(e => e.Note).HasMaxLength(1000);

            entity.Property(e => e.PaymentDate)
                .HasColumnType("date")
                .HasComment("Hạn thanh toán");

            entity.Property(e => e.PaymentMethodId).HasComment("Điều khoản thanh toán");

            entity.Property(e => e.PaymentMethodName).HasMaxLength(255);

            entity.Property(e => e.PaymentTermId).HasComment("Điều khoản thanh toán");

            entity.Property(e => e.PaymentTermName).HasMaxLength(255);

            entity.Property(e => e.PurchaseEmployeeName).HasMaxLength(255);

            entity.Property(e => e.RepresentedPurchase)
                .HasMaxLength(255)
                .HasComment("Đại diện bên mua");

            entity.Property(e => e.RepresentedSale)
                .HasMaxLength(255)
                .HasComment("Đại diện bên bán");

            entity.Property(e => e.SignDate)
                .HasColumnType("datetime")
                .HasComment("Ngày ký hợp đồng");

            entity.Property(e => e.StartDate)
                .HasColumnType("date")
                .HasComment("Thời gian bắt đầu hiệu lực");

            entity.Property(e => e.Status).HasComment("0- Nháp, 1-Đã xác nhận, 2-Huỷ");

            entity.Property(e => e.TaxCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UpdatedByName).HasMaxLength(255);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.ValueImplemented).HasColumnType("money");

            entity.Property(e => e.ValueLiquidation).HasColumnType("money");

            entity.Property(e => e.ValuePaid).HasColumnType("money");

            entity.Property(e => e.VendorAddress).HasMaxLength(500);

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorContactName).HasMaxLength(255);

            entity.Property(e => e.VendorName).HasMaxLength(250);

            //entity.HasOne(d => d.Terms)
            //    .WithMany(p => p.PurchaseContracts)
            //    .HasForeignKey(d => d.ContractTermId)
            //    .OnDelete(DeleteBehavior.NoAction)
            //    .HasConstraintName("FK_PurchaseContract_Terms");

            //entity.HasOne(d => d.ContractType)
            //    .WithMany(p => p.PurchaseContracts)
            //    .HasForeignKey(d => d.ContractTypeId)
            //    .OnDelete(DeleteBehavior.SetNull)
            //    .HasConstraintName("FK_PurchaseContract_ContractType");

            //entity.HasOne(d => d.PaymentMethod)
            //    .WithMany(p => p.PurchaseContracts)
            //    .HasForeignKey(d => d.PaymentMethodId)
            //    .OnDelete(DeleteBehavior.SetNull)
            //    .HasConstraintName("FK_PurchaseContract_PaymentMethod");

            //entity.HasOne(d => d.PaymentTerm)
            //    .WithMany(p => p.PurchaseContracts)
            //    .HasForeignKey(d => d.PaymentTermId)
            //    .OnDelete(DeleteBehavior.SetNull)
            //    .HasConstraintName("FK_PurchaseContract_PaymentTerm");
        }
    }

    public class TermsMap : IEntityTypeConfiguration<Terms>
    {
        public void Configure(EntityTypeBuilder<Terms> entity)
        {
            entity.ToTable("Terms", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Description).HasColumnType("ntext");

            entity.Property(e => e.Name).HasMaxLength(250);

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class ContractTypeMap : IEntityTypeConfiguration<ContractType>
    {
        public void Configure(EntityTypeBuilder<ContractType> entity)
        {
            entity.ToTable("ContractType", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(250);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.UpdatedByName).HasMaxLength(250);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class PurchaseRecommendMap : IEntityTypeConfiguration<PurchaseRecommend>
    {
        public void Configure(EntityTypeBuilder<PurchaseRecommend> entity)
        {
            entity.ToTable("PurchaseRecommend", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số đề nghị");
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CurrencyName).HasMaxLength(50);
            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasComment("Ngày tạo");
            entity.Property(e => e.Note).HasMaxLength(1000);
            entity.Property(e => e.Status).HasComment("Trạng thái");
            entity.Property(e => e.WatcherId).HasMaxLength(1000);
            entity.Property(e => e.TypeWorkflow).HasComment("Quy trình duyệt");
            entity.Property(e => e.UpdatedByName).HasMaxLength(150);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class PurchaseRecommendDetailMap : IEntityTypeConfiguration<PurchaseRecommendDetail>
    {
        public void Configure(EntityTypeBuilder<PurchaseRecommendDetail> entity)
        {
            entity.ToTable("PurchaseRecommendDetails", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Note).HasMaxLength(1000);

            entity.Property(e => e.Note1).HasMaxLength(1000);

            entity.Property(e => e.Note2).HasMaxLength(1000);

            entity.Property(e => e.Note3).HasMaxLength(1000);

            entity.Property(e => e.QuantityRecommende).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.UnitPrice1).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.UnitPrice2).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.UnitPrice3).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.VendorName1).HasMaxLength(250);

            entity.Property(e => e.VendorName2).HasMaxLength(250);

            entity.Property(e => e.VendorName3).HasMaxLength(250);
            entity.HasOne(d => d.PurchaseRecommend)
                .WithMany(p => p.PurchaseRecommendDetails)
                .HasForeignKey(d => d.PurchaseRecommendId)
                .HasConstraintName("FK_PurchaseRecommendDetails_PurchaseRecommend1");

            entity.HasOne(d => d.PurchaseRequestDetail)
                .WithMany(p => p.PurchaseRecommendDetails)
                .HasForeignKey(d => d.PurchaseRequestDetailId)
                .HasConstraintName("FK_PurchaseRecommendDetails_PurchaseRecommend");
        }
    }
    public class PurchaseOrderMap : IEntityTypeConfiguration<PurchaseOrder>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrder> entity)
        {
            entity.ToTable("PurchaseOrder", "po");

            entity.HasComment("Danh sách đơn hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.ToTable("PurchaseOrder", "po");

            entity.HasComment("Đơn mua hàng");

            entity.Property(e => e.AddressShipping)
                .HasMaxLength(500)
                .HasComment("Địa chỉ giao hàng");

            entity.Property(e => e.AmountPayment)
                .HasColumnType("decimal(30, 10)")
                .HasComment("");

            entity.Property(e => e.ApproveByName).HasMaxLength(150);

            entity.Property(e => e.ApproveComment).HasMaxLength(1000);

            entity.Property(e => e.ApproveDate).HasColumnType("datetime");

            entity.Property(e => e.Calculation)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ContractCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(250);

            entity.Property(e => e.CreatedByType).HasComment("Được tạo bởi loại:  1: Hợp đồng, 2: Sản phẩm chờ mua, 3: Đề nghị mua");

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CurrencyName).HasMaxLength(150);

            entity.Property(e => e.DateField1).HasColumnType("datetime");

            entity.Property(e => e.DateField2).HasColumnType("datetime");

            entity.Property(e => e.DateField3).HasColumnType("datetime");

            entity.Property(e => e.DateField4).HasColumnType("datetime");

            entity.Property(e => e.DateField5).HasColumnType("datetime");

            entity.Property(e => e.DebtDay).HasComment("Số ngày được nợ");

            entity.Property(e => e.DecimalField1)
                .HasColumnType("decimal(18, 5)")
                .HasComment("Số lượng NG (tổng)");

            entity.Property(e => e.DecimalField10).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField2).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField3).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField4).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField5).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField6).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField7).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField8).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DecimalField9).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.DeliveryAddress).HasMaxLength(450);

            entity.Property(e => e.DeliveryCondition)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Điều kiện giao hàng");

            entity.Property(e => e.DeliveryCountry).HasMaxLength(250);

            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");

            entity.Property(e => e.DeliveryDistrict).HasMaxLength(250);

            entity.Property(e => e.DeliveryMethodName).HasMaxLength(255);

            entity.Property(e => e.DeliveryProvince).HasMaxLength(250);

            entity.Property(e => e.DeliveryWard).HasMaxLength(250);

            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.EmployeeContactCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Người liên hệ");

            entity.Property(e => e.EmployeeContactId).HasComment("Người liên hệ");

            entity.Property(e => e.EmployeeContactName)
                .HasMaxLength(350)
                .HasComment("Người liên hệ");

            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.ExpectedDate)
                .HasColumnType("datetime")
                .HasComment("Ngày nhận hàng dự kiến");

            entity.Property(e => e.File).HasColumnType("ntext");

            entity.Property(e => e.FromContractEndDate).HasColumnType("date");

            entity.Property(e => e.FromContractStartDate).HasColumnType("date");

            entity.Property(e => e.GroupEmployeeCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.GroupEmployeeId).HasComment("Bộ phận sử dụng");

            entity.Property(e => e.GroupEmployeeName).HasMaxLength(255);

            entity.Property(e => e.HasInvoice).HasComment("Hóa đơn");

            entity.Property(e => e.ImportWarehouseForm).HasComment("Hình thức nhập kho");

            entity.Property(e => e.IntField1)
                .HasDefaultValueSql("((0))")
                .HasComment("Trạng thái kiểm tra. 0-Chưa, 1-Đang, 2-Hoàn thành");

            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");

            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.IsCreatedByContract).HasComment("Là đơn hàng tạo từ hợp đồng");

            entity.Property(e => e.IsCreatedContract).HasComment("Là đơn hàng tạo hợp đồng");

            entity.Property(e => e.Note).HasMaxLength(1000);

            entity.Property(e => e.ObjectDeclareTax)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ObjectDeclareTaxName)
                .HasMaxLength(250);

            entity.Property(e => e.PaymentDate)
                .HasColumnType("datetime")
                .HasComment("Hạn thanh toán");

            entity.Property(e => e.PaymentMethodCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.PaymentMethodId).HasComment("Điều khoản thanh toán");

            entity.Property(e => e.PaymentMethodName).HasMaxLength(255);

            entity.Property(e => e.PaymentStatus).HasComment("0: Chưa thanh toán, 1 - thanh toán một phần, 2- đã thanh toán");

            entity.Property(e => e.PaymentTermId).HasComment("Điều khoản thanh toán");

            entity.Property(e => e.PaymentTermName).HasMaxLength(455);

            entity.Property(e => e.PriceListName).HasMaxLength(455);

            entity.Property(e => e.PurchaseDate)
                .HasColumnType("datetime")
                .HasComment("Ngày đặt hàng");

            entity.Property(e => e.PurchaseEmployeeCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.PurchaseEmployeeName).HasMaxLength(255);

            entity.Property(e => e.PurchaseForm).HasComment("0: Chưa thanh toán, 1 - thanh toán một phần, 2- đã thanh toán");

            entity.Property(e => e.PurchaseRequestCode)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.PurchaseTermsContent).HasColumnType("ntext");

            entity.Property(e => e.PurchaseTermsId).HasComment("Điều khoản thanh toán");

            entity.Property(e => e.PurchaseTermsName).HasMaxLength(455);

            entity.Property(e => e.PurchaseType).HasMaxLength(455);

            entity.Property(e => e.PurchaseTypeId).HasComment("Loại đơn mua");

            entity.Property(e => e.ReceiptStatus).HasComment("Trạng thái đặt hàng: 0 CHưa đặt hàng, 1 đã đặt hàng");

            entity.Property(e => e.ShippingMethodName).HasMaxLength(255);

            entity.Property(e => e.Status).HasComment("Trạng thái: 0-Nháp, 1-Đã xác nhận, 2-Hủy");

            entity.Property(e => e.TextField1).HasMaxLength(500);

            entity.Property(e => e.TextField10).HasMaxLength(500);

            entity.Property(e => e.TextField11).HasMaxLength(500);

            entity.Property(e => e.TextField12).HasMaxLength(500);

            entity.Property(e => e.TextField13).HasMaxLength(500);

            entity.Property(e => e.TextField14).HasMaxLength(500);

            entity.Property(e => e.TextField15).HasMaxLength(500);

            entity.Property(e => e.TextField2).HasMaxLength(500);

            entity.Property(e => e.TextField3).HasMaxLength(500);

            entity.Property(e => e.TextField4).HasMaxLength(500);

            entity.Property(e => e.TextField5).HasMaxLength(500);

            entity.Property(e => e.TextField6).HasMaxLength(500);

            entity.Property(e => e.TextField7).HasMaxLength(500);

            entity.Property(e => e.TextField8).HasMaxLength(500);

            entity.Property(e => e.TextField9).HasMaxLength(500);

            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.TypeWorkflow).HasComment("Quy trình duyệt");

            entity.Property(e => e.UpdatedByName).HasMaxLength(250);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.VendorAddress).HasMaxLength(1000);

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(500);

            entity.Property(e => e.WarehouseCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Kho");

            entity.Property(e => e.WarehouseId).HasComment("Kho");

            entity.Property(e => e.WarehouseName).HasMaxLength(450);

            entity.Property(e => e.WatcherId)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasComment("LoginId ucra người có quyền nhìn thấy phiếu");


            entity.HasOne(d => d.Terms)
                .WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.PurchaseTermsId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_PurchaseOrder_Terms");

            entity.HasOne(d => d.Contract)
                .WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_PurchaseOrder_PurchaseContract");

            entity.HasOne(d => d.DeliveryMethod)
                .WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.DeliveryMethodId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_PurchaseOrder_DeliveryMethod");

            entity.HasOne(d => d.GroupEmployee)
                .WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.GroupEmployeeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PurchaseOrder_GroupEmployee");

            entity.HasOne(d => d.PaymentMethod)
                .WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_PurchaseOrder_PaymentMethod");

            entity.HasOne(d => d.PurchaseTypeNavigation)
                .WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.PurchaseTypeId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_PurchaseOrder_PurchaseType");

            entity.HasOne(d => d.ShippingMethod)
                .WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.ShippingMethodId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_PurchaseOrder_ShippingMethod");

        }
    }
    public class PurchaseProductMap : IEntityTypeConfiguration<PurchaseProduct>
    {
        public void Configure(EntityTypeBuilder<PurchaseProduct> entity)
        {
            entity.ToTable("PurchaseProduct", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.ActualQuantityReturned).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.Amount)
                .HasColumnType("decimal(30, 10)")
                .HasComment("Thành tiền");


            entity.Property(e => e.AmountTax).HasColumnType("decimal(30, 10)");


            entity.Property(e => e.ContractDetailId).HasComment("Guid chi tiết hợp đồng tạo chi tiết đơn hàng");

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.CustomerCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CustomerName).HasMaxLength(250);

            entity.Property(e => e.DateField1).HasColumnType("datetime");

            entity.Property(e => e.DateField2).HasColumnType("datetime");

            entity.Property(e => e.DateField3).HasColumnType("datetime");

            entity.Property(e => e.DateField4).HasColumnType("datetime");

            entity.Property(e => e.DateField5).HasColumnType("datetime");

            entity.Property(e => e.DecimalField1).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.DecimalField10).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.DecimalField2).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.DecimalField3).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.DecimalField4).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.DecimalField5).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.DecimalField6).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.DecimalField7).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.DecimalField8).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.DecimalField9).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.DiscountAmount)
                .HasColumnType("decimal(30, 10)")
                .HasComment("Chiết khấu");

            entity.Property(e => e.DiscountAmountDistribution)
                .HasColumnType("decimal(30, 10)")
                .HasComment("Tiền chiết khấu phân bổ");

            entity.Property(e => e.DiscountPercent)
                .HasColumnType("decimal(30, 10)")
                .HasComment("% Chiết khấu");

            entity.Property(e => e.DiscountType).HasComment("Loại chiết khấu: 0-Phần trăm, 1-Giá trị");

            entity.Property(e => e.ExpectedDate)
                .HasColumnType("datetime")
                .HasComment("Ngày nhận hàng dự kiến");

            entity.Property(e => e.Mass)
                .HasColumnType("decimal(30, 10)")
                .HasComment("Khối lượng(Kg)");

            entity.Property(e => e.Note).HasMaxLength(1000);

            entity.Property(e => e.OrderDetailId).HasComment("Guid chi tiết đơn hàng tạo chi tiết hợp đồng");

            entity.Property(e => e.Origin).HasMaxLength(250);

            entity.Property(e => e.PriceListName).HasMaxLength(250);

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductCodeNcc)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductImage).HasMaxLength(250);

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.ProductNameNcc).HasMaxLength(250);

            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.PurchaseRequestCode).HasMaxLength(50);

            entity.Property(e => e.Quantity).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.QuantityEnd)
                .HasColumnType("decimal(30, 10)")
                .HasComment("Số lượng kết thúc");

            entity.Property(e => e.QuantityImported).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.QuantityNg)
                .HasColumnType("decimal(30, 10)")
                .HasColumnName("QuantityNG")
                .HasComment("Số lượng NG");

            entity.Property(e => e.QuantityReturned).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.RequestDate).HasColumnType("datetime");

            entity.Property(e => e.SaleOrderNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số đơn hàng bán");

            entity.Property(e => e.SpecificationCode1)
                .HasMaxLength(250)
                .HasComment("Mã quy cách 1");

            entity.Property(e => e.SpecificationCode10)
                .HasMaxLength(250)
                .HasComment("Mã quy cách 10");

            entity.Property(e => e.SpecificationCode2)
                .HasMaxLength(250)
                .HasComment("Mã quy cách 2");

            entity.Property(e => e.SpecificationCode3)
                .HasMaxLength(250)
                .HasComment("Mã quy cách 3");

            entity.Property(e => e.SpecificationCode4)
                .HasMaxLength(250)
                .HasComment("Mã quy cách 4");

            entity.Property(e => e.SpecificationCode5)
                .HasMaxLength(250)
                .HasComment("Mã quy cách 5");

            entity.Property(e => e.SpecificationCode6)
                .HasMaxLength(250)
                .HasComment("Mã quy cách 6");

            entity.Property(e => e.SpecificationCode7)
                .HasMaxLength(250)
                .HasComment("Mã quy cách 7");

            entity.Property(e => e.SpecificationCode8)
                .HasMaxLength(250)
                .HasComment("Mã quy cách 8");

            entity.Property(e => e.SpecificationCode9)
                .HasMaxLength(250)
                .HasComment("Mã quy cách 9");

            entity.Property(e => e.SubQuantity)
                .HasColumnType("decimal(30, 10)")
                .HasComment("Số lượng quy đổi");

            entity.Property(e => e.SubUnitCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Đơn vị tính");

            entity.Property(e => e.SubUnitName)
                .HasMaxLength(50)
                .HasComment("Tên đơn vị tính QĐ");

            entity.Property(e => e.Tax).HasMaxLength(150);

            entity.Property(e => e.TaxRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.TextField1).HasMaxLength(500);

            entity.Property(e => e.TextField10).HasMaxLength(500);

            entity.Property(e => e.TextField11).HasMaxLength(500);

            entity.Property(e => e.TextField12).HasMaxLength(500);

            entity.Property(e => e.TextField13).HasMaxLength(500);

            entity.Property(e => e.TextField14).HasMaxLength(500);

            entity.Property(e => e.TextField15).HasMaxLength(500);

            entity.Property(e => e.TextField2)
                .HasMaxLength(500)
                .HasComment("Loại sản phẩm");

            entity.Property(e => e.TextField3)
                .HasMaxLength(500)
                .HasComment("Hạng mục");

            entity.Property(e => e.TextField4)
                .HasMaxLength(500)
                .HasComment("Quy cách");

            entity.Property(e => e.TextField5).HasMaxLength(500);

            entity.Property(e => e.TextField6).HasMaxLength(500);

            entity.Property(e => e.TextField7).HasMaxLength(500);

            entity.Property(e => e.TextField8).HasMaxLength(500);

            entity.Property(e => e.TextField9).HasMaxLength(500);

            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(30, 10)")
                .HasComment("Tổng tiền sau CK");

   
            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Đơn vị tính");

            entity.Property(e => e.UnitName).HasMaxLength(50);

            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(30, 10)")
                .HasComment("Đơn giá");

            entity.Property(e => e.UnitPriceDepartment)
                .HasColumnType("decimal(30, 10)")
                .HasComment("Thương lượng giá");

            entity.Property(e => e.UnitPriceNegotiate)
                .HasColumnType("decimal(30, 10)")
                .HasComment("Thương lượng giá");

            entity.Property(e => e.UnitRate).HasColumnType("decimal(30, 10)");

            entity.Property(e => e.UnitType)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.WarehouseCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.WarehouseName).HasMaxLength(250);

            entity.HasOne(d => d.Contract)
                .WithMany(p => p.PurchaseProducts)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_PurchaseProduct_PurchaseContract");

            entity.HasOne(d => d.PurchaseOrder)
                .WithMany(p => p.PurchaseProducts)
                .HasForeignKey(d => d.PurchaseOrderId)
                .HasConstraintName("FK_PurchaseProduct_PurchaseOrder");
        }
    }
    public class OrderMappingContractMap : IEntityTypeConfiguration<OrderMappingContract>
    {
        public void Configure(EntityTypeBuilder<OrderMappingContract> entity)
        {
            entity.ToTable("OrderMappingContract", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.OrderCode).HasMaxLength(50);
            entity.Property(e => e.ContractCode).HasMaxLength(50);
            entity.Property(e => e.Detail).HasColumnType("text");
            entity.Property(e => e.Type).HasColumnType("int");

            entity.HasOne(d => d.PurchaseOrder)
                .WithMany(p => p.OrderMappingContracts)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_OrderMappingContract_PurchaseOrder");

            entity.HasOne(d => d.PurchaseContract)
                .WithMany(p => p.OrderMappingContracts)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_OrderMappingContract_PurchaseContract");
        }
    }
    public class PaymentPlanMap : IEntityTypeConfiguration<PaymentPlan>
    {
        public void Configure(EntityTypeBuilder<PaymentPlan> entity)
        {
            entity.ToTable("PaymentPlan", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.PurchaseOrderId).IsRequired();
            entity.Property(e => e.TypePayment).HasColumnType("int");
            entity.Property(e => e.DisplayOrder).HasColumnType("int");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.Percent).HasColumnType("decimal");
            entity.Property(e => e.Amount).HasColumnType("decimal");
            entity.Property(e => e.Note).HasMaxLength(1000);
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.HasOne(d => d.PurchaseOrder)
                .WithMany(d => d.PaymentPlans)
                .HasForeignKey(d => d.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PaymentPlan_PurchaseOrder");
        }
    }
    public class OrderPaidMap : IEntityTypeConfiguration<OrderPaid>
    {
        public void Configure(EntityTypeBuilder<OrderPaid> entity)
        {
            entity.ToTable("OrderPaid", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.OrderId).IsRequired();
            entity.Property(e => e.OrderCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Number).HasMaxLength(50);
            entity.Property(e => e.Type).HasColumnType("int");
            entity.Property(e => e.DisplayOrder).HasColumnType("int");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.Value).HasColumnType("decimal");
            entity.Property(e => e.Note).HasMaxLength(1000);
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.HasOne(d => d.PurchaseOrder)
                .WithMany(d => d.OrderPaids)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OrderPaid_PurchaseOrder");
        }
    }
    public class PaymentInfomationMap : IEntityTypeConfiguration<PaymentInfomation>
    {
        public void Configure(EntityTypeBuilder<PaymentInfomation> entity)
        {
            entity.ToTable("PaymentInfomation", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.RecordId).IsRequired();
            entity.Property(e => e.RecordCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.VendorCode).HasMaxLength(50);
            entity.Property(e => e.VendorName).HasMaxLength(400);
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Type).HasColumnType("int");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.PaymentMethodName).HasColumnType("nvarchar");
            entity.Property(e => e.AccBankReceiveNumber).HasColumnType("varchar");
            entity.Property(e => e.AccBankReceiveName).HasColumnType("nvarchar");
            entity.Property(e => e.EmployeeCode).HasColumnType("varchar");
            entity.Property(e => e.EmployeeName).HasColumnType("nvarchar");
            entity.Property(e => e.Amount).HasColumnType("decimal");
            entity.Property(e => e.Status).HasColumnType("int");
            entity.Property(e => e.Reason).HasMaxLength(1000);
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.HasOne(d => d.PaymentInfo)
                .WithMany(d => d.PaymentInfomations)
                .HasForeignKey(d => d.PaymentInfomationId)
                .HasConstraintName("FK_PaymentInfomation_PaymentInfomation");
        }
    }
    public class OrderInvoiceMap : IEntityTypeConfiguration<OrderInvoice>
    {
        public void Configure(EntityTypeBuilder<OrderInvoice> entity)
        {
            entity.ToTable("OrderInvoice", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.OrderId).IsRequired();
            entity.Property(e => e.OrderCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.FormNo).HasMaxLength(50);
            entity.Property(e => e.Serial).HasMaxLength(50);
            entity.Property(e => e.Number).HasMaxLength(50);
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.Value).HasColumnType("decimal");
            entity.Property(e => e.Note).HasMaxLength(1000);
            entity.Property(e => e.DisplayOrder).HasColumnType("int");
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.HasOne(d => d.PurchaseOrder)
                .WithMany(d => d.OrderInvoices)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OrderInvoice_PurchaseOrder");
        }
    }
    public class EmployeeMap : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> entity)
        {
            entity.ToTable("Employee", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Country).HasMaxLength(255);
            entity.Property(e => e.CreatedByName).HasMaxLength(255);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.District).HasMaxLength(255);
            entity.Property(e => e.Email)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Gender).HasComment("Giới tính. 0-Nam, 1-Nữ, 2-Khác. Chỉ hiện thị khi Type = 0");
            entity.Property(e => e.GroupEmployee).HasMaxLength(255);
            entity.Property(e => e.Image)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(400);
            entity.Property(e => e.Phone)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Province).HasMaxLength(255);
            entity.Property(e => e.TaxCode)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.Ward).HasMaxLength(255);
        }
    }
    public class GroupEmployeeMap : IEntityTypeConfiguration<GroupEmployee>
    {
        public void Configure(EntityTypeBuilder<GroupEmployee> entity)
        {
            entity.ToTable("GroupEmployee", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(255);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Description).HasMaxLength(1000);

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.UpdatedByName).HasMaxLength(255);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class GroupEmployeeMappingMap : IEntityTypeConfiguration<GroupEmployeeMapping>
    {
        public void Configure(EntityTypeBuilder<GroupEmployeeMapping> entity)
        {
            entity.ToTable("GroupEmployee_Mapping", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.GroupEmployee)
                .WithMany(p => p.GroupEmployeeMappings)
                .HasForeignKey(d => d.GroupEmployeeId)
                .HasConstraintName("FK_GroupEmployee_Mapping_GroupEmployee");

        }
    }
    public class ShippingMethodMap : IEntityTypeConfiguration<ShippingMethod>
    {
        public void Configure(EntityTypeBuilder<ShippingMethod> entity)
        {
            entity.ToTable("ShippingMethod", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(250);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.UpdatedByName).HasMaxLength(250);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class ServiceAddMap : IEntityTypeConfiguration<ServiceAdd>
    {
        public void Configure(EntityTypeBuilder<ServiceAdd> entity)
        {
            entity.ToTable("ServiceAdd", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.MaxPrice).HasColumnType("money");

            entity.Property(e => e.MinPrice).HasColumnType("money");

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(400);

            entity.Property(e => e.Price).HasColumnType("money");

            entity.Property(e => e.PriceSyntax).HasMaxLength(500);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class StatusMap : IEntityTypeConfiguration<Status>
    {
        public void Configure(EntityTypeBuilder<Status> entity)
        {
            entity.ToTable("Status", "po");

            entity.HasComment("Danh sách trạng thái");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.ActivitiesType).HasComment("Loại hành động: 0-Chưa thực hiện, 1-Đang thực hiện, 2-Hoàn thành");

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Description).HasMaxLength(250);

            entity.Property(e => e.StatusName)
                .HasMaxLength(250)
                .HasComment("Tên trạng thái");

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class TaxCategoryMap : IEntityTypeConfiguration<TaxCategory>
    {
        public void Configure(EntityTypeBuilder<TaxCategory> entity)
        {
            entity.ToTable("TaxCategory", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Group)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Name).HasMaxLength(400);

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class ReturnOrderMap : IEntityTypeConfiguration<ReturnOrder>
    {
        public void Configure(EntityTypeBuilder<ReturnOrder> entity)
        {
            entity.ToTable("ReturnOrder", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApproveByName).HasMaxLength(250);
            entity.Property(e => e.ApproveComment).HasMaxLength(1000);
            entity.Property(e => e.ApproveDate).HasColumnType("datetime");
            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedByName).HasMaxLength(255);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CurrencyName).HasMaxLength(250);
            entity.Property(e => e.Note).HasMaxLength(1000);
            entity.Property(e => e.OrderCode)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.ReturnDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.WarehouseCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Kho");
            entity.Property(e => e.WarehouseId).HasComment("Kho");
            entity.Property(e => e.WarehouseName).HasMaxLength(250);
        }
    }
    public class ReturnOrderProductMap : IEntityTypeConfiguration<ReturnOrderProduct>
    {
        public void Configure(EntityTypeBuilder<ReturnOrderProduct> entity)
        {
            entity.ToTable("ReturnOrderProduct", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ProductCode)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProductImage).HasMaxLength(250);
            entity.Property(e => e.ProductName)
                .IsRequired()
                .HasMaxLength(300);
            entity.Property(e => e.Tax).HasMaxLength(150);
            entity.Property(e => e.UnitPrice).HasColumnType("money");

            entity.HasOne(d => d.PurchaseProduct).WithMany(p => p.ReturnOrderProducts)
                .HasForeignKey(d => d.PurchaseProductId)
                .HasConstraintName("FK_ReturnOrderProduct_PurchaseProduct");

            entity.HasOne(d => d.ReasonReturn).WithMany(p => p.ReturnOrderProducts)
                .HasForeignKey(d => d.ReasonReturnId)
                .HasConstraintName("FK_ReturnOrderProduct_ReasonReturn");

            entity.HasOne(d => d.ReturnOrder).WithMany(p => p.ReturnOrderProducts)
                .HasForeignKey(d => d.ReturnOrderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ReturnOrderProduct_ReturnOrder");
        }
    }
    public class ImportWarehouseMap : IEntityTypeConfiguration<ImportWarehouse>
    {
        public void Configure(EntityTypeBuilder<ImportWarehouse> entity)
        {
            entity.ToTable("ImportWarehouse", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.AsnCode).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.ApproveByName).HasMaxLength(150);

            entity.Property(e => e.ApproveComment).HasMaxLength(1000);

            entity.Property(e => e.ApproveDate).HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Country).HasMaxLength(250);

            entity.Property(e => e.CreatedByName).HasMaxLength(255);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.DeliveryMethodName).HasMaxLength(255);

            entity.Property(e => e.Description).HasMaxLength(1000);

            entity.Property(e => e.District).HasMaxLength(250);

            entity.Property(e => e.ExpectedDate).HasColumnType("datetime");
            entity.Property(e => e.RequestDate).HasColumnType("datetime");

            entity.Property(e => e.Note).HasMaxLength(1000);

            entity.Property(e => e.OrderCode)
                .HasMaxLength(1500)
                .IsUnicode(false);

            entity.Property(e => e.Province).HasMaxLength(250);

            entity.Property(e => e.Reason).HasMaxLength(250);

            entity.Property(e => e.ReceiptStatus).HasComment("Trạng thái nhận hàng: 0-Chờ nhập kho, 1-Nhập kho 1 phần, 2-Đã nhập kho");

            entity.Property(e => e.ShippingMethodName).HasMaxLength(255);

            entity.Property(e => e.UpdatedByName).HasMaxLength(255);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(300);

            entity.Property(e => e.Ward).HasMaxLength(250);

            entity.Property(e => e.WarehouseCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Kho");

            entity.Property(e => e.WarehouseId).HasComment("Kho");

            entity.Property(e => e.WarehouseName).HasMaxLength(250);
            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.EmployeeName).HasMaxLength(250);
        }
    }
    public class ImportWarehouseProductMap : IEntityTypeConfiguration<ImportWarehouseProduct>
    {
        public void Configure(EntityTypeBuilder<ImportWarehouseProduct> entity)
        {

            entity.ToTable("ImportWarehouseProduct", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ExpectedDate).HasColumnType("datetime");
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.Origin).HasMaxLength(250);
            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProductImage).HasMaxLength(250);
            entity.Property(e => e.ProductName).HasMaxLength(250);
            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.QuantityRequest).HasDefaultValueSql("((0))");
            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Đơn vị tính");
            entity.Property(e => e.UnitName).HasMaxLength(50);
            entity.Property(e => e.UnitType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedByName).HasMaxLength(150);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.ExpectedDelivery)
                .WithMany(p => p.ImportWarehouseProducts)
                .HasForeignKey(d => d.ExpectedDeliveryId)
                .HasConstraintName("FK_ImportWarehouseProduct_ExpectedDelivery");

            entity.HasOne(d => d.ImportWarehouse).WithMany(p => p.ImportWarehouseProducts)
                .HasForeignKey(d => d.ImportWarehouseId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ImportWarehouseProduct_ImportWarehouse");

            entity.HasOne(d => d.PurchaseProduct).WithMany(p => p.ImportWarehouseProducts)
                .HasForeignKey(d => d.PurchaseProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ImportWarehouseProduct_PurchaseProduct");
        }
    }
    public class ReasonImportMap : IEntityTypeConfiguration<ReasonImport>
    {
        public void Configure(EntityTypeBuilder<ReasonImport> entity)
        {
            entity.ToTable("ReasonImport", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedByName).HasMaxLength(255);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class ReasonReturnMap : IEntityTypeConfiguration<ReasonReturn>
    {
        public void Configure(EntityTypeBuilder<ReasonReturn> entity)
        {
            entity.ToTable("ReasonReturn", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedByName).HasMaxLength(255);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public class PaymentRequestMap : IEntityTypeConfiguration<PaymentRequest>
    {
        public void Configure(EntityTypeBuilder<PaymentRequest> entity)
        {
            entity.ToTable("PaymentRequest", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApproveByName).HasMaxLength(250);
            entity.Property(e => e.ApproveComment).HasMaxLength(1000);
            entity.Property(e => e.ApproveDate).HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Content).HasMaxLength(255);
            entity.Property(e => e.CreatedByName).HasMaxLength(250);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CurrencyName).HasMaxLength(255);
            entity.Property(e => e.ExpectedPaymentDate).HasColumnType("datetime");
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.Payer).HasMaxLength(250);
            entity.Property(e => e.RequestDate).HasColumnType("datetime");
            entity.Property(e => e.Status).HasComment("Đã thanh toán: 0 false, 1 true");
            entity.Property(e => e.UpdatedByName).HasMaxLength(250);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Employee).WithMany(p => p.PaymentRequests)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_PaymentRequest_Employee");
            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.PaymentRequests)
                .HasForeignKey(d => d.PaymentMethodId)
                .HasConstraintName("FK_PaymentRequest_PaymentMethod");
        }
    }
    public class PaymentRequestDetailMap : IEntityTypeConfiguration<PaymentRequestDetail>
    {
        public void Configure(EntityTypeBuilder<PaymentRequestDetail> entity)
        {
            entity.ToTable("PaymentRequestDetail", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.CreatedByName).HasMaxLength(250);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.PurchaseDate).HasColumnType("datetime");
            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RequestAmount).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.UpdatedByName).HasMaxLength(250);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.PaymentRequest).WithMany(p => p.PaymentRequestDetails)
                .HasForeignKey(d => d.PaymentRequestId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PaymentRequestDetail_PaymentRequest");

            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.PaymentRequestDetails)
                .HasForeignKey(d => d.PurchaseOrderId)
                .HasConstraintName("FK_PaymentRequestDetail_PurchaseOrder");
        }
    }
    public class ReportMap : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> entity)
        {
            entity.ToTable("Report", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.CategoryRootId)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.CategoryRootName).HasMaxLength(500);

            entity.Property(e => e.ContractTypeName).HasColumnType("nvarchar")
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.ContractTypeId)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.EmployeePurchaseCode)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.Property(e => e.EmployeePurchaseId)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.EmployeePurchaseName).HasMaxLength(1000);

            entity.Property(e => e.FromDate).HasColumnType("date");

            entity.Property(e => e.LoadDate).HasColumnType("datetime");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.ProductCode)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.Property(e => e.ProductId)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(2000);

            entity.Property(e => e.PurchaseTypeName).HasColumnType("nvarchar")
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.PurchaseTypeId)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.Status).HasComment("Trạng thái");

            entity.Property(e => e.ToDate).HasColumnType("date");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.Property(e => e.VendorId)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(1000);
        }
    }
    public class Rpt_NhaCungCapTheoNhomVatTuMap : IEntityTypeConfiguration<Rpt_NhaCungCapTheoNhomVatTu>
    {
        public void Configure(EntityTypeBuilder<Rpt_NhaCungCapTheoNhomVatTu> entity)
        {
            entity.ToTable("Rpt_NhaCungCapTheoNhomVatTu", "po");

            entity.HasComment("Báo cáo nhà cung cấp theo nhóm vật tư");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Address).HasMaxLength(250);

            entity.Property(e => e.Country).HasMaxLength(50);

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.GroupProduct).HasMaxLength(250);

            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.TaxCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(250);

            entity.Property(e => e.Website).HasMaxLength(1000);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.Rpt_NhaCungCapTheoNhomVatTus)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_NhaCungCapTheoNhomVatTu_Report");
        }
    }
    public class Rpt_ChiTietMuaHangTheoNhomVatTuHangHoaMap : IEntityTypeConfiguration<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa>
    {
        public void Configure(EntityTypeBuilder<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> entity)
        {
            entity.ToTable("Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa", "po");

            entity.HasComment("Báo cáo chi tiết mua hàng theo nhóm vật tư hàng hóa");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.AmountQd)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("AmountQd");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.GroupProduct).HasMaxLength(250);

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductCodeKh)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.ProductNameKh).HasMaxLength(250);

            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.Rate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.SpecificationCode).HasMaxLength(500);

            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName).HasMaxLength(50);

            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(500);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.Rpt_ChiTietMuaHangTheoNhomVatTuHangHoas)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa_Report");
        }
    }
    public class Rpt_ChiTietMuaHangTheoMatHangMap : IEntityTypeConfiguration<Rpt_ChiTietMuaHangTheoMatHang>
    {
        public void Configure(EntityTypeBuilder<Rpt_ChiTietMuaHangTheoMatHang> entity)
        {
            entity.ToTable("Rpt_ChiTietMuaHangTheoMatHang", "po");

            entity.HasComment("Báo cáo chi tiết mua hàng theo mặt hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.ActualDate).HasColumnType("datetime");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.AmountQd)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("AmountQd");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductCodeKh)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.ProductNameKh).HasMaxLength(250);

            entity.Property(e => e.PurchaseDate).HasColumnType("datetime");

            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.SpecificationCode).HasMaxLength(500);

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName).HasMaxLength(50);

            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(500);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.Rpt_ChiTietMuaHangTheoMatHangs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_ChiTietMuaHangTheoMatHang_Report");
        }
    }
    public class Rpt_ChiTietMuaHangTheoLinhVucMap : IEntityTypeConfiguration<Rpt_ChiTietMuaHangTheoLinhVuc>
    {
        public void Configure(EntityTypeBuilder<Rpt_ChiTietMuaHangTheoLinhVuc> entity)
        {
            entity.ToTable("Rpt_ChiTietMuaHangTheoLinhVuc", "po");

            entity.HasComment("Báo cáo chi tiết mua hàng theo lĩnh vực");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.ActualDate).HasColumnType("datetime");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.AmountQd)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("AmountQd");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CustomerCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CustomerName).HasMaxLength(250);

            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.Note).HasMaxLength(1000);

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductCodeKh)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.ProductNameKh).HasMaxLength(250);

            entity.Property(e => e.PurchaseDate).HasColumnType("datetime");

            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.QuantityImport).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.SaleOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.SectorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.SectorName).HasMaxLength(250);

            entity.Property(e => e.SpecificationCode).HasMaxLength(500);

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName).HasMaxLength(50);

            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(500);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.Rpt_ChiTietMuaHangTheoLinhVucs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_ChiTietMuaHangTheoLinhVuc_Report");
        }
    }
    public class Rpt_TheoLinhVucMap : IEntityTypeConfiguration<Rpt_TheoLinhVuc>
    {
        public void Configure(EntityTypeBuilder<Rpt_TheoLinhVuc> entity)
        {
            entity.ToTable("Rpt_TheoLinhVuc", "po");

            entity.HasComment("Báo cáo theo lĩnh vực");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.Rate1).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.Rate2).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.SectorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.SectorName).HasMaxLength(250);

            entity.Property(e => e.TotalAmount2).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.TotalAmount1).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.TotalAmountQd)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("TotalAmountQd");

            entity.HasOne(d => d.Report)
                .WithMany(p => p.Rpt_TheoLinhVucs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_TheoLinhVuc_Report");
        }
    }
    public class Rpt_ChiTietMuaHangTheoNamMap : IEntityTypeConfiguration<Rpt_ChiTietMuaHangTheoNam>
    {
        public void Configure(EntityTypeBuilder<Rpt_ChiTietMuaHangTheoNam> entity)
        {
            entity.ToTable("Rpt_ChiTietMuaHangTheoNam", "po");

            entity.HasComment("Báo cáo chi tiết mua hàng theo năm");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.SectorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.SectorName).HasMaxLength(250);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.Rpt_ChiTietMuaHangTheoNams)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_ChiTietMuaHangTheoNam_Report");
        }
    }
    public class Rpt_SoChiTietMuaHangMap : IEntityTypeConfiguration<RptSoChiTietMuaHang>
    {
        public void Configure(EntityTypeBuilder<RptSoChiTietMuaHang> entity)
        {
            entity.ToTable("Rpt_SoChiTietMuaHang", "po");

            entity.HasComment("Báo cáo sổ chi tiết mua hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.ContractCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.DiscountValue).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.PurchaseOrderDate).HasColumnType("datetime");

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName)
                .HasMaxLength(10)
                .IsFixedLength();

            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(400);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptSoChiTietMuaHangs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_SoChiTietMuaHang_Report");
        }
    }
    public class RptThmhtheoMhvaNccMap : IEntityTypeConfiguration<RptThmhtheoMhvaNcc>
    {
        public void Configure(EntityTypeBuilder<RptThmhtheoMhvaNcc> entity)
        {
            entity.ToTable("Rpt_THMHTheoMHVaNCC", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();


            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UnitType)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName).HasMaxLength(50);
            entity.Property(e => e.PurchaseAmount).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.TotalAmountWithTax).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.ReturnAmountWithTax).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.DiscountAmountWithTax).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(24, 5)");


            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(400);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptThmhtheoMhvaNccs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_THMHTheoMHVaNCC_Report");
        }
    }
    public class RptThmhtheoMhMap : IEntityTypeConfiguration<RptThmhtheoMh>
    {
        public void Configure(EntityTypeBuilder<RptThmhtheoMh> entity)
        {
            entity.ToTable("Rpt_THMHTheoMH", "po");

            entity.HasComment("Báo cáo mua hàng theo mặt hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.PurchaseAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.TotalAmountWithTax).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.ReturnAmountWithTax).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.DiscountAmountWithTax).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(23, 5)");

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName).HasMaxLength(50);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptThmhtheoMhs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_THMHTheoMH_Report");
        }
    }
    public class RptThmhtheoNccMap : IEntityTypeConfiguration<RptThmhtheoNcc>
    {
        public void Configure(EntityTypeBuilder<RptThmhtheoNcc> entity)
        {
            entity.ToTable("Rpt_THMHTheoNCC", "po");

            entity.HasComment("Báo cáo mua hàng theo nhà cung cấp");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.PurchaseAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.TotalAmountWithTax).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.ReturnAmountWithTax).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.DiscountAmountWithTax).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(23, 5)");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(400);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptThmhtheoNccs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_THMHTheoNCC_Report");
        }
    }
    public class RptTongHopDNTUTheoDonHangMap : IEntityTypeConfiguration<RptTongHopDNTUTheoDonHang>
    {
        public void Configure(EntityTypeBuilder<RptTongHopDNTUTheoDonHang> entity)
        {
            entity.ToTable("Rpt_TongHopDNTUTheoDonHang", "po");

            entity.HasComment("Tổng hợp đề nghị tạm ứng theo đơn hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.OrderAmount).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.ReturnAmount).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.AdvanceAmount).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.RemainingAmount).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.ExpireDate).HasColumnType("datetime");
            entity.Property(e => e.RequestDate).HasColumnType("datetime");

            entity.Property(e => e.RequestCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(400);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptTongHopDNTUTheoDonHangs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_TongHopDNTUTheoDonHang_Report");
        }
    }
    public class RptTienDoMuaHangMap : IEntityTypeConfiguration<RptTienDoMuaHang>
    {
        public void Configure(EntityTypeBuilder<RptTienDoMuaHang> entity)
        {
            entity.ToTable("Rpt_TienDoMuaHang", "po");

            entity.HasComment("Báo cáo tiến độ mua hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.UnitName).HasMaxLength(50);
            entity.Property(e => e.UnitCode).HasMaxLength(50);
            entity.Property(e => e.UnitType).HasMaxLength(50);
            entity.Property(e => e.PurchaseOrderCode).HasMaxLength(50);
            entity.Property(e => e.PurchaseTypeName).HasMaxLength(100);
            entity.Property(e => e.CurrencyCode).HasMaxLength(50);
            entity.Property(e => e.ProductCode).HasMaxLength(50);
            entity.Property(e => e.ProductName).HasMaxLength(250);
            entity.Property(e => e.PurchaseOrderDate).HasColumnType("datetime");
            entity.Property(e => e.ImportDate).HasColumnType("datetime");
            entity.Property(e => e.ExpectedDate).HasColumnType("datetime");
            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptTienDoMuaHangs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_TienDoMuaHang_Report");
        }
    }
    public class RptTheoDoiMuaHangMap : IEntityTypeConfiguration<RptTheoDoiMuaHang>
    {
        public void Configure(EntityTypeBuilder<RptTheoDoiMuaHang> entity)
        {
            entity.ToTable("Rpt_TheoDoiMuaHang", "po");

            entity.HasComment("Báo cáo tiến độ mua hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.UnitName).HasMaxLength(50);
            entity.Property(e => e.UnitCode).HasMaxLength(50);
            entity.Property(e => e.UnitType).HasMaxLength(50);
            entity.Property(e => e.PurchaseOrderCode).HasMaxLength(50);
            entity.Property(e => e.PurchaseTypeName).HasMaxLength(100);
            entity.Property(e => e.CurrencyCode).HasMaxLength(50);
            entity.Property(e => e.ProductCode).HasMaxLength(50);
            entity.Property(e => e.ProductName).HasMaxLength(250);
            entity.Property(e => e.PurchaseOrderDate).HasColumnType("datetime");
            entity.Property(e => e.ExpectedDate).HasColumnType("datetime");
            entity.Property(e => e.ImportDate).HasColumnType("datetime");

            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptTheoDoiMuaHangs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_TheoDoiMuaHang_Report");
        }
    }
    public class RptThmutheoMhvaNvMap : IEntityTypeConfiguration<RptThmutheoMhvaNv>
    {
        public void Configure(EntityTypeBuilder<RptThmutheoMhvaNv> entity)
        {
            entity.ToTable("Rpt_THMUTheoMHVaNV", "po");

            entity.HasComment("Báo cáo tổng hợp mua hàng theo mặt hàng và nhân viên");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.PurchaseAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.TotalAmountWithTax).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.ReturnAmountWithTax).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.DiscountAmountWithTax).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.EmployeeCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.EmployeeName).HasMaxLength(400);

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName).HasMaxLength(50);


            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptThmutheoMhvaNvs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_THMUTheoMHVaNV_Report");
        }
    }
    public class RptTinhHinhThucHienDMHMap : IEntityTypeConfiguration<RptTinhHinhThucHienDMH>
    {
        public void Configure(EntityTypeBuilder<RptTinhHinhThucHienDMH> entity)
        {
            entity.ToTable("Rpt_TinhHinhThucHienDMH", "po");

            entity.HasComment("Tình hình thực hiện đơn mua hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Amount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.AmountRealizied).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.AmountUnrealizied).HasColumnType("decimal(23, 5)");

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(250);
            entity.Property(e => e.PurchaseOrderDate).HasColumnType("datetime");
            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName).HasMaxLength(50);


            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptTinhHinhThucHienDMHs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_TinhHinhThucHienDMH_Report");
        }
    }
    public class RptTinhHinhThucHienHopDongMap : IEntityTypeConfiguration<RptTinhHinhThucHienHopDong>
    {
        public void Configure(EntityTypeBuilder<RptTinhHinhThucHienHopDong> entity)
        {
            entity.ToTable("Rpt_TinhHinhThucHienHopDong", "po");

            entity.HasComment("Tình hình thực hiện hợp đồng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.AmountRealizied).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.AmountUnrealizied).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(250);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.ContractDate).HasColumnType("datetime");
            entity.Property(e => e.ExpireDate).HasColumnType("datetime");
            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName).HasMaxLength(50);
            entity.Property(e => e.ContractCode).HasMaxLength(50);


            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptTinhHinhThucHienHopDongs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_TinhHinhThucHienHopDong_Report");
        }
    }
    public class RptMuaHangTheoLoaiDonMap : IEntityTypeConfiguration<RptMuaHangTheoLoaiDon>
    {
        public void Configure(EntityTypeBuilder<RptMuaHangTheoLoaiDon> entity)
        {
            entity.ToTable("Rpt_MuaHangTheoLoaiDon", "po");

            entity.HasComment("Báo cáo mua hàng theo loại đơn");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.ContractCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Amount).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.TotalAmountWithTax).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.ReturnAmountWithTax).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.DiscountAmountWithTax).HasColumnType("decimal(24, 5)");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.PurchaseOrderDate).HasColumnType("datetime");

            entity.Property(e => e.PurchaseTypeName).HasMaxLength(150);

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName).HasMaxLength(50);

            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(400);

            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptMuaHangTheoLoaiDons)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_MuaHangTheoLoaiDon_Report");
        }
    }
    public class RptTheoDoiTienDoTTDHMap : IEntityTypeConfiguration<RptTheoDoiTienDoTTDH>
    {
        public void Configure(EntityTypeBuilder<RptTheoDoiTienDoTTDH> entity)
        {
            entity.ToTable("Rpt_TheoDoiTienDoTTDH", "po");

            entity.HasComment("Báo cáo theo dõi tiến độ thanh toán đơn hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.ContractCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.PurchaseAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.ReturnAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.RequestAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.PaidAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.RefundAmount).HasColumnType("decimal(23, 5)");
            entity.Property(e => e.RemainingAmount).HasColumnType("decimal(23, 5)");

            entity.Property(e => e.VendorCode).HasMaxLength(50);
            entity.Property(e => e.VendorName).HasMaxLength(400);

            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.PurchaseOrderDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");

            entity.HasOne(d => d.Report)
                .WithMany(p => p.RptTheoDoiTienDoTTDHs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_TheoDoiTienDoTTDH_Report");
        }
    }
    public class Rpt_TDTTTTGMap : IEntityTypeConfiguration<Rpt_TDTTTTG>
    {
        public void Configure(EntityTypeBuilder<Rpt_TDTTTTG> entity)
        {
            entity.ToTable("Rpt_TDTTTTG", "po");

            entity.HasComment("Báo cáo mua hàng theo mặt hàng");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Report)
                .WithMany(p => p.Rpt_TDTTTTGs)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_TDTTTTG_Report");
        }
    }
    public class Rpt_ThongKePheDuyetMap : IEntityTypeConfiguration<Rpt_ThongKePheDuyet>
    {
        public void Configure(EntityTypeBuilder<Rpt_ThongKePheDuyet> entity)
        {
            entity.ToTable("Rpt_ThongKePheDuyet", "po");

            entity.HasComment("Báo cáo thống kê phê duyệt");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.AverageApprovalTime).HasColumnType("decimal(5, 5)");

            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.EmployeeName).HasMaxLength(400);
            entity.Property(e => e.VendorCode).HasMaxLength(50);
            entity.Property(e => e.VendorName).HasMaxLength(400);
            entity.Property(e => e.ProjectCode).HasMaxLength(500);
            entity.Property(e => e.ProjectName).HasMaxLength(500);

            entity.Property(e => e.RecordCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.RecordDate).HasColumnType("datetime");
            entity.Property(e => e.DateCompleteApproval).HasColumnType("datetime");
            entity.Property(e => e.DateSentApproval).HasColumnType("datetime");

            entity.HasOne(d => d.Report)
                .WithMany(p => p.Rpt_ThongKePheDuyets)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Rpt_ThongKePheDuyet_Report");
        }
    }

    public class PurchaseDiscountMap : IEntityTypeConfiguration<PurchaseDiscount>
    {
        public void Configure(EntityTypeBuilder<PurchaseDiscount> entity)
        {
            entity.ToTable("PurchaseDiscount", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApproveByName).HasMaxLength(250);
            entity.Property(e => e.ApproveComment).HasMaxLength(1000);
            entity.Property(e => e.ApproveDate).HasColumnType("datetime");
            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedByName).HasMaxLength(255);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CurrencyName).HasMaxLength(250);
            entity.Property(e => e.DiscountDate).HasColumnType("datetime");
            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.Note).HasMaxLength(1000);
            entity.Property(e => e.PurchaseOrderCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.PurchaseDiscounts)
                .HasForeignKey(d => d.PurchaseOrderId)
                .HasConstraintName("FK_PurchaseDiscount_PurchaseOrder");

        }
    }

    public class PurchaseDiscountProductMap : IEntityTypeConfiguration<PurchaseDiscountProduct>
    {
        public void Configure(EntityTypeBuilder<PurchaseDiscountProduct> entity)
        {
            entity.ToTable("PurchaseDiscountProduct", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ProductCode)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProductImage).HasMaxLength(250);
            entity.Property(e => e.ProductName)
                .IsRequired()
                .HasMaxLength(300);
            entity.Property(e => e.ReasonDiscount).HasMaxLength(1000);
            entity.Property(e => e.Tax).HasMaxLength(150);
            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UnitName).HasMaxLength(250);
            entity.Property(e => e.UnitPrice).HasColumnType("money");

            entity.HasOne(d => d.PurchaseDiscount).WithMany(p => p.PurchaseDiscountProducts)
                .HasForeignKey(d => d.PurchaseDiscountId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PurchaseDiscountProduct_PurchaseDiscount");

            entity.HasOne(d => d.PurchaseProduct).WithMany(p => p.PurchaseDiscountProducts)
                .HasForeignKey(d => d.PurchaseProductId)
                .HasConstraintName("FK_PurchaseDiscountProduct_PurchaseProduct");
        }
    }

    public class ImportWarehouseReceiptMap : IEntityTypeConfiguration<ImportWarehouseReceipt>
    {
        public void Configure(EntityTypeBuilder<ImportWarehouseReceipt> entity)
        {
            entity.ToTable("ImportWarehouseReceipt", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApproveByName).HasMaxLength(250);
            entity.Property(e => e.ApproveComment).HasMaxLength(1000);
            entity.Property(e => e.ApproveDate).HasColumnType("datetime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedByName).HasMaxLength(255);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.EmployeeCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ImportDate).HasColumnType("datetime");
            entity.Property(e => e.Note).HasMaxLength(1000);
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.ImportWarehouse).WithMany(p => p.ImportWarehouseReceipts)
                .HasForeignKey(d => d.ImportWarehouseId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ImportWarehouseReceipt_ImportWarehouse");
        }
    }

    public class ImportWarehouseReceiptProductMap : IEntityTypeConfiguration<ImportWarehouseReceiptProduct>
    {
        public void Configure(EntityTypeBuilder<ImportWarehouseReceiptProduct> entity)
        {
            entity.ToTable("ImportWarehouseReceiptProduct", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.Origin).HasMaxLength(250);
            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProductImage).HasMaxLength(250);
            entity.Property(e => e.ProductName).HasMaxLength(250);
            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Đơn vị tính");
            entity.Property(e => e.UnitName).HasMaxLength(50);
            entity.Property(e => e.UnitType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedByName).HasMaxLength(150);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.ImportWarehouseProduct).WithMany(p => p.ImportWarehouseReceiptProducts)
                .HasForeignKey(d => d.ImportWarehouseProductId)
                .HasConstraintName("FK_ImportWarehouseReceiptProduct_ImportWarehouseProduct");

            entity.HasOne(d => d.ImportWarehouseReceipt).WithMany(p => p.ImportWarehouseReceiptProducts)
                .HasForeignKey(d => d.ImportWarehouseReceiptId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ImportWarehouseReceiptProduct_ImportWarehouseReceipt");
        }
    }
    public class TargetSetupMap : IEntityTypeConfiguration<TargetSetup>
    {
        public void Configure(EntityTypeBuilder<TargetSetup> entity)
        {
            entity.ToTable("TargetSetup", "po");

            entity.HasComment("Thiết lập tiêu chí đánh giá");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(255);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Description).HasMaxLength(400);

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.UpdatedByName).HasMaxLength(255);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.CriteriaGroup)
                .WithMany(p => p.TargetSetups)
                .HasForeignKey(d => d.CriteriaGroupId)
                .HasConstraintName("FK_TargetSetup_CriteriaGroup");
        }
    }
    public class SupplierReviewMap : IEntityTypeConfiguration<SupplierReview>
    {
        public void Configure(EntityTypeBuilder<SupplierReview> entity)
        {
            entity.ToTable("SupplierReviews", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.CreatedByName).HasMaxLength(255);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.EndDate).HasColumnType("datetime");

            entity.Property(e => e.Month)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AI");

            entity.Property(e => e.Quarterly)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("Quý");

            entity.Property(e => e.StartDate).HasColumnType("datetime");

            entity.Property(e => e.UpdatedByName).HasMaxLength(255);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.Year)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.File).HasColumnType("ntext");
        }
    }
    public class SupplierReviewsDetailMap : IEntityTypeConfiguration<SupplierReviewsDetail>
    {
        public void Configure(EntityTypeBuilder<SupplierReviewsDetail> entity)
        {
            entity.ToTable("SupplierReviewsDetail", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsFixedLength();

            entity.Property(e => e.DataEvaluete).HasColumnType("ntext");

            entity.Property(e => e.Description).HasMaxLength(1000);

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsFixedLength();

            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AI");

            entity.Property(e => e.TaxCode)
                .HasMaxLength(10)
                .IsFixedLength();

            entity.Property(e => e.TotalPointMax).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.SupplierReviews)
                .WithMany(p => p.SupplierReviewsDetails)
                .HasForeignKey(d => d.SupplierReviewsId)
                .HasConstraintName("FK_SupplierReviewsDetail_SupplierReviews");
        }
    }
    public class CriteriaGroupMap : IEntityTypeConfiguration<CriteriaGroup>
    {
        public void Configure(EntityTypeBuilder<CriteriaGroup> entity)
        {
            entity.ToTable("CriteriaGroup", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CreatedByName).HasMaxLength(255);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.UpdatedByName).HasMaxLength(255);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }

    public partial class ObjectMap : IEntityTypeConfiguration<Domain.PO.Models.Object>
    {
        public void Configure(EntityTypeBuilder<Domain.PO.Models.Object> entity)
        {
            entity.ToTable("Object", "acc");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.AccountEmail).HasMaxLength(150);

            entity.Property(e => e.AccountName)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.Address).HasMaxLength(255);

            entity.Property(e => e.BusinessSector).HasMaxLength(255);

            entity.Property(e => e.Capital).HasColumnType("money");

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CompanySize).HasMaxLength(255);

            entity.Property(e => e.Country).HasMaxLength(255);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Tiền tệ chính");

            entity.Property(e => e.CurrencyName)
                .HasMaxLength(50)
                .HasComment("Tiền tệ chính");

            entity.Property(e => e.DateOfIssuanceId)
                .HasColumnType("date")
                .HasColumnName("DateOfIssuanceID")
                .HasComment("Ngày cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0");

            entity.Property(e => e.Debt)
                .HasColumnType("money")
                .HasComment("Công nợ");

            entity.Property(e => e.DebtLimit)
                .HasColumnType("money")
                .HasComment("Hạn mức công nợ");

            entity.Property(e => e.District).HasMaxLength(255);

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.EstablishedDate)
                .HasColumnType("date")
                .HasComment("Ngày thành lập. Chỉ hiển thị khi Type = 1");

            entity.Property(e => e.Fax)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.Gender).HasComment("Giới tính. 0-Nam, 1-Nữ, 2-Khác. Chỉ hiện thị khi Type = 0");

            entity.Property(e => e.GroupEmployee).HasMaxLength(1000);

            entity.Property(e => e.GroupEmployeeName).HasMaxLength(250);

            entity.Property(e => e.GroupVendorName).HasMaxLength(250);

            entity.Property(e => e.IdNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số CMT/CCCD.  Chỉ hiện thị khi Type = 0");

            entity.Property(e => e.Image)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(400);

            entity.Property(e => e.Note).HasMaxLength(1000);

            entity.Property(e => e.PaymentTermName).HasMaxLength(255);

            entity.Property(e => e.Phone)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.PlaceOfIssuanceId)
                .HasMaxLength(250)
                .HasColumnName("PlaceOfIssuanceID")
                .HasComment("Nơi cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0");

            entity.Property(e => e.Province).HasMaxLength(255);

            entity.Property(e => e.Status).HasComment("Trạng thái: 1-Sử dụng, 0-Không sử dụng");

            entity.Property(e => e.Tags).HasMaxLength(500);

            entity.Property(e => e.TaxCode)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.Type)
                .HasDefaultValueSql("((0))")
                .HasComment("Loại khách hàng: 0_Cá nhân, 1_Doanh nghiệp");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.Ward).HasMaxLength(255);

            entity.Property(e => e.Website).HasMaxLength(1000);

            entity.Property(e => e.ZipCode)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasComment("Mã bưu chính");
        }
    }
    public partial class ObjectAddressMap : IEntityTypeConfiguration<ObjectAddress>
    {
        public void Configure(EntityTypeBuilder<ObjectAddress> entity)
        {
            entity.ToTable("ObjectAddress", "acc");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Address).HasMaxLength(255);

            entity.Property(e => e.BillingDefault).HasComment("Địa chỉ xuất hóa đơn mặc định");

            entity.Property(e => e.Country).HasMaxLength(50);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.District).HasMaxLength(50);

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.Property(e => e.Note).HasMaxLength(400);

            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.Province).HasMaxLength(50);

            entity.Property(e => e.ShippingDefault).HasComment("Địa chỉ giao hàng mặc định");

            entity.Property(e => e.Status).HasComment("Trạng thái: 0-Không sử dụng, 1-Sử dụng");


            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.Ward).HasMaxLength(50);


            entity.HasOne(d => d.Object)
                .WithMany(p => p.ObjectAddresses)
                .HasForeignKey(d => d.ObjectId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ObjectAddress_Object");

        }
    }
    public partial class ObjectWorkProcessMap : IEntityTypeConfiguration<ObjectWorkProcess>
    {
        public void Configure(EntityTypeBuilder<ObjectWorkProcess> entity)
        {
            entity.ToTable("ObjectWorkProcess", "acc");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Description).HasMaxLength(1000);

            entity.Property(e => e.Title).HasMaxLength(250);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");


            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Object)
                .WithMany(p => p.ObjectWorkProcess)
                .HasForeignKey(d => d.ObjectId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ObjectWorkProcess_Object");
        }
    }
    public partial class ObjectBankMap : IEntityTypeConfiguration<ObjectBank>
    {
        public void Configure(EntityTypeBuilder<ObjectBank> entity)
        {
            entity.ToTable("ObjectBank", "acc");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.AccountName).HasMaxLength(250);

            entity.Property(e => e.AccountNumber).HasMaxLength(50);

            entity.Property(e => e.BankBranch).HasMaxLength(250);

            entity.Property(e => e.BankCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Name).HasMaxLength(250);

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Default).HasComment("Địa chỉ giao hàng mặc định");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Bank)
            .WithMany(p => p.ObjectBanks)
            .HasForeignKey(d => d.BankId)
            .HasConstraintName("FK_ObjectBank_Bank");


            entity.HasOne(d => d.Object)
                .WithMany(p => p.ObjectBanks)
                .HasForeignKey(d => d.ObjectId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ObjectBank_Object");
        }
    }
    public partial class ObjectContactMap : IEntityTypeConfiguration<ObjectContact>
    {
        public void Configure(EntityTypeBuilder<ObjectContact> entity)
        {
            entity.ToTable("ObjectContact", "acc");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Address).HasMaxLength(255);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.Facebook).HasMaxLength(255);
            entity.Property(e => e.JobTitle).HasMaxLength(255);
            entity.Property(e => e.Facebook).HasMaxLength(500);

            entity.Property(e => e.Gender).HasComment("Giới tính: 0-nam , 1-nữ, 2-khác");


            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(250);


            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.Status).HasComment("Trạng thái: 1-Sử dụng, 0-Không sử dụng");


            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Object)
                .WithMany(p => p.ObjectContacts)
                .HasForeignKey(d => d.ObjectId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ObjectContact_Object");
        }
    }
    public partial class RequestAquoteMap : IEntityTypeConfiguration<RequestAquote>
    {
        public void Configure(EntityTypeBuilder<RequestAquote> entity)
        {
            entity.ToTable("RequestAquote", "po");

            entity.HasComment("Yêu cầu báo giá");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.ActualCompletionDate).HasColumnType("datetime");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CompletionConfirmationDate).HasColumnType("datetime");

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.DepartmentName).HasMaxLength(250);

            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Note).HasMaxLength(500);

            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.RequestDate).HasColumnType("datetime");

            entity.Property(e => e.RequestDeadlineDate).HasColumnType("datetime");

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        }
    }
    public partial class RequestAquoteProductMap : IEntityTypeConfiguration<RequestAquoteProduct>
    {
        public void Configure(EntityTypeBuilder<RequestAquoteProduct> entity)
        {
            entity.ToTable("RequestAquoteProduct", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.ActualCompletionDate).HasColumnType("date");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.AmountExchange).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.BusinessEmployeeCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.BusinessEmployeeName).HasMaxLength(150);

            entity.Property(e => e.Calculation)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.Property(e => e.Coefficient).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.CompletionConfirmationDate).HasColumnType("date");

            entity.Property(e => e.CreatedByName).HasMaxLength(150);

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CustomerCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.CustomerName).HasMaxLength(350);

            entity.Property(e => e.DesiredDeliveryTime).HasColumnType("date");

            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.Image)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.MachiningMaterials).HasMaxLength(250);

            entity.Property(e => e.Manufacturer).HasMaxLength(150);

            entity.Property(e => e.Moq).HasMaxLength(150);

            entity.Property(e => e.Note).HasMaxLength(500);

            entity.Property(e => e.Origin).HasMaxLength(450);

            entity.Property(e => e.Overlay).HasMaxLength(250);

            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.ProductCodeNb)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ProductCodeNB");

            entity.Property(e => e.ProductName).HasMaxLength(250);

            entity.Property(e => e.PurchaseEmployeeCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.PurchaseEmployeeName).HasMaxLength(150);

            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.QuotationEffectDate).HasColumnType("date");

            entity.Property(e => e.Request).HasMaxLength(250);

            entity.Property(e => e.RequestAquoteId).HasColumnName("RequestAQuoteId");

            entity.Property(e => e.ShippingCosts).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.ShippingCostsPercent).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.SubQuantity).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.SubUnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.SubUnitName).HasMaxLength(50);

            entity.Property(e => e.TaxBvmtpercent)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("TaxBVMTPercent");

            entity.Property(e => e.TaxExport).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.TaxImportPercent).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.TaxOtherPercent1).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.TaxOtherPercent2).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.TaxTtbdpercent)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("TaxTTBDPercent");

            entity.Property(e => e.Tto)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UnitName).HasMaxLength(50);

            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.UnitPriceBp).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.UnitRate).HasColumnType("decimal(18, 5)");

            entity.Property(e => e.UnitType)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UpdatedByName).HasMaxLength(150);

            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.Property(e => e.VendorCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.VendorName).HasMaxLength(350);

            entity.HasOne(d => d.RequestAquote)
                .WithMany(p => p.RequestAquoteProducts)
                .HasForeignKey(d => d.RequestAquoteId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_RequestAQuoteProduct_RequestAQuote");
        }
    }
    public partial class ProductItemListMap : IEntityTypeConfiguration<ProductItemList>
    {
        public void Configure(EntityTypeBuilder<ProductItemList> entity)
        {
            entity.ToTable("ProductItemList", "wms");

            entity.HasIndex(e => e.WarehouseId, "idx_ProductItemList_WarehouseId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AccountingDate)
            .HasComment("Ngày hạch toán")
            .HasColumnType("date");
            entity.Property(e => e.Amount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.AmountTax)
            .HasComment("Tiền VAT")
            .HasColumnType("numeric(20, 5)");
            entity.Property(e => e.AsnCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.AsnDetailId).HasComment("Id chi tiết đề nghị nhập. Lưu khi tạo phiếu  từ đề nghị nhập");
            entity.Property(e => e.ColumnDate)
            .HasComment("Ngày kiểm tra")
            .HasColumnType("datetime");
            entity.Property(e => e.ColumnDate1)
            .HasComment("Ngày sản xuất (ASN MES)")
            .HasColumnType("datetime");
            entity.Property(e => e.ColumnDate2).HasColumnType("datetime");
            entity.Property(e => e.ColumnDate3).HasColumnType("datetime");
            entity.Property(e => e.ColumnDate4).HasColumnType("datetime");
            entity.Property(e => e.ColumnDate5).HasColumnType("datetime");
            entity.Property(e => e.ColumnDate6).HasColumnType("datetime");
            entity.Property(e => e.ColumnDate7).HasColumnType("datetime");
            entity.Property(e => e.ColumnDate8).HasColumnType("datetime");
            entity.Property(e => e.ColumnDate9).HasColumnType("datetime");
            entity.Property(e => e.ColumnNumber)
            .HasComment("SL yêu cầu kiểm tra")
            .HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber1)
            .HasComment("SL hàng về thực tế")
            .HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber10).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber11).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber12).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber13).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber14).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber15).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber16).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber17).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber18).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber19).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber2)
            .HasComment("SL đề nghị xuất")
            .HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber20).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber3)
            .HasComment("SL đề nghị nhập")
            .HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber4)
            .HasComment("SL xuất")
            .HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber5)
            .HasComment("Số lượng kiểm tra theo quy cách")
            .HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber6).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber7).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber8).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnNumber9).HasColumnType("numeric(20, 10)");
            entity.Property(e => e.ColumnText).HasComment("Trạng thái kiểm tra");
            entity.Property(e => e.ColumnText1).HasComment("Người kiểm tra");
            entity.Property(e => e.ColumnText10).HasComment("Vị trí xuất (Name)");
            entity.Property(e => e.ColumnText11).HasComment("ĐVT Theo quy cách");
            entity.Property(e => e.ColumnText12).HasComment("= 1 Trạng thái Khách đã nhận hàng (Cập nhật ở phiếu xuất)");
            entity.Property(e => e.ColumnText13).HasComment("Thông tin chi tiết đơn mua hàng (dữ liệu đẩy từ mua hàng)");
            entity.Property(e => e.ColumnText19).HasComment("xác định xem hiển thị ở màn yêu cầu kiểm tra bên kho không. Điều kiện: Loại phiếu nhập mua, hoặc nhập khác với lý do Nhập lại từ xuất đổi hàng NCC");
            entity.Property(e => e.ColumnText2).HasComment("Hình thức");
            entity.Property(e => e.ColumnText20).HasComment("Thành phẩm YCXK tạo từ MES");
            entity.Property(e => e.ColumnText3).HasComment("Mã ca sản xuất (ASN MES)");
            entity.Property(e => e.ColumnText4).HasComment("Tên ca sản xuất (ASN MES)");
            entity.Property(e => e.ColumnText5).HasComment("Khu vực kho xuất (Id)");
            entity.Property(e => e.ColumnText6).HasComment("Khu vực kho xuất (Code)");
            entity.Property(e => e.ColumnText7).HasComment("Khu vực kho xuất (Name)");
            entity.Property(e => e.ColumnText8).HasComment("Vị trí xuất (Id)");
            entity.Property(e => e.ColumnText9).HasComment("Vị trí xuất (Code)");
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustomerCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.CustomerName).HasMaxLength(250);
            entity.Property(e => e.CustomerProductCode)
            .HasMaxLength(500)
            .HasComment("mã sản phẩm khách hàng");
            entity.Property(e => e.CustomerProductName).HasMaxLength(500);
            entity.Property(e => e.DateQc)
            .HasComment("Ngày QC kiểm tra")
            .HasColumnType("datetime")
            .HasColumnName("DateQC");
            entity.Property(e => e.DaysInStorage).HasComment("Số ngày lưu kho");
            entity.Property(e => e.DeliveryDate)
            .HasComment("Ngày giao")
            .HasColumnType("datetime");
            entity.Property(e => e.DeliveryOrderType).HasMaxLength(150);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DimensionalInspection)
            .HasComment("Kiểm tra kích thước")
            .HasColumnType("ntext");
            entity.Property(e => e.DiscountAmount)
            .HasComment("Tiền chiết khấu")
            .HasColumnType("numeric(20, 5)");
            entity.Property(e => e.DiscountPercent)
            .HasComment("% Chiết khấu")
            .HasColumnType("numeric(20, 5)");
            entity.Property(e => e.Error)
            .HasComment("Danh mục lỗi QC")
            .HasColumnType("ntext");
            entity.Property(e => e.ExpectedDeliveryId).HasComment("Kế hoạch giao hàng");
            entity.Property(e => e.ExpireDate).HasColumnType("date");
            entity.Property(e => e.FulfillmentRequestCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.FulfillmentRequestDetailId).HasComment("Id chi tiết đề nghị xuất. Lưu khi tạo phiếu từ đề nghị xuất");
            entity.Property(e => e.Gtin)
            .HasMaxLength(150)
            .HasComment("GTIN (global trade item number)");
            entity.Property(e => e.HaveContract)
            .HasMaxLength(500)
            .HasComment("Có xuất HĐ");
            entity.Property(e => e.Height).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.HeightText)
            .HasMaxLength(255)
            .HasComment("Dày / Cao, Dày");
            entity.Property(e => e.InspectedBy).HasComment("Người kiểm tra (tài khoản đăng nhập)");
            entity.Property(e => e.InspectedByName)
            .HasMaxLength(250)
            .HasComment("Người kiểm tra (tài khoản đăng nhập)");
            entity.Property(e => e.InventoryCountCode)
            .HasMaxLength(100)
            .HasComment("Code phiếu kiểm kê");
            entity.Property(e => e.InventoryCountId).HasComment("Id phiếu kiểm kê");
            entity.Property(e => e.InventoryCountProductsId).HasComment("Id của chi tiết phiếu kiểm kê");
            entity.Property(e => e.InvoiceDate)
            .HasComment("Ngày hóa đơn")
            .HasColumnType("date");
            entity.Property(e => e.InvoiceNumber)
            .HasMaxLength(100)
            .HasComment("Số hóa đơn");
            entity.Property(e => e.IsFqc)
            .HasComment("Trạng thái FQC của số số: 0 - Chưa FQC. 1 - Là đã FQC")
            .HasColumnName("IsFQC");
            entity.Property(e => e.IsInspectionRequest)
            .HasDefaultValueSql("((0))")
            .HasComment("Có yêu cầu QC");
            entity.Property(e => e.IsQc)
            .HasComment("Trạng thái yêu cầu kiểm tra: 1 - Đã kiểm tra: 0 - Chưa kiểm tra")
            .HasColumnName("IsQC");
            entity.Property(e => e.IsSet).HasComment("Thuộc tính sản phẩm: là bộ (Eco)");
            entity.Property(e => e.ItemFulfillmentDetailId).HasComment("Id chi tiết phiếu xuất. Lưu khi tạo phiếu từ phiếu xuất");
            entity.Property(e => e.ItemReceiptDate)
            .HasComment("Ngày nhập kho")
            .HasColumnType("datetime");
            entity.Property(e => e.ItemReceiptDetailId).HasComment("Id chi tiết phiếu nhập. Lưu khi tạo phiếu từ phiếu nhập");
            entity.Property(e => e.Length).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.LengthText)
            .HasMaxLength(255)
            .HasComment("Dài");
            entity.Property(e => e.LocationCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.LocationName).HasMaxLength(150);
            entity.Property(e => e.LotNumber)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.Lotno)
            .HasMaxLength(1000)
            .HasComment("Số lô");
            entity.Property(e => e.MainQuantity)
            .HasComment("Số lượng quy về đơn vị tính chính")
            .HasColumnType("numeric(18, 5)");
            entity.Property(e => e.MainUnitCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Mã đơn vị tính chính");
            entity.Property(e => e.MainUnitId)
            .HasMaxLength(50)
            .HasComment("Mã guid đơn vị tính chính");
            entity.Property(e => e.MainUnitName).HasMaxLength(50);
            entity.Property(e => e.Note).HasMaxLength(250);
            entity.Property(e => e.NoteQc)
            .HasMaxLength(1000)
            .HasComment("Ghi chú QC")
            .HasColumnName("NoteQC");
            entity.Property(e => e.Numerical)
            .HasMaxLength(100)
            .HasComment("Số thứ tự, số met");
            entity.Property(e => e.OrderCode)
            .HasMaxLength(150)
            .HasComment("Mã code của đơn hàng bán. (Lấy bên SO)");
            entity.Property(e => e.OrderId).HasComment("Mã guid của đơn hàng bán. (Lấy bên SO)");
            entity.Property(e => e.Origin).HasMaxLength(250);
            entity.Property(e => e.OtherMoney)
            .HasComment("Chi phí khác")
            .HasColumnType("numeric(20, 5)");
            entity.Property(e => e.PackageNumber)
            .HasComment("số kiện hàng")
            .HasColumnType("numeric(18, 5)");
            entity.Property(e => e.Packages)
            .HasDefaultValueSql("((1))")
            .HasComment("Số kiện");
            entity.Property(e => e.ParentId).HasComment("Dùng cho Eco (dạng tree)");
            entity.Property(e => e.Ponumber)
            .HasMaxLength(150)
            .HasComment("Số đơn hàng mua: Lấy bên PO")
            .HasColumnName("PONumber");
            entity.Property(e => e.PonumberId)
            .HasComment("mã guid  đơn hàng mua: Lấy bên PO")
            .HasColumnName("PONumberId");
            entity.Property(e => e.PoundNumber)
            .HasComment("số cân")
            .HasColumnType("numeric(18, 5)");
            entity.Property(e => e.ProductCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.ProductCodeNcc)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Mã sản phẩm NCC")
            .HasColumnName("ProductCodeNCC");
            entity.Property(e => e.ProductImage).HasMaxLength(250);
            entity.Property(e => e.ProductInfor)
            .HasComment("Thông tin kích thước sản phẩm")
            .HasColumnType("ntext");
            entity.Property(e => e.ProductItemId)
            .HasMaxLength(50)
            .HasComment("Mã thành phẩm (Phú sinh)");
            entity.Property(e => e.ProductItemName)
            .HasMaxLength(500)
            .HasComment("Tên thành phẩm (Phú sinh)");
            entity.Property(e => e.ProductName).HasMaxLength(250);
            entity.Property(e => e.ProductNameNcc)
            .HasMaxLength(250)
            .HasComment("Tên sản phẩm NCC")
            .HasColumnName("ProductNameNCC");
            entity.Property(e => e.ProductSpeciesKindName).HasMaxLength(255);
            entity.Property(e => e.ProductType)
            .HasMaxLength(250)
            .HasComment("SimpleProduct = 0, GroupedProduct = 10, Reservation = 20, BundledProduct = 30, Auction = 40");
            entity.Property(e => e.PurchaseFrom).HasComment("Hình thức mua hàng");
            entity.Property(e => e.QcCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.Quantity).HasColumnType("numeric(18, 5)");
            entity.Property(e => e.QuantityAdjustment)
            .HasComment("Số lượng đã nhận/đã xuất (ECO)")
            .HasColumnType("numeric(18, 5)");
            entity.Property(e => e.QuantityForewarned).HasColumnType("numeric(18, 5)");
            entity.Property(e => e.QuantityIqc)
            .HasComment("SL kiểm tra theo quy cách")
            .HasColumnType("decimal(20, 5)")
            .HasColumnName("QuantityIQC");
            entity.Property(e => e.QuantityNg)
            .HasColumnType("numeric(18, 5)")
            .HasColumnName("QuantityNG");
            entity.Property(e => e.QuantityOk)
            .HasColumnType("numeric(18, 5)")
            .HasColumnName("QuantityOK");
            entity.Property(e => e.QuantityPicking).HasColumnType("numeric(18, 5)");
            entity.Property(e => e.QuantityPo)
            .HasComment("Số lượng đơn mua hàng")
            .HasColumnType("decimal(20, 5)")
            .HasColumnName("QuantityPO");
            entity.Property(e => e.QuantityProduct)
            .HasComment("Số lượng thành phẩm")
            .HasColumnType("numeric(18, 5)");
            entity.Property(e => e.QuantityReceipt).HasColumnType("numeric(18, 5)");
            entity.Property(e => e.QuantityReturn).HasColumnType("numeric(18, 5)");
            entity.Property(e => e.QuantityTransfer).HasColumnType("numeric(18, 5)");
            entity.Property(e => e.ReasonNg)
            .HasMaxLength(1000)
            .HasColumnName("ReasonNG");
            entity.Property(e => e.ReasonQc)
            .HasMaxLength(250)
            .HasComment("Lý do QC (nếu có)")
            .HasColumnName("ReasonQC");
            entity.Property(e => e.SaleOrderProductId).HasComment("Chi tiết đơn mua hàng");
            entity.Property(e => e.ShippingMoney)
            .HasComment("Chi phí vận chuyển")
            .HasColumnType("numeric(20, 5)");
            entity.Property(e => e.Size).HasMaxLength(255);
            entity.Property(e => e.Sku)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.SpecificationCode1)
            .HasMaxLength(255)
            .HasComment("Mã quy cách 1. Màu sắc (PS)");
            entity.Property(e => e.SpecificationCode10)
            .HasMaxLength(255)
            .HasComment("Mã quy cách 10, Ngày nhập (Eco)");
            entity.Property(e => e.SpecificationCode2)
            .HasMaxLength(255)
            .HasComment("Mã quy cách 2. Cỡ khổ (PS)");
            entity.Property(e => e.SpecificationCode3)
            .HasMaxLength(255)
            .HasComment("Mã quy cách 3. SL thành phẩm (Phú Sinh)");
            entity.Property(e => e.SpecificationCode4)
            .HasMaxLength(255)
            .HasComment("Mã quy cách 4. STT (Phú sinh)");
            entity.Property(e => e.SpecificationCode5)
            .HasMaxLength(255)
            .HasComment("Mã quy cách 5. Số bàn (PS)");
            entity.Property(e => e.SpecificationCode6)
            .HasMaxLength(255)
            .HasComment("Mã quy cách 6: Id đơn vị gia công (Eco)");
            entity.Property(e => e.SpecificationCode7)
            .HasMaxLength(255)
            .HasComment("Mã quy cách 7");
            entity.Property(e => e.SpecificationCode8)
            .HasMaxLength(255)
            .HasComment("Mã quy cách 8");
            entity.Property(e => e.SpecificationCode9)
            .HasMaxLength(255)
            .HasComment("Mã quy cách 9");
            entity.Property(e => e.SpecificationCodeJson).HasMaxLength(1000);
            entity.Property(e => e.SubQuantity)
            .HasComment("Số lượng quy về đơn vị tính chính")
            .HasColumnType("numeric(18, 5)");
            entity.Property(e => e.SubUnitCode)
            .HasMaxLength(50)
            .HasComment("Mã đơn vị tính chính");
            entity.Property(e => e.SubUnitName)
            .HasMaxLength(50)
            .HasComment("Mã đơn vị tính chính");
            entity.Property(e => e.TableNumber)
            .HasMaxLength(50)
            .HasComment("Số bàn");
            entity.Property(e => e.Tax).HasMaxLength(150);
            entity.Property(e => e.TaxRate).HasColumnType("numeric(18, 5)");
            entity.Property(e => e.TicketType)
            .HasMaxLength(50)
            .HasComment("(Lưu ngầm xác định chi tiết của loại phiếu nào) : =1 đề nghị nhập, =2 phiếu nhập, =3 đề nghị xuất, =4 phiếu xuất");
            entity.Property(e => e.UnitCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Đơn vị tính");
            entity.Property(e => e.UnitName).HasMaxLength(50);
            entity.Property(e => e.UnitPrice)
            .HasComment("Đơn giá")
            .HasColumnType("money");
            entity.Property(e => e.UnitRate)
            .HasComment("Tỷ lệ quy đổi")
            .HasColumnType("numeric(18, 5)");
            entity.Property(e => e.UnitType)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.UpdatedByName).HasMaxLength(150);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.VisualInspection)
            .HasComment("Kiểm tra ngoại quan")
            .HasColumnType("ntext");
            entity.Property(e => e.WarehouseAreaCode)
            .HasMaxLength(500)
            .HasComment("khu vực kho");
            entity.Property(e => e.WarehouseAreaName).HasMaxLength(500);
            entity.Property(e => e.WarehouseCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Kho");
            entity.Property(e => e.WarehouseImportPendingId).HasComment("Id chờ nhập kho");
            entity.Property(e => e.WarehouseName).HasMaxLength(250);
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.WeightCoil)
            .HasMaxLength(255)
            .HasComment("Khối lượng / Cuộn");
            entity.Property(e => e.WeightDc)
            .HasMaxLength(255)
            .HasComment("Khối lượng DC")
            .HasColumnName("WeightDC");
            entity.Property(e => e.WeightStep)
            .HasMaxLength(255)
            .HasComment("Khối lượng/Bước cấp");
            entity.Property(e => e.WeightText)
            .HasMaxLength(255)
            .HasComment("Khối lượng");
            entity.Property(e => e.Width).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.WidthText)
            .HasMaxLength(255)
            .HasComment("Rộng");
            entity.Property(e => e.WorkOrderCode)
            .HasMaxLength(50)
            .IsUnicode(false);
        }
    }
}
