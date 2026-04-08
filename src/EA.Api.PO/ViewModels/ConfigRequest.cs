namespace EA.Api.PO.ViewModels
{
    /// <summary>
    /// Đối tượng gửi lên lọc
    /// </summary>
    public partial class DynaminColumnRequest
    {
        public List<DynamicColumnItem> TableColumn { get; set; } = new();
        /// <summary>
        /// Mã chức năng
        /// </summary>
        public string StateId { get; set; }
        public string Type { get; set; }
        public Guid? OrganizationGuid { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
    }

    public partial class DynaminColumnSyncRequest
    {
        public string JData { get; set; }
        /// <summary>
        /// Mã chức năng
        /// </summary>
        public string StateId { get; set; }
        public string Type { get; set; }
        public Guid? OrganizationGuid { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
    }

    public partial class DynamicColumnItem
    {
        public Guid Id { get; set; }
        //public Guid? OrganizationGuid { get; set; }
        /// <summary>
        /// Mã của chức năng được cấu hình cột động
        /// </summary>
        public string StateId { get; set; }
        public Guid? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        /// <summary>
        /// Trạng thái có sử dụng hay không
        /// </summary>
        public bool? IsActive { get; set; }
        /// <summary>
        /// Số thứ tự sắp xếp
        /// </summary>
        public decimal? SortOrder { get; set; }
        /// <summary>
        /// Mô tả nội dung phiếu kế toán
        /// </summary>
        public string Description { get; set; }
        public string Name { get; set; }
        /// <summary>
        /// Tột cột trong bảng lưu ở sql
        /// </summary>
        public string ColumnName { get; set; }
        /// <summary>
        /// Tên hiển thị của trường
        /// </summary>
        public string ColumnLabel { get; set; }
        public string ColumnType { get; set; }
        /// <summary>
        /// Nếu loại là option thì giá trị option được lấy ở đâu
        /// </summary>
        public string ColumnOptionId { get; set; }
        /// <summary>
        /// Giá trị mặc định cho cột
        /// </summary>
        public string ColumnDefault { get; set; }
        /// <summary>
        /// Bắt buộc
        /// </summary>
        public bool? ColumnRequired { get; set; }
        /// <summary>
        /// Màu của label
        /// </summary>
        public string? ColumnColor { get; set; }
        /// <summary>
        /// Độ rộng cột
        /// </summary>
        public int? ColumnWidth { get; set; }
    }

    public partial class GetDynaminColumnRequest
    {
        /// <summary>
        /// Mã chức năng
        /// </summary>
        public string StateId { get; set; }
        public Guid? OrganizationGuid { get; set; }
    }

    public class CheckDataOptionColumnRequest
    {
        public string? StateId { get; set; }
    }

    public class GenerateDataOptionColumnRequest: CheckDataOptionColumnRequest
    {
    }
}
