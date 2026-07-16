using Entity;
using ATI.Loyalty.WebApp.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.BUSINESS;
using BUSINESS.ExtendedBucketModels;
using System.Data;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.CommonHelper;
using System.Reflection;
using System.Globalization;
using Ati.Buckets.Models.BO.Cache.Limits;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Common.Shared.Constants.Global;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Business.Utilities;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.WebApp.Resources;

namespace ATI.Loyalty.WebApp
{
    public partial class BucketVerticalSlice : BasePage
    {
        #region " Variable ,Properties and View State"

        private const string DateFormat = "MM/dd/yyyy";
        private const string TimeFormat = "hh:mm tt";
        private const string DefaultDropDownItem = "- Select -";

        private static bool IsSeededBucket = false;
        private static bool IsCopySave = false;
        private static long ExistingBucketID = 0;

        private BucketInfo BucketInfoViewState
        {
            get => (BucketInfo)ViewState["BucketInfo"];
            set => ViewState["BucketInfo"] = value;
        }

        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();

        private List<EBTierLimit> AllTierLimits
        {
            get => (ViewState["AllTierLimits"] != null)
                ? (List<EBTierLimit>)ViewState["AllTierLimits"]
                : new List<EBTierLimit>();
            set => ViewState["AllTierLimits"] = value;
        }

        private List<EBTierLimit> TierLimitsUnmodified
        {
            get => (ViewState["TierLimitsUnmodified"] != null)
                ? (List<EBTierLimit>)ViewState["TierLimitsUnmodified"]
                : new List<EBTierLimit>();
            set => ViewState["TierLimitsUnmodified"] = value;
        }

        private List<EBTierLimit> DeletedTierRows
        {
            get => (ViewState["DeletedTierRows"] != null) ? (List<EBTierLimit>)ViewState["DeletedTierRows"] : new List<EBTierLimit>();
            set => ViewState["DeletedTierRows"] = value;
        }

        private List<EBPropertyLimit> DeletedPropertyRows
        {
            get => (ViewState["DeletedPropertyRows"] != null) ? (List<EBPropertyLimit>)ViewState["DeletedPropertyRows"] : new List<EBPropertyLimit>();
            set => ViewState["DeletedPropertyRows"] = value;
        }

        private List<EBPropertyLimit> AllPropertyLimits
        {
            get => (ViewState["AllPropertyLimits"] != null) ? (List<EBPropertyLimit>)ViewState["AllPropertyLimits"] : new List<EBPropertyLimit>();
            set => ViewState["AllPropertyLimits"] = value;
        }

        private List<EBPropertyLimit> OldPropertyLimits
        {
            get => (ViewState["OldPropertyLimits"] != null) ? (List<EBPropertyLimit>)ViewState["OldPropertyLimits"] : new List<EBPropertyLimit>();
            set => ViewState["OldPropertyLimits"] = value;
        }

        private List<TierConfigInfo> TierConfigList
        {
            get => (ViewState["TierConfigList"] != null) ? (List<TierConfigInfo>)ViewState["TierConfigList"] : new List<TierConfigInfo>();
            set => ViewState["TierConfigList"] = value;
        }
        #endregion

        #region " Page Events "

        protected void btnAddExtendedBucket_Click(object sender, EventArgs e)
        {
            IsCopySave = false;
            ExistingBucketID = 0;
            pnlExtendedBucketDetails.Visible = true;
            pnlExtendedBucketTab.Visible = true;
            pnlExtendedBucketTierTab.Visible = false;
            pnlExtendedBucketLimitsTab.Visible = false;
            ddlStatus.SelectedValue = "All";
            lstBucket.ClearSelection();
            EnableDisableForSeededBucket(true, IsSeededBucket = false);
            EnableBuckets();
            ResetExtendedBucket();
            ResetExtendedBucketTier();
            ResetExtendedButtonTab();
            EnableDisableEarningOnGoing();
            EnableDisableRedemptionOnGoing();
            EnableDisableCurrencyDdl();
            btnEBDefinition.AddCssClass("bg-color");
            BucketInfoViewState = null;
        }

        private bool IsSecondaryAuthurizationExists()
        {
            bool isSecondary = false;
            var overridedal = new OverrideDAL();
            UC_X_OverrideType overridetype = overridedal.GetUC_X_OverrideTypeList((long)Entity.OverRideType.BucketActivation)[0];

            if (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization)
            {
                return true;
            }
            return isSecondary;
        }

