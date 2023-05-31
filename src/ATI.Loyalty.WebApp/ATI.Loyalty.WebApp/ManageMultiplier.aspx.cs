using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Doorman.DAL;
using ATI.Loyalty.Models.BO.Filter.Group;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.UserControls;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dal = BUSINESS.DAL;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageMultiplier : BasePage
    {
        #region Variables, Properties & Objects     

        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo _objGroupPermission;
        /// <summary>
        /// The object manager
        /// </summary>
        private readonly GroupManager _objManager = new GroupManager();
        /// <summary>
        /// The object  multiplier manager
        /// </summary>
        /// 

        private readonly PointMultiplierManager _objMultiplierManager = new PointMultiplierManager();

        /// <summary>
        /// The object asset group manager
        /// </summary>
        private readonly AssetGroupManager _objAssetGroupManager = new AssetGroupManager();

        private List<BucketEarningMultiplier> MultiplierCollection
        {
            get => (ViewState["MultiplierCollection"] != null) ? (List<BucketEarningMultiplier>)ViewState["MultiplierCollection"] : new List<BucketEarningMultiplier>();
            set => ViewState["MultiplierCollection"] = value;
        }

        private BucketEarningMultiplier SelectedMultiplier
        {
            get => (ViewState["SelectedMultiplier"] != null) ? (BucketEarningMultiplier)ViewState["SelectedMultiplier"] : new BucketEarningMultiplier();
            set => ViewState["SelectedMultiplier"] = value;
        }

        private DataSet StatusCollection
        {
            get => (ViewState["StatusCollection"] != null) ? (DataSet)ViewState["StatusCollection"] : new DataSet();
            set => ViewState["StatusCollection"] = value;
        }

        private List<BucketViewInfo> BucketViewCollection
        {
            get => (ViewState["BucketViewCollection"] != null) ? (List<BucketViewInfo>)ViewState["BucketViewCollection"] : new List<BucketViewInfo>();
            set => ViewState["BucketViewCollection"] = value;
        }

        private List<BucketInfo> BucketCollection
        {
            get => (ViewState["BucketCollection"] != null) ? (List<BucketInfo>)ViewState["BucketCollection"] : new List<BucketInfo>();
            set => ViewState["BucketCollection"] = value;
        }

        private string MultiplierAction
        {
            get => (ViewState["MultiplierAction"] != null) ? (string)ViewState["MultiplierAction"] : null;
            set => ViewState["MultiplierAction"] = value;
        }

        private BucketEarningMultiplierSchedule SelectedSchedule
        {
            get => (ViewState["SelectedSchedule"] != null) ? (BucketEarningMultiplierSchedule)ViewState["SelectedSchedule"] : new BucketEarningMultiplierSchedule();
            set => ViewState["SelectedSchedule"] = value;
        }
        private List<GroupModel> _selectedGroupModels
        {
            get => (ViewState["SelectedGroupModels"] != null) ? (List<GroupModel>)ViewState["SelectedGroupModels"] : null;
            set => ViewState["SelectedGroupModels"] = value;
        }
        #endregion Variables, Properties & Objects

        #region Page Load        
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            #region Permissions
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");

            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (!_objGroupPermission.VIEWPOINTMULTIPLIER)
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), "ManageMultiplier", "PumaMessage('" + Localize("MultiplierFuncUserPermission") + "', 'Manage  Multiplier');", true);
                return;
            }

            #endregion
            lblMultiplierErrorMsg.Text = "";
            if (!IsPostBack)
            {
                if (Session["PlayerId"] != null)
                    Session["PlayerId"] = null;

                DisplayTab();
                BindTiers();
                BindFilters();
                BindBaseBucketViews();
                BindMultipliers();
                ResetMultiplier();
                ResetSchedule();
                hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];

            }
            txtFilter.Text = string.Empty;
            if (pnlScheduleTab.Visible)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetReadOnlyDays", "SetReadOnlyDays();", true);
                EnableDisableDays();
            }
            if (pnlMultiplierTab.Visible && lstMultipliers.SelectedIndex != 0)
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ReloadGroups", $"SyncGroupModelDDL('{hdnSelectedGroups.Value}');", true);
        }


        /// <summary>
        /// Enables the disable tiers inner controls.
        /// </summary>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        private void EnableDisableTiersInnerControls(bool isEnabled, bool isClear = true)
        {
            foreach (RepeaterItem item in rptTiers.Items)
            {
                CheckBox chkTierEnabled = (CheckBox)item.FindControl("chkTierEnabled");
                TextBox txtTierEarnLimit = (TextBox)item.FindControl("txtTierEarnLimit");
                chkTierEnabled.Enabled = isEnabled;
                txtTierEarnLimit.Enabled = isEnabled;
                if (isClear)
                {
                    chkTierEnabled.Checked = false;
                    txtTierEarnLimit.Text = string.Empty;
                }
            }
        }

        /// <summary>
        /// Resets schedule controls
        /// </summary>
        private void ResetSchedule()
        {
            btnSaveSchedule.Visible = true;
            lblScheduleErrorMessage.Text = string.Empty;
            ClearValidations(new List<TextBox> { txtStartDate, txtStartTime, txtEndDate, txtEndTime, txtStartTime1, txtEndTime1, txtStartTime2, txtEndTime2,
                txtStartTime3, txtEndTime3, txtStartTime4, txtEndTime4, txtStartTime5, txtEndTime5, txtStartTime6, txtEndTime6, txtStartTime7, txtEndTime7});
            pnlSchedule.Enabled = true;
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtStartTime.Text = string.Empty;
            txtEndTime.Text = string.Empty;
            ChkRepeating.Checked = false;
            chk1.Checked = false;
            chk2.Checked = false;
            chk3.Checked = false;
            chk4.Checked = false;
            chk5.Checked = false;
            chk6.Checked = false;
            chk7.Checked = false;
            chkMondayAllDay.Checked = false;
            chkTuesdayAllDay.Checked = false;
            chkWednesdayAllDay.Checked = false;
            chkThursdayAllDay.Checked = false;
            chkFridayAllDay.Checked = false;
            chkSaturdayAllDay.Checked = false;
            chkSundayAllDay.Checked = false;
            txtStartTime1.Text = string.Empty;
            txtEndTime1.Text = string.Empty;
            txtStartTime2.Text = string.Empty;
            txtEndTime2.Text = string.Empty;
            txtStartTime3.Text = string.Empty;
            txtEndTime3.Text = string.Empty;
            txtStartTime4.Text = string.Empty;
            txtEndTime4.Text = string.Empty;
            txtStartTime5.Text = string.Empty;
            txtEndTime5.Text = string.Empty;
            txtStartTime6.Text = string.Empty;
            txtEndTime6.Text = string.Empty;
            txtStartTime7.Text = string.Empty;
            txtEndTime7.Text = string.Empty;

            txtStartTime1.Enabled = false;
            txtEndTime1.Enabled = false;
            txtStartTime2.Enabled = false;
            txtEndTime2.Enabled = false;
            txtStartTime3.Enabled = false;
            txtEndTime3.Enabled = false;
            txtStartTime4.Enabled = false;
            txtEndTime4.Enabled = false;
            txtStartTime5.Enabled = false;
            txtEndTime5.Enabled = false;
            txtStartTime6.Enabled = false;
            txtEndTime6.Enabled = false;
            txtStartTime7.Enabled = false;
            txtEndTime7.Enabled = false;



            SelectedSchedule = GetScheduleModel();
        }

        private void EnableDisableDays()
        {
            chk1.Enabled = chkMondayAllDay.Enabled = ChkRepeating.Checked;
            chk2.Enabled = chkTuesdayAllDay.Enabled = ChkRepeating.Checked;
            chk3.Enabled = chkWednesdayAllDay.Enabled = ChkRepeating.Checked;
            chk4.Enabled = chkThursdayAllDay.Enabled = ChkRepeating.Checked;
            chk5.Enabled = chkFridayAllDay.Enabled = ChkRepeating.Checked;
            chk6.Enabled = chkSaturdayAllDay.Enabled = ChkRepeating.Checked;
            chk7.Enabled = chkSundayAllDay.Enabled = ChkRepeating.Checked;
        }
        /// <summary>
        /// Displays the tab.
        /// </summary>
        private void DisplayTab()
        {
            btnMultiplier.AddCssClass("bg-color");

            //Hide the button If user do not have permission 
            btnMultiplier.Visible = _objGroupPermission.VIEWPOINTMULTIPLIER;
            lnkManageAssets.Visible = _objGroupPermission.VIEWMANAGEASSETGROUP;
            lnkManageGroup.Visible = _objGroupPermission.GROUPSVIEW;
            btnReprocessMultiplier.Visible = _objGroupPermission.REPROCESSPOINTMULTIPLIER;
            btnPeriodicAward.Visible = _objGroupPermission.VIEWPERIODICAWARD;
        }

        /// <summary>
        /// Handles the Click event of the btnPeriodicAward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPeriodicAward_Click(object sender, EventArgs e)
        {
            MultiplierAction = Localize("MultiplierActionPeriodicAward");
            if ((pnlMultiplierTab.Visible && !IsMultiplierPristine()) || (pnlScheduleTab.Visible && !IsSchedulePristine()))
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                Response.Redirect("ManagePeriodicAwards.aspx");
            }
        }

        /// <summary>
        /// Handles the Click event of the btnMultiplier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnMultiplier_Click(object sender, EventArgs e)
        {
            MultiplierAction = Localize("MultiplierActionMultiplier");
            if ((pnlMultiplierTab.Visible && !IsMultiplierPristine()) || (pnlScheduleTab.Visible && !IsSchedulePristine()))
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                Response.Redirect("ManageMultiplier.aspx");
            }
        }

        /// <summary>
        /// Handles the Click event of the btnReprocessMultiplier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnReprocessMultiplier_Click(object sender, EventArgs e)
        {
            MultiplierAction = Localize("MultiplierActionReprocessMultiplier");
            if ((pnlMultiplierTab.Visible && !IsMultiplierPristine()) || (pnlScheduleTab.Visible && !IsSchedulePristine()))
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                Response.Redirect("ReprocessPointMultiplier.aspx");
            }
        }

        /// <summary>
        /// Handles the Click event of the lnkManageAssets control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkManageAssets_Click(object sender, EventArgs e)
        {
            MultiplierAction = Localize("MultiplierActionAssets");
            if ((pnlMultiplierTab.Visible && !IsMultiplierPristine()) || (pnlScheduleTab.Visible && !IsSchedulePristine()))
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                Response.Redirect("ManageAssetGroups.aspx");
            }
        }
        #endregion

        /// <summary>
        /// Disables the control.
        /// </summary>
        /// <param name="bFlag">if set to <c>true</c> [b flag].</param>
        public void DisableControl(bool bFlag)
        {
            txtName.Enabled = bFlag;
            txtMultiplier.Enabled = bFlag;
            txtMaxEarning.Enabled = bFlag;
            chkByTier.Enabled = bFlag;
            chkByGame.Enabled = bFlag;
            chkByUserGroup.Enabled = bFlag;
            ddlEarningTimeframe.Enabled = bFlag;
            chkByAssetGroup.Enabled = bFlag;
            chkAge.Enabled = bFlag;
            chkGender.Enabled = bFlag;
            ddlBaseBucket.Enabled = bFlag;
            ddlTargetBucket.Enabled = bFlag;
            btnAddRemoveGroup.Enabled = bFlag;
            if (!bFlag)
            {
                EnableDisableTiersInnerControls(false, false);
                EnableDisableAssetsControl(false);
                EnableDisableAgeFilterControl(false);
                ddlGender.Enabled = false;
                txtByGame.Enabled = false;
            }
        }

        #region Custom Methods        

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            MultiplierAction = Localize("MultiplierActionCancel");
            if (!IsMultiplierPristine())
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                if (lstMultipliers != null && !string.IsNullOrEmpty(lstMultipliers.SelectedValue))
                {
                    DisplayMultiplier(Convert.ToInt64(lstMultipliers.SelectedValue));
                }
                else
                {
                    ResetMultiplier();
                }
            }
        }

        /// <summary>
        /// Handles the OnCheckedChanged event of the chkByTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkByTier_OnCheckedChanged(object sender, EventArgs e)
        {
            EnableDisableTiersInnerControls(chkByTier.Checked);
        }

        /// <summary>
        /// Handles the OnCheckedChanged event of the chkByAssetGroup control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkByAssetGroup_OnCheckedChanged(object sender, EventArgs e)
        {
            ddlByAssetGroup.ClearSelection();
            EnableDisableAssetsControl(chkByAssetGroup.Checked);
        }

        /// <summary>
        /// Enables the diable assets control.
        /// </summary>
        /// <param name="bFlag">if set to <c>true</c> [b flag].</param>
        public void EnableDisableAssetsControl(bool bFlag)
        {
            ddlByAssetGroup.Enabled = bFlag;
            rblAssetInclude.Enabled = bFlag;
        }

        #endregion
        private void BindMultipliers()
        {
            try
            {
                long statusID = Convert.ToInt64(ddlExtStatus.SelectedValue);
                List<BucketEarningMultiplier> bucketEarningMultipliers = new List<BucketEarningMultiplier>();
                if (statusID == -1)
                {
                    bucketEarningMultipliers = MultiplierCollection;
                }
                else
                {
                    bucketEarningMultipliers = MultiplierCollection.FindAll(x => x.StatusID == statusID);
                }

                lstMultipliers.DataSource = bucketEarningMultipliers?.OrderBy(x => x.Name);
                lstMultipliers.DataTextField = "Name";
                lstMultipliers.DataValueField = "ID";
                lstMultipliers.DataBind();

                //Tooltip for all items of listbox
                foreach (ListItem lst in lstMultipliers.Items)
                {
                    lst.Attributes.Add("title", lst.Text);
                }
            }
            catch (Exception ex)
            {
                lblMultiplierErrorMsg.ForeColor = Color.Red;
                lblMultiplierErrorMsg.Text = (string)GetLocalResourceObject("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void ClearValidations(List<TextBox> tb_list)
        {
            tb_list.ForEach(tb =>
            {
                tb.Attributes.CssStyle.Remove("border-color");
            });
        }

        private void ClearValidations(List<DropDownList> tb_list)
        {
            tb_list.ForEach(tb =>
            {
                tb.Attributes.CssStyle.Remove("border-color");
            });
        }

        private bool IsRequiredField(TextBox tb, Label lbl, string Msg)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                lbl.Text = Msg + Localize("RequiredErrMsg");
                lbl.ForeColor = Color.Red;
                tb.Attributes.CssStyle.Add("border-color", "red");
                return true;
            }
            tb.Attributes.CssStyle.Remove("border-color");
            return false;
        }

        private bool IsRequiredField(CheckBox chk, Label lbl, string Msg)
        {
            if (!chk.Checked)
            {
                lbl.Text = Msg;
                lbl.ForeColor = Color.Red;
                chk.Attributes.CssStyle.Add("border-color", "red");
                return true;
            }
            chk.Attributes.CssStyle.Remove("border-color");
            return false;
        }
        private bool IsRequiredField(DropDownList ddl, Label lbl, string Msg)
        {
            if (ddl.SelectedIndex < 0 || Convert.ToInt64(ddl.SelectedValue) <= 0)
            {
                lbl.Text = Msg + Localize("RequiredErrMsg");
                lbl.ForeColor = Color.Red;
                ddl.Attributes.CssStyle.Add("border-color", "red");
                return true;
            }
            ddl.Attributes.CssStyle.Remove("border-color");
            return false;
        }


        private bool IsRequiredField(List<GroupModel> _selectedGroupModels, Label lbl, string Msg)
        {
            if (SelectedMultiplier == null || _selectedGroupModels.Count <= 0)
            {
                lbl.Text = Msg + Localize("RequiredErrMsg");
                lbl.ForeColor = Color.Red;
                ddlGroups.Attributes.CssStyle.Add("border-color", "red");
                return true;
            }
            ddlGroups.Attributes.CssStyle.Remove("border-color");
            return false;
        }
        public bool IsValidMultiplier()
        {
            lblMultiplierErrorMsg.ForeColor = Color.Red;
            ClearValidations(new List<TextBox> { txtName, txtMultiplier, txtMaxEarning, txtByGame, txtAgeFilter, txtToAge, txtFromAge });
            ClearValidations(new List<DropDownList> { ddlMultiplierStatus, ddlEarningTimeframe, ddlBaseBucket, ddlTargetBucket, ddlByAssetGroup, ddlGender, ddlAgeFilter });

            if (IsRequiredField(txtName, lblMultiplierErrorMsg, Localize("ValidationNameErrMsg"))) return false;
            if (lstMultipliers.SelectedItem == null || (lstMultipliers.SelectedItem != null && lstMultipliers.SelectedItem.Text != txtName.Text))
            {
                if (MultiplierCollection.Exists(x => x.Name == txtName.Text))
                {
                    lblMultiplierErrorMsg.Text = (string)GetLocalResourceObject("DuplicateMultiplierMessage");
                    return false;
                }
            }
            if (IsRequiredField(ddlMultiplierStatus, lblMultiplierErrorMsg, Localize("ValidationStatusErrMsg"))) return false;
            if (IsRequiredField(txtMaxEarning, lblMultiplierErrorMsg, Localize("ValidationMaxBaseEarningErrMsg"))) return false;
            if (IsRequiredField(txtMultiplier, lblMultiplierErrorMsg, Localize("ValidationMultiplierErrMsg"))) return false;
            if (IsRequiredField(ddlEarningTimeframe, lblMultiplierErrorMsg, Localize("ValidationEarningTimeframeErrMsg"))) return false;
            if (IsRequiredField(ddlBaseBucket, lblMultiplierErrorMsg, Localize("ValidationBaseBucketErrMsg"))) return false;
            if (IsRequiredField(ddlTargetBucket, lblMultiplierErrorMsg, Localize("ValidationTargetBucketErrMsg"))) return false;

            if (chkByTier.Checked)
            {
                bool hasTier = false;
                foreach (RepeaterItem item in rptTiers.Items)
                {
                    CheckBox chkTierEnabled = (CheckBox)item.FindControl("chkTierEnabled");
                    TextBox txtTierEarnLimit = (TextBox)item.FindControl("txtTierEarnLimit");
                    Label lblTierName = (Label)item.FindControl("lblTierName");

                    if (chkTierEnabled.Checked || !string.IsNullOrEmpty(txtTierEarnLimit.Text))
                    {
                        if (IsRequiredField(txtTierEarnLimit, lblMultiplierErrorMsg, $"{lblTierName.Text}: Max Earning")) return false;
                        if (IsRequiredField(chkTierEnabled, lblMultiplierErrorMsg, $" Please select {lblTierName.Text} tier.")) return false;
                        //checks for Tier max Earning should not be greater than Max Base Earning
                        if (Convert.ToInt64(txtTierEarnLimit.Text) > Convert.ToInt64(txtMaxEarning.Text))
                        {
                            lblMultiplierErrorMsg.Text = lblTierName.Text + Localize("LabelTierMaxEarningErrMsg");
                            return false;
                        }
                        hasTier = true;
                    }
                }

                if (!hasTier)
                {
                    lblMultiplierErrorMsg.Text = Localize("LabelTierSelectErrMsg");
                    return false;
                }
            }

            if (chkByAssetGroup.Checked)
            {
                if (IsRequiredField(ddlByAssetGroup, lblMultiplierErrorMsg, Localize("ValidationAssetGroupErrMsg"))) return false;
            }

            if (chkByGame.Checked)
            {
                if (IsRequiredField(txtByGame, lblMultiplierErrorMsg, Localize("ValidationByGameErrMsg"))) return false;
                if (FormValidator.IsAlphaNumericCheckComma(txtByGame, lblMultiplierErrorMsg, Localize("ValidationByGameErrMsg"))) return false;
            }

            if (chkByUserGroup.Checked)
            {
                if (IsRequiredField(ddlUserGroup, lblMultiplierErrorMsg, Localize("ValidationUserGroupErrMsg"))) return false;
            }

            if (chkGender.Checked)
            {
                if (IsRequiredField(ddlGender, lblMultiplierErrorMsg, Localize("ValidationGenderErrMsg"))) return false;
            }

            if (chkAge.Checked)
            {
                if (rbFromAndToAge.Checked)
                {
                    if (IsRequiredField(txtFromAge, lblMultiplierErrorMsg, Localize("ValidationFromAgeErrMsg"))) return false;
                    if (IsRequiredField(txtToAge, lblMultiplierErrorMsg, Localize("ValidationToAgeErrMsg"))) return false;
                    if (Convert.ToInt16(txtFromAge.Text.Trim()) > Convert.ToInt16(txtToAge.Text.Trim()))
                    {
                        lblMultiplierErrorMsg.Text = Localize("LabelFromAgeErrMsg");
                        return false;
                    }
                }
                else if (rbAgeDropDown.Checked)
                {
                    int age;
                    if (IsRequiredField(ddlAgeFilter, lblMultiplierErrorMsg, Localize("ValidationAgeFilterErrMsg"))) return false;
                    if (IsRequiredField(txtAgeFilter, lblMultiplierErrorMsg, Localize("ValidtionAgeErrMsg"))) return false;
                    Int32.TryParse(txtAgeFilter.Text, out age);
                    if (age == 0)
                    {
                        lblMultiplierErrorMsg.Text = Localize("EmptyValidationErrorMsg");
                        return false;
                    }
                }
            }
            return true;
        }

        private bool IsMultiplierPristine()
        {
            bool isPristine = false;
            BucketEarningMultiplier multiplier1 = SelectedMultiplier;
            BucketEarningMultiplier multiplier2 = GetMultiplierModel();

            if (multiplier1 != null && multiplier2 != null)
            {
                isPristine = (multiplier1.Name == multiplier2.Name) &&
                    (multiplier1.StatusID == multiplier2.StatusID) &&
                    (multiplier1.Multiplier == multiplier2.Multiplier) &&
                    (multiplier1.MaxBaseEarning == multiplier2.MaxBaseEarning) &&
                    (multiplier1.TimeFrameID == multiplier2.TimeFrameID) &&
                    (multiplier1.BaseBucketViewID == multiplier2.BaseBucketViewID) &&
                    (multiplier1.TargetBucketViewID == multiplier2.TargetBucketViewID) &&
                    (multiplier1.IsTierFilterEnabled == multiplier2.IsTierFilterEnabled) &&
                    (multiplier1.IsAssetFilterEnabled == multiplier2.IsAssetFilterEnabled) &&
                    (multiplier1.IsGameFilterEnabled == multiplier2.IsGameFilterEnabled) &&
                    (multiplier1.IsUserGroupFilterEnabled == multiplier2.IsUserGroupFilterEnabled) &&
                    (multiplier1.IsAssetGroupIncluded == multiplier2.IsAssetGroupIncluded) &&
                    (multiplier1.GameFilterText == multiplier2.GameFilterText) &&
                    (multiplier1.GenderID == multiplier2.GenderID) &&
                    (multiplier1.UserGroupID == multiplier2.UserGroupID) &&
                    (multiplier1.AssetGroupID == multiplier2.AssetGroupID) &&
                    (multiplier1.AgeFilterTypeID == multiplier2.AgeFilterTypeID) &&
                    (multiplier1.FromAge == multiplier2.FromAge) &&
                    (multiplier1.ToAge == multiplier2.ToAge) &&
                    (multiplier1.bucketEarningMultiplierTiers?.Count() == multiplier2.bucketEarningMultiplierTiers?.Count());

                if (isPristine && (multiplier1.bucketEarningMultiplierTiers != null && multiplier2.bucketEarningMultiplierTiers != null))
                {
                    multiplier1.bucketEarningMultiplierTiers.ForEach(item =>
                    {
                        var tier = multiplier2.bucketEarningMultiplierTiers.Find(x => x.TierID == item.TierID);
                        isPristine = (tier != null);
                        if (isPristine)
                        {
                            isPristine = (item.Active == tier.Active) && (item.MaxTierEarning == tier.MaxTierEarning);
                        }
                    });
                }
            }

            return isPristine;
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValidMultiplier())
                {
                    if (IsMultiplierPristine())
                    {
                        lblMultiplierErrorMsg.ForeColor = Color.Red;
                        lblMultiplierErrorMsg.Text = (string)GetLocalResourceObject("NoChangeMessage");
                        return;
                    }
                    BucketEarningMultiplier bucketEarningMultiplier = GetMultiplierModel();

                    Dal.BucketEarningMultiplierDAL dal = new Dal.BucketEarningMultiplierDAL();
                    long multiplierID;
                    if (bucketEarningMultiplier != null)
                    {
                        if (lstMultipliers != null && !string.IsNullOrEmpty(lstMultipliers.SelectedValue))
                        {
                            bucketEarningMultiplier.ID = Convert.ToInt64(lstMultipliers.SelectedValue);
                        }
                        multiplierID = dal.AddOrUpdateMultiplier(bucketEarningMultiplier);
                        MultiplierCollection = dal.GetAllMultipliers();
                        ddlExtStatus.SelectedValue = "-1";
                        ddlExtStatus_SelectedIndexChanged(null, null);
                        lstMultipliers.SelectedValue = multiplierID.ToString();
                        DisplayMultiplier(multiplierID);
                        lblMultiplierErrorMsg.ForeColor = Color.Green;
                        lblMultiplierErrorMsg.Text = (string)GetLocalResourceObject("ExceptionSuccessMessage");

                        List<GroupMasterBenefits> masterBenefits = ApiHelper.RestApiAccess.GetMasterBenefits();
                        var benfitID = masterBenefits?.FirstOrDefault(x => x.BenefitName.Equals("Periodic Multiplier", StringComparison.InvariantCultureIgnoreCase))?.BenefitID;
                        if (benfitID != null)
                        {
                            DoormanListDAL doorman = new DoormanListDAL();

                            GroupOptionBenefitRequest groupOptionBenefitRequest = new GroupOptionBenefitRequest();
                            groupOptionBenefitRequest.BenefitDateTime = DateTime.Now;
                            groupOptionBenefitRequest.GroupBenefits = new List<GroupBenefit>() { new GroupBenefit()
                    {
                        BenefitID = benfitID.Value,
                        OtherBenefitTypeID = multiplierID
                    }};
                            var userId = Convert.ToInt32(Session["LoginUserId"]);
                            if (_selectedGroupModels != null)
                            {
                                List<GroupModel> selectedGroups = _selectedGroupModels.Where(x => x.Active).DistinctBy(x => x.GroupMasterID).ToList();
                                doorman.UpdateDoormanGroups(groupOptionBenefitRequest, selectedGroups, userId);
                            }
                        }
                    }
                    else
                    {
                        lblMultiplierErrorMsg.ForeColor = Color.Red;
                        lblMultiplierErrorMsg.Text = (string)GetLocalResourceObject("ErrorLogMsg");
                    }
                }
            }
            catch (Exception ex)
            {
                lblMultiplierErrorMsg.ForeColor = Color.Red;
                lblMultiplierErrorMsg.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSchedule control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSchedule_Click(object sender, EventArgs e)
        {
            if (pnlMultiplierTab.Visible && !IsMultiplierPristine())
            {
                MultiplierAction = Localize("MultiplierActionSchedule");
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else if (pnlScheduleTab.Visible && !IsSchedulePristine())
            {
                MultiplierAction = "Back";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                pnlScheduleTab.Visible = !pnlScheduleTab.Visible;
                pnlMultiplierTab.Visible = !pnlMultiplierTab.Visible;
                if (pnlScheduleTab.Visible)
                {
                    DisplaySchedule();
                }
                else
                {
                    DisplayMultiplier(Convert.ToInt64(lstMultipliers.SelectedValue));
                }
            }
        }

        protected void btnCancelSchedule_Click(object sender, EventArgs e)
        {
            MultiplierAction = "CancelSchedule";
            if (!IsSchedulePristine())
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                DisplaySchedule();
            }
        }


        private void BindAllowedStatus(bool isNew, BucketEarningMultiplier multiplier = null)
        {
            try
            {
                ddlMultiplierStatus.DataSource = StatusCollection;
                ddlMultiplierStatus.DataTextField = "Name";
                ddlMultiplierStatus.DataValueField = "PointMultiplierStatusID";
                ddlMultiplierStatus.DataBind();
                ddlMultiplierStatus.Items.Insert(0, new ListItem { Text = "-Select-", Value = "-1" });

                var item1 = ddlMultiplierStatus.Items.FindByText(Localize("MultiplierStatusActive"));
                var item2 = ddlMultiplierStatus.Items.FindByText(Localize("MultiplierStatusInactive"));
                var item3 = ddlMultiplierStatus.Items.FindByText(Localize("MultiplierStatusAwtApproval"));
                var item4 = ddlMultiplierStatus.Items.FindByText(Localize("MultiplierStatusInDevelopment"));

                bool isActiveStatusEnabled = _objGroupPermission.POINTMULTIPLIERACTIVE;
                bool isInactiveStatusEnabled = _objGroupPermission.POINTMULTIPLIERINACTIVE;
                bool isDevelopmentStatusEnabled = _objGroupPermission.POINTMULTIPLIERINDEVELOPMENT;
                bool isWaitingApprovalStatusEnabled = _objGroupPermission.POINTMULTIPLIERINAWAITINGAPPROVAL;

                if (isNew && multiplier == null) { isActiveStatusEnabled = false; }
                if (multiplier != null && multiplier.StatusID == 1) // Active
                {
                    isDevelopmentStatusEnabled = false;
                    isWaitingApprovalStatusEnabled = false;
                }
                else if (multiplier != null && multiplier.StatusID == 2) { } // Awaiting Approval // show all based on 1.4
                else if (multiplier != null && multiplier.StatusID == 3) { isActiveStatusEnabled = false; } // In development 
                else if (multiplier != null && multiplier.StatusID == 4) { isActiveStatusEnabled = false; } // Inactive

                if (!isActiveStatusEnabled) ddlMultiplierStatus.Items.Remove(item1);
                if (!isInactiveStatusEnabled) ddlMultiplierStatus.Items.Remove(item2);
                if (!isWaitingApprovalStatusEnabled) ddlMultiplierStatus.Items.Remove(item3);
                if (!isDevelopmentStatusEnabled) ddlMultiplierStatus.Items.Remove(item4);

            }
            catch (Exception ex)
            {
                lblMultiplierErrorMsg.ForeColor = Color.Red;
                lblMultiplierErrorMsg.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Binds the filters.
        /// </summary>
        /// <returns></returns>
        private void BindFilters()
        {
            try
            {
                //Multipliers
                Dal.BucketEarningMultiplierDAL dal = new Dal.BucketEarningMultiplierDAL();
                MultiplierCollection = dal.GetAllMultipliers();

                //User Group
                GroupDetail objGD = new GroupDetail();
                DataSet lstGroupDetails = new DataSet();
                lstGroupDetails = _objManager.GetGroupdetails(objGD);
                if (lstGroupDetails != null && lstGroupDetails.Tables.Count > 0 && lstGroupDetails.Tables[0] != null)
                {
                    ddlUserGroup.DataSource = lstGroupDetails;
                    ddlUserGroup.DataTextField = "NAME";
                    ddlUserGroup.DataValueField = "ID";
                    ddlUserGroup.DataBind();
                }

                //Asset Group
                List<AssetGroup> lstAssetGroups = new List<AssetGroup>();
                AssetGroup assetGroup = new AssetGroup();
                lstAssetGroups = _objAssetGroupManager.GetAssetGroup(assetGroup).Where(x => x.Active == true).ToList();
                if (lstAssetGroups != null && lstAssetGroups.Count > 0)
                {
                    ddlByAssetGroup.DataSource = lstAssetGroups;
                    ddlByAssetGroup.DataTextField = "Name";
                    ddlByAssetGroup.DataValueField = "AssetGroupID";
                    ddlByAssetGroup.DataBind();
                    ddlByAssetGroup.Items.Insert(0, new ListItem { Text = "-Select-", Value = "-1" });
                }

                //Timeframe
                DataSet dsEarningTimeframes = new DataSet();
                dsEarningTimeframes = _objMultiplierManager.GetEarningTimeframe();
                if (dsEarningTimeframes != null && dsEarningTimeframes.Tables.Count > 0 && dsEarningTimeframes.Tables[0].Rows.Count > 0)
                {
                    ddlEarningTimeframe.DataSource = dsEarningTimeframes;
                    ddlEarningTimeframe.DataTextField = "Name";
                    ddlEarningTimeframe.DataValueField = "ID";
                    ddlEarningTimeframe.DataBind();
                    ddlEarningTimeframe.Items.Insert(0, new ListItem { Text = "-Select-", Value = "-1" });
                }

                //Gender
                var lstGender = new List<Entity.TypeInfo>();
                lstGender = EnrollmentDAL.GetGenderType();
                if (lstGender != null && lstGender.Count > 0)
                {
                    ddlGender.DataSource = lstGender;
                    ddlGender.DataTextField = "TypeDesc";
                    ddlGender.DataValueField = "TypeID";
                    ddlGender.DataBind();
                    ddlGender.Items.Insert(0, new ListItem { Text = "-Select-", Value = "-1" });
                }

                //Age Filter
                List<AgeFilterType> lstAgeFilters = new List<AgeFilterType>();
                lstAgeFilters = _objMultiplierManager.GetAgeFilter();
                if (lstAgeFilters != null && lstAgeFilters.Count > 0)
                {
                    ddlAgeFilter.DataSource = lstAgeFilters;
                    ddlAgeFilter.DataTextField = "Description";
                    ddlAgeFilter.DataValueField = "AgeFilterTypeID";
                    ddlAgeFilter.DataBind();
                    ddlAgeFilter.Items.Insert(0, new ListItem { Text = "-Select-", Value = "-1" });
                }

                //Status
                DataSet dsStatus = new DataSet();
                dsStatus = _objMultiplierManager.GetPointMultiplierfilters();
                if (dsStatus != null && dsStatus.Tables.Count > 0 && dsStatus.Tables[0].Rows.Count > 0)
                {
                    ddlExtStatus.DataSource = dsStatus;
                    ddlExtStatus.DataTextField = "Name";
                    ddlExtStatus.DataValueField = "PointMultiplierStatusID";
                    ddlExtStatus.DataBind();
                    ddlExtStatus.Items.Insert(0, new ListItem { Text = "All", Value = "-1" });
                    ddlExtStatus.SelectedValue = "1";
                }
                StatusCollection = dsStatus;
            }
            catch (Exception ex)
            {
                lblMultiplierErrorMsg.ForeColor = Color.Red;
                lblMultiplierErrorMsg.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Binds the tiers.
        /// </summary>
        /// <param name="MultiplierId">The  multiplier identifier.</param>
        private void BindTiers()
        {
            List<MultiplierMappedTier> tierList = new List<MultiplierMappedTier>();
            try
            {
                TierConfigManager _tierConfigDAL = new TierConfigManager();
                DataSet dsTier = _tierConfigDAL.GetAllUC_X_Tiers();
                if (dsTier != null)
                {
                    foreach (DataRow row in dsTier.Tables[0].Rows)
                    {
                        if (Convert.ToBoolean(row["Active"]))
                        {
                            tierList.Add(new MultiplierMappedTier()
                            {
                                TierID = Convert.ToInt64(row["TierID"]),
                                TierName = row["TierName"].ToString(),
                                Active = false,
                            });
                        }
                    }
                }

                rptTiers.DataSource = tierList;
                rptTiers.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        /// <summary>
        /// Handles the Click event of the btnCopy control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCopy_Click(object sender, EventArgs e)
        {
            MultiplierAction = Localize("MultiplierActionCopy");
            if (!IsMultiplierPristine())
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                if (lstMultipliers.SelectedIndex >= 0)
                {
                    lstMultipliers.ClearSelection();
                    BucketEarningMultiplier multiplier = SelectedMultiplier;
                    ResetMultiplier();
                    SetMultiplier(multiplier);
                    txtName.Text = txtName.Text + Localize("TextBox_copyMsg");
                }
            }
        }

        protected void chkByUserGroup_CheckedChanged(object sender, EventArgs e)
        {
            ddlUserGroup.ClearSelection();
            ddlUserGroup.Enabled = ((CheckBox)sender).Checked;

            if (_selectedGroupModels != null && _selectedGroupModels.Count > 0)
                _selectedGroupModels.Clear();
            ddlGroups.Attributes.Add("Disabled", "true");
            btnAddRemoveGroup.Enabled = chkByUserGroup.Checked;
            uc_GroupSearchView.GroupMasterIds.Clear();

            UpdateGroupDDL();
        }

        private void SetMultiplier(BucketEarningMultiplier multiplier)
        {
            try
            {
                txtName.Text = multiplier.Name;
                BindAllowedStatus(false, multiplier);

                if (multiplier.StatusID > 0 && ddlMultiplierStatus.Items.FindByValue(multiplier.StatusID.ToString()) != null)
                {
                    ddlMultiplierStatus.SelectedValue = multiplier.StatusID.ToString();
                }
                txtMultiplier.Text = multiplier.Multiplier.ToString();
                if (multiplier.TimeFrameID > 0)
                {
                    ddlEarningTimeframe.SelectedValue = multiplier.TimeFrameID.ToString();
                }
                txtMaxEarning.Text = multiplier.MaxBaseEarning.ToString("F0");
                if (multiplier.BaseBucketViewID > 0)
                {
                    ddlBaseBucket.SelectedValue = multiplier.BaseBucketViewID.ToString();
                    BindTargetBucketViews(multiplier.BaseBucketViewID);
                }
                if (multiplier.TargetBucketViewID > 0)
                {
                    ddlTargetBucket.SelectedValue = multiplier.TargetBucketViewID.ToString();
                }

                //Tiers
                chkByTier.Checked = multiplier.IsTierFilterEnabled;
                EnableDisableTiersInnerControls(chkByTier.Checked);
                if (multiplier.IsTierFilterEnabled)
                {
                    foreach (RepeaterItem item in rptTiers.Items)
                    {
                        CheckBox chkTierEnabled = (CheckBox)item.FindControl("chkTierEnabled");
                        TextBox txtTierEarnLimit = (TextBox)item.FindControl("txtTierEarnLimit");
                        Label lblTierID = (Label)item.FindControl("lblTierID");

                        if (multiplier.bucketEarningMultiplierTiers.Exists(x => x.TierID == Convert.ToInt64(lblTierID.Text)))
                        {
                            chkTierEnabled.Checked = multiplier.bucketEarningMultiplierTiers.Find(x => x.TierID == Convert.ToInt64(lblTierID.Text)).Active;
                            if (chkTierEnabled.Checked)
                            {
                                txtTierEarnLimit.Text = multiplier.bucketEarningMultiplierTiers.Find(x => x.TierID == Convert.ToInt64(lblTierID.Text)).MaxTierEarning.ToString();
                            }
                        }
                        else
                        {
                            chkTierEnabled.Checked = false;
                        }
                    }
                }

                //Asset Group
                chkByAssetGroup.Checked = multiplier.IsAssetFilterEnabled;
                EnableDisableAssetsControl(chkByAssetGroup.Checked);
                if (multiplier.IsAssetFilterEnabled)
                {
                    ddlByAssetGroup.SelectedValue = multiplier.AssetGroupID.ToString();
                    rblAssetInclude.SelectedValue = multiplier.IsAssetGroupIncluded ?? true ? "true" : "false";
                }

                //Game
                chkByGame.Checked = multiplier.IsGameFilterEnabled;
                txtByGame.Enabled = chkByGame.Checked;
                if (multiplier.IsGameFilterEnabled)
                {
                    txtByGame.Text = multiplier.GameFilterText;
                }

                //User Group
                chkByUserGroup.Checked = multiplier.IsUserGroupFilterEnabled;  //ToDo check if we need  clear list there
                btnAddRemoveGroup.Enabled = multiplier.IsUserGroupFilterEnabled;
                ddlUserGroup.Enabled = multiplier.IsUserGroupFilterEnabled;
                if (multiplier.IsUserGroupFilterEnabled)
                {
                    hdnSelectedGroups.Value = multiplier.UserGroupID;
                }
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "SyncGroupModelDDL", $"SyncGroupModelDDL('{hdnSelectedGroups.Value}');", true);
                //Gender
                chkGender.Checked = multiplier.GenderID > 0;
                ddlGender.Enabled = chkGender.Checked;
                if (multiplier.GenderID > 0)
                {
                    ddlGender.SelectedValue = multiplier.GenderID.ToString();
                }

                //Age
                chkAge.Checked = (multiplier.FromAge > 0 && multiplier.ToAge > 0);
                EnableDisableAgeFilterControl(chkAge.Checked);
                if ((multiplier.FromAge > 0 && multiplier.ToAge > 0))
                {
                    rbAgeDropDown.Checked = (multiplier.AgeFilterTypeID > 0 && multiplier.AgeFilterTypeID < 4);
                    rbFromAndToAge.Checked = !rbAgeDropDown.Checked;
                    if (multiplier.AgeFilterTypeID > 0 && multiplier.AgeFilterTypeID < 4)
                    {
                        ddlAgeFilter.SelectedValue = multiplier.AgeFilterTypeID.ToString();
                        txtAgeFilter.Text = multiplier.FromAge.ToString();
                    }
                    else
                    {
                        txtFromAge.Text = multiplier.FromAge.ToString();
                        txtToAge.Text = multiplier.ToAge.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMultiplierErrorMsg.ForeColor = Color.Red;
                lblMultiplierErrorMsg.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        public void DisplayMultiplier(long multiplierID)
        {
            try
            {
                ResetMultiplier();
                BindAllowedStatus(false);
                BucketEarningMultiplier multiplier = MultiplierCollection.Find(x => x.ID == multiplierID);

                if (multiplier != null)
                {
                    SetMultiplier(multiplier);
                    SelectedMultiplier = GetMultiplierModel();
                    SelectedMultiplier.ID = multiplier.ID;

                    if (ddlMultiplierStatus?.SelectedItem?.Text == Localize("MultiplierStatusActive"))
                    {
                        DisableControl(false);
                    }

                    //Buttons
                    btnCopy.Visible = true;
                    btnSchedule.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                lblMultiplierErrorMsg.ForeColor = Color.Red;
                lblMultiplierErrorMsg.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstMultipliers control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstMultipliers_SelectedIndexChanged(object sender, EventArgs e)
        {
            MultiplierAction = Localize("MultiplierActionSelect");
            uc_GroupSearchView.SelectedGroups = null;
            uc_GroupSearchView.GroupMasterIds?.Clear();



            if ((pnlMultiplierTab.Visible && !IsMultiplierPristine()) || (pnlScheduleTab.Visible && !IsSchedulePristine()))
            {
            
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                pnlMultiplierTab.Visible = true;
                pnlScheduleTab.Visible = false;
                ListBox lstBox = sender as ListBox;

                if (lstBox != null && lstBox.SelectedIndex >= 0)
                {
                    long multiplierId = Convert.ToInt64(lstBox.SelectedValue);

                    UpdateSelectedGroup(multiplierId);
                    DisplayMultiplier(Convert.ToInt64(lstBox.SelectedValue));

                    Dal.BucketEarningMultiplierDAL dal = new Dal.BucketEarningMultiplierDAL();
                    UpdateGroupDDL();
                    uc_GroupSearchView.GroupMasterIds = _selectedGroupModels?.Select(x => x.GroupMasterID).ToList();

                }
            }
        }

        private void UpdateSelectedGroup(long multiplierId)
        {
            _selectedGroupModels = new List<GroupModel>();
            IEnumerable<GroupMasterBenefits> benefits = ApiHelper.RestApiAccess.GetMasterBenefits()?.FindAll(x => x.Active);

            GroupFilter groupFilter = new GroupFilter
            {
                OtherBenefitTypeId = multiplierId,
                BenefitId = benefits?.FirstOrDefault(x => x.BenefitName.Equals(FixedBenefits.PeriodicMultiplier.GetDisplayName(), StringComparison.OrdinalIgnoreCase)).BenefitID
            };

            var selectedGroups = ApiHelper.RestApiAccess.GetGroups(groupFilter);

            if (selectedGroups.Any())
            {
                foreach (var group in selectedGroups)
                {
                    _selectedGroupModels.Add(new GroupModel { GroupName = group.GroupName, GroupMasterID = group.GroupMasterID, Active = true });
                }
            }
        }

        /// <summary>
        /// Handles the OnCheckedChanged event of the chkGender control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void chkGender_OnCheckedChanged(object sender, EventArgs e)
        {
            ddlGender.ClearSelection();
            ddlGender.Enabled = ((CheckBox)sender).Checked;
        }

        /// <summary>
        /// Handles the OnCheckedChanged event of the chkAge control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkAge_OnCheckedChanged(object sender, EventArgs e)
        {
            txtFromAge.Text = string.Empty;
            txtToAge.Text = string.Empty;
            txtAgeFilter.Text = string.Empty;
            ddlAgeFilter.ClearSelection();
            EnableDisableAgeFilterControl(chkAge.Checked);
        }

        /// <summary>
        /// Enables the diable age filter control.
        /// </summary>
        /// <param name="IsChecked">if set to <c>true</c> [is checked].</param>
        public void EnableDisableAgeFilterControl(bool IsChecked)
        {
            rbFromAndToAge.Enabled = IsChecked;
            rbAgeDropDown.Enabled = IsChecked;
            txtFromAge.Enabled = IsChecked;
            txtToAge.Enabled = IsChecked;
            ddlAgeFilter.Enabled = IsChecked;
            txtAgeFilter.Enabled = IsChecked;

            if (IsChecked && rbFromAndToAge.Checked)
            {
                txtFromAge.Enabled = true;
                txtToAge.Enabled = true;
                ddlAgeFilter.Enabled = false;
                txtAgeFilter.Enabled = false;
            }
            if (IsChecked && rbAgeDropDown.Checked)
            {
                ddlAgeFilter.Enabled = true;
                txtAgeFilter.Enabled = true;
                txtFromAge.Enabled = false;
                txtToAge.Enabled = false;
            }
        }

        /// <summary>
        /// Handles the OnCheckedChanged event of the rbFromAndToAge control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void rbFromAndToAge_OnCheckedChanged(object sender, EventArgs e)
        {
            if (rbFromAndToAge.Checked)
            {
                txtFromAge.Enabled = true;
                txtToAge.Enabled = true;

                ddlAgeFilter.SelectedIndex = -1;
                txtAgeFilter.Text = string.Empty;
                ddlAgeFilter.Enabled = false;
                txtAgeFilter.Enabled = false;
            }
        }

        /// <summary>
        /// Handles the OnCheckedChanged event of the rbAgeDropDown control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void rbAgeDropDown_OnCheckedChanged(object sender, EventArgs e)
        {
            if (rbAgeDropDown.Checked)
            {
                ddlAgeFilter.SelectedIndex = -1;
                ddlAgeFilter.Enabled = true;
                txtAgeFilter.Enabled = true;

                txtFromAge.Text = string.Empty;
                txtToAge.Text = string.Empty;
                txtFromAge.Enabled = false;
                txtToAge.Enabled = false;
            }
        }

        private void ResetMultiplier()
        {
            lblMultiplierErrorMsg.Text = string.Empty;
            ClearValidations(new List<TextBox> { txtName, txtMultiplier, txtMaxEarning, txtByGame, txtAgeFilter, txtToAge, txtFromAge });
            ClearValidations(new List<DropDownList> { ddlMultiplierStatus, ddlEarningTimeframe, ddlBaseBucket, ddlTargetBucket, ddlByAssetGroup, ddlGender, ddlAgeFilter });
            txtName.Text = string.Empty;
            txtMultiplier.Text = string.Empty;
            txtMaxEarning.Text = string.Empty;
            ddlMultiplierStatus.ClearSelection();
            ddlEarningTimeframe.ClearSelection();
            ddlBaseBucket.ClearSelection();
            ddlTargetBucket.ClearSelection();
            ddlTargetBucket.Items.Clear();
            //Filters
            chkByTier.Checked = false;
            chkByAssetGroup.Checked = false;
            chkByGame.Checked = false;
            chkByUserGroup.Checked = false;
            chkGender.Checked = false;
            chkAge.Checked = false;
            txtByGame.Text = string.Empty;
            txtByGame.Enabled = false;
            txtFromAge.Text = string.Empty;
            txtToAge.Text = string.Empty;
            txtAgeFilter.Text = string.Empty;
            ddlAgeFilter.ClearSelection();
            ddlUserGroup.ClearSelection();
            hdnSelectedGroups.Value = string.Empty;
            btnAddRemoveGroup.Enabled = false;
            ddlUserGroup.Enabled = false;
            ddlGender.ClearSelection();
            ddlGender.Enabled = false;
            ddlByAssetGroup.ClearSelection();
            btnCopy.Visible = false;
            btnSchedule.Enabled = false;
            EnableDisableTiersInnerControls(false);
            EnableDisableAssetsControl(false);
            EnableDisableAgeFilterControl(false);
            DisableControl(true);
            BindAllowedStatus(true);

            SelectedMultiplier = GetMultiplierModel();
            if (pnlMultiplierTab.Visible && lstMultipliers.SelectedIndex != 0)
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ClearGroups", $"SyncGroupModelDDL('{hdnSelectedGroups.Value}');", true);
        }

        private void BindBaseBucketViews()
        {
            try
            {
                //Base Bucket
                BucketCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                BucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews()
                    ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0))?.ToList();

                var defaultBucketViews = BucketViewCollection?.FindAll(x => x.IsDefaultBucketView);
                defaultBucketViews = defaultBucketViews != null ? BucketViewHelper.FilterOutPointInTimeBucketViews(defaultBucketViews) : defaultBucketViews;

                List<long> adGroupList = GetAdGroupList();

                defaultBucketViews = BucketViewCollection.CheckBucketViewPermission(defaultBucketViews, adGroupList);


                //exclude Freeplay bucket and inactive
                List<BucketViewInfo> bucketViewList = new List<BucketViewInfo>();
                defaultBucketViews.ForEach(x =>
                {
                    bool isActiveBucketView = false;
                    if (x.BucketInfo != null)
                    {
                        List<BucketViewBucketInfo> bucketInfos = x.BucketInfo.ToList();
                        bucketInfos.ForEach(item =>
                        {
                            isActiveBucketView = isActiveBucketView || (BucketCollection?.Find(k => k.ID == item.Id).IsActive ?? false);
                        });
                        var info = BucketCollection?.FirstOrDefault(y => y.ID == bucketInfos.FirstOrDefault().Id);
                        if (info != null && !info.IsFreeplay && isActiveBucketView)
                        {
                            bucketViewList.Add(x);
                        }
                    }
                });

                if (bucketViewList != null && bucketViewList.Count > 0)
                {
                    ddlBaseBucket.DataSource = bucketViewList.OrderBy(x => x.DisplayName);
                    ddlBaseBucket.DataTextField = "DisplayName";
                    ddlBaseBucket.DataValueField = "Id";
                    ddlBaseBucket.DataBind();
                    ddlBaseBucket.Items.Insert(0, new ListItem { Text = "-Select-", Value = "-1" });
                }
            }
            catch (Exception ex)
            {
                lblMultiplierErrorMsg.ForeColor = Color.Red;
                lblMultiplierErrorMsg.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindTargetBucketViews(int baseBucketViewID)
        {
            try
            {
                //Target Bucket
                List<BucketViewBucketInfo> bucketInfos = BucketViewCollection.Find(x => x.Id == baseBucketViewID).BucketInfo.ToList();

                List<int> bucketViewIds = new List<int>();
                bucketInfos.ForEach(item =>
                {
                    var info = BucketCollection?.Find(k => k.ID == item.Id);
                    if (info != null && info.IsActive)
                    {
                        info.BucketViewInfos.ForEach(bv =>
                        {
                            if (bv.IsConsolidatedBucketView)
                            {
                                var childBuckets = BucketViewCollection.Find(x => x.Id == bv.BucketViewId)?.BucketInfo.ToList();
                                childBuckets?.ForEach(childBucket =>
                                {
                                    int id = BucketCollection?.Find(k => k.ID == childBucket.Id).BucketViewInfos.Find(x => x.IsDefaultBucketView)?.BucketViewId ?? 0;
                                    if (id > 0)
                                        bucketViewIds.Add(id);
                                });
                            }
                            else
                            {
                                bucketViewIds.Add(bv.BucketViewId);
                            }
                        });
                    }
                });

                bucketViewIds = bucketViewIds.Distinct().ToList();
                List<BucketViewInfo> bucketViewList = new List<BucketViewInfo>();
                bucketViewIds.ForEach(id =>
                {
                    bucketViewList.Add(BucketViewCollection.Find(x => x.Id == id));
                });

                if (bucketViewList != null && bucketViewList.Count > 0)
                {
                    ddlTargetBucket.DataSource = bucketViewList.OrderBy(x => x.DisplayName);
                    ddlTargetBucket.DataTextField = "DisplayName";
                    ddlTargetBucket.DataValueField = "Id";
                    ddlTargetBucket.DataBind();
                    ddlTargetBucket.Items.Insert(0, new ListItem { Text = "-Select-", Value = "-1" });
                }
            }
            catch (Exception ex)
            {
                lblMultiplierErrorMsg.ForeColor = Color.Red;
                lblMultiplierErrorMsg.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

                List<BucketViewInfo> bucketViewList = new List<BucketViewInfo>();
                ddlTargetBucket.DataSource = bucketViewList;
                ddlTargetBucket.DataTextField = "DisplayName";
                ddlTargetBucket.DataValueField = "Id";
                ddlTargetBucket.DataBind();
                ddlTargetBucket.Items.Insert(0, new ListItem { Text = "-Select-", Value = "-1" });
            }
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }

        protected void ddlBaseBucket_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(ddlBaseBucket.SelectedValue);
            if (id > 0)
            {
                BindTargetBucketViews(Convert.ToInt32(ddlBaseBucket.SelectedValue));
            }
            else
            {
                List<BucketViewInfo> bucketViewList = new List<BucketViewInfo>();
                ddlTargetBucket.DataSource = bucketViewList;
                ddlTargetBucket.DataTextField = "DisplayName";
                ddlTargetBucket.DataValueField = "Id";
                ddlTargetBucket.DataBind();
                ddlTargetBucket.Items.Insert(0, new ListItem { Text = "-Select-", Value = "-1" });
            }
        }

        protected void ddlExtStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (pnlScheduleTab.Visible)
            {
                pnlScheduleTab.Visible = false;
                pnlMultiplierTab.Visible = true;
            }
            BindMultipliers();
            ResetMultiplier();

        }

        private BucketEarningMultiplier GetMultiplierModel()
        {
            try
            {
                BucketEarningMultiplier bucketEarningMultiplier = new BucketEarningMultiplier();

                bucketEarningMultiplier.Name = txtName.Text;
                if (!string.IsNullOrEmpty(txtMultiplier.Text))
                {
                    bucketEarningMultiplier.Multiplier = Convert.ToInt32(txtMultiplier.Text);
                }
                if (!string.IsNullOrEmpty(txtMaxEarning.Text))
                {
                    bucketEarningMultiplier.MaxBaseEarning = Convert.ToDecimal(txtMaxEarning.Text);
                }
                if (!string.IsNullOrEmpty(ddlMultiplierStatus.SelectedValue))
                {
                    bucketEarningMultiplier.StatusID = Convert.ToInt64(string.IsNullOrWhiteSpace(ddlMultiplierStatus.SelectedValue)? "-1" : ddlMultiplierStatus.SelectedValue);
                }
                if (!string.IsNullOrEmpty(ddlEarningTimeframe.SelectedValue))
                {
                    bucketEarningMultiplier.TimeFrameID = Convert.ToInt64(ddlEarningTimeframe.SelectedValue);
                }
                if (!string.IsNullOrEmpty(ddlBaseBucket.SelectedValue))
                {
                    bucketEarningMultiplier.BaseBucketViewID = Convert.ToInt32(ddlBaseBucket.SelectedValue);
                }
                if (!string.IsNullOrEmpty(ddlTargetBucket.SelectedValue))
                {
                    bucketEarningMultiplier.TargetBucketViewID = Convert.ToInt32(ddlTargetBucket.SelectedValue);
                }
                bucketEarningMultiplier.UserID = Convert.ToInt64(Session["LoginUserId"]);
                var menuId = HttpContext.Current?.Request?.QueryString?["Child"];
                bucketEarningMultiplier.MenuID = Convert.ToInt64(menuId ?? "0");

                //Filters
                bucketEarningMultiplier.IsTierFilterEnabled = chkByTier.Checked;
                if (chkByTier.Checked)
                {
                    List<BucketEarningMultiplierTier> tiers = new List<BucketEarningMultiplierTier>();
                    foreach (RepeaterItem item in rptTiers.Items)
                    {
                        CheckBox chkTierEnabled = (CheckBox)item.FindControl("chkTierEnabled");
                        TextBox txtTierEarnLimit = (TextBox)item.FindControl("txtTierEarnLimit");
                        Label lblTierID = (Label)item.FindControl("lblTierID");

                        if (chkTierEnabled.Checked)
                        {
                            tiers.Add(new BucketEarningMultiplierTier
                            {
                                TierID = Convert.ToInt64(lblTierID.Text),
                                MaxTierEarning = Convert.ToInt32(txtTierEarnLimit.Text),
                                Active = chkTierEnabled.Checked
                            });
                        }
                    }

                    bucketEarningMultiplier.bucketEarningMultiplierTiers = tiers;
                }
                else
                {
                    bucketEarningMultiplier.bucketEarningMultiplierTiers = new List<BucketEarningMultiplierTier>();
                }

                bucketEarningMultiplier.IsAssetFilterEnabled = chkByAssetGroup.Checked;
                bucketEarningMultiplier.AssetGroupID = chkByAssetGroup.Checked ? Convert.ToInt64(ddlByAssetGroup.SelectedValue) : (long?)null;
                bucketEarningMultiplier.IsAssetGroupIncluded = chkByAssetGroup.Checked ? Convert.ToBoolean(rblAssetInclude.SelectedValue) : (bool?)null;

                bucketEarningMultiplier.IsGameFilterEnabled = chkByGame.Checked;
                bucketEarningMultiplier.GameFilterText = chkByGame.Checked ? txtByGame.Text : null;
                bucketEarningMultiplier.IsUserGroupFilterEnabled = chkByUserGroup.Checked;
                bucketEarningMultiplier.UserGroupID = chkByUserGroup.Checked ? hdnSelectedGroups.Value : null;

                bucketEarningMultiplier.GenderID = chkGender.Checked ? Convert.ToInt64(ddlGender.SelectedValue) : (long?)null;

                if (chkAge.Checked)
                {
                    if (rbFromAndToAge.Checked)
                    {
                        bucketEarningMultiplier.AgeFilterTypeID = 4;
                        bucketEarningMultiplier.FromAge = Convert.ToByte(txtFromAge.Text);
                        bucketEarningMultiplier.ToAge = Convert.ToByte(txtToAge.Text);
                    }
                    else
                    {
                        bucketEarningMultiplier.AgeFilterTypeID = Convert.ToByte(ddlAgeFilter.SelectedValue);
                        bucketEarningMultiplier.FromAge = Convert.ToByte(txtAgeFilter.Text);
                        bucketEarningMultiplier.ToAge = Convert.ToByte(txtAgeFilter.Text);
                    }
                }

                return bucketEarningMultiplier;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return null;
            }
        }

        private void SetSchedule(BucketEarningMultiplierSchedule schedule)
        {
            try
            {
                if (schedule != null)
                {
                    txtStartDate.Text = schedule.StartDate == null ? "" :
                        Convert.ToDateTime(schedule.StartDate).ToString("d", new CultureInfo(hidDateFormat.Value));
                    txtEndDate.Text = schedule.EndDate == null ? "" :
                        Convert.ToDateTime(schedule.EndDate).ToString("d", new CultureInfo(hidDateFormat.Value));
                    txtStartTime.Text = schedule.StartTime == null ? "" : Convert.ToDateTime(schedule.StartTime.ToString()).ToShortTimeString();
                    txtEndTime.Text = schedule.EndTime == null ? "" : Convert.ToDateTime(schedule.EndTime.ToString()).ToShortTimeString();

                    //Days
                    ChkRepeating.Checked = schedule.ScheduleByDay == null ? false : Convert.ToBoolean(schedule.ScheduleByDay);
                    if (ChkRepeating.Checked)
                    {
                        chk1.Enabled = chkMondayAllDay.Enabled = true;
                        chk2.Enabled = chkTuesdayAllDay.Enabled = true;
                        chk3.Enabled = chkWednesdayAllDay.Enabled = true;
                        chk4.Enabled = chkThursdayAllDay.Enabled = true;
                        chk5.Enabled = chkFridayAllDay.Enabled = true;
                        chk6.Enabled = chkSaturdayAllDay.Enabled = true;
                        chk7.Enabled = chkSundayAllDay.Enabled = true;

                        chk1.Checked = schedule.IsMonday == null ? false : Convert.ToBoolean(schedule.IsMonday);
                        if (chk1.Checked)
                        {
                            txtStartTime1.Text = schedule.MonStartTime == null ? "" : Convert.ToDateTime(schedule.MonStartTime.ToString()).ToShortTimeString();
                            txtEndTime1.Text = schedule.MonEndTime == null ? "" : Convert.ToDateTime(schedule.MonEndTime.ToString()).ToShortTimeString();
                            chkMondayAllDay.Checked = schedule.MonAllDay == null ? false : Convert.ToBoolean(schedule.MonAllDay);
                            txtStartTime1.Enabled = txtEndTime1.Enabled = !chkMondayAllDay.Checked;
                        }

                        chk2.Checked = schedule.IsTuesday == null ? false : Convert.ToBoolean(schedule.IsTuesday);
                        if (chk2.Checked)
                        {
                            txtEndTime2.Text = schedule.TueEndTime == null ? "" : Convert.ToDateTime(schedule.TueEndTime.ToString()).ToShortTimeString();
                            txtStartTime2.Text = schedule.TueStartTime == null ? "" : Convert.ToDateTime(schedule.TueStartTime.ToString()).ToShortTimeString();
                            chkTuesdayAllDay.Checked = schedule.TueAllDay == null ? false : Convert.ToBoolean(schedule.TueAllDay);
                            txtStartTime2.Enabled = txtEndTime2.Enabled = !chkTuesdayAllDay.Checked;
                        }

                        chk3.Checked = schedule.IsWednesday == null ? false : Convert.ToBoolean(schedule.IsWednesday);
                        if (chk3.Checked)
                        {
                            txtEndTime3.Text = schedule.WedEndTime == null ? "" : Convert.ToDateTime(schedule.WedEndTime.ToString()).ToShortTimeString();
                            txtStartTime3.Text = schedule.WedStartTime == null ? "" : Convert.ToDateTime(schedule.WedStartTime.ToString()).ToShortTimeString();
                            chkWednesdayAllDay.Checked = schedule.WedAllDay == null ? false : Convert.ToBoolean(schedule.WedAllDay);
                            txtStartTime3.Enabled = txtEndTime3.Enabled = !chkWednesdayAllDay.Checked;
                        }

                        chk4.Checked = schedule.IsThursday == null ? false : Convert.ToBoolean(schedule.IsThursday);
                        if (chk4.Checked)
                        {
                            txtEndTime4.Text = schedule.ThuEndTime == null ? "" : Convert.ToDateTime(schedule.ThuEndTime.ToString()).ToShortTimeString();
                            txtStartTime4.Text = schedule.ThuStartTime == null ? "" : Convert.ToDateTime(schedule.ThuStartTime.ToString()).ToShortTimeString();
                            chkThursdayAllDay.Checked = schedule.ThuAllDay == null ? false : Convert.ToBoolean(schedule.ThuAllDay);
                            txtStartTime4.Enabled = txtEndTime4.Enabled = !chkThursdayAllDay.Checked;
                        }

                        chk5.Checked = schedule.IsFriday == null ? false : Convert.ToBoolean(schedule.IsFriday);
                        if (chk5.Checked)
                        {
                            txtEndTime5.Text = schedule.FriEndTime == null ? "" : Convert.ToDateTime(schedule.FriEndTime.ToString()).ToShortTimeString();
                            txtStartTime5.Text = schedule.FriStartTime == null ? "" : Convert.ToDateTime(schedule.FriStartTime.ToString()).ToShortTimeString();
                            chkFridayAllDay.Checked = schedule.FriAllDay == null ? false : Convert.ToBoolean(schedule.FriAllDay);
                            txtStartTime5.Enabled = txtEndTime5.Enabled = !chkFridayAllDay.Checked;
                        }

                        chk6.Checked = schedule.IsSaturday == null ? false : Convert.ToBoolean(schedule.IsSaturday);
                        if (chk6.Checked)
                        {
                            txtEndTime6.Text = schedule.SatEndTime == null ? "" : Convert.ToDateTime(schedule.SatEndTime.ToString()).ToShortTimeString();
                            txtStartTime6.Text = schedule.SatStartTime == null ? "" : Convert.ToDateTime(schedule.SatStartTime.ToString()).ToShortTimeString();
                            chkSaturdayAllDay.Checked = schedule.SatAllDay == null ? false : Convert.ToBoolean(schedule.SatAllDay);
                            txtStartTime6.Enabled = txtEndTime6.Enabled = !chkSaturdayAllDay.Checked;
                        }

                        chk7.Checked = schedule.IsSunday == null ? false : Convert.ToBoolean(schedule.IsSunday);
                        if (chk7.Checked)
                        {
                            txtEndTime7.Text = schedule.SunEndTime == null ? "" : Convert.ToDateTime(schedule.SunEndTime.ToString()).ToShortTimeString();
                            txtStartTime7.Text = schedule.SunStartTime == null ? "" : Convert.ToDateTime(schedule.SunStartTime.ToString()).ToShortTimeString();
                            chkSundayAllDay.Checked = schedule.SunAllDay == null ? false : Convert.ToBoolean(schedule.SunAllDay);
                            txtStartTime7.Enabled = txtEndTime7.Enabled = !chkSundayAllDay.Checked;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblScheduleErrorMessage.ForeColor = Color.Red;
                lblScheduleErrorMessage.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void DisplaySchedule()
        {
            try
            {
                ResetSchedule();
                if (lstMultipliers != null && lstMultipliers.SelectedIndex >= 0)
                {
                    Dal.BucketEarningMultiplierDAL dal = new Dal.BucketEarningMultiplierDAL();
                    BucketEarningMultiplierSchedule bucketEarningMultiplierSchedule = dal.GetMultiplierSchedule(Convert.ToInt64(lstMultipliers.SelectedValue));
                    if (bucketEarningMultiplierSchedule != null)
                    {
                        SetSchedule(bucketEarningMultiplierSchedule);
                        SelectedSchedule = GetScheduleModel();

                        if (ddlMultiplierStatus?.SelectedItem?.Text == Localize("MultiplierStatusActive"))
                        {
                            btnSaveSchedule.Visible = false;
                            pnlSchedule.Enabled = false;
                        }
                    }
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetReadOnlyDays", "SetReadOnlyDays();", true);
            }
            catch (Exception ex)
            {
                lblScheduleErrorMessage.ForeColor = Color.Red;
                lblScheduleErrorMessage.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetReadOnlyDays", "SetReadOnlyDays();", true);
            }
        }

        private BucketEarningMultiplierSchedule GetScheduleModel()
        {
            try
            {
                BucketEarningMultiplierSchedule schedule = new BucketEarningMultiplierSchedule();

                schedule.MultiplierID = Convert.ToInt64(Convert.ToString(lstMultipliers.SelectedValue));

                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    schedule.StartDate = Convert.ToDateTime(Convert.ToDateTime(txtStartDate.Text)
                         .ToString("d", new CultureInfo(hidDateFormat.Value)));
                }
                if (!string.IsNullOrEmpty(txtStartTime.Text))
                {
                    schedule.StartTime = DateTime.Parse(txtStartTime.Text).TimeOfDay;
                }
                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    schedule.EndDate = Convert.ToDateTime(Convert.ToDateTime(txtEndDate.Text)
                         .ToString("d", new CultureInfo(hidDateFormat.Value)));
                }
                if (!string.IsNullOrEmpty(txtEndTime.Text))
                {
                    schedule.EndTime = DateTime.Parse(txtEndTime.Text).TimeOfDay;
                }

                //Days
                schedule.ScheduleByDay = ChkRepeating.Checked;
                if (ChkRepeating.Checked)
                {
                    schedule.IsMonday = chk1.Checked;
                    if (chk1.Checked)
                    {
                        schedule.MonAllDay = chkMondayAllDay.Checked;
                        schedule.MonStartTime = DateTime.Parse(txtStartTime1.Text).TimeOfDay;
                        schedule.MonEndTime = DateTime.Parse(txtEndTime1.Text).TimeOfDay;
                    }
                    schedule.IsTuesday = chk2.Checked;
                    if (chk2.Checked)
                    {
                        schedule.TueAllDay = chkTuesdayAllDay.Checked;
                        schedule.TueStartTime = DateTime.Parse(txtStartTime2.Text).TimeOfDay;
                        schedule.TueEndTime = DateTime.Parse(txtEndTime2.Text).TimeOfDay;
                    }
                    schedule.IsWednesday = chk3.Checked;
                    if (chk3.Checked)
                    {
                        schedule.WedAllDay = chkWednesdayAllDay.Checked;
                        schedule.WedStartTime = DateTime.Parse(txtStartTime3.Text).TimeOfDay;
                        schedule.WedEndTime = DateTime.Parse(txtEndTime3.Text).TimeOfDay;
                    }
                    schedule.IsThursday = chk4.Checked;
                    if (chk4.Checked)
                    {
                        schedule.ThuAllDay = chkThursdayAllDay.Checked;
                        schedule.ThuStartTime = DateTime.Parse(txtStartTime4.Text).TimeOfDay;
                        schedule.ThuEndTime = DateTime.Parse(txtEndTime4.Text).TimeOfDay;
                    }
                    schedule.IsFriday = chk5.Checked;
                    if (chk5.Checked)
                    {
                        schedule.FriAllDay = chkFridayAllDay.Checked;
                        schedule.FriStartTime = DateTime.Parse(txtStartTime5.Text).TimeOfDay;
                        schedule.FriEndTime = DateTime.Parse(txtEndTime5.Text).TimeOfDay;
                    }
                    schedule.IsSaturday = chk6.Checked;
                    if (chk6.Checked)
                    {
                        schedule.SatAllDay = chkSaturdayAllDay.Checked;
                        schedule.SatStartTime = DateTime.Parse(txtStartTime6.Text).TimeOfDay;
                        schedule.SatEndTime = DateTime.Parse(txtEndTime6.Text).TimeOfDay;
                    }
                    schedule.IsSunday = chk7.Checked;
                    if (chk7.Checked)
                    {
                        schedule.SunAllDay = chkSundayAllDay.Checked;
                        schedule.SunStartTime = DateTime.Parse(txtStartTime7.Text).TimeOfDay;
                        schedule.SunEndTime = DateTime.Parse(txtEndTime7.Text).TimeOfDay;
                    }
                }

                schedule.UserID = Convert.ToInt32(Session["LoginUserId"]);
                var menuId = HttpContext.Current?.Request?.QueryString?["Child"];
                schedule.MenuID = Convert.ToInt64(menuId ?? "0");

                return schedule;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return null;
            }
        }

        protected void btnSaveSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValidSchedule())
                {
                    if (IsSchedulePristine())
                    {
                        lblScheduleErrorMessage.ForeColor = Color.Red;
                        lblScheduleErrorMessage.Text = (string)GetLocalResourceObject("NoChangeMessage");
                        return;
                    }
                    Dal.BucketEarningMultiplierDAL dal = new Dal.BucketEarningMultiplierDAL();
                    BucketEarningMultiplierSchedule schedule = GetScheduleModel();

                    if (schedule != null)
                    {
                        bool isSuccess = dal.AddOrUpdateSchedule(schedule);
                        if (isSuccess)
                        {
                            DisplaySchedule();
                            lblScheduleErrorMessage.ForeColor = Color.Green;
                            lblScheduleErrorMessage.Text = Localize("LabelScheduleSuccessMsg");
                        }
                        else
                        {
                            lblScheduleErrorMessage.ForeColor = Color.Red;
                            lblScheduleErrorMessage.Text = Localize("LabelScheduleFailErrMsg");
                        }
                    }
                    else
                    {
                        lblScheduleErrorMessage.ForeColor = Color.Red;
                        lblScheduleErrorMessage.Text = (string)GetLocalResourceObject("ErrorLogMsg");
                    }
                }
            }
            catch (Exception ex)
            {
                lblScheduleErrorMessage.ForeColor = Color.Red;
                lblScheduleErrorMessage.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private bool IsValidSchedule()
        {
            EnableScheduleTime();
            lblScheduleErrorMessage.ForeColor = Color.Red;
            ClearValidations(new List<TextBox> { txtStartDate, txtStartTime, txtEndDate, txtEndTime, txtStartTime1, txtEndTime1, txtStartTime2, txtEndTime2,
                txtStartTime3, txtEndTime3, txtStartTime4, txtEndTime4, txtStartTime5, txtEndTime5, txtStartTime6, txtEndTime6, txtStartTime7, txtEndTime7});

            if (IsRequiredField(txtStartDate, lblScheduleErrorMessage, Localize("StartDateErrMsg"))) return false;
            if (IsRequiredField(txtStartTime, lblScheduleErrorMessage, Localize("StartTimeErrMsg"))) return false;
            if (IsRequiredField(txtEndDate, lblScheduleErrorMessage, Localize("EndDateTimeLabel"))) return false;
            if (IsRequiredField(txtEndTime, lblScheduleErrorMessage, Localize("EndTimeErrMsg"))) return false;

            DateTime StartDate = new DateTime();
            try
            {
                StartDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtStartDate.Text, txtStartTime.Text);
            }
            catch
            {
                lblScheduleErrorMessage.Text = Localize("LabelScheduleStartDateMsg");
                return false;
            }

            DateTime EndDate = new DateTime();
            try
            {
                EndDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtEndDate.Text, txtEndTime.Text);
            }
            catch
            {
                lblScheduleErrorMessage.Text = Localize("LabelScheduleEndDateMsg");
                return false;
            }
            if (StartDate >= EndDate)
            {
                lblScheduleErrorMessage.Text = Localize("LabelScheduleDateTimeMsg");
                return false;
            }

            if (ChkRepeating.Checked)
            {
                if (chk1.Checked)
                {
                    if (string.IsNullOrEmpty(txtStartTime1.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelMondayStartDateErrMsg");
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtEndTime1.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelMondayEndDateErrMsg");
                        return false;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtStartTime1.Text) || !string.IsNullOrEmpty(txtEndTime1.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelMonDayChkErrMsg");
                        return false;
                    }
                }
                if (chk2.Checked)
                {
                    if (string.IsNullOrEmpty(txtStartTime2.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelTuesDayStartTimeErrMsg");
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtEndTime2.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelTuesDayEndTimeErrMsg");
                        return false;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtStartTime2.Text) || !string.IsNullOrEmpty(txtEndTime2.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelTuesDayChkErrMsg");
                        return false;
                    }
                }

                if (chk3.Checked)
                {
                    if (string.IsNullOrEmpty(txtStartTime3.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelWedDayStartTimeErrMsg");
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtEndTime3.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelWedDayEndTimeErrMsg");
                        return false;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtStartTime3.Text) || !string.IsNullOrEmpty(txtEndTime3.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelWedDayChkErrMsg");
                        return false;
                    }
                }
                if (chk4.Checked)
                {
                    if (string.IsNullOrEmpty(txtStartTime4.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelThuDayStartTimeErrMsg");
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtEndTime4.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelThuDayEndTimeErrMsg");
                        return false;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtStartTime4.Text) || !string.IsNullOrEmpty(txtEndTime4.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelThuDayChkErrMsg");
                        return false;
                    }
                }
                if (chk5.Checked)
                {
                    if (string.IsNullOrEmpty(txtStartTime5.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelFriDayStartTimeErrMsg");
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtEndTime5.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelFriDayEndTimeErrMsg");
                        return false;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtStartTime5.Text) || !string.IsNullOrEmpty(txtEndTime5.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelFriDayChkErrMsg");
                        return false;
                    }
                }
                if (chk6.Checked)
                {
                    if (string.IsNullOrEmpty(txtStartTime6.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelSatDayStartTimeErrMsg");
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtEndTime6.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelSatDayEndTimeErrMsg");
                        return false;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtStartTime6.Text) || !string.IsNullOrEmpty(txtEndTime6.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelSatDayChkErrMsg");
                        return false;
                    }
                }
                if (chk7.Checked)
                {
                    if (string.IsNullOrEmpty(txtStartTime7.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelSunDayStartTimeErrMsg");
                        return false;
                    }
                    if (string.IsNullOrEmpty(txtEndTime7.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelSunDayEndTimeErrMsg");
                        return false;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtStartTime7.Text) || !string.IsNullOrEmpty(txtEndTime7.Text))
                    {
                        lblScheduleErrorMessage.Text = Localize("LabelSunDayChkErrMsg");
                        return false;
                    }
                }

                if (!(chk1.Checked || chk2.Checked || chk3.Checked || chk4.Checked || chk5.Checked || chk6.Checked || chk7.Checked))
                {
                    lblScheduleErrorMessage.Text = Localize("LabelSelectOneDayErrMsg");
                    return false;
                }
                if (chk1.Checked && FormValidator.IsValidFromTo(txtStartTime1, txtEndTime1, Localize("ValidationMondayTimeErrMsg"), lblScheduleErrorMessage))
                {
                    return false;
                }
                if (chk2.Checked && FormValidator.IsValidFromTo(txtStartTime2, txtEndTime2, Localize("ValidationTuesdayTimeErrMsg"), lblScheduleErrorMessage))
                {
                    return false;
                }
                if (chk3.Checked && FormValidator.IsValidFromTo(txtStartTime3, txtEndTime3, Localize("ValidationWednesdayTimeErrMsg"), lblScheduleErrorMessage))
                {
                    return false;
                }
                if (chk4.Checked && FormValidator.IsValidFromTo(txtStartTime4, txtEndTime4, Localize("ValidationThursdayTimeErrMsg"), lblScheduleErrorMessage))
                {
                    return false;
                }
                if (chk5.Checked && FormValidator.IsValidFromTo(txtStartTime5, txtEndTime5, Localize("ValidationFridayTimeErrMsg"), lblScheduleErrorMessage))
                {
                    return false;
                }
                if (chk6.Checked && FormValidator.IsValidFromTo(txtStartTime6, txtEndTime6, Localize("ValidationSaturdayTimeErrMsg"), lblScheduleErrorMessage))
                {
                    return false;
                }
                if (chk7.Checked && FormValidator.IsValidFromTo(txtStartTime7, txtEndTime7, Localize("ValidationSundayTimeErrMsg"), lblScheduleErrorMessage))
                {
                    return false;
                }

            }
            lblScheduleErrorMessage.Text = "";
            return true;
        }

        protected void chkByGame_CheckedChanged(object sender, EventArgs e)
        {
            txtByGame.Text = string.Empty;
            txtByGame.Enabled = ((CheckBox)sender).Checked;
        }

        protected void btnDialogCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
            if (SelectedMultiplier == null || SelectedMultiplier.ID <= 0)
            {
                lstMultipliers.ClearSelection();
            }
            else
            {
                lstMultipliers.SelectedValue = SelectedMultiplier.ID.ToString();
            }
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
                switch (MultiplierAction)
                {
                    case "Add":
                        pnlMultiplierTab.Visible = true;
                        pnlScheduleTab.Visible = false;
                        ResetMultiplier();
                        lstMultipliers.ClearSelection();
                        _selectedGroupModels.Clear();
                        UpdateGroupDDL();
                        break;

                    case "Select":
                        if (lstMultipliers != null && Convert.ToInt64(lstMultipliers.SelectedValue) >= 0)
                        {
                            pnlMultiplierTab.Visible = true;
                            pnlScheduleTab.Visible = false;
                            UpdateSelectedGroup(Convert.ToInt64(lstMultipliers.SelectedValue));
                            DisplayMultiplier(Convert.ToInt64(lstMultipliers.SelectedValue));
                        }
                        break;

                    case "Cancel":
                        if (lstMultipliers != null && !string.IsNullOrEmpty(lstMultipliers.SelectedValue))
                        {
                            DisplayMultiplier(Convert.ToInt64(lstMultipliers.SelectedValue));
                        }
                        else
                        {
                            ResetMultiplier();
                        }
                        break;

                    case "Copy":
                        if (lstMultipliers.SelectedIndex >= 0)
                        {
                            lstMultipliers.ClearSelection();
                            BucketEarningMultiplier multiplier = SelectedMultiplier;
                            ResetMultiplier();
                            SetMultiplier(multiplier);
                            txtName.Text = txtName.Text + Localize("TextBox_copyMsg");
                        }
                        break;

                    case "Multiplier":
                        Response.Redirect("ManageMultiplier.aspx");
                        break;

                    case "Schedule":
                        pnlScheduleTab.Visible = true;
                        pnlMultiplierTab.Visible = false;
                        DisplaySchedule();
                        break;

                    case "Back":
                        pnlScheduleTab.Visible = false;
                        pnlMultiplierTab.Visible = true;
                        DisplayMultiplier(Convert.ToInt64(lstMultipliers.SelectedValue));
                        break;

                    case "PeriodicAward":
                        Response.Redirect("ManagePeriodicAwards.aspx");
                        break;

                    case "ReprocessMultiplier":
                        Response.Redirect("ReprocessPointMultiplier.aspx");
                        break;

                    case "Assets":
                        Response.Redirect("ManageAssetGroups.aspx");
                        break;

                    case "Groups":
                        Response.Redirect("ManageGroups.aspx");
                        break;

                    case "CancelSchedule":
                        DisplaySchedule();
                        break;
                }
                UpdateGroupDDL();

            }
            catch (Exception ex)
            {
                lblMultiplierErrorMsg.ForeColor = Color.Red;
                lblMultiplierErrorMsg.Text = Localize("ErrorLogMsg");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private bool IsSchedulePristine()
        {
            bool isPristine = false;
            BucketEarningMultiplierSchedule schedule1 = SelectedSchedule;
            BucketEarningMultiplierSchedule schedule2 = GetScheduleModel();

            if (schedule1 != null && schedule2 != null)
            {
                isPristine = (schedule1.StartDate == schedule2.StartDate) &&
                    (schedule1.StartTime == schedule2.StartTime) &&
                    (schedule1.EndDate == schedule2.EndDate) &&
                    (schedule1.EndTime == schedule2.EndTime) &&
                    (schedule1.ScheduleByDay == schedule2.ScheduleByDay) &&
                    (schedule1.IsMonday == schedule2.IsMonday) &&
                    (schedule1.MonAllDay == schedule2.MonAllDay) &&
                    (schedule1.MonStartTime == schedule2.MonStartTime) &&
                    (schedule1.MonEndTime == schedule2.MonEndTime) &&
                    (schedule1.IsTuesday == schedule2.IsTuesday) &&
                    (schedule1.TueAllDay == schedule2.TueAllDay) &&
                    (schedule1.TueStartTime == schedule2.TueStartTime) &&
                    (schedule1.TueEndTime == schedule2.TueEndTime) &&
                    (schedule1.IsWednesday == schedule2.IsWednesday) &&
                    (schedule1.WedAllDay == schedule2.WedAllDay) &&
                    (schedule1.WedStartTime == schedule2.WedStartTime) &&
                    (schedule1.WedEndTime == schedule2.WedEndTime) &&
                    (schedule1.IsThursday == schedule2.IsThursday) &&
                    (schedule1.ThuAllDay == schedule2.ThuAllDay) &&
                    (schedule1.ThuStartTime == schedule2.ThuStartTime) &&
                    (schedule1.ThuEndTime == schedule2.ThuEndTime) &&
                    (schedule1.IsFriday == schedule2.IsFriday) &&
                    (schedule1.FriAllDay == schedule2.FriAllDay) &&
                    (schedule1.FriStartTime == schedule2.FriStartTime) &&
                    (schedule1.FriEndTime == schedule2.FriEndTime) &&
                    (schedule1.IsSaturday == schedule2.IsSaturday) &&
                    (schedule1.SatAllDay == schedule2.SatAllDay) &&
                    (schedule1.SatStartTime == schedule2.SatStartTime) &&
                    (schedule1.SatEndTime == schedule2.SatEndTime) &&
                    (schedule1.IsSunday == schedule2.IsSunday) &&
                    (schedule1.SunAllDay == schedule2.SunAllDay) &&
                    (schedule1.SunStartTime == schedule2.SunStartTime) &&
                    (schedule1.SunEndTime == schedule2.SunEndTime);
            }
            return isPristine;
        }

        private void EnableScheduleTime()
        {
            if (ddlMultiplierStatus?.SelectedItem?.Text != Localize("MultiplierStatusActive"))
            {
                txtStartTime1.Enabled = txtEndTime1.Enabled = chk1.Checked && !chkMondayAllDay.Checked;
                txtStartTime2.Enabled = txtEndTime2.Enabled = chk2.Checked && !chkTuesdayAllDay.Checked;
                txtStartTime3.Enabled = txtEndTime3.Enabled = chk3.Checked && !chkWednesdayAllDay.Checked;
                txtStartTime4.Enabled = txtEndTime4.Enabled = chk4.Checked && !chkThursdayAllDay.Checked;
                txtStartTime5.Enabled = txtEndTime5.Enabled = chk5.Checked && !chkFridayAllDay.Checked;
                txtStartTime6.Enabled = txtEndTime6.Enabled = chk6.Checked && !chkSaturdayAllDay.Checked;
                txtStartTime7.Enabled = txtEndTime7.Enabled = chk7.Checked && !chkSundayAllDay.Checked;
            }
        }

        protected void lnkManageGroup_Click(object sender, EventArgs e)
        {
            MultiplierAction = "Groups";
            if ((pnlMultiplierTab.Visible && !IsMultiplierPristine()) || (pnlScheduleTab.Visible && !IsSchedulePristine()))
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                Response.Redirect("ManageGroups.aspx");
            }
        }

        protected void btnAddMultiplier_Click(object sender, EventArgs e)
        {

            //reset the gorup ddl 
            uc_GroupSearchView.SelectedGroups = null;
            uc_GroupSearchView.GroupMasterIds?.Clear();

            if (!_objGroupPermission.POINTMULTIPLIERINDEVELOPMENT && !_objGroupPermission.POINTMULTIPLIERINAWAITINGAPPROVAL)
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), "ManageMultiplier", "PumaMessage('" + Localize("AddMultiplierPermission") + "', 'Manage  Multiplier');", true);
                return;
            }
            MultiplierAction = "Add";
            if ((pnlMultiplierTab.Visible && !IsMultiplierPristine()) || (pnlScheduleTab.Visible && !IsSchedulePristine()))
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                _selectedGroupModels = new List<GroupModel>();
                pnlMultiplierTab.Visible = true;
                pnlScheduleTab.Visible = false;
                ResetMultiplier();
                lstMultipliers.ClearSelection();
                UpdateGroupDDL();

            }

        }

        private void UpdateGroupDDL()
        {
            if (_selectedGroupModels != null)
            {
                ddlGroups.DataSource = _selectedGroupModels.Where(x => x.Active).ToList();
                ddlGroups.DisplayFieldName = "GroupName";
                ddlGroups.DataKeyName = "GroupMasterID";
                ddlGroups.DataBind();
            }
        }

        protected void ddlGroups_Deleting(object sender, EventArgs e)
        {
            try
            {
                DataListItem data = (DataListItem)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnDataKeyValue = (HiddenField)data.FindControl("hdnDataKeyValue");
                int.TryParse(hdnDataKeyValue.Value, out var groupId);
                uc_GroupSearchView.GroupMasterIds.Remove(groupId);
                _selectedGroupModels.RemoveAll(x => x.GroupMasterID.Equals(groupId));
                _selectedGroupModels = _selectedGroupModels;
                UpdateGroupDDL();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            _selectedGroupModels = uc_GroupSearchView.SelectedGroups.Where(x => x.Active).DistinctBy(x => x.GroupMasterID).ToList();
            uc_GroupSearchView.GroupMasterIds = _selectedGroupModels.Select(x => x.GroupMasterID).ToList();
            uc_GroupSearchView.btnSearchResult_Click(null, null);
            UpdateGroupDDL();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divDiscountCriteriaPopup');", true);
        }

        protected void btnCancelGroupPopup_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divGroupSearchPopup');", true);

        }

        protected void btnAddRemoveGroup_Click(object sender, EventArgs e)
        {

            uc_GroupSearchView.ResetGroupSearch();
            uc_GroupSearchView.ResetGridPageIndex();
            if (_selectedGroupModels != null)
                uc_GroupSearchView.GroupMasterIds = _selectedGroupModels.Select(x => x.GroupMasterID).ToList();
            uc_GroupSearchView.btnSearchResult_Click(null, null);

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchGroupSearchPopup", "LaunchGroupSearchPopup('Add/Remove Groups');", true);


        }
    }
}