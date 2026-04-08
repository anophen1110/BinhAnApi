#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class Report : Entity, IAggregateRoot
    {
        public Report()
        {
            RptMuaHangTheoLoaiDons = new HashSet<RptMuaHangTheoLoaiDon>();
            RptSoChiTietMuaHangs = new HashSet<RptSoChiTietMuaHang>();
            RptThmhtheoMhs = new HashSet<RptThmhtheoMh>();
            RptThmhtheoMhvaNccs = new HashSet<RptThmhtheoMhvaNcc>();
            RptThmhtheoNccs = new HashSet<RptThmhtheoNcc>();
            RptThmutheoMhvaNvs = new HashSet<RptThmutheoMhvaNv>();
            RptTheoDoiTienDoTTDHs = new HashSet<RptTheoDoiTienDoTTDH>();
            RptTinhHinhThucHienDMHs = new HashSet<RptTinhHinhThucHienDMH>();
            RptTinhHinhThucHienHopDongs = new HashSet<RptTinhHinhThucHienHopDong>();
            RptTongHopDNTUTheoDonHangs = new HashSet<RptTongHopDNTUTheoDonHang>();
            RptTienDoMuaHangs = new HashSet<RptTienDoMuaHang>();
            RptTheoDoiMuaHangs = new HashSet<RptTheoDoiMuaHang>();
            Rpt_TDTTTTGs = new HashSet<Rpt_TDTTTTG>();
            Rpt_ThongKePheDuyets = new HashSet<Rpt_ThongKePheDuyet>();
            Rpt_NhaCungCapTheoNhomVatTus = new HashSet<Rpt_NhaCungCapTheoNhomVatTu>();
            Rpt_ChiTietMuaHangTheoNhomVatTuHangHoas = new HashSet<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa>();
            Rpt_ChiTietMuaHangTheoMatHangs = new HashSet<Rpt_ChiTietMuaHangTheoMatHang>();
            Rpt_ChiTietMuaHangTheoLinhVucs = new HashSet<Rpt_ChiTietMuaHangTheoLinhVuc>();
            Rpt_TheoLinhVucs = new HashSet<Rpt_TheoLinhVuc>();
            Rpt_ChiTietMuaHangTheoNams = new HashSet<Rpt_ChiTietMuaHangTheoNam>();
        }

        public string? Name { get; set; }
        public Guid? ReportTypeId { get; set; }
        public string? ContractTypeId { get; set; }
        public string? ContractTypeName { get; set; }
        public string? PurchaseTypeId { get; set; }
        public string? PurchaseTypeName { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? EmployeePurchaseId { get; set; }
        public string? EmployeePurchaseCode { get; set; }
        public string? EmployeePurchaseName { get; set; }
        public string? CategoryRootId { get; set; }
        public string? CategoryRootName { get; set; }
        public string? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? CurrencyCode { get; set; }
        public int? Status { get; set; }
        public DateTime? LoadDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedByName { get; set; }
        public string? Error { get; set; }

        public virtual ReportType? ReportType { get; set; }
        public virtual ICollection<RptMuaHangTheoLoaiDon> RptMuaHangTheoLoaiDons { get; set; }
        public virtual ICollection<RptSoChiTietMuaHang> RptSoChiTietMuaHangs { get; set; }
        public virtual ICollection<RptThmhtheoMh> RptThmhtheoMhs { get; set; }
        public virtual ICollection<RptThmhtheoMhvaNcc> RptThmhtheoMhvaNccs { get; set; }
        public virtual ICollection<RptThmhtheoNcc> RptThmhtheoNccs { get; set; }
        public virtual ICollection<RptThmutheoMhvaNv> RptThmutheoMhvaNvs { get; set; }
        public virtual ICollection<RptTheoDoiTienDoTTDH> RptTheoDoiTienDoTTDHs { get; set; }
        public virtual ICollection<RptTinhHinhThucHienDMH> RptTinhHinhThucHienDMHs { get; set; }
        public virtual ICollection<RptTinhHinhThucHienHopDong> RptTinhHinhThucHienHopDongs { get; set; }
        public virtual ICollection<RptTongHopDNTUTheoDonHang> RptTongHopDNTUTheoDonHangs { get; set; }
        public virtual ICollection<RptTienDoMuaHang> RptTienDoMuaHangs { get; set; }
        public virtual ICollection<RptTheoDoiMuaHang> RptTheoDoiMuaHangs { get; set; }
        public virtual ICollection<Rpt_TDTTTTG> Rpt_TDTTTTGs { get; set; }
        public virtual ICollection<Rpt_ThongKePheDuyet> Rpt_ThongKePheDuyets { get; set; }
        public virtual ICollection<Rpt_NhaCungCapTheoNhomVatTu> Rpt_NhaCungCapTheoNhomVatTus { get; set; }
        public virtual ICollection<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> Rpt_ChiTietMuaHangTheoNhomVatTuHangHoas { get; set; }
        public virtual ICollection<Rpt_ChiTietMuaHangTheoMatHang> Rpt_ChiTietMuaHangTheoMatHangs { get; set; }
        public virtual ICollection<Rpt_ChiTietMuaHangTheoLinhVuc> Rpt_ChiTietMuaHangTheoLinhVucs { get; set; }
        public virtual ICollection<Rpt_TheoLinhVuc> Rpt_TheoLinhVucs { get; set; }
        public virtual ICollection<Rpt_ChiTietMuaHangTheoNam> Rpt_ChiTietMuaHangTheoNams { get; set; }
    }
}
