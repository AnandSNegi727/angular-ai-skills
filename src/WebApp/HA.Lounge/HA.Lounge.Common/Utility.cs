using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Infragistics.Web.UI.EditorControls;

namespace HA.Lounge.Common
{
    public static class Utility
    {
        public static DateTime CombineDateAndTime(string Date, string Time)
        {
            DateTime date = Convert.ToDateTime(Date);
            DateTime time = Convert.ToDateTime(Time);
            return new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
        }
        public static TimeSpan CombineTime  (string Time) {
            return Convert.ToDateTime(Time).TimeOfDay;
        }
        public static void SafeSelectDDL(DropDownList ddl, string value)
        {
            try
            {
                ddl.SelectedValue = value;
            }
            catch (Exception)
            {
                ddl.SelectedIndex = -1;
            }
        }
        public static long? SafeDDLValue(DropDownList ddl, long? defaultvalue=null)
        {
            try
            {
                if (ddl.SelectedIndex == -1)
                    return defaultvalue;
                else if (ddl.SelectedValue == "-1")
                    return defaultvalue;
                else
                    return Convert.ToInt64(ddl.SelectedValue);
            }
            catch (Exception)
            {
                return defaultvalue;
            }
        }

        public static void SwitchOn(ImageButton btn)
        {
            btn.ImageUrl = btn.ImageUrl.Replace(".png", "_ON.png");
        }
        public static void DisplayTime(TextBox one)
        {
            if (one.Text.ToUpper().IndexOf("PM") > 0)
                one.CssClass = "RevColor";
            else
                one.CssClass = "NormalColor";
        }

        public static bool IsSelected(DropDownList one, string Msg, Label lblMessage)
        {
            if (one.SelectedValue == "")
            {
                lblMessage.Text = Msg + " is required";
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsRequired(TextBox one, string Msg, Label lblMessage)
        {
            if (one.Text.Trim() == "")
            {
                lblMessage.Text = Msg + " is required";
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsValidInt(TextBox one, string Msg, Label lblMessage)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp <= 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }
        public static bool IsValidPercent(TextBox one, string Msg, Label lblMessage)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0 || tmp>100)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }
        public static bool IsValidDecimal(TextBox one, string Msg, Label lblMessage)
        {
            Decimal tmp;
            if (!Decimal.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp <= 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }
        public static bool IsValidDateTime(TextBox one, string Msg, Label lblMessage)
        {
            DateTime tmp;
            if (!DateTime.TryParse(one.Text, out tmp))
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
        public static bool IsValidFromTo(TextBox fromdate, TextBox fromtime, TextBox todate, TextBox totime, string Msg, Label lblMessage)
        {
            if (IsValidDateTime(fromdate, Msg, lblMessage)) return true;
            if (IsValidDateTime(fromtime, Msg, lblMessage)) return true;
            if (IsValidDateTime(todate, Msg, lblMessage)) return true;
            if (IsValidDateTime(totime, Msg, lblMessage)) return true;
            if (CombineDateAndTime(fromdate.Text, fromtime.Text) >= CombineDateAndTime(todate.Text, totime.Text))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            return false;
        }

        public static string generate_selectionchanged_script(TextBox txt, WebMonthCalendar monthcal)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("function PopCalendar{0}() ", txt.ClientID);
            sb.AppendLine(" {");
            sb.AppendFormat("    if (document.getElementById('{0}').style.display == 'block')", monthcal.ClientID);
            sb.AppendLine(" {");
            sb.AppendFormat("        document.getElementById('{0}').style.display = 'none';", monthcal.ClientID);
            sb.AppendLine();
            sb.AppendLine("    }");
            sb.AppendLine("    else {");
            sb.AppendFormat("        document.getElementById('{0}').style.display = 'block';", monthcal.ClientID);
            sb.AppendLine();
            sb.AppendLine("    }");
            sb.AppendLine("}");
            sb.AppendFormat("function SetDate{0}(sender, args) ", txt.ClientID);
            sb.AppendLine(" {");
            sb.AppendLine("    var vardate = new String(args.get_dates()[0]);");
            sb.AppendFormat("    var Dt = args.get_dates()[0];");
            sb.AppendLine();
            sb.AppendFormat("    document.getElementById('{0}').focus();", txt.ClientID);
            sb.AppendLine();
            sb.AppendFormat("    document.getElementById('{0}').value = Dt.format('MM/dd/yyyy');", txt.ClientID);
            sb.AppendLine();
            sb.AppendFormat("    document.getElementById('{0}').style.display = 'none';", monthcal.ClientID);
            sb.AppendLine();
            sb.AppendLine("}");
            return sb.ToString();
        }

        public static string addcalendar(TextBox txt)
        {
            ImageButton two = new ImageButton();
            two.ID = "Img" + txt.ClientID;
            two.CssClass = "GoLeft";
            two.ImageUrl = "~/Images/calendar_icon.png";
            two.OnClientClick = string.Format("javascript:PopCalendar{0}(); return false;", txt.ClientID);
            txt.Parent.Controls.AddAt(txt.Parent.Controls.IndexOf(txt) + 1, two);

            WebMonthCalendar one = new WebMonthCalendar();
            one.ID = "Cal" + txt.ClientID;
            one.CssClass = "calendar";
            one.EnableMonthDropDown = true;
            one.EnableWeekNumbers = true;
            one.EnableYearDropDown = true;
            one.StyleSetName = "Default";
            one.Width = Unit.Pixel(130);
            txt.Parent.Controls.AddAt(txt.Parent.Controls.IndexOf(txt) + 1, one);
            one.ClientEvents.SelectionChanged = string.Format("SetDate{0}", txt.ClientID);

            return generate_selectionchanged_script(txt, one);
        }

        public static string Byte2Image(byte[] one)
        {
            return "data:image/jpeg;base64," + System.Convert.ToBase64String(one);
        }

        public static byte[] Image2Byte(string one)
        {
            var base64Position = one.IndexOf("base64");
            if (base64Position == -1) return null;

            var imageData = one.Substring(base64Position + 7);

            return System.Convert.FromBase64String(imageData);
        }
    }
}
