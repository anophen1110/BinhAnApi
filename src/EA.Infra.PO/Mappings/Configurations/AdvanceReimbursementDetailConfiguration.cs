using EA.Domain.PO.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;

namespace EA.Infra.PO.Mappings.Configurations
{
    public partial class AdvanceReimbursementDetailConfiguration : IEntityTypeConfiguration<AdvanceReimbursementDetail>
    {
        public void Configure(EntityTypeBuilder<AdvanceReimbursementDetail> entity)
        {
            entity.ToTable("AdvanceReimbursementDetail", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AccountName)
            .HasMaxLength(150)
            .HasComment("Chủ tài khoản");
            entity.Property(e => e.AccountNumber)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Số tài khoản");
            entity.Property(e => e.AdvanceRequestCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Số phiếu tạm ứng");
            entity.Property(e => e.Amount)
            .HasComment("Thành tiền")
            .HasColumnType("decimal(30, 10)");
            entity.Property(e => e.AmountAdvance)
            .HasComment("Số tiền tạm ứng")
            .HasColumnType("decimal(30, 10)");
            entity.Property(e => e.AmountVariance)
            .HasComment("Thừa (thiếu)")
            .HasColumnType("decimal(30, 10)");
            entity.Property(e => e.BankCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Mã ngân hàng");
            entity.Property(e => e.BankName)
            .HasMaxLength(250)
            .HasComment("Tên ngân hàng");
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DecimalField1).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField2).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField3).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField4).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField5).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.Description)
            .HasMaxLength(500)
            .HasComment("Diễn giải");
            entity.Property(e => e.InvoiceDate)
            .HasComment("Ngày hóa đơn")
            .HasColumnType("datetime");
            entity.Property(e => e.InvoiceNumber)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Số hóa đơn");
            entity.Property(e => e.Note)
            .HasMaxLength(500)
            .HasComment("Ghi chú");
            entity.Property(e => e.PaymentMethodName)
            .HasMaxLength(255)
            .HasComment("Phương thức thanh toán");
            entity.Property(e => e.PurchaseOrderCode)
            .HasMaxLength(50)
            .IsUnicode(false);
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
            entity.Property(e => e.UpdatedByName).HasMaxLength(150);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.VendorCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.VendorName)
            .HasMaxLength(500)
            .HasComment("Tên nhà cung cấp");

            entity.HasOne(d => d.AdvanceReimbursement).WithMany(p => p.AdvanceReimbursementDetails)
            .HasForeignKey(d => d.AdvanceReimbursementId)
            .HasConstraintName("FK_AdvanceReimbursementDetail_AdvanceReimbursement");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<AdvanceReimbursementDetail> entity);
    }
}
