using System;
using System.Data;
using System.Globalization;
using System.Windows.Data;
using Infragistics.Controls.Grids;

namespace ATI.Loyalty.Lite.Client.Converter
{
    /// <summary>
    /// InfragisticsCellControlToCellValue Convertor
    /// </summary>
    /// <seealso cref="System.Windows.Data.IValueConverter" />
    public class InfragisticsCellControlToCellValueConvertor : IValueConverter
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
            string cellData = string.Empty;
            var detail = value as CellControl;
            if (detail != null)
            {
                var tag = detail.Column.Tag?.ToString();
                if (short.TryParse(tag, out short columnIndex))
                {
                    var view = detail.DataContext as DataRowView;
                    cellData = view.Row.ItemArray[columnIndex].ToString();
                }
            }

            return cellData;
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
