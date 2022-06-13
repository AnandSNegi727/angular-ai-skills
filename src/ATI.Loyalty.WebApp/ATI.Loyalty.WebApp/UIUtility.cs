using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using Infragistics.Web.UI.EditorControls;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public static class UIUtility
    {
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

            Panel pnl = new Panel();
            pnl.Style.Add("z-index","999");
            pnl.Style.Add("posistion","relative");
            pnl.Style.Add("float", "clear");

            WebMonthCalendar one = new WebMonthCalendar();
            one.ID = "Cal" + txt.ClientID;
            one.CssClass = "calendar GoLeft";
            one.EnableMonthDropDown = true;
            one.EnableWeekNumbers = true;
            one.EnableYearDropDown = true;
            one.StyleSetName = "Default";
            one.Width = Unit.Pixel(150);

            pnl.Controls.Add(one);
            txt.Parent.Controls.AddAt(txt.Parent.Controls.IndexOf(txt), pnl);
            one.ClientEvents.SelectionChanged = string.Format("SetDate{0}", txt.ClientID);

            return generate_selectionchanged_script(txt, one);
        }

        /// <summary>
        /// Binds the drop down.
        /// </summary>
        /// <param name="drpObject">The DRP object.</param>
        /// <param name="dataBinder">The data binder.</param>
        /// <param name="value">The value.</param>
        /// <param name="text">The text.</param>
        /// <param name="customSelectText">The custom select text.</param>
        public static void BindDropDown(DropDownList drpObject, object dataBinder, string text, string value, string customSelectText = GlobalConstants.SELECT)
        {
            try
            {
                drpObject.DataSource = dataBinder;
                drpObject.DataTextField = text;
                drpObject.DataValueField = value;
                drpObject.DataBind();
                if (!string.IsNullOrWhiteSpace(customSelectText))
                {
                    var li = new ListItem { Text = customSelectText, Value = GlobalConstants.NEGONE };
                    drpObject.Items.Insert(0, li);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        /// <summary>
        /// Binds the listbox.
        /// </summary>
        /// <param name="lstObject">The list box object.</param>
        /// <param name="dataBinder">The data binder.</param>
        /// <param name="value">The value.</param>
        /// <param name="text">The text.</param>       
        public static void BindListBox(ListBox lstObject, object dataBinder, string text, string value)
        {
            try
            {
                lstObject.DataSource = dataBinder;
                lstObject.DataTextField = text;
                lstObject.DataValueField = value;
                lstObject.DataBind();               
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        /// <summary>
        /// Add tool tip to the listbox items.
        /// </summary>
        /// <param name="lstObject">The list box object.</param>        
        public static void AddTooltipOnListboxItems(ListBox lstObject)
        {
            try
            {
                if(lstObject != null)
                {
                    //Tooltip for all items of listbox
                    foreach (ListItem lst in lstObject.Items)
                    {
                        lst.Attributes.Add("title", lst.Text);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        /// <summary>
        /// This method removes already existing items from the listbox based upon list box value.
        /// </summary>
        /// <param name="itemsToRemoveIds"></param>
        /// <param name="lbox"></param>
        public static void RemoveAlreadyExistingItemsFromListbox(List<long> itemsToRemoveIds, ListBox lbox)
        {
            try
            {
                if (lbox != null && lbox.Items != null)
                {
                    List<ListItem> itemsToRemove = new List<ListItem>();
                    foreach (ListItem listItem in lbox.Items)
                    {
                        if (itemsToRemoveIds.Any(x => x == Convert.ToInt64(listItem.Value)))
                            itemsToRemove.Add(listItem);
                    }
                    foreach (ListItem listItem in itemsToRemove)
                    {
                        lbox.Items.Remove(listItem);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        /// <summary>
        /// Extension method to sort the listbox alphabetically.
        /// </summary>
        /// <param name="lbox"></param>
        public static void SortListboxAlphabetically(this ListBox lbox)
        {
            try
            {
                if(lbox != null && lbox.Items.Count > 0)
                {
                    List<ListItem> list = new List<ListItem>();

                    foreach (ListItem li in lbox.Items)
                        list.Add(li);

                    List<ListItem> sorted = list.OrderBy(x => x.Text).ToList();
                    lbox.Items.Clear();

                    foreach (ListItem li in sorted)
                        lbox.Items.Add(li);
                }                
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }


    }
}