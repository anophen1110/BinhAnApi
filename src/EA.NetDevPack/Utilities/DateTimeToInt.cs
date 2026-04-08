using Microsoft.AspNetCore.Components.Forms;
using System.Linq.Expressions;
using System.Numerics;

namespace EA.NetDevPack.Utilities
{
    public static class ConvertDate
    {
        public static int DateTimeToInt(DateTime? date, string? format)
        {
            string _format = format ?? "yyyyMMdd";
            if (date == null)
            {
                return 0;
            } else
            {
                return Convert.ToInt32(Convert.ToDateTime(date).ToString(_format));
            }
            
        }
        public static int DateTimeToInt(DateTime? date)
        {
            string _format =  "yyyyMMdd";
            var res = Convert.ToInt32(Convert.ToDateTime(date).ToString(_format));
            if (date == null)
            {
                return 0;
            } else
            {
                return res;
            }
            
        }
    }

}
