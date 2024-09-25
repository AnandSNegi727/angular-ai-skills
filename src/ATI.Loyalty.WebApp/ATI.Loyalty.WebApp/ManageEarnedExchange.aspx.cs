using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using Ati.Buckets.Models.BO.BucketView;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Enums;
using BUSINESS.ExtendedBucketModels;
using BUSINESS.Utility;
using ATI.Loyalty.WebApp.CommonHelper;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageEarnedExchange : BasePage
    {
        private enum ActiveFilter
        { Active, Inactive, All }


        SessionInfo _objGetSessionInfo = null;
        GroupPermissionInfo _objGroupPermission = null;


        private List<ManageEarnedExchangeEntity> lstErnedExchange
        {
            get { return (ViewState["lstErnedExchange"] != null) ? (List<ManageEarnedExchangeEntity>)ViewState["lstErnedExchange"] : null; }
            set { ViewState["lstErnedExchange"] = value; }
        }

        private readonly ManageEarnedExchangeDAL _dal = new ManageEarnedExchangeDAL();

        private const string EXCHANGE_SUCESS = "Exchange plan saved sucessfully.";
        private const string EXCHANGE_DUPLICATE = "Duplicate exchange plan name.";
        private readonly string EXCHANGE_DUPLICATE_SET = "Another active exchange plan {0} between same buckets already exists";

        protected void Page_Load(object sender, EventArgs e)
        {

            if (this.ValidatePageOnInitialization("MANAGEOVERFLOWEARN", "Manage Earned Exchange", ref _objGetSessionInfo, ref _objGroupPermission, CommonPopup))
            {


                if (!IsPostBack)
                {
                    try
                    {
                        SetAccessMenuID();
                        BindProperty();
                        BindSourceBucketView();
                        EnableDisable(false);
                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        SearchEarnedExchange();
                        cmbFromBucketView_SelectedIndexChanged(null, null);
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("Page_Load", "ManageEarnedExchange", ex.Message);
                    }
                }
                Tooltip(cmbFromBucketView);
                Tooltip(cmbToBucketView);
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        private void SetAccessMenuID()
        {
            try
            {
                List<MenuDetailsInfo> menuList = MenuDAL.getAccessMenu(Session["ADGroupList"] as string, false);
                MenuId = Convert.ToInt64(menuList?.Find(x => x.MenuName.ToUpper() == MenuName)?.MenuId);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SetAccessMenuID", "ManageEarnedExchange", ex.Message);
            }
        }

        #region Properties

        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        private long MenuId = 0;
        private const string MenuName = "MANAGEEARNEDEXCHANGE";

        #endregion Properties

        #region Events

        protected void chkConfigureByProperty_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ddlPropertyName.Enabled = chkConfigureByProperty.Checked;
                if (!chkConfigureByProperty.Checked)
                    ddlPropertyName.SelectedValue = "0";

                //if (cmbFromBucketView.SelectedIndex > 0)
                //{
                //    BindToBucketViews(0);
                //}
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("chkConfigureByProperty_CheckedChanged", "ManageEarnedExchange", ex.Message);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateControl())
                {
                    Int64 returnData = 0;
                    var objManageEarned = new ManageEarnedExchangeEntity();
                    var objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
                    string userName = objgetSessionInfo.LoginName;
                    objManageEarned.Name = txtOverflowEarningName.Text;
                    objManageEarned.Description = txtDescription.Text;
                    if (Convert.ToInt64(ddlPropertyName.SelectedValue) > 0)
                    {
                        objManageEarned.PropertyID = Convert.ToInt64(ddlPropertyName.SelectedValue);
                    }
                    objManageEarned.FromBucketViewID = Convert.ToInt16(cmbFromBucketView.SelectedValue);
                    objManageEarned.ToBucketViewID = Convert.ToInt16(cmbToBucketView.SelectedValue);
                    objManageEarned.Ratio = Convert.ToDecimal(txtEarningValue.Text);
                    objManageEarned.Active = Convert.ToBoolean(chkActive.Checked ? 1 : 0);
                    long earningExchangeId;
                    var selectedID = lstEarningView.SelectedValue;
                    long.TryParse(selectedID, out earningExchangeId);
                    long ID = string.IsNullOrEmpty(earningExchangeId.ToString()) ? 0 : Convert.ToInt64(earningExchangeId);
                    objManageEarned.ID = ID;
                    objManageEarned.UserId = SessionUserId;
                    objManageEarned.MenueId = 87;
                    returnData = _dal.SaveManageEarnedExchange(objManageEarned);

                    if (returnData > 0)
                    {
                        ddlExtStatus.SelectedValue = "All";
                        ddlExtStatus_SelectedIndexChanged(null, null);
                        try
                        {
                            lstEarningView.SelectedValue = returnData.ToString();
                            SearchEarnedExchange();
                            DisplayEarnedExchange(returnData);
                            EnableDisable(true);
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog("lstEarningView_SelectedIndexChanged", "ManageEarnedExchange", ex.Message);
                        }
                        lblMessage.Text = EXCHANGE_SUCESS;
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                    }
                    else if(returnData == -100)
                    {
                        lblMessage.Text = "Requested earned exchange already exist.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        lblMessage.Text = "Record not saved successfully.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ManageEarnedExchange", "btnSave_Click", ex.Message);
            }
        }

        private bool ValidateControl()
        {
            lblMessage.ForeColor = System.Drawing.Color.Red;
            if (string.IsNullOrEmpty(txtOverflowEarningName.Text.Trim())) { txtOverflowEarningName.Focus(); lblMessage.Text = "Overflow Earning Exchange name is required"; return false; }

            if (cmbFromBucketView.SelectedValue == string.Empty || cmbFromBucketView.SelectedItem == null)
            {
                lblMessage.Text = "Please select a From bucket.";
                cmbFromBucketView.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtEarningValue.Text.Trim())) { txtEarningValue.Focus(); lblMessage.Text = "Earning is required"; return false; }

            if (cmbToBucketView.SelectedValue == string.Empty || cmbToBucketView.SelectedItem == null)
            {
                lblMessage.Text = "Please select a To Bucket.";
                cmbToBucketView.Focus();
                return false;
            }
            // Checks the duplicate earning exchange plan name
            long selExcId = string.IsNullOrEmpty(lstEarningView.SelectedValue) ? 0 : Convert.ToInt64(lstEarningView.SelectedValue);
            if (selExcId > 0 && ViewState["Name"] != null)
            {
                string selExcName = ViewState["Name"].ToString();

                if (!selExcName.Equals(txtOverflowEarningName.Text.Trim()) && IsEarningExchangeExist(txtOverflowEarningName.Text.Trim())) return false;
                else if (chkActive.Checked == true && IsEarningExchangeExist(Convert.ToInt32(cmbFromBucketView.SelectedValue), Convert.ToInt32(cmbToBucketView.SelectedValue), selExcId)) return false;
            }
            else if (IsEarningExchangeExist(txtOverflowEarningName.Text.Trim())) return false;

            //Check if bucketView Is Valid
           string sourceBucketViewMessage = IsBucketViewValid(Convert.ToInt32(cmbFromBucketView.SelectedValue));
           if (!string.IsNullOrEmpty(sourceBucketViewMessage))
           {
                lblMessage.Text = sourceBucketViewMessage;
                cmbFromBucketView.Focus();
                return false;
            }

            string targetBucketViewMessage = IsBucketViewValid(Convert.ToInt32(cmbToBucketView.SelectedValue));
            if (!string.IsNullOrEmpty(targetBucketViewMessage))
            {
                lblMessage.Text = targetBucketViewMessage;
                cmbToBucketView.Focus();
                return false;
            }

            if (chkConfigureByProperty.Checked && ddlPropertyName.SelectedIndex == 0) { ddlPropertyName.Focus(); lblMessage.Text = "Please select a Property."; return false; }
            return true;
        }

        private string IsBucketViewValid(int bucketViewId)
        {
            string message = string.Empty;
            var bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews()?.Where(b => b.IsActive && (!b.PrimaryBucketViewId.HasValue || b.PrimaryBucketViewId == 0)).ToList();
            List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> bucketsCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            var currentDefaultPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            var selectedBucketView = bucketViewCollection.Where(x => x.Id == bucketViewId).FirstOrDefault();
            foreach(var bucketViewInfo in selectedBucketView.BucketInfo)
            {
                var bucketInfo = bucketsCollection.Where(x => x.ID == bucketViewInfo.Id).FirstOrDefault();
                if (!bucketInfo.IsActive)
                {
                    message = "Bucket view cannot be saved as it has one/more inactive buckets.";
                    break;
                }
                else if (bucketInfo.EarningEndDateTime < currentDefaultPropertyDateTime)
                {
                    message = "Bucket view cannot be saved as it has one/more expired buckets.";
                    break;
                }
                else if ((bucketInfo.EarningEndDateTime != null || bucketInfo.EarningEndDateTime != DateTime.MinValue)
                    && (bucketInfo.RedeemEndDateTime != null || bucketInfo.RedeemEndDateTime != DateTime.MinValue)
                    && bucketInfo.EarningEndDateTime < currentDefaultPropertyDateTime
                    && bucketInfo.RedeemEndDateTime < currentDefaultPropertyDateTime)
                {
                    message = "Bucket view cannot be saved as it has one/more expired buckets.";
                    break;
                }
            }
            return message;
        }

        // Check duplicate earning exchange name
        private bool IsEarningExchangeExist(string Name)
        {
            bool isDuplicate = false;
            if (lstErnedExchange != null && lstErnedExchange.Count > 0)
            {
                var existingExchange = lstErnedExchange.Where(x => x.Name.Equals(Name)).ToList();
                if (existingExchange != null && existingExchange.Count > 0)
                {
                    lblMessage.Text = EXCHANGE_DUPLICATE;
                    isDuplicate = true;
                }
            }
            return isDuplicate;
        }

        // Check exchange bucket set is already exist or not
        private bool IsEarningExchangeExist(int frombucketid, int tobucketid, long bucketconversionid)
        {
            bool isDuplicate = false;
            if (lstErnedExchange != null && lstErnedExchange.Count > 0)
            {
                var existingExchange = lstErnedExchange.Where(x => x.FromBucketViewID == frombucketid && x.ToBucketViewID == tobucketid && x.ID != bucketconversionid && x.Active == true).ToList();
                if (existingExchange.Count == 0)
                {
                    existingExchange = lstErnedExchange.Where(x => x.FromBucketViewID == tobucketid && x.ToBucketViewID == frombucketid && x.ID != bucketconversionid && x.Active == true).ToList();
                }

                if (chkConfigureByProperty.Checked && ddlPropertyName.SelectedIndex > 0)
                {
                    existingExchange = existingExchange.Where(x => x.PropertyID == Convert.ToInt64(ddlPropertyName.SelectedValue)).ToList();
                }
                else
                {
                    existingExchange = existingExchange.Where(x => x.PropertyID == 0).ToList();
                }

                if (existingExchange != null && existingExchange.Count > 0)
                {
                    var exchange = existingExchange.FirstOrDefault();
                    lblMessage.Text = string.Format(EXCHANGE_DUPLICATE_SET, exchange.Name.ToString());
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    isDuplicate = true;
                }
            }
            return isDuplicate;
        }

        protected void lstEarningView_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DisplayEarnedExchange(Convert.ToInt64(lstEarningView.SelectedValue));
                EnableDisable(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstEarningView_SelectedIndexChanged", "ManageEarnedExchange", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            long ID = string.IsNullOrEmpty(lstEarningView.SelectedValue) ? 0 : Convert.ToInt64(lstEarningView.SelectedValue);
            if (!IsChange(ID))
            {
                ResetEarnedexchange();
                EnableDisable(false);
            }
        }

        /// <summary>
        /// Method is to check navigate of page with saving the records while inserting and updating exchange.
        /// </summary>
        /// <param name="bucketconversionid"></param>
        /// <returns></returns>
        private bool IsChange(long bucketconversionid)
        {
            bool isChange = false;

            if ((!string.IsNullOrEmpty(txtOverflowEarningName.Text)
              || !string.IsNullOrEmpty(txtDescription.Text)
              || !string.IsNullOrEmpty(txtEarningValue.Text.Trim())
              || cmbFromBucketView.SelectedIndex > 0
              || cmbToBucketView.SelectedIndex > 0)
              && bucketconversionid == 0)
            {
                isChange = true;
            }
            else if (bucketconversionid > 0)
            {
                var exchange = lstErnedExchange.Where(x => x.ID == bucketconversionid).SingleOrDefault();
                string propertyid = exchange.PropertyID.ToString();

                if (!exchange.Name.Equals(txtOverflowEarningName.Text.ToString())
                || !exchange.Description.Equals(txtDescription.Text.Trim())
                || string.IsNullOrEmpty(cmbFromBucketView.SelectedValue)
                || !(exchange.FromBucketViewID == Convert.ToInt32(cmbFromBucketView.SelectedValue))
                || string.IsNullOrEmpty(cmbToBucketView.SelectedValue)
                || !(exchange.ToBucketViewID == Convert.ToInt32(cmbToBucketView.SelectedValue))
                || !exchange.Ratio.ToString().Equals(txtEarningValue.Text.Trim())
                || (!propertyid.Equals("0") && exchange.PropertyID.ToString() == ddlPropertyName.SelectedValue)
                )
                {
                    isChange = true;
                }
            }

            return isChange;
        }

		protected void cmbFromBucketView_SelectedIndexChanged(object sender, EventArgs e)
		{
			short toBucketViewId = 0;
			if (lstEarningView != null && lstEarningView.SelectedIndex > 0)
			{
				toBucketViewId = lstErnedExchange.Find(x => x.ID.ToString() == lstEarningView.SelectedValue)?.ToBucketViewID ?? 0;
			}
			BindToBucketViews(toBucketViewId);
		}

        #endregion Events

        #region Methods

        private void BindProperty()
        {
            ConfigBucketDetailManager objConfigBucketDetailManager = new ConfigBucketDetailManager();
            DataSet ds = objConfigBucketDetailManager.GetAllProperty();
            if (ds != null && ds.Tables.Count > 0)
            {
                DataRow dr = ds.Tables[0].NewRow();
                dr["PropertyName"] = "Select Property";
                dr["PropertyID"] = 0;
                ds.Tables[0].Rows.InsertAt(dr, 0);
                ddlPropertyName.DataSource = ds;
                ddlPropertyName.DataTextField = "PropertyName";
                ddlPropertyName.DataValueField = "PropertyID";
                ddlPropertyName.DataBind();
            }
        }

        /// <summary>
        /// Gets the Default Bucket views which are Active and not started and Universal Tier is not added
        /// </summary>
        private void BindSourceBucketView()
        {
            var fromBucket = GetAllBukcetViews(false);
            if (fromBucket != null && fromBucket.Count > 0)
            {
                cmbFromBucketView.DataSource = fromBucket;
                cmbFromBucketView.DataValueField = "BucketViewId";
                cmbFromBucketView.DataTextField = "BucketViewName";
                cmbFromBucketView.DataBind();
                cmbFromBucketView.SelectedIndex = -1;
            }
            else
            {
                cmbFromBucketView.Items.Clear();
            }
        }

        /// <summary>
        /// Displays bucketview name on mouse hover
        /// </summary>
        /// <param name="lc"></param>
        private void Tooltip(DropDownList cmb)
        {
            for (int d = 0; d < cmb.Items.Count; d++)
            {
                cmb.Items[d].Attributes.Add("title", cmb.Items[d].Text);
            }
        }

        /// <summary>
        /// Gets the Bucket views ( Default & Universal Promo ) which are Active and not started
        /// </summary>
        private void BindToBucketViews(int tobucketviewid = 0)
        {
            cmbToBucketView.Items.Clear();
            var toBucketView = GetAllBukcetViews(true);
            if (toBucketView != null && toBucketView.Count > 0)
            {
                RemoveBucketViews(Convert.ToInt32(cmbFromBucketView.SelectedValue), ref toBucketView, tobucketviewid);

                cmbToBucketView.DataSource = toBucketView;
                cmbToBucketView.DataValueField = "BucketViewId";
                cmbToBucketView.DataTextField = "BucketViewName";
                cmbToBucketView.DataBind();
                cmbToBucketView.SelectedIndex = -1;
                Tooltip(cmbToBucketView);
            }
            else
            {
                cmbToBucketView.Items.Clear();
            }
            updPnlBctVw.Update();
        }

        // Remove bucket view from destination bucket view which is already saved and selected
        private void RemoveBucketViews(int selectedBucket, ref List<BucketViewPermission> lst, int tobucketview = 0)
        {
            List<int> values = new List<int>();
            List<ManageEarnedExchangeEntity> existingExchange = new List<ManageEarnedExchangeEntity>();

			existingExchange = lstErnedExchange.Where(x => x.Active && x.FromBucketViewID == (short)selectedBucket).ToList();

            if (chkConfigureByProperty.Checked && ddlPropertyName.SelectedIndex > 0)
            {
                existingExchange = existingExchange.Where(x => x.PropertyID == Convert.ToInt64(ddlPropertyName.SelectedValue)).ToList();
            }

            existingExchange.ForEach(exc =>
            {
                if (exc.FromBucketViewID == selectedBucket && exc.ToBucketViewID != tobucketview)
                {
                    values.Add(exc.ToBucketViewID);
                }
                else if (exc.ToBucketViewID == selectedBucket)
                {
                    values.Add(exc.FromBucketViewID);
                }
            });

            values.Add(selectedBucket);

            foreach (int val in values)
            {
                var item = lst.Where(x => x.BucketViewId == val).SingleOrDefault();
                lst.Remove(item);
            }
        }

        private List<BucketViewPermission> GetAllBukcetViews(bool IsUniversalPromo)
        {
            List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> bucketInfo = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            var bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews()?.Where(b =>
                b.IsActive && (!b.PrimaryBucketViewId.HasValue || b.PrimaryBucketViewId == 0)).ToList();

            // getting default bucket view, bucket having active and not started
            if (bucketViewCollection != null)
            {
                bucketViewCollection = ValidateBucketViews(bucketViewCollection);
            }            

            bucketViewCollection = bucketViewCollection != null ? BucketViewHelper.FilterOutPointInTimeBucketViews(bucketViewCollection) : bucketViewCollection;
            List<BucketViewInfo> bucketViewList = bucketViewCollection;
            var bucketViews = new List<BucketViewPermission>();

            if (bucketViewList != null && bucketViewList.Count > 0)
            {
                bucketViewList.ForEach(b =>
                {
                    bucketViews.Add(new BucketViewPermission()
                    {
                        BucketViewId = b.Id,
                        BucketViewName = b.DisplayName
                    });
                });
            }

            return bucketViews.OrderBy(x => x.BucketViewName).ToList();
        }

        private List<BucketViewInfo> ValidateBucketViews(List<BucketViewInfo> bucketViewsList)
        {
            // Get all Defaultbucketviews who not part of any consolidated bucket view
            List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> buckets = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            List<BucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            buckets.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });

            List<BucketViewInfo> lstBucketViewInfo = new List<BucketViewInfo>();           

            extendedBucketViewList.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = buckets?.FirstOrDefault(y => y.ID == id);
                bool isFreeplayBucket = info != null && info.IsFreeplay;
                if (!isFreeplayBucket)
                    lstBucketViewInfo.Add(x);
            });

            var bucketViewsWithActiveBuckets = lstBucketViewInfo.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView && !x.IsConsolidatedBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private void EnableDisable(bool IsEnabled)
        {
            cmbFromBucketView.Enabled = IsEnabled;
            cmbToBucketView.Enabled = IsEnabled;
            if (chkConfigureByProperty.Checked)
                ddlPropertyName.Enabled = true;
            else
                ddlPropertyName.Enabled = false;
            txtDescription.Enabled = IsEnabled;
            txtEarningValue.Enabled = IsEnabled;
            chkConfigureByProperty.Enabled = IsEnabled;
            txtOverflowEarningName.Enabled = IsEnabled;
            lblMessage.Text = string.Empty;
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }

            var bucketStatuses = new[] {BucketStatus.Active,BucketStatus.Expired,BucketStatus.Inactive,BucketStatus.NotStarted,BucketStatus.Started};
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime, isManageEarnedExchange:true);
            return status;
        }

        private void SearchEarnedExchange()
        {
            try
            {
                var EarnedExchange = lstErnedExchange = ManageEarnedExchangeDAL.GetAllManageEarning();
                EarnedExchange = EarnedExchange.OrderBy(x => x.Name).ToList();
                if (txtFilter.Text != "") lstErnedExchange = lstErnedExchange.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));

                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), hidActiveFilter.Value.ToString()))
                {
                    case ActiveFilter.Active:
                        EarnedExchange = EarnedExchange.FindAll(x => x.Active);
                        break;

                    case ActiveFilter.Inactive:
                        EarnedExchange = EarnedExchange.FindAll(x => !x.Active);
                        break;

                    case ActiveFilter.All:
                        break;
                }
                lstEarningView.DataSource = EarnedExchange;
                lstEarningView.DataTextField = "Name";
                lstEarningView.DataValueField = "ID";
                lstEarningView.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchTierExpirationRules", "ManageEarnedExchange", ex.Message);
            }
        }

        private void ApplyListBoxFilter()
        {
            SearchEarnedExchange();
        }

        /// <summary>
        /// Populate earning exchange details by conversion id
        /// </summary>
        /// <param name="id"></param>
        private void DisplayEarnedExchange(long id)
        {
            int assignedbucketviewid = 0;
            ResetEarnedexchange();
            var data = new ManageEarnedExchangeEntity();
            data = lstErnedExchange.Where(m => m.ID == id).FirstOrDefault();
            txtOverflowEarningName.Text = data.Name.ToString();
            txtDescription.Text = data.Description.ToString();
            ddlPropertyName.SelectedValue = Convert.ToString(data.PropertyID);
            cmbFromBucketView.SelectedValue = Convert.ToString(data.FromBucketViewID);
            assignedbucketviewid = Convert.ToInt32(cmbFromBucketView.SelectedValue);
            BindToBucketViews(Convert.ToInt32(data.ToBucketViewID));
            cmbToBucketView.SelectedValue = Convert.ToString(data.ToBucketViewID);
            txtEarningValue.Text = Convert.ToString(data.Ratio);
            chkActive.Checked = data.Active;
            if (ddlPropertyName.SelectedValue == "0")
                chkConfigureByProperty.Checked = false;
            else
                chkConfigureByProperty.Checked = true;

            ViewState["Name"] = data.Name.ToString().Trim();
            EnableDisable(true);
        }

        /// <summary>
        /// Reset filter setting
        /// </summary>
        private void ResetEarnedexchange()
        {
            txtFilter.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtOverflowEarningName.Text = string.Empty;
            txtEarningValue.Text = string.Empty;
            cmbFromBucketView.SelectedIndex = -1;
            ddlPropertyName.SelectedIndex = 0;
            cmbToBucketView.SelectedIndex = -1;
            chkActive.Checked = true;
            chkConfigureByProperty.Checked = false;
            ddlPropertyName.Enabled = false;
            ViewState["Name"] = string.Empty;
        }

        #endregion Methods

        #region filter

        protected void ddlExtStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlExtStatus.SelectedValue == "All")
            {
                hidActiveFilter.Value = ActiveFilter.All.ToString();
            }
            else if (ddlExtStatus.SelectedValue == "Active")
            {
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
            }
            else if (ddlExtStatus.SelectedValue == "Inactive")
            {
                hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            }
            ApplyListBoxFilter();
        }

        #endregion filter

        protected void ddlPropertyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cmbToBucketView.Items.Clear();
            //if (ddlPropertyName.SelectedIndex > 0 && cmbFromBucketView.SelectedIndex > 0)
            //{
            //    BindToBucketViews(0);
            //}
        }

        protected void btnEBucketCancel_Yes_Click(object sender, EventArgs e)
        {
            long ID = string.IsNullOrEmpty(lstEarningView.SelectedValue) ? 0 : Convert.ToInt64(lstEarningView.SelectedValue);
            ResetEarnedexchange();
            if (ID > 0)
            {
                DisplayEarnedExchange(ID);
            }
        }

        protected void btnAddEarningExchange_Click(object sender, EventArgs e)
        {
            try
            {
                ResetEarnedexchange();
                EnableDisable(true);
                lstEarningView.ClearSelection();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddEarningExchange_Click", "ManageEarnedExchange", ex.Message);
            }
        }
    }
}