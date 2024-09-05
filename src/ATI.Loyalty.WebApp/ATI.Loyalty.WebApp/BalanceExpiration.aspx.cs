using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.Enums;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BO = Ati.Buckets.Models.BO;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class BalanceExpiration : BasePage
    {        
        #region " Private Variables"
        private readonly PropertyManager _objPropertyManager = new PropertyManager();
        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
        private static List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewInfo;
        BalanceExpirationDAL balanceExpirationDAL = new BalanceExpirationDAL();
        private static int saveStatus = 1;
        static string prevPage = String.Empty;
        #endregion

        #region Variables
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo = null;
        #endregion Variables

        #region " Protected methods"
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("BALANCEEXPIRATIONFLAG", "BALANCE EXPIRATION EXCEPTION", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    if (Request != null && Request.UrlReferrer != null)
                    {
                        prevPage = Request.UrlReferrer.ToString();

                    }
                    var playerId = Convert.ToString(Session["PlayerId"]);

                    if (string.IsNullOrEmpty(playerId))
                    {
                        Response.Redirect(prevPage);
                    }
                    BindAllBuckes();
                }
            }
        }
        /// <summary>
        /// Handles the Click event of the BtnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                txtBucketFilter.Text = "";
                MoveOutlet(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnAdd_Click", "BalanceExpiration", ex.Message);
            }

        }
        /// <summary>
        /// Handles the Click event of the Btnremove control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                txtBucketFilter.Text = string.Empty;
                MoveOutlet(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnAdd_Click", this.GetType().Name, ex.Message);
            }

        }

        /// <summary>
        /// Handles the Click event of the BtnAddall control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnAddall_Click(object sender, EventArgs e)
        {
            try
            {
                var leftlistItems = lstBuckets.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();
                var rightlistItems = lstBucketsExp.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();

                rightlistItems.AddRange(leftlistItems);
                rightlistItems = rightlistItems.OrderBy(x => x.DisplayName).ToList();

                leftlistItems.Clear();
                BindListBox(leftlistItems, rightlistItems);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnAddall_Click", "BalanceExpiration", ex.Message);
            }


        }

        /// <summary>
        /// Handles the Click event of the BtnRemoveall control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnRemoveall_Click(object sender, EventArgs e)
        {
            try
            {
                var leftlistItems = lstBuckets.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();
                var rightlistItems = lstBucketsExp.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();

                leftlistItems.AddRange(rightlistItems);
                leftlistItems = leftlistItems.OrderBy(x => x.DisplayName).ToList();

                rightlistItems.Clear();

                BindListBox(leftlistItems, rightlistItems);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnRemoveall_Click", "BalanceExpiration", ex.Message);
            }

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
                if (lstBucketsExp.Items.Count <= 0)
                {
                    lblError.Text = Localize("BucketsSelectErrMsg");
                    return;
                }
                var selectedIds = lstBucketsExp.Items.OfType<ListItem>().Select(x => Convert.ToInt16(x.Value)).ToList();
                List<int> bucketViewIds = new List<int>();
                short menuIdValue = (short)InterfacesEnum.OasisLoyaltyWeb;
                int loginUserId = Convert.ToInt32(Session["LoginUserId"]);

                BO.BalanceExpiration balanceExpiration = new BO.BalanceExpiration()
                {
                    PlayerId = Convert.ToInt64(hdPlayerId.Value),
                    BucketViewIds = selectedIds,
                    PropertyId = Convert.ToInt64(Session["DefaultProp"]),
                    InterFaceId = Convert.ToInt16(menuIdValue),
                    UserId = loginUserId

                };

                int result = balanceExpirationDAL.ApplyExceptions(balanceExpiration);
                if (result == saveStatus)
                {
                    lblError.Text = Localize("AppliedExcpSuccessMsg");
                    lblError.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblError.Text = Localize("AppliedExcpErrMsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "BalanceExpiration", ex.Message);
            }

        }

        /// <summary>
        /// Handles the Click event of the btnRemoveExp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRemoveExp_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedIds = lstBucketsExp.Items.OfType<ListItem>().Select(x => Convert.ToInt16(x.Value)).ToList();
                List<int> bucketViewIds = new List<int>();
                short menuIdValue = (short)InterfacesEnum.OasisLoyaltyWeb;
                int loginUserId = Convert.ToInt32(Session["LoginUserId"]);
                int playerID = Convert.ToInt32(Session["PlayerId"]);
                BO.BalanceExpiration balanceExpiration = new BO.BalanceExpiration()
                {
                    PlayerId = Convert.ToInt64(hdPlayerId.Value),
                    PropertyId = Convert.ToInt64(Session["DefaultProp"]),
                    InterFaceId = Convert.ToInt16(menuIdValue),
                    UserId = loginUserId
                };
                int result = balanceExpirationDAL.ApplyExceptions(balanceExpiration);
                if (result == saveStatus)
                {
                    lblError.Text = Localize("RemoveExcpSuccessMsg");
                    lblError.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblError.Text = Localize("RemoveExcpErrMsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
                BindAllBuckes();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnRemoveExp_Click", "BalanceExpiration", ex.Message);
            }

        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {                
                Response.Redirect(prevPage);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCancel_Click", "BalanceExpiration", ex.Message);
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion

        #region " Private methods"
        /// <summary>
        /// Moves the outlet.
        /// </summary>
        /// <param name="isAdd">if set to true or false</param>
        private void MoveOutlet(bool isAdd)
        {

            var leftlistItems = lstBuckets.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();
            var rightlistItems = lstBucketsExp.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();

            if (isAdd)//items added to right list
            {
                var selectedItems = lstBuckets.Items.OfType<ListItem>().Where(r => r.Selected).Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();

                rightlistItems.AddRange(selectedItems);
                rightlistItems = rightlistItems.OrderBy(x => x.DisplayName).ToList();

                leftlistItems.RemoveAll(x => selectedItems.Any(y => y.Id == x.Id));
                leftlistItems.OrderBy(x => x.DisplayName).ToList();
            }
            else //items removed to right list
            {
                var selectedItems = lstBucketsExp.Items.OfType<ListItem>().Where(r => r.Selected).Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();

                leftlistItems.AddRange(selectedItems);
                leftlistItems = leftlistItems.OrderBy(x => x.DisplayName).ToList();

                rightlistItems.RemoveAll(x => selectedItems.Any(y => y.Id == x.Id));
                rightlistItems.OrderBy(x => x.DisplayName).ToList();
            }
            BindListBox(leftlistItems, rightlistItems);
        }

        /// <summary>
        /// Bind Lists.
        /// </summary>    
        private void BindAllBuckes()
        {
            try
            {
                long playerId = Convert.ToInt64(Session["PlayerId"]);
                if (!string.IsNullOrEmpty(hdPlayerId.Value))
                    playerId = Convert.ToInt64(hdPlayerId.Value);
                else
                    hdPlayerId.Value = playerId.ToString();

                BindBuckets();
                var balanceExpirations = balanceExpirationDAL.GetExceptions(playerId);
                List<Buckets> lstBucket = new List<Buckets>();
                lstBucket.AddRange(bucketViewInfo.Select(x => new Buckets { Id = x.Id.ToString(), DisplayName = x.DisplayName }).ToList());

                BindBucketToExpire(balanceExpirations);

                lstBucket.RemoveAll(x => balanceExpirations.Any(y => y.DisplayName.Trim() == x.DisplayName.Trim()));
                lstBuckets.Items.Clear();
                lstBuckets.AppendDataBoundItems = true;
                lstBuckets.DataSource = lstBucket.OrderBy(x => x.DisplayName);
                lstBuckets.DataTextField = "DisplayName";
                lstBuckets.DataValueField = "Id";
                lstBuckets.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAllBuckes", "BalanceExpiration", ex.Message);
            }
        }
        private void BindBucketToExpire(List<Ati.Buckets.Models.BO.BalanceExpiration> balanceExpirations)
        {

            List<Buckets> lstBucket = new List<Buckets>();
            lstBucket.AddRange(bucketViewInfo.Select(x => new Buckets { Id = x.Id.ToString(), DisplayName = x.DisplayName }).ToList());
            var rightlistItems = lstBucket.Where(x => balanceExpirations.Any(y => y.DisplayName.Trim() == x.DisplayName.Trim())).ToList();
            lstBucketsExp.Items.Clear();
            lstBucketsExp.AppendDataBoundItems = true;
            lstBucketsExp.DataSource = rightlistItems.OrderBy(x => x.DisplayName); ;
            lstBucketsExp.DataTextField = "DisplayName";
            lstBucketsExp.DataValueField = "Id";
            lstBucketsExp.DataBind();
        }
        private void BindListBox(List<Buckets> leftlistItems, List<Buckets> rightlistItems)
        {
            lstBuckets.Items.Clear();
            lstBuckets.AppendDataBoundItems = true;
            lstBuckets.DataSource = leftlistItems;
            lstBuckets.DataTextField = "DisplayName";
            lstBuckets.DataValueField = "Id";
            lstBuckets.DataBind();

            lstBucketsExp.Items.Clear();
            lstBucketsExp.AppendDataBoundItems = true;
            lstBucketsExp.DataSource = rightlistItems;
            lstBucketsExp.DataTextField = "DisplayName";
            lstBucketsExp.DataValueField = "Id";
            lstBucketsExp.DataBind();

        }

        #endregion

        #region " Bind/Validate BucketView Status & Permission "

        /// <summary>
        /// Bind/Validate BucketView Status & Permission.
        /// </summary>     
        public void BindBuckets()
        {
            try
            {
                List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> lstValidBucketViews = new List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo>();
                if (bucketViewInfo == null)
                {
                    List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                    if (extendedBucketViewList != null)
                    {
                        extendedBucketViewList = extendedBucketViewList.Where(x =>
                            x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                        lstValidBucketViews = bucketViewInfo = ValidateBucketViews(extendedBucketViewList);
                    }
                }
                else
                {
                    lstValidBucketViews = bucketViewInfo;
                }
                lstBuckets.Items.Clear();
                lstBuckets.AppendDataBoundItems = true;
                lstBuckets.DataSource = lstValidBucketViews.OrderBy(x => x.DisplayName);
                lstBuckets.DataTextField = "DisplayName";
                lstBuckets.DataValueField = "Id";
                lstBuckets.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindBuckets", "BalanceExpiration", ex.Message);
            }

        }

        private List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>();
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });
            extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
            var bucketViewsWithActiveBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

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

            var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();

            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            List<BucketViewInfo> lstBucketViewInfo = new List<BucketViewInfo>();
            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                if (!dictFreePlay.ContainsKey(x.Id))
                {
                    bool isFreeplay = info != null && info.IsFreeplay;
                    dictFreePlay.Add(x.Id, isFreeplay);
                }
                if (!dictAuthorisation.ContainsKey(x.Id))
                {
                    bool isFunctionAuth = info != null && info.IsFunctionalAuthorization;
                    dictAuthorisation.Add(x.Id, isFunctionAuth);
                }
                bool isFreeplayBucket = info != null && info.IsFreeplay;
                if (!isFreeplayBucket)
                    lstBucketViewInfo.Add(x);
            });

            return lstBucketViewInfo.OrderBy(x => x.DisplayName).ToList();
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

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        #endregion

    }
}