using System;
using System.Windows.Data;
using System.Windows;
using ATI.Loyalty.Lite.Client;

namespace ATI.Loyalty.Lite.Client.Converter
{
    public class AppModeToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            AppMode Mode = (AppMode)value;
            Visibility result = Visibility.Visible;
            switch (Mode)
            {
                case AppMode.Floating:
                    result = Visibility.Collapsed;
                    break;
                case AppMode.Docked:
                    result = Visibility.Visible;
                    break;
            }

            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
