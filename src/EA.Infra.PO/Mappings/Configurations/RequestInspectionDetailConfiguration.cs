using EA.Domain.PO.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;

namespace EA.Infra.PO.Mappings.Configurations
{
    public partial class RequestInspectionDetailConfiguration : IEntityTypeConfiguration<RequestInspectionDetail>
    {
        public void Configure(EntityTypeBuilder<RequestInspectionDetail> entity)
        {
                        entity.ToTable("RequestInspectionDetail", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ExpectedDeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceDate)
                .HasColumnType("datetime")
                .HasComment("Ngày hóa đơn");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.ObjectCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObjectId).HasComment("Đối tượng");
            entity.Property(e => e.ObjectName).HasMaxLength(250);
            entity.Property(e => e.Ponumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PONumber");
            entity.Property(e => e.QuantityRemaining)
                .HasColumnType("decimal(18, 5)")
                .HasComment("SL còn lại");
            entity.Property(e => e.QuantityRequest).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.Sonumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SONumber");
            entity.Property(e => e.WarehouseCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.WarehouseId).HasComment("Kho nhập");
            entity.Property(e => e.WarehouseName).HasMaxLength(250);

            entity.HasOne(d => d.PurchaseProduct)
                .WithMany(p => p.RequestInspectionDetails)
                .HasForeignKey(d => d.PurchaseProductId)
                .HasConstraintName("FK_RequestInspectionDetail_PurchaseProduct");
            entity.HasOne(d => d.RequestInspection)
                .WithMany(p => p.RequestInspectionDetails)
                .HasForeignKey(d => d.RequestInspectionId)
                .HasConstraintName("FK_RequestInspectionDetail_RequestInspection");
            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<RequestInspectionDetail> entity);
    }
}
