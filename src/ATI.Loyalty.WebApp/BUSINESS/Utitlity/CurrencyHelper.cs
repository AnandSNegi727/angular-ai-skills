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
    }
}
