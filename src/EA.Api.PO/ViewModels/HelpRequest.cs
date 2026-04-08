using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
    /// <summary>
    /// Đối tượng gửi lên lọc
    /// </summary>
    public partial class HelpRequest
    {
        public List<HelpItem> TableColumn { get; set; } = new();
        public Guid? OrganizationGuid { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? Id { get; set; }
    }

    public partial class HelpItem
    {
        public Guid Id { get; set; }
        /// <summary>
        /// Mã hướng dẫn
        /// </summary>
        public string? Code { get; set; }
        public Guid? OrganizationGuid { get; set; }
        /// <summary>
        /// Mã của chức năng được cấu hình cột động
        /// </summary>
        public string StateId { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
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
        public string? Description { get; set; }
        public string? Name { get; set; }
        /// <summary>
        /// Trạng thái đã xóa và sẽ không hiển thị ở bất cứ đâu
        /// </summary>
        public bool? IsDelete { get; set; }
        /// <summary>
        /// Trường Id của bài hướng dẫn cấp trên của bài đang được lưu
        /// </summary>
        public Guid? ParentId { get; set; }
        public string? Title { get; set; }
        /// <summary>
        /// Mã phân hệ chức năng, không phải mã chức năng, Ví dụ: ACC, PO, SO, MES.....
        /// </summary>
        public string ModuleCode { get; set; }
        /// <summary>
        /// Dữ liệu được lưu dưới dạng text của mã html
        /// </summary>
        public string? Content { get; set; }
        /// <summary>
        /// Mã từ khóa được lưu để tìm kiếm
        /// </summary>
        public string? Keyword { get; set; }
        /// <summary>
        /// Số lượt xem hướng dẫn
        /// </summary>
        public int? ViewCount { get; set; }
        /// <summary>
        /// Dữ liệu đính kèm theo hướng dẫn, dùng trong trường hợp cho người dùng download xuống để xem hoặc đính kèm tệp tin nhỏ
        /// </summary>
        public byte[]? FileData { get; set; }
        /// <summary>
        /// Thời gian cần thiết để đọc hết hướng dẫn này
        /// </summary>
        public int? ReadMinute { get; set; }
        /// <summary>
        /// Đnáh giá về bài hướng dẫn, lưu dưới dạng json
        /// </summary>
        public string? Comment { get; set; }
        /// <summary>
        /// Mã phiên bản
        /// </summary>
        public string? Version { get; set; }
        public string? LanguageCode { get; set; }
        /// <summary>
        /// Các bài viết liên quan đến hướng dẫn này, lưu dưới dạng mã nối nhau
        /// </summary>
        public string? RefCode { get; set; }
    }

    public partial class GetHelpRequest
    {
        /// <summary>
        /// Mã chức năng
        /// </summary>
        public string? StateId { get; set; }
        public Guid? OrganizationGuid { get; set; }
        public string? Version { get; set; }
        public string? ModuleCode { get; set; }
        public string? Code { get; set; }
        public string? Action { get; set; }
        public string? Type { get; set; }
    }

}
