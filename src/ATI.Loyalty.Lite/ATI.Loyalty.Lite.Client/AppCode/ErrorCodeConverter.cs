using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using ATI.EAPI.Entities.Verification.Constants;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.Lite.Client.Converter
{
    public class ErrorCodeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string errorCode = value.ToString();
            if (errorCode == VerificationErrorCode.InvalidAddress || errorCode == VerificationErrorCode.ProductKeyError || errorCode == VerificationErrorCode.ProviderURLError
            || errorCode == VerificationErrorCode.ProviderServiceError || errorCode == VerificationErrorCode.LicenseKeyORIntegrationError || errorCode == VerificationErrorCode.NonSupportedCountry 
            || errorCode == VerificationErrorCode.UnknownStatus || errorCode == VerificationErrorCode.EmailError)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
