using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data.Rules;
using ATI.Loyalty.Doorman.Common;
using ATI.Loyalty.WebApp.Entity;

namespace DoormanTest
{
    public partial class ManageRewardsRule : System.Web.UI.Page
    {
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        enum RuleStatus { Active, PendingApproval, InDevelopment, Inactive }
        RulesDAL rulesDAL = new RulesDAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
            }
            else
            {
                objGroupPermission = new GroupPermissionInfo();
                objGroupPermission.MANAGEACHIEVER = false;
                objSessionInfo = new SessionInfo();
                objSessionInfo.LoginName = "TEST";
            } 
            if (!Page.IsPostBack)
            {
                BindLevel(null,lstLevel1);
                if (Request.QueryString["ID"] == "")
                {
                    Response.Redirect("ManagerRewardsRuleList.aspx");
                    return;
                }
                else
                {
                    hidRuleID.Value = Request.QueryString["ID"];
                    BindRule();
                }

            }
            if (objGroupPermission.ALLOWBASERULEOPTION)
            {
                this.chkBaseRule.Enabled = true;
            }
            else
            {
                this.chkBaseRule.Enabled = false;
            }
            lblMessage.Text = "";
        }

        private void BindRule()
        {
            RuleDetail one;
            hidCurrent.Value = "Pre";
            if (hidRuleID.Value != "0")
            {
                one = rulesDAL.GetRuleDetails(Convert.ToInt64(hidRuleID.Value))[0];
                chkBaseRule.Checked = one.BaseRule;
            }
            else
            {
                one = new RuleDetail();
                one.ViewableFlag = true;
                one.ActiveFlag = false;
                one.EditableFlag = true;
            }
            txtRuleName.Text = one.RuleName;
            txtRuleDescription.Text = one.RuleDescription;
            txtRuleFrom.Text = one.ActivationDate.ToString("MM/dd/yyyy");
            txtRuleTo.Text = one.DeactivationDate.ToString("MM/dd/yyyy");
            chkCombinable.Checked = one.CombinableFlag;
            hidPre.Value = one.PreAction;
            hidRule.Value = one.RuleFormula;
            hidPost.Value = one.PostAction;
            BindStatus(one);
            DisplayRule();
        }
        
        private void BindStatus(RuleDetail one)
        {
            List<ListItem> list = new List<ListItem>();
            RuleStatus status;
            if (one.ActiveFlag && one.ViewableFlag)
                status = RuleStatus.Active;
            else if (one.ViewableFlag && one.EditableFlag)
                status = RuleStatus.InDevelopment;
            else if (one.ViewableFlag)
                status = RuleStatus.PendingApproval;
            else
                status = RuleStatus.Inactive;

            switch (status) {
                case RuleStatus.InDevelopment:
                    list.Add(new ListItem("Pending Approval",RuleStatus.PendingApproval.ToString()));
                    list.Add(new ListItem("In Development", RuleStatus.InDevelopment.ToString()));
                    list.Add(new ListItem("Inactive", RuleStatus.Inactive.ToString()));
                    break;
                case RuleStatus.PendingApproval:
                    list.Add(new ListItem("Active", RuleStatus.Active.ToString()));
                    list.Add(new ListItem("Pending Approval",RuleStatus.PendingApproval.ToString()));
                    list.Add(new ListItem("In Development", RuleStatus.InDevelopment.ToString()));
                    list.Add(new ListItem("Inactive", RuleStatus.Inactive.ToString()));
                    break;
                case RuleStatus.Inactive:
                    list.Add(new ListItem("Pending Approval",RuleStatus.PendingApproval.ToString()));
                    list.Add(new ListItem("In Development", RuleStatus.InDevelopment.ToString()));
                    list.Add(new ListItem("Inactive", RuleStatus.Inactive.ToString()));
                    break;
            }
            ddlStatus.DataSource = list;
            ddlStatus.DataTextField = "Text";
            ddlStatus.DataValueField = "Value";
            ddlStatus.DataBind();
            ddlStatus.SelectedValue = status.ToString();
        }
        
        private void BindLevel(long? variableID, ListBox lst)
        {
            List<Variable> list = rulesDAL.GetVariables(variableID);
            lst.DataSource = list;
            lst.DataTextField = "DisplayName";
            lst.DataValueField = "ID";
            lst.DataBind();
            ddlValue.Visible = false;
            txtValue.Visible = false;
            btnAddCtrlValue.Visible = false;
        }
        
        private void DisplayRule()
        {
            btnPre.ImageUrl = "~/Images/Rewards/buttonRewardsPreAction.png";
            btnRule.ImageUrl = "~/Images/Rewards/ButtonRewardsRule.png";
            btnPost.ImageUrl = "~/Images/Rewards/ButtonRewardsPostAction.png";
            switch (hidCurrent.Value)
            {
                case "Pre":
                    txtRule.Text = hidPre.Value;
                    btnPre.ImageUrl = "~/Images/Rewards/buttonRewardsPreAction_ON.png";
                    break;
                case "Rule":
                    txtRule.Text = hidRule.Value;
                    btnRule.ImageUrl = "~/Images/Rewards/ButtonRewardsRule_ON.png";
                    break;
                case "Post":
                    txtRule.Text = hidPost.Value;
                    btnPost.ImageUrl = "~/Images/Rewards/ButtonRewardsPostAction_ON.png";
                    break;
            }
        }

        private void SaveCurrentRule()
        {
            switch (hidCurrent.Value)
            {
                case "Pre":
                    hidPre.Value = txtRule.Text;
                    break;
                case "Rule":
                    hidRule.Value = txtRule.Text;
                    break;
                case "Post":
                    hidPost.Value = txtRule.Text;
                    break;
            }
        }

        protected string GetControlId(string control)
        {
            if (Page.FindControl(control) == null)
            {
                return null;
            }
            return Page.FindControl(control).ClientID;

        }

        private void ListSelectionChanged(ListBox lst1, ListBox lst2)
        {
            Variable one = new Variable(lst1.SelectedValue);
            switch (one.DataType)
            {
                case "C":
                    BindLevel(one.VariableID, lst2);
                    break;
                case "D":
                case "I":
                case "L":
                case "S":
                    hidVariable.Value = one.VariableName;
                    lblVariable.Text = one.VariableName;
                    ddlValue.Visible = false;
                    txtValue.Visible = false;
                    pnlValue2.Visible = false;
                    switch (one.DataControl)
                    {
                        case "T":
                            txtValue.Visible = true;
                            txtValue.Text = "";
                            btnAddCtrlValue.Visible = true;
                            btnAddCtrlValue.OnClientClick = string.Format("AddVariable('T','{0}','{1}',{2},'{3}');return false;", one.DataType, 0, one.FunctionFlag.ToString().ToLower(), one.Prepend);
                            break;
                        case "C":
                            ddlValue.Visible = true;
                            btnAddCtrlValue.Visible = true;
                            btnAddCtrlValue.OnClientClick = string.Format("AddVariable('C','{0}','{1}',{2},'{3}');return false;", one.DataType, 0, one.FunctionFlag.ToString().ToLower(), one.Prepend);
                            ddlValue.DataSource = rulesDAL.GetEnumeratedOptions(one.InputAPI);
                            ddlValue.DataTextField = "Name";
                            ddlValue.DataValueField = "OptionID";
                            ddlValue.DataBind();
                            break;
                        case "U":
                            txtValue.Visible = true;
                            ddlValue.Visible = true;
                            btnAddCtrlValue.Visible = true;
                            btnAddCtrlValue.OnClientClick = string.Format("AddVariable('U','{0}','{1}',{2},'{3}');return false;", one.DataType, 0, one.FunctionFlag.ToString().ToLower(), one.Prepend);
                            ddlValue.DataSource = rulesDAL.GetEnumeratedOptions(one.InputAPI);
                            ddlValue.DataTextField = "Name";
                            ddlValue.DataValueField = "OptionID";
                            ddlValue.DataBind();
                            pnlValue2.Visible = true;
                            break;
                    }
                    break;

            }
        }

        protected void lstLevel1_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstLevel4.Items.Clear();
            lstLevel3.Items.Clear();
            lstLevel2.Items.Clear();
            ListSelectionChanged(lstLevel1, lstLevel2);
        }
        
        protected void lstLevel2_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstLevel4.Items.Clear();
            lstLevel3.Items.Clear();
            ListSelectionChanged(lstLevel2, lstLevel3);

        }

        protected void lstLevel3_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstLevel4.Items.Clear();
            ListSelectionChanged(lstLevel3, lstLevel4);

        }

        protected void lstLevel4_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListSelectionChanged(lstLevel4, null);

        }

        protected void btnPre_Click(object sender, ImageClickEventArgs e)
        {
            SaveCurrentRule();
            hidCurrent.Value = "Pre";
            DisplayRule();
        }

        protected void btnRule_Click(object sender, ImageClickEventArgs e)
        {
            SaveCurrentRule();
            hidCurrent.Value = "Rule";
            DisplayRule();

        }

        protected void btnPost_Click(object sender, ImageClickEventArgs e)
        {
            SaveCurrentRule();
            hidCurrent.Value = "Post";
            DisplayRule();
        }

        private bool ValidRule()
        {
            if (Utility.IsRequired(txtRuleName, "Rule Name", lblMessage)) return false;
            if (Utility.IsRequired(txtRuleDescription, "Description", lblMessage)) return false;
            if (Utility.IsValidDateTime(txtRuleFrom, "From Date", lblMessage)) return false;
            if (Utility.IsValidDateTime(txtRuleTo, "To Date", lblMessage)) return false;
            if (Convert.ToDateTime(txtRuleTo.Text) <= Convert.ToDateTime(txtRuleFrom.Text))
            {
                lblMessage.Text = "From Date cannot be less than To Date";
                return false;
            }
            return true;
        }

        protected void btnSave_Click(object sender, ImageClickEventArgs e)
        {
            if (ValidRule())
            {
                SaveCurrentRule();
                bool activeFlag = false;
                bool viewableFlag = false;
                bool editableFlag = false;

                switch ((RuleStatus)Enum.Parse(typeof(RuleStatus), ddlStatus.SelectedValue))
                {
                    case RuleStatus.Active:
                        activeFlag = true;
                        viewableFlag = true;
                        break;
                    case RuleStatus.PendingApproval:
                        viewableFlag = true;
                        break;
                    case RuleStatus.InDevelopment:
                        editableFlag = true;
                        viewableFlag = true;
                        break;
                    case RuleStatus.Inactive:
                        break;
                }

                if (hidRuleID.Value == "0")
                {
                    if (rulesDAL.InsertRule(txtRuleName.Text, txtRuleDescription.Text, hidPre.Value, hidRule.Value, hidPost.Value, viewableFlag, editableFlag, activeFlag, 
                            Convert.ToDateTime(txtRuleFrom.Text), Convert.ToDateTime(txtRuleTo.Text), chkCombinable.Checked, objSessionInfo.LoginName, chkBaseRule.Checked))
                    {
                        Response.Redirect("ManageRewardsRuleList.aspx");
                    }
                }
                else if (rulesDAL.UpdateRule(Convert.ToInt64(hidRuleID.Value), txtRuleName.Text, txtRuleDescription.Text, hidPre.Value, hidRule.Value, hidPost.Value, 
                            viewableFlag, editableFlag, activeFlag, Convert.ToDateTime(txtRuleFrom.Text), Convert.ToDateTime(txtRuleTo.Text), chkCombinable.Checked, 
                            objSessionInfo.LoginName, chkBaseRule.Checked))
                {
                    Response.Redirect("ManageRewardsRuleList.aspx");
                }
            }

        }

        protected void btnValidate_Click(object sender, ImageClickEventArgs e)
        {
            ValidationResult result=ValidateExpression.EvaluateBoolExpression(txtRule.Text, hidCurrent.Value == "Post");
            lblMessage.Text = result.ErrorMessage;
            if (result.ErrorMessage.Contains("Success"))
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
            }
        }

        protected void btnCancel_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("ManageRewardsRuleList.aspx");
        }
    }
}