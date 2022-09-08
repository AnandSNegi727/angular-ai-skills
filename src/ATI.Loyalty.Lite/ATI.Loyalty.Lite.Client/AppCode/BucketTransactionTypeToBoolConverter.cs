using ATI.Loyalty.Common.Shared.Utilities;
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
            var isTrue = !string.IsNullOrWhiteSpace(value?.ToString()) 
                && value.ToString().IsIn(BucketTransactionType.NCEPOut.Description(),
                                         BucketTransactionType.NCEPIn.Description(),
                                         BucketTransactionType.Void.ToString(),
                                         BucketTransactionType.Expired.ToString(),
                                         BucketTransactionType.Deleted.ToString(),
                                         BucketTransactionType.Purge.ToString(),
                                         BucketTransactionType.Recovered.ToString());
            return isTrue;
        }
        
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
