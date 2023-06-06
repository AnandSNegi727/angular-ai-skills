using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
            object isEnabled = false;
            if (value != null)
            {
                string input = value.ToString();
                string[] errorCodes = input.Split(',');
                foreach (string errorCode in errorCodes)
                {
                    if (errorCode == VerificationErrorCode.InvalidAddress || errorCode == VerificationErrorCode.ProductKeyError || errorCode == VerificationErrorCode.ProviderURLError
                    || errorCode == VerificationErrorCode.ProviderServiceError || errorCode == VerificationErrorCode.LicenseKeyORIntegrationError || errorCode == VerificationErrorCode.NonSupportedCountry
                    || errorCode == VerificationErrorCode.UnknownStatus || errorCode == VerificationErrorCode.EmailError)
                    {
                        isEnabled = false;
                    }
                    else
                    {
                        isEnabled = true;
                    }
                }
            }
            return isEnabled;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
