using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using ATI.EAPI.Entities.Verification.Constants;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.Converter
{
    public class ErrorCodeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            object isEnabled = false;
            if (value != null)
            {
                IEnumerable<string> errorCodes = value.ToString().Split(',').ToList().Distinct();              
                foreach (string errorCode in errorCodes)
                {
                    if (errorCode == VerificationErrorCode.InvalidAddress
                        || errorCode == VerificationErrorCode.ProductKeyError
                        || errorCode == VerificationErrorCode.ProviderURLError
                        || errorCode == VerificationErrorCode.ProviderServiceError
                        || errorCode == VerificationErrorCode.LicenseKeyORIntegrationError
                        || errorCode == VerificationErrorCode.NonSupportedCountry
                        || errorCode == VerificationErrorCode.StateORPostalMandatory
                        || string.IsNullOrWhiteSpace(errorCode)
                        || errorCode == VerificationErrorCode.EmailError
                        || errorCode == Constants.ContactVerificationConstant.API_ERROR_GENERIC_CODE
                        || errorCode == ((int)System.Net.HttpStatusCode.BadRequest).ToString())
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