        protected void btnDeleteEBucket_Click(object sender, EventArgs e)
        {
            if (BucketInfoViewState == null)
            {
                lblEBMessage.Text = Localize("SelectBucketToDelete");
                lblEBMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            var associatedBucketView = BucketInfoViewState?.BucketViewInfos?.FirstOrDefault(x =>
                x.PrimaryBucketId == BucketInfoViewState.ID && x.IsConsolidatedBucketView);
            if (associatedBucketView != null)
            {
                lblEBMessage.Text =
                    $"This bucket cannot be marked inactive as this is a Primary Bucket in the bucket view '{associatedBucketView.BucketViewDisplayName}'";
                lblEBMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            lblEBDeleteMessage.Text = DeleteBucketMessage;
            wdgConfirmDelete.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void imgBtn2_OnClick(object sender, EventArgs e)
        {
            var imgBtnSelected = (LinkButton)sender;
            ResetExtendedBucketLimits();
            ResetExtendedBucketTier();
            EnableDisableCurrencyDdl();
            btnEBDefinition.CssClass = Localize("cssLinkInActive");
            btnEBLimits.CssClass = Localize("cssLinkInActive");
            btnEBTierDefinition.CssClass = Localize("cssLinkInActive");
            switch (imgBtnSelected.ID)
            {
                case BtnExtendedBucket:
                    pnlExtendedBucketTierTab.Visible = false;
                    pnlExtendedBucketLimitsTab.Visible = false;
                    pnlExtendedBucketTab.Visible = true;
                    btnEBDefinition.AddCssClass("nav-link active");
                    int bucketId = EBucketDefinition == null ? -1 : Convert.ToInt32(EBucketDefinition.BucketValue);
                    ResetExtendedBucket();
                    if (bucketId > 0)
                        DisplayExtendedBucket(bucketId);
                    break;

                case BtnExtendedBucketTier:
                    if (EBucketDefinition != null)
                    {
                        DeletedTierRows = null;
                        pnlBucketList.Visible = true;
                        pnlExtendedBucketLimitsTab.Visible = false;
                        pnlExtendedBucketTab.Visible = false;
                        pnlExtendedBucketTierTab.Visible = true;
                        btnEBTierDefinition.AddCssClass("nav-link active");
                        BindETier();
                        gvEBTierLimits.DataSource = null;
                        DisplayBucketTierLimits(Convert.ToInt64(EBucketDefinition.BucketValue));
                    }
                    else
                    {
                        btnEBLimits.AddCssClass("nav-link active");
                        lblEBMessage.Text = Resource.Select_Bucket_Msg;
                        lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    }
                    break;

                case BtnExtendedBucketLimits:
                    if (EBucketDefinition != null)
                    {
                        DeletedPropertyRows = null;
                        pnlBucketList.Visible = true;
                        pnlExtendedBucketTierTab.Visible = false;
                        pnlExtendedBucketTab.Visible = false;
                        pnlExtendedBucketLimitsTab.Visible = true;
                        btnEBLimits.AddCssClass("nav-link active");
                        BindEProperty();
                        gvPropertyLimits.DataSource = null;
                        DisplayBucketPropertyLimits(Convert.ToInt64(EBucketDefinition.BucketValue));
                    }
                    else
                    {
                        btnEBDefinition.AddCssClass("nav-link active");
                        lblEBMessage.Text = Resource.Select_Bucket_Msg;
                        lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    }
                    break;
            }
            SetBucketPermissions();
        }

        protected void btnSaveEBucket_Click(object sender, EventArgs e)
        {
            if (ValidExtendedBucket())
            {
                //Secondary Authrization will be required. Call the generic Pop Up and pass some basic details.
                BucketInfo eBucketInfo = SetExtendedBucketModel();

                Entity.PlayerFunction playerFunction = new Entity.PlayerFunction()
                {
                    Authorized = false,
                    PlayerFunctionType = Entity.OverRideType.BucketActivation,
                    BucketInfo = eBucketInfo,
                    IsDeleteRequest = false
                };
                Session[PLAYER_FUNCTION] = playerFunction;
                string message = "Bucket Activation Authorization";
                if (IsSecondaryAuthurizationExists())
                {
                    var js = $"parent.ShowSecondaryAuthorization({(int)Entity.OverRideType.BucketActivation},true,true,true,true,true,true,true);";
                    string loadMessage = $"parent.SecondaryAuthMessage('{message}');";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "BucketActivation", js, true);
                }
                else
                {
                    SaveBucketAfterAuthorization(eBucketInfo);
                }
            }
        }

        private void SaveBucketAfterAuthorization(BucketInfo bucketInfo)
        {
            AddOrUpdateExtendedBucket(bucketInfo, ExistingBucketID);
            MaintainAuthenticationHistory();
            Session[PLAYER_FUNCTION] = null;
        }

        private void MaintainAuthenticationHistory()
        {
            if (IsSecondaryAuthurizationExists())
            {
                Entity.SessionInfo objSessionInfo = (Entity.SessionInfo)Session["UserSessionData"];
                FormDAL.InsertOverridingLog(Request.UserHostAddress, Session[AUTH_COMMENTS].ToString(), "", objSessionInfo.LoginName, "", "", 0, Convert.ToInt64(Session["DefaultProp"]),
                                            Entity.OverRideType.BucketActivation, objSessionInfo.LoginName, 0, Convert.ToInt64(Session[AUTH_REASON]), 1);
            }
        }

        protected void btnCancelEBucket_Click(object sender, EventArgs e)
        {
            IsCopySave = false;
            ExistingBucketID = 0;
            if (Convert.ToBoolean(hidBucketPristine.Value))
            {
                int bucketId = EBucketDefinition == null ? -1 : Convert.ToInt32(EBucketDefinition.BucketValue);
                ResetExtendedBucket();
                if (bucketId > 0)
                {
                    DisplayExtendedBucket(bucketId);
                }
                else
                {
                    EnableDisableCurrencyDdl();
                }
            }
            else
            {
                wdgConfirmBucketCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
        }

        protected void btnEBucketCancel_Yes_Click(object sender, EventArgs e)
        {
            wdgConfirmBucketCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            int bucketId = EBucketDefinition == null ? -1 : Convert.ToInt32(EBucketDefinition.BucketValue);
            ResetExtendedBucket();
            if (bucketId > 0)
            {
                DisplayExtendedBucket(bucketId);
            }
            else
            {
                EnableDisableCurrencyDdl();
            }
        }

        protected void btnEBucketCancel_No_Click(object sender, EventArgs e)
        {
            wdgConfirmBucketCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void btnCopyEBucket_Click(object sender, EventArgs e)
        {
            try
            {
                IsCopySave = true;
                BucketInfo bucket = SetExtendedBucketModel();
                ExistingBucketID = bucket.ID;
                bucket.ID = -1;
                bucket.Name += "_copy";
                lstBucket.ClearSelection();
                ResetExtendedBucket();
                SetExtendedBucket(bucket);
                lblEBStatus.Text = Localize("Status_NotStarted");
                btnSaveEBucket.Enabled = true;
                btnSaveEBucket.Visible = true;
                lblEBStatus.Text = Localize("Status_NotStarted");
                lblEBStatus.ForeColor = System.Drawing.Color.Black;
                //imgEBStatus.ForeColor = System.Drawing.Color.Black;
                hidBucketPristine.Value = "false";
                //updPnlBckt.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void EnableBuckets()
        {
            txtEBucketName.Enabled = true;
            txtEBucketDesc.Enabled = true;
            pnlRdoBtn.Enabled = true;
            rblEBucketType.Enabled = true;
            txtEBucketPrecision.Enabled = true;
            ddlEBucketCurrency.Enabled = true;
            pnlConversionPanel.Enabled = false;
            chkAllwNgtve.Enabled = true;
            chkCompItm.Enabled = true;
            chkVsblToPlyrs.Enabled = true;
            chkCnsolidated.Enabled = true;
            chkExclusiveBckt.Enabled = true;
            chkFnctnlAthrztn.Enabled = true;
            chkRdmableAtEGM.Enabled = true;
            pnlEarningTimePeriod.Enabled = true;
            rbEarningPeriod.Enabled = true;
            pnlErngOnLmtdTimePrd.Enabled = true;
            txtEarningStartDate.Enabled = true;
            txtEarningStartTime.Enabled = true;
            pnlErngOnGngTimePrd.Enabled = true;
            txtEarningEndDate.Enabled = true;
            txtEarningEndTime.Enabled = true;
            pnlRedemptionTimePeriod.Enabled = true;
            rbRedemptionPeriod.Enabled = true;
            pnlRdmptnOnLmtdTimePrd.Enabled = true;
            txtRedemptionStartDate.Enabled = true;
            txtRedemptionStartTime.Enabled = true;
            pnlRdmptnOnGngTimePrd.Enabled = true;
            txtRedemptionEndDate.Enabled = true;
            txtRedemptionEndTime.Enabled = true;
            chkPointInTime.Enabled = false;
            rblCnsumptnLgc.Enabled = true;
        }

        protected void btnEBTierSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToBoolean(hidTierPristine.Value))
                {
                    lblEBucketTierMessage.Text = Localize("NoChangesToSaveMessage");
                    lblEBucketTierMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                BucketTierInfo eBucketTierInfo = new BucketTierInfo
                {
                    BucketId = Convert.ToInt32(EBucketDefinition.BucketValue)
                };
                List<EBTierLimit> list = AllTierLimits.FindAll(x => x.TierName != "");
                var tierLimitList = new List<Ati.Buckets.Models.BO.BucketStore.BucketTier>();
                list.ForEach(item =>
                {
                    var tierLimit = new Ati.Buckets.Models.BO.BucketStore.BucketTier
                    {
                        BucketTierId = item.BucketTierId,
                        TierID = item.TierID,
                        MaxBalance = item.MaxBalance,
                        MaxDailyRedemption = item.MaxDailyRedemption,
                        MaxSingleTransRedemption = item.MaxSingleTransRedemption,
                        TierBasedEarningLimit = item.TierBasedEarningLimit,
                        DailyEarningCap = item.DailyEarningCap
                    };
                    tierLimitList.Add(tierLimit);
                });
                if ((tierLimitList.Count <= 0) && (TierLimitsUnmodified == null || TierLimitsUnmodified.Count <= 0))
                {
                    lblEBucketTierMessage.Text = Localize("NoChangesToSaveMessage");
                    lblEBucketTierMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                eBucketTierInfo.BucketTiers = tierLimitList;
                long result = BucketApiHandler.ApiAccess.CreateBucketTier(eBucketTierInfo);
                if (result > 0)
                {
                    ResetExtendedBucketTier();
                    lblEBucketTierMessage.Text = Localize("BucketTierSavedMessage");
                    lblEBucketTierMessage.ForeColor = System.Drawing.Color.Green;
                    DisplayBucketTierLimits(Convert.ToInt32(EBucketDefinition.BucketValue));
                }
            }
            catch (Exception ex)
            {
                lblEBucketTierMessage.Text = "Error, see log for more details";
                lblEBucketTierMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnEBTierCancel_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(hidTierPristine.Value))
            {
                ResetExtendedBucketTier();
                DisplayBucketTierLimits(Convert.ToInt64(EBucketDefinition.BucketValue));
            }
            else
            {
                wdgConfirmTierCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
        }

        protected void btnEBDeleteCancel_click(object sender, EventArgs e)
        {
            wdgConfirmDelete.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void btnEBDeleteOk_click(object sender, EventArgs e)
        {

            wdgConfirmDelete.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            try
            {
                if (IsSecondaryAuthurizationExists())
                {
                    //Secondary Authrization will be required. Call the generic Pop Up and pass some basic details.
                    BucketInfo eBucketInfo = SetExtendedBucketModel();

                    Entity.PlayerFunction playerFunction = new Entity.PlayerFunction()
                    {
                        Authorized = false,
                        PlayerFunctionType = Entity.OverRideType.BucketActivation,
                        BucketInfo = eBucketInfo,
                        IsDeleteRequest = true
                    };
                    Session[PLAYER_FUNCTION] = playerFunction;
                    string message = "Bucket Activation Authorization";

                    var js = $"parent.ShowSecondaryAuthorization({(int)Entity.OverRideType.BucketActivation},true,true,true,true,true,true,true);";
                    string loadMessage = $"parent.SecondaryAuthMessage('{message}');";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "BucketActivation", js, true);
                }
                else
                {
                    DeleteEBucket(BucketInfoViewState.ID);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetAll();
            txtFilter.Text = string.Empty;
            SearchBucket();
            EnableDisableCurrencyDdl();
            SetBucketPermissions();
            if (((DropDownList)sender).SelectedValue != "Inactive")
            {
                btnSaveEBucket.Enabled = true;
                btnSaveEBucket.Visible = true;
            }
        }

        protected void btnEBTierCancel_Yes_Click(object sender, EventArgs e)
        {
            wdgConfirmTierCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            ResetExtendedBucketTier();
            DisplayBucketTierLimits(Convert.ToInt64(EBucketDefinition.BucketValue));
        }

        protected void btnEBTierCancel_No_Click(object sender, EventArgs e)
        {
            wdgConfirmTierCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }


        #endregion

        #region " Private Methods "

        private void ResetExtendedButtonTab()
        {
            btnEBDefinition.AddCssClass("nav-link active");
            btnEBLimits.CssClass = Localize("cssLinkInActive");
            btnEBTierDefinition.CssClass = Localize("cssLinkInActive");

        }

        protected void gvEBTierLimits_Sorting(object sender, GridViewSortEventArgs e)
        {
            return;
        }

        protected void gvEBTierLimits_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (DeletedTierRows != null && DeletedTierRows.Count > 0)
            {
                return;
            }
            gvEBTierLimits.PageIndex = e.NewPageIndex;                       
            BindTierLimitsGridView(string.Empty);            
            SetBucketPermissions();
        }

        private void ResetAll()
        {
            EnableDisableForSeededBucket(true, IsSeededBucket = false);
            ResetExtendedBucket();
            ResetExtendedBucketTier();
            ResetExtendedBucketLimits();
            if (pnlExtendedBucketDetails.Visible)
            {
                //ResetExtendedButtonTab();
                btnEBDefinition.AddCssClass(BgColor);
                pnlExtendedBucketTierTab.Visible = false;
                pnlExtendedBucketLimitsTab.Visible = false;
                pnlExtendedBucketTab.Visible = true;
            }
            else
            {
                ResetTab();
            }
        }

        protected void gvEBTierLimits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Page")
            {
                return;
            }

            if (e.CommandName == "Sorting")
            {
                if (DeletedTierRows != null && DeletedTierRows.Count > 0)
                {
                    return;
                }
                BindTierLimitsGridView(e.CommandArgument.ToString());
                return;
            }

            if (e.CommandName == "Select")
            {
                if (DeletedTierRows != null && DeletedTierRows.Count > 0)
                {
                    return;
                }

                int.TryParse(e.CommandArgument.ToString(), out int selectedIndex);
                SelectTierLimit(selectedIndex);
                return;
            }
            hidTierPristine.Value = "false";
        }

        protected void AddTierLimit_Click(object sender, EventArgs e)
        {
            if (ValidExtendedBucketTier())
            {
                EBTierLimit tierLimit = new EBTierLimit();
                long.TryParse(ddlEBucketTier.SelectedValue, out var tierId);
                tierLimit.TierID = tierId;
                tierLimit.TierName = ddlEBucketTier.SelectedItem.Text;
                int.TryParse(txtEBTierEarningLimit.Text, out var tierBasedEarningLimit);
                tierLimit.TierBasedEarningLimit = tierBasedEarningLimit;
                int.TryParse(txtEBTierMaxBal.Text, out var maxBalance);
                tierLimit.MaxBalance = maxBalance;
                int.TryParse(txtEBTierMaxEarn.Text, out var dailyEarningCap);
                if (dailyEarningCap > maxBalance)
                {
                    lblEBucketTierMessage.Text = Localize("IncorrectMaxBalance");
                    lblEBucketTierMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                tierLimit.DailyEarningCap = dailyEarningCap;
                tierLimit.BucketTierId = -1;
                List<EBTierLimit> list = AllTierLimits ?? new List<EBTierLimit>();
                if (list != null && list?.Count(x => x.TierID == tierLimit.TierID) > 0)
                {
                    list.Remove(list.Find(x => x.TierID == tierLimit.TierID));
                }
                list.Insert(0, tierLimit);
                AllTierLimits = list;
                BindTierLimitsGridView(string.Empty);                
                EnableDisableTierControls(true);
                lblEBucketTierMessage.Text = "Please save the changes";
                lblEBucketTierMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            // Register controls for event validation
            foreach (GridViewRow row in gvEBTierLimits.Rows)
            {
                this.Page.ClientScript.RegisterForEventValidation(gvEBTierLimits.UniqueID.ToString(), "Select$" + row.RowIndex);
            }
            foreach (GridViewRow row in gvPropertyLimits.Rows)
            {
                this.Page.ClientScript.RegisterForEventValidation(gvPropertyLimits.UniqueID.ToString(), "Select$" + row.RowIndex);
            }
            base.Render(writer);
        }

        protected void gvPropertyLimits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Page")
            {
                return;
            }
            else if (e.CommandName == "Sorting")
            {
                if (DeletedPropertyRows != null && DeletedPropertyRows.Count > 0)
                {
                    return;
                }
                BindPropertyLimitsGridView(e.CommandArgument.ToString());
                return;
            }
            else if (e.CommandName == "Select")
            {
                if (DeletedPropertyRows != null && DeletedPropertyRows.Count > 0)
                {
                    return;
                }

                int.TryParse(e.CommandArgument.ToString(), out var selectedIndex);
                SelectPropertyLimit(selectedIndex);
                return;
            }
            hidLimitsPristine.Value = "false";
            int index = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = gvPropertyLimits.Rows[index];
            long bucketPropertyId = Convert.ToInt64(gvPropertyLimits.DataKeys[index]?.Value);
        }

        protected void gvPropertyLimits_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (DeletedPropertyRows != null && DeletedPropertyRows.Count > 0)
            {
                return;
            }
            gvPropertyLimits.PageIndex = e.NewPageIndex;
            bool asc = gvPropertyLimits.HeaderRow.FindControl("imgSortEPropertyAsc").Visible;
            string sort = asc ? "Asc" : "Desc";
            BindPropertyLimitsGridView(sort);
            SetBucketPermissions();
        }

        protected void gvPropertyLimits_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.RowIndex == -1)
                {
                    return;
                }
                int i = 0;
                foreach (TableCell cell in e.Row.Cells)
                {
                    i++;
                    string propertyName = cell.Text;
                    if (propertyName.Length > 12 && i == 1)
                    {
                        cell.Text = $@"{propertyName.Substring(0, 12)}...";
                        cell.ToolTip = propertyName;
                    }
                }
            }
        }

        protected void btnEBLimitsCancel_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(hidLimitsPristine.Value))
            {
                ResetExtendedBucketLimits();
                DisplayBucketPropertyLimits(Convert.ToInt32(EBucketDefinition.BucketValue));
            }
            else
            {
                wdgConfirmPropCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
        }

        protected void btnEBLimitsSave_Click(object sender, EventArgs e)
        {
            if (ValidExtendedBucketLimits())
            {
                try
                {
                    if (Convert.ToBoolean(hidLimitsPristine.Value))
                    {
                        lblEBucketLimitsMsg.Text = Localize("NoChangesToSaveMessage");
                        lblEBucketLimitsMsg.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    BucketPropertyLimits ebucketLimits = new BucketPropertyLimits();
                    int.TryParse(txtEBMaxBalance.Text, out var maxBalance);
                    int.TryParse(txtMaxNegativeBalance.Text, out var maxNegativeBalance);
                    int.TryParse(txtEBMaxEarnPerDay.Text, out var maxEarnPerDay);
                    if (!this.IsValidMaxEarnBalance(maxBalance, maxEarnPerDay))
                    {
                        return;
                    }
                    var universalLimit = new BucketLimit
                    {
                        BucketId = Convert.ToInt32(EBucketDefinition.BucketValue),
                        MaxBalanceAllowed = maxBalance,
                        MaxNegativeBalance = maxNegativeBalance,
                        MaxDailyEarning = maxEarnPerDay,
                        IsEarnByProperty = chkEBProperyLimit.Checked
                    };

                    List<EBPropertyLimit> list = AllPropertyLimits.FindAll(x => x.PropertyName != "");
                    List<BucketLimitByProperty> propLimitList = new List<BucketLimitByProperty>();
                    list.ForEach(item =>
                    {
                        BucketLimitByProperty propLimit = new BucketLimitByProperty
                        {
                            BucketId = item.BucketId,
                            PropertyId = item.PropertyId,
                            MaxDailyEarning = item.MaxDailyEarning,
                            MaxBalanceAllowed = 1
                        };
                        propLimitList.Add(propLimit);
                    });
                    ebucketLimits.BucketLimit = universalLimit;
                    ebucketLimits.PropertyLimits = propLimitList;
                    long result = BucketApiHandler.ApiAccess.CreateBucketLimits(ebucketLimits);
                    if (result > 0)
                    {
                        lblEBucketLimitsMsg.Text = "Bucket Limits Saved";
                        lblEBucketLimitsMsg.ForeColor = System.Drawing.Color.Green;
                        if (EBucketDefinition != null)
                        {
                            ResetExtendedBucketTier();
                            //ResetExtendedButtonTab();
                            //btnEBTierDefinition.AddCssClass("bg-color");
                            pnlExtendedBucketTierTab.Visible = true;
                            pnlExtendedBucketTab.Visible = false;
                            pnlExtendedBucketLimitsTab.Visible = false;
                            EnableLinkButtons("tier");
                            BindETier();
                            gvEBTierLimits.DataSource = null;
                            DisplayBucketTierLimits(Convert.ToInt64(EBucketDefinition.BucketValue));
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblEBucketLimitsMsg.Text = "Error, see log for more details";
                    lblEBucketLimitsMsg.ForeColor = System.Drawing.Color.Red;
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
            }
        }

        private bool IsValidMaxEarnBalance(int maxBalance, int maxEarnPerDay)
        {
            if (maxEarnPerDay <= maxBalance || maxBalance == 0)
            {
                return true;
            }
            lblEBucketLimitsMsg.Text = Localize("IncorrectMaxBalance");
            lblEBucketLimitsMsg.ForeColor = System.Drawing.Color.Red;
            return false;
        }

        private long SaveCopiedBucketLimitData(long newBucketId, long existingBucketId)
        {
            long result = 0;
            try
            {
                BucketPropertyLimits limitList = BucketApiHandler.ApiAccess.GetBucketPropertyLimits(Convert.ToInt32(existingBucketId));
                BucketLimit bucketLimit = limitList.BucketLimit;
                var eBucketLimits = new BucketPropertyLimits();
                BucketLimit universalLimit = new BucketLimit
                {
                    BucketId = Convert.ToInt32(newBucketId),
                    MaxBalanceAllowed = bucketLimit.MaxBalanceAllowed,
                    MaxNegativeBalance = bucketLimit.MaxNegativeBalance,
                    MaxDailyEarning = bucketLimit.MaxDailyEarning,
                    IsEarnByProperty = bucketLimit.IsEarnByProperty
                };

                DisplayBucketPropertyLimits(existingBucketId);
                List<EBPropertyLimit> list = AllPropertyLimits.FindAll(x => x.PropertyName != "");
                List<BucketLimitByProperty> propLimitList = new List<BucketLimitByProperty>();
                list.ForEach(item =>
                {
                    BucketLimitByProperty propLimit = new BucketLimitByProperty
                    {
                        BucketId = Convert.ToInt32(newBucketId),
                        PropertyId = item.PropertyId,
                        MaxDailyEarning = item.MaxDailyEarning,
                        MaxBalanceAllowed = 1
                    };
                    propLimitList.Add(propLimit);
                });
                eBucketLimits.BucketLimit = universalLimit;
                eBucketLimits.PropertyLimits = propLimitList;
                result = BucketApiHandler.ApiAccess.CreateBucketLimits(eBucketLimits);
            }
            catch (Exception ex)
            {
                lblEBucketLimitsMsg.Text = "Error, see log for more details";
                lblEBucketLimitsMsg.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return result;
        }

        private long SaveCopiedBucketTierData(long newBucketId, long existingBucketId)
        {
            long result = 0;
            List<Ati.Buckets.Models.BO.BucketStore.BucketTier> tierLimitList = new List<Ati.Buckets.Models.BO.BucketStore.BucketTier>();
            var eBucketTierInfo = new BucketTierInfo { BucketId = Convert.ToInt32(newBucketId) };
            try
            {
                DisplayBucketTierLimits(existingBucketId);
                List<EBTierLimit> list = AllTierLimits.FindAll(x => x.TierName != "");
                list.ForEach(item =>
                {
                    Ati.Buckets.Models.BO.BucketStore.BucketTier tierLimit = new Ati.Buckets.Models.BO.BucketStore.BucketTier
                    {
                        BucketTierId = newBucketId,
                        TierID = item.TierID,
                        MaxBalance = item.MaxBalance,
                        MaxDailyRedemption = item.MaxDailyRedemption,
                        MaxSingleTransRedemption = item.MaxSingleTransRedemption,
                        TierBasedEarningLimit = item.TierBasedEarningLimit,
                        DailyEarningCap = item.DailyEarningCap
                    };
                    tierLimitList.Add(tierLimit);
                });
                eBucketTierInfo.BucketTiers = tierLimitList;
                result = BucketApiHandler.ApiAccess.CreateBucketTier(eBucketTierInfo);
            }
            catch (Exception ex)
            {
                lblEBucketLimitsMsg.Text = "Error, see log for more details";
                lblEBucketLimitsMsg.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return result;
        }

        protected void AddPropLimit_Click(object sender, EventArgs e)
        {
            EBPropertyLimit propLimit = new EBPropertyLimit();
            long.TryParse(ddlEBProperty.SelectedValue, out var propertyId);
            propLimit.PropertyId = propertyId;
            propLimit.PropertyName = ddlEBProperty.SelectedItem.Text;
            int.TryParse(txtEBMaxBalance.Text, out var maxBalance);
            int.TryParse(txtPropertyMaxEarnPerDay.Text, out var maxEarnPerDay);
            if (!this.IsValidMaxEarnBalance(maxBalance, maxEarnPerDay))
            {
                return;
            }
            propLimit.MaxDailyEarning = maxEarnPerDay;
            propLimit.BucketId = Convert.ToInt32(EBucketDefinition.BucketValue);
            List<EBPropertyLimit> list = AllPropertyLimits == null ? new List<EBPropertyLimit>() : AllPropertyLimits;
            if (list != null && list.Count(x => x.PropertyId == propLimit.PropertyId) > 0)
            {
                list.Remove(list.Find(x => x.PropertyId == propLimit.PropertyId));
            }
            list.Insert(0, propLimit);
            AllPropertyLimits = list;
            BindPropertyLimitsGridView();
            EnableDisablePropControls(true);
            lblEBucketLimitsMsg.Text = "Please save the changes";
            lblEBucketLimitsMsg.ForeColor = System.Drawing.Color.Red;
        }

        protected void ddlEBucketTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvEBTierLimits.Rows)
            {
                if (row.Cells[0].Text == ((DropDownList)sender).SelectedItem.Text)
                {
                    SelectTierLimit(row.RowIndex);
                    gvEBTierLimits.SelectedIndex = row.RowIndex;
                    return;
                }
            }
            txtEBTierMaxBal.Text = "0";
            txtEBTierEarningLimit.Text = "0";
            txtEBTierMaxEarn.Text = "0";
        }

        protected void ddlEBProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in gvPropertyLimits.Rows)
            {
                if (row.Cells[0].Text == ((DropDownList)sender).SelectedItem.Text)
                {
                    SelectPropertyLimit(row.RowIndex);
                    gvPropertyLimits.SelectedIndex = row.RowIndex;
                    return;
                }
            }
            txtPropertyMaxEarnPerDay.Text = "0";
        }

        protected void chkEBProperyLimit_CheckedChanged(object sender, EventArgs e)
        {
            gvPropertyLimits.Style.Add("opacity", "1");
            pnlPropertyLimitsTitle.Enabled = true;
            gvPropertyLimits.Enabled = true;

            EnableDisablePropControls(chkEBProperyLimit.Checked && !(DeletedPropertyRows != null && DeletedPropertyRows.Count() > 0));
            if (!chkEBProperyLimit.Checked)
            {
                gvPropertyLimits.Style.Add("opacity", ".2");
                pnlPropertyLimitsTitle.Enabled = false;
                gvPropertyLimits.Enabled = false;
            }
        }

        protected void btnEBPropCancel_Yes_Click(object sender, EventArgs e)
        {
            wdgConfirmPropCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            ResetExtendedBucketLimits();
            DisplayBucketPropertyLimits(Convert.ToInt64(EBucketDefinition.BucketValue));
        }

        protected void btnEBPropCancel_No_Click(object sender, EventArgs e)
        {
            wdgConfirmPropCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        private void EnableDisableTierControls(bool val)
        {
            ddlEBucketTier.Enabled = val;
            ddlEBucketTier.SelectedValue = "-1";
            txtEBTierMaxBal.Enabled = val;
            txtEBTierMaxBal.Text = "0";
            txtEBTierEarningLimit.Enabled = val;
            txtEBTierEarningLimit.Text = "0";
            txtEBTierMaxEarn.Enabled = val;
            txtEBTierMaxEarn.Text = "0";
            btnAddTierLimit.Enabled = val;
        }

        private void EnableDisablePropControls(bool val)
        {
            if (chkEBProperyLimit.Checked == false)
            {
                val = false;
            }
            lblEBProperty.Enabled = val;
            lblEBPropertyImp.Enabled = val;
            ddlEBProperty.Enabled = val;
            ddlEBProperty.SelectedValue = "-1";
            lblPropertyMaxEarnPerDay.Enabled = val;
            lblPropertyMaxEarnPerDayImp.Enabled = val;
            txtPropertyMaxEarnPerDay.Enabled = val;
            txtPropertyMaxEarnPerDay.Text = "0";
            btnAddPropLimit.Enabled = val;
        }

        private bool IsValidDate()
        {
            try
            {
                if (!DateTime.TryParse($"{Convert.ToDateTime(txtEarningStartDate.Text) + DateTime.Parse(txtEarningStartTime.Text).TimeOfDay}", out var earningStartDate))
                {
                    lblEBMessage.Text = "Earning Start Date/Time is not in correct format.";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return true;
                }
                if (!DateTime.TryParse($"{Convert.ToDateTime(txtRedemptionStartDate.Text) + DateTime.Parse(txtRedemptionStartTime.Text).TimeOfDay}", out var redStartDate))
                {
                    lblEBMessage.Text = "Redemption Start Date/Time is not in correct format.";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return true;
                }

                if ((BucketInfoViewState == null || IsCopySave) && DateTime.Compare(earningStartDate, DateTime.Now.Date) < 0)
                {
                    lblEBMessage.Text = "Please select future Earning start date.";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return true;
                }

                if ((BucketInfoViewState == null || IsCopySave) && DateTime.Compare(redStartDate, DateTime.Now.Date) < 0)
                {
                    lblEBMessage.Text = "Please select future Redemption start date.";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return true;
                }

                if (BucketInfoViewState != null && BucketInfoViewState.ID > 0 && DateTime.Compare(Convert.ToDateTime(BucketInfoViewState.EarningBeginDateTime), earningStartDate) != 0 && DateTime.Compare(earningStartDate, DateTime.Now.Date) < 0)
                {
                    lblEBMessage.Text = "Please select future Earning start date.";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return true;
                }

                if (BucketInfoViewState != null && BucketInfoViewState.ID > 0 && DateTime.Compare(Convert.ToDateTime(BucketInfoViewState.RedeemBeginDateTime), redStartDate) != 0 && DateTime.Compare(redStartDate, DateTime.Now.Date) < 0)
                {
                    lblEBMessage.Text = "Please select future Redemption start date.";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return true;
                }

                if (!chkPointInTime.Checked && DateTime.Compare(redStartDate, earningStartDate) < 0)
                {
                    lblEBMessage.Text = "Redemption start date should be greater than or equal to earning start date.";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return true;
                }

                DateTime redEndDate = DateTime.MinValue;
                DateTime earningEndDate = DateTime.MinValue;
                if (rbEarningPeriod.SelectedValue == "1" && !chkPointInTime.Checked)
                {
                    if (!DateTime.TryParse($"{Convert.ToDateTime(txtEarningEndDate.Text) + DateTime.Parse(txtEarningEndTime.Text).TimeOfDay}", out earningEndDate))
                    {
                        lblEBMessage.Text = "Earning End Date is not in correct format.";
                        lblEBMessage.ForeColor = System.Drawing.Color.Red;
                        return true;
                    }
                    if (DateTime.Compare(earningStartDate, earningEndDate) >= 0)
                    {
                        lblEBMessage.Text = "Earning End Date must be greater than Earning Start Date.";
                        lblEBMessage.ForeColor = System.Drawing.Color.Red;
                        return true;
                    }
                    if (DateTime.Compare(earningEndDate, DateTime.Now.Date) < 0)
                    {
                        lblEBMessage.Text = "Please select future Earning end date.";
                        lblEBMessage.ForeColor = System.Drawing.Color.Red;
                        return true;
                    }
                }
                if (rbRedemptionPeriod.SelectedValue == "1")
                {
                    if (!DateTime.TryParse($"{Convert.ToDateTime(txtRedemptionEndDate.Text) + DateTime.Parse(txtRedemptionEndTime.Text).TimeOfDay}", out redEndDate))
                    {
                        lblEBMessage.Text = "Redemption End Date is not in correct format.";
                        lblEBMessage.ForeColor = System.Drawing.Color.Red;
                        return true;
                    }
                    if (DateTime.Compare(redStartDate, redEndDate) >= 0)
                    {
                        lblEBMessage.Text = "Redemption End Date must be greater than Redemption Start Date.";
                        lblEBMessage.ForeColor = System.Drawing.Color.Red;
                        return true;
                    }
                    if (DateTime.Compare(redEndDate, DateTime.Now.Date) < 0)
                    {
                        lblEBMessage.Text = "Please select future Redemption end date.";
                        lblEBMessage.ForeColor = System.Drawing.Color.Red;
                        return true;
                    }

                    if ((earningEndDate != DateTime.MinValue && redEndDate != DateTime.MinValue)
                        && (DateTime.Compare(redEndDate, earningEndDate) < 0))
                    {
                        lblEBMessage.Text = "Earning End Date must be less than or equal to Redemption End Date.";
                        lblEBMessage.ForeColor = System.Drawing.Color.Red;
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                lblEBMessage.Text = "Start Date/End Date is not valid";
                lblEBMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return true;
            }
        }

        private bool IsRequiredText(TextBox tb, string Msg)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                lblEBMessage.Text = $"{Msg} is required";
                lblEBMessage.ForeColor = System.Drawing.Color.Red;
                return true;
            }
            return false;
        }

        private void ClearValidations(List<TextBox> tbList)
        {
            tbList.ForEach(tb =>
            {
                tb.RemoveCssClass("error-box");
            });
        }

        private bool IsRequiredTierField(TextBox tb, string Msg)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                lblEBucketTierMessage.Text = Msg + " is required";
                lblEBucketTierMessage.ForeColor = System.Drawing.Color.Red;
                tb.AddCssClass("error-box");
                return true;
            }
            tb.RemoveCssClass("error-box");
            return false;
        }

        private bool IsRequiredBucketLimitField(TextBox tb, string Msg)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                lblEBucketLimitsMsg.Text = Msg + " is required";
                lblEBucketLimitsMsg.ForeColor = System.Drawing.Color.Red;
                tb.AddCssClass("error-box");
                return true;
            }
            tb.RemoveCssClass("error-box");
            return false;
        }

        private bool ValidExtendedBucket()
        {
            ClearValidations(new List<TextBox> { txtEBucketName, txtEarningStartDate, txtEarningStartTime, txtRedemptionStartDate, txtRedemptionStartTime, txtEarningEndDate, txtEarningEndTime, txtRedemptionEndDate, txtRedemptionEndTime });
            if (IsRequiredText(txtEBucketName, "Bucket Name")) return false;
            if (IsRequiredText(txtEarningStartDate, "Earning Start Date")) return false;
            if (IsRequiredText(txtRedemptionStartDate, "Redemption Start Date")) return false;

            //Gives validation message if, already any bucket is marked as redeemable
            if (chkRdmableAtEGM.Checked)
            {
                var currentDefaultPropertyTime = GetCurrentPropertyTime();
                long currentBucketId = BucketInfoViewState?.ID ?? 0;
                var existingEgmBucket = BucketApiHandler.ApiAccess.GetAllExtendedBuckets(true)
                    .FirstOrDefault(x => x.IsRedeemableAtEGM
                                      && !x.IsFreeplay
                                      && x.IsActive
                                      && (x.RedeemEndDateTime == null || x.RedeemEndDateTime > currentDefaultPropertyTime)
                                      && x.ID != currentBucketId);
                if (existingEgmBucket != null)
                {
                    lblEBMessage.Text = string.Format(Localize("EGMRedeemableBucketAlreadyExistsMessage"), existingEgmBucket.Name);
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }

            //Seeded Bucket Tier Cases
            if (txtEBucketName.Text.Trim().Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCultureIgnoreCase))
            {
                if (BucketInfoCollection != null && BucketInfoCollection.Any(x => x.Name.Equals(txtEBucketName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase)))
                {
                    if (BucketInfoViewState != null
                        && BucketInfoViewState.Name != null
                        && BucketInfoViewState.Name.Equals(txtEBucketName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase)
                        && !BucketInfoViewState.ID.Equals(0))
                    {
                        return true;
                    }

                    lblEBMessage.Text = "Tier Points Bucket already exists.";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }
            //Seeded Univarsal Promo Cases
            if (txtEBucketName.Text.Trim().Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCultureIgnoreCase))
            {
                if (BucketInfoCollection != null && BucketInfoCollection.Any(x => x.Name.ToUpper().Equals(txtEBucketName.Text.Trim().ToUpper())))
                {
                    if (BucketInfoViewState != null
                        && BucketInfoViewState.Name != null
                        && BucketInfoViewState.Name.Equals(txtEBucketName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase)
                        && !BucketInfoViewState.ID.Equals(0))
                    {
                        return true;
                    }

                    lblEBMessage.Text = "Universal Promo Bucket already exists.";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }
            if (Convert.ToInt16(rblEBucketType.SelectedValue) == 1)
            {
                if (dllFactorCurrency.SelectedValue == "0" || !Decimal.TryParse(txtFactor.Text ?? string.Empty, out decimal rate))
                {
                    lblEBMessage.Text = Localize("ConversionValidationMessage");
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }
            else if (Convert.ToInt16(rblEBucketType.SelectedValue) == 2)
            {
                if (ddlEBucketCurrency.SelectedValue == "0")
                {
                    lblEBMessage.Text = "Currency is required";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }
            if (Convert.ToInt16(rbEarningPeriod.SelectedValue) == 1)
            {
                if (IsRequiredText(txtEarningEndDate, "Earning End Date")) return false;
            }
            if (Convert.ToInt16(rbRedemptionPeriod.SelectedValue) == 1)
            {
                if (IsRequiredText(txtRedemptionEndDate, "Redemption End Date")) return false;
            }

            if (IsValidDate()) return false;
            if (lstBucket.SelectedItem == null || (lstBucket.SelectedItem != null && lstBucket.SelectedItem.Text != txtEBucketName.Text))
            {
                var allBuckets = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                if (allBuckets.Exists(x => x.Name.Trim().Equals(txtEBucketName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase)))
                {
                    lblEBMessage.Text = "Bucket Name already exists";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }
            List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();

            //Bug 509582: User should not be able to create any bucket with same name as any available Bucket view's display name.
            if (lstBucket.SelectedItem == null || (lstBucket.SelectedItem != null && lstBucket.SelectedItem.Text != txtEBucketName.Text))
            {
                if (extendedBucketViewList.Exists(x => x.Name.Trim().Equals(txtEBucketName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase)) ||
                    extendedBucketViewList.Exists(x => x.DisplayName.Trim().Equals(txtEBucketName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase)) ||
                    extendedBucketViewList.Exists(x => x.XmlName.Trim().Equals(txtEBucketName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase)))
                {
                    lblEBMessage.Text = "Bucket or Bucket view with the same name already exists.";
                    lblEBMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            }

            return true;
        }

        private bool ValidExtendedBucketTier()
        {
            ClearValidations(new List<TextBox> { txtEBTierEarningLimit, txtEBTierMaxBal, txtEBTierMaxEarn });
            if (IsRequiredTierField(txtEBTierEarningLimit, "Tier Based Earning Limit")) return false;
            if (IsRequiredTierField(txtEBTierMaxBal, "Max Balance")) return false;
            if (IsRequiredTierField(txtEBTierMaxEarn, "Daily Earning Cap")) return false;
            return true;
        }

        private void AddOrUpdateExtendedBucket(BucketInfo ebucket, long existingBucketId = -1)
        {
            try
            {
                long newBucketId;
                if (ebucket.ID <= 0)
                {
                    ebucket.InsertedBy = (int)BucketApiHandler.SessionUserId;
                    newBucketId = BucketApiHandler.ApiAccess.CreateBucket(ebucket);
                }
                else
                {
                    ebucket.UpdatedBy = (int)BucketApiHandler.SessionUserId;
                    BucketApiHandler.ApiAccess.UpdateBucket(ebucket);
                    newBucketId = ebucket.ID;
                }

                ResetExtendedBucket();
                lstBucket.ClearSelection();
                lblEBMessage.ForeColor = System.Drawing.Color.Green;
                ddlStatus.SelectedValue = "All";
                SearchBucket();
                lstBucket.SelectedValue = "E" + newBucketId;
                lstBucket_SelectedIndexChanged(null, null);
                lblEBMessage.Text = "Extended Bucket Saved";
                if (EBucketDefinition != null)
                {
                    if (IsCopySave)
                    {
                        if (SaveCopiedBucketLimitData(newBucketId, existingBucketId).Equals("0"))
                        {
                            lblEBMessage.Text = "Error, see log for more details";
                            lblEBMessage.ForeColor = System.Drawing.Color.Red;
                        }
                        if (SaveCopiedBucketTierData(newBucketId, existingBucketId).Equals("0"))
                        {
                            lblEBMessage.Text = "Error, see log for more details";
                            lblEBMessage.ForeColor = System.Drawing.Color.Red;
                        }
                        ExistingBucketID = 0;
                        IsCopySave = false;
                    }
                    ResetExtendedBucketLimits();
                    //ResetExtendedButtonTab();
                    //btnEBLimits.AddCssClass("bg-color");
                    pnlBucketList.Visible = true;
                    pnlExtendedBucketTierTab.Visible = false;
                    pnlExtendedBucketTab.Visible = false;
                    pnlExtendedBucketLimitsTab.Visible = true;
                    BindEProperty();
                    gvPropertyLimits.DataSource = null;
                    DisplayBucketPropertyLimits(Convert.ToInt64(EBucketDefinition.BucketValue));
                }
            }
            catch (Exception ex)
            {
                lblEBMessage.Text = "Error, see log for more details";
                lblEBMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void ResetExtendedBucket()
        {
            Session[PLAYER_FUNCTION] = null;
            hidBucketPristine.Value = "true";
            lblEBMessage.Text = string.Empty;
            txtEBucketName.Text = string.Empty;
            txtEBucketDesc.Text = string.Empty;
            txtEBucketPrecision.Text = string.Empty;
            rblEBucketType.SelectedValue = "1";
            ddlEBucketCurrency.Enabled = false;
            ddlEBucketCurrency.ClearSelection();
            dllFactorCurrency.Enabled = false;
            dllFactorCurrency.ClearSelection();
            txtFactor.Text = string.Empty;
            lblEBStatus.Text = Localize("Status_NotStarted");
            lblEBStatus.ForeColor = System.Drawing.Color.Black;
            //imgEBStatus.ForeColor = System.Drawing.Color.Black;
            EBucketDefinition = null;
            btnCopyEBucket.Visible = false;
            btnDeleteEBucket.Visible = false;
            txtEarningStartDate.Text = string.Empty;
            txtEarningStartTime.Text = string.Empty;
            txtEarningEndDate.Text = string.Empty;
            txtEarningEndTime.Text = string.Empty;
            txtRedemptionStartDate.Text = string.Empty;
            txtRedemptionStartTime.Text = string.Empty;
            txtRedemptionEndDate.Text = string.Empty;
            txtRedemptionEndTime.Text = string.Empty;
            chkAllwNgtve.Checked = false;
            chkCompItm.Checked = false;
            chkVsblToPlyrs.Checked = false;
            chkCnsolidated.Checked = false;
            chkExclusiveBckt.Checked = false;
            chkFnctnlAthrztn.Checked = false;
            chkRdmableAtEGM.Checked = false;
            chkPointInTime.Checked = false;
            rbEarningPeriod.SelectedValue = "1";
            rbRedemptionPeriod.SelectedValue = "1";
            AllTierLimits = null;
            AllPropertyLimits = null;
            OldPropertyLimits = null;
            ClearValidations(new List<TextBox> { txtEBucketName, txtEarningStartDate, txtEarningStartTime, txtRedemptionStartDate, txtRedemptionStartTime, txtEarningEndDate, txtEarningEndTime, txtRedemptionEndDate, txtRedemptionEndTime });
            if (lblEBStatus.Text == "Inactive" && lstBucket.SelectedIndex != -1)
            {
                pnlEBucketDefinition.Enabled = false;
                btnSaveEBucket.Visible = false;
            }
            else
            {
                pnlEBucketDefinition.Enabled = true;
                btnSaveEBucket.Visible = true;
            }
            if (chkAllwNgtve.Checked)
            {
                spnLablMxNgtvBlnce.Attributes.CssStyle.Remove("opacity");
                txtMaxNegativeBalance.Attributes.CssStyle.Remove("opacity");
                txtMaxNegativeBalance.Enabled = true;
            }
            else
            {
                spnLablMxNgtvBlnce.Attributes.CssStyle.Add("opacity", "0.5");
                txtMaxNegativeBalance.Attributes.CssStyle.Add("opacity", "0.5");
                txtMaxNegativeBalance.Enabled = false;
            }
            EnableBuckets();
            ApplyEgmRedeemableAvailability();
        }

        private BucketInfo SetExtendedBucketModel()
        {
            BucketInfoViewState = BucketInfoViewState ?? new BucketInfo();
            if (BucketInfoViewState.IsTierPoints)
            {
                BucketInfoViewState.BalanceUsage = "CPF";
            }
            else if (BucketInfoViewState.IsFreeplay)
            {
                BucketInfoViewState.BalanceUsage = "Expiry";
            }
            else
            {
                BucketInfoViewState.BalanceUsage = rblCnsumptnLgc.SelectedValue.Equals("0") ? "CPF" : "FIFO";
            }
            BucketInfoViewState.IsRedeemableAtEGM = chkRdmableAtEGM.Checked;
            BucketInfoViewState.IsFunctionalAuthorization = chkFnctnlAthrztn.Checked;
            BucketInfoViewState.IsConsolidatedBucket = chkCnsolidated.Checked;
            BucketInfoViewState.IsCompBucket = chkCompItm.Checked;
            BucketInfoViewState.IsExclusiveBucket = chkExclusiveBckt.Checked;
            BucketInfoViewState.IsVisibleToPlayers = chkVsblToPlyrs.Checked;
            BucketInfoViewState.IsNegativeBalanceAllowed = chkAllwNgtve.Checked;
            BucketInfoViewState.IsPointInTime = chkPointInTime.Checked;
            BucketInfoViewState.EarningBeginDateTime = DateTime.Parse(txtEarningStartDate.Text + " " + txtEarningStartTime.Text);

            BucketInfoViewState.EarningEndDateTime = null;
            if (Convert.ToInt16(rbEarningPeriod.SelectedValue) == 1)
            {
                BucketInfoViewState.EarningEndDateTime = DateTime.Parse(txtEarningEndDate.Text + " " + txtEarningEndTime.Text);
            }

            BucketInfoViewState.RedeemBeginDateTime = DateTime.Parse(txtRedemptionStartDate.Text + " " + txtRedemptionStartTime.Text);
            BucketInfoViewState.RedeemEndDateTime = null;
            if (Convert.ToInt16(rbRedemptionPeriod.SelectedValue) == 1)
            {
                BucketInfoViewState.RedeemEndDateTime = DateTime.Parse(txtRedemptionEndDate.Text + " " + txtRedemptionEndTime.Text);
            }
            BucketInfoViewState.IsActive = true;
            BucketInfoViewState.DataPrecision = string.IsNullOrWhiteSpace(txtEBucketPrecision.Text) ? (short)0 : Convert.ToInt16(txtEBucketPrecision.Text);
            BucketInfoViewState.CurrencyID = Convert.ToInt16(rblEBucketType.SelectedItem.Value) == 1 ? (short)0 : Convert.ToInt16(ddlEBucketCurrency.SelectedValue);

            BucketInfoViewState.Description = txtEBucketDesc.Text;
            BucketInfoViewState.Name = txtEBucketName.Text;
            BucketInfoViewState.TypeID = Convert.ToInt16(rblEBucketType.SelectedItem.Value);
            BucketInfoViewState.ID = EBucketDefinition == null ? -1 : BucketInfoViewState.ID;

            if (rblEBucketType.SelectedValue.Equals("1"))
            {
                if (!short.TryParse(dllFactorCurrency.SelectedValue, out short currencyConversionId) || currencyConversionId == 0)
                {
                    BucketInfoViewState.ConversionCurrencyId = null;
                }
                else
                {
                    BucketInfoViewState.ConversionCurrencyId = currencyConversionId;
                }

                if (decimal.TryParse(txtFactor.Text, out decimal conversionRate))
                {
                    BucketInfoViewState.ConversionRate = conversionRate;
                }
                else
                {
                    BucketInfoViewState.ConversionRate = null;
                }
            }
            else
            {
                BucketInfoViewState.ConversionCurrencyId = null;
                BucketInfoViewState.ConversionRate = null;
            }

            return BucketInfoViewState;
        }

        private void ResetExtendedBucketTier()
        {
            hidTierPristine.Value = "true";
            ClearValidations(new List<TextBox> { txtEBTierEarningLimit, txtEBTierMaxBal, txtEBTierMaxEarn });
            EnableDisableTierControls(true);
            lblEBucketTierMessage.Text = "";
            if (lblEBStatus.Text == "Inactive" && lstBucket.SelectedIndex != -1)
            {
                pnlExtendedBucketTierTab.Enabled = false;
                btnEBTierSave.Visible = false;
            }
            else
            {
                pnlExtendedBucketTierTab.Enabled = true;
                btnEBTierSave.Visible = true;
            }
        }

        private SearchBucket EBucketDefinition
        {
            get => (SearchBucket)ViewState["EBucketDefinition"];
            set => ViewState["EBucketDefinition"] = value;
        }

        private void DisplayExtendedBucket(int extBucketId)
        {
            try
            {
                BucketInfoViewState = BucketApiHandler.ApiAccess.GetBucketById(extBucketId, true);
                btnCopyEBucket.Visible = true;
                btnCopyEBucket.Enabled = true;
                btnSaveEBucket.Enabled = false;
                btnSaveEBucket.Visible = false;
                btnDeleteEBucket.Enabled = false;
                btnDeleteEBucket.Visible = false;
                if (BucketInfoViewState.IsActive)
                {
                    btnSaveEBucket.Enabled = true;
                    btnSaveEBucket.Visible = true;
                    btnDeleteEBucket.Visible = true;
                    btnDeleteEBucket.Enabled = true;
                };
                SearchBucket bucket = new SearchBucket
                {
                    BucketName = BucketInfoViewState.Name,
                    BucketValue = BucketInfoViewState.ID.ToString()
                };
                EBucketDefinition = bucket;
                SetExtendedBucket(BucketInfoViewState);
                if (lblEBStatus.Text == "Inactive" && lstBucket.SelectedIndex != -1)
                {
                    pnlEBucketDefinition.Enabled = false;
                    btnSaveEBucket.Visible = false;
                }
                else
                {
                    pnlEBucketDefinition.Enabled = true;
                    btnSaveEBucket.Visible = true;
                }
                //Seeded Bucket Tier or Univarsal Promo Cases
                if (BucketInfoViewState.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCultureIgnoreCase) ||
                   BucketInfoViewState.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCultureIgnoreCase))
                {
                    IsSeededBucket = true;
                    EnableDisableForSeededBucket(false, IsSeededBucket, BucketInfoViewState.Name);
                }
                if (BucketInfoViewState.IsPointInTime)
                {
                    chkPointInTimeValidation(false);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void EnableDisableForSeededBucket(bool isEnable, bool isSeeded, string whichSeeded = "null")
        {
            if (isSeeded)
            {
                txtEBucketName.Enabled = isEnable;
                rblEBucketType.Enabled = isEnable;
                txtEBucketDesc.Enabled = isEnable;
                txtEBucketPrecision.Enabled = isEnable;
                rbEarningPeriod.Enabled = isEnable;
                pnlEarningTimePeriod.Enabled = isEnable;
                rbRedemptionPeriod.Enabled = isEnable;
                pnlRedemptionTimePeriod.Enabled = isEnable;
                btnCancelEBucket.Enabled = isEnable;
                btnCopyEBucket.Visible = isEnable;
                btnDeleteEBucket.Visible = isEnable;
                chkAllwNgtve.Enabled = isEnable;
                chkCompItm.Enabled = isEnable;
                chkVsblToPlyrs.Enabled = isEnable;
                chkCnsolidated.Enabled = isEnable;
                chkExclusiveBckt.Enabled = isEnable;
                chkFnctnlAthrztn.Enabled = !isEnable;
                chkRdmableAtEGM.Enabled = isEnable;
                rblCnsumptnLgc.ClearSelection();
                pnlRdoBtn.Enabled = isEnable;
                ddlEBucketCurrency.Enabled = isEnable;
                txtFactor.Enabled = dllFactorCurrency.Enabled = pnlConversionPanel.Enabled = isEnable;
            }
            else
            {
                txtEBucketName.Enabled = isEnable;
                rblEBucketType.Enabled = isEnable;
                txtEBucketDesc.Enabled = isEnable;
                ddlEBucketCurrency.Enabled = isEnable;
                pnlConversionPanel.Enabled = !isEnable;
                txtEBucketPrecision.Enabled = isEnable;
                rbEarningPeriod.Enabled = isEnable;
                pnlEarningTimePeriod.Enabled = isEnable;
                rbRedemptionPeriod.Enabled = isEnable;
                pnlRedemptionTimePeriod.Enabled = isEnable;
                btnCancelEBucket.Enabled = isEnable;
                btnCopyEBucket.Visible = isEnable;
                btnDeleteEBucket.Visible = isEnable;
                chkAllwNgtve.Enabled = isEnable;
                chkCompItm.Enabled = isEnable;
                chkVsblToPlyrs.Enabled = isEnable;
                chkCnsolidated.Enabled = isEnable;
                chkExclusiveBckt.Enabled = isEnable;
                chkFnctnlAthrztn.Enabled = isEnable;
                chkRdmableAtEGM.Enabled = isEnable;
                rblCnsumptnLgc.SelectedIndex = 0;
                pnlRdoBtn.Enabled = isEnable;
                chkPointInTime.Enabled = !chkCnsolidated.Checked;
            }
        }

        private void ShowStatusColor()
        {
            switch (lblEBStatus.Text)
            {
                case "Active":
                    {
                        lblEBStatus.ForeColor = System.Drawing.Color.Green;
                        //imgEBStatus.ForeColor = System.Drawing.Color.Green;
                        break;
                    }
                case "Expired":
                case "Inactive":
                    {
                        lblEBStatus.ForeColor = System.Drawing.Color.Red;
                        //imgEBStatus.ForeColor = System.Drawing.Color.Red;
                        break;
                    }
                case "Not started":
                    {
                        lblEBStatus.ForeColor = System.Drawing.Color.Black;
                        //imgEBStatus.ForeColor = System.Drawing.Color.Black;
                        break;
                    }
            }
        }

        private DateTime GetCurrentPropertyTime()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);
            return TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propID);
        }

        private void ApplyEgmRedeemableAvailability()
        {
            
            if (IsCopySave)
            {
                return;
            }

            if (!chkRdmableAtEGM.Enabled || chkRdmableAtEGM.Checked)
            {
                return;
            }

            long currentBucketId = BucketInfoViewState?.ID ?? 0;
            var currentDefaultPropertyTime = GetCurrentPropertyTime();
            bool anotherEgmBucketExists = BucketApiHandler.ApiAccess.GetAllExtendedBuckets(true)
                .Any(x => x.IsRedeemableAtEGM
                       && !x.IsFreeplay
                       && x.IsActive
                       && (x.RedeemEndDateTime == null || x.RedeemEndDateTime > currentDefaultPropertyTime)
                       && x.ID != currentBucketId);

            if (anotherEgmBucketExists)
            {
                chkRdmableAtEGM.Checked = false;
                chkRdmableAtEGM.Enabled = false;
            }
        }

        private string GetStatus(Ati.Buckets.Models.BO.BucketStore.BucketInfo ebucket)
        {
            var currentDefaultPropertyTime = GetCurrentPropertyTime();

            if (!ebucket.IsActive)
            {
                return "Inactive";
            }
            if ((ebucket.EarningEndDateTime != null || Convert.ToDateTime(ebucket.EarningEndDateTime) != DateTime.MinValue)
                && (ebucket.RedeemEndDateTime != null || Convert.ToDateTime(ebucket.RedeemEndDateTime) != DateTime.MinValue)
                && Convert.ToDateTime(ebucket.EarningEndDateTime) < currentDefaultPropertyTime
                && Convert.ToDateTime(ebucket.RedeemEndDateTime) < currentDefaultPropertyTime)
            {
                return "Expired";
            }
            if (ebucket.EarningBeginDateTime > currentDefaultPropertyTime)
            {
                return Localize("Status_NotStarted");
            }
            if (ebucket.EarningBeginDateTime <= currentDefaultPropertyTime)
            {
                return "Active";
            }
            else
                return "Not Started";
        }

        private void SetExtendedBucket(BucketInfo ebucket)
        {
            lblEBStatus.Text = GetStatus(ebucket);
            ShowStatusColor();
            txtEBucketName.Text = ebucket.Name;

            var isTypeIDExists = rblEBucketType.Items.FindByValue(ebucket.TypeID.ToString());
            if (isTypeIDExists != null)
            {
                rblEBucketType.SelectedValue = ebucket.TypeID.ToString();
            }
            txtEBucketDesc.Text = ebucket.Description;
            if (ebucket.TypeID == 1)
            {
                ddlEBucketCurrency.Enabled = false;
                ddlEBucketCurrency.SelectedValue = "0";
                pnlConversionPanel.Enabled = true;
                dllFactorCurrency.SelectedValue = ebucket.ConversionCurrencyId?.ToString();
                txtFactor.Text = ebucket.ConversionRate?.ToString();
            }
            else
            {
                ddlEBucketCurrency.SelectedValue = Convert.ToString(ebucket.CurrencyID);
                pnlConversionPanel.Enabled = false;
                dllFactorCurrency.SelectedValue = "0";
                txtFactor.Text = string.Empty;
            }


            rblCnsumptnLgc.SelectedValue = string.IsNullOrEmpty(ebucket.BalanceUsage) ? "0" : (ebucket.BalanceUsage.Equals("CPF", StringComparison.InvariantCultureIgnoreCase) ? "0" : "1");

            txtEBucketPrecision.Text = ebucket.DataPrecision.ToString();

            txtEarningStartDate.Text = ebucket.EarningBeginDateTime.ToString("d", new CultureInfo(hidDateFormat.Value));
            txtEarningStartTime.Text = ebucket.EarningBeginDateTime.ToString(TimeFormat);

            chkAllwNgtve.Checked = ebucket.IsNegativeBalanceAllowed;
            chkCompItm.Checked = ebucket.IsCompBucket;
            chkVsblToPlyrs.Checked = ebucket.IsVisibleToPlayers;
            chkCnsolidated.Checked = ebucket.IsConsolidatedBucket;
            chkExclusiveBckt.Checked = ebucket.IsExclusiveBucket;
            chkFnctnlAthrztn.Checked = ebucket.IsFunctionalAuthorization;
            chkRdmableAtEGM.Checked = ebucket.IsRedeemableAtEGM;
            chkPointInTime.Checked = ebucket.IsPointInTime;


            if (ebucket.EarningEndDateTime != null)
            {
                txtEarningEndDate.Text = ebucket.EarningEndDateTime.Value.ToString("d", new CultureInfo(hidDateFormat.Value));
                txtEarningEndTime.Text = ebucket.EarningEndDateTime.Value.ToString(TimeFormat);
                rbEarningPeriod.SelectedValue = "1";
            }
            else
            {
                rbEarningPeriod.SelectedValue = "0";
                txtEarningEndDate.Enabled = (Convert.ToInt16(rbEarningPeriod.SelectedValue) == 1);
                txtEarningEndTime.Enabled = (Convert.ToInt16(rbEarningPeriod.SelectedValue) == 1);
                txtEarningEndDate.Text = string.Empty;
                txtEarningEndTime.Text = string.Empty;
            }

            txtRedemptionStartDate.Text = ebucket.RedeemBeginDateTime.ToString("d", new CultureInfo(hidDateFormat.Value));
            txtRedemptionStartTime.Text = ebucket.RedeemBeginDateTime.ToString(TimeFormat);

            if (ebucket.RedeemEndDateTime != null)
            {
                txtRedemptionEndDate.Text = ebucket.RedeemEndDateTime.Value.ToString("d", new CultureInfo(hidDateFormat.Value));
                txtRedemptionEndTime.Text = ebucket.RedeemEndDateTime.Value.ToString(TimeFormat);
                rbRedemptionPeriod.SelectedValue = "1";
            }
            else
            {
                rbRedemptionPeriod.SelectedValue = "0";
                txtRedemptionEndDate.Enabled = (Convert.ToInt16(rbRedemptionPeriod.SelectedValue) == 1);
                txtRedemptionEndTime.Enabled = (Convert.ToInt16(rbRedemptionPeriod.SelectedValue) == 1);
                txtRedemptionEndDate.Text = string.Empty;
                txtRedemptionEndTime.Text = string.Empty;
            }
            EnableDisableEarningOnGoing();
            EnableDisableRedemptionOnGoing();
            EnableDisableCurrencyDdl();

            if (!ebucket.IsNegativeBalanceAllowed)
            {
                spnLablMxNgtvBlnce.Attributes.CssStyle.Add("opacity", "0.5");
                txtMaxNegativeBalance.Attributes.CssStyle.Add("opacity", "0.5");
                txtMaxNegativeBalance.Enabled = false;
            }
            else
            {
                spnLablMxNgtvBlnce.Attributes.CssStyle.Remove("opacity");
                txtMaxNegativeBalance.Attributes.CssStyle.Remove("opacity");
                txtMaxNegativeBalance.Enabled = true;
            }

            if (!ebucket.ID.Equals(-1))
            {
                TransactionConsolidatedExistOnBuckets(ebucket.IsTransactionExists, BucketInfoViewState.BucketViewInfos.Any(x => x.IsConsolidatedBucketView));
            }
            ApplyEgmRedeemableAvailability();
        }

        private void TransactionConsolidatedExistOnBuckets(bool isTransactionDone, bool bucketIsPartOFConsolidatedBV)
        {
            if (isTransactionDone)
            {
                txtEBucketName.Enabled = false;
                rblEBucketType.Enabled = false;
                txtEBucketDesc.Enabled = false;
                txtEBucketPrecision.Enabled = false;
                rbEarningPeriod.Enabled = false;
                rbRedemptionPeriod.Enabled = false;
                btnCancelEBucket.Enabled = false;
                btnDeleteEBucket.Visible = false;
                chkAllwNgtve.Enabled = false;
                chkCompItm.Enabled = false;
                chkVsblToPlyrs.Enabled = false;
                chkCnsolidated.Enabled = false;
                chkExclusiveBckt.Enabled = false;
                chkFnctnlAthrztn.Enabled = isTransactionDone;
                chkRdmableAtEGM.Enabled = false;
                pnlRdoBtn.Enabled = false;
                ddlEBucketCurrency.Enabled = false;
                pnlConversionPanel.Enabled = false;
                if (rbRedemptionPeriod.SelectedValue.Equals("1"))
                {
                    pnlRdmptnOnLmtdTimePrd.Enabled = false;
                    pnlRdmptnOnGngTimePrd.Enabled = true;
                    txtRedemptionEndDate.Enabled = true;
                    txtRedemptionEndTime.Enabled = true;
                }
                else
                {
                    pnlRdmptnOnLmtdTimePrd.Enabled = false;
                    pnlRdmptnOnGngTimePrd.Enabled = false;
                }

                if (rbEarningPeriod.SelectedValue.Equals("1"))
                {
                    pnlErngOnLmtdTimePrd.Enabled = false;
                    pnlErngOnGngTimePrd.Enabled = true;
                    txtEarningEndDate.Enabled = true;
                    txtEarningEndTime.Enabled = true;
                }
                else
                {
                    pnlErngOnLmtdTimePrd.Enabled = false;
                    pnlErngOnGngTimePrd.Enabled = false;
                }
            }
            else if (!isTransactionDone && bucketIsPartOFConsolidatedBV)
            {
                txtEBucketName.Enabled = isTransactionDone;
                rblEBucketType.Enabled = isTransactionDone;
                txtEBucketDesc.Enabled = isTransactionDone;
                txtEBucketPrecision.Enabled = isTransactionDone;
                btnCancelEBucket.Enabled = isTransactionDone;
                btnDeleteEBucket.Visible = true;
                chkAllwNgtve.Enabled = bucketIsPartOFConsolidatedBV;
                chkCompItm.Enabled = bucketIsPartOFConsolidatedBV;
                chkVsblToPlyrs.Enabled = isTransactionDone;
                chkCnsolidated.Enabled = isTransactionDone;
                chkExclusiveBckt.Enabled = isTransactionDone;
                chkFnctnlAthrztn.Enabled = bucketIsPartOFConsolidatedBV;
                chkRdmableAtEGM.Enabled = bucketIsPartOFConsolidatedBV;
                pnlRdoBtn.Enabled = isTransactionDone;
                ddlEBucketCurrency.Enabled = isTransactionDone;
                pnlConversionPanel.Enabled = isTransactionDone;

                ScriptManager.RegisterStartupScript(this.Page, GetType(), "DateTime", "ShowCurrentDateTime();", true);
                string getClientDateTime = string.Empty;
                if (!string.IsNullOrEmpty(hdnCurrentDate.Value))
                {
                    getClientDateTime = hdnCurrentDate.Value;
                }
                DateTime currentDate = Convert.ToDateTime(getClientDateTime);

                if (rbRedemptionPeriod.SelectedValue.Equals("1"))
                {
                    pnlRdmptnOnLmtdTimePrd.Enabled = BucketInfoViewState is object && (DateTime.Compare(BucketInfoViewState.RedeemBeginDateTime, currentDate)) >= 0;
                    rbRedemptionPeriod.Enabled = pnlRdmptnOnLmtdTimePrd.Enabled;
                    pnlRdmptnOnGngTimePrd.Enabled = true;
                    txtRedemptionEndDate.Enabled = true;
                    txtRedemptionEndTime.Enabled = true;
                }
                else
                {
                    pnlRdmptnOnLmtdTimePrd.Enabled = BucketInfoViewState is object && (DateTime.Compare(BucketInfoViewState.RedeemBeginDateTime, currentDate)) >= 0;
                    rbRedemptionPeriod.Enabled = pnlRdmptnOnLmtdTimePrd.Enabled;
                }

                if (rbEarningPeriod.SelectedValue.Equals("1"))
                {

                    pnlErngOnLmtdTimePrd.Enabled = BucketInfoViewState is object && (DateTime.Compare(BucketInfoViewState.EarningBeginDateTime, currentDate)) >= 0;
                    rbEarningPeriod.Enabled = pnlErngOnLmtdTimePrd.Enabled;
                    pnlErngOnGngTimePrd.Enabled = true;
                    txtEarningEndDate.Enabled = true;
                    txtEarningEndTime.Enabled = true;
                }
                else
                {
                    pnlErngOnLmtdTimePrd.Enabled = BucketInfoViewState is object && (DateTime.Compare(BucketInfoViewState.EarningBeginDateTime, currentDate)) >= 0;
                    rbEarningPeriod.Enabled = pnlErngOnLmtdTimePrd.Enabled;
                }

            }
            else
            {
                txtEBucketName.Enabled = true;
                rblEBucketType.Enabled = true;
                txtEBucketDesc.Enabled = true;
                txtEBucketPrecision.Enabled = true;
                rbEarningPeriod.Enabled = true;
                rbRedemptionPeriod.Enabled = true;
                btnCancelEBucket.Enabled = true;
                btnCopyEBucket.Visible = true;
                btnDeleteEBucket.Visible = true;
                chkAllwNgtve.Enabled = true;
                chkCompItm.Enabled = true;
                chkVsblToPlyrs.Enabled = true;
                chkCnsolidated.Enabled = true;
                chkExclusiveBckt.Enabled = true;
                chkFnctnlAthrztn.Enabled = true;
                chkRdmableAtEGM.Enabled = true;
                pnlRdoBtn.Enabled = true;
                pnlRedemptionTimePeriod.Enabled = true;
                pnlEarningTimePeriod.Enabled = true;

                EnableDisableCurrencyDdl();

                if (rbRedemptionPeriod.SelectedValue.Equals("1"))
                {
                    pnlRdmptnOnLmtdTimePrd.Enabled = true;
                    pnlRdmptnOnGngTimePrd.Enabled = true;
                    txtRedemptionEndDate.Enabled = true;
                    txtRedemptionEndTime.Enabled = true;
                }
                else
                {
                    pnlRdmptnOnLmtdTimePrd.Enabled = true;
                    pnlRdmptnOnGngTimePrd.Enabled = false;
                }

                if (rbEarningPeriod.SelectedValue.Equals("1"))
                {
                    pnlErngOnLmtdTimePrd.Enabled = true;
                    pnlErngOnGngTimePrd.Enabled = true;
                    txtEarningEndDate.Enabled = true;
                    txtEarningEndTime.Enabled = true;
                }
                else
                {
                    pnlErngOnLmtdTimePrd.Enabled = true;
                    pnlErngOnGngTimePrd.Enabled = false;
                }

            }

        }
        /// <summary>
        /// Binds the extended bucket tier.
        /// </summary>
        private void BindETier()
        {
            try
            {
                TierConfigManager tierConfigManager = new TierConfigManager();
                DataSet ds = tierConfigManager.GetTierConfigSliceDetals();

                if (ds.Tables.Count == 0) { return; }

                List<TierConfigInfo> tierConfigList = new List<TierConfigInfo>();
                foreach (DataRow tier in ds.Tables[0].Rows)
                {
                    var tierConfig = new TierConfigInfo
                    {
                        TierID = Convert.ToInt64(tier["TierID"]),
                        TierName = Convert.ToString(tier["TierName"]),
                        SortOrder = Convert.ToInt32(tier["SortOrder"])
                    };
                    tierConfigList.Add(tierConfig);
                }
                tierConfigList.Insert(0, new TierConfigInfo { TierID = -1, TierName = "-Select-" });
                TierConfigList = tierConfigList;
                ddlEBucketTier.DataSource = tierConfigList;
                ddlEBucketTier.DataTextField = "TierName";
                ddlEBucketTier.DataValueField = "TierID";
                ddlEBucketTier.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Binds the extended bucket property.
        /// </summary>
        private void BindEProperty()
        {
            try
            {
                ConfigurationPropertyManager objPropertyManager = new ConfigurationPropertyManager();
                var dsProperties = objPropertyManager.GetProperty(null, true);
                DataRow dr = dsProperties.Tables[0].NewRow();
                dr["PropertyID"] = "-1";
                dr["PropertyName"] = DefaultDropDownItem;
                dsProperties.Tables[0].Rows.InsertAt(dr, 0);

                ddlEBProperty.Items.Clear();
                ddlEBProperty.DataSource = dsProperties;
                ddlEBProperty.DataTextField = "PropertyName";
                ddlEBProperty.DataValueField = "PropertyID";
                ddlEBProperty.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void SetBucketPermissions()
        {
            try
            {
                if (!_objGroupPermission.ADDEDITBUCKET)
                {
                    pnlExtendedBucketTab.Enabled = false;
                    pnlEUniversalLimits.Enabled = false;
                    pnlEPropertyLimits1.Enabled = false;

                    pnlEBucketTierDefinition1.Enabled = false;

                    pnlEBLimitsCommands.Enabled = false;
                    pnlEBTierCommands.Enabled = false;
                    pnlEBCommands.Enabled = false;

                    btnAddExtendedBucket.Visible = false;
                    btnDeleteEBucket.Visible = false;

                }
                else if (_objGroupPermission.ADDEDITBUCKET)
                {
                    pnlExtendedBucketTab.Enabled = true;
                    pnlEUniversalLimits.Enabled = true;
                    pnlEPropertyLimits1.Enabled = true;

                    pnlEBucketTierDefinition1.Enabled = true;

                    pnlEBCommands.Enabled = true;
                    pnlEBLimitsCommands.Enabled = true;
                    pnlEBTierCommands.Enabled = true;

                    btnAddExtendedBucket.Visible = true;
                    btnDeleteEBucket.Visible = btnDeleteEBucket.Visible;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindBucketMasterInfo(Ati.Buckets.Models.BO.BucketStore.BucketLookup bucketLookUps)
        {
            try
            {
                if (bucketLookUps != null)
                {
                    var currencyList = new List<Currencies>() { new Currencies { CurrencyID = 0, CurrencyName = DefaultDropDownItem } };
                    var settingCurrencyList = bucketLookUps.Currencies.ToList().OrderBy(x => x.CurrencyName).ToList();
                    currencyList.AddRange(settingCurrencyList);
                    this.BindCurrency(ddlEBucketCurrency, currencyList);
                    this.BindCurrency(dllFactorCurrency, currencyList);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindCurrency(DropDownList dropDownList, List<Currencies> currencies)
        {
            dropDownList.Items.Clear();
            dropDownList.DataSource = currencies;
            dropDownList.DataTextField = "CurrencyName";
            dropDownList.DataValueField = "CurrencyID";
            dropDownList.DataBind();
        }

        private void DeleteEBucket(int id)
        {
            try
            {
                BucketApiHandler.ApiAccess.DeleteBucket(id);
                ResetExtendedBucket();
                lstBucket.ClearSelection();
                lblEBMessage.ForeColor = System.Drawing.Color.Green;
                ddlStatus.SelectedValue = "All";
                SearchBucket();
                lstBucket.SelectedValue = "E" + id;
                lstBucket_SelectedIndexChanged(null, null);
                MaintainAuthenticationHistory();
                Session[PLAYER_FUNCTION] = null;
                lblEBMessage.Text = "Bucket Deleted.";
            }
            catch (Exception ex)
            {
                lblEBMessage.Text = "Error, see log for more details";
                lblEBMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindTierLimitsGridView(string sortOrder)
        {
			try
			{				
				List<EBTierLimit> ebucket_tiers = AllTierLimits == null ? new List<EBTierLimit>() : AllTierLimits;
				if (sortOrder.Equals("Asc"))
				{
					ebucket_tiers = ebucket_tiers.OrderBy(x => x.TierName).ToList();
				}
				else if(sortOrder.Equals("Desc"))
				{
					ebucket_tiers = ebucket_tiers.OrderByDescending(x => x.TierName).ToList();
				}
				else
				{
                    List<TierConfigInfo> tierConfigList = TierConfigList == null ? new List<TierConfigInfo>() : TierConfigList;
                    List<long> sortedTierList = tierConfigList.Where(x => x.TierID > 0).OrderBy(x => x.SortOrder).Select(x => x.TierID).ToList();                    
                    ebucket_tiers = ebucket_tiers.OrderBy(x => sortedTierList.IndexOf(x.TierID)).ToList();
                }

				int pages = ebucket_tiers.Count / 7 + 1;
				int remainingRows = (6 * pages) - ebucket_tiers.Count;
				for (int i = 0; i < remainingRows; i++)
				{
					EBTierLimit dr = new EBTierLimit();
					dr.TierName = "";
					dr.TierID = -1;
					dr.BucketTierId = -1;
					ebucket_tiers.Add(dr);
				}
				gvEBTierLimits.DataSource = ebucket_tiers;
				gvEBTierLimits.DataBind();
				if (sortOrder == "Asc")
				{
					gvEBTierLimits.HeaderRow.FindControl("imgSortETierAsc").Visible = true;
					gvEBTierLimits.HeaderRow.FindControl("imgSortETierDesc").Visible = false;
				}
				else
				{
					gvEBTierLimits.HeaderRow.FindControl("imgSortETierAsc").Visible = false;
					gvEBTierLimits.HeaderRow.FindControl("imgSortETierDesc").Visible = true;
				}
				gvEBTierLimits.Columns[0].ItemStyle.HorizontalAlign = HorizontalAlign.Left;
				gvEBTierLimits.Columns[0].HeaderStyle.HorizontalAlign = HorizontalAlign.Left;
				foreach (GridViewRow row in gvEBTierLimits.Rows)
				{
					if (row.Cells[0].Text == "&nbsp;")
					{
						foreach (TableCell cell in row.Cells)
						{
							if (cell.Text == "0")
							{
								cell.Text = string.Empty;
							}
						}
					}
					else
					{
						foreach (TableCell cell in row.Cells)
						{
							if (cell.Text != "")
							{
								cell.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvEBTierLimits, "Select$" + row.RowIndex);
							}
						}
						row.ToolTip = "Click to select this row";
					}
					DeletedTierRows = new List<EBTierLimit>();
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
			}
		}  

        private void BindPropertyLimitsGridView(string sortOrder = "Asc")
        {
            try
            {
                Int32 bucketid;
                Int32.TryParse(EBucketDefinition.BucketValue, out bucketid);
                List<EBPropertyLimit> ebucket_prop = AllPropertyLimits == null ? new List<EBPropertyLimit>() : AllPropertyLimits;
                if (sortOrder == "Asc")
                {
                    ebucket_prop = ebucket_prop.OrderBy(x => x.PropertyName).ToList();
                }
                else
                {
                    ebucket_prop = ebucket_prop.OrderByDescending(x => x.PropertyName).ToList();
                }
                int pages = ebucket_prop.Count / 7 + 1;
                int remainingRows = (6 * pages) - ebucket_prop.Count;
                for (int i = 0; i < remainingRows; i++)
                {
                    EBPropertyLimit dr = new EBPropertyLimit();
                    dr = new EBPropertyLimit();
                    dr.PropertyId = -1;
                    dr.BucketId = -1;
                    dr.PropertyName = "";
                    ebucket_prop.Add(dr);
                }
                gvPropertyLimits.DataSource = ebucket_prop;
                gvPropertyLimits.DataBind();
                if (sortOrder == "Asc")
                {
                    gvPropertyLimits.HeaderRow.FindControl("imgSortEPropertyAsc").Visible = true;
                    gvPropertyLimits.HeaderRow.FindControl("imgSortEPropertyDesc").Visible = false;
                }
                else
                {
                    gvPropertyLimits.HeaderRow.FindControl("imgSortEPropertyAsc").Visible = false;
                    gvPropertyLimits.HeaderRow.FindControl("imgSortEPropertyDesc").Visible = true;
                }
                gvPropertyLimits.Columns[0].ItemStyle.HorizontalAlign = HorizontalAlign.Left;
                gvPropertyLimits.Columns[0].HeaderStyle.HorizontalAlign = HorizontalAlign.Left;
                foreach (GridViewRow row in gvPropertyLimits.Rows)
                {
                    if (row.Cells[0].Text == "&nbsp;")
                    {
                        foreach (TableCell cell in row.Cells)
                        {
                            if (cell.Text == "0")
                            {
                                cell.Text = string.Empty;
                            }
                        }
                    }
                    else
                    {
                        foreach (TableCell cell in row.Cells)
                        {
                            if (cell.Text != "")
                            {
                                cell.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvPropertyLimits, "Select$" + row.RowIndex);
                            }
                        }
                        row.ToolTip = "Click to select this row";
                        DeletedPropertyRows = new List<EBPropertyLimit>();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private bool ValidExtendedBucketLimits()
        {
            ClearValidations(new List<TextBox> { txtEBMaxBalance, txtEBMaxEarnPerDay });
            if (IsRequiredBucketLimitField(txtEBMaxBalance, "Max Balance")) return false;
            if (IsRequiredBucketLimitField(txtEBMaxEarnPerDay, "Max Earn Per Day")) return false;
            if (chkEBProperyLimit.Checked && (AllPropertyLimits == null || AllPropertyLimits.FindAll(x => x.PropertyName != "").Count() == 0))
            {
                lblEBucketLimitsMsg.Text = "Either set atleast one Property Limit or uncheck By Property";
                lblEBucketLimitsMsg.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return true;
        }

        private void ResetExtendedBucketLimits()
        {
            hidLimitsPristine.Value = "true";
            ClearValidations(new List<TextBox> { txtEBMaxBalance, txtEBMaxEarnPerDay });
            txtEBMaxBalance.Text = "0";
            txtMaxNegativeBalance.Text = "0";
            txtEBMaxEarnPerDay.Text = "0";
            lblEBucketLimitsMsg.Text = "";
            chkEBProperyLimit.Checked = false;
            EnableDisablePropControls(false);
            gvPropertyLimits.Style.Add("opacity", ".2");
            pnlPropertyLimitsTitle.Enabled = false;
            gvPropertyLimits.Enabled = false;
            if (lblEBStatus.Text == "Inactive" && lstBucket.SelectedIndex != -1)
            {
                pnlExtendedBucketLimitsTab.Enabled = false;
                btnEBLimitsSave.Visible = false;
            }
            else
            {
                pnlExtendedBucketLimitsTab.Enabled = true;
                btnEBLimitsSave.Visible = true;
                EnableLinkButtons("limit");

            }
        }

        private void EnableLinkButtons(string type)
        {

            if (type.Equals("limit"))
            {
                btnEBLimits.AddCssClass("active");
                btnEBDefinition.RemoveCssClass("active");
                btnEBTierDefinition.RemoveCssClass("active");
            }
            else if (type.Equals("tier"))
            {
                btnEBLimits.RemoveCssClass("active");
                btnEBDefinition.RemoveCssClass("active");
                btnEBTierDefinition.AddCssClass("active");
            }
        }

        private void DisplayBucketTierLimits(long bucketID)
        {
            try
            {
                TierConfigManager tierConfigManager = new TierConfigManager();
                DataSet ds = tierConfigManager.GetTierConfigSliceDetals();

                if (ds.Tables.Count == 0) { return; }

                List<TierConfigInfo> tierConfigList = new List<TierConfigInfo>();
                foreach (DataRow tier in ds.Tables[0].Rows)
                {
                    var tierConfig = new TierConfigInfo
                    {
                        TierID = Convert.ToInt64(tier["TierID"]),
                        TierName = Convert.ToString(tier["TierName"]),
                        SortOrder = Convert.ToInt32(tier["SortOrder"])
                    };
                    tierConfigList.Add(tierConfig);
                }
                IEnumerable<Ati.Buckets.Models.BO.BucketStore.BucketTier> bucketTiers = BucketApiHandler.ApiAccess.GetBucketTiersByBucketID(bucketID).BucketTiers;
                List<EBTierLimit> list = new List<EBTierLimit>();
                bucketTiers?.ToList().ForEach(item =>
                {
                    EBTierLimit limit = new EBTierLimit
                    {
                        BucketTierId = item.BucketTierId,
                        TierID = item.TierID,
                        TierBasedEarningLimit = item.TierBasedEarningLimit,
                        MaxDailyRedemption = item.MaxDailyRedemption,
                        MaxSingleTransRedemption = item.MaxSingleTransRedemption,
                        MaxBalance = item.MaxBalance,
                        DailyEarningCap = item.DailyEarningCap
                    };
                    try
                    {
                        limit.TierName = (tierConfigList != null && tierConfigList.Count > 0) ? tierConfigList.Find(x => x.TierID == item.TierID).TierName : string.Empty;
                        list.Add(limit);
                    }
                    catch
                    {
                        limit = new EBTierLimit();
                    }
                });
                TierLimitsUnmodified = list;
                AllTierLimits = list;
                BindTierLimitsGridView(string.Empty);                
                EnableDisableTierControls(true);
            }
            catch (Exception ex)
            {
                BindTierLimitsGridView(string.Empty);                
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void SelectTierLimit(int index)
        {
            try
            {
                if (ddlEBucketTier.Enabled)
                {
                    GridViewRow row = gvEBTierLimits.Rows[index];
                    long tierID = Convert.ToInt64(gvEBTierLimits.DataKeys[index].Value);
                    List<EBTierLimit> list = AllTierLimits == null ? new List<EBTierLimit>() : AllTierLimits;
                    var tierLimit = list.Find(x => x.TierID == tierID);
                    if (tierLimit != null)
                    {
                        ddlEBucketTier.SelectedValue = tierLimit.TierID.ToString();
                        txtEBTierEarningLimit.Text = tierLimit.TierBasedEarningLimit.ToString();
                        txtEBTierMaxBal.Text = tierLimit.MaxBalance.ToString();
                        txtEBTierMaxEarn.Text = tierLimit.DailyEarningCap.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void DisplayBucketUniversalLimits(BucketLimit bucketLimit)
        {
            if (bucketLimit != null)
            {
                txtEBMaxBalance.Text = bucketLimit.MaxBalanceAllowed.ToString();
                txtEBMaxEarnPerDay.Text = bucketLimit.MaxDailyEarning.ToString();
                txtMaxNegativeBalance.Text = bucketLimit.MaxNegativeBalance.ToString();
                chkEBProperyLimit.Checked = bucketLimit.IsEarnByProperty;
                EnableDisablePropControls(bucketLimit.IsEarnByProperty);
                if (bucketLimit.IsEarnByProperty)
                {
                    gvPropertyLimits.Style.Add("opacity", "1");
                    pnlPropertyLimitsTitle.Enabled = true;
                    gvPropertyLimits.Enabled = true;
                }
                else
                {
                    gvPropertyLimits.Style.Add("opacity", ".2");
                    pnlPropertyLimitsTitle.Enabled = false;
                    gvPropertyLimits.Enabled = false;
                }
            }
        }

        private void DisplayBucketPropertyLimits(long bucketID)
        {
            try
            {
                ConfigurationPropertyManager objPropertyManager = new ConfigurationPropertyManager();
                var dsProperties = objPropertyManager.GetProperty(null, true);
                List<EBProperty> properties = new List<EBProperty>();
                properties = dsProperties.Tables[0].AsEnumerable().Select(x => new EBProperty { PropertyID = Convert.ToInt32(x.Field<long>("PropertyID")), PropertyName = x.Field<string>("PropertyName") }).ToList();
                BucketPropertyLimits limitList = BucketApiHandler.ApiAccess.GetBucketPropertyLimits(bucketID);
                BucketLimit bucketLimit = limitList.BucketLimit;
                DisplayBucketUniversalLimits(bucketLimit);
                List<BucketLimitByProperty> propertyLimits = new List<BucketLimitByProperty>();
                propertyLimits = limitList.PropertyLimits.ToList();
                List<EBPropertyLimit> list = new List<EBPropertyLimit>();
                if (propertyLimits != null)
                {
                    propertyLimits.ForEach(item =>
                    {
                        EBPropertyLimit limit = new EBPropertyLimit
                        {
                            BucketId = item.BucketId,
                            MaxBalanceAllowed = item.MaxBalanceAllowed,
                            MaxDailyEarning = item.MaxDailyEarning,
                            PropertyId = item.PropertyId
                        };
                        if (properties.Exists(x => x.PropertyID == item.PropertyId))
                        {
                            limit.PropertyName = properties.Find(x => x.PropertyID == item.PropertyId).PropertyName ?? "";
                        }
                        else
                        {
                            limit.PropertyName = "";
                        }
                        list.Add(limit);
                    });
                }
                OldPropertyLimits = list.FindAll(x => x.PropertyName != "");
                AllPropertyLimits = list.FindAll(x => x.PropertyName != "");
                BindPropertyLimitsGridView();
            }
            catch (Exception ex)
            {
                BindPropertyLimitsGridView();
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void SelectPropertyLimit(int index)
        {
            try
            {
                if (ddlEBProperty.Enabled)
                {
                    GridViewRow row = gvPropertyLimits.Rows[index];
                    long propertyID = Convert.ToInt64(gvPropertyLimits.DataKeys[index].Value);
                    List<EBPropertyLimit> list = AllPropertyLimits == null ? new List<EBPropertyLimit>() : AllPropertyLimits;
                    var propLimit = list.Find(x => x.PropertyId == propertyID);
                    if (propLimit != null)
                    {
                        ddlEBProperty.SelectedValue = propLimit.PropertyId.ToString();
                        txtPropertyMaxEarnPerDay.Text = propLimit.MaxDailyEarning.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void rbRedemptionPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableDisableRedemptionOnGoing();
        }

        protected void rbEarningPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableDisableEarningOnGoing();
        }

        protected void chkCompItm_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkCompItm.Checked)
            {
                chkPointInTime.Checked = false;
                chkPointInTime_CheckedChanged(null, null);
            }

            if (chkRdmableAtEGM.Checked == true && chkCompItm.Checked == true)
            {
                chkRdmableAtEGM.Checked = false;
                chkRdmableAtEGM.Enabled = false;
            }
            else
                chkRdmableAtEGM.Enabled = !chkCompItm.Checked;

            chkPointInTime.Enabled = (chkCompItm.Checked && !chkCnsolidated.Checked);

            if (BucketInfoViewState != null && !BucketInfoViewState.ID.Equals(-1) && BucketInfoViewState.BucketViewInfos.Any(x => x.IsConsolidatedBucketView))
            {
                WebConfirmConsolidatedSttngChange.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
        }

        protected void chkRdmableAtEGM_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRdmableAtEGM.Checked == true && chkCompItm.Checked == true)
            {
                chkCompItm.Checked = false;
                chkPointInTime.Checked = false;
                chkPointInTime.Enabled = false;
            }

            chkCompItm.Enabled = !chkRdmableAtEGM.Checked;
            if (BucketInfoViewState != null && !BucketInfoViewState.ID.Equals(-1) && BucketInfoViewState.BucketViewInfos.Any(x => x.IsConsolidatedBucketView))
            {
                WebConfirmConsolidatedSttngChange.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            //updPnlBckt.Update();
        }
        protected void chkPointInTime_CheckedChanged(object sender, EventArgs e)
        {
            chkPointInTimeValidation(!chkPointInTime.Checked);
        }
        protected void chkCnsolidated_CheckedChanged(object sender, EventArgs e)
        {

            chkPointInTime.Enabled = (chkCompItm.Checked && !chkCnsolidated.Checked);
        }
        protected void btnCancel_Yes_Click(object sender, EventArgs e)
        {
            WebConfirmConsolidatedSttngChange.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            lblEBMessage.Text = "Please save the changes...";
            lblEBMessage.ForeColor = System.Drawing.Color.Red;
        }

        protected void btnCancel_No_Click(object sender, EventArgs e)
        {
            WebConfirmConsolidatedSttngChange.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            chkCompItm.Checked = BucketInfoViewState.IsCompBucket;
            chkRdmableAtEGM.Checked = BucketInfoViewState.IsRedeemableAtEGM;
            //updPnlBckt.Update();
        }

        protected void rblEBucketType_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableDisableCurrencyDdl();
        }
        private void chkPointInTimeValidation(bool isEnable)
        {
            rblCnsumptnLgc.Enabled = isEnable;
            chkCnsolidated.Enabled = isEnable;
            chkExclusiveBckt.Enabled = isEnable;
            pnlErngOnLmtdTimePrd.Enabled = isEnable;
            pnlErngOnGngTimePrd.Enabled = isEnable;
            rbEarningPeriod.Enabled = isEnable;
            txtEarningEndDate.Enabled = isEnable;
            txtEarningEndTime.Enabled = isEnable;
            txtEarningStartDate.Enabled = isEnable;
            txtEarningStartTime.Enabled = isEnable;
            txtRedemptionStartDate.Text = string.IsNullOrEmpty(txtRedemptionStartDate.Text) ? DateTime.Now.ToShortDateString() : txtRedemptionStartDate.Text;
            txtRedemptionEndDate.Text = string.IsNullOrEmpty(txtRedemptionEndDate.Text) ? DateTime.Now.ToShortDateString() : txtRedemptionEndDate.Text;
            txtEarningEndDate.Text = string.IsNullOrEmpty(txtEarningEndDate.Text) ? DateTime.Now.ToShortDateString() : txtEarningEndDate.Text;
            txtEarningStartDate.Text = string.IsNullOrEmpty(txtEarningStartDate.Text) ? DateTime.Now.ToShortDateString() : txtEarningStartDate.Text;
            txtRedemptionStartTime.Text = string.IsNullOrEmpty(txtRedemptionStartTime.Text) ? DateTime.Now.ToShortTimeString() : txtRedemptionStartTime.Text;
            txtRedemptionEndTime.Text = string.IsNullOrEmpty(txtRedemptionEndTime.Text) ? DateTime.Now.ToShortTimeString() : txtRedemptionEndTime.Text;
            txtEarningEndTime.Text = string.IsNullOrEmpty(txtEarningEndTime.Text) ? DateTime.Now.ToShortTimeString() : txtEarningEndTime.Text;
            txtEarningStartTime.Text = string.IsNullOrEmpty(txtEarningStartTime.Text) ? DateTime.Now.ToShortTimeString() : txtEarningStartTime.Text;
            EnableDisableRedemptionOnGoing();
        }
        private void EnableDisableCurrencyDdl()
        {
            if (rblEBucketType.SelectedValue.Equals("1"))
            {
                ddlEBucketCurrency.Enabled = false;
                ddlEBucketCurrency.SelectedIndex = 0;
                pnlConversionPanel.Enabled = true;
                dllFactorCurrency.Enabled = true;
            }
            else if (rblEBucketType.SelectedValue.Equals("2"))
            {
                ddlEBucketCurrency.Enabled = true;
                pnlConversionPanel.Enabled = false;
                dllFactorCurrency.SelectedValue = "0";
                txtFactor.Text = string.Empty;
            }
        }
        private void EnableDisableRedemptionOnGoing()
        {
            if (rbRedemptionPeriod.SelectedValue.Equals("0"))
            {
                txtRedemptionEndDate.Text = string.Empty;
                txtRedemptionEndTime.Text = string.Empty;
                pnlRdmptnOnGngTimePrd.Enabled = false;
                pnlRdmptnOnGngTimePrd.AddCssClass("pnldisabled");
            }
            else
            {
                txtRedemptionEndDate.Enabled = true;
                txtRedemptionEndTime.Enabled = true;
                pnlRdmptnOnGngTimePrd.Enabled = true;
                pnlRdmptnOnGngTimePrd.RemoveCssClass("pnldisabled");
            }
            //updPnlBckt.Update();
        }

        private void EnableDisableEarningOnGoing()
        {
            if (rbEarningPeriod.SelectedValue.Equals("0"))
            {
                txtEarningEndDate.Text = string.Empty;
                txtEarningEndTime.Text = string.Empty;
                pnlErngOnGngTimePrd.Enabled = false;
                pnlErngOnGngTimePrd.AddCssClass("pnldisabled");
            }
            else
            {
                txtEarningEndDate.Enabled = true;
                txtEarningEndTime.Enabled = true;
                pnlErngOnGngTimePrd.Enabled = true;
                pnlErngOnGngTimePrd.RemoveCssClass("pnldisabled");
            }
            //updPnlBckt.Update();
        }

        #endregion Private Methods
    }
}