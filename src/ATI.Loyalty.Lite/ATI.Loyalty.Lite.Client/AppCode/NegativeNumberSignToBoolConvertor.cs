using System;
using System.Windows.Data;
using System.Globalization;
using ATI.Loyalty.Common.Shared;
using System.Text.RegularExpressions;

namespace ATI.Loyalty.Lite.Client.Converter
{
    /// <summary>
    /// NegativeNumberSignToBoolConvertor Convertor
    /// </summary>
    /// <seealso cref="System.Windows.Data.IValueConverter" />
    public class NegativeNumberSignToBoolConvertor : IValueConverter
    {
        /// <summary>
        /// Converts a value.
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        /// <returns>
        /// A converted value. If the method returns null, the valid null value is used.
        /// </returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return !string.IsNullOrWhiteSpace(value?.ToString()) && Regex.IsMatch(value.ToString(), GlobalConstants.INSIDE_PARENTHESIS_REGEX);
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
            return value;
        }
    }
}
