using Microsoft.AspNetCore.Components.Forms;
using System.Numerics;

namespace EA.NetDevPack.Utilities
{
    public static class Utilities
    {
        public static string NumberToText(decimal? inputNumber)
        {
            if (inputNumber == null)
            {
                return "";
            } else
            {
                string[] unitNumbers = new string[] { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
                string[] placeValues = new string[] { "", "nghìn", "triệu", "tỷ" };
                bool isNegative = false;

                // -12345678.3445435 => "-12345678"
                string sNumber = inputNumber.ToString();
                decimal number = Convert.ToDecimal(sNumber);
                if (number < 0)
                {
                    number = -number;
                    sNumber = number.ToString();
                    isNegative = true;
                }


                int ones, tens, hundreds;

                int positionDigit = sNumber.Length;   // last -> first

                string result = " ";


                if (positionDigit == 0)
                    result = unitNumbers[0] + result;
                else
                {
                    // 0:       ###
                    // 1: nghìn ###,###
                    // 2: triệu ###,###,###
                    // 3: tỷ    ###,###,###,###
                    int placeValue = 0;

                    while (positionDigit > 0)
                    {
                        // Check last 3 digits remain ### (hundreds tens ones)
                        tens = hundreds = -1;
                        ones = Convert.ToInt32(sNumber.Substring(positionDigit - 1, 1));
                        positionDigit--;
                        if (positionDigit > 0)
                        {
                            tens = Convert.ToInt32(sNumber.Substring(positionDigit - 1, 1));
                            positionDigit--;
                            if (positionDigit > 0)
                            {
                                hundreds = Convert.ToInt32(sNumber.Substring(positionDigit - 1, 1));
                                positionDigit--;
                            }
                        }

                        if ((ones > 0) || (tens > 0) || (hundreds > 0) || (placeValue == 3))
                            result = placeValues[placeValue] + result;

                        placeValue++;
                        if (placeValue > 3) placeValue = 1;

                        if ((ones == 1) && (tens > 1))
                            result = "một " + result;
                        else
                        {
                            if ((ones == 5) && (tens > 0))
                                result = "lăm " + result;
                            else if (ones > 0)
                                result = unitNumbers[ones] + " " + result;
                        }
                        if (tens < 0)
                            break;
                        else
                        {
                            if ((tens == 0) && (ones > 0)) result = "lẻ " + result;
                            if (tens == 1) result = "mười " + result;
                            if (tens > 1) result = unitNumbers[tens] + " mươi " + result;
                        }
                        if (hundreds < 0) break;
                        else
                        {
                            if ((hundreds > 0) || (tens > 0) || (ones > 0))
                                result = unitNumbers[hundreds] + " trăm " + result;
                        }
                        result = " " + result;
                    }
                }

                //"Loại bỏ trường hợp x00
                result = result.Replace("không mươi không", "");

                //"Loại bỏ trường hợp 00x
                result = result.Replace("không mươi", "linh ");

                //"Loại bỏ trường hợp x0, x>=2
                result = result.Replace("mươi không", "mươi");

                //"Fix trường hợp 10
                result = result.Replace("một mươi", "mười");

                //"Fix trường hợp x4, x>=2
                //result = result.Replace("mươi bốn", "mươi tư");

                //"Fix trường hợp x04
                //result = result.Replace("linh bốn", "linh tư");

                //"Fix trường hợp x5, x>=2
                result = result.Replace("mươi năm", "mươi lăm");

                //"Fix trường hợp x1, x>=2
                result = result.Replace("mươi một", "mươi mốt");

                //"Fix trường hợp x15
                result = result.Replace("mười năm", "mười lăm");

                //"Bỏ ký tự space
                result = result.Trim();
                if (isNegative) result = "Âm " + result;

                if (result == null || result == "")
                {
                    return null;
                } 
                string f = result.Substring(0, 1).ToUpper();
                result = f + result.Substring(1);
                return result;
            }
        }

        private class Currency_CurrencyName
        {
            public string CurrencyCode { get; set; }
            public string CurrencyName { get; set; }
        }
        public static string NumberToText_Currency(decimal? inputNumber, string currency = "")
        {
            if (inputNumber == null) return "";

            if (inputNumber == 0)
            {
                return "Không" + GetCurrencyName(currency);
            }

            decimal number = inputNumber.Value;
            decimal integerPart = Math.Truncate(number);
            decimal decimalPart = number - integerPart;

            string result = "";

            if (integerPart > 0)
            {
                result += NumberToText(integerPart);
            }

            if (decimalPart > 0)
            {
                string decimalText = NumberToText(Convert.ToDecimal((decimalPart * (decimal)Math.Pow(10, CountDecimalPlaces(decimalPart))).ToString("0")));
                decimalText = char.ToLower(decimalText[0]) + decimalText.Substring(1);
                result += " phẩy " + decimalText;
            }

            result += GetCurrencyName(currency);
            return result;
        }

        private static string GetCurrencyName(string currency)
        {
            var currencyMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["VND"] = " đồng",
                ["USD"] = " dollar Mỹ",
                ["GBP"] = " bảng Anh",
                ["EUR"] = " euro",
                ["CAD"] = " dollar Canada",
                ["HKD"] = " dollar Hồng Kông",
                ["AUD"] = " dollar Úc",
                ["CNY"] = " nhân dân tệ",
                ["SGD"] = " dollar Singapore",
                ["JPY"] = " yên"
            };

            return currencyMap.TryGetValue(currency, out var name) ? name : (!string.IsNullOrEmpty(currency) ? " " + currency : "");
        }

        private static int CountDecimalPlaces(decimal number)
        {
            int[] bits = decimal.GetBits(number);
            byte scale = (byte)((bits[3] >> 16) & 0x7F);
            return scale;
        }
    }
}
