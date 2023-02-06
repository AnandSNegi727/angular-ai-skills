using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.Utitlity
{
    public static class CurrencyHelper
    {
        public static string GetFormattedAmount(string currencySymbol, decimal amount, int precisionValue)
        {
            string decimalFormat = $"F{precisionValue}";
            if (string.IsNullOrEmpty(currencySymbol) && precisionValue == 0) { return amount.ToString(decimalFormat); }

            return (!string.IsNullOrEmpty(currencySymbol))
                ? string.Format($"{currencySymbol}{amount.ToString(decimalFormat)}")
                : amount.ToString(decimalFormat);
        }

        public static string GetFormattedAmountWOScaling(string symbol, decimal amount, int precision)
        {
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;
            formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            return formattedAmount;
        }
    }
}
