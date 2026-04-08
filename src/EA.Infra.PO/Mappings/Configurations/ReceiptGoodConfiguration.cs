using EA.Domain.PO.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;

namespace EA.Infra.PO.Mappings.Configurations
{
    public partial class ReceiptGoodConfiguration : IEntityTypeConfiguration<ReceiptGood>
    {
        public void Configure(EntityTypeBuilder<ReceiptGood> entity)
        {
                        entity.ToTable("ReceiptGoods", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArrivalPortCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Ata)
                .HasColumnType("datetime")
                .HasColumnName("ATA");
            entity.Property(e => e.Atd)
                .HasColumnType("datetime")
                .HasColumnName("ATD");
            entity.Property(e => e.BillOfLadingNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedByName).HasMaxLength(255);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.DeliveryCondition)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DeparturePortCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Eta)
                .HasColumnType("datetime")
                .HasColumnName("ETA");
            entity.Property(e => e.Etd)
                .HasColumnType("datetime")
                .HasColumnName("ETD");
            entity.Property(e => e.PackingMethod)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RequestImportWarehouseCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ShippingMethod)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ShippingUnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ShippingUnitName).HasMaxLength(250);
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.PurchaseOrder)
                .WithMany(p => p.ReceiptGoods)
                .HasForeignKey(d => d.PurchaseOrderId)
                .HasConstraintName("FK_ReceiptGoods_PurchaseOrder");
            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<ReceiptGood> entity);
    }
}
