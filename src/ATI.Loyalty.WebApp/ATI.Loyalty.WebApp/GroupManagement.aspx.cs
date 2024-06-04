using Api.ResponseModel;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.UserControls;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupManagement : BasePage
    {
        private const string VIEWGROUPMANAGEMENT_PERMISSION = "VIEWGROUPMANAGEMENT";
        private const string GROUP_MANAGEMENT_TITLE_KEY = "GROUP_MANAGEMENT_TITLE";
        private const string GROUPPERMISSIONS = "GROUPPERMISSIONS";
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string CONTACTADMINONERROR = "ContactAdminOnError";
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        public List<GroupCopyModel> ConfiguredCopiedGroups
        {
            get => (Session["ConfiguredCopiedGroups"] != null) ? (List<GroupCopyModel>)Session["ConfiguredCopiedGroups"] : new List<GroupCopyModel>();
            set
            {
                Session["ConfiguredCopiedGroups"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization(VIEWGROUPMANAGEMENT_PERMISSION, Localize(GROUP_MANAGEMENT_TITLE_KEY), ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    if (Session[GROUPPERMISSIONS] != null)
                    {
                        objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                        objGroupPermission = (GroupPermissionInfo)Session[GROUPPERMISSIONS];
                    }
                    if (objGroupPermission.GROUPMANAGEMENT)
                    {
                        btnAddGroup.Visible = true;
                    }
                    if (!objGroupPermission.GROUPMANAGEMENT)
                    {
                        btnCopyGroups.Visible = false;
                    }
                    if (!IsPostBack)
                    {
                        lblErrorMessage.Text = String.Empty;
                        NumberOfCopytxt.Text = String.Empty;
                    }
                }
                else
                {
                    this.OnErrorWhileLoadingPage();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void OnErrorWhileLoadingPage()
        {
            pnlGroupMgmt.Visible = false;
            pnlGroupMgmt.Enabled = false;
        }

        protected void groupsTab_OnClick(object sender, EventArgs e)
        {
            if (uc_MasterOption.IsMasterConfigurationChanged())
            {
                ShowWarningModal();
            }
            else
            {
                LinkActivationsAndPanelManagement("BtnGroups");
            }
        }

        protected void masterOptionTab_OnClick(object sender, EventArgs e)
        {
            LinkActivationsAndPanelManagement("BtnMasterOptions");
        }


        protected void btnAddGroup_Click(object sender, EventArgs e)
        {
            Session["GroupMasterId"] = null;
            Session["GroupInfo"] = null;
            Response.Redirect("ManageGroupDefinition.aspx");
        }

        private void LinkActivationsAndPanelManagement(string selectedButton)
        {
            btnGroups.CssClass = "nav-link";
            btnMasterOptions.CssClass = "nav-link";
            btnAddGroup.Visible = false;
            pnlGroupSearch.Visible = false;
            pnlMasterOptions.Visible = false;
            switch (selectedButton)
            {
                case "BtnGroups":
                    Response.Redirect("GroupManagement.aspx");
                    break;

                case "BtnMasterOptions":
                    btnMasterOptions.AddCssClass("active");
                    pnlMasterOptions.Visible = true;
                    uc_MasterOption.InitialSetup();
                    break;
            }
        }
        /// <summary>
        /// Cancel the Group Management.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void CancelGroupManagement(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void Cancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "CopyGroupPopup", "HideGroupCopyModal('" + String.Empty + "');", true);
        }

        protected string FormatDate(object date)
        {
            if (date == null || string.IsNullOrEmpty(date.ToString()))
            {
                return String.Empty;
            }
            var newdate = Convert.ToDateTime(date).ToString("d", new CultureInfo(hidDateFormat.Value));
            return newdate;
        }

        protected void Add_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(NumberOfCopytxt.Text))
                {
                    int numberOfCopies = Convert.ToInt32(NumberOfCopytxt.Text);
                    int groupCopiesLimit = 50;
                    var copiesLimit = ApiHelper.RestApiAccess.GetConfigValueFromConfigCode("GroupCopiesLimit");
                    if (!string.IsNullOrEmpty(copiesLimit))
                    {
                        groupCopiesLimit = Convert.ToInt32(copiesLimit) > 0 ? Convert.ToInt32(copiesLimit) : groupCopiesLimit;
                    }
                    var copiedGroups = Session["CopiedGroups"] != null ? (List<GroupCopyModel>)Session["CopiedGroups"] : new List<GroupCopyModel>();
                    if (numberOfCopies == 0)
                    {
                        lblCopyNumberErrorMessage.Text = "Please enter valid value for number of copies";
                    }
                    else if (copiedGroups != null && copiedGroups.Count > 0 && copiedGroups.Count * numberOfCopies > groupCopiesLimit)
                    {
                        lblCopyNumberErrorMessage.Text = $"Maximum {groupCopiesLimit} copies can be created.";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "CopyGroupPopup", "HideGroupCopyModal('" + String.Empty + "');", true);
                        var dtConfigureBenefits = new DataTable();
                        dtConfigureBenefits.Columns.Add("CopyGroupID");
                        dtConfigureBenefits.Columns.Add("GroupMasterID");
                        dtConfigureBenefits.Columns.Add("GroupName");
                        dtConfigureBenefits.Columns.Add("StartDate");
                        dtConfigureBenefits.Columns.Add("EndDate");
                        foreach (var group in copiedGroups)
                        {
                            for (int i = 0; i < numberOfCopies; i++)
                            {
                                dtConfigureBenefits.Rows.Add(dtConfigureBenefits.Rows.Count, group.GroupMasterID, group.GroupName + "_" + i.ToString(), string.Empty, string.Empty);
                            }
                        }

                        rptConfigureBenefits.DataSource = dtConfigureBenefits;
                        rptConfigureBenefits.DataBind();
                        ConfiguredCopiedGroups = (from DataRow row in dtConfigureBenefits.Rows

                                                  select new GroupCopyModel
                                                  {
                                                      CopyGroupID = Convert.ToInt32(row["CopyGroupID"]),
                                                      GroupMasterID = Convert.ToInt32(row["GroupMasterID"]),
                                                      GroupName = row["GroupName"].ToString()
                                                  }).ToList();
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowCopyPopupEdit", "ShowCopyPopupEdit('" + "Group Copy Edit" + "');", true);
                        UpdatePanel1.Update();
                    }
                }
                else
                {
                    lblCopyNumberErrorMessage.Text = "Please enter valid value for number of copies";
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        protected void rptConfigureBenefits_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {

        }

        protected void btnCopyGroups_Click(object sender, EventArgs e)
        {
            lblErrorMessage.Text = string.Empty;
            lblCopyNumberErrorMessage.Text = String.Empty;
            lblMessageCopyRepeater.Text = string.Empty;
            NumberOfCopytxt.Text = String.Empty;
            upCopyGroupPopupPopUp.Update();
            // uc_GroupSearchView.BindCustomGrid(DBUtil.ListToDataTable<GroupModel>(uc_GroupSearchView.Groups));           
            if (Session["CopiedGroups"] != null && (List<GroupCopyModel>)Session["CopiedGroups"] != null && ((List<GroupCopyModel>)Session["CopiedGroups"]).Count > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowGroupCopyModal", "ShowGroupCopyModal('" + "Group Copy" + "');", true);
            }
            else
            {
                lblErrorMessage.Text = "Please select the group(s) to copy";
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private DateTime GetCurrentDefaultPropertyDateTime()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);
            var currentPropertyDateTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propID);
            return currentPropertyDateTime;
        }

        protected void lnkDeleteCopy_Command(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            if (e != null && e.CommandArgument != null)
            {
                if (ConfiguredCopiedGroups != null && ConfiguredCopiedGroups.Count > 0)
                {

                    foreach (RepeaterItem itm in rptConfigureBenefits.Items)
                    {
                        TextBox txtStartDate = (TextBox)itm.FindControl("txtStartDate");
                        TextBox txtEndDate = (TextBox)itm.FindControl("txtEndDate");
                        Label copyGroupId = (Label)itm.FindControl("lblCopyGroupId");
                        if (copyGroupId != null && !string.IsNullOrEmpty(copyGroupId.Text))
                        {
                            var configuredCopiedGroups = ConfiguredCopiedGroups.FirstOrDefault(x => x.CopyGroupID.ToString() == copyGroupId.Text);
                            if (configuredCopiedGroups != null)
                            {
                                if (!string.IsNullOrEmpty(txtStartDate.Text))
                                {
                                    configuredCopiedGroups.StartDate = Convert.ToDateTime(txtStartDate.Text);
                                }
                                if (!string.IsNullOrEmpty(txtEndDate.Text))
                                {
                                    configuredCopiedGroups.EndDate = Convert.ToDateTime(txtEndDate.Text);
                                }
                            }
                        }
                    }
                }
                int commandArgument = Convert.ToInt16(e.CommandArgument.ToString());
                if (ConfiguredCopiedGroups?.Any() == true)
                {
                    ConfiguredCopiedGroups = ConfiguredCopiedGroups.Where(x => x.CopyGroupID != commandArgument).ToList();
                }
                rptConfigureBenefits.DataSource = null;
                rptConfigureBenefits.DataSource = ConfiguredCopiedGroups;
                rptConfigureBenefits.DataBind();
                UpdatePanel1.Update();
            }
        }

        protected void btnCopyRepeaterGroups_Click(object sender, EventArgs e)
        {
            if (ConfiguredCopiedGroups != null && ConfiguredCopiedGroups.Count > 0)
            {
                bool isValidated = true;
                DateTime currentPropertyDateTime = GetCurrentDefaultPropertyDateTime();
                foreach (RepeaterItem itm in rptConfigureBenefits.Items)
                {
                    TextBox txtGroupName = (TextBox)itm.FindControl("txtCopiedGroupName");
                    TextBox txtStartDate = (TextBox)itm.FindControl("txtStartDate");
                    TextBox txtEndDate = (TextBox)itm.FindControl("txtEndDate");
                    Label copyGroupId = (Label)itm.FindControl("lblCopyGroupId");
                    if (copyGroupId != null && !string.IsNullOrEmpty(copyGroupId.Text))
                    {
                        txtGroupName.RemoveCssClass("border-danger");
                        txtStartDate.RemoveCssClass("border-danger");
                        txtEndDate.RemoveCssClass("border-danger");
                        var configuredCopiedGroups = ConfiguredCopiedGroups.FirstOrDefault(x => x.CopyGroupID.ToString() == copyGroupId.Text);
                        if (configuredCopiedGroups != null)
                        {
                            if (!string.IsNullOrEmpty(txtStartDate.Text))
                            {
                                configuredCopiedGroups.StartDate = Convert.ToDateTime(txtStartDate.Text);
                            }
                            if (!string.IsNullOrEmpty(txtEndDate.Text))
                            {
                                configuredCopiedGroups.EndDate = Convert.ToDateTime(txtEndDate.Text);
                            }
                            if (!string.IsNullOrEmpty(txtGroupName.Text))
                            {
                                configuredCopiedGroups.GroupName = txtGroupName.Text;
                                txtGroupName.ToolTip = txtGroupName.Text;
                            }
                            if (configuredCopiedGroups.StartDate.Date < currentPropertyDateTime.Date)
                            {
                                txtStartDate.AddCssClass("border-danger");
                                isValidated = false;
                            }
                            if (configuredCopiedGroups.EndDate.Date < currentPropertyDateTime.Date)
                            {
                                txtEndDate.AddCssClass("border-danger");
                                isValidated = false;
                            }
                            if (configuredCopiedGroups.EndDate.Date < configuredCopiedGroups.StartDate.Date)
                            {
                                txtEndDate.AddCssClass("border-danger");
                                isValidated = false;
                            }
                            if (ConfiguredCopiedGroups.Where(x => x.GroupName == configuredCopiedGroups.GroupName).ToList().Count > 1 || string.IsNullOrEmpty(configuredCopiedGroups.GroupName))
                            {
                                txtGroupName.AddCssClass("border-danger");
                                isValidated = false;
                            }
                            if (string.IsNullOrEmpty(txtGroupName.Text))
                            {
                                txtGroupName.AddCssClass("border-danger");
                                isValidated = false;
                            }
                        }
                    }
                }
                if (isValidated)
                {
                    GroupCopyEntity copyGroupEntity = new GroupCopyEntity();
                    copyGroupEntity.GroupsCopiedData = ConfiguredCopiedGroups;
                    copyGroupEntity.InterfaceID = (short)InterfacesEnum.OasisLoyaltyWeb;
                    copyGroupEntity.DefaultPropertyDateTime = new DateTimeOffset(GetCurrentDefaultPropertyDateTime());
                    try
                    {
                        ApiHelper.RestApiAccess.CopyGroups(copyGroupEntity);
                        lblErrorMessage.Text = "Groups copied successfully";
                        lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                        ConfiguredCopiedGroups = new List<GroupCopyModel>();
                        lblMessageCopyRepeater.Text = string.Empty;
                        uc_GroupSearchView.btnSearchResult_Click(null, null);
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowCopyPopupEdit", "HideModal('" + String.Empty + "');", true);
                    }
                    catch (Exception ex)
                    {
                        bool errorParsedSuccessfully = false;
                        ErrorModel errorModel = null;
                        try
                        {
                            errorParsedSuccessfully = WebAppPageHelper.TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                        }
                        catch (Exception parsingException)
                        {
                            ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, parsingException.ToString());
                        }
                        if (errorParsedSuccessfully && errorModel != null && !string.IsNullOrWhiteSpace(errorModel.ErrorCode)
                                                                          && errorModel.ErrorCode.Equals(((int)ErrorMessageEnum.GroupAlreadyExist).ToString()))
                        {
                            ParsingError(errorModel.Detail);
                        }
                        else
                        {
                            lblMessageCopyRepeater.Text = Globalize(CONTACTADMINONERROR);
                        }
                    }
                }
                else
                {
                    lblMessageCopyRepeater.Text = "Kindly rectify the highlighted fields.";
                    lblMessageCopyRepeater.Visible = true;
                    lblMessageCopyRepeater.ForeColor = System.Drawing.Color.Red;
                }

            }
            else
            {
                lblMessageCopyRepeater.Text = "No group copies could be found to configure.";
                lblMessageCopyRepeater.Visible = true;
                lblMessageCopyRepeater.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void ParsingError(string errorDetail)
        {
            lblMessageCopyRepeater.Text = errorDetail + " could not be copied since they are duplicate.";
            if (!string.IsNullOrEmpty(errorDetail))
            {
                string[] groupNames = errorDetail.Split(',');
                if (ConfiguredCopiedGroups != null && ConfiguredCopiedGroups.Any())
                {
                    List<GroupCopyModel> groupCopyModels = new List<GroupCopyModel>();
                    foreach (string groupName in groupNames)
                    {
                        var erroredgroups = ConfiguredCopiedGroups.Where(x => x.GroupName == groupName)?.FirstOrDefault();
                        if (erroredgroups != null)
                        {
                            groupCopyModels.Add(erroredgroups);
                        }
                    }
                    if (groupCopyModels != null && groupCopyModels?.Any() == true)
                    {
                        rptConfigureBenefits.DataSource = null;
                        rptConfigureBenefits.DataSource = groupCopyModels;
                        rptConfigureBenefits.DataBind();
                        ConfiguredCopiedGroups = groupCopyModels;
                        foreach (RepeaterItem itm in rptConfigureBenefits.Items)
                        {
                            TextBox txtGroupName = (TextBox)itm.FindControl("txtCopiedGroupName");
                            txtGroupName.AddCssClass("border-danger");
                        }
                    }
                }
            }
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            Response.Redirect($"GroupManagement.aspx", true);
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }

        protected void btnDialogCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }

        private void ShowWarningModal()
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
        }

        protected void btnCancelCopyGroup_Click(object sender, EventArgs e)
        {
            lblMessageCopyRepeater.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "CopyEditPopup", "HideModal('" + String.Empty + "');", true);
        }
    }
}