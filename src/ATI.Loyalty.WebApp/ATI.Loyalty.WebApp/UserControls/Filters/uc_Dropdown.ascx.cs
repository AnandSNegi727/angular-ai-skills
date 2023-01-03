using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.UserControls.Filters
{
    public partial class uc_Dropdown : System.Web.UI.UserControl, IReportUserControl
    {
        private const string UcData = "UcData";
        private const string CreatedBy = "CreatedBy";
        private const string All = "All";
        private const string SelectOne = "Select One";
        private const string Status = "Status";
        private const string AccountStatus = "AccountStatus";
        #region[Properties]
        public ReportFilter FilterInfo { get; set; }

        public string SelectedValue
        {
            get
            {
                return GetSelectedValues();
            }
        }

        public object DataSource { get; set; }
        public string DataTextField { get; set; }
        public string DataValueField { get; set; }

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
        public override void DataBind()
        {
            lstTransactionType.DataSource = DataSource;
            lstTransactionType.DataTextField = DataTextField;
            lstTransactionType.DataValueField = DataValueField;
            lstTransactionType.DataBind();
            lstTransactionType.Items.Remove(All);
            lstTransactionType.Items.Add(SelectOne);
        }

        public bool IsAllOptionSelected { get; set; }
        public void Bind(object dataSource, string dataTextField, string dataValueField)
        {
            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsDropdown))
            {
                ddlStatus.Visible = true;
                lstTransactionType.Visible = false;
                ddlStatus.DataSource = dataSource;
                ddlStatus.DataTextField = dataTextField;
                ddlStatus.DataValueField = dataValueField;
                ddlStatus.DataBind();
                ListItem removeItem = ddlStatus.Items.FindByText(All);
                if (removeItem != null)
                {
                    string index = removeItem.Value == "" ? "" : removeItem.Value == "0" ? "" : "";
                    ddlStatus.Items.Remove(removeItem);
                    ddlStatus.Items.Remove(All);
                    ddlStatus.Items.Insert(0, new ListItem(All, index));
                }
                if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsMandatory) && !ddlStatus.Items.Contains(new ListItem(SelectOne, "0")))
                {
                    if (removeItem != null)
                    {
                        ddlStatus.Items.Remove(removeItem);
                    }
                    ddlStatus.Items.Insert(0, new ListItem(SelectOne, "0"));
                }
            }
            else
            {
                lstTransactionType.Visible = true;
                ddlStatus.Visible = false;
                lstTransactionType.DataSource = dataSource;
                lstTransactionType.DataTextField = dataTextField;
                lstTransactionType.DataValueField = dataValueField;
                lstTransactionType.DataBind();
            }
        }

        #endregion
     
        private void IsMandatory()
        {
            Initialval.Value = All;

            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsMandatory) && !FilterInfo.Attributes.ContainsKey(ReportAttribute.IsDropdown))
            {
                if (Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsMandatory]))
                {
                    ReqDropDown.Enabled = true;
                    ReqStatus.Enabled = false;
                    ReqDropDown.Enabled = Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsMandatory]);
                    Initialval.Value = SelectOne;
                }
            }
            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsMandatory) && FilterInfo.Attributes.ContainsKey(ReportAttribute.IsDropdown))
            {
                if (Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsMandatory]))
                {
                    ReqStatus.Enabled = true;
                    ReqDropDown.Enabled = false;
                    ReqStatus.Enabled = Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsMandatory]);
                    Initialval.Value = SelectOne;
                }
            }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            IsAllOptionSelected = false;
            GetLabelText();
            IsMandatory();
        }
        private void GetLabelText()
        {
            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.DisplayName))
            {
                lblParamName.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[ReportAttribute.DisplayName]);
            }
            else
            {
                lblParamName.Text = (string)GetLocalResourceObject(FilterInfo.ParameterName);
            }
        }
        private void ManageListBox()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session[UcData])))
            {
                var objUserControlJson = Newtonsoft.Json.JsonConvert.DeserializeObject<List<UserControlJSON>>(Convert.ToString(Session[UcData])).Distinct().ToList();
                if (objUserControlJson.Count > 0)
                {
                    if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsDropdown))
                    {
                        ddlStatus.Items.Clear();
                        Bind(objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName)).Distinct(), "Value", "Key");
                        foreach (var item in objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName + "_selected")).Distinct())
                        {
                            ddlStatus.Items.FindByValue(item.Key).Selected = true;
                        }
                    }
                    else
                    {
                        lstTransactionType.Items.Clear();
                        Bind(objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName)).Distinct(), "Value", "Key");
                        foreach (var item in objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName + "_selected")).Distinct())
                        {
                            lstTransactionType.Items.FindByValue(item.Key).Selected = true;
                        }
                    }
                    IsAllOptionSelected = objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName + "_OnAllSelected")).Count() > 0 ? true : false;
                }
            }
        }

        

        private string GetSelectedValues()
        {
            ManageListBox();
            IsMandatory();
            string displayname = FilterInfo.ParameterName;
            string transactionIds = string.Empty;
            StringBuilder transactionsStringBuilder = new StringBuilder();
            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsDropdown) )
            {
                if (Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsDropdown]) || ddlStatus.SelectedItem.Text !=All)
                {
                    if (ddlStatus.SelectedItem.Text != All)
                    {
                        var transactions = ddlStatus.Items.OfType<ListItem>().Where(r => r.Selected)?.ToList();
                        int count = transactions.Count;
                        transactions.ForEach(item =>
                        {
                            transactionsStringBuilder.Append(item.Value);
                            count--;
                            if (count > 0)
                            {
                                transactionsStringBuilder.Append(",");
                            }
                        });
                    }
                }
            }
            else
            {
                var transactions = lstTransactionType.Items.OfType<ListItem>().Where(r => r.Selected)?.ToList();
                if (transactions != null)
                {
                    int count = transactions.Count;
                    transactions.ForEach(item =>
                    {
                        transactionsStringBuilder.Append(item.Value);
                        count--;
                        if (count > 0)
                        {
                            transactionsStringBuilder.Append(",");
                        }
                    });
                }
            }
            transactionIds = transactionsStringBuilder.ToString();
            if ((transactionIds != "" && IsAllOptionSelected == false)|| (transactionIds != "" && FilterInfo.Attributes.ContainsKey(ReportAttribute.EnableSendingAllValues) && Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.EnableSendingAllValues])))
            {
                return $"&{displayname}={transactionIds.Trim(',')}";
            }            
            else return "";
        }
    }
}