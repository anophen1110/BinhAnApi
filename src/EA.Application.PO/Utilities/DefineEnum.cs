using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Utilities
{
    public class ErrorCodeDefine
    {
        public const string MaCodeTrung = "001";
        public const string DaSuDung = "002";
    }
    public class ResourceCodeDefine
    {
        public const string YeuCauBaoGia = "RequestAQuote";
        public const string DonMuaHang = "PurchaseOrder";
        public const string DeNghiMuaHang = "PurchaseRequest";
        public const string DeNghiTamUng = "PaymentRequest";
        public const string DeNghiThanhToan = "PaymentRequest";
        public const string DeNghiHoanUng = "PaymentRequest";
        public const string HoanUng = "AdvanceReimbursement";
        public const string DEXUATMUAHANG = "PurchaseRecommend";
        public const string HopDongMua = "PurchaseContract";
    }
}
