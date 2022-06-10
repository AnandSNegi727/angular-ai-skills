using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Controls;


namespace ATI.Loyalty.Lite.Entity
{
    /// <summary>
    /// FormValidator
    /// </summary>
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
                ControlToShowMessage.Content = msg + "";
                return true;
            }
            return false;
        }
        /// <summary>
        /// Required Field Validation
        /// </summary>
        /// <param name="textBox"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsPasswordRequired(string ControlToValidate, Label ControlToShowMessage, string msg)
        {
            if (string.IsNullOrEmpty(ControlToValidate.Trim()))
            {
                ControlToShowMessage.Content = msg + "";
                return true;
            }
            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ControlToValidate"></param>
        /// <param name="ControlToShowMessage"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool IsRequiredDateTime(string ControlToValidate, Label ControlToShowMessage, string msg)
        {
            if (string.IsNullOrEmpty(ControlToValidate.Trim()))
            {
                ControlToShowMessage.Content = msg + "";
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
                ControlToShowMessage.Content = "" + msg + " is Invalid";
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
                ControlToShowMessage.Content = "" + msg + " is Invalid";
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
                ControlToShowMessage.Content = "" + msg + " is Invalid";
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
                ControlToShowMessage.Content = "" + msg + " is Invalid";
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
        public static bool IsDropdownSelected(ComboBox ControlToValidate, Label ControlToShowMessage, string msg)
        {
            if (ControlToValidate.SelectedIndex == 0)
            {
                ControlToShowMessage.Content = "Please select an option in " + msg;
                return true;
            }
            return false;
        }
        public static bool IsDropdownSelectedMail(ComboBox ControlToValidate, Label ControlToShowMessage, string msg)
        {
            if (Convert.ToString(ControlToValidate.SelectedValue) == "0")
            {
                ControlToShowMessage.Content = "Please select an option in " + msg;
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
                controlToShowMessage.Content = msg + " is Invalid";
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
                controlToShowMessage.Content = msg + " is Invalid";
                return true;
            }
            return false;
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
                ControlToShowMessage.Content = msg;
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
                ControlToShowMessage.Content = "" + msg + " is Invalid";
                return true;
            }

            if (value < DateTime.Now.Date)
            {
                ControlToShowMessage.Content = "" + msg + " is Invalid";
                return true;
            }

            return false;
        }

        /// <summary>
        /// ValidToFromDateValidate
        /// </summary>
        /// <param name="ToDate"></param>
        /// <param name="FromDate"></param>
        /// <param name="ControlToShowMessage"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool ValidToFromDateValidate(string ToDate, string FromDate, Label ControlToShowMessage, string msg)
        {
            //if (string.IsNullOrEmpty(ToDate) || string.IsNullOrEmpty(FromDate))
            //{
            //    ControlToShowMessage.Text = "To Time & From Time Could Not Be Empty";
            //    return false;
            //}
            try
            {
                if (FromDate == string.Empty && ToDate == string.Empty) return true;
                if (Convert.ToDateTime(ToDate) < Convert.ToDateTime(FromDate))
                {
                    ControlToShowMessage.Content = "" + msg + " should be Greater";
                    return false;
                }
                return true;
            }
            catch (Exception)
            {
            }
            ControlToShowMessage.Content = "Invalid Date";
            return false;
        }

        /// <summary>
        /// IsValidFromTo
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="Msg"></param>
        /// <param name="lblMessage"></param>
        /// <returns></returns>
        public static bool IsValidFromTo(TextBox from, TextBox to, string Msg, Label lblMessage)
        {
            if (IsValidDateTime(from, Msg, lblMessage)) return true;
            if (IsValidDateTime(to, Msg, lblMessage)) return true;
            if (Convert.ToDateTime(from.Text) >= Convert.ToDateTime(to.Text))
            {
                lblMessage.Content = Msg + " is invalid";
                return true;
            }
            return false;
        }

        /// <summary>
        /// IsValidDateTime
        /// </summary>
        /// <param name="one"></param>
        /// <param name="Msg"></param>
        /// <param name="lblMessage"></param>
        /// <returns></returns>
        public static bool IsValidDateTime(TextBox one, string Msg, Label lblMessage)
        {
            DateTime tmp;
            if (!DateTime.TryParse(one.Text, out tmp))
            {
                lblMessage.Content = Msg + " is invalid";
                return true;
            }
            else if (tmp < new DateTime(1900, 1, 1) || tmp > new DateTime(2900, 1, 1))
            {
                lblMessage.Content = Msg + " is invalid";
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// ValidateSSNFormat
        /// </summary>
        /// <param name="ControlToValidate"></param>
        /// <param name="ControlToShowMessage"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool ValidateSSNFormat(TextBox ControlToValidate, Label ControlToShowMessage, string msg)
        {
            if (!string.IsNullOrEmpty(ControlToValidate.Text))
            {
                string SSNPattern = @"^(\d{3}\-?\d{2}\-?\d{4})$";
                Regex regex = new Regex(SSNPattern);
                if (!regex.IsMatch(ControlToValidate.Text))
                {
                    ControlToShowMessage.Content = msg + string.Empty;
                    return false;
                }
            }

            return true;
        }

    }
}
