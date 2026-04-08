using EA.Domain.PO.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;

namespace EA.Infra.PO.Mappings.Configurations
{
    public partial class AdvanceReimbursementConfiguration : IEntityTypeConfiguration<AdvanceReimbursement>
    {
        public void Configure(EntityTypeBuilder<AdvanceReimbursement> entity)
        {
            entity.ToTable("AdvanceReimbursement", "po");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Amount)
            .HasComment("Tiền hoàn ứng")
            .HasColumnType("decimal(30, 10)");
            entity.Property(e => e.AmountAdvance)
            .HasComment("Tiền tạm ứng")
            .HasColumnType("decimal(30, 10)");
            entity.Property(e => e.Approver).HasComment("Tên người xử lý");
            entity.Property(e => e.ApproverId).HasComment("LoginId của người xử lý");
            entity.Property(e => e.Calculation)
            .HasMaxLength(1)
            .IsUnicode(false);
            entity.Property(e => e.Code)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Số phiếu");
            entity.Property(e => e.CreatedByName).HasMaxLength(150);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.CurrentProcessName)
            .HasComment("Tên trạng thái");
            entity.Property(e => e.CurrentProcessCode)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasComment("Mã trạng thái");
            entity.Property(e => e.Date)
            .HasComment("Ngày hoàn ứng")
            .HasColumnType("datetime");
            entity.Property(e => e.DecimalField1).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField2).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField3).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField4).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.DecimalField5).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.Description)
            .HasMaxLength(1000)
            .HasComment("Lý do");
            entity.Property(e => e.EmployeeCode)
            .HasMaxLength(50)
            .IsUnicode(false);
            entity.Property(e => e.EmployeeName).HasMaxLength(150);
            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(30, 10)");
            entity.Property(e => e.File).HasColumnType("ntext");
            entity.Property(e => e.Note)
            .HasMaxLength(1000)
            .HasComment("Ghi chú");
            entity.Property(e => e.Status).HasComment("Trạng thái: 0-Nháp, 1-Chờ phê duyệt, 2-Đã duyệt,3-Đã hủy");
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
            entity.Property(e => e.WatcherId).IsUnicode(false).HasComment("LoginId ucra người có quyền nhìn thấy phiếu");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<AdvanceReimbursement> entity);
    }
}
