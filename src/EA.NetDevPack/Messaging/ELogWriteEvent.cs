namespace EA.NetDevPack.Messaging
{
    public class ELogWriteQueueEvent : Event
    {

        public ELogWriteQueueEvent()
        {
            base.MessageType = GetType().Name;
        }
        /// <summary>
        /// Phát sinh từ module nào
        /// </summary>
        public string? ModuleId { set; get; }
        /// <summary>
        /// Khóa dữ liệu bắt buộc
        /// </summary>
        public string? Key { set; get; }
        /// <summary>
        /// Dữ liệu phân biệt lần lượt
        /// </summary>
        public string? Action { set; get; }
        /// <summary>
        /// Dữ liệu truyền lên dùng cho phân tích sau
        /// </summary>
        public string? Path { set; get; }
        /// <summary>
        /// Dữ liệu truyền lên dùng cho phân tích sau
        /// </summary>
        public string? Type { set; get; }
        /// <summary>
        /// Dữ liệu truyền lên dùng cho phân tích sau
        /// </summary>
        public string? DataInput { set; get; }
        /// <summary>
        /// Dữ liệu truyền lên dùng cho phân tích sau
        /// </summary>
        public Guid? CreatedBy { set; get; }
        /// <summary>
        /// Dữ liệu truyền lên dùng cho phân tích sau
        /// </summary>
        public string? CreatedByName { set; get; }
        /// <summary>
        /// Dữ liệu truyền lên dùng cho phân tích sau
        /// </summary>
        public DateTime? CreatedDate { set; get; }
    }
}