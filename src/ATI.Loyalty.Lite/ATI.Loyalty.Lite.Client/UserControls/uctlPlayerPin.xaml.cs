using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.PlayerPin;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerPin.xaml
    /// </summary>
    public partial class uctlPlayerPin : UserControl
    {
        ClientManager clientManager = new ClientManager();
        public string PlayerPin
        {
            get { return txtEnterPIN.Password.Trim(); }
        }
        public uctlPlayerPin()
        {
            InitializeComponent();
        }

        private void BtnCancel_OnClick(object sender, RoutedEventArgs e)
        {
            txtEnterPIN.Password = string.Empty;
            txtEnterPINAgain.Password = string.Empty;
            lblPINMatch.Visibility = Visibility.Collapsed;
        }
        public string Validate()
        {
            EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
            bool IsRequiredCheck = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "PIN").IsRequired;
            var _out = "";
            var sb = new StringBuilder();
            var lbl = new Label();
            if (IsRequiredCheck)
            {
                sb.Append(string.Format("{0}",
                    FormValidator.IsPasswordRequired(txtEnterPIN.Password, lbl, "Enter Pin") ? ",Pin" : string.Empty));
                sb.Append(string.Format("{0}",
                    FormValidator.IsPasswordRequired(txtEnterPINAgain.Password, lbl, "Enter Pin Again") ? ",Confirm Pin" : string.Empty));
                sb.Append(String.Format("{0}",
                    txtEnterPIN.Password != txtEnterPINAgain.Password ? ",Pins Do Not Match" : string.Empty)).ToString();
                sb.Append(String.Format("{0}",
                   txtEnterPIN.Password.Length != 4 ? $",{Client.Resources.Resource.NumericalPinValidationMsg}" : string.Empty)).ToString();
                if (sb.ToString() == "")
                {
                    string str_msg = ValidatePin();
                    sb.Append(string.Format("{0}", str_msg == string.Empty ? string.Empty : "," + str_msg));
                }
            }
            else if (txtEnterPIN.Password != string.Empty || txtEnterPINAgain.Password != string.Empty)
            {
                sb.Append(String.Format("{0}",
                    txtEnterPIN.Password != txtEnterPINAgain.Password ? ",Pins Do Not Match" : string.Empty)).ToString();
                sb.Append(String.Format("{0}",
                   txtEnterPIN.Password.Length != 4 ? $",{Client.Resources.Resource.NumericalPinValidationMsg}" : string.Empty)).ToString();
                if (sb.ToString() == "")
                {
                    string str_msg = ValidatePin();
                    sb.Append(string.Format("{0}", str_msg == string.Empty ? string.Empty : "," + str_msg));
                }
            }
            _out = sb.ToString();
            return (_out.Length > 1 ? _out : string.Empty);
        }
        public bool Save(long playerId)
        {
            bool result = false;
            try
            {
                if (txtEnterPINAgain.Password != string.Empty)
                    result = clientManager.AddPin(playerId, ClientManager.EncryptionKey, ClientManager.PropertyID, txtEnterPINAgain.Password, "", App.UserName);

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in Save. -->" + ex.Message);
            }
            return result;
        }
        public void RequiredLabelAndIsOptInPerferredVisiblity()
        {
            try
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                bool isRequired = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "PIN").IsRequired;
                if (!isRequired)
                    lblPINRequired.Visibility = Visibility.Collapsed;
                else
                    lblPINRequired.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in RequiredLabelAndIsOptInPerferredVisiblity. -->" + ex.Message);
            }
        }
        private string ValidatePin()
        {
            string strPin = txtEnterPIN.Password;
            ValidatePin objValidate = new ValidatePin();
            string str_Message = string.Empty;
            DateTime? playerDOB = null;
            try
            {
                if (ClientManager.PlayerDateOfBirthEnrollment != null)
                {
                    playerDOB = ClientManager.PlayerDateOfBirthEnrollment;
                }

                if (!objValidate.HasOnlyFourDigitsInPin(strPin))
                {
                    str_Message = Client.Resources.Resource.NumericalPinValidationMsg;
                }
                else if (!objValidate.AscSeqValidation(strPin))
                {
                    str_Message = Client.Resources.Resource.ASCSequentialPinValidationMsg;
                }
                else if (!objValidate.DescSeqValidation(strPin))
                {
                    str_Message = Client.Resources.Resource.DESCSequentialPinValidationMsg;
                }
                else if (!objValidate.SameDigitVallidation(strPin))
                {
                    str_Message = Client.Resources.Resource.SameDigitPinValidationMsg;
                }
                else if (Convert.ToDateTime(playerDOB) != DateTime.MinValue 
                    && !objValidate.BirthdayCombinationValidation(strPin, Convert.ToDateTime(playerDOB)))
                {
                    str_Message = Client.Resources.Resource.BDayCombinationPinValidationMsg;
                }

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ValidatePin. -->" + ex.ToString());
            }
            return str_Message;
        }

        private void UctlPlayerPin_OnLoaded(object sender, RoutedEventArgs e)
        {

        }

        public void ResetPin()
        {
            txtEnterPIN.Password = string.Empty;
            txtEnterPINAgain.Password = string.Empty;
        }
        private void txtEnterPINAgain_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!txtEnterPIN.Password.Equals(txtEnterPINAgain.Password))
            {
                lblPINMatch.Visibility = Visibility.Visible;
            }
            else
            {
                lblPINMatch.Visibility = Visibility.Collapsed;
            }
        }
        private void txtEnterPIN_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!txtEnterPINAgain.Password.Equals(txtEnterPIN.Password) && !String.IsNullOrEmpty(txtEnterPINAgain.Password))
            {
                lblPINMatch.Visibility = Visibility.Visible;
            }
            else
            {
                lblPINMatch.Visibility = Visibility.Collapsed;
            }
        }
        private void NumericOnly(System.Object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = IsTextNumeric(e.Text);
        }

        private static bool IsTextNumeric(string str)
        {
            System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("[^0-9]");
            return reg.IsMatch(str);
        }

    }
}
