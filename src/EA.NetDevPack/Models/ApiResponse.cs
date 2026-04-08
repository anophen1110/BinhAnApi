namespace EA.NetDevPack.Models
{
    /// <summary>
    /// Hàm dùng cho trả về kết quả API result
    /// </summary>
    /// <typeparam name="T">Đối tượng định nghĩa sẽ được trả về</typeparam>
    public partial class ApiResponse<T>
    {
        /// <summary>
        /// Trạng thái trả về, true: trả về kết quả hoàn thành, false: trả về kết quả có lỗi
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// Nội dung trả về
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// Mã trả về
        /// </summary>
        public string ErrorCode { get; set; }
        /// <summary>
        /// Dữ liệu dưới dạng đối tượng
        /// </summary>
        public T Data { get; set; }
        /// <summary>
        /// Gọi khi thành công
        /// </summary>
        /// <param name="data"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ApiResponse<T> SuccessResponse(T data, string message = "Success")
        {
            return new ApiResponse<T> { Success = true, Message = message, Data = data };
        }
        /// <summary>
        /// Gọi khi không thành công
        /// </summary>
        /// <param name="message"></param>
        /// <param name="errorCode"></param>
        /// <returns></returns>
        public static ApiResponse<T> ErrorResponse(string message, string errorCode = null)
        {
            return new ApiResponse<T> { Success = false, Message = message, ErrorCode = errorCode, Data = default };
        }
    }
}