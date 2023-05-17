using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupManagement : BasePage
    {
        private const string VIEWGROUPMANAGEMENT_PERMISSION = "VIEWGROUPMANAGEMENT";
        private const string GROUP_MANAGEMENT_TITLE_KEY = "GROUP_MANAGEMENT_TITLE";
        private const string GROUPPERMISSIONS = "GROUPPERMISSIONS";
        private const string USER_SESSION_DATA = "UserSessionData";
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        public List<GroupCopyModel> ConfiguredCopiedGroups
        {
            get => (ViewState["ConfiguredCopiedGroups"] != null) ? (List<GroupCopyModel>)ViewState["ConfiguredCopiedGroups"] : new List<GroupCopyModel>();
            set
            {
                ViewState["ConfiguredCopiedGroups"] = value;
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
                    if (!IsPostBack)
                    {
                        lblErrorMessage.Text = String.Empty;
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
            LinkActivationsAndPanelManagement("BtnGroups");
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
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "CopyGroupPopup", "HideModal('" + String.Empty + "');", true);
        }

        protected void Add_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(NumberOfCopytxt.Text))
                {
                    int numberOfCopies = Convert.ToInt32(NumberOfCopytxt.Text);
                    var copiedGroups = (List<GroupCopyModel>)Session["CopiedGroups"];
                    if (numberOfCopies == 0)
                    {
                        lblCopyNumberErrorMessage.Text = "Please enter valid value for number of copies";
                    }
                    else if (copiedGroups != null && copiedGroups.Count > 0 && copiedGroups.Count * numberOfCopies > 50)
                    {
                        lblCopyNumberErrorMessage.Text = "Maximum 50 copies can be made.";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "CopyGroupPopup", "HideGroupCopyModal('" + String.Empty + "');", true);
                        var dtConfigureBenefits = new DataTable();
                        dtConfigureBenefits.Columns.Add("CopyGroupID");
                        dtConfigureBenefits.Columns.Add("GroupMasterID");
                        dtConfigureBenefits.Columns.Add("GroupName");
                        foreach (var group in copiedGroups)
                        {
                            for (int i = 0; i < numberOfCopies; i++)
                            {
                                dtConfigureBenefits.Rows.Add(dtConfigureBenefits.Rows.Count, group.GroupMasterID, group.GroupName + "_" + i.ToString());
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
            NumberOfCopytxt.Text = String.Empty;
            if (Session["CopiedGroups"] != null && (List<GroupCopyModel>)Session["CopiedGroups"] != null && ((List<GroupCopyModel>)Session["CopiedGroups"]).Count > 0)
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowGroupCopyModal", "ShowGroupCopyModal('" + "Group Copy" + "');", true);
            }
            else
            {
                lblErrorMessage.Text = "Kindly select the group(s) to copy";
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
                int commandArgument = Convert.ToInt16(e.CommandArgument.ToString());
                if (ConfiguredCopiedGroups?.Any() == true)
                {
                    ConfiguredCopiedGroups.RemoveAt(commandArgument);
                }
                rptConfigureBenefits.DataSource = null;
                rptConfigureBenefits.DataSource = ConfiguredCopiedGroups;
                rptConfigureBenefits.DataBind();
            }
        }

        protected void btnCopyRepeaterGroups_Click(object sender, EventArgs e)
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
                GroupCopyEntity copyGroupEntity = new GroupCopyEntity();
                copyGroupEntity.GroupsCopiedData = ConfiguredCopiedGroups;
                copyGroupEntity.InterfaceID = (short)InterfacesEnum.OasisLoyaltyWeb;
                copyGroupEntity.DefaultPropertyDateTime = new DateTimeOffset(GetCurrentDefaultPropertyDateTime());
                try
                {
                    // ApiHelper.RestApiAccess.CopyGroups(copyGroupEntity); //todo
                    lblErrorMessage.Text = "Groups copied successfully";
                    lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteError(ex);
                    lblErrorMessage.Text = "Error in copying the groups. Kindly check logs for more details.";
                    lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }
}