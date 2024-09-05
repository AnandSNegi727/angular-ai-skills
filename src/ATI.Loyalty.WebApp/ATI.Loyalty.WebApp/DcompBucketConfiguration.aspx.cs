using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Dcomp;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI.WebControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.WebApp
{
    public partial class DcompBucketConfiguration : BasePage
    {
        SessionInfo objSessionInfo;
        private GroupPermissionInfo groupPermission = null;

        #region Protected Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("MANAGEDISCRETIONARYCOMP", "Discretionary Comp Bucket Configuration", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    SearchPitBuckets();
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        protected void btnActive_Click(object sender, EventArgs e)
        {
            SearchPitBuckets();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            SearchPitBuckets();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            SearchPitBuckets();
        }
        protected void lstPitBucket_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindAdtRangeGroup();
                SetMessage(false, false, string.Empty);
                int.TryParse(lstPitBucket.SelectedValue, out int bucketViewId);
                DcompBucketAdtRange adtRangeMapping = ApiHelper.RestApiAccess.GetPitBucketAdtMapping(bucketViewId);
                if (adtRangeMapping != null && adtRangeMapping.ADTRangeGroupID > 0)
                {
                    ddlAdtRangeGroup.SelectedValue = adtRangeMapping.ADTRangeGroupID.ToString();
                    rblCalculationBasis.SelectedValue = adtRangeMapping.CalculationBasis.ToString();
                    rbCalculationType.SelectedValue = adtRangeMapping.CalculationType.ToString();
                }
                else
                {
                    rblCalculationBasis.ClearSelection();
                    rbCalculationType.ClearSelection();
                    ddlAdtRangeGroup.SelectedValue = "0";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                SetMessage(true, false, ex.Message);
            }
        }

        protected void btnPitConfiguration_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DcompBucketConfiguration.aspx?Child={querystringMenuId ?? string.Empty}");
        }
        protected void btnConfiguration_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DcompBucketParameter.aspx?Child={querystringMenuId ?? string.Empty}");
        }
        protected void btnMatrix_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DcompBucketAdtMatrix.aspx?Child={querystringMenuId ?? string.Empty}");
        }

        protected void btnManageADTRanges_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DiscretionaryComp.aspx?Child={querystringMenuId ?? string.Empty}");
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchPitBuckets();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int.TryParse(lstPitBucket.SelectedValue, out int bucketViewId);
                int.TryParse(ddlAdtRangeGroup.SelectedValue, out int adtRangeGroupId);
                var calculationBasis = rblCalculationBasis.SelectedValue.ToCharArray();
                var calculationType = rbCalculationType.SelectedValue.ToCharArray();

                if (bucketViewId == 0)
                {
                    SetMessage(true, false, Localize("SelectPitBucket"));
                }
                else if (adtRangeGroupId == 0)
                {
                    SetMessage(true, false, Localize("SelectAdtRangeGroup"));
                }
                else if (calculationBasis.Length == 0)
                {
                    SetMessage(true, false, Localize("SelectCalculationBasis"));
                }
                else if (calculationType.Length == 0)
                {
                    SetMessage(true, false, Localize("SelectCalculationBType"));
                }
                else
                {
                    (var success, var message) = ApiHelper.RestApiAccess.AddOrUpdatePitBucketAdtRange(new DcompBucketAdtRange() { BucketViewID = bucketViewId, CalculationBasis = calculationBasis[0], ADTRangeGroupID = adtRangeGroupId, CalculationType = calculationType[0] });
                    if (success)
                        SetMessage(false, true, Localize("SaveMessage"));
                    else
                        SetMessage(true, false, message);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                SetMessage(true, false, ex.Message);
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DcompBucketConfiguration.aspx?Child={querystringMenuId ?? string.Empty}");
        }
        #endregion

        #region Private Methods
        private void BindAdtRangeGroup()
        {
            try
            {
                List<ADTGroup> adtGroups = ApiHelper.RestApiAccess.GetADTGroups();
                adtGroups = adtGroups.FindAll(x => x.Active);
                ddlAdtRangeGroup.DataSource = adtGroups;
                ddlAdtRangeGroup.DataTextField = "ADTRangeGroupName";
                ddlAdtRangeGroup.DataValueField = "ADTRangeGroupID";
                ddlAdtRangeGroup.DataBind();
                ddlAdtRangeGroup.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        private void SearchPitBuckets()
        {
            try
            {
                var pitBucketViews = GetPitBucketViews();
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text))
                {
                    case ActiveFilter.Active:
                        pitBucketViews = pitBucketViews.FindAll(x => x.IsActive);
                        break;
                    case ActiveFilter.Inactive:
                        pitBucketViews = pitBucketViews.FindAll(x => !x.IsActive);
                        break;
                    case ActiveFilter.All:
                        break;
                }
                pitBucketViews = pitBucketViews?.OrderBy(x => x.Name).ToList();
                lstPitBucket.DataSource = pitBucketViews;
                lstPitBucket.DataTextField = "DisplayName";
                lstPitBucket.DataValueField = "Id";
                lstPitBucket.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<BucketViewInfo> GetPitBucketViews()
        {
            try
            {
                List<BucketInfo> bucketsList = BucketApiHandler.ApiAccess.GetAllExtendedBuckets().FindAll(x => x.IsPointInTime);
                bucketsList?.ToList().ForEach(x =>
                {
                    if ((x.EarningEndDateTime != null || x.EarningEndDateTime != DateTime.MinValue)
                    && (x.RedeemEndDateTime != null || x.RedeemEndDateTime != DateTime.MinValue)
                    && x.EarningEndDateTime < WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]))
                    && x.RedeemEndDateTime < WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"])))
                    {
                        bucketsList.Remove(x);
                    }
                });
                List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                List<BucketViewInfo> list = new List<BucketViewInfo>();

                extendedBucketViewList.ForEach(item =>
                {
                    if (bucketsList.Exists(x => x.BucketViewInfos?.Any(y => y.BucketViewId == item.Id) == true) && item.IsDefaultBucketView)
                    {
                        list.Add(item);
                    }
                });

                return list;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return new List<BucketViewInfo>();
            }
        }

        private void SetMessage(bool error, bool success, string message)
        {
            errormessage.Visible = error;
            successmessage.Visible = success;
            lblSuccessMessage.Text = success ? message : string.Empty;
            lblErrorMessage.Text = error ? message : string.Empty;
        }
        #endregion
        
    }
}