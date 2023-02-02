using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data.Rules;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Doorman.Common;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using Infragistics.Web.UI.LayoutControls;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ManageRewardsRule : System.Web.UI.Page
    {
        #region Private constants
        /// <summary>
        /// The property
        /// </summary>
        private const string PROPERTY = "property";
        /// <summary>
        /// The invalid rule
        /// </summary>
        private const string INVALID_RULE = "Rule Invalid. No Property filter applied.";
        /// <summary>
        /// The invalid property
        /// </summary>
        private const string INVALID_PROPERTY = "You do not have the permissions to create a Reward Rule for one or more property.";
        private const string COPY_RULE_CONFIRMATIONMESSAGE = "Are you sure you want to copy rule \"{0}\"?";
        #endregion

        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo;

        /// <summary>
        /// Gets or sets the edit mode.
        /// </summary>
        /// <value>
        /// The edit mode.
        /// </value>
        public string EditMode
        {
            get { return (ViewState["EditMode"] == null ? string.Empty : ViewState["EditMode"].ToString()); }
            set { ViewState["EditMode"] = value; }
        }

        //enum RuleStatus { Active, PendingApproval, InDevelopment, Inactive }
        /// <summary>
        /// The rules dal
        /// </summary>
        private RulesDAL rulesDAL = new RulesDAL();

        /// <summary>
        /// Gets the assigned properties.
        /// </summary>
        /// <value>
        /// The assigned properties.
        /// </value>
        public string AssignedProperties { get { return Session["AssignedProperties"].ToString(); } }

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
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
                objGroupPermission.MANAGEACHIEVER = true;
                objSessionInfo = new SessionInfo();
                objSessionInfo.LoginName = "TEST";
            }
            if (!Page.IsPostBack)
            {
                if (Session["PlayerId"] != null)
                    Session["PlayerId"] = null;

                BindLevel(null, lstLevel1);
                if (Request.QueryString["ID"] == "")
                {
                    Response.Redirect("ManagerRewardsRuleList.aspx");
                    return;
                }
                else
                {
                    hidRuleID.Value = Request.QueryString["ID"];
                    if (Convert.ToString(Request.QueryString["Mode"]) == "Copy")
                    {
                        EditMode = "Copy";
                        hidParentRuleID.Value = hidRuleID.Value;
                        spanRewardsRuleCopy.Visible = false;
                    }
                    BindRule();
                }
            }
            if (!objGroupPermission.BUILDPROPRULES && !objGroupPermission.BUILDRULES)
            {
                btnSave.Enabled = false;
                spanRewardsRuleCopy.Visible = false;
            }
            else
            {
                btnSave.Enabled = !(Session["RuleReadOnly"] == null ? false : (bool)Session["RuleReadOnly"]);
                lblMessage.Text = "";
            }
            if (objGroupPermission.ALLOWBASERULEOPTION)
            {
                this.chkBaseRule.Enabled = true;
            }
            else
            {
                this.chkBaseRule.Enabled = false;
            }
        }

        /// <summary>
        /// Binds the rule.
        /// </summary>
        private void BindRule()
        {
            RuleDetail one;
            hidCurrent.Value = "Pre";
            if (hidRuleID.Value != "0" && !string.IsNullOrEmpty(hidRuleID.Value))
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
            if (EditMode == "Copy")
            {
                txtRuleName.Text = string.Format("{0} {1} {2}", one.RuleName, "Copy", (one.CopyCount + 1));
            }
            else
            {
                txtRuleName.Text = hidRuleName.Value = one.RuleName;
            }
            txtRuleDescription.Text = one.RuleDescription;

            if (one.ActivationDate != DateTime.MinValue)
            {
                txtRuleFrom.Text = one.ActivationDate.ToString("MM/dd/yyyy");
            }

            if (one.DeactivationDate != DateTime.MinValue)
            {
                txtRuleTo.Text = one.DeactivationDate.ToString("MM/dd/yyyy");
            }
            chkCombinable.Checked = one.CombinableFlag;
            hidPre.Value = one.PreAction;
            hidRule.Value = one.RuleFormula;
            hidPost.Value = one.PostAction;
            BindStatus(one);
            DisplayRule();
        }

        /// <summary>
        /// Binds the status.
        /// </summary>
        /// <param name="one">The one.</param>
        private void BindStatus(RuleDetail one)
        {
            List<ListItem> list = new List<ListItem>();
            RuleStatus status;
            if (EditMode == "Copy")
            {
                list.Add(new ListItem("In Development", RuleStatus.InDevelopment.ToString()));
                list.Add(new ListItem("Awaiting Approval", RuleStatus.PendingApproval.ToString()));

                if (objGroupPermission.INACTIVATERULES || objGroupPermission.INACTIVATEPROPRULES)
                {
                    var itemInactive = new ListItem("Inactive", RuleStatus.Inactive.ToString());
                    list.Add(itemInactive);

                    if (!objGroupPermission.INACTIVATERULES && objGroupPermission.INACTIVATEPROPRULES &&
                        !rulesDAL.ValidatePropertyRule(one.RuleString, AssignedProperties, true))
                        list.Remove(itemInactive);
                }

                ddlStatus.DataSource = list;
                ddlStatus.DataTextField = "Text";
                ddlStatus.DataValueField = "Value";
                ddlStatus.DataBind();

                ddlStatus.SelectedValue = "InDevelopment";
                return;
            }
            if (one.ActiveFlag && one.ViewableFlag)
                status = RuleStatus.Active;
            else if (one.ViewableFlag && one.EditableFlag)
                status = RuleStatus.InDevelopment;
            else if (one.ViewableFlag)
                status = RuleStatus.PendingApproval;
            else
                status = RuleStatus.Inactive;

            switch (status)
            {
                case RuleStatus.PendingApproval:

                    list.Add(new ListItem("Awaiting Approval", RuleStatus.PendingApproval.ToString()));
                    list.Add(new ListItem("In Development", RuleStatus.InDevelopment.ToString()));

                    if (objGroupPermission.APPROVERULE || objGroupPermission.APPROVEPROPRULE)
                    {
                        var itemActive = new ListItem("Active", RuleStatus.Active.ToString());
                        list.Add(itemActive);

                        if (!objGroupPermission.APPROVERULE && objGroupPermission.APPROVEPROPRULE &&
                            !rulesDAL.ValidatePropertyRule(one.RuleString, AssignedProperties, true))
                            list.Remove(itemActive);
                    }

                    if (objGroupPermission.INACTIVATERULES || objGroupPermission.INACTIVATEPROPRULES)
                    {
                        var itemInactive = new ListItem("Inactive", RuleStatus.Inactive.ToString());
                        list.Add(itemInactive);

                        if (!objGroupPermission.INACTIVATERULES && objGroupPermission.INACTIVATEPROPRULES &&
                            !rulesDAL.ValidatePropertyRule(one.RuleString, AssignedProperties, true))
                            list.Remove(itemInactive);
                    }
                    break;

                case RuleStatus.InDevelopment:
                    list.Add(new ListItem("In Development", RuleStatus.InDevelopment.ToString()));
                    list.Add(new ListItem("Awaiting Approval", RuleStatus.PendingApproval.ToString()));

                    if (objGroupPermission.INACTIVATERULES || objGroupPermission.INACTIVATEPROPRULES)
                    {
                        var itemInactive = new ListItem("Inactive", RuleStatus.Inactive.ToString());
                        list.Add(itemInactive);

                        if (!objGroupPermission.INACTIVATERULES && objGroupPermission.INACTIVATEPROPRULES &&
                            !rulesDAL.ValidatePropertyRule(one.RuleString, AssignedProperties, true))
                            list.Remove(itemInactive);
                    }
                    break;
                case RuleStatus.Inactive:
                    list.Add(new ListItem("Inactive", RuleStatus.Inactive.ToString()));
                    list.Add(new ListItem("In Development", RuleStatus.InDevelopment.ToString()));
                    list.Add(new ListItem("Awaiting Approval", RuleStatus.PendingApproval.ToString()));
                    break;
            }

            if (status == RuleStatus.Active)
                ddlStatus.Enabled = false;
            else
                ddlStatus.Enabled = true;

            ddlStatus.DataSource = list;
            ddlStatus.DataTextField = "Text";
            ddlStatus.DataValueField = "Value";
            ddlStatus.DataBind();
            ddlStatus.SelectedValue = status.ToString();
            //ddlStatus.SelectedIndex = 0;
        }

        /// <summary>
        /// Binds the level.
        /// </summary>
        /// <param name="variableID">The variable identifier.</param>
        /// <param name="lst">The LST.</param>
        private void BindLevel(long? variableID, ListBox lst)
        {
            List<Variable> list = rulesDAL.GetVariables(variableID);
            list = list.OrderBy(x => x.DisplayName).ToList();
            lst.DataSource = list;
            lst.DataTextField = "DisplayName";
            lst.DataValueField = "ID";
            lst.DataBind();
            ddlValue.Visible = false;
            txtValue.Visible = false;
            imgValue.Visible = false;
            btnAddCtrlValue.Visible = false;
        }

        /// <summary>
        /// Displays the rule.
        /// </summary>
        private void DisplayRule()
        {
            if (btnPre.CssClass.Contains("active"))
                btnPre.RemoveCssClass("active");
            if (btnRule.CssClass.Contains("active"))
                btnRule.RemoveCssClass("active");
            if (btnPost.CssClass.Contains("active"))
                btnPost.RemoveCssClass("active");

            switch (hidCurrent.Value)
            {
                case "Pre":
                    txtRule.Text = hidPre.Value;
                    btnPre.AddCssClass("active");
                    break;

                case "Rule":
                    txtRule.Text = hidRule.Value;
                    btnRule.AddCssClass("active");
                    break;

                case "Post":
                    txtRule.Text = hidPost.Value;
                    btnPost.AddCssClass("active");
                    break;
            }
        }

        /// <summary>
        /// Saves the current rule.
        /// </summary>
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

        /// <summary>
        /// Gets the control identifier.
        /// </summary>
        /// <param name="control">The control.</param>
        /// <returns></returns>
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
                case "T":
                case "V":
                    hidVariable.Value = one.VariableName;
                    lblVariable.Text = one.VariableName;
                    ddlValue.Visible = false;
                    txtValue.Visible = false;
                    imgValue.Visible = (one.DataType == "T");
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
                            var Properties = rulesDAL.GetEnumeratedOptions(one.InputAPI);
                            if (objGroupPermission.BUILDPROPRULES && !objGroupPermission.BUILDRULES)
                            {
                                string[] assignedlst = AssignedProperties.Split(',');
                                var PropertiesTot = rulesDAL.GetEnumeratedOptions(one.InputAPI);
                                for (int k = 0; k <= Properties.Count - 1; k++)
                                {
                                    for (int m = 0; m <= assignedlst.Length - 1; m++)
                                    {
                                        Properties.Remove(Properties.Find(x => x.OptionID == assignedlst[m]));
                                    }
                                }
                                PropertiesTot.RemoveAll(x => Properties.Any(y => y.OptionID == x.OptionID));
                                if (PropertiesTot.Count > 0)
                                {
                                    ddlValue.DataSource = PropertiesTot;
                                    ddlValue.DataTextField = "Name";
                                    ddlValue.DataValueField = "OptionID";
                                    ddlValue.DataBind();
                                }
                            }
                            else
                            {
                                ddlValue.DataSource = Properties;
                                ddlValue.DataTextField = "Name";
                                ddlValue.DataValueField = "OptionID";
                                ddlValue.DataBind();
                            }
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

                        case "N":
                            txtValue.Visible = false;
                            txtValue.Text = "";
                            btnAddCtrlValue.Visible = true;
                            btnAddCtrlValue.OnClientClick = string.Format("AddVariable('N','{0}','{1}',{2},'{3}');return false;", one.DataType, 0, one.FunctionFlag.ToString().ToLower(), one.Prepend);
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

        protected void btnPre_Click(object sender, EventArgs e)
        {
            SaveCurrentRule();
            hidCurrent.Value = "Pre";
            DisplayRule();
        }

        protected void btnRule_Click(object sender, EventArgs e)
        {
            SaveCurrentRule();
            hidCurrent.Value = "Rule";
            DisplayRule();
        }

        protected void btnPost_Click(object sender, EventArgs e)
        {
            SaveCurrentRule();
            hidCurrent.Value = "Post";
            DisplayRule();
        }

        private bool ValidRule()
        {
            lblMessage.ForeColor = System.Drawing.Color.Red;
            if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtRuleName, "Rule Name", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtRuleDescription, "Description", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDateTime(txtRuleFrom, "From Date", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDateTime(txtRuleTo, "To Date", lblMessage)) return false;

            DateTime endDate = Convert.ToDateTime(txtRuleTo.Text).AddDays(1).AddSeconds(-1);

            if (endDate <= Convert.ToDateTime(txtRuleFrom.Text))
            {
                lblMessage.Text = "From Date cannot be less than To Date";
                return false;
            }

            bool resultProp = ValidatePropertyWisePermisssion();

            return resultProp;
        }

        private bool ValidatePropertyWisePermisssion()
        {
            bool resultProp = true;
            if (objGroupPermission.BUILDRULES || objGroupPermission.BUILDPROPRULES)
            {
                if (!objGroupPermission.BUILDRULES && objGroupPermission.BUILDPROPRULES)
                {
                    if (!hidRule.Value.ToLower().Contains(PROPERTY))
                    {
                        lblMessage.Text = INVALID_RULE;
                        resultProp = false;
                    }
                    else if (!rulesDAL.ValidatePropertyRule(hidRule.Value, AssignedProperties, true))
                    {
                        lblMessage.Text = INVALID_PROPERTY;
                        resultProp = false;
                    }
                }
            }
            return resultProp;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveCurrentRule();

            if (ValidRule())
            {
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
                            Convert.ToDateTime(txtRuleFrom.Text), Convert.ToDateTime(txtRuleTo.Text), chkCombinable.Checked, objSessionInfo.LoginName, chkBaseRule.Checked, null))
                    {
                        Response.Redirect("ManageRewardsRuleList.aspx");
                    }
                }
                if (EditMode == "Copy")
                {
                    if (rulesDAL.InsertRule(txtRuleName.Text, txtRuleDescription.Text, hidPre.Value, hidRule.Value, hidPost.Value, viewableFlag, editableFlag, activeFlag,
                            Convert.ToDateTime(txtRuleFrom.Text), Convert.ToDateTime(txtRuleTo.Text), chkCombinable.Checked, objSessionInfo.LoginName, chkBaseRule.Checked,
                            Convert.ToInt64(hidParentRuleID.Value)))
                    {
                        Response.Redirect("ManageRewardsRuleList.aspx?Mode=Copy");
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

        protected void btnValidate_Click(object sender, EventArgs e)
        {
            SaveCurrentRule();

            if (ValidatePropertyWisePermisssion())
            {
                ValidationResult result = ValidateExpression.EvaluateBoolExpression(txtRule.Text, hidCurrent.Value == "Post");
                lblMessage.Text = result.ErrorMessage;
                if (result.ErrorMessage.Contains("Success"))
                {
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageRewardsRuleList.aspx");
        }

        /// <summary>
        /// Handles the Click event of the btnRewardsRuleEdit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRewardsRuleCopy_Click(object sender, EventArgs e)
        {
            lblConfirmText.Text = string.Format(COPY_RULE_CONFIRMATIONMESSAGE, hidRuleName.Value);
            Session["RuleReadOnly"] = false;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchRewardRulePopUp", "LaunchRewardRulePopUp('Manage Rewards Rules');", true);
        }

        /// <summary>
        /// Handles the OnClick event of the btnYes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnYes_OnClick(object sender, EventArgs e)
        {
            Session["RuleReadOnly"] = false;
            Response.Redirect(string.Format("ManageRewardsRule.aspx?ID={0}&Mode=Copy", hidRuleID.Value));
        }

        /// <summary>
        /// Handles the OnClick event of the btnNo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNo_OnClick(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divRewardRulePopup');", true);
            lblConfirmText.Text = string.Empty;
        }
    }
}