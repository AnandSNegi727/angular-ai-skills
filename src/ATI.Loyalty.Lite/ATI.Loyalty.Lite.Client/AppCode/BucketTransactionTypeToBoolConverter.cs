using System;
using System.Globalization;
using System.Windows.Data;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.Lite.Client.Converter
{
    public class BucketTransactionTypeToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var isTrue = !string.IsNullOrWhiteSpace(value?.ToString()) && (value.ToString().Replace(" ", string.Empty).ToUpper().Equals(BucketTransactionType.NCEPOut.ToString().ToUpper(), StringComparison.InvariantCultureIgnoreCase) ||
                    value.ToString().Replace(" ", string.Empty).ToUpper().Equals(BucketTransactionType.NCEPIn.ToString().ToUpper(), StringComparison.InvariantCultureIgnoreCase) ||
                    value.ToString().Replace(" ", string.Empty).ToUpper().Equals(BucketTransactionType.Void.ToString().ToUpper(), StringComparison.InvariantCultureIgnoreCase)||
                    value.ToString().Replace(" ", string.Empty).ToUpper().Equals(BucketTransactionType.Expired.ToString().ToUpper(), StringComparison.InvariantCultureIgnoreCase)||
                    value.ToString().Replace(" ", string.Empty).ToUpper().Equals(BucketTransactionType.Deleted.ToString().ToUpper(), StringComparison.InvariantCultureIgnoreCase)||
                    value.ToString().Replace(" ", string.Empty).ToUpper().Equals(BucketTransactionType.Purge.ToString().ToUpper(), StringComparison.InvariantCultureIgnoreCase)||
                    value.ToString().Replace(" ", string.Empty).ToUpper().Equals(BucketTransactionType.Recovered.ToString().ToUpper(), StringComparison.InvariantCultureIgnoreCase));
            return isTrue;
        }
        
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
