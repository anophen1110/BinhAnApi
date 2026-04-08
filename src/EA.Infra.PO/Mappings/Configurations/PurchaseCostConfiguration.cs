using EA.Domain.PO.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;

namespace EA.Infra.PO.Mappings.Configurations
{
    public partial class PurchaseCostConfiguration : IEntityTypeConfiguration<PurchaseCost>
    {
        public void Configure(EntityTypeBuilder<PurchaseCost> entity)
        {
                        entity.ToTable("PurchaseCost", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AmountCost).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.AmountCostQd)
                .HasColumnType("decimal(18, 5)")
                .HasColumnName("AmountCostQd");
            entity.Property(e => e.AmountTax).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.BillOfLadingNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Calculation)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.CostCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CostName).HasMaxLength(250);
            entity.Property(e => e.CreatedByName).HasMaxLength(255);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CustomsDeclarationNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.InvoiceCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
            entity.Property(e => e.InvoiceForm)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceSymbol)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.ServiceProviderCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ServiceProviderName).HasMaxLength(250);
            entity.Property(e => e.ShippingDate)
                .HasColumnType("datetime")
                .HasComment("Ngày vận chuyển");
            entity.Property(e => e.ShippingUnitCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ShippingUnitName).HasMaxLength(250);
            entity.Property(e => e.TaxRate).HasColumnType("decimal(18, 5)");
            entity.Property(e => e.UpdatedByName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.PurchaseOrder)
                .WithMany(p => p.PurchaseCosts)
                .HasForeignKey(d => d.PurchaseOrderId)
                .HasConstraintName("FK_PurchaseCost_PurchaseOrder");
            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<PurchaseCost> entity);
    }
}
