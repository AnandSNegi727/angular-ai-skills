using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows;
using System.Windows.Media;

namespace ATI.Loyalty.Lite.Client.Converter
{
    public class TempAddressColorConverter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            bool IsTempAddress = (bool)value;

            if (IsTempAddress)
            {
                return new System.Windows.Media.SolidColorBrush(Colors.Green);
            }
            else
            {
                return new System.Windows.Media.SolidColorBrush(Colors.Black);
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }

        #endregion
    }
}
