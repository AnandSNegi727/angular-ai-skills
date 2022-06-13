using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Client.BusinessLogics
{
    public class CommonBusiness
    {
        ClientManager manager = new ClientManager();
        /// <summary>
        /// Rounds the amount.
        /// </summary>
        /// <param name="amount">The amount.</param>
        /// <param name="RoundType">Type of the round.</param>
        /// <param name="precision">The precision.</param>
        /// <returns></returns>
        /// <exception cref="System.Exception"></exception>
        public Decimal RoundAmount(Decimal amount, char? RoundType, int precision)
        {
            decimal number = amount < 0 ? -1 : 1;

            if (RoundType == 'R')
            {
                // Round up
                return number * Decimal.Round(Math.Abs(amount), precision);
            }
            else if (RoundType == 'T')
            {
                // Truncate
                return number * Decimal.Floor((Math.Abs(amount) * (Decimal)Math.Pow(10, precision))) / (Decimal)Math.Pow(10, precision);
            }
            else
            {
                throw new Exception(String.Format("Received an invalid rounding type for amount '{0}'.", amount));
            }
        }
        
        /// <summary>
        /// Currencies the symbol.
        /// </summary>
        /// <returns></returns>
        public string CurrencySymbol()
        {
            return System.Globalization.RegionInfo.CurrentRegion.CurrencySymbol;
        }

        /// <summary>
        /// Method to convert server time to local time
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string ConvertToLocalDateTime(object obj)
        {
            var convertedDate = string.Empty;
            if (obj != null && Convert.ToDateTime(obj.ToString()) != DateTime.MinValue)
            {
                var castTime = DateTimeOffset.Parse(obj.ToString());
                DateTime localFrozenTime = TimeZoneInfo.ConvertTimeFromUtc(castTime.UtcDateTime, TimeZoneInfo.Local);
                convertedDate = localFrozenTime.ToString();
            }
            return convertedDate;
        }
    }
}
