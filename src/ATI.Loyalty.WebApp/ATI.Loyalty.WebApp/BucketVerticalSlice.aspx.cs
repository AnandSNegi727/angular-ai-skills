using System;
using System.Collections.Generic;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using Entity;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using System.Linq;
using Ati.Buckets.Models.BO.BucketStore;
using System.Web;
using System.Reflection;
using System.Web.UI.WebControls;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class BucketVerticalSlice : BasePage
    {
        #region Private Constants

        private const string BucketVerticalSlicePage = "BucketVerticalSlice";
        private const string BgColor = "bg-color";
        private const string BtnExtendedBucket = "btnEBDefinition";
        private const string BtnExtendedBucketTier = "btnEBTierDefinition";
        private const string BtnExtendedBucketLimits = "btnEBLimits";
        private const string DeleteBucketMessage = "Delete will make the bucket inactive, do you wish to proceed?";

        #endregion Private Constants

        #region Variables

        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo objSessionInfo;

        #endregion Variables

        #region Properties

        /// <summary>
        /// Gets or sets the bucket list.
        /// </summary>
        /// <value>
        /// The bucket list.
        /// </value>
        private List<SearchBucket> BucketList
        {
            get => (List<SearchBucket>)ViewState["BucketList"];
            set => ViewState["BucketList"] = value;
        }

        public BucketLookup BucketLookUps
        {
            get
            {
                return BucketApiHandler.ApiAccess.GetBucketLookUps();
            }
        }

        #endregion Properties

        #region Page Events

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization("VIEWBUCKET ", "VIEW BUCKET", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
                {


                    if (!IsPostBack)
                    {
                        hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];

                        //After Secondary Authorization to save buckets
                        if (Session[PLAYER_FUNCTION] != null)
                        {
                            PlayerFunction func = Session[PLAYER_FUNCTION] as PlayerFunction;
                            if (func.Authorized && !func.IsDeleteRequest)
                            {
                                SaveBucketAfterAuthorization(func.BucketInfo);
                            }
                            else if (func.Authorized && func.IsDeleteRequest)
                            {
                                DeleteEBucket(func.BucketInfo.ID);
                            }
                        }
                        else
                        {

                            if (Session["PlayerId"] != null)
                                Session["PlayerId"] = null;
                            SearchBucket(true);
                            btnAddExtendedBucket_Click(sender, null);
                        }
                        BindBucketMasterInfo(BucketLookUps);
                    }
                    SetBucketPermissions();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstBucket control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstBucket_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Text = "";
            if (!lstBucket.SelectedValue.Contains("E"))
            {
                ResetTab();
            }
            else
            {
                var selectedId = lstBucket.SelectedValue.Remove(0, 1);
                pnlExtendedBucketDetails.Visible = true;
                pnlExtendedBucketTab.Visible = true;
                pnlExtendedBucketTierTab.Visible = false;
                pnlExtendedBucketLimitsTab.Visible = false;
                EnableDisableForSeededBucket(true, IsSeededBucket = false);
                ResetExtendedBucket();
                ResetExtendedBucketTier();
                ResetExtendedButtonTab();
                btnEBDefinition.AddCssClass("bg-color");
                DisplayExtendedBucket(Convert.ToInt32(selectedId));
            }
            SetBucketPermissions();
        }

        #endregion Page Events

        #region Private Methods

        /// <summary>
        /// Sets the Bucket List.
        /// </summary>
        private void SetBucketList(List<SearchBucket> bucketList)
        {
            bucketList = bucketList?.OrderBy(x => x.BucketName).ToList();
            lstBucket.Items.Clear();
            lstBucket.DataSource = bucketList;
            lstBucket.DataTextField = "BucketName";
            lstBucket.DataValueField = "BucketValue";
            lstBucket.DataBind();

            //Tooltip for all items of listbox
            foreach (ListItem lst in lstBucket.Items)
            {
                lst.Attributes.Add("title", lst.Text);
            }
        }

        /// <summary>
        /// Searches the bucket.
        /// </summary>
        private void SearchBucket(bool isForceReload = false)
        {
            try
            {
                var searchBucketEntity = new List<SearchBucket>();
                List<BucketInfo> buckets = BucketApiHandler.ApiAccess.GetAllExtendedBuckets(isForceReload);
                int.TryParse(Convert.ToString(buckets?.FirstOrDefault()?.ID), out int bucketId);
                BucketApiHandler.ApiAccess.GetBucketById(bucketId, isForceReload);

                if (buckets != null)
                {

                    if (ddlStatus.SelectedValue.Equals("Active", StringComparison.InvariantCultureIgnoreCase))
                    {
                        buckets = buckets.FindAll(x => x.IsActive && x.EarningBeginDateTime <= DateTime.Now);
                    }
                    else if (ddlStatus.SelectedValue.Equals("Inactive", StringComparison.InvariantCultureIgnoreCase))
                    {
                        buckets = buckets.FindAll(x => !x.IsActive);
                    }
                    else if (ddlStatus.SelectedValue.Equals("Not started", StringComparison.InvariantCultureIgnoreCase))
                    {
                        buckets = buckets.FindAll(x => x.EarningBeginDateTime > DateTime.Now);
                    }
                    else if (ddlStatus.SelectedValue.Equals("Expired", StringComparison.InvariantCultureIgnoreCase))
                    {
                        buckets = buckets.FindAll(x => (x.EarningEndDateTime != null || Convert.ToDateTime(x.EarningEndDateTime) != DateTime.MinValue)
                                                    && (x.RedeemEndDateTime != null || Convert.ToDateTime(x.RedeemEndDateTime) != DateTime.MinValue)
                                                    && Convert.ToDateTime(x.EarningEndDateTime) < DateTime.Now
                                                    && Convert.ToDateTime(x.RedeemEndDateTime) < DateTime.Now);
                    }
                    buckets.ForEach(item =>
                    {
                        var searchBucket = new SearchBucket
                        {
                            BucketValue = "E" + Convert.ToString(item.ID),
                            BucketName = item.Name
                        };
                        searchBucketEntity.Add(searchBucket);
                    });
                }
                BucketList = searchBucketEntity;
                SetBucketList(BucketList);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Resets the tab.
        /// </summary>
        private void ResetTab()
        {
            pnlExtendedBucketDetails.Visible = false;
        }



        #endregion Private Methods


    }
}