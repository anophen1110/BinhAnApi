using Microsoft.AspNetCore.Components.Forms;
using System.Globalization;
using System.Linq.Expressions;
using System.Numerics;

namespace EA.NetDevPack.Utilities
{
    public static class FormatNumber
    {
        public static string AddPeriod(decimal? number, int? numberAfterDot = 0, string? cultureInfoCode = "vi-VN")
        {
            if (number == null)
            {
                return "";
            }

            CultureInfo cultureInfo = new CultureInfo(cultureInfoCode ?? "vi-VN");
            string formatString = (number % 1 != 0 && numberAfterDot > 0) ? "N" + numberAfterDot : "N0";

            return string.Format(cultureInfo, "{0:" + formatString + "}", number);
        }

        public static string AddComma(decimal? number, int? numberAferDot = 0)
        {
            if (number == null)
            {
                return "";
            }
            string result = "";
            switch (numberAferDot)
            {
                case 0:
                    result = String.Format("{0:#,###}", number);
                    break;
                case 1:
                    result = String.Format("{0:#,###.#}", number);
                    break;
                case 2:
                    result = String.Format("{0:#,###.##}", number);
                    break;
                case 3:
                    result = String.Format("{0:#,###.###}", number);
                    break;
                case 4:
                    result = String.Format("{0:#,###.####}", number);
                    break;
                case 5:
                    result = String.Format("{0:#,###.#####}", number);
                    break;
                default:
                    result = String.Format("{0:#,###}", number);
                    break;
            }
            return result;
        }
    }

}
