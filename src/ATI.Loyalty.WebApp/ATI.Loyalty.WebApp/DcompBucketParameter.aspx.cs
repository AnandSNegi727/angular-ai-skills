using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Dcomp;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI.WebControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.WebApp
{
    public partial class DcompBucketParameter : BasePage
    {
        #region Variable Declaration
        SessionInfo sessionInfo;
        private GroupPermissionInfo groupPermission = null;
        #endregion

        #region Protected Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("MANAGEDISCRETIONARYCOMP", "Manage Configuration", ref sessionInfo, ref groupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    SearchPitBuckets();
                    LoadProperties();
                    LoadCompBasis();
                    LoadCompMethod();
                }
                SetMessage(false, false, string.Empty);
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
                ResetData();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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

        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int.TryParse(lstPitBucket.SelectedValue, out int bucketViewId);
                long.TryParse(ddlProperty.SelectedValue, out long propertyId);
                if (bucketViewId == 0)
                {
                    SetMessage(true, false, Localize("InvalidBucket"));
                }
                else if (propertyId == 0)
                {
                    SetMessage(true, false, Localize("InvalidProperty"));
                }
                else
                {
                    var pitParams = ApiHelper.RestApiAccess.GetPitBucketParams(bucketViewId, propertyId);
                    ddlCompBasis.SelectedValue = pitParams.CompBasisID.ToString();
                    ddlCompMethod.SelectedValue = pitParams.CompMethodID.ToString();
                    txtBasisQuantity.Text = pitParams.BasisQty.ToString();
                    txtConsiderQuantity.Text = pitParams.ConsiderQty.ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                lstPitBucket.ClearSelection();
                ResetData();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int.TryParse(lstPitBucket.SelectedValue, out int bucketViewId);
                long.TryParse(ddlProperty.SelectedValue, out long propertyId);
                int.TryParse(ddlCompBasis.SelectedValue, out int compBasisId);
                int.TryParse(ddlCompMethod.SelectedValue, out int compMethodId);
                int.TryParse(txtBasisQuantity.Text, out var basisQuantity);
                int.TryParse(txtConsiderQuantity.Text, out var considerQuantity);

                if (bucketViewId == 0)
                {
                    SetMessage(true, false, Localize("InvalidBucket"));
                }
                else if (propertyId == 0)
                {
                    SetMessage(true, false, Localize("InvalidProperty"));
                }
                else if (compBasisId == 0)
                {
                    SetMessage(true, false, Localize("InvalidCompBasis"));
                }
                else if (compMethodId == 0)
                {
                    SetMessage(true, false, Localize("InvalidCompMethod"));
                }
                else if (IsInvalidNumber(txtConsiderQuantity.Text))
                {
                    SetMessage(true, false, Localize("InvalidConsiderQuantity"));
                }
                else if (IsInvalidNumber(txtBasisQuantity.Text))
                {
                    SetMessage(true, false, Localize("InvalidBasisQuantity"));
                }
                else
                {
                    DcompBucketConfigurations pitConfigurations = new DcompBucketConfigurations()
                    {
                        BucketViewID = bucketViewId,
                        PropertyID = propertyId,
                        DcompBucketParam = new DcompBucketParamConfiguration()
                        {
                            CompBasisID = compBasisId,
                            CompMethodID = compMethodId,
                            ConsiderQty = considerQuantity,
                            BasisQty = basisQuantity,
                            Active = true
                        },
                        UserId = (int)BucketApiHandler.SessionUserId,
                        CreatedBy = sessionInfo.LoginName,
                        CreatedDate = DateTime.Now
                    };
                    (bool isSuccess, string message) = ApiHelper.RestApiAccess.AddOrUpdatePitBucketParams(pitConfigurations);
                    if (isSuccess)
                    {
                        SetMessage(false, true, Localize("SaveMessage"));
                    }
                    else
                    {
                        SetMessage(true, false, message);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        #endregion

        #region Private Methods
        private void ResetData()
        {
            txtBasisQuantity.Text = string.Empty;
            txtConsiderQuantity.Text = string.Empty;
            ddlCompBasis.SelectedValue = "0";
            ddlCompMethod.SelectedValue = "0";
            ddlProperty.SelectedValue = "0";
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

        private void LoadProperties()
        {
            ConfigurationPropertyManager configurationPropertyManager = new ConfigurationPropertyManager();
            UserSessionManager objUserSessionManager = new UserSessionManager();
            DataSet filteredDataSet = new DataSet();
            try
            {
                var adsgroup = Convert.ToString(Session["ADGroupList"]);
                var logInProperties = Convert.ToString(Session["LoginProperties"]);
                var globalPrivilege = objUserSessionManager.ADGroupValidateGlobal(adsgroup);
                var dsProperty = configurationPropertyManager.getConfigurationPropertyWithCasinoCode(null, true);

                if (dsProperty != null && dsProperty.Tables.Count > 0 && globalPrivilege)
                {
                    var filteredData = dsProperty.Tables[0].AsEnumerable().Where(r => r.Field<bool?>("Active") == true && r.Field<bool?>("DiscComp") == true);
                    if(filteredData != null && filteredData.Count() > 0)
                    {
                        filteredData = filteredData.OrderBy(r => r.Field<string>("PropertyName"));
                        filteredDataSet.Tables.Add(filteredData.CopyToDataTable());
                    }
                }
                else if (dsProperty != null && dsProperty.Tables.Count > 0)
                {
                    var filterProperty = logInProperties.Split(',').Where(s => !string.IsNullOrEmpty(s.Trim())).Select(s => s.Trim()).ToArray();
                    var filteredData = dsProperty.Tables[0].AsEnumerable()
                        .Where(r => r.Field<bool>("Active") &&
                        r.Field<bool>("DiscComp") &&
                        filterProperty.Any(f => f == r.Field<long>("PropertyID").ToString()));

                    if (filteredData != null && filteredData.Count() > 0)
                    {
                        filteredData = filteredData.OrderBy(r => r.Field<string>("PropertyName"));
                        filteredDataSet.Tables.Add(filteredData.CopyToDataTable());
                    }
                }

                if (filteredDataSet != null && filteredDataSet.Tables.Count > 0)
                {
                    ddlProperty.DataSource = filteredDataSet;
                    ddlProperty.DataTextField = "PropertyName";
                    ddlProperty.DataValueField = "PropertyID";
                    ddlProperty.DataBind();
                    ddlProperty.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));
                }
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

        private void LoadCompBasis()
        {
            var discretionaryCompDal = new DisCompDAL();
            List<LookupInfo> stList = discretionaryCompDal.GetCompBasisList();
            ddlCompBasis.DataSource = stList;
            ddlCompBasis.DataTextField = "Name";
            ddlCompBasis.DataValueField = "ID";
            ddlCompBasis.DataBind();

            ddlCompBasis.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));
        }
        private void LoadCompMethod()
        {
            var discretionaryCompDal = new DisCompDAL();
            List<LookupInfo> stList = discretionaryCompDal.GetCompMethodList();
            ddlCompMethod.DataSource = stList;
            ddlCompMethod.DataTextField = "Name";
            ddlCompMethod.DataValueField = "ID";
            ddlCompMethod.DataBind();

            ddlCompMethod.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));
        }

        /// <summary>
        /// Hide/Show appropriate messages on UI
        /// </summary>
        /// <param name="error"></param>
        /// <param name="success"></param>
        /// <param name="message"></param>
        private void SetMessage(bool error, bool success, string message)
        {
            errormessage.Visible = error;
            successmessage.Visible = success;
            lblSuccessMessage.Text = success ? message : string.Empty;
            lblErrorMessage.Text = error ? message : string.Empty;
        }

        private bool IsInvalidNumber(string decimalValue)
        {
            int tmp;
            if (!int.TryParse(decimalValue, out tmp) || tmp < 0)
                return true;
            else
                return false;
        }
        #endregion


    }
}