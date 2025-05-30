using Model=Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Utility;
using ATI.Loyalty.Rewards.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigExpirationRule : BasePage
    {

        #region " Private Variables"
        SessionInfo objSessionInfo;
        private static string sb, adsgroup;
        private static bool _GlobalPrivillage;
        GroupPermissionInfo objGroupPermission;
        ExpirationRuleDAL dal = new ExpirationRuleDAL();
        DataTable dtPlayers = new DataTable();
        private const string DefaultDropDownItem = "- Select -";
        private List<SeedingTypes> ListSeedingTypes
        {
            get => (ViewState["SeedingTypes"] != null)
                ? (List<SeedingTypes>)ViewState["SeedingTypes"]
                : new List<SeedingTypes>();
            set => ViewState["SeedingTypes"] = value;
        }

        private List<ExpirationRuleType> ListExpirationRuleTypes
        {
            get => (ViewState["ListExpirationRuleTypes"] != null)
                ? (List<ExpirationRuleType>)ViewState["ListExpirationRuleTypes"]
                : new List<ExpirationRuleType>();
            set => ViewState["ListExpirationRuleTypes"] = value;
        }
        private List<ExpirationScheduleType> ListExpirationScheduleTypes
        {
            get => (ViewState["ListExpirationScheduleTypes"] != null)
                ? (List<ExpirationScheduleType>)ViewState["ListExpirationScheduleTypes"]
                : new List<ExpirationScheduleType>();
            set => ViewState["ListExpirationScheduleTypes"] = value;
        }

        private List<BucketSeedingRange> ListSeedBuckets
        {
            get => (ViewState["ListSeedBuckets"] != null)
                ? (List<BucketSeedingRange>)ViewState["ListSeedBuckets"]
                : new List<BucketSeedingRange>();
            set => ViewState["ListSeedBuckets"] = value;
        }

        #endregion        

        #region " Page Load"

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
               
                if (this.ValidatePageOnInitialization("VIEWEXPIRATIONRULES", "Configuration Expiration Rule", ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    if (!IsPostBack)
                    {

                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        adsgroup = Convert.ToString(Session["ADGroupList"]);
                        sb = Convert.ToString(Session["LoginProperties"]);
                        UserSessionManager objUserSessionManager = new UserSessionManager();
                        _GlobalPrivillage = objUserSessionManager.ADGroupValidateGlobal(adsgroup);

                        BindBucketLookup();
                        hidTabName.Value = Localize("Tab1");
                        ddlStatus.SelectedValue = "Active";
                        SearchExpirationRule();
                        DisplayTab();
                        SetNoOfDaysForMonth();
                        BindExpirationRuleAndSchedule();
                        BindETier();
                        OptionVisibilityOnConditional();

                        //Page.Form.Enctype = "multipart/form-data";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Configuration Expiration Rule", ex.Message);
            }
            lblMessage.Text = "";

            System.Web.UI.ScriptManager.GetCurrent(this).RegisterPostBackControl(lbDownloadSampleXls);
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        private void BindExpirationRuleAndSchedule()
        {
            ListExpirationRuleTypes = dal.GetExpirationRuleType();
            ListExpirationScheduleTypes = dal.GetExpirationScheduleTypes();
            ListSeedingTypes = dal.GetSeedingTypes();

            gvBucketLimits.DataSource = ListSeedBuckets;
            gvBucketLimits.DataBind();
        }
        private void BindBucketLookup()
        {
            try
            {
                List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();

                if (extendedBucketViewList != null && extendedBucketViewList.Any())
                {
                    extendedBucketViewList = ValidateBucketViews(extendedBucketViewList);
                }

                ddlBucketToExpire.DataSource = extendedBucketViewList?.OrderBy(l => l.DisplayName);
                ddlBucketToExpire.DataTextField = "DisplayName";
                ddlBucketToExpire.DataValueField = "Id";
                ddlBucketToExpire.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private List<BucketViewInfo> ValidateBucketViews(List<BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<BucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });
            extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithValidBuckets.Where(x => x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            //exclude Freeplay bucket
            List<int> FreePlaybucketViewList = new List<int>();
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                    if (info != null && info.IsFreeplay)
                    {
                        FreePlaybucketViewList.Add(x.Id);
                    }
                }
            });

            //Get Tier Points bucketview
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                    if (info != null && info.IsTierPoints)
                    {
                        Session["TierPointsBucketViewId"] = x.Id;
                    }
                }
            });

            foreach (int ID in FreePlaybucketViewList)
            {
                defaultbucketviews = defaultbucketviews.Where(x => x.Id != ID).ToList();
            }
            defaultbucketviews.AddRange(consolidatedBucketViews);
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        #endregion

        #region " Display"
        private void DisplayExpirationRule(long ExpirationRuleID)
        {
            try
            {
                Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum expScheduleTye = new Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum();
                string scName = string.Empty;
                ResetExpirationRule();
                Ati.Buckets.Models.BO.ExpirationRule expirationRule = dal.GetExpirationRuleList(ExpirationRuleID)[0];
                Ati.Buckets.Models.BO.ExpirationSchedule expirationSchedule = dal.GetExpirationSchedule(ExpirationRuleID);
                Ati.Buckets.Models.BO.ExpirationBucketSeeding expirationBucketSeeding = dal.GetBucketExpirationSeeding(ExpirationRuleID);
                BindGvBucketLimits(ExpirationRuleID);

                if (expirationSchedule != null)
                {
                    expirationRule.ExpirationSchedule = expirationSchedule;
                    hidID.Value = expirationSchedule.ExpirationScheduleId.ToString();
                    var scheduleTyes = ListExpirationScheduleTypes?.FirstOrDefault(x => x.ScheduleTypeID == expirationSchedule.ScheduleTypeID);

                    scName = scheduleTyes.ScheduleTypeName;
                    expScheduleTye = (Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum)Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum
                    .Parse(typeof(Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum), scheduleTyes.ScheduleTypeName);
                }

                hidExpirationRuleID.Value = ExpirationRuleID.ToString();
                txtExpirationRule.Text = expirationRule.BalanceExpirationRuleName;
                ddlBucketToExpire.SelectedValue = expirationRule.BucketViewId.ToString();
                chkActive.Checked = expirationRule.IsActive;

                var expRule = ListExpirationRuleTypes?.FirstOrDefault(x => x.ExpirationRuleTypeID == expirationRule.ExpirationRuleTypeId);

                Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum expRuleType =
                (Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum)Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum
                .Parse(typeof(Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum), expRule.ExpirationRuleTypeName);


                switch (expRuleType)
                {
                    case Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum.Fixed:
                        rbtExprOnDate.Checked = true;
                        txtFixedFromDate.Enabled = true;
                        txtFixedFromTime.Enabled = true;
                        txtFixedFromDate.Text = Convert.ToDateTime(expirationRule.Value).ToShortDateString();
                        txtFixedFromTime.Text = Convert.ToDateTime(expirationRule.Value).TimeOfDay.ToString();
                        btnBcktSdng.Visible = false;
                        break;
                    case Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum.Inactivity:
                        rbtExprPlyrInactve.Checked = true;
                        txtExprPlyrInactve.Enabled = true;
                        ddlExprPlyrInactve.Enabled = true;
                        txtExprPlyrInactve.Text = expirationRule.Value;
                        ddlExprPlyrInactve.SelectedValue = expirationRule.TimePeriodId.ToString();
                        btnBcktSdng.Visible = false;
                        break;
                    case Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum.NumberOfTrips:
                        rbtExpBlnceAftr.Checked = true;
                        txtExpBlnceAftr.Enabled = true;
                        txtExpBlnceAftr.Text = expirationRule.Value;
                        btnBcktSdng.Visible = false;
                        break;
                    case Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum.Rolling:
                        rbtExprOldrThn.Checked = true;
                        txtExprOldrThn.Enabled = true;
                        ddlExprOldrThn.Enabled = true;
                        txtExprOldrThn.Text = expirationRule.Value;
                        ddlExprOldrThn.SelectedValue = expirationRule.TimePeriodId.ToString();
                        btnBcktSdng.Visible = false;
                        break;
                    case Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum.Recurring:
                        btnBcktSdng.Visible = true;
                        rbtRecurring.Checked = true;
                        break;
                }

                if (!string.IsNullOrEmpty(scName))
                {
                    switch (expScheduleTye)
                    {
                        case Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.Fixed:
                            rbOneTime.Checked = true;
                            rbDaily.Checked = false;
                            rbYearly.Checked = false;
                            txtScheduleStartDate.Enabled = true;
                            txtScheduleStartTime.Enabled = true;
                            if (expirationRule?.ExpirationSchedule?.ScheduleDate != null)
                            {
                                txtCommonDateTime.Text = expirationRule.ExpirationSchedule.ScheduleDate.Value.ToShortDateString();
                            }
                            else if (expirationRule?.ExecutionDTO != null)
                            {
                                txtCommonDateTime.Text = expirationRule.ExecutionDTO.Value.Date.ToShortDateString();
                            }
                            else
                            {
                                txtCommonDateTime.Text = string.Empty;
                            }
                            txtScheduleStartDate.Text = expirationSchedule.ScheduleDate.Value.Date.ToShortDateString();
                            txtScheduleStartTime.Text = expirationSchedule.ScheduleTime.ToString();
                            OptionVisibilityOnConditional();
                            break;
                        case Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.DailyFrequency:
                            rbDaily.Checked = true;
                            rbOneTime.Checked = false;
                            rbYearly.Checked = false;
                            txtRunDays.Enabled = true;
                            if (expirationRule?.ExpirationSchedule?.ScheduleDate != null)
                            {
                                txtCommonDateTime.Text = expirationRule.ExpirationSchedule.ScheduleDate.Value.ToShortDateString();
                            }
                            else if (expirationRule?.ExecutionDTO != null)
                            {
                                txtCommonDateTime.Text = expirationRule.ExecutionDTO.Value.Date.ToShortDateString();
                            }
                            else
                            {
                                txtCommonDateTime.Text = string.Empty;
                            }

                            txtStartRollingTime.Enabled = true;
                            txtRunDays.Text = expirationSchedule.Frequency.ToString();
                            txtStartRollingTime.Text = expirationSchedule.ScheduleTime.ToString();
                            OptionVisibilityOnConditional();
                            break;
                        case Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.MonthlyFrequency:
                            rbDaily.Checked = true;
                            rbOneTime.Checked = false;
                            rbYearly.Checked = false;
                            ddlOptions.SelectedIndex = 1;
                            txtRunDays.Enabled = true;
                            txtMontDays.Enabled = false;
                            if (expirationRule?.ExpirationSchedule?.ScheduleDate != null)
                            {
                                txtCommonDateTime.Text = expirationRule.ExpirationSchedule.ScheduleDate.Value.ToShortDateString();
                            }
                            else if (expirationRule?.ExecutionDTO != null)
                            {
                                txtCommonDateTime.Text = expirationRule.ExecutionDTO.Value.Date.ToShortDateString();
                            }
                            else
                            {
                                txtCommonDateTime.Text = string.Empty;
                            }

                            txtStartRollingTime.Enabled = true;
                            txtRunDays.Text = expirationSchedule.Frequency.ToString();
                            txtMontDays.Text = expirationSchedule.Value.ToString();
                            txtStartRollingTime.Text = expirationSchedule.ScheduleTime.ToString();
                            OptionVisibilityOnConditional();
                            break;

                        case Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.WeeklyFrequency:
                            rbDaily.Checked = true;
                            rbOneTime.Checked = false;
                            rbYearly.Checked = false;
                            ddlOptions.SelectedIndex = 2;
                            if (expirationRule?.ExpirationSchedule?.ScheduleDate != null)
                            {
                                txtCommonDateTime.Text = expirationRule.ExpirationSchedule.ScheduleDate.Value.ToShortDateString();
                            }
                            else if (expirationRule?.ExecutionDTO != null)
                            {
                                txtCommonDateTime.Text = expirationRule.ExecutionDTO.Value.Date.ToShortDateString();
                            }
                            else
                            {
                                txtCommonDateTime.Text = string.Empty;
                            }
                            txtRunDays.Text = expirationSchedule.Frequency.ToString();
                            ddlDays.SelectedIndex = ddlDays.Items.IndexOf(ddlDays.Items.FindByText(expirationSchedule.Value));
                            txtStartRollingTime.Text = expirationSchedule.ScheduleTime.ToString();
                            OptionVisibilityOnConditional();
                            break;

                        case Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.Yearly:
                            rbYearly.Checked = true;
                            rbDaily.Checked = false;
                            rbOneTime.Checked = false;
                            ddlMonth.Enabled = true;
                            txtMonthDays.Enabled = false;
                            txtTmDtMonthDatewise.Enabled = true;
                            if (expirationRule?.ExpirationSchedule?.ScheduleDate != null)
                            {
                                txtCommonDateTime.Text = expirationRule.ExpirationSchedule.ScheduleDate.Value.ToShortDateString();
                            }
                            else if (expirationRule?.ExecutionDTO != null)
                            {
                                txtCommonDateTime.Text = expirationRule.ExecutionDTO.Value.Date.ToShortDateString();
                            }
                            else
                            {
                                txtCommonDateTime.Text = string.Empty;
                            }
                            ddlMonth.SelectedValue = Convert.ToString(expirationSchedule.ScheduleMonth);
                            txtMonthDays.Text = expirationSchedule.Value.ToString();
                            txtTmDtMonthDatewise.Text = expirationSchedule.ScheduleTime.ToString();
                            OptionVisibilityOnConditional();
                            break;
                    }
                }
                rbdSeedBucket.Checked = false;
                rbdRange.Checked = false;
                btnRange.Enabled = false;
                rbdNone.Checked = false;
                btnUploadFile.Enabled = false;
                if (expirationBucketSeeding != null)
                {
                    var type = ListSeedingTypes.Where(x => x.BucketSeedingTypeID == expirationBucketSeeding.BucketSeedingTypeID).Select(y => y.BucketSeedingType).FirstOrDefault();
                    if (expirationBucketSeeding.RecalculateTier.Equals(true))
                    {
                        rdRecBucketExp.Checked = true;
                    }
                    else if (expirationBucketSeeding.RecalculateTier.Equals(false))
                    {
                        rdResetTier.Checked = true;
                    }

                    if (string.Equals(type, Localize("SeedTypeByRange"), StringComparison.OrdinalIgnoreCase))
                    {
                        rbdRange.Checked = true;
                        btnRange.Enabled = true;
                    }
                    else if (string.Equals(type, Localize("SeedTypeByPlayer"), StringComparison.OrdinalIgnoreCase))
                    {
                        IsBucketSeeded.Value = "1";
                        rbdSeedBucket.Checked = true;
                        btnUploadFile.Enabled = true;
                    }
                    else
                    {
                        rbdNone.Checked = true;
                    }
                    BucketSeedingID.Value = expirationBucketSeeding.BucketSeedingID.ToString();
                }
                else
                {
                    rbdNone.Checked = true;
                }
                
            }

            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = Localize("ErrExpSeeLogs");
                ErrorLoggerDAL.ErrorLog("DisplayExpirationRule", "ExpirationRule", ex.ToString());
            }
        }

        private void ResetExpirationRule()
        {
            rbOneTime.Checked = true;
            rbtExprOnDate.Checked = true;
            hidID.Value = "-1";
            hidTabName.Value = Localize("Tab1");
            btnDfneExprtn_Click(null, null);

            txtExpirationRule.Text = string.Empty;
            txtFixedFromDate.Text = string.Empty;
            DisableExpirationCntl();
            DisableScheduleControl();
            txtFixedFromDate.Enabled = rbOneTime.Checked;
            txtFixedFromTime.Enabled = rbOneTime.Checked;
            txtScheduleStartDate.Enabled = rbtExprOnDate.Checked;
            txtScheduleStartTime.Enabled = rbtExprOnDate.Checked;
            rbtExprPlyrInactve.Checked = false;
            rbtExprOldrThn.Checked = false;
            rbtExprPlyrInactve.Checked = false;
            rbtExpBlnceAftr.Checked = false;
            rbtRecurring.Checked = false;
            rbDaily.Checked = false;
            rbYearly.Checked = false;
            ddlBucketToExpire.SelectedIndex = -1;
            chkActive.Checked = false;
            pnlTab1.Enabled = true;
            pnlTab2.Enabled = true;
            pnlTab3.Enabled = true;
            btnBcktSdng.Visible = false;
            btnSave.Visible = true;
            rbdRange.Checked = false;
            rbdSeedBucket.Checked = false;
            rbdNone.Checked = true;
            rdRecBucketExp.Checked = true;
            rdResetTier.Checked = false;
        }

        private void SearchExpirationRule()
        {
            try
            {
                List<Ati.Buckets.Models.BO.ExpirationRule> list = dal.GetExpirationRuleList(null);

                if (txtFilter.Text != "") list = list.FindAll(x => x.BalanceExpirationRuleName.ToLower().Contains(txtFilter.Text.ToLower()));

                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.ToString()))
                {
                    case ActiveFilter.Active:
                        list = list.FindAll(x => x.IsActive);
                        break;
                    case ActiveFilter.Inactive:
                        list = list.FindAll(x => !x.IsActive);
                        break;
                    case ActiveFilter.All:
                        break;
                }
                lstExpirationRule.DataSource = list.OrderBy(x => x.BalanceExpirationRuleName);
                lstExpirationRule.DataTextField = "BalanceExpirationRuleName";
                lstExpirationRule.DataValueField = "BalanceExpirationRuleId";
                lstExpirationRule.DataBind();

                //Tooltip for all items of listbox
                foreach (ListItem listItem in lstExpirationRule.Items)
                {
                    listItem.Attributes.Add("title", listItem.Text);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "ExpirationRule", ex.Message);

            }
            finally
            {
            }
            ResetExpirationRule();
            pnlTab1.Enabled = false;
            btnSave.Visible = false;

        }
        #endregion

        #region " Saving & Validation"

        private bool ValidExpirationRule()
        {
            lblMessage.ForeColor = System.Drawing.Color.Red;
            if (hidTabName.Value == Localize("Tab1"))
            {
                if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtExpirationRule, Localize("ReqExpirationNameLocalize"), lblMessage)) return false;
                if (rbtExprOnDate.Checked)
                {
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtFixedFromDate, Localize("ReqExpirationDate"), lblMessage)) return false;
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtFixedFromTime, Localize("ReqExpirationTime"), lblMessage)) return false;
                }
                else if (rbtExprOldrThn.Checked)
                {
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtExprOldrThn, Localize("ErrMsgOlderThan"), lblMessage)) return false;
                }
                else if (rbtExprPlyrInactve.Checked)
                {
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtExprPlyrInactve, Localize("ReqInactiveValue"), lblMessage)) return false;
                }
                else if (rbtExpBlnceAftr.Checked)
                {
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtExpBlnceAftr, Localize("ReqNoOfTrips"), lblMessage)) return false;
                }
                else if (rbtRecurring.Checked)
                {
                    return true;
                }
                else
                {
                    lblMessage.Text = Localize("ErrMsgExpirationSelectRule");
                    return false;
                }

            }
            else if (hidTabName.Value == Localize("Tab2"))
            {
                if (rbOneTime.Checked)
                {
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtScheduleStartDate, Localize("ReqExpDate"), lblMessage)) return false;
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtScheduleStartTime, Localize("ReqExpTime"), lblMessage)) return false;
                }
                else if (rbDaily.Checked)
                {
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtRunDays, Localize("ReqRunValue"), lblMessage)) return false;
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtStartRollingTime, Localize("ReqStartTime"), lblMessage)) return false;

                    if (ddlOptions.SelectedValue.Equals("2"))
                    {
                        if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtRunDays, Localize("ReqRunValue"), lblMessage)) return false;
                        if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtMontDays, Localize("ReqMonthDay"), lblMessage)) return false;
                        if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtStartRollingTime, Localize("ReqStartTime"), lblMessage)) return false;
                    }
                    if (ddlOptions.SelectedValue.Equals("3"))
                    {
                        if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtRunDays, Localize("ReqRunValue"), lblMessage)) return false;
                        if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtStartRollingTime, Localize("ReqStartTime"), lblMessage)) return false;
                    }

                }
                else if (rbYearly.Checked)
                {
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtMonthDays, Localize("ReqMonthDay"), lblMessage)) return false;
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtTmDtMonthDatewise, Localize("ReqStartTime"), lblMessage)) return false;
                }
            }
            return true;
        }

        private bool ValidExpirationSchedule()
        {
            lblMessage.ForeColor = System.Drawing.Color.Red;
            if (rbOneTime.Checked)
            {
                if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtScheduleStartDate, Localize("ScTabDateErrMsg"), lblMessage)) return false;
                if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtScheduleStartTime, Localize("ScTabTimeErrMsg"), lblMessage)) return false;
            }
            else if (rbDaily.Checked)
            {
                if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtRunDays, Localize("ScRunValueErrMsg"), lblMessage)) return false;
                if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtStartRollingTime, Localize("ReqScTabStartTime"), lblMessage)) return false;

                if (ddlOptions.SelectedValue.Equals("2"))
                {
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtRunDays, Localize("ScRunValueErrMsg"), lblMessage)) return false;
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtStartRollingTime, Localize("ReqScTabStartTime"), lblMessage)) return false;
                }
                if (ddlOptions.SelectedValue.Equals("3"))
                {
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtRunDays, Localize("ScRunValueErrMsg"), lblMessage)) return false;
                    if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtStartRollingTime, Localize("ReqScTabStartTime"), lblMessage)) return false;
                }
            }
            else if (rbYearly.Checked)
            {
                if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtMonthDays, Localize("ReqScTabbMonthDay"), lblMessage)) return false;
                if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtTmDtMonthDatewise, Localize("ReqScTabStartTime"), lblMessage)) return false;

            }
            return true;
        }
        private bool ValidBucketSeeding()
        {
            if (!rbtRecurring.Checked)
                return true;

            if (rbdRange.Checked && ListSeedBuckets.Count() <= 0)
            {
                lblMessage.Text = Localize("ErrMsgDefBuckSeeding");
                btnBcktSdng.Visible = true;
                return false;
            }
            if (rbdSeedBucket.Checked)
            {
                // If there is expiration rule exists then it will have list of seeded buckets. Thus next time it should be optional.
                if (Convert.ToInt16(hidExpirationRuleID.Value) > 0 && !string.IsNullOrWhiteSpace(IsBucketSeeded.Value) && Convert.ToInt16(IsBucketSeeded.Value) > 0 && (btnUploadFile.PostedFile == null || btnUploadFile.PostedFile.ContentLength == 0))
                {
                    return true;
                }

                if (!(btnUploadFile.PostedFile != null && btnUploadFile.PostedFile.ContentLength > 0))
                {
                    lblMessage.Text = Localize("ErrMsgFineNotSelected");
                    btnUploadFile.Enabled = true;
                    btnBcktSdng.Visible = true;
                    return false;
                }

                string strExtension = Path.GetExtension(btnUploadFile.PostedFile.FileName);
                if (strExtension == Localize("TypeCsv"))
                {
                    string path = Server.MapPath(@"Uploads");
                    string saveFileName = Guid.NewGuid().ToString();
                    string completeFilePath = Path.Combine(path, saveFileName + strExtension);
                    btnUploadFile.SaveAs(completeFilePath);
                    String[] csvData = File.ReadAllLines(completeFilePath);
                    var firstrow = csvData.Length == 0 ? "" : csvData[0];
                    if (string.IsNullOrEmpty(firstrow) || csvData.Length == 0)
                    {
                        lblMessage.Text = Localize("ErrMsgInvalidFile");
                        btnBcktSdng.Visible = true;
                        btnUploadFile.Enabled = true;
                        return false;
                    }
                }

                var response = ValidateExcel();
                var errMsg = response.Error;
                if (errMsg.Length > 0)
                {
                    lblMessage.Text = errMsg.ToString();
                    btnBcktSdng.Visible = true;
                    btnUploadFile.Enabled = true;
                    return false;
                }
                var dsFileContent = response.Data;
                DataTable dtSeedBuckets = dsFileContent.Tables.Count > 0 ? dsFileContent.Tables[0] : null;
                if (dtSeedBuckets != null && dtSeedBuckets.Rows.Count > 0)
                {
                    dtPlayers = ReadExcelData(dtSeedBuckets);
                }
            }

            return true;
        }
        private DateTime CombineDateAndTime(string Date, string Time)
        {
            DateTime date = Convert.ToDateTime(Date);
            DateTime time = Convert.ToDateTime(Time);
            return new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidExpirationRule() && ValidExpirationSchedule() && ValidBucketSeeding())
            {
                Ati.Buckets.Models.BO.ExpirationRule expirationRule = new Ati.Buckets.Models.BO.ExpirationRule();
                bool isUpdate = (Convert.ToInt16(hidExpirationRuleID.Value) > 0);

                expirationRule.BalanceExpirationRuleId = Convert.ToInt16(hidExpirationRuleID.Value);
                expirationRule.BalanceExpirationRuleName = txtExpirationRule.Text;
                expirationRule.IsActive = chkActive.Checked;
                expirationRule.BucketViewId = Convert.ToInt16(ddlBucketToExpire.SelectedValue);
                expirationRule.TimePeriodId = 0;

                if (rbtExprOnDate.Checked)
                {
                    var rulefixed = Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum.Fixed.ToString();
                    var expRuleID = ListExpirationRuleTypes.Find(x => x.ExpirationRuleTypeName == rulefixed).ExpirationRuleTypeID;
                    expirationRule.ExpirationRuleTypeId = (byte)expRuleID;
                    expirationRule.Value = (Convert.ToDateTime(txtFixedFromDate.Text) + DateTime.Parse(txtFixedFromTime.Text).TimeOfDay).ToString();
                }
                else if (rbtExprOldrThn.Checked)
                {
                    expirationRule.Value = txtExprOldrThn.Text;
                    expirationRule.TimePeriodId = Convert.ToInt64(ddlExprOldrThn.SelectedValue);
                    var ruleRolling = Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum.Rolling.ToString();
                    var expRuleID = ListExpirationRuleTypes.Find(x => x.ExpirationRuleTypeName == ruleRolling).ExpirationRuleTypeID;
                    expirationRule.ExpirationRuleTypeId = (byte)expRuleID;
                }
                else if (rbtExprPlyrInactve.Checked)
                {
                    expirationRule.Value = txtExprPlyrInactve.Text;
                    expirationRule.TimePeriodId = Convert.ToInt64(ddlExprPlyrInactve.SelectedValue);
                    var ruleInactivity = Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum.Inactivity.ToString();
                    var expRuleID = ListExpirationRuleTypes.Find(x => x.ExpirationRuleTypeName == ruleInactivity).ExpirationRuleTypeID;
                    expirationRule.ExpirationRuleTypeId = (byte)expRuleID;
                }
                else if (rbtRecurring.Checked)
                {
                    var ruleRecurring = Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum.Recurring.ToString();
                    var expRuleID = ListExpirationRuleTypes.Find(x => x.ExpirationRuleTypeName == ruleRecurring).ExpirationRuleTypeID;
                    expirationRule.ExpirationRuleTypeId = (byte)expRuleID;
                }
                else
                {
                    expirationRule.Value = txtExpBlnceAftr.Text;
                    var ruleNumberOfTrips = Ati.Buckets.Models.Enums.ExpirationRuleTypesEnum.NumberOfTrips.ToString();
                    var expRuleID = ListExpirationRuleTypes.Find(x => x.ExpirationRuleTypeName == ruleNumberOfTrips).ExpirationRuleTypeID;
                    expirationRule.ExpirationRuleTypeId = (byte)expRuleID;
                }

                Ati.Buckets.Models.BO.ExpirationSchedule expirationSchedule = new Ati.Buckets.Models.BO.ExpirationSchedule();
                if (isUpdate)
                {
                    expirationSchedule.ExpirationScheduleId = Convert.ToInt32(hidID.Value);
                }
                expirationSchedule.TimePeriodId = 0;
                expirationSchedule.ScheduleDate = DateTime.MinValue;
                expirationSchedule.ScheduleMonth = 0;
                expirationSchedule.Value = null;
                if (rbOneTime.Checked)
                {
                    expirationSchedule.ScheduleDate = Convert.ToDateTime(txtScheduleStartDate.Text);
                    expirationSchedule.ScheduleTime = DateTime.Parse(txtScheduleStartTime.Text).TimeOfDay;
                    var scFixed = Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.Fixed.ToString();
                    var expScRuleID = ListExpirationScheduleTypes.Find(x => x.ScheduleTypeName == scFixed).ScheduleTypeID;
                    expirationSchedule.ScheduleTypeID = (byte)expScRuleID;

                }
                else if (rbDaily.Checked)
                {
                    if (ddlOptions.SelectedValue.Equals("1"))
                    {
                        expirationSchedule.Frequency = Convert.ToInt16(txtRunDays.Text);
                        expirationSchedule.ScheduleTime = DateTime.Parse(txtStartRollingTime.Text).TimeOfDay;
                        var scFrequency = Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.DailyFrequency.ToString();
                        var expScRuleID = ListExpirationScheduleTypes.Find(x => x.ScheduleTypeName == scFrequency).ScheduleTypeID;
                        expirationSchedule.ScheduleTypeID = (byte)expScRuleID;
                    }

                    else if (ddlOptions.SelectedValue.Equals("2"))
                    {
                        expirationSchedule.Frequency = Convert.ToInt16(txtRunDays.Text);
                        expirationSchedule.Value = txtMontDays.Text;
                        expirationSchedule.ScheduleTime = DateTime.Parse(txtStartRollingTime.Text).TimeOfDay;
                        var scMonthly = Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.MonthlyFrequency.ToString();
                        var expScRuleID = ListExpirationScheduleTypes.Find(x => x.ScheduleTypeName == scMonthly).ScheduleTypeID;
                        expirationSchedule.ScheduleTypeID = (byte)expScRuleID;
                    }
                    else if (ddlOptions.SelectedValue.Equals("3"))
                    {
                        expirationSchedule.Frequency = Convert.ToInt16(txtRunDays.Text);
                        expirationSchedule.Value = ddlDays.SelectedItem.Text;
                        expirationSchedule.ScheduleTime = DateTime.Parse(txtStartRollingTime.Text).TimeOfDay;
                        var scWeekly = Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.WeeklyFrequency.ToString();
                        var expScRuleID = ListExpirationScheduleTypes.Find(x => x.ScheduleTypeName == scWeekly).ScheduleTypeID;
                        expirationSchedule.ScheduleTypeID = (byte)expScRuleID;
                    }
                }
                else
                {
                    expirationSchedule.ScheduleMonth = Convert.ToByte(ddlMonth.SelectedItem.Value);
                    expirationSchedule.Value = txtMonthDays.Text;
                    expirationSchedule.ScheduleTime = DateTime.Parse(txtTmDtMonthDatewise.Text).TimeOfDay;
                    var scYearly = Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.Yearly.ToString();
                    var expScRuleID = ListExpirationScheduleTypes.Find(x => x.ScheduleTypeName == scYearly).ScheduleTypeID;
                    expirationSchedule.ScheduleTypeID = (byte)expScRuleID;
                }

                //Set Expiration BucketSeeding               
                if (rbtRecurring.Checked)
                {
                    expirationRule.ExpirationBucketSeeding = GetExpirationBucketSeeding();

                }
                expirationRule.ExpirationSchedule = expirationSchedule;
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                long.TryParse(querystringMenuId, out var menuIdValue);
                int loginUserId = Convert.ToInt32(Session["LoginUserId"]);

                //Save the expiration Rules
                DateTime.TryParseExact(txtCommonDateTime.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate);
                int result = dal.SaveExpirationRule(expirationRule, dtPlayers, loginUserId, menuIdValue, isUpdate, parsedDate);

                string errmsg = result == 1 ? Localize("ExpRuleErrMsg1")
                    : result == 2 ? Localize("ExpRuleErrMsg2")
                    : result == 2 ? Localize("ExpRuleErrMsg3") : "";

                if (!string.IsNullOrEmpty(errmsg))
                {
                    lblMessage.Text = errmsg;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    lblMessage.Text = isUpdate ? Localize("ErrMsgExpRuleUpdateSuccess") : Localize("ErrMsgExpRuleSaveSuccess");
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    SearchExpirationRule();
                    if (expirationRule.BalanceExpirationRuleId != -1 && lstExpirationRule.Items.FindByValue(expirationRule.BalanceExpirationRuleId.ToString()) != null)
                    {
                        lstExpirationRule.SelectedValue = expirationRule.BalanceExpirationRuleId.ToString();
                        lstExpirationRule_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        lstExpirationRule.SelectedIndex = -1;
                        ResetExpirationRule();
                    }
                }
            }
        }
        private Model.ExpirationBucketSeeding GetExpirationBucketSeeding()
        {
            List<Model.ConfigureExpirationRange> lstconfigureExpirationRang = new List<Model.ConfigureExpirationRange>();
            Model.ExpirationBucketSeeding expirationBucketSeeding = new Model.ExpirationBucketSeeding();
            Model.ConfigureExpirationRange configureExpirationRange;
            try
            {
                foreach (var rule in ListSeedBuckets)
                {
                    configureExpirationRange = new Model.ConfigureExpirationRange()
                    {
                        TypeID = rule.BucketSeedingRuleID,
                        TierID = rule.TierID,
                        MinValue = rule.MinValue,
                        MaxValue = rule.MaxValue,
                        Criteria = rule.BucketSeedingCriteria,
                        Value = rule.CriteriaValue,
                        CarryOverValue = rule.CarryOverValue,
                    };
                    if (rule.TempBucketSeedingRuleID == 0)
                        configureExpirationRange.TypeID = 0;

                    lstconfigureExpirationRang.Add(configureExpirationRange);
                }
                if (!string.IsNullOrEmpty(BucketSeedingID.Value))
                    expirationBucketSeeding.BucketSeedingID = Convert.ToInt16(BucketSeedingID.Value);

                expirationBucketSeeding.BalanceExpirationRuleID = Convert.ToInt16(hidExpirationRuleID.Value);
                if (rdRecBucketExp.Checked)
                {
                    expirationBucketSeeding.RecalculateTier = rdRecBucketExp.Checked;
                }
                if (rdResetTier.Checked)
                {
                    expirationBucketSeeding.RecalculateTier = !rdResetTier.Checked;
                }
                expirationBucketSeeding.ConfigureExpirationRange = lstconfigureExpirationRang;

                string BucketSeedingType = string.Empty;
                if (rbdRange.Checked)
                    BucketSeedingType = Localize("SeedTypeByRange");
                else if (rbdSeedBucket.Checked)
                    BucketSeedingType = Localize("SeedTypeByPlayer");
                else
                    BucketSeedingType = Localize("None");

                expirationBucketSeeding.BucketSeedingTypeID = ListSeedingTypes.Where(x => x.BucketSeedingType == BucketSeedingType).Select(y => y.BucketSeedingTypeID).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lbDownloadSampleXls_Click", "ExpirationRulesBucket", ex.Message);
            }

            return expirationBucketSeeding;
        }
        #endregion

        #region " UI Event"
        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }
        private void ApplyListBoxFilter()
        {
            SearchExpirationRule();
        }
        protected void lstExpirationRule_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayExpirationRule(Convert.ToInt64(lstExpirationRule.SelectedValue));
            pnlTab3.Enabled = true;
            pnlTab2.Enabled = true;
            pnlTab1.Enabled = true;
            btnSave.Visible = true;
        }
        protected void btnAddExpirationRule_Click(object sender, EventArgs e)
        {
            lstExpirationRule.SelectedIndex = -1;
            ResetExpirationRule();
            chkActive.Checked = true;
            hidExpirationRuleID.Value = "-1";
            IsBucketSeeded.Value = "-1";
            hidID.Value = "-1";
            hidTabName.Value = "Tab1";
            DisplayTab();
            ListSeedBuckets.Clear();
            gvBucketLimits.DataSource = ListSeedBuckets;
            gvBucketLimits.DataBind();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstExpirationRule.SelectedIndex = -1;
            ResetExpirationRule();
            chkActive.Checked = true;
            hidExpirationRuleID.Value = "-1";
            IsBucketSeeded.Value = "-1";
            hidID.Value = "-1";
            hidTabName.Value = "Tab1";
            DisplayTab();
        }
        protected void btnDeleteExpirationRule_Click(object sender, ImageClickEventArgs e)
        {
            lblMessage.Text = Localize("ErrExpRuleDeleMsg");
            chkActive.Checked = false;
            btnSave.Visible = true;
        }
        #endregion

        #region " TABS"

        protected void btnDfneExprtn_Click(object sender, EventArgs e)
        {
            hidTabName.Value = Localize("Tab1");
            DisplayTab();
        }

        protected void btnSchdle_Click(object sender, EventArgs e)
        {
            hidTabName.Value = Localize("Tab2");
            DisplayTab();
        }

        protected void btnBcktSdng_Click(object sender, EventArgs e)
        {
            if (Session["TierPointsBucketViewId"] != null && Convert.ToInt16(ddlBucketToExpire.SelectedValue) != Convert.ToInt16(Session["TierPointsBucketViewId"]))
            {
                dvTier.Visible = false;
            }
            else
            {
                dvTier.Visible = true;
            }
            hidTabName.Value = Localize("Tab3");
            btnRange.Enabled = false;
            btnUploadFile.Enabled = false;
            if (rbdRange.Checked)
            {
                btnRange.Enabled = true;
            }
            if (rbdSeedBucket.Checked)
            {
                btnUploadFile.Enabled = true;
            }
            DisplayTab();
        }
        private void DisplayTab()
        {
            pnlTab1.Visible = false;
            pnlTab2.Visible = false;
            pnlTab3.Visible = false;

            btnDfneExprtn.RemoveCssClass("active");
            btnSchdle.RemoveCssClass("active");
            btnBcktSdng.RemoveCssClass("active");

            switch (hidTabName.Value)
            {
                case "Tab1":
                    pnlTab1.Visible = true;
                    btnDfneExprtn.AddCssClass("active");
                    break;
                case "Tab2":
                    pnlTab2.Visible = true;
                    btnSchdle.AddCssClass("active");
                    break;
                case "Tab3":
                    pnlTab3.Visible = true;
                    btnBcktSdng.AddCssClass("active");
                    break;
            }
        }
        #endregion

        #region " Protected methods"
        protected void btnExpirationRule_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect(Localize("RedPageName"));
        }

        enum ActiveFilter { Active, Inactive, All }
        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            ApplyListBoxFilter();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            ApplyListBoxFilter();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            ApplyListBoxFilter();
        }

        protected void ddlRatingTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }

        protected void ddlAccrualBucketFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }

        protected void rbtExprPlyrInactve_CheckedChanged(object sender, EventArgs e)
        {
            DisableExpirationCntl();
            txtExprPlyrInactve.Enabled = true;
            ddlExprPlyrInactve.Enabled = true;
            btnBcktSdng.Visible = false;
        }

        protected void rbtExprOldrThn_CheckedChanged(object sender, EventArgs e)
        {
            DisableExpirationCntl();
            txtExprOldrThn.Enabled = true;
            ddlExprOldrThn.Enabled = true;
            btnBcktSdng.Visible = false;
        }

        protected void rbtExprOnDate_CheckedChanged(object sender, EventArgs e)
        {
            DisableExpirationCntl();
            txtFixedFromDate.Enabled = true;
            txtFixedFromTime.Enabled = true;
        }
        private void DisableExpirationCntl()
        {
            bool isVisible = false;
            txtFixedFromDate.Enabled = isVisible;
            txtFixedFromTime.Enabled = isVisible;
            txtFixedFromDate.Text = string.Empty;
            txtFixedFromTime.Text = string.Empty;

            txtExprOldrThn.Text = string.Empty;
            txtExprOldrThn.Enabled = isVisible;
            ddlExprOldrThn.Enabled = isVisible;
            ddlExprOldrThn.SelectedIndex = 0;

            txtExprPlyrInactve.Enabled = isVisible;
            ddlExprPlyrInactve.Enabled = isVisible;
            ddlExprPlyrInactve.SelectedIndex = 0;

            txtExpBlnceAftr.Text = string.Empty;
            txtExpBlnceAftr.Enabled = isVisible;
            btnBcktSdng.Visible = isVisible;
        }

        private void DisableScheduleControl()
        {
            bool isVisible = false;
            txtScheduleStartDate.Text = string.Empty;
            txtScheduleStartTime.Text = string.Empty;
            txtScheduleStartDate.Enabled = isVisible;
            txtScheduleStartTime.Enabled = isVisible;

            txtRunDays.Text = string.Empty;
            txtMontDays.Text = string.Empty;
            txtStartRollingTime.Text = string.Empty;
            ddlDays.SelectedIndex = 0;
            ddlOptions.SelectedIndex = 0;

            txtRunDays.Enabled = isVisible;
            txtMontDays.Enabled = isVisible;
            ddlOptions.Enabled = isVisible;
            ddlDays.Enabled = isVisible;
            txtStartRollingTime.Enabled = isVisible;
            txtCommonDateTime.Enabled = isVisible;
            txtCommonDateTime.Text = string.Empty;

            ddlMonth.SelectedIndex = 0;
            txtMonthDays.Text = string.Empty;
            txtTmDtMonthDatewise.Text = string.Empty;
            ddlMonth.Enabled = isVisible;
            txtMonthDays.Enabled = isVisible;
            txtTmDtMonthDatewise.Enabled = isVisible;
            btnBcktSdng.Visible = rbtRecurring.Checked;
        }
        protected void rbtRecurring_CheckedChanged(object sender, EventArgs e)
        {
            DisableExpirationCntl();
            btnBcktSdng.Visible = true;
            btnRange.Enabled = true;
        }
        protected void rbOneTime_CheckedChanged(object sender, EventArgs e)
        {
            DisableScheduleControl();
            txtScheduleStartDate.Enabled = true;
            txtScheduleStartTime.Enabled = true;

        }
        protected void rbDaily_CheckedChanged(object sender, EventArgs e)
        {
            DisableScheduleControl();
            txtRunDays.Enabled = txtMontDays.Enabled = ddlOptions.Enabled = ddlDays.Enabled = txtStartRollingTime.Enabled = txtCommonDateTime.Enabled = true;
        }
        protected void rbYearly_CheckedChanged(object sender, EventArgs e)
        {
            DisableScheduleControl();
            ddlMonth.Enabled = true;
            txtMonthDays.Enabled = true;
            txtTmDtMonthDatewise.Enabled = true;
            txtCommonDateTime.Enabled = true;
        }
        protected void rbtExpBlnceAftr_CheckedChanged(object sender, EventArgs e)
        {
            DisableExpirationCntl();
            txtExpBlnceAftr.Enabled = true;
            btnBcktSdng.Visible = false;
        }
        protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtMonthDays.Text = string.Empty;
            SetNoOfDaysForMonth();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchExpirationRule();
        }
        protected void btnRange_Click(object sender, EventArgs e)
        {
            ResetBucketLimit();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModalPopup();", true);
            pnlVoidCompModalPopup.Update();
        }
        /// <summary>
        /// Handles the Click event of the lbDownloadSampleXls control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>gvPropertyLimits
        protected void lbDownloadSampleXls_Click(object sender, EventArgs e)
        {
            try
            {
                Response.ContentType = "application/vnd.ms-excel";
                Response.AppendHeader("Content-Disposition", "attachment; filename=SeedBucket.xlsx");
                Response.TransmitFile(Server.MapPath("~/SampleDownloads/Limits/SeedBucket.xlsx"));
                Response.End();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lbDownloadSampleXls_Click", "ExpirationRulesBucket", ex.Message);
            }
        }
        protected void OnSelectedIndexChanged(object sender, EventArgs e)
        {
            ResetBucketLimit();

        }
        protected void gvBucketLimits_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[5].Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvBucketLimits, "Select$" + e.Row.RowIndex);
            }

        }
        protected void gvBucketLimits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = gvBucketLimits.Rows[index];

            short bucketPropertyId = Convert.ToInt16(gvBucketLimits.DataKeys[index]?.Value);
            var btnDelete = row.FindControl("btndel") as LinkButton;
            if (btnDelete != null)
            {
                var rangeList = ListSeedBuckets;
                var itemToRemove = ListSeedBuckets.Single(r => r.TempBucketSeedingRuleID == bucketPropertyId);
                rangeList.Remove(itemToRemove);
                gvBucketLimits.DataSource = ListSeedBuckets.OrderBy(x => x.MinValue).ToList();
                gvBucketLimits.DataBind();

            }
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModalPopup();", true);
            pnlVoidCompModalPopup.Update();
        }

        protected void BtnSeedSave_Click(object sender, EventArgs e)
        {
            var rangeList = ListSeedBuckets;
            lblError.Text = string.Empty;
            short maxTempBucketSeedingRuleID = 0;
            if (ValidateBucketLimit())
            {
                if (rangeList.Count > 0)
                {
                    maxTempBucketSeedingRuleID = rangeList.Max(t => t.TempBucketSeedingRuleID);
                    maxTempBucketSeedingRuleID++;
                }

                if (string.IsNullOrEmpty(hidTypeID.Value))
                {
                    BucketSeedingRange bucketSeedingRange = new BucketSeedingRange()
                    {
                        TempBucketSeedingRuleID = maxTempBucketSeedingRuleID,
                        BucketSeedingRuleID = 0,
                        BucketSeedingCriteria = ddlCriteria.SelectedValue,
                        CriteriaValue = Convert.ToDecimal(txtPercAmt.Text),
                        TierName = string.Empty,
                        MinMaxValue = string.Empty
                    };

                    bucketSeedingRange.GrdCriteriaValue = bucketSeedingRange.CriteriaValue == 0 ? string.Empty : Convert.ToString(bucketSeedingRange.CriteriaValue);

                    if (!string.IsNullOrEmpty(txtCriteria.Text))
                    {
                        bucketSeedingRange.CarryOverValue = Convert.ToInt32(txtCriteria.Text);
                        bucketSeedingRange.GrdCarryOverValue = bucketSeedingRange.CarryOverValue == 0 ? "" : Convert.ToString(bucketSeedingRange.CarryOverValue);
                    }
                    if (ddlTier.SelectedIndex > 0)
                    {
                        bucketSeedingRange.TierID = Convert.ToInt64(ddlTier.SelectedValue);
                        ddlTier.Items.FindByValue(ddlTier.SelectedValue);
                        bucketSeedingRange.TierName = ddlTier.SelectedItem.Text;
                    }
                    else
                    {
                        bucketSeedingRange.MinValue = Convert.ToInt32(txtMinVal.Text);
                        bucketSeedingRange.MaxValue = Convert.ToInt32(txtMaxVal.Text);
                        bucketSeedingRange.MinMaxValue = txtMinVal.Text.Trim() + "-" + txtMaxVal.Text.Trim();
                    }
                    ddlCriteria.Items.FindByValue(ddlCriteria.SelectedValue);
                    bucketSeedingRange.CriteriaName = ddlCriteria.SelectedItem.Text;


                    rangeList.Add(bucketSeedingRange);
                    ListSeedBuckets = rangeList;
                }
                else
                {
                    foreach (var range in ListSeedBuckets)
                    {
                        if (range.BucketSeedingRuleID == Convert.ToInt16(hidTypeID.Value))
                        {
                            range.TempBucketSeedingRuleID = range.BucketSeedingRuleID;

                            range.MinValue = Convert.ToInt32(txtMinVal.Text);
                            range.MaxValue = Convert.ToInt32(txtMaxVal.Text);
                            range.BucketSeedingCriteria = ddlCriteria.SelectedValue;
                            range.CriteriaValue = Convert.ToDecimal(txtPercAmt.Text);
                            range.CarryOverValue = Convert.ToInt32(txtCriteria.Text);
                            range.TierName = string.Empty;
                            range.MinMaxValue = string.Empty;
                            if (ddlTier.SelectedIndex > 0)
                            {
                                range.TierID = Convert.ToInt64(ddlTier.SelectedValue);
                                var tierid = ddlTier.Items.FindByValue(Convert.ToString(range.TierID));
                                range.TierName = tierid.Text;
                            }
                            else
                            {
                                range.MinValue = Convert.ToInt32(txtMinVal.Text);
                                range.MaxValue = Convert.ToInt32(txtMaxVal.Text);
                                range.MinMaxValue = txtMinVal.Text.Trim() + "-" + txtMaxVal.Text.Trim();
                            }

                            range.GrdCriteriaValue = range.CriteriaValue == 0 ? "" : Convert.ToString(range.CriteriaValue);

                            if (range.CarryOverValue == 0)
                                range.GrdCarryOverValue = "";
                            else
                                range.GrdCarryOverValue = Convert.ToString(range.CarryOverValue);


                            range.CriteriaName = ddlCriteria.Items.FindByValue(range.BucketSeedingCriteria).Text;
                        }

                    }
                }
                ListSeedBuckets = rangeList;
                ResetBucketLimit();
                hidTypeID.Value = "";
            }
            rangeList = ListSeedBuckets;
            gvBucketLimits.DataSource = rangeList.OrderBy(x => x.MinValue).ToList();
            gvBucketLimits.DataBind();

        }
        protected void BtnSeedCancel_Click(object sender, EventArgs e)
        {
            ResetBucketLimit();
        }

        #endregion

        #region " Private methods"
        private void SetNoOfDaysForMonth()
        {
            int currentMonth = Convert.ToInt32(ddlMonth.SelectedValue);
            int currentYear = DateTime.Now.Year;
            int days = DateTime.DaysInMonth(currentYear, currentMonth);
            txtMonthDays.Attributes.Add("max", days.ToString());
        }

        /// <summary>
        /// Binds the extended bucket tier.
        /// </summary>
        private void BindETier()
        {
            try
            {
                List<LookupInfo> tierList = OutletDAL.USP_UC_X_ADGroupMaxTierAdjustment_GetAvailableTiers(Session["ADGroupList"] as string);
                var tier = new LookupInfo { Name = DefaultDropDownItem, ID = -1 };
                tierList.Insert(0, tier);
                ddlTier.DataSource = tierList;
                ddlTier.DataTextField = "Name";
                ddlTier.DataValueField = "ID";
                ddlTier.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        private void BindGvBucketLimits(long expirationRuleID)
        {
            List<BucketSeedingRange> bucketSeedingRanges = dal.GetSeedBuckeRanges(Convert.ToInt16(expirationRuleID));
            List<BucketSeedingRange> rangeList = new List<BucketSeedingRange>();
            foreach (var range in bucketSeedingRanges)
            {
                BucketSeedingRange bucketSeedingRange = new BucketSeedingRange()
                {
                    TempBucketSeedingRuleID = range.BucketSeedingRuleID,
                    BucketSeedingRuleID = range.BucketSeedingRuleID,
                    TierID = range.TierID,
                    MinValue = range.MinValue,
                    MaxValue = range.MaxValue,
                    BucketSeedingCriteria = range.BucketSeedingCriteria,
                    CriteriaValue = range.CriteriaValue,
                    CarryOverValue = range.CarryOverValue
                };
                if (range.TierID > 0)
                {
                    ddlTier.Items.FindByValue(range.TierID.ToString());
                    bucketSeedingRange.TierName = ddlTier.Items.FindByValue(range.TierID.ToString()).Text;
                }
                else
                {
                    bucketSeedingRange.MinMaxValue = range.MinValue + "-" + range.MaxValue;
                }
                if (range.CriteriaValue == 0)
                    bucketSeedingRange.GrdCriteriaValue = "";
                else
                    bucketSeedingRange.GrdCriteriaValue = Convert.ToInt32(range.CriteriaValue).ToString();

                if (range.CarryOverValue == 0)
                    bucketSeedingRange.GrdCarryOverValue = "";
                else
                    bucketSeedingRange.GrdCarryOverValue = Convert.ToString(range.CarryOverValue);

                bucketSeedingRange.CriteriaName = ddlCriteria.Items.FindByValue(range.BucketSeedingCriteria).Text;

                rangeList.Add(bucketSeedingRange);
            }
            ListSeedBuckets.Clear();
            ListSeedBuckets = rangeList.OrderBy(x => x.MinValue).ToList();
            gvBucketLimits.DataSource = ListSeedBuckets;
            gvBucketLimits.DataBind();
            gvBucketLimits.Visible = true;
            rbdRange.Checked = ListSeedBuckets.Any();




        }
        private void ResetBucketLimit()
        {
            lblError.Text = "";
            txtCriteria.Enabled = true;
            txtMinVal.Text = string.Empty;
            txtMaxVal.Text = string.Empty;
            txtCriteria.Text = string.Empty;
            txtPercAmt.Text = string.Empty;
            ddlTier.Enabled = true;
            ddlTier.SelectedIndex = 0;
            ddlCriteria.Enabled = true;
            ddlCriteria.SelectedIndex = 0;
            hidTypeID.Value = "";
        }
        private bool ValidateBucketLimit()
        {

            if (ListSeedBuckets.Count > 0)
            {
                var rangeExists = ListSeedBuckets.Select(x => x.MinMaxValue).FirstOrDefault();
                var tierExists = ListSeedBuckets.Select(x => x.TierName).FirstOrDefault();
                if (!string.IsNullOrEmpty(rangeExists) && ddlTier.SelectedIndex > 0)
                {
                    ResetBucketLimit();
                    lblError.Text = Localize("BucketSeedValidCrtErrMsg");
                    return false;
                }

                if (!string.IsNullOrEmpty(tierExists) && (txtMinVal.Text.Length > 0 || txtMaxVal.Text.Length > 0))
                {
                    ResetBucketLimit();
                    lblError.Text = Localize("BucketSeedValidCrtErrMsg");
                    return false;
                }
                if (ListSeedBuckets.Where(x => x.TierName == ddlTier.SelectedItem.Text).FirstOrDefault() != null)
                {
                    ResetBucketLimit();
                    lblError.Text = Localize("DeleteExistingTierValues");
                    return false;
                }
            }

            lblError.Text = string.Empty;
            if (ddlCriteria.SelectedValue == "Fixed")
                txtCriteria.Enabled = false;

            if (txtMinVal.Text.Length <= 0 && txtMaxVal.Text.Length <= 0 && ddlTier.SelectedIndex <= 0)
            {
                lblError.Text = Localize("TierErrMsg");
                return false;
            }

            if (ddlTier.SelectedIndex <= 0)
            {
                if (txtMinVal.Text.Length <= 0)
                {
                    lblError.Text = Localize("MinValueErrMsg");
                    return false;
                }
                if (txtMaxVal.Text.Length <= 0)
                {
                    lblError.Text = Localize("MaxValueErrMsg");
                    return false;
                }
            }
            if (txtPercAmt.Text.Length <= 0 || Convert.ToInt32(txtPercAmt.Text) <= 0)
            {
                lblError.Text = Localize("PerFixErrMsg");
                txtPercAmt.Text = string.Empty;
                return false;
            }

            if (txtMinVal.Text.Length > 0 && txtMaxVal.Text.Length > 0)
            {
                if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtMinVal, Localize("ReqMinValue"), lblError)) return false;
                if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtMaxVal, Localize("ReqMaxValue"), lblError)) return false;

                var minValue = Convert.ToInt32(txtMinVal.Text);
                var maxValue = Convert.ToInt32(txtMaxVal.Text);

                if (minValue >= maxValue)
                {
                    lblError.Text = Localize("MaxValueValidErrMsg");
                    return false;
                }

                if (ListSeedBuckets.Count() > 0 && ListSeedBuckets != null)
                {
                    var maxValueList = ListSeedBuckets.Select(x => x.MaxValue).Max();
                    var minValueList = ListSeedBuckets.Select(x => x.MinValue).Min();

                    if (maxValue < minValueList)
                    {
                        return true;
                    }
                    else
                    {
                        var list = ListSeedBuckets.OrderBy(x => x.MinValue).ToList();
                        foreach (var item in list)
                        {
                            var itemMinValue = item.MinValue;
                            var itemMaxValue = item.MaxValue;
                            if (minValue > itemMinValue && minValue < itemMaxValue)
                            {
                                lblError.Text = Localize("MaxMinRangeErrMsg");
                                return false;
                            }
                            if (maxValue > itemMaxValue && maxValue < itemMaxValue)
                            {
                                lblError.Text = Localize("MaxMinRangeErrMsg");
                                return false;
                            }
                            if (minValue == itemMaxValue)
                            {
                                lblError.Text = Localize("MaxMinRangeErrMsg");
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }
        private DateTimeOffset GetDateTimeOffset()
        {
            TransactionTypeDal dal = new TransactionTypeDal();
            string dateTimeOffeset = dal.GetDateTimeOffSet();
            TimeSpan time = TimeSpan.Parse(dateTimeOffeset);
            var cdate = System.DateTime.Now;
            var year = cdate.Year;
            var month = cdate.Month;
            var day = cdate.Day;
            var hh = cdate.Hour;
            var mm = cdate.Minute;
            var ss = cdate.Second;
            var millis = Convert.ToInt32(cdate.ToString("fff"));
            DateTimeOffset dateTimeOffset = new DateTimeOffset(year, month, day, hh, mm, ss, millis, time);
            return dateTimeOffset;
        }
        /// <summary>
        /// Validate Excel File.
        /// </summary>
        /// <returns>UploadFilerRs</returns>
        private UploadFilerRs ValidateExcel()
        {
            string strExtension = string.Empty;
            StringBuilder message = new StringBuilder();
            DataSet dsFileContent = new DataSet();


            strExtension = Path.GetExtension(btnUploadFile.PostedFile.FileName);
            if (strExtension == ".xls" || strExtension == ".xlsx" || strExtension == ".csv")
            {
                string path = Server.MapPath(@"Uploads");
                string actualFileName = Path.GetFileName(btnUploadFile.PostedFile.FileName);
                string saveFileName = Guid.NewGuid().ToString();
                string completeFilePath = Path.Combine(path, saveFileName + strExtension);
                btnUploadFile.SaveAs(completeFilePath);
                dsFileContent = ExcelAsDataSet(completeFilePath, completeFilePath);
                File.Delete(completeFilePath);
                string error = dsFileContent != null && dsFileContent.Tables.Count > 0 ? ValidateDataSet(dsFileContent.Tables[0]) : "";
                if (!string.IsNullOrEmpty(error))
                {
                    message.Append(error);
                }
                else if (dsFileContent == null || dsFileContent.Tables.Count == 0 || dsFileContent.Tables[0] == null || dsFileContent.Tables[0].Rows.Count == 0)
                {
                    message.Append(Localize("InvalidFileUploadErrMsg"));
                }
                else
                {
                    var duplicateRecords = from dr in dsFileContent.Tables[0].AsEnumerable()
                                           group dr by new
                                           {
                                               Bucket = dr.Field<string>(Localize("ColNameUniversalId")),
                                           } into g
                                           where g.Count() > 1
                                           select g;
                    if (duplicateRecords.FirstOrDefault() != null)
                    {
                        message.Append(((message.Length > 0) ? " " : "") + Localize("ErrMsgDuplicateUId"));
                    }
                }
            }
            else
            {
                message.Append(Localize("ErrMsgFileType"));

            }
            UploadFilerRs uploadFilerRs = new UploadFilerRs();
            uploadFilerRs.Error = message;
            uploadFilerRs.Data = dsFileContent;
            return uploadFilerRs;
        }
        /// <summary>
        /// Converts Excel To DataSet.
        /// </summary>
        /// <param name="fileName">Excel File Name</param>
        /// <returns>DataSet</returns>
        private DataSet ExcelAsDataSet(string fileName, string filepath)
        {
            DataSet result = null;
            Excel.IExcelDataReader excelReader = null;
            if (fileName.ToLower().EndsWith(Localize("Typexls")))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (fileName.ToLower().EndsWith(Localize("Typexlsx")))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            else if (fileName.ToLower().EndsWith(Localize("TypeCsv")))
            {
                result = new DataSet();
                result.Tables.Add(CsvToDataTableNoHeader(filepath));
            }

            if (excelReader != null)
            {
                excelReader.IsFirstRowAsColumnNames = true;
                result = excelReader.AsDataSet();
            }

            if (result != null)
            {
                foreach (DataTable table in result.Tables)
                {
                    foreach (DataRow row in table.Rows)
                    {
                        if (string.IsNullOrEmpty(row.ItemArray[0].ToString()))
                        {
                            row.Delete();
                        }
                    }
                }

                for (int i = 0; i < result.Tables.Count; i++)
                {
                    result.Tables[i].AcceptChanges();
                }
            }
            return result;
        }
        private DataTable CsvToDataTableNoHeader(string filePath)
        {
            bool valid = true;
            string universalID = string.Empty;
            Int64 bucketBalance = 0;
            var csvDataTable = new DataTable();
            try
            {
                String[] csvData = File.ReadAllLines(filePath);
                csvDataTable.Columns.Add(Localize("ColNameUniversalId"), typeof(string));
                csvDataTable.Columns.Add(Localize("ColNameBucketBal"), typeof(string));
                for (int i = 0; i < csvData.Length; i++)
                {
                    DataRow row = csvDataTable.NewRow();

                    string[] colData = csvData[i].Split(',');

                    try
                    {
                        universalID = Convert.ToString(colData[0]).Trim();
                    }
                    catch (Exception ex)
                    {
                        valid = false;
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }
                    try
                    {
                        bucketBalance = Convert.ToInt64(colData[1].Trim());

                    }
                    catch (Exception ex)
                    {
                        valid = false;
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }

                    if (valid)
                    {
                        row[0] = universalID;
                        row[1] = bucketBalance;
                        csvDataTable.Rows.Add(row);
                    }

                }
                csvDataTable.AcceptChanges();
                //return the CSV DataTable
                File.Delete(filePath);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                throw ex;
            }
            return csvDataTable;
        }

        private string ValidateDataSet(DataTable dtSeedBuckets)
        {
            StringBuilder errorList = new StringBuilder();
            int count = 0;

            var columns = dtSeedBuckets.Columns;
            var isColumnsExist = (columns[0].ToString().Equals(Localize("ColNameUniversalId"), StringComparison.InvariantCultureIgnoreCase)
                && columns[1].ToString().Equals(Localize("ColNameBucketBal"), StringComparison.InvariantCultureIgnoreCase)) ? true : false;

            if (columns.Count != 2)
            {
                errorList.Append(Localize("ErrMsgInvalidColNo"));
                return errorList.ToString();
            }
            if (!isColumnsExist)
            {
                errorList.AppendLine(Localize("ErrMsgEnvalidColumn"));
                return errorList.ToString();
            }


            foreach (DataRow row in dtSeedBuckets.Rows)
            {
                count += 1;
                try
                {
                    var iSValidUId = string.IsNullOrEmpty(row[Localize("ColNameUniversalId")].ToString()) ? false :
                        row[Localize("ColNameUniversalId")].ToString().Trim().Length == Convert.ToInt32(Localize("UIDMaxLenght")) || row[Localize("ColNameUniversalId")].ToString().Trim().Length == Convert.ToInt32(Localize("UIDMinLenght")) ? true : false;

                    if (!iSValidUId)
                    {
                        errorList.AppendLine(Localize("ErrMsgInvUId") + count);
                    }

                }
                catch (Exception)
                {
                    errorList.AppendLine(Localize("ErrMsgInvUId") + count);
                }
                try
                {
                    if (Convert.ToInt64(row[Localize("ColNameBucketBal")]) < 0)
                    {
                        errorList.AppendLine(Localize("ErrMsgInvBucketBal") + count);
                    }

                }
                catch (Exception)
                {
                    errorList.AppendLine(Localize("ErrMsgInvBucketBal") + count);
                }
            }

            return errorList.ToString();
        }

        protected void ddlOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            OptionVisibilityOnConditional();
            if (ddlOptions.SelectedValue == "3")
            {
                DayOfWeek defaultDay = DayOfWeek.Monday;
                DateTime today = DateTime.Now;
                int daysToAdd = ((int)defaultDay - (int)today.DayOfWeek + 7) % 7;
                if (daysToAdd == 0) daysToAdd = 7;
                DateTime nextDay = today.AddDays(daysToAdd);

                txtCommonDateTime.Text = nextDay.ToString("dd/MM/yyyy");
                ddlDays.SelectedValue = ((int)defaultDay).ToString();

                string script = $@"
                            $(function () {{
                                setValidDay('{defaultDay}');
                            }});";

                ScriptManager.RegisterStartupScript(this, this.GetType(), "SetWeekDefaults", script, true);
            }
        }

        private void OptionVisibilityOnConditional()
        {
            if (ddlOptions.SelectedValue.Equals("3", StringComparison.InvariantCultureIgnoreCase))
            {
                dvMnDys.Visible = false;
                dvddlDays.Visible = true;
            }
            else if (ddlOptions.SelectedValue.Equals("2", StringComparison.InvariantCultureIgnoreCase))
            {
                dvMnDys.Visible = true;
                dvddlDays.Visible = false;
            }
            else
            {
                dvMnDys.Visible = false;
                dvddlDays.Visible = false;
            }
        }

        /// <summary>
        /// Read Excel Data Rows
        /// </summary>
        /// <param name="dtSeedBuckets">Excel Data Table</param>
        /// <returns>List of seed data</returns>
        private DataTable ReadExcelData(DataTable dtSeedBuckets)
        {
            string universalID = string.Empty;
            Decimal bucketBalance = 0;
            DataTable dtBulkData = new DataTable();
            dtBulkData.Columns.Add(Localize("ColBalanceExpirationRuleID"), typeof(short));
            dtBulkData.Columns.Add(Localize("ColPropertyID"), typeof(long));
            dtBulkData.Columns.Add(Localize("ColUniversalPlayerID"), typeof(string));
            dtBulkData.Columns.Add(Localize("ColAmount"), typeof(decimal));
            dtBulkData.Columns.Add(Localize("ColInsertedBy"), typeof(int));
            dtBulkData.Columns.Add(Localize("ColInsertedDTO"), typeof(DateTimeOffset));

            foreach (DataRow row in dtSeedBuckets.Rows)
            {
                universalID = Convert.ToString(row[Localize("ColNameUniversalId")]).Trim();
                bucketBalance = Convert.ToDecimal(row[Localize("ColNameBucketBal")]);
                DataRow dtrow = dtBulkData.NewRow();
                dtrow[Localize("ColPropertyID")] = Convert.ToInt64(Session["DefaultProp"]);
                dtrow[Localize("ColUniversalPlayerID")] = universalID;
                dtrow[Localize("ColAmount")] = bucketBalance;
                dtrow[Localize("ColInsertedDTO")] = GetDateTimeOffset();
                dtBulkData.Rows.Add(dtrow);
            }
            return dtBulkData;
        }

        private class UploadFilerRs
        {
            public StringBuilder Error { get; set; }
            public DataSet Data { get; set; }
        }
        #endregion
    }

}
