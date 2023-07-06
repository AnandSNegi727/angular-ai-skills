using ATI.Loyalty.WebApp;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.UserControls;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.Models.BO.Group;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_ManageGroupRewardsTabs : BaseUserControl
    {
        #region " Variable, Properties and View State "           

        public string Group_Action
        {
            get
            {
                return (ViewState[GroupAction] != null) ? (string)ViewState[GroupAction] : null;
            }
            set
            {
                ViewState[GroupAction] = value;
            }
        }

        private const string GroupAction = "Group_Action";
        private const string BtnGroup = "btnGroup";
        private const string BtnContactPerson = "btnContactPerson";
        private const string BtnOptions = "btnOptions";
        private const string BtnPatrons = "btnPatrons";
        private const string BtnGroupBalanceRundown = "btnGroupBalanceRundown";
        private const string BtnGroupGamingStatistics = "btnGroupGamingStatistics";
        private const string BtnBacktoGroupManagement = "btnBacktoGroupManagement";
        private const string BtnGroupProfitability = "btnGroupProfitability";

        #endregion

        #region "GroupTabEnum "

        enum GroupTabEnum
        {
            Group = 1,
            ContactPerson = 2,
            Options = 3,
            Patrons = 4,
            BalanceRunDown = 5,
            GamingStatistics = 6,
            GroupProfitabilty = 7
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            HighlightTab();
            long groupRewardBenefitId = Session["GroupRewardBenefitId"] != null ? (long)Session["GroupRewardBenefitId"] : 0;
            if(groupRewardBenefitId <1)
            {
                btnGroupBalanceRundown.Visible = false;
            }
        }

        public void HighlightTab()
        {
            int? tabId = Request.QueryString["tab"] != null ? Convert.ToInt16(Request.QueryString["tab"].ToString()) : 1;
            btnGroup.CssClass = "nav-link";
            btnContactPerson.CssClass = "nav-link";
            btnOptions.CssClass = "nav-link";
            btnPatrons.CssClass = "nav-link";
            btnGroupBalanceRundown.CssClass = "nav-link";
            switch (tabId)
            {
                case 1:
                    btnGroup.AddCssClass("active");
                    break;

                case 2:
                    btnContactPerson.AddCssClass("active");
                    break;

                case 3:
                    btnOptions.AddCssClass("active");
                    break;

                case 4:
                    btnPatrons.AddCssClass("active");
                    break;

                case 5:
                    btnGroupBalanceRundown.AddCssClass("active");
                    break;

                case 6:
                    btnGroupGamingStatistics.AddCssClass("active");
                    break;

                case 7:
                    btnGroupProfitability.AddCssClass("active");
                    break;
            }
        }

        protected void btnGroup_Click(object sender, EventArgs e)
        {
            var selected = sender as LinkButton;
            if (this.Page.AppRelativeVirtualPath.Equals("~/ManageGroupDefinition.aspx", StringComparison.OrdinalIgnoreCase))
            {
                ManageGroupDefinition groupDefinitionPage = this.Page as ManageGroupDefinition;
                if(groupDefinitionPage != null && !groupDefinitionPage.IsGroupSaved())
                {
                    ShowGroupWarningModal();
                }
                else if (groupDefinitionPage != null && groupDefinitionPage.IsGroupDefinitionChanged())
                {
                    Group_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/ManageGroupOptions.aspx", StringComparison.OrdinalIgnoreCase))
            {
                ManageGroupOptions groupOptions = this.Page as ManageGroupOptions;
                if(groupOptions != null && !groupOptions.IsGroupSaved())
                {
                    ShowGroupWarningModal();
                }
                else if (groupOptions != null && groupOptions.IsGroupOptionsChanged())
                {
                    Group_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/ManageGroupPatrons.aspx", StringComparison.OrdinalIgnoreCase))
            {
                ManageGroupPatrons manageGroupPatrons = this.Page as ManageGroupPatrons;
                if (manageGroupPatrons != null && !manageGroupPatrons.IsGroupSaved())
                {
                    ShowGroupWarningModal();
                }
                if (manageGroupPatrons != null && manageGroupPatrons.IsPatronListChanged())
                {
                    Group_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/ManageContactPersons.aspx", StringComparison.OrdinalIgnoreCase))
            {
                var manageContacts = this.Page as ManageContactPersons;
                if(manageContacts != null && !manageContacts.IsGroupSaved())
                {
                    ShowGroupWarningModal();
                }
                else if (manageContacts != null)
                {
                    int groupId = 0;
                    var group = (Group)Session["GroupInfo"];
                    if (group != null)
                    {
                        groupId = group.GroupMasterID;
                    }
                    Group_Action = selected.ID;
                    manageContacts.BindExistingContactPersons(groupId);
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/GroupBalanceRundown.aspx", StringComparison.OrdinalIgnoreCase))
            {
                GroupBalanceRundown groupBalanceRundown = this.Page as GroupBalanceRundown;
                if(groupBalanceRundown != null && !groupBalanceRundown.IsGroupSaved())
                {
                    ShowGroupWarningModal();
                }
                else if (groupBalanceRundown != null)
                {
                    Group_Action = selected.ID;
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/GroupGamingStatistics.aspx", StringComparison.OrdinalIgnoreCase))
            {
                GroupGamingStatistics groupGamingStatistics = this.Page as GroupGamingStatistics;
                if (groupGamingStatistics != null && !groupGamingStatistics.IsGroupSaved())
                {
                    Group_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/GroupProfitability.aspx", StringComparison.OrdinalIgnoreCase))
            {
                GroupProfitability groupProfitability = this.Page as GroupProfitability;
                if (groupProfitability != null && !groupProfitability.IsGroupSaved())
                {
                    Group_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }

            else
            {
                DoLinkActivation(selected.ID);
            }
        }

        protected void btnBacktoGroupManagement_Click(object sender, EventArgs e)
        {
            var selected = sender as LinkButton;
            if (this.Page.AppRelativeVirtualPath.Equals("~/ManageGroupDefinition.aspx", StringComparison.OrdinalIgnoreCase))
            {
                ManageGroupDefinition groupDefinitionPage = this.Page as ManageGroupDefinition;
                if (groupDefinitionPage != null && groupDefinitionPage.IsGroupDefinitionChanged())
                {
                    Group_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    Response.Redirect($"GroupManagement.aspx", true);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/ManageGroupOptions.aspx", StringComparison.OrdinalIgnoreCase))
            {
                ManageGroupOptions groupOptions = this.Page as ManageGroupOptions;
                if (groupOptions != null && !groupOptions.IsGroupSaved())
                {
                    ShowGroupWarningModal();
                }
                else if (groupOptions != null && groupOptions.IsGroupOptionsChanged())
                {
                    Group_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    Response.Redirect($"GroupManagement.aspx", true);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/ManageGroupPatrons.aspx", StringComparison.OrdinalIgnoreCase))
            {
                ManageGroupPatrons manageGroupPatrons = this.Page as ManageGroupPatrons;
                if (manageGroupPatrons != null && !manageGroupPatrons.IsGroupSaved())
                {
                    ShowGroupWarningModal();
                }
                if (manageGroupPatrons != null && manageGroupPatrons.IsPatronListChanged())
                {
                    Group_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    Response.Redirect($"GroupManagement.aspx", true);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/ManageContactPersons.aspx", StringComparison.OrdinalIgnoreCase))
            {
                var manageContacts = this.Page as ManageContactPersons;
                if (manageContacts != null && !manageContacts.IsGroupSaved())
                {
                    ShowGroupWarningModal();
                }
                else if (manageContacts != null)
                {
                    int groupId = 0;
                    var group = (Group)Session["GroupInfo"];
                    if (group != null)
                    {
                        groupId = group.GroupMasterID;
                    }
                    Group_Action = selected.ID;
                    manageContacts.BindExistingContactPersons(groupId);
                    Response.Redirect($"GroupManagement.aspx", true);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/GroupBalanceRundown.aspx", StringComparison.OrdinalIgnoreCase))
            {
                GroupBalanceRundown groupBalanceRundown = this.Page as GroupBalanceRundown;
                if (groupBalanceRundown != null && !groupBalanceRundown.IsGroupSaved())
                {
                    ShowGroupWarningModal();
                }
                else if (groupBalanceRundown != null)
                {
                    Group_Action = selected.ID;
                    Response.Redirect($"GroupManagement.aspx", true);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/GroupGamingStatistics.aspx", StringComparison.OrdinalIgnoreCase))
            {
                GroupGamingStatistics groupGamingStatistics = this.Page as GroupGamingStatistics;
                if (groupGamingStatistics != null && !groupGamingStatistics.IsGroupSaved())
                {
                    Group_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    Response.Redirect($"GroupManagement.aspx", true);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/GroupProfitability.aspx", StringComparison.OrdinalIgnoreCase))
            {
                GroupProfitability groupProfitability = this.Page as GroupProfitability;
                if (groupProfitability != null && !groupProfitability.IsGroupSaved())
                {
                    Group_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    Response.Redirect($"GroupManagement.aspx", true);
                }
            }
            else
            {
                Response.Redirect($"GroupManagement.aspx", true);
            }
        }

        public void DoLinkActivation(string selectedLinkButtonId, bool isSaveRedirect = false)
        {
            btnGroup.CssClass = "nav-link";
            btnContactPerson.CssClass = "nav-link";
            btnOptions.CssClass = "nav-link";
            btnGroupGamingStatistics.CssClass = "nav-link";
            btnPatrons.CssClass = "nav-link";           
            switch (selectedLinkButtonId)
            {
                case BtnGroup:
                    btnGroup.AddCssClass("active");
                    Response.Redirect($"ManageGroupDefinition.aspx?tab={(int)GroupTabEnum.Group}", false);
                    break;

                case BtnContactPerson:
                    btnContactPerson.AddCssClass("active");
                    Response.Redirect($"ManageContactPersons.aspx?tab={(int)GroupTabEnum.ContactPerson}", false);
                    break;

                case BtnOptions:
                    btnOptions.AddCssClass("active");

                    Response.Redirect($"ManageGroupOptions.aspx?tab={(int)GroupTabEnum.Options}", false);
                    break;

                case BtnPatrons:
                    btnPatrons.AddCssClass("active");
                    Response.Redirect($"ManageGroupPatrons.aspx?tab={(int)GroupTabEnum.Patrons}", false);
                    break;

                case BtnGroupBalanceRundown:
                    btnGroupBalanceRundown.AddCssClass("active");
                    Response.Redirect($"GroupBalanceRundown.aspx?tab={(int)GroupTabEnum.BalanceRunDown}", false);
                    break;

                case BtnGroupGamingStatistics:
                    btnGroupGamingStatistics.AddCssClass("active");
                    Response.Redirect($"GroupGamingStatistics.aspx?tab={(int)GroupTabEnum.GamingStatistics}", false);
                    break;

                case BtnGroupProfitability:
                    btnGroupProfitability.AddCssClass("active");
                    Response.Redirect($"GroupProfitability.aspx?tab={(int)GroupTabEnum.GroupProfitabilty}", false);
                    break;

            }
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            switch (Group_Action)
            {
                case BtnGroup:
                    Response.Redirect($"ManageGroupDefinition.aspx?tab={(int)GroupTabEnum.Group}");
                    break;

                case BtnContactPerson:
                    Response.Redirect($"ManageContactPersons.aspx?tab={(int)GroupTabEnum.ContactPerson}");
                    break;

                case BtnOptions:
                    Response.Redirect($"ManageGroupOptions.aspx?tab={(int)GroupTabEnum.Options}");
                    break;

                case BtnPatrons:
                    Response.Redirect($"ManageGroupPatrons.aspx?tab={(int)GroupTabEnum.Patrons}");
                    break;

                case BtnGroupBalanceRundown:
                    Response.Redirect($"GroupBalanceRundown.aspx?tab={(int)GroupTabEnum.BalanceRunDown}");
                    break;

                case BtnGroupGamingStatistics:
                    Response.Redirect($"GroupGamingStatistics.aspx?tab={(int)GroupTabEnum.GamingStatistics}");
                    break;

                case BtnBacktoGroupManagement:
                    Response.Redirect($"GroupManagement.aspx", true);
                    break;

                case BtnGroupProfitability:
                    Response.Redirect($"GroupProfitability.aspx?tab={(int)GroupTabEnum.GroupProfitabilty}");
                    break;
            }
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }

        private void ShowWarningModal()
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
        }

        private void ShowGroupWarningModal()
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowGroupWarningModal();", true);
        }

        protected void btnDialogCancel_Click(object sender, EventArgs e)
        {
            int grpId = 0;
            var group = (Group)Session["GroupInfo"];
            if(group != null)
            {
                grpId = group.GroupMasterID;
            }
            if (btnContactPerson.CssClass == "nav-link active")
            {
                var manageContacts = this.Page as ManageContactPersons;
                if (manageContacts != null)
                {
                    manageContacts.BindExistingContactPersons(grpId);
                }
            }
        }
    }
}