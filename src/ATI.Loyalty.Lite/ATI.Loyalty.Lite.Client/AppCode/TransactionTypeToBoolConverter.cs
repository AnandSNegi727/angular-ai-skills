using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.Lite.Client.Converter
{
    public class TransactionTypeToBoolConverter: IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return !string.IsNullOrWhiteSpace(value?.ToString())
                     && value.ToString().IsIn(TransactionTypesEnum.Earning.GetDisplayName(),
                                          TransactionTypesEnum.Adjustment.GetDisplayName(),
                                          TransactionTypesEnum.Reward.GetDisplayName(),
                                          TransactionInitiatorsEnum.TierBonus.GetDescription());
        }

        /// <summary>
        /// Converts a value.
        /// </summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type to convert to.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        /// <returns>
        /// A converted value. If the method returns null, the valid null value is used.
        /// </returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
