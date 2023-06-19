using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.Utitlity
{
    public static class FormValidator
    {
        /// <summary>
        /// Required Field Validation
        /// </summary>
        /// <param name="textBox"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsRequired(TextBox ControlToValidate, Label ControlToShowMessage, string msg)
        {
            if (string.IsNullOrEmpty(ControlToValidate.Text.Trim()))
            {
                ControlToShowMessage.Text = msg + " Is Required.";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Validate Date Time
        /// </summary>
        /// <param name="textBox"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsValidDateTime(string ValueToValidate, Label ControlToShowMessage, string msg)
        {
            DateTime value;
            if (!DateTime.TryParse(ValueToValidate, out value))
            {
                ControlToShowMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Is Valid Long Value
        /// </summary>
        /// <param name="ValueToValidate"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsValidLong(string ValueToValidate, Label ControlToShowMessage, string msg)
        {
            long value;
            if (!Int64.TryParse(ValueToValidate, out value))
            {
                ControlToShowMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Is Valid Decimal Value
        /// </summary>
        /// <param name="ValueToValidate"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsValidDecimal(string ValueToValidate, Label ControlToShowMessage, string msg)
        {
            decimal value;
            if (!Decimal.TryParse(ValueToValidate, out value))
            {
                ControlToShowMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Is Valid Decimal Value
        /// </summary>
        /// <param name="ValueToValidate"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsNonNegative(string ValueToValidate, Label ControlToShowMessage, string msg)
        {
            if (Convert.ToDecimal(ValueToValidate) <= 0)
            {
                ControlToShowMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Is Dropdown Selected
        /// </summary>
        /// <param name="ControlToValidate"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsDropdownSelected(DropDownList ControlToValidate, Label ControlToShowMessage, string msg)
        {
            if ((ControlToValidate.SelectedItem == null) || (ControlToValidate.SelectedItem.Value == "-1") || (ControlToValidate.SelectedItem.Value == "0"))
            {
                ControlToShowMessage.Text = "Please select an option in " + msg;
                return true;
            }
            return false;
        }
        public static bool IsDropdownSelectedMail(DropDownList ControlToValidate, Label ControlToShowMessage, string msg)
        {
            if (ControlToValidate.SelectedItem.Value == "0")
            {
                ControlToShowMessage.Text = "Please select an option in " + msg;
                return true;
            }
            return false;
        }
        public static bool IsDropdownSelectedItemText(DropDownList ControlToValidate, Label ControlToShowMessage, string msg)
        {
            if (ControlToValidate.SelectedItem.Text == "Select One")
            {
                ControlToShowMessage.Text = "Please select an option in " + msg;
                return true;
            }
            return false;
        }
        /// <summary>
        /// Validate Email (Normal)
        /// </summary>
        /// <param name="email"></param>
        /// <param name="controlToShowMessage"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsValidEmail(string email, Label controlToShowMessage, string msg)
        {
            const string regexEmail = @"^\w+([-+.']\w+)*@([\w\-]+)((\.(\w){2,3})+)$";
            if (!string.IsNullOrEmpty(email) && !Regex.IsMatch(email, regexEmail))
            {
                controlToShowMessage.Text = msg + " is Invalid";
                return true;
            }
            return false;
        }

        public static bool IsValidSpecificEmail(string email, Label controlToShowMessage, string msg)
        {
            //const string regexEmail = @"^([\!#\$%&'\*\+/\=?\^`\{\|\}~a-zA-Z0-9_-]+[\.]?)*[\!#\$%&'\*\+/\=?\^`\{\|\}~a-zA-Z0-9_-]+@{1}((([0-9A-Za-z_-]+)([\.]{1}[0-9A-Za-z_-]+)*\.{1}([A-Za-z]){1,6})|(([0-9]{1,3}[\.]{1}){3}([0-9]{1,3}){1}))$";
            const string regexEmail = @"(^((([A-Za-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([A-Za-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([A-Za-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([A-Za-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([A-Za-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([A-Za-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([A-Za-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([A-Za-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([A-Za-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?$)|(^[a-zA-Z0-9.!#$%&’*+\/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$)|(([0-9a-fA-F]{1,4}:){7,7}[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,7}:|([0-9a-fA-F]{1,4}:){1,6}:[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,5}(:[0-9a-fA-F]{1,4}){1,2}|([0-9a-fA-F]{1,4}:){1,4}(:[0-9a-fA-F]{1,4}){1,3}|([0-9a-fA-F]{1,4}:){1,3}(:[0-9a-fA-F]{1,4}){1,4}|([0-9a-fA-F]{1,4}:){1,2}(:[0-9a-fA-F]{1,4}){1,5}|[0-9a-fA-F]{1,4}:((:[0-9a-fA-F]{1,4}){1,6})|:((:[0-9a-fA-F]{1,4}){1,7}|:)|fe80:(:[0-9a-fA-F]{0,4}){0,4}%[0-9a-zA-Z]{1,}|::(ffff(:0{1,4}){0,1}:){0,1}((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])|([0-9a-fA-F]{1,4}:){1,4}:((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]))";
            if (string.IsNullOrEmpty(email) || !string.IsNullOrEmpty(email) && !Regex.IsMatch(email, regexEmail) || email.Contains(".."))
            {
                controlToShowMessage.Text = msg + " is Invalid";
                return true;
            }
            string domainPart = email.Substring(email.IndexOf('@') + 1);

            string localPart = email.Substring(0, email.IndexOf('@'));

            List<String> lineElements;
            lineElements = domainPart.Split('.').ToList();

            foreach (var item in lineElements)
            {
                if (item.Length > 63)
                {
                    controlToShowMessage.Text = msg + " is Invalid";
                    return true;
                }
            }
            if ((domainPart.Length > 255) || (email.Length > 320) || localPart.Length > 64)
            {
                controlToShowMessage.Text = msg + " is Invalid";
                return true;
            }

            var emailPattern = @"^((([A-Za-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([A-Za-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([A-Za-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([A-Za-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([A-Za-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([A-Za-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([A-Za-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([A-Za-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([A-Za-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([A-Za-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?$";
            if (!string.IsNullOrEmpty(email) && !Regex.IsMatch(email, emailPattern))
            {
                controlToShowMessage.Text = msg + " is Invalid";
                return true;
            }

            return false;
        }

        /// <summary>
        /// Validate Email (Normal + RFC5322)
        /// RFC5322: like user@localserver
        /// </summary>
        /// <param name="email"></param>
        /// <param name="controlToShowMessage"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsValidRFC5322Email(string email, Label controlToShowMessage, string msg)
        {
            const string regexEmail = @"^[_+A-Za-z0-9-]+(\.[_+A-Za-z0-9-]+)*@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)*([a-zA-Z]{1,4})$";
            if (!string.IsNullOrEmpty(email) && !Regex.IsMatch(email, regexEmail))
            {
                controlToShowMessage.Text = msg + " is Invalid";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Validate DateRange
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool ValidateDates(DateTime from, DateTime to, Label ControlToShowMessage, string msg)
        {
            if (from > to)
            {
                ControlToShowMessage.Text = msg;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Is Date Expired Validation
        /// </summary>
        /// <param name="textBox"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsDateExpired(TextBox ControlToValidate, Label ControlToShowMessage, string msg)
        {
            DateTime value;
            if (!DateTime.TryParse(ControlToValidate.Text, out value))
            {
                ControlToShowMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }

            if (value < DateTime.Now.Date)
            {
                ControlToShowMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }

            return false;
        }

        public static bool ValidToFromDateValidate(string ToDate, string FromDate, Label ControlToShowMessage, string msg)
        {
            //if (string.IsNullOrEmpty(ToDate) || string.IsNullOrEmpty(FromDate))
            //{
            //    ControlToShowMessage.Text = "To Time & From Time Could Not Be Empty";
            //    return false;
            //}
            try
            {
                if (FromDate == "" && ToDate == "") return true;
                if (Convert.ToDateTime(ToDate, new CultureInfo("en-US")) < Convert.ToDateTime(FromDate, new CultureInfo("en-US")))
                {
                    ControlToShowMessage.Text = "Value in " + msg + " should be Greater";
                    return false;
                }
                return true;
            }
            catch (Exception) {; }
            ControlToShowMessage.Text = "Invalid Date";
            return false;
        }
        public static bool IsValidFromTo(TextBox from, TextBox to, string Msg, Label lblMessage)
        {
            if (IsValidDateTime(from, Msg, lblMessage)) return true;
            if (IsValidDateTime(to, Msg, lblMessage)) return true;
            if (Convert.ToDateTime(from.Text) >= Convert.ToDateTime(to.Text))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            return false;
        }
        public static bool IsValidDateTime(TextBox one, string Msg, Label lblMessage, CultureInfo cultureInfo = null)
        {
            DateTime tmp;
            var date = (cultureInfo != null) ? GetDateByCulture(one.Text, cultureInfo.DateTimeFormat.ShortDatePattern) : one.Text;

            if (!DateTime.TryParse(date, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else if (tmp < new DateTime(1900, 1, 1) || tmp > new DateTime(2900, 1, 1))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsValidPhoneNumber(string phone, Label lblMessage, string Msg)
        {
            const string regexEmail = @"^[\(]? ([^0-1]){1}([0-9]){2}([-,\),/,\.])*([ ])?([^0-1]){1}([0-9]){2}[ ]?[-]?[/]?[\.]? ([0-9]){4}$";
            if (!string.IsNullOrEmpty(phone) && !Regex.IsMatch(phone, regexEmail))
            {
                lblMessage.Text = Msg + " is Invalid";
                return true;
            }
            return false;
        }

        public static bool IsAlphaNumeric(TextBox one, Label lblMessage, string Msg)
        {
            const string regexAlphaNumeric = @"^[a-zA-Z0-9]*$";
            if (!string.IsNullOrEmpty(one.Text) && !Regex.IsMatch(one.Text, regexAlphaNumeric))
            {
                lblMessage.Text = Msg + " is Invalid, It should be alphanumeric only";
                return true;
            }
            return false;
        }

        public static bool IsAlphaNumericCheckComma(TextBox one, Label lblMessage, string Msg)
        {
            const string regexAlphaNumeric = @"^[0-9a-zA-z\,]+[\r\n]*$";
            if (!string.IsNullOrEmpty(one.Text) && !Regex.IsMatch(one.Text, regexAlphaNumeric))
            {
                lblMessage.Text = Msg + " is Invalid, It should be alphanumeric only";
                return true;
            }
            return false;
        }

        private static string GetDateByCulture(string date, string cultureDateFormat)
        {
            return DateTime.ParseExact(date, cultureDateFormat, null).ToString();
        }

    }
}
