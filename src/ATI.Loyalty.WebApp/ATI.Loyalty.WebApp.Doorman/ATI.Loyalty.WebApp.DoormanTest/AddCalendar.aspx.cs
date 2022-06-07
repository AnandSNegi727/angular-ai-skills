using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Infragistics.Web.UI.EditorControls;
using ATI.Loyalty.Doorman.Common;
using ATI.Loyalty.Doorman.Common;

namespace DoormanTest
{
    public partial class AddCalendar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string cs = Utility.addcalendar(txtFixedDate);
            ClientScript.RegisterClientScriptBlock(this.GetType(), "popcalscript", cs, true);
            ClientScript.RegisterClientScriptBlock(this.GetType(), "script1", Utility.addcalendar(TextBox1), true);
            ClientScript.RegisterClientScriptBlock(this.GetType(), "script2", Utility.addcalendar(TextBox2), true);
            ClientScript.RegisterClientScriptBlock(this.GetType(), "script3", Utility.addcalendar(TextBox3), true);

            //addcalendar(txtFixedDate);
        }




        private void generate_selectionchanged_script(TextBox txt, WebMonthCalendar monthcal) {
            StringBuilder sb=new StringBuilder();
            sb.AppendFormat("function PopCalendar{0}() ", txt.ID);
            sb.AppendLine(" {");
            sb.AppendFormat("    if (document.getElementById('{0}').style.display == 'block')", monthcal.ClientID);
            sb.AppendLine(" {");
            sb.AppendFormat("        document.getElementById('{0}').style.display = 'none';", monthcal.ClientID);
            sb.AppendLine();
            sb.AppendLine("    }");
            sb.AppendLine("    else {");
            sb.AppendFormat("        document.getElementById('{0}').style.display = 'block';",monthcal.ClientID);
            sb.AppendLine();
            sb.AppendLine("    }");
            sb.AppendLine("}");
            sb.AppendFormat("function SetDate{0}(sender, args) ",txt.ID);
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
            ClientScript.RegisterClientScriptBlock(this.GetType(), "popcalscript", sb.ToString(), true);
        }
        private void addcalendar(TextBox txt) {
            ImageButton two=new ImageButton();
            two.ID ="img2";
            two.CssClass = "GoLeft";
            two.ImageUrl = "~/Images/calendar_icon.png";
            two.OnClientClick = string.Format("javascript:PopCalendar{0}(); return false;",txt.ID);
            txt.Parent.Controls.AddAt(txt.Parent.Controls.IndexOf(txt)+1,two);

            WebMonthCalendar one=new WebMonthCalendar();
            one.ID = "frmCalendarView";
            one.CssClass = "calendar";
            one.EnableMonthDropDown = true;
            one.EnableWeekNumbers = true;
            one.EnableYearDropDown = true;
            one.StyleSetName = "Default";
            one.Width = Unit.Pixel(130);
            txt.Parent.Controls.Add(one);

            generate_selectionchanged_script(txtFixedDate, one);
            one.ClientEvents.SelectionChanged = string.Format("SetDate{0}", txt.ID);
        }
    }
}