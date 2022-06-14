using System;
using System.Windows.Data;
using System.Windows;

namespace ATI.Loyalty.Lite.Client.Converter
{
    public class boolReadOnlyReverseConveter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            bool ReadOnly = false;
            ReadOnly = !(bool)value;
            return ReadOnly;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }

        #endregion
    }
}
