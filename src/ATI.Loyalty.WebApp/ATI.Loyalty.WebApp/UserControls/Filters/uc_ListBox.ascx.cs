using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using Newtonsoft.Json;

namespace ATI.Loyalty.WebApp.UserControls.Filters
{
    public partial class uc_ListBox : UserControl, IReportUserControl
    {
        private const string UcData = "UcData";
        public object DataSource { get; set; }
        public string DataTextField { get; set; }
        public string DataValueField { get; set; }
        public override void DataBind()
        {
            lstShared.DataSource = DataSource;
            lstShared.DataTextField = DataTextField;
            lstShared.DataValueField = DataValueField;
            lstShared.DataBind();
        }

        public string SelectedValue
        {
            get
            {
                return GetSelectedListItems();
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            GetLabelText();
        }
        private void GetLabelText()
        {
            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.DisplayName))
            {
                lblParamName.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[ReportAttribute.DisplayName]);
                lblselected.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[ReportAttribute.DisplayName]);
            }
            else
            {
                lblParamName.Text = (string)GetLocalResourceObject(FilterInfo.ParameterName);
                lblselected.Text = (string)GetLocalResourceObject(FilterInfo.ParameterName);
            }

        }

        private string ManageListBox()
        {
            string str = string.Empty;
            if (!string.IsNullOrEmpty(Convert.ToString(Session[UcData])))
            {
                var objUserControlJson = JsonConvert.DeserializeObject<List<UserControlJSON>>(Convert.ToString(Session[UcData]));
                if (objUserControlJson.Count > 0)
                {
                    lstShared.Items.Clear();
                    lstNotShared.Items.Clear();
                    List<UserControlJSON> sharedList = objUserControlJson.Where(a => a.Type.Equals($"{FilterInfo.ParameterName}Shared")).ToList();
                    List<UserControlJSON> nonSharedList = objUserControlJson.Where(a => a.Type.Equals($"{FilterInfo.ParameterName}NonShared")).ToList();
                    if (nonSharedList.Count > 0)
                    {
                        foreach (var item in sharedList)
                        {
                            str = $"{str}{item.Key},";
                        }
                    }
                    lstShared.DataSource = sharedList;
                    lstShared.DataTextField = "Value";
                    lstShared.DataValueField = "Key";
                    lstShared.DataBind();

                    lstNotShared.DataSource = nonSharedList;
                    lstNotShared.DataTextField = "Value";
                    lstNotShared.DataValueField = "Key";
                    lstNotShared.DataBind();
                }
            }
            return str.Trim(',');
        }
        private string GetSelectedListItems()
        {
            string str = ManageListBox();
            return $"{(string.IsNullOrEmpty(str) ? "" : $"&{FilterInfo.ParameterName}={str}")}";
        }

        private void Add_Or_Remove_ListItem(ListBox lstFrmItems, ListBox lstToItems)
        {
            try
            {
                for (int i = lstFrmItems.Items.Count - 1; i >= 0; i--)
                {
                    if (lstFrmItems.Items[i].Selected)
                    {
                        lstToItems.Items.Add(lstFrmItems.Items[i]);
                        lstFrmItems.Items.Remove(lstFrmItems.Items[i]);
                    }
                }
                lstToItems.ClearSelection();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Add_Or_Remove_ListItem", "Report", ex.ToString());
            }
        }

        private void MoveAllListItems(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = lstNotShared.Items.Count - 1; i >= 0; i--)
                    {
                        lstShared.Items.Add(lstNotShared.Items[i]);
                        lstShared.ClearSelection();
                        lstNotShared.Items.Remove(lstNotShared.Items[i]);
                    }
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstShared.Items.Count - 1; i >= 0; i--)
                    {
                        lstNotShared.Items.Add(lstShared.Items[i]);
                        lstNotShared.ClearSelection();
                        lstShared.Items.Remove(lstShared.Items[i]);
                    }
                }

                //Tooltip for all items of listbox
                foreach (ListItem list in lstShared.Items)
                {
                    list.Attributes.Add("title", list.Text);
                    if (dicListOfInactiveBuckets.ContainsKey(Convert.ToInt32(list.Value)))
                    {
                        list.Attributes["style"] = "color:red;";
                    }
                }
                //Tooltip for all items of listbox
                foreach (ListItem list in lstNotShared.Items)
                {
                    list.Attributes.Add("title", list.Text);
                    if (dicListOfInactiveBuckets.ContainsKey(Convert.ToInt32(list.Value)))
                    {
                        list.Attributes["style"] = "color:red;";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        private Dictionary<int, string> dicListOfInactiveBuckets
        {
            get
            {
                return (ViewState["MaintainInactiveBckts"] != null) ? (Dictionary<int, string>)ViewState["MaintainInactiveBckts"] : null;
            }
            set
            {
                ViewState["MaintainInactiveBckts"] = value;
            }
        }

        public ReportFilter FilterInfo { get; set; }

        public void Bind(object dataSource, string dataTextField, string dataValueField)
        {
            lstShared.DataSource = dataSource;
            lstShared.DataTextField = dataTextField;
            lstShared.DataValueField = dataValueField;
            lstShared.DataBind();
        }

        public string GetQueryString()
        {
            if (SelectedValue != "")
            {
                return SelectedValue;
            }
            else
            {
                return "";
            }
        }
    }
    public class UserControlJSON
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public string Type { get; set; }
    }
}