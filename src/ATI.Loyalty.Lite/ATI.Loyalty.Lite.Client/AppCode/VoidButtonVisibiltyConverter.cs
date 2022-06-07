using System;
using System.Windows;
using System.Windows.Data;

namespace ATI.Loyalty.Lite.Client.AppCode
{
    public class VoidButtonVisibiltyConverter : IValueConverter
    {
     
        private const string VOID = "VOID";
        private const string EXPIRED = "EXPIRED";
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string btnValue = (string)value;
            Visibility result = Visibility.Visible;
            switch (btnValue.ToUpper())
            {
                case VOID:
                case EXPIRED:
                    result = Visibility.Hidden;
                    break;
                default: 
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
