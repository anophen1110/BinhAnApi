using EA.Domain.PO.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;

namespace EA.Infra.PO.Mappings.Configurations
{
    public partial class RequestInspectionConfiguration : IEntityTypeConfiguration<RequestInspection>
    {
        public void Configure(EntityTypeBuilder<RequestInspection> entity)
        {
                        entity.ToTable("RequestInspection", "po").HasComment("Yêu cầu kiểm tra");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Calculation)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.CheckAll).HasComment("Kiểm tra tất cả");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số phiếu");
            entity.Property(e => e.CreatedByName).HasMaxLength(255);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Tiền tệ");
            entity.Property(e => e.DeclarationNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số tờ khai");
            entity.Property(e => e.DeliveryEmployee)
                .HasMaxLength(150)
                .HasComment("Người giao hàng");
            entity.Property(e => e.ExchangeRate)
                .HasComment("Tỉ giá")
                .HasColumnType("decimal(18, 5)");
            entity.Property(e => e.InvoiceDate).HasComment("Ngày hóa đơn");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Số hóa đơn");
            entity.Property(e => e.Note)
                .HasMaxLength(500)
                .HasComment("Ghi chú");
            entity.Property(e => e.ObjectCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObjectDeclareTax)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Đối tượng kê khai thuế");
            entity.Property(e => e.ObjectId).HasComment("Đối tượng");
            entity.Property(e => e.ObjectName).HasMaxLength(250);
            entity.Property(e => e.Priority).HasComment("Mức độ ưu tiên");
            entity.Property(e => e.PurchaseOrderId).HasComment("Số đơn mua hàng");
            entity.Property(e => e.RequestDate).HasComment("Ngày yêu cầu");
            entity.Property(e => e.RequestEmployeeCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RequestEmployeeId).HasComment("Người yêu cầu");
            entity.Property(e => e.RequestEmployeeName).HasMaxLength(150);
            entity.Property(e => e.Status).HasComment("Trạng thái");
            entity.Property(e => e.Type).HasComment("Loại phiếu, 0: Nhập mua");
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.WarehouseCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.WarehouseId).HasComment("Kho nhập");
            entity.Property(e => e.WarehouseName).HasMaxLength(250);

            entity.HasOne(d => d.PurchaseOrder)
                .WithMany(p => p.RequestInspections)
                .HasForeignKey(d => d.PurchaseOrderId)
                .HasConstraintName("FK_RequestInspection_PurchaseOrder");
            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<RequestInspection> entity);
    }
}
