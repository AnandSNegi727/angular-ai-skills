using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Point;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Business.PlayerArchiveModels;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Resources;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity;
using Infragistics.Web.UI.GridControls;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class EVTViewBlock : BasePage
    {
        #region " Private constants"
        /// <summary>
        /// The default property
        /// </summary>
        private const string DEFAULT_PROP = "DefaultProp";
        /// <summary>
        /// The update status player identifier
        /// </summary>
        private const string UPDATE_STATUS_PLAYER_ID = "UpdateStatusPlayerIDs";
        /// <summary>
        /// The update wait status
        /// </summary>
        private const string UPDATE_WAIT_STATUS = "UpdateWaitStatus";
        /// <summary>
        /// The comma
        /// </summary>
        private const string COMMA = ",";
        /// <summary>
        /// The update status
        /// </summary>
        private const string UPDATE_STATUS = "UpdateStatus";
        /// <summary>
        /// The record saved successfully
        /// </summary>
        private const string RECORD_SAVED_SUCCESSFULLY = "Record saved successfully.";
        /// <summary>
        /// The user session data
        /// </summary>
        private const string USER_SESSION_DATA = "UserSessionData";
        /// <summary>
        /// The group permissions
        /// </summary>
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        /// <summary>
        /// The event schedule blockid
        /// </summary>
        private const string EVENT_SCHEDULE_BLOCKID = "EventScheduleBlockID";
        /// <summary>
        /// The master eventid
        /// </summary>
        private const string MASTER_EVENTID = "MasterEventId";

        /// <summary>
        /// The please select CSV
        /// </summary>
        private const string PLEASE_SELECT_CSV = "Please Select A CSV File";
        /// <summary>
        /// The please select access type
        /// </summary>
        private const string PLEASE_SELECT_ACCESS_TYPE = "Please Select An Access Type";
        /// <summary>
        /// My fu n1
        /// </summary>
        private const string MY_FUN1 = "MyFun1";
        /// <summary>
        /// The uploads
        /// </summary>
        private const string UPLOADS = "~/Uploads/";
        /// <summary>
        /// The not saved
        /// </summary>
        private const string NOT_SAVED = "Not Saved";
        /// <summary>
        /// The player upload successfully
        /// </summary>
        private const string PLAYER_UPLOAD_SUCCESSFULLY = "Player Uploaded Successfully";

        /// <summary>
        /// The close upper level popup
        /// </summary>
        private const string CLOSE_UPPER_LEVEL_POPUP = "CloseUpperLevelPopup";
        /// <summary>
        /// The no data present
        /// </summary>
        private const string NO_DATA_PRESENT = "No Data Present In List";
        /// <summary>
        /// The unsupported file type
        /// </summary>
        private const string UNSUPPORTED_FILE_TYPE = "Unsupported File Type";
        /// <summary>
        /// Something went wrong
        /// </summary>
        private const string SOMETHING_WENT_WRONG = "Something went wrong. Please try again later";
        /// <summary>
        /// The one
        /// </summary>
        private const string ONE = "1";
        /// <summary>
        /// The CSV
        /// </summary>
        private const string CSV = "csv";
        /// <summary>
        /// The player identifier required
        /// </summary>
        private const string PLAYER_ID_REQUIRED = "Player ID is Required";
        /// <summary>
        /// The player with tier cant be added
        /// </summary>
        private const string PLAYER_WITH_TIER_CANT_BE_ADDED = "Player with this tier cannot be added.";
        /// <summary>
        /// The seat not available
        /// </summary>
        private const string SEAT_NOT_AVAILABLE = "Seat not available for player.";
        /// <summary>
        /// The player added failed
        /// </summary>
        private const string PLAYER_ADDED_FAILED = "Player Added Failed";
        /// <summary>
        /// The player added successfully
        /// </summary>
        private const string PLAYER_ADDED_SUCCESSFULLY = "Player Added successfully";
        /// <summary>
        /// The function not allowed
        /// </summary>
        private const string FUNCTION_NOT_ALLOWED = "Function not allowed due to account status";
        /// <summary>
        /// The player already in list
        /// </summary>
        private const string PLAYER_ALREADY_IN_LIST = "Player is already in the list";
        /// <summary>
        /// The player does not exist
        /// </summary>
        private const string PLAYER_DOES_NOT_EXIST = "Player does not exist";

        /// <summary>
        /// The tickets pickup access denied
        /// </summary>
        private const string TICKETS_PICKUP_ACCESS_DENIED = "Access Denied. You do not have appropriate permission.";

        /// <summary>
        /// The seat not available for n players
        /// </summary>
        private const string SEAT_NOT_AVAILABLE_FOR_N_PLAYERS = "Seat not available for {0} players.";
        private const string INACTIVE_PLAYER_MESSAGE = "Action restricted for Player(s).";
        #endregion

        IExclusionManager _exclusionManager;
        long PropertyId { get; set; }

        #region " Private Variables"

        SessionInfo objSessionInfo = new SessionInfo();

        /// <summary>
        /// The object get session information
        /// </summary> 
        SessionInfo _objGetSessionInfo;

        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo _objGroupPermission;

        /// <summary>
        /// The dal
        /// </summary>
        private EventPlayerInvitationDAL _dal = new EventPlayerInvitationDAL();
        /// <summary>
        /// The event block manager
        /// </summary>
        private EventBlockManager _eventBlockManager = new EventBlockManager();
        private EventManagementDal eventManagementDal = new EventManagementDal();

        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }

        }
        DashBoardOfferManager _objOffer = new DashBoardOfferManager();

        PropertyGroupManager propGroupManager = null;
        #endregion

        #region " Public Variables"

        /// <summary>
        /// Gets the name of the offer.
        /// </summary>
        /// <value>
        /// The name of the offer.
        /// </value>
        public TextBox OfferName { get { return txtOffer; } }

        /// <summary>
        /// Gets or sets the event schedule block identifier.
        /// </summary>
        /// <value>
        /// The event schedule block identifier.
        /// </value>
        public long eventScheduleBlockID
        {
            get
            {
                return Convert.ToInt64(ViewState["_eventScheduleBlockID"]);
            }
            set { ViewState["_eventScheduleBlockID"] = value; }
        }
        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public long eventID
        {
            get
            {
                return Convert.ToInt64(ViewState["_eventID"]);
            }
            set { ViewState["_eventID"] = value; }
        }

        private List<GroupModel> UserSelectedGroupModels
        {
            get => (ViewState["UserSelectedGroupModels"] != null) ? (List<GroupModel>)ViewState["UserSelectedGroupModels"] : null;
            set => ViewState["UserSelectedGroupModels"] = value;
        }

        private List<GroupModel> DatabaseSavedSelectedGroupModels
        {
            get => (ViewState["DatabaseSavedSelectedGroupModels"] != null) ? (List<GroupModel>)ViewState["DatabaseSavedSelectedGroupModels"] : null;
            set => ViewState["DatabaseSavedSelectedGroupModels"] = value;
        }

        /// <summary>
        /// Gets or sets the offer search identifier.
        /// </summary>
        /// <value>
        /// The offer search identifier.
        /// </value>
        public long OfferSearchId
        {
            get
            {
                return Convert.ToInt64(ViewState["_offerSearchId"]);
            }
            set { ViewState["_offerSearchId"] = value; }
        }

        /// <summary>
        /// Gets or sets the tour identifier.
        /// </summary>
        /// <value>
        /// The tour identifier.
        /// </value>        
        public long TourID
        {
            get
            {
                return Convert.ToInt64(ViewState["_tourID"]);
            }
            set { ViewState["_tourID"] = value; }
        }

        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();

        #endregion

        #region " Page Load"

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            _objGetSessionInfo = new SessionInfo();
            if (Session[USER_SESSION_DATA] != null)
            {
                _objGetSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
            }
            if (Session[GROUP_PERMISSIONS] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
            }
            if (_objGroupPermission != null && !_objGroupPermission.EBM_EVENTBLOCKEDIT)
            {
                btnSave.Enabled = false;
            }
            if (Session[DEFAULT_PROP] != null)
            {
                PropertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
            }
            Page.Form.Attributes.Add("enctype", "multipart/form-data");
            List<EventBlockDetail> lstBlockDetails = null;
            if (!IsPostBack)
            {
                eventScheduleBlockID = Convert.ToInt64(Request.QueryString[EVENT_SCHEDULE_BLOCKID]);
                eventID = Convert.ToInt64(Request.QueryString[MASTER_EVENTID]);
                BindTier();

                if (eventScheduleBlockID > 0)
                {
                    lstBlockDetails = BindData();
                }
            }

            if (lstBlockDetails.IsNullOrEmpty() && eventScheduleBlockID > 0)
            {
                lstBlockDetails = _eventBlockManager.GetEventBlockDetail(eventScheduleBlockID);
            }

            if (!lstBlockDetails.IsNullOrEmpty())
            {
                uc_GroupSearchView.StartDate = lstBlockDetails[0].ScheduleStartTime.ToString("d", CultureInfo.InvariantCulture);
                uc_GroupSearchView.EndDate = lstBlockDetails[0].ScheduleEndTime.ToString("d", CultureInfo.InvariantCulture);
                UpdateSelectedGroupList(null);
            }

            BindWaitingList();
        }

        #endregion

        #region " Control Events"

        /// <summary>
        /// Handles the Click event of the btnAddImport control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddImport_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            BindInvitedPlayers(eventScheduleBlockID);
            txtConfirmationBox.Text = string.Empty;
            txtTourName.Text = string.Empty;
            lblListMessage.Text = string.Empty;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAddOrImportPopUp", "LaunchAddOrImportPopUp('Add Patrons');", true);
        }

        /// <summary>
        /// Handles the Click event of the btnUpdateStatus control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            try
            {
                var btn = sender as Button;
                if (btn != null)
                {
                    lblError.Text = "";
                    lblErorUpdateStatus.Text = "";
                    List<string> lstplayerIDs = new List<string>();
                    int Count = 0;
                    string currentAllocationStatus = string.Empty;
                    switch (btn.ID)
                    {
                        case "btnUpdateStatus":
                            btnHiddenVal.Value = "UpdateStatus";
                            foreach (GridRecord row in grdPatronGrid.Rows)
                            {
                                string playerID = Convert.ToString(row.Items[0].Value);
                                bool isSelected = Convert.ToBoolean(row.Items[8].Value);
                                if (isSelected)
                                {
                                    lstplayerIDs.Add(playerID);
                                    currentAllocationStatus = Convert.ToString(row.Items[6].Value);
                                    Count += 1;
                                }
                            }
                            break;
                        case "btnWaitingListChangeStatus":
                            btnHiddenVal.Value = "UpdateWaitStatus";
                            foreach (GridRecord row in grdWaitingList.Rows)
                            {
                                string playerID = Convert.ToString(row.Items[0].Value);
                                bool isSelected = Convert.ToBoolean(row.Items[6].Value);
                                if (isSelected)
                                {
                                    lstplayerIDs.Add(playerID);
                                    Count = Count + 1;
                                }
                            }
                            break;
                    }
                    ViewState["UpdateStatusPlayerIDs"] = lstplayerIDs;
                    if (lstplayerIDs.Count > 0)
                    {
                        List<BlockAllocationStatus> objList = new List<BlockAllocationStatus>();
                        objList = _eventBlockManager.GetBlockAllocationStatus();
                        if (objList != null && objList.Count > 0)
                        {
                            BlockAllocationStatus currentBlockAllocationStatus = objList.FirstOrDefault(x => x.AllocationStatus == currentAllocationStatus);
                            if (currentBlockAllocationStatus != null && Count == 1)
                            { //remove the currently selected status
                                objList.Remove(currentBlockAllocationStatus);
                            }
                            drpStatusList.DataSource = objList;
                            drpStatusList.DataTextField = "AllocationStatus";
                            drpStatusList.DataValueField = "AllocationStatusID";
                            drpStatusList.DataBind();
                            drpStatusList.Items.Insert(0, new ListItem("Select", "0"));
                        }
                        if (!IsBucketExpiredOrValid())
                        {
                            lblErorUpdateStatus.Text = "Associated bucket is not valid, Can't change the ticket staus.";
                            drpStatusList.Enabled = false;
                            btnUpdateStatusSave.Visible = false;
                        }
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "StatusChangePopup", "StatusChangePopup('Update Status');", true);
                        upUpdateStatus.Update();
                    }
                    else
                    {
                        if (btnHiddenVal.Value == "UpdateWaitStatus")
                        {
                            lblError.Text = Localize("UpdateWaitStatusErrMsg");
                            lblMessage.ForeColor = System.Drawing.Color.Red;

                        }
                        else if (btnHiddenVal.Value == "UpdateStatus")
                        {
                            lblMessage.Text = Localize("UpdateWaitStatusErrMsg");
                            lblMessage.ForeColor = System.Drawing.Color.Red;

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnUpdateStatus_Click", "ViewBlock", ex.Message);
            }
        }



        #region Is Bucket Valid
        private bool IsBucketExpiredOrValid()
        {
            if (Session["BucketViewIdForCharge"] != null)
            {
                List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> allBucketViews = BucketApiHandler.ApiAccess.GetAllBucketViews().Where(bv => bv.IsActive).ToList();
                List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews().Where(bv => bv.Id.Equals(Convert.ToInt32(Session["BucketViewIdForCharge"]))).ToList();

                if (ValidateBucketViews(extendedBucketViewList, allBucketViews).Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        private List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList,
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> allBucketViews)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;
            extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);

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

            defaultbucketviews = allBucketViews.CheckBucketViewPermission(defaultbucketviews, adGroupList);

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
            });

            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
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

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            var bucketStatuses = new[] { BucketStatus.Started, BucketStatus.NotStarted, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        #endregion

        /// <summary>
        /// Handles the OnClick event of the btnUpdateStatusCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnUpdateStatusCancel_OnClick(object sender, EventArgs e)
        {
            lblErorUpdateStatus.Text = "";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divUpdateStatus');", true);
            BindData();
        }

        /// <summary>
        /// Handles the OnClick event of the btnUpdateStatusSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnUpdateStatusSave_OnClick(object sender, EventArgs e)
        {
            try
            {
                lblErorUpdateStatus.Text = "";
                bool actionRestricted = false, _Deceased = false, _MergeVictim = false;
                List<string> values = (List<string>)ViewState["UpdateStatusPlayerIDs"];

                //if (val.Length > 0 && val.Substring(0, 1) == ",")
                //    val = val.Substring(1, val.Length - 1);
                //string[] values = val.Split(',');

                foreach (string playerId in values)
                {
                    long inActivePlayerId = Convert.ToInt64(playerId);
                    PlayerManager objPM = new PlayerManager();
                    _Deceased = objPM.PlayerDeceased(inActivePlayerId);
                    MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                    _MergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(inActivePlayerId);

                    if (_Deceased || _MergeVictim)
                    {
                        break;
                    }
                }

                if (Convert.ToInt64(drpStatusList.SelectedValue) == Convert.ToInt64(AllocationStatus.RSVP))
                {
                    foreach (string playerId in values)
                    {
                        PlayerRestriction playerRestriction = PlayerRestriction(Convert.ToInt64(playerId), PropertyId, Restrictions.RsvpEventBlockManagementReservations, _objGroupPermission.DAPOVERRIDE);
                        actionRestricted = playerRestriction.IsRestricted;
                        if (actionRestricted)
                            break;
                    }
                }

                bool IsSeatAvailable = _eventBlockManager.IsBlockAllocationSeatAvailable(values.Count, eventScheduleBlockID);
                if (_Deceased || _MergeVictim)
                {
                    lblErorUpdateStatus.Text = GlobalConstants.FUNCTIONNOTALLOWED;
                }
                else if (!_objGroupPermission.EVENTBLOCKEDIT_PATRONTICKETSTATUS)
                {
                    lblErorUpdateStatus.Text = TICKETS_PICKUP_ACCESS_DENIED;
                }
                else if (!IsSeatAvailable && (drpStatusList.SelectedItem.Text == Localize("drpStatusListSelectedValueRsvp") || drpStatusList.SelectedItem.Text == Localize("drpStatusListSelectedValuePickedUp")))
                {
                    lblErorUpdateStatus.Text = Localize("lblSeatNotAvailErrMsg");
                }
                else if (actionRestricted)
                {
                    lblErorUpdateStatus.Text = INACTIVE_PLAYER_MESSAGE;
                }
                else if (Convert.ToInt64(drpStatusList.SelectedValue) > 0)
                {
                    ucOverride1.OverrideTypeID = (long)OverRideType.EBMUpdateStatus;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp('divUpdateStatus');", true);
                    if(ucOverride1.ShowUI)
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthenticationPopup", "AuthenticationPopup('Authorization');", true);
                }
                else
                {
                    lblErorUpdateStatus.Text = Localize("lblSelectStatusErrMsg");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnUpdateStatusSave_OnClick", "ViewBlock", ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the btnWaitingListCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnWaitingListCancel_OnClick(object sender, EventArgs e)
        {
            lblError.Text = "";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divWaitingList');", true);

        }

        /// <summary>
        /// Handles the Click event of the btnWaitingList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnWaitingList_Click(object sender, EventArgs e)
        {
            try
            {
                BindWaitingList();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "WaitingListPopUp", "WaitingListPopUp('Waiting List');", true);
                upWaitingList.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnWaitingList_Click", "ViewBlock", ex.Message);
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
                if (Validate())
                {
                    lblMessage.Text = string.Empty;
                    EventSheduleBlock objEventBlock = new EventSheduleBlock();
                    objEventBlock.EventScheduleBlockID = eventScheduleBlockID;
                    objEventBlock.BlockName = txtBlockName.Text;

                    if (!string.IsNullOrEmpty(txtBlockCount.Text))
                        objEventBlock.BlockCount = Convert.ToInt32(txtBlockCount.Text);

                    if (!string.IsNullOrEmpty(txtMAxNoAllowed.Text))
                        objEventBlock.MaxAllowedPerPlayer = Convert.ToInt32(txtMAxNoAllowed.Text);

                    if (!string.IsNullOrEmpty(txtBlockValue.Text))
                        objEventBlock.BlockValue = Convert.ToDecimal(txtBlockValue.Text);

                    if (!string.IsNullOrEmpty(txtCostToPatron.Text))
                        objEventBlock.CostToPlayer = Convert.ToDecimal(txtCostToPatron.Text);

                    if (!string.IsNullOrEmpty(txtBucketToCharge.Text))
                        objEventBlock.BucketViewID = Convert.ToInt64(Session["BucketViewIdForCharge"]);

                    if (!string.IsNullOrEmpty(txtNotificationAddress.Text))
                        objEventBlock.NotificationEmailAddress = txtNotificationAddress.Text;

                    if (!string.IsNullOrEmpty(txtNotifyAvailableCount.Text))
                        objEventBlock.NotifyAvailableCount = Convert.ToInt32(txtNotifyAvailableCount.Text);

                    objEventBlock.CreatedBy = _objGetSessionInfo.LoginName;
                    objEventBlock.Active = true;
                    objEventBlock.OfferID = OfferSearchId;
                    if (!string.IsNullOrEmpty(txtBlockOverage.Text))
                    {
                        objEventBlock.BlockOverage = Convert.ToInt32(txtBlockOverage.Text);
                        objEventBlock.BlockOverageType = Convert.ToInt32(drpBlockOverage.SelectedValue);
                    }

                    long result = new EventManagementDal().UpdateEventScheduleBlock(objEventBlock);
                    if (result > 0)
                        ScriptManager.RegisterStartupScript(this, GetType(), Localize("ScriptManagerSuccessMsg"), Localize("ViewBlockSuccessMsg"), true);
                    else
                        ScriptManager.RegisterStartupScript(this, GetType(), Localize("ScriptManagerSuccessMsg"), Localize("ViewBlockSuccessErrMsg"), true);

                    BindData();
                }
            }
            catch (Exception ex)
            { ErrorLoggerDAL.ErrorLog("btnWaitingList_Click", "ViewBlock", ex.Message); }

        }

        /// <summary>
        /// Handles the Click event of the btnClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnRedirectionEnabled.Value == "1")
                    Response.Redirect("EVTManageEventsEdit.aspx", false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnClose_Click", "EVTEventType", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + eventID, false);
        }

        /// <summary>
        /// Handles the Click event of the btnCancelPatron control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancelPatron_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            lblListMessage.Text = string.Empty;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAddOrImportPopup');", true);
            BindData();
        }

        /// <summary>
        /// Handles the Click event of the btnAddChange control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddChange_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            ucEventOfferSearch.ResetControl();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "OfferSearchPopUp", "OfferSearchPopUp('Update Status');", true);
            updPnlOfferSearch.Update();
        }

        /// <summary>
        /// Handles the OnOnCancel event of the ucOverride1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ucOverride1_OnOnCancel(object sender, EventArgs e)
        {
            ucOverride1.OverrideTypeID = (long)OverRideType.EBMUpdateStatus;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp('divAuthentication');", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StatusChangePopup", "StatusChangePopup('Update Status');", true);
            upUpdateStatus.Update();
        }

        /// <summary>
        /// Handles the OnOnOK event of the ucOverride1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="OverrideEventArgs"/> instance containing the event data.</param>
        protected void ucOverride1_OnOnOK(object sender, OverrideEventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp('divUpdateStatus');", true);
                string strUserName = Convert.ToString(_objGetSessionInfo.LoginName);

                List<string> lstPlayers = (List<string>)ViewState[UPDATE_STATUS_PLAYER_ID];

                List<long> playerIds = new List<long>();
                lstPlayers.ForEach(x =>
                {
                    playerIds.Add(Convert.ToInt64(x));
                });

                decimal result = _eventBlockManager.UpdateWaitListStatus(eventScheduleBlockID, Convert.ToInt64(drpStatusList.SelectedValue), playerIds, strUserName);

                if ((result.Equals(0) || result > 0) && btnHiddenVal.Value == UPDATE_WAIT_STATUS)
                {
                    btnWaitingList_Click(null, null);
                }
                else if ((result.Equals(0) || result > 0) && btnHiddenVal.Value == UPDATE_STATUS)
                {
                    List<EventScheduleWaitList> objeventSchedule = (List<EventScheduleWaitList>)Session["EventScheduleWaitList"];
                    PatronOffer patronOffer = CreatePatronOfferObj();
                    OfferInsertPlayer offerInsertPlayers = null;
                    OfferRemovePlayer offerRemovalPlayers = null;
                    List<OfferInsertPlayer> lstPlayeridsToAssignOffer = new List<OfferInsertPlayer>();
                    List<OfferRemovePlayer> lstPlayeridsToRemoveOffer = new List<OfferRemovePlayer>();
                    List<PlayerOffer> lstPlayerOffers = new List<PlayerOffer>();

                    string[] statusWithOffer = { "Picked Up", "Accepted", "RSVP" };
                    foreach (string playerId in lstPlayers)
                    {
                        EventScheduleWaitList eventScheduleWaitList = objeventSchedule.FirstOrDefault(x => x.PlayerID.Equals(Convert.ToInt64(playerId)));
                        //offers shall only be assigned to a player for statuses - accepted, rsvp, Picked-up 
                        if ((eventScheduleWaitList == null ? true : !statusWithOffer.Contains(eventScheduleWaitList.AllocationStatus)) &&
                            (drpStatusList.SelectedValue.Equals("1") || drpStatusList.SelectedValue.Equals("2") || drpStatusList.SelectedValue.Equals("7")))
                        {
                            if (patronOffer != null)
                            {
                                offerInsertPlayers = new OfferInsertPlayer { PlayerId = Convert.ToInt64(playerId) };
                                lstPlayeridsToAssignOffer.Add(offerInsertPlayers);
                            }
                        }
                        else if (eventScheduleWaitList != null && statusWithOffer.Contains(eventScheduleWaitList.AllocationStatus)
                            && (drpStatusList.SelectedValue.Equals("3") || drpStatusList.SelectedValue.Equals("4") || drpStatusList.SelectedValue.Equals("8")))
                        {
                            offerRemovalPlayers = new OfferRemovePlayer { PlayerId = Convert.ToInt64(playerId) };
                            lstPlayeridsToRemoveOffer.Add(offerRemovalPlayers);
                        }
                    }

                    if (lstPlayeridsToAssignOffer.Any())
                    {
                        patronOffer.PlayerIds = ConversionHelper.ToDataTable(lstPlayeridsToAssignOffer);
                        DataSet dsResult = _objOffer.AssignSameOffertoMultiplePatron(patronOffer);

                        if (dsResult != null && dsResult.Tables != null && dsResult.Tables[0].Rows.Count > 0)
                            ErrorLogHelper.LogPlayerOfferInsertErrors(dsResult);

                    }
                    if (lstPlayeridsToRemoveOffer.Any())
                    {
                        DataTable dtPlayerIds = ConversionHelper.ToDataTable(lstPlayeridsToRemoveOffer);
                        DataTable dtGroupMasterIds = new DataTable();
                        dtGroupMasterIds.Columns.Add("GroupMasterID", typeof(int));
                        DataSet dsResult = _objOffer.RemoveOfferFromMultiPlePlayers(OfferSearchId, dtPlayerIds, objSessionInfo.LoginName, PropertyId, objSessionInfo.LoginName, "EventBlock",Request.UserHostAddress, Session["AuthComments"] as string, FormDAL.longornull(Session["AuthReason"]), (int)OverRideType.DeleteOffer, eventScheduleBlockID, dtGroupMasterIds);

                        if (dsResult != null && dsResult.Tables != null && dsResult.Tables[0].Rows.Count > 0)
                            ErrorLogHelper.LogPlayerOfferRemovalErrors(dsResult, txtOffer.Text);
                    }

                    if (result > 0)
                    {
                        int count = 0;
                        decimal adjustmentAmountValue = result;

                        //Transaction Loop according to number of player picked up
                        foreach (string item in lstPlayers)
                        {
                            long parentTransId = 0;
                            EventScheduleWaitList eventScheduleWaitList = objeventSchedule.FirstOrDefault(x => x.PlayerID.Equals(Convert.ToInt64(item)));

                            //Get Existing transaction id for reversal
                            if (Math.Sign(adjustmentAmountValue).Equals(1) && !drpStatusList.SelectedValue.Equals("2"))
                            {
                                parentTransId = eventScheduleWaitList?.TransactionId ?? 0;
                            }

                            // API Call for transaction
                            long transactionID = GetAdjustmentDoneAfterDBSuccess(Convert.ToInt64(item), adjustmentAmountValue, out string errorMsg, parentTransId);

                            //If Session object is null
                            if (!string.IsNullOrEmpty(errorMsg))
                            {
                                lblMessage.Text = errorMsg;
                                lblMessage.ForeColor = System.Drawing.Color.Red;
                                string oldStatus = objeventSchedule.FirstOrDefault(x => x.PlayerID.Equals(Convert.ToInt64(item)))?.AllocationStatus;
                                _eventBlockManager.UpdateWaitListStatus(eventScheduleBlockID, GetStatusValue(oldStatus), new List<long>() { Convert.ToInt64(item) }, strUserName);
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp('divAuthentication');", true);
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "TransactionFailModalPopup", "TransactionFailModalPopup('Failed');", true);
                                return;
                            }

                            //If API call get success save transaction id
                            if (transactionID > 0)
                            {
                                _eventBlockManager.UpdateWaitListStatus(eventScheduleBlockID, Convert.ToInt64(drpStatusList.SelectedValue), new List<long>() { Convert.ToInt64(item) }, strUserName, transactionID);
                                count++;
                            }
                            //If get fail for Redeem or reversal
                            else
                            {
                                string oldStatus = objeventSchedule.FirstOrDefault(x => x.PlayerID.Equals(Convert.ToInt64(item)))?.AllocationStatus;
                                _eventBlockManager.UpdateWaitListStatus(eventScheduleBlockID, GetStatusValue(oldStatus), new List<long>() { Convert.ToInt64(item) }, strUserName);
                            }
                        }
                        // Count should equal for all players
                        if (lstPlayers.Count != count)
                        {
                            lblMessage.Text = Localize("ErrorLogMsg");
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp('divAuthentication');", true);
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "TransactionFailModalPopup", "TransactionFailModalPopup('Failed');", true);
                        }
                    }
                    grdPatronGrid.ClearDataSource();
                    BindData();
                    lblMessage.Text = RECORD_SAVED_SUCCESSFULLY;
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "SuccessModalPopup", "SuccessModalPopup('Success');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Resource.OVERRIDE_ON_OK, GetType().Name, ex.Message);
            }
        }
        private List<PlayerOffer> GetMapPlayerOffer(DataTable dt)
        {
            List<PlayerOffer> lstPlayerOffer = new List<PlayerOffer>();

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    PlayerOffer playerOffer = new PlayerOffer
                    {
                        PlayerOfferId = Convert.ToInt64(row["playerofferid"]),
                        OfferMasterId = Convert.ToInt64(row["OfferMasterId"]),
                        OfferTypeId = Convert.ToInt64(row["offertypeid"]),
                        OfferName = row["offername"].ToString(),
                        OfferCode = row["OfferCode"].ToString(),
                        OfferTypeName = row["offertypename"].ToString(),
                        OfferStatus = row["Status"].ToString(),
                    };

                    lstPlayerOffer.Add(playerOffer);
                }
            }
            return lstPlayerOffer;
        }

        private PatronOffer CreatePatronOfferObj(SqlConnection sqlConnectionObj = null)
        {
            PatronOffer patronOffer = null;
            List<EventBlockDetail> lstBlockDetails = new List<EventBlockDetail>();
            lstBlockDetails = _eventBlockManager.GetEventBlockDetail(eventScheduleBlockID, sqlConnectionObj: sqlConnectionObj);
            DataSet dsOfferDetail = _objOffer.GetOfferDetail(0, lstBlockDetails[0].OfferID, "", sqlConnectionObj: sqlConnectionObj);
            objSessionInfo = (SessionInfo)Session["UserSessionData"];

            if (dsOfferDetail != null && dsOfferDetail.Tables[0] != null)
            {
                DataRow offer = dsOfferDetail.Tables[0].Rows[0];
                if (SafeDataUtil.SafeBool(offer["IsPrivate"].ToString()) && !_objGroupPermission.VIEWASSIGNPLAYERPRIVATEOFFER)
                    return null;

                patronOffer = new PatronOffer();
                propGroupManager = new PropertyGroupManager();
                patronOffer.OfferName = lstBlockDetails[0].OfferName;
                patronOffer.OfferType = SafeDataUtil.SafeString(offer["OfferType"]);
                patronOffer.ExpirationDate = SafeDataUtil.SafeDateTime(offer["Expiration"]);
                patronOffer.Amount = SafeDataUtil.SafeDecimal(offer["GrossAmount"]);
                patronOffer.OfferMasterId = lstBlockDetails[0].OfferID;
                patronOffer.TransactionDate = DateTime.Now;
                patronOffer.Quantity = SafeDataUtil.SafeLong(offer["Quantity"]);
                patronOffer.Status = 1;
                patronOffer.UserId = objSessionInfo.LoginName;
                patronOffer.AuthorizerId = objSessionInfo.LoginName;
                patronOffer.SourcePropertyId = Session[DEFAULT_PROP] != null ? Convert.ToInt64(Session[DEFAULT_PROP]) : (long?)null;
                ITimeZoneWrapper _timeZoneWrapper = new TimeZoneWrapper();
                patronOffer.GamingDate = _timeZoneWrapper.GetPropertyGamingDate(patronOffer.SourcePropertyId.Value, DateTimeOffset.Now);
                patronOffer.AssignmentSource = "EventBlock";
                patronOffer.IPAddress = Request.UserHostAddress;
                patronOffer.OverrideTypeId = (int)OverRideType.AddOffer;
                patronOffer.Comments = Session["AuthComments"] as string;
                patronOffer.PasswordUsed = true;
                patronOffer.ReasonId =  FormDAL.longornull(Session["AuthReason"]);
            }
            return patronOffer;
        }

        protected void btnSuccesOk_OnClick(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divSuccessModalPopup');", true);
        }

        private long GetStatusValue(string statusName)
        {

            switch (statusName)
            {
                case "RSVP":
                    return Convert.ToInt64(AllocationStatus.RSVP);
                case "Picked Up":
                    return Convert.ToInt64(AllocationStatus.PickedUp);
                case "No Show":
                    return Convert.ToInt64(AllocationStatus.NoShow);
                case "Cancelled":
                    return Convert.ToInt64(AllocationStatus.Cancelled);
                case "Waitlist":
                    return Convert.ToInt64(AllocationStatus.Waitlist);
                case "Invited":
                    return Convert.ToInt64(AllocationStatus.Invited);
                case "Accepted":
                    return Convert.ToInt64(AllocationStatus.Accepted);
                case "Declined":
                    return Convert.ToInt64(AllocationStatus.Declined);
                default:
                    return Convert.ToInt64(AllocationStatus.Invited);
            }
        }


        /// <summary>
        /// Handles the PageIndexChanged event of the grdPatronGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PagingEventArgs"/> instance containing the event data.</param>
        protected void grdPatronGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {
            BindGrid();
        }

        /// <summary>
        /// Handles the DataFiltering event of the grdPatronGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilteringEventArgs"/> instance containing the event data.</param>
        protected void grdPatronGrid_DataFiltering(object sender, FilteringEventArgs e)
        {
            BindGrid();
        }

        /// <summary>
        /// Handles the Click event of the lnkRefresh control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkRefresh_Click(object sender, EventArgs e)
        {
            string Searchtext = txtSearch.Text;
            BindGridSearch(Searchtext);
        }

        /// <summary>
        /// Handles the Click event of the lnkReload control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkReload_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            string Searchtext = txtSearch.Text;
            BindGridSearch(Searchtext);
        }

        /// <summary>
        /// Handles the Click event of the btnPatronSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPatronSearch_Click(object sender, EventArgs e)
        {
            try
            {
                lblListMessage.Text = string.Empty;
                Tour objTour = new Tour();
                if (txtConfirmationBox.Text.Trim() != "")
                {
                    long tourID = Convert.ToInt64(txtConfirmationBox.Text);
                    objTour = _eventBlockManager.GetTourDetail(tourID);
                    if ((objTour.ScheduleName != null) && (objTour.ScheduleName != ""))
                    {
                        txtTourName.Text = objTour.ScheduleName;
                        TourID = objTour.TourID;
                        lblListMessage.Text = string.Empty;
                    }
                    else
                    {
                        lblListMessage.Text = Localize("lblTourNotFoundErrMsg");
                    }
                }
                else
                {
                    lblListMessage.Text = Localize("lblConfirmationMsg");
                    lblListMessage.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPatronSearch_Click", GetType().Name, ex.Message);
            }

        }

        /// <summary>
        /// Handles the Click event of the btnAddPatron control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddPatron_Click(object sender, EventArgs e)
        {
            try
            {
                long result = 0;
                if (TourID > 0)
                {
                    result = _eventBlockManager.InsertBlockAllocationByTourID(TourID, eventScheduleBlockID, _objGetSessionInfo.LoginName);
                    if (result > 0)
                    {
                        lblListMessage.Text = Localize("lblSucessTourSuccessMsg");
                        lblListMessage.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                        lblListMessage.Text = Localize("lblListMessageErrMsg");
                }

                else { lblListMessage.Text = Localize("lblSucessTourManifestTourErrMsg"); }
                txtConfirmationBox.Text = string.Empty;
                txtTourName.Text = string.Empty;
                BindData();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddPatron_Click", GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Command event of the lnkName control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CommandEventArgs"/> instance containing the event data.</param>
        protected void lnkName_Command(object sender, CommandEventArgs e)
        {
            var lnk = (LinkButton)sender;
            _ = e.CommandName;
            string[] one = Convert.ToString(e.CommandArgument).Split(';');
            Session["EventState"] = "view";
            Session["PlayerId"] = Convert.ToString(one[0]);
            Session["EventId_View"] = hdnEventID.Value.ToString();
            Session["BlocationId"] = Convert.ToString(one[1]);
            Session["Tag_ViewBlock"] = "ViewBlock";
            Session["str_UniversalPlayerID"] = Convert.ToString(one[2]);
            string header = lnk.Text + " - " + Convert.ToString(one[2]);
            string popupHeaderTitle = header;
            string pageName = "ViewPatronDetails";
            string popupHeight = "580px";

            StringBuilder jsScriptBuilder = new StringBuilder();
            jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={0}','','','','{popupHeight}')");

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetTimer", "SetTimer();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);


        }

        /// <summary>
        /// Handles the Click event of the lnkRefreshGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkRefreshGrid_Click(object sender, EventArgs e)
        {
            BindData();
        }

        /// <summary>
        /// Handles the Click event of the lnkPlayerSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lnkPlayerSearch_Click(object sender, EventArgs e)
        {
            lblListMessage.Text = string.Empty;
            lblListMessage.Text = string.Empty;
            lblPlayerName.Visible = false;
            lblPlayerName.Text = string.Empty;
            long PlayerID = 0;

            if (string.IsNullOrEmpty(txtPlayerId.Text))
            {
                lblListMessage.Text = Localize("lblPlayerIdReqErrMsg");
                return;
            }
            PlayerID = _dal.GetPlayerID(txtPlayerId.Text.Trim());

            if (PlayerID != 0)
            {
                DataSet lstPlayerInfo = _dal.getPlayerInfo(txtPlayerId.Text.Trim());
                if (lstPlayerInfo.Tables[0].Rows.Count > 0)
                {
                    lblPlayerName.Visible = true;
                    lblPlayerName.Text = lstPlayerInfo.Tables[0].Rows[0]["FullName"].ToString();
                    imgBtnAddPlayerSave.Enabled = true;
                }
                else
                {
                    lblListMessage.Text = Localize("PlayerNotFoundErrMsg");
                    imgBtnAddPlayerSave.Enabled = false;
                }
            }
            else
            {
                lblListMessage.Text = Localize("PlayerNotFoundErrMsg");
                imgBtnAddPlayerSave.Enabled = false;
            }
        }

        protected void btnFail_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divFailModalPopup');", true);
        }

        protected void btnCancelGroupPopup_Click(object sender, EventArgs e)
        {
            uc_GroupSearchView.ResetGroupSearch();
            btnAddImport_Click(sender, e);
            //lblListMessage.Text = string.Empty;
            BindData();
            //UpdateSelectedGroupList(null);
        }

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            if (!uc_GroupSearchView.SelectedGroups.IsNullOrEmpty())
            {
                UserSelectedGroupModels = uc_GroupSearchView.SelectedGroups
                    .OrderBy(x => DateTime.ParseExact(x.StartDate, ATI.Loyalty.Models.Constants.DateTimeFormats.MM_dd_yyyy, CultureInfo.InvariantCulture, DateTimeStyles.None))
                    .ThenBy(y => y.GroupName)
                    .DistinctBy(d => d.GroupMasterID)
                    .ToList<GroupModel>();
            }





            //uc_GroupSearchView.ResetGroupSearch();
            //btnAddImport_Click(sender, e);
            ////lblListMessage.Text = string.Empty;
            //BindData();

            btnCancelGroupPopup_Click(sender, e);
            UpdateSelectedGroupList(UserSelectedGroupModels);
        }

        protected void btnSaveGroup_Click(object sender, EventArgs e)
        {
            ConcurrentBag<OfferInsertPlayer> lstPlayeridsToAssignOffer = new ConcurrentBag<OfferInsertPlayer>();
            ConcurrentBag<OfferRemovePlayer> lstPlayeridsToRemoveOffer = new ConcurrentBag<OfferRemovePlayer>();
            ConcurrentBag<EventBlockGroupPlayer> newlySelectedGroupPlayers = new ConcurrentBag<EventBlockGroupPlayer>();
            ConcurrentBag<EventBlockGroupPlayer> removedGroupPlayers = new ConcurrentBag<EventBlockGroupPlayer>();
            ConcurrentDictionary<string, BlockAllocation> newPlayersToBeAssigned = new ConcurrentDictionary<string, BlockAllocation>();            
            List<Restrictions> restrictionsToValidate = new List<Restrictions>()
            {
                Restrictions.IssueEventBlockManagementReservations,
                Restrictions.RsvpEventBlockManagementReservations
            };
            List<int> removedGroupIds = new List<int>();            
            List<int> newlySelectedGroupIds = new List<int>();
            List<GroupModel> userSelectedGroups = new List<GroupModel>();
            Stopwatch stopwatch = new Stopwatch();
            try
            {
                if (!UserSelectedGroupModels.IsNullOrEmpty())
                {
                    userSelectedGroups = UserSelectedGroupModels;
                }

                if (!DatabaseSavedSelectedGroupModels.IsNullOrEmpty())
                {
                    stopwatch.Start();
                    var databaseGroupIds = DatabaseSavedSelectedGroupModels.Select(x => x.GroupMasterID);
                    removedGroupIds = databaseGroupIds.Except(userSelectedGroups.Select(y=> y.GroupMasterID)).ToList<int>();
                    if (!removedGroupIds.IsNullOrEmpty())
                    {
                        foreach (var groupId in removedGroupIds)
                        {
                            var localPlayers = this.GetPatronsFromServer(groupId, top: 1000000);
                            if (!localPlayers.IsNullOrEmpty())
                            {
                                Parallel.ForEach(localPlayers, (EventBlockGroupPlayer player) =>
                                {
                                    removedGroupPlayers.Add(player);
                                    lstPlayeridsToRemoveOffer.Add(new OfferRemovePlayer() { PlayerId = player.Id });
                                });
                            }
                        }
                    }

                    stopwatch.Stop();
                    LoggingManager.WriteInfo($"Time spent in getting players which needs to be marked in cancelled status : {stopwatch.ElapsedMilliseconds} milliseconds");
                    stopwatch.Reset();
                }

                if (!userSelectedGroups.IsNullOrEmpty())
                {                    
                    stopwatch.Start();
                    newlySelectedGroupIds = userSelectedGroups.Select(x => x.GroupMasterID).ToList<int>();
                    foreach (var groupId in newlySelectedGroupIds)
                    {
                        var localPlayers = this.GetPatronsFromServer(groupId, top: 1000000);
                        if (!localPlayers.IsNullOrEmpty())
                        {
                            Parallel.ForEach(localPlayers, (EventBlockGroupPlayer player) =>
                            {
                                if (this.IsValidGroupPlayer(player, restrictionsToValidate, removedGroupIds))
                                {
                                    newlySelectedGroupPlayers.Add(player);
                                }
                            });
                        }
                    }

                    stopwatch.Stop();
                    LoggingManager.WriteInfo($"Time spent in validating player to filterout invalid players : {stopwatch.ElapsedMilliseconds} milliseconds");
                    stopwatch.Reset();
                }

                if (newlySelectedGroupPlayers.IsNullOrEmpty() && removedGroupPlayers.IsNullOrEmpty())
                {
                    lblListMessage.Text = "Please select/deselect any group";
                    //lblListMessage.ForeColor = System.Drawing.Color.Red;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divGroupSearchPopup');", true);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAddOrImportPopUp", "LaunchAddOrImportPopUp('Add Patrons');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
                //scope.Dispose();
                throw;
            }
            var transactionOptions = new TransactionOptions
            {
                IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
                Timeout = TimeSpan.FromSeconds(3600)
            };
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(strConnectionString);
            sqlConnectionStringBuilder.ConnectTimeout = 3600;
            using (SqlConnection sqlConnectionObj = new SqlConnection(sqlConnectionStringBuilder.ConnectionString))
            {
                using (var transactionScope = new TransactionScope(TransactionScopeOption.Required, transactionOptions, TransactionScopeAsyncFlowOption.Enabled))
                {
                    try
                    {
                        stopwatch.Start();
                        decimal result = 0;
                        if (!removedGroupIds.IsNullOrEmpty())
                        {
                            result = _eventBlockManager.UpdateWaitListStatus(eventScheduleBlockID, 4, new List<long>(), _objGetSessionInfo.LoginName, groupMasterIds: newlySelectedGroupIds, sqlConnectionObj: sqlConnectionObj);
                            stopwatch.Stop();
                            LoggingManager.WriteInfo($"Time spent in updating {"Cancelled"} status of players against block : {stopwatch.ElapsedMilliseconds} milliseconds");
                            stopwatch.Reset();
                        }

                        if (result.Equals(0))
                        {
                            if (!newlySelectedGroupPlayers.IsNullOrEmpty())
                            {
                                stopwatch.Start();
                                bool isSeatAvailable = _eventBlockManager.IsBlockAllocationSeatAvailable(newlySelectedGroupPlayers.Count, eventScheduleBlockID, sqlConnectionObj: sqlConnectionObj);
                                stopwatch.Stop();
                                LoggingManager.WriteInfo($"Time spent in getting seat available status for block : {stopwatch.ElapsedMilliseconds} milliseconds");
                                stopwatch.Reset();
                                if (isSeatAvailable)
                                {

                                    Parallel.ForEach(newlySelectedGroupPlayers, (player) =>
                                    {
                                        this.AddValidPlayerToBlockAllocation(newPlayersToBeAssigned, lstPlayeridsToAssignOffer, player);
                                    });

                                    stopwatch.Start();
                                    bool passed = _dal.InsertEventInvitations(new Dictionary<string, BlockAllocation>(newPlayersToBeAssigned), sqlConnectionObj: sqlConnectionObj);
                                    stopwatch.Stop();
                                    LoggingManager.WriteInfo($"Time spent in marking players' status as RSVP : {stopwatch.ElapsedMilliseconds} milliseconds");
                                    stopwatch.Reset();

                                    if (passed)
                                    {
                                        stopwatch.Start();
                                        PatronOffer patronOffer = this.CreatePatronOfferObj(sqlConnectionObj: sqlConnectionObj);
                                        stopwatch.Stop();
                                        LoggingManager.WriteInfo($"Time spent in creating Offer detail : {stopwatch.ElapsedMilliseconds} milliseconds");
                                        stopwatch.Reset();
                                        if (lstPlayeridsToAssignOffer.Any() && patronOffer != null)
                                        {
                                            stopwatch.Start();
                                            patronOffer.PlayerIds = ConversionHelper.ToDataTable(lstPlayeridsToAssignOffer.ToList<OfferInsertPlayer>());
                                            DataSet dsResult = _objOffer.AssignSameOffertoMultiplePatron(patronOffer, sqlConnectionObj: sqlConnectionObj);

                                            if (dsResult != null && dsResult.Tables != null && dsResult.Tables[0].Rows.Count > 0)
                                                ErrorLogHelper.LogPlayerOfferInsertErrors(dsResult);
                                            stopwatch.Stop();
                                            LoggingManager.WriteInfo($"Time spent in assigning offers to players : {stopwatch.ElapsedMilliseconds} milliseconds");
                                            stopwatch.Reset();

                                        }

                                        stopwatch.Start();
                                        this.CreateUpdateGroupEventBlockBenefits(eventScheduleBlockID, newlySelectedGroupIds);
                                        stopwatch.Stop();
                                        LoggingManager.WriteInfo($"Time spent in creating mapping of assigned groups with Block : {stopwatch.ElapsedMilliseconds} milliseconds");
                                        stopwatch.Reset();
                                    }
                                    else
                                    {
                                        transactionScope.Dispose();
                                        lblListMessage.Text = NOT_SAVED;
                                        lblListMessage.ForeColor = System.Drawing.Color.Red;
                                    }
                                }
                                else
                                {
                                    transactionScope.Dispose();
                                    lblErorUpdateStatus.Text = Localize("lblSeatNotAvailErrMsg");
                                    lblListMessage.Text = Localize("lblSeatNotAvailErrMsg");
                                    lblListMessage.ForeColor = System.Drawing.Color.Red;
                                }
                            }
                            else
                            {
                                transactionScope.Dispose();
                                lblListMessage.Text = "Selected Groups don't have valid players to add into event block.";
                                //lblListMessage.ForeColor = System.Drawing.Color.Red;
                            }

                            if (!removedGroupPlayers.IsNullOrEmpty())
                            {
                                if (lstPlayeridsToRemoveOffer.Any())
                                {
                                    stopwatch.Start();

                                    DataTable dtRemovedGroupIds = new DataTable();
                                    dtRemovedGroupIds.Columns.Add("GroupMasterID", typeof(int));
                                    removedGroupIds.ForEach(x=>
                                    {
                                        var row = dtRemovedGroupIds.NewRow();
                                        row[0] = x.ToString();
                                        dtRemovedGroupIds.Rows.Add(row);
                                    });
                                    DataTable dtPlayerIds = ConversionHelper.ToDataTable(new List<OfferRemovePlayer>());
                                    DataSet dsResult = _objOffer.RemoveOfferFromMultiPlePlayers(OfferSearchId, dtPlayerIds, objSessionInfo.LoginName, PropertyId, objSessionInfo.LoginName, "EventBlock", Request.UserHostAddress, Session["AuthComments"] as string, FormDAL.longornull(Session["AuthReason"]), (int)OverRideType.DeleteOffer, eventScheduleBlockID, dtRemovedGroupIds);

                                    if (dsResult != null && dsResult.Tables != null && dsResult.Tables[0].Rows.Count > 0)
                                        ErrorLogHelper.LogPlayerOfferRemovalErrors(dsResult, txtOffer.Text);

                                    stopwatch.Stop();
                                    LoggingManager.WriteInfo($"Time spent in removing offers from players : {stopwatch.ElapsedMilliseconds} milliseconds");
                                    stopwatch.Reset();
                                }

                                stopwatch.Start();
                                this.CreateUpdateGroupEventBlockBenefits(eventScheduleBlockID, newlySelectedGroupIds);
                                stopwatch.Stop();
                                LoggingManager.WriteInfo($"Time spent in creating mapping of assigned groups with Block : {stopwatch.ElapsedMilliseconds} milliseconds");
                                stopwatch.Reset();
                            }

                            lblListMessage.Text = PLAYER_UPLOAD_SUCCESSFULLY;
                            lblListMessage.ForeColor = System.Drawing.Color.Green;
                            BindInvitedPlayers(eventScheduleBlockID);
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggingManager.WriteError(ex.ToString());
                        transactionScope.Dispose();
                        lblListMessage.Text = "Error occurred..";
                    }
                }
            }




            btnCancelGroupPopup_Click(sender, e);

        }

        protected void uc_CustomDataList_Deleting(object sender, EventArgs e)
        {
            try
            {
                DataListItem data = (DataListItem)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnDataKeyValue = (HiddenField)data.FindControl("hdnDataKeyValue");
                int.TryParse(hdnDataKeyValue.Value, out var groupId);
                uc_GroupSearchView.GroupMasterIds.Remove(groupId);
                uc_GroupSearchView.btnSearchResult_Click(null, null);
                UserSelectedGroupModels.RemoveAll(x => x.GroupMasterID.Equals(groupId));
                //SelectedGroupModels = SelectedGroupModels;
                //UpdateGroupDDL();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        protected void btnAddGroup_Click(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            lblListMessage.Text = string.Empty;
            uc_GroupSearchView.SelectedGroups = null;
            uc_GroupSearchView.btnSearchResult_Click(sender, e);            
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAddOrImportPopup');", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchGroupSearchPopup", "LaunchGroupSearchPopup('Add/Remove Groups');", true);
        }

        #endregion

        #region " Add / Import Player(s)"
        /// <summary>
        /// Bulk Upload Player to Invitation List
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void imgBtnAccessListSave_OnClick(object sender, EventArgs e)
        {
            try
            {
                bool _Deceased = false, _MergeVictim = false, _TempPlayer = false, _Archived = false, success = false, error = false;
                bool _IsPlayerTierValid = false;
                long PlayerID = 0, PlayerCounts = -1;

                var objDictionary = InvitedPlayers;
                if (!fuAddAccessList.HasFile)
                {
                    lblListMessage.Text = PLEASE_SELECT_CSV;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAddOrImportPopUp", "LaunchAddOrImportPopUp('Add Patrons');", true);
                    //ScriptManager.RegisterStartupScript(Page, GetType(), MY_FUN1, "PopDialog('#dialogAddAccesspage');", true);
                    return;
                }
                if (radBtnAccessType.Items.OfType<ListItem>().Count(x => x.Selected) <= 0)
                {
                    lblListMessage.Text = PLEASE_SELECT_ACCESS_TYPE;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAddOrImportPopUp", "LaunchAddOrImportPopUp('Add Patrons');", true);
                    return;
                }
                if (fuAddAccessList.HasFile && fuAddAccessList.FileName.EndsWith(CSV))
                {
                    string filePath = UPLOADS + fuAddAccessList.FileName;
                    string path = Server.MapPath(filePath);
                    fuAddAccessList.SaveAs(path);
                    string[] playerIds = File.ReadAllLines(path);
                    if (objDictionary == null)
                    {
                        objDictionary = new Dictionary<string, BlockAllocation>();
                    }
                    //if (string.IsNullOrWhiteSpace(txtBlockCount.Text) || Convert.ToInt32(txtBlockCount.Text) == 0)
                    //{
                    //    lblListMessage.Text = string.Format(SEAT_NOT_AVAILABLE_FOR_N_PLAYERS, playerIds.Count());
                    //    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAddOrImportPopUp", "LaunchAddOrImportPopUp('Add Patrons');", true);
                    //    return;
                    //}
                    foreach (var playerId in playerIds)
                    {
                        PlayerID = _dal.GetPlayerID(playerId.Trim());
                        if (PlayerID != 0)
                        {
                            _IsPlayerTierValid = IsPlayerTierValid(playerId.Trim());
                            PlayerCounts = _dal.CheckPlayerCounts(playerId.Trim(), eventScheduleBlockID);
                            if (PlayerCounts == 0)
                            {
                                PlayerManager objPM = new PlayerManager();
                                PlayerRestriction playerRestriction = PlayerRestriction(PlayerID, PropertyId, Restrictions.IssueEventBlockManagementReservations, _objGroupPermission.DAPOVERRIDE);
                                _Deceased = objPM.PlayerDeceased(PlayerID);
                                _TempPlayer = objPM.IsTempPlayer(PlayerID);
                                _Archived = objPM.PlayerArchived(PlayerID);
                                MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                                _MergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(PlayerID);
                                if (_Archived)
                                {
                                    error = true;
                                }

                                if (!_TempPlayer && !playerRestriction.IsRestricted && !_Deceased && !_MergeVictim && _IsPlayerTierValid && !_Archived)
                                {

                                    if (!objDictionary.ContainsKey(playerId.Trim()))
                                    {
                                        success = true;
                                        objDictionary.Add(playerId.Trim(), new BlockAllocation
                                        {
                                            Blacklist = radBtnAccessType.SelectedValue != ONE,
                                            EventScheduleBlockID = eventScheduleBlockID,
                                            UniversalPlayerID = playerId.Trim(),
                                            PlayerID = PlayerID,
                                            CreatedBy = _objGetSessionInfo.LoginName,
                                            AllocationStatusID = 6,
                                            AllocationCount = 1

                                        });
                                    }
                                    else
                                    {
                                        objDictionary[playerId.Trim()] = new BlockAllocation
                                        {
                                            Blacklist = radBtnAccessType.SelectedValue != ONE,
                                            EventScheduleBlockID = eventScheduleBlockID,
                                            UniversalPlayerID = playerId.Trim(),
                                            PlayerID = PlayerID,
                                            CreatedBy = _objGetSessionInfo.LoginName,
                                            AllocationStatusID = 6,
                                            AllocationCount = 1
                                        };
                                    }
                                }
                            }
                        }
                    }


                    if (objDictionary.Any())
                    {
                        bool saved = _dal.InsertEventInvitations(objDictionary);
                        if (!saved)
                        {
                            lblListMessage.Text = NOT_SAVED;
                        }
                        else
                        {
                            if (success && _Archived)
                            {
                                lblListMessage.Text = Localize("UPLOAD_ERROR");
                                lblListMessage.ForeColor = System.Drawing.Color.Red;
                            }
                            if (success && error)
                            {
                                lblListMessage.Text = Localize("UPLOAD_ERROR");
                                lblListMessage.ForeColor = System.Drawing.Color.Red;
                            }
                            else
                            {
                                lblListMessage.Text = PLAYER_UPLOAD_SUCCESSFULLY;
                                lblListMessage.ForeColor = System.Drawing.Color.Green;
                                BindInvitedPlayers(eventScheduleBlockID);
                            }

                        }
                    }
                    else
                    {
                        if (_Archived)
                        {
                            lblListMessage.Text = Localize("ARCHIVE_NOT_ALLOW");
                            lblListMessage.ForeColor = System.Drawing.Color.Red;
                        }
                        else
                        {
                            lblListMessage.Text = $"{NO_DATA_PRESENT} or playerId already added to block.";
                        }
                    }
                }
                else
                {
                    lblListMessage.Text = $"{UNSUPPORTED_FILE_TYPE}, only CSV is supported";
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAddOrImportPopUp", "LaunchAddOrImportPopUp('Add Patrons');", true);
            }
            catch (Exception ex)
            {
                lblListMessage.Text = SOMETHING_WENT_WRONG;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAddOrImportPopUp", "LaunchAddOrImportPopUp('Add Patrons');", true);
                ErrorLoggerDAL.ErrorLog(Resource.AWARD_EVENT_DETAIL, Resource.IMAGE_BTN_ACCESS_LIST, ex.Message);
            }
        }

        /// <summary>
        /// Add Single Player to Invitation List
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void imgBtnAddPlayerSave_OnClick(object sender, EventArgs e)
        {
            try
            {
                imgBtnAddPlayerSave.Enabled = false;
                lblListMessage.Text = string.Empty;
                lblListMessage.Text = string.Empty;

                bool _Deceased = false, _MergeVictim = false, _TempPlayer = false, _Archived = false;
                long PlayerID = 0, PlayerCounts = -1;

                if (string.IsNullOrEmpty(txtPlayerId.Text))
                {
                    lblListMessage.Text = PLAYER_ID_REQUIRED;
                    return;
                }

                PlayerID = _dal.GetPlayerID(txtPlayerId.Text.Trim());

                if (!IsPlayerTierValid(txtPlayerId.Text.Trim()))
                {
                    lblListMessage.Text = PLAYER_WITH_TIER_CANT_BE_ADDED;
                    return;
                }


                var entity = new BlockAllocation
                {
                    Blacklist = chkIsPlayerBlackList.Checked,
                    EventScheduleBlockID = eventScheduleBlockID,
                    UniversalPlayerID = txtPlayerId.Text.Trim(),
                    PlayerID = PlayerID,
                    CreatedBy = _objGetSessionInfo.LoginName,
                    AllocationStatusID = 6,
                    AllocationCount = 1
                };
                //GetPlayerID, CheckPlayerCounts

                if (PlayerID != 0)
                {
                    PlayerCounts = _dal.CheckPlayerCounts(txtPlayerId.Text.Trim(), eventScheduleBlockID);

                    if (PlayerCounts == 0)
                    {
                        if (string.IsNullOrWhiteSpace(txtBlockCount.Text) || Convert.ToInt32(txtBlockCount.Text) == 0)
                        {
                            lblListMessage.Text = String.Format(SEAT_NOT_AVAILABLE);
                            return;
                        }


                        PlayerManager objPM = new PlayerManager();
                        PlayerRestriction playerRestriction = PlayerRestriction(PlayerID, PropertyId, Restrictions.IssueEventBlockManagementReservations, _objGroupPermission.DAPOVERRIDE);
                        _Deceased = objPM.PlayerDeceased(PlayerID);
                        _TempPlayer = objPM.IsTempPlayer(PlayerID);
                        _Archived = objPM.PlayerArchived(PlayerID);
                        MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                        _MergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(PlayerID);

                        if (!_TempPlayer && !playerRestriction.IsRestricted && !_Deceased && !_MergeVictim && !_Archived)
                        {
                            bool saved = _dal.InsertEventInvitations(new Dictionary<string, BlockAllocation> { { entity.UniversalPlayerID, entity } });
                            if (!saved)
                            {
                                lblListMessage.Text = PLAYER_ADDED_FAILED;
                            }
                            else
                            {
                                lblListMessage.Text = PLAYER_ADDED_SUCCESSFULLY;
                                lblListMessage.ForeColor = System.Drawing.Color.Green;
                                ScriptManager.RegisterStartupScript(Page, GetType(), CLOSE_UPPER_LEVEL_POPUP, "CloseUpperLevelPopup();", true);
                                BindInvitedPlayers(eventScheduleBlockID);
                            }
                        }
                        else
                        {
                            string message = string.Empty;
                            if (_MergeVictim || _Deceased || _TempPlayer)
                            {
                                message = GlobalConstants.FUNCTIONNOTALLOWED;
                            }
                            if (_Archived)
                            {
                                message = GlobalConstants.FUNCTIONARCHIVENOTALLOWED;
                            }
                            else if (playerRestriction.IsRestricted)
                            {
                                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
                            }
                            lblListMessage.Text = message;
                        }
                    }
                    else
                    {
                        lblListMessage.Text = PLAYER_ALREADY_IN_LIST;
                    }
                }
                else
                    lblListMessage.Text = PLAYER_DOES_NOT_EXIST;
            }
            catch (Exception ex)
            {
                lblListMessage.Text = SOMETHING_WENT_WRONG;
                ErrorLoggerDAL.ErrorLog(Resource.AWARD_EVENT_DETAIL, Resource.IMAGE_BTN_ACCESS_LIST, ex.Message);
            }
        }

        /// <summary>
        /// Delete All Associated Players with selected Event
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void imgBtnClearInvitationList_OnClick(object sender, EventArgs e)
        {
            _dal.DeleteAllEventInvitations(eventScheduleBlockID);
            lblListMessage.Text = Localize("ListClearErrMsg");
            lblListMessage.ForeColor = System.Drawing.Color.Green;
            BindInvitedPlayers(eventScheduleBlockID);
            ScriptManager.RegisterStartupScript(Page, GetType(), "CloseUpperLevelPopup", "CloseUpperLevelPopup();", true);
        }

        /// <summary>
        /// Search X-Player associated with this Event, by Universal PlayerID
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void imgBtnFindPlayers_OnClick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFindPlayerId.Text))
            {
                lblListMessage.Text = Localize("lblPlayerIdReqErrMsg");
                return;
            }
            // string finalUniversalPlayerID = StringModifier.AdjustUniversalPlayerIdLength(txtFindPlayerId.Text.Trim());
            DataSet ds = _dal.GetPlayerListStatus(eventScheduleBlockID, txtPlayerId.Text.Trim());
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                lblListMessage.Text = ds.Tables[0].Rows[0]["FullName"] + "  " + (Convert.ToBoolean(ds.Tables[0].Rows[0]["Blacklist"]) ? Localize("BlacklistMsg") : Localize("WhitelistMsg"));
            }
            else
            {
                lblListMessage.Text = Localize("NoPlayerErrMsg");
            }
        }

        protected void grdPatronGrid_OnInitializeRow(object sender, RowEventArgs e)
        {
            var status = e.Row.Items[grdPatronGrid.Columns.FromKey("AllocationStatus").Index].Value.ToString();
            if (status == "Picked Up")
            {
                e.Row.Items[8].CssClass = "chk-disabled";
            }
        
        }
        #endregion

        #region " Private methods"

        /// <summary>
        /// Binds the waiting list.
        /// </summary>
        private void BindWaitingList()
        {
            lblError.Text = "";
            lblMessage.Text = "";
            List<EventScheduleWaitList> lst = new List<EventScheduleWaitList>();
            lst = _eventBlockManager.GetEventBlocksWaitList(eventScheduleBlockID);

            grdWaitingList.ClearDataSource();
            grdWaitingList.DataSource = lst;
            grdWaitingList.DataBind();
        }

        /// <summary>
        /// Binds the grid.
        /// </summary>
        /// <param name="Searchtext">The searchtext.</param>
        private void BindGrid(String searchtext = "")
        {
            try
            {
                lblError.Text = string.Empty;
                List<EventScheduleWaitList> lst = new List<EventScheduleWaitList>();
                lst = _eventBlockManager.GetEventBlocksPlayerList(eventScheduleBlockID, searchtext);

                grdPatronGrid.ClearDataSource();
                Session["EventScheduleWaitList"] = null;
                grdPatronGrid.DataSource = Session["EventScheduleWaitList"] = lst;
                grdPatronGrid.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Resource.BTN_WAITING_LIST_CLICK, Resource.VIEW_BLOCK, ex.Message);
            }
        }
        /// <summary>
        /// Binds the grid search.
        /// </summary>
        /// <param name="Searchtext">The searchtext.</param>
        private void BindGridSearch(String searchtext = "")
        {
            try
            {
                lblError.Text = "";
                List<EventScheduleWaitList> lst = new List<EventScheduleWaitList>();
                lst = _eventBlockManager.GetEventBlocksPlayerListSearch(eventScheduleBlockID, searchtext);

                grdPatronGrid.ClearDataSource();
                grdPatronGrid.DataSource = lst;
                grdPatronGrid.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnWaitingList_Click", "ViewBlock", ex.Message);
            }
        }

        /// <summary>
        /// Binds the data.
        /// </summary>
        private List<EventBlockDetail> BindData()
        {
            List<EventBlockDetail> lstBlockDetails = new List<EventBlockDetail>();
            try
            {
                lstBlockDetails = _eventBlockManager.GetEventBlockDetail(eventScheduleBlockID);
                if (lstBlockDetails.Count > 0)
                {
                    txtEventName.Text = lstBlockDetails[0].EventName;
                    txtEventCode.Text = lstBlockDetails[0].EventCode;
                    hdnEventID.Value = Convert.ToString(lstBlockDetails[0].EventId) ?? string.Empty;
                    txtEventStartDate.Text = lstBlockDetails[0].ScheduleStartTime == null ? string.Empty
                   : DateTime.ParseExact(String.Format("{0:MM-dd-yyyy}", lstBlockDetails[0].ScheduleStartTime), "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");

                    txtEventStartTime.Text = lstBlockDetails[0].ScheduleStartTime == null
                    ? string.Empty
                    : Convert.ToDateTime(lstBlockDetails[0].ScheduleStartTime).ToShortTimeString();

                    txtEventEndDate.Text = lstBlockDetails[0].ScheduleEndTime == null ? string.Empty
                   : DateTime.ParseExact(String.Format("{0:MM-dd-yyyy}", lstBlockDetails[0].ScheduleEndTime), "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");

                    txtEventEndTime.Text = lstBlockDetails[0].ScheduleEndTime == null
                    ? string.Empty
                    : Convert.ToDateTime(lstBlockDetails[0].ScheduleEndTime).ToShortTimeString();

                    txtBlockName.Text = lstBlockDetails[0].BlockName;
                    txtBlockCode.Text = lstBlockDetails[0].BlockCode;
                    drpStatus.SelectedValue = Convert.ToString(lstBlockDetails[0].Active);
                    txtBlockCount.Text = Convert.ToString(lstBlockDetails[0].BlockCount);
                    txtBlockOverage.Text = Convert.ToString(lstBlockDetails[0].BlockOverage);
                    drpBlockOverage.SelectedValue = Convert.ToString(lstBlockDetails[0].BlockOverageType);
                    txtMAxNoAllowed.Text = Convert.ToString(lstBlockDetails[0].MaxAllowedPerPlayer);
                    txtBlockValue.Text = lstBlockDetails[0].BlockValue > 0 ? String.Format("{0:0.##}", lstBlockDetails[0].BlockValue) : string.Empty;
                    txtCostToPatron.Text = lstBlockDetails[0].CostToPlayer > 0 ? String.Format("{0:0.##}", lstBlockDetails[0].CostToPlayer) : string.Empty;
                    if (lstBlockDetails[0].BucketViewID > 0)
                    {
                        BucketViewInfo bucketViewInfo = BucketApiHandler.ApiAccess.GetBucketViewById(lstBlockDetails[0].BucketViewID, false);
                        txtBucketToCharge.Text = txtBucketToCharge.ToolTip = bucketViewInfo.DisplayName;
                        Session["BucketViewIdForCharge"] = Convert.ToString(lstBlockDetails[0].BucketViewID);
                    }
                    else
                    {
                        Session["BucketViewIdForCharge"] = null;
                    }
                    if (lstBlockDetails[0].TierID > 0)
                        drpTier.SelectedValue = Convert.ToString(lstBlockDetails[0].TierID);
                    txtNotificationAddress.Text = lstBlockDetails[0].NotificationEmailAddress;
                    txtNotifyAvailableCount.Text = Convert.ToString(lstBlockDetails[0].NotifyAvailableCount);

                    txtReservationStartDate.Text = lstBlockDetails[0].ReservationStartDateTime == DateTime.MinValue ? string.Empty
                  : DateTime.ParseExact(String.Format("{0:MM-dd-yyyy}", lstBlockDetails[0].ReservationStartDateTime), "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");

                    txtReservationStartTime.Text = lstBlockDetails[0].ReservationStartDateTime == DateTime.MinValue
                    ? string.Empty
                    : Convert.ToDateTime(lstBlockDetails[0].ReservationStartDateTime).ToShortTimeString();

                    txtReservationEndDate.Text = lstBlockDetails[0].ReservationEndDateTime == DateTime.MinValue ? string.Empty
                   : DateTime.ParseExact(String.Format("{0:MM-dd-yyyy}", lstBlockDetails[0].ReservationEndDateTime), "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");

                    txtReservationEndTime.Text = lstBlockDetails[0].ReservationEndDateTime == DateTime.MinValue
                    ? string.Empty
                    : Convert.ToDateTime(lstBlockDetails[0].ReservationEndDateTime).ToShortTimeString();

                    txtHotelRoomType.Text = lstBlockDetails[0].HotelRoomType;
                    if (lstBlockDetails[0].Available < 0)
                        txtAvailable.Text = "0";
                    else
                        txtAvailable.Text = Convert.ToString(lstBlockDetails[0].Available);
                    txtRSVP.Text = lstBlockDetails[0].RSVP;
                    txtPickedUp.Text = lstBlockDetails[0].PickedUp;
                    txtNoShow.Text = lstBlockDetails[0].NoShow;
                    txtCancelled.Text = lstBlockDetails[0].Cancelled;
                    txtWaitListed.Text = lstBlockDetails[0].WaitListed;
                    PopulateEventTypeDetails(lstBlockDetails[0].EventTypeID);
                    Session["AvailableCount"] = txtAvailable.Text;
                    if (lstBlockDetails[0].OfferlevelID == 0)
                    {
                        txtOffer.Text = "";
                        btnAddChange.Enabled = false;
                    }
                    else if (lstBlockDetails[0].OfferlevelID == 1 || lstBlockDetails[0].OfferlevelID == 2)
                    {
                        txtOffer.Text = Convert.ToString(lstBlockDetails[0].OfferName);
                        OfferSearchId = Convert.ToInt64(lstBlockDetails[0].OfferID);
                        btnAddChange.Enabled = false;
                    }
                    else if (lstBlockDetails[0].OfferlevelID == 3)
                    {
                        txtOffer.Text = Convert.ToString(lstBlockDetails[0].OfferName);
                        OfferSearchId = Convert.ToInt64(lstBlockDetails[0].OfferID);
                        bool isMasterEventActive = eventManagementDal.GetMasterEventActiveStatus(eventID);
                        if (isMasterEventActive)
                        {
                            btnAddChange.Enabled = false;
                        }
                        else
                        {
                            btnAddChange.Enabled = true;
                        }

                    }
                    else
                    {
                        btnAddChange.Enabled = false;
                    }
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
            return lstBlockDetails;
        }

        /// <summary>
        /// Populates the event type details.
        /// </summary>
        /// <param name="EventTypeId">The event type identifier.</param>
        private void PopulateEventTypeDetails(long eventTypeId)
        {
            EventManagementDal evtDal = new EventManagementDal();
            EventTypeDetail eventDetail = evtDal.GetEventTypeByEventTypeID(eventTypeId);
            if (eventDetail != null)
            {
                divReservationstart.Visible = eventDetail.IsReservationStartDateTime;
                lblReservationStart.Visible = eventDetail.IsReservationStartDateTime;
                divReservationend.Visible = eventDetail.IsReservationEndDateTime;
                lblReservationEnd.Visible = eventDetail.IsReservationEndDateTime;
                txtHotelRoomType.Visible = eventDetail.IsHotelRoomType;
                lblRoomType.Visible = eventDetail.IsHotelRoomType;
                drpTier.Visible = eventDetail.IsTier;
                lblTier.Visible = eventDetail.IsTier;
            }
        }

        /// <summary>
        /// Binds the tier.
        /// </summary>
        private void BindTier()
        {
            ListItem objList = new ListItem(text: "Select One", value: "0");
            _ = new DataSet();
            DataSet ds = new EventManagementDal().GetTier();
            drpTier.DataSource = ds;
            drpTier.DataTextField = "TierName";
            drpTier.DataValueField = "TierID";
            drpTier.Items.Insert(0, objList);
            drpTier.DataBind();
        }

        /// <summary>
        /// Gets or sets the invited players.
        /// </summary>
        /// <value>
        /// The invited players.
        /// </value>
        private Dictionary<string, BlockAllocation> InvitedPlayers
        {
            get
            {
                return (ViewState["InvitedPlayers"] != null)
                    ? (Dictionary<string, BlockAllocation>)ViewState["InvitedPlayers"]
                    : null;
            }
            set { ViewState["InvitedPlayers"] = value; }
        }

        /// <summary>
        /// Binds the invited players.
        /// </summary>
        /// <param name="eventDefinitionId">The event definition identifier.</param>
        private void BindInvitedPlayers(long eventDefinitionId)
        {
            long whiteListCount = 0, blackListCount = 0;
            _dal.GetEventListCounts(eventDefinitionId, ref whiteListCount, ref blackListCount);
            txtTotalWhiteListRecords.Text = whiteListCount.ToString();
            txtTotalBlackListRecords.Text = blackListCount.ToString();
        }

        private long GetAdGroupId()
        {
            long AdGroupId = 0;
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
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo
                            {
                                GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString()),
                                GroupName = row.ItemArray.GetValue(1).ToString()
                            };
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }
            if (adGroupList != null && adGroupList.Any())
            {
                string[] ADsGroupList = objSessionInfo.ADGroups.TrimEnd(',').Split(',');
                foreach (string AdGroup in ADsGroupList)
                {
                    var adGroup = adGroupList.Where(x => x.GroupName == AdGroup).FirstOrDefault();
                    if (adGroup != null)
                    {
                        AdGroupId = adGroup.GroupId;
                        break;
                    }
                }
            }
            return AdGroupId;
        }

        private long GetAdjustmentDoneAfterDBSuccess(long playerId, decimal adjustmentAmount, out string errorMsg, long parentTransId = 0)
        {
            long resultTransactionId = 0;
            errorMsg = string.Empty;
            try
            {
                if (Session["BucketViewIdForCharge"] == null ||
                   Session["DefaultProp"] == null ||
                   Session["PropertyIdBasedOnEvent"] == null ||
                   Session["AuthComments"] == null ||
                   Session["AuthReason"] == null)
                {
                    errorMsg = "Invalid session object!!!";
                    ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, errorMsg);
                }
                else
                {
                    if (parentTransId != 0)
                    {
                        var voidcomp = new CompIssueReversal()
                        {
                            Amount = (Math.Abs(adjustmentAmount) > 0) ? (int?)null : 0,
                            BucketViewId = Convert.ToInt32(Session["BucketViewIdForCharge"]),
                            DefaultPropertyId = Convert.ToInt64(Session["DefaultProp"]),
                            InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                            OverrideTypeId = (long)OverRideType.EventBlock,
                            ParentTransactionId = parentTransId,
                            PlayerId = playerId,
                            UserId = SessionUserId,
                            ReasonId = FormDAL.longornull(Session["AuthReason"]),
                            Comments = Session["AuthComments"] as string,
                            TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.EventBlock
                        };
                        (bool isSuccess, string message, long transactionId) = BucketApiHandler.ApiAccess.VoidComp(voidcomp);

                        if (isSuccess && string.IsNullOrEmpty(message) && !transactionId.Equals(0))
                        {
                            resultTransactionId = transactionId;
                        }
                        else
                        {
                            ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, Localize("PlayerTransFailErrMsg") + playerId.ToString(), message);
                            errorMsg = message;
                        }
                    }
                    else
                    {
                        var redeemRequestMessage = GetTransactionRequestForRedeemption(
                           Convert.ToInt32(Session["BucketViewIdForCharge"]),
                           playerId,
                           Convert.ToInt64(Session["DefaultProp"]),
                           DateTime.Now,
                           adjustmentAmount,
                           DateTime.MinValue,
                           InterfacesEnum.OasisLoyaltyWeb.Description(),
                           TransactionTypesEnum.Redeem,
                           TransactionInitiatorsEnum.EventBlock,
                           Convert.ToInt32(Session["LoginUserId"]));

                        PublishHelper publishHelper = new PublishHelper();
                        (long transactionId, bool isSuccess) = publishHelper.PublishMessageForRedeemption(redeemRequestMessage, SessionUserId, out string errorMessage);

                        if (string.IsNullOrWhiteSpace(errorMessage) && !transactionId.Equals(0))
                        {
                            resultTransactionId = transactionId;
                        }
                        else
                        {
                            ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, Localize("PlayerTransFailErrMsg") + playerId.ToString(), errorMessage);
                            errorMsg = errorMessage;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return resultTransactionId;
        }

        private PointInfo GetTransactionRequestForRedeemption(int bucketViewId, long playerId, long propertyId, DateTimeOffset transactionDate,
            decimal amount, DateTime gamingDate, string interfaceName, TransactionTypesEnum transactionTypeId,
            TransactionInitiatorsEnum transactionInitiatorId, int userId)
        {
            PointInfo bucketTransaction = new PointInfo()
            {
                BucketViewId = bucketViewId,
                PlayerId = playerId,
                PropertyId = propertyId,
                TransactionDTO = transactionDate,
                Amount = amount,
                GamingDate = gamingDate,
                InterfaceName = interfaceName,
                TransactionTypeId = transactionTypeId,
                TransactionInitiatorId = transactionInitiatorId,
                UserId = userId
            };

            return bucketTransaction;
        }

        private void UpdateGroupDDL(List<GroupModel> groupModels)
        {
            ddlGroups.DataSource = groupModels;
            ddlGroups.DisplayFieldName = "GroupName";
            ddlGroups.DataKeyName = "GroupMasterID";
            ddlGroups.DataBind();
        }

        private void UpdateSelectedGroupList(List<GroupModel> selectedGroupModels)
        {
            if (selectedGroupModels == null)
            {
                var selectedGroups = this.GetGroupEventBlockBenefits(eventScheduleBlockID);
                selectedGroupModels = new List<GroupModel>();
                if (!selectedGroups.IsNullOrEmpty())
                {
                    uc_GroupSearchView.GroupMasterIds = selectedGroups.Select(x => x.GroupMasterID).ToList<int>();
                    selectedGroups.ForEach(x =>
                    {
                        selectedGroupModels.Add(new GroupModel() 
                        { 
                            GroupMasterID = x.GroupMasterID, 
                            GroupName = x.GroupName,
                        });
                    });
                    
                }
                else
                {
                    uc_GroupSearchView.GroupMasterIds = new List<int>();
                }

                DatabaseSavedSelectedGroupModels = selectedGroupModels;
            }


            this.UpdateGroupDDL(selectedGroupModels);
        }

        private int CreateUpdateGroupEventBlockBenefits(long eventScheduleBlockID, List<int> groupMasterIds)
        {
            int result = 1;
            try
            {
                List<GroupMasterBenefits> masterBenefits = ApiHelper.RestApiAccess.GetMasterBenefits();
                var benefitId = masterBenefits?.FirstOrDefault(x => x.BenefitName.Equals("Event Block", StringComparison.InvariantCultureIgnoreCase))?.BenefitID;
                if (benefitId != null)
                {
                    GroupOptionBenefitRequest groupOptionBenefitRequest = new GroupOptionBenefitRequest();
                    groupOptionBenefitRequest.BenefitDateTime = DateTime.Now;
                    groupOptionBenefitRequest.GroupBenefits = new List<GroupBenefit>() { new GroupBenefit()
                            {
                                BenefitID = benefitId.Value,
                                OtherBenefitTypeID = eventScheduleBlockID
                            }};
                    groupOptionBenefitRequest.GroupMasterIDs = groupMasterIds;
                    groupOptionBenefitRequest.IsMultiGroupAllowed = true;
                    var res = ApiHelper.RestApiAccess.AddGroupOptionBenefits(groupOptionBenefitRequest);
                }
            }
            catch (Exception ex)
            {
                result = -1;
                LoggingManager.WriteError(ex.ToString());
            }
            return result;
        }

        private List<Group> GetGroupEventBlockBenefits(long eventScheduleBlockID)
        {
            List<Group> groups = new List<Group>();
            try
            {
                List<GroupMasterBenefits> masterBenefits = ApiHelper.RestApiAccess.GetMasterBenefits();
                var benefitId = masterBenefits?.FirstOrDefault(x => x.BenefitName.Equals("Event Block", StringComparison.InvariantCultureIgnoreCase))?.BenefitID;
                if (benefitId.HasValue)
                {
                    var res = ApiHelper.RestApiAccess.GetGroups(new Models.BO.Filter.Group.GroupFilter() { BenefitId = benefitId.GetValueOrDefault(), OtherBenefitTypeId = eventScheduleBlockID });
                    if (!res.IsNullOrEmpty())
                    {
                        groups.AddRange(res);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
            return groups;
        }

        private bool IsValidGroupPlayer(EventBlockGroupPlayer groupPlayer, List<Restrictions> restrictionsToValidate, List<int> removedGroupMasterIds)
        {
            bool isValid = false;
            string univPlayerId = groupPlayer.UniversalPlayerID.Trim();
            long playerID = groupPlayer.Id;
            if (playerID != 0
                && (removedGroupMasterIds.IsNullOrEmpty()
                || !removedGroupMasterIds.Contains(groupPlayer.GroupMasterId)))
            {
                // Check if player is already associated to this event block, if yes, then will not re-add
                long existingplayerCounts = _dal.CheckPlayerCounts(univPlayerId, eventScheduleBlockID);
                if (existingplayerCounts == 0)
                {
                    bool isPlayerTierValid = IsPlayerTierValid(univPlayerId);
                    if (isPlayerTierValid)
                    {
                        PlayerManager objPM = new PlayerManager();
                        bool tempPlayer = objPM.IsTempPlayer(playerID);
                        if (!tempPlayer)
                        {
                            bool deceased = objPM.PlayerDeceased(playerID);
                            if (!deceased)
                            {
                                bool archived = objPM.PlayerArchived(playerID);
                                if (!archived)
                                {
                                    MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                                    bool mergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(playerID);
                                    if (!mergeVictim)
                                    {
                                        List<PlayerRestriction> playerRestrictions = this.GetPlayerRestrictions(playerID, PropertyId, restrictionsToValidate, _objGroupPermission.DAPOVERRIDE);
                                        if (!playerRestrictions.Any(x => x.IsRestricted))
                                        {
                                            isValid = true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return isValid;
        }

        private void AddValidPlayerToBlockAllocation(ConcurrentDictionary<string, BlockAllocation> playerBlockAllocationMapping, ConcurrentBag<OfferInsertPlayer> lstPlayeridsToAssignOffer, EventBlockGroupPlayer groupPlayer)
        {
            string univPlayerId = groupPlayer.UniversalPlayerID.Trim();
            long playerID = groupPlayer.Id;
            lstPlayeridsToAssignOffer.Add(new OfferInsertPlayer()
            {
                PlayerId = playerID,
                GroupMasterID = groupPlayer.GroupMasterId
            });
            if (!playerBlockAllocationMapping.ContainsKey(univPlayerId))
            {
                playerBlockAllocationMapping.TryAdd(univPlayerId, new BlockAllocation()
                {
                    Blacklist = false,
                    EventScheduleBlockID = eventScheduleBlockID,
                    UniversalPlayerID = univPlayerId,
                    PlayerID = playerID,
                    CreatedBy = _objGetSessionInfo.LoginName,
                    AllocationStatusID = 1,
                    AllocationCount = 1,
                    GroupMasterID = groupPlayer.GroupMasterId
                });
            }
            else
            {
                playerBlockAllocationMapping[univPlayerId] = new BlockAllocation()
                {
                    Blacklist = false,
                    EventScheduleBlockID = eventScheduleBlockID,
                    UniversalPlayerID = univPlayerId,
                    PlayerID = playerID,
                    CreatedBy = _objGetSessionInfo.LoginName,
                    AllocationStatusID = 1,
                    AllocationCount = 1,
                    GroupMasterID = groupPlayer.GroupMasterId
                };
            }
        }

        private string GetSuffix(string suffix)
        {
            if (string.IsNullOrEmpty(suffix))
            {
                suffix = string.Empty;
            }
            string Suffix = suffix;
            if (suffix.Equals("N/A", StringComparison.OrdinalIgnoreCase) || suffix.Equals("None", StringComparison.OrdinalIgnoreCase))
            {
                Suffix = string.Empty;
            }
            return Suffix;
        }

        private List<EventBlockGroupPlayer> GetPatronsFromServer(int groupMasterId, string PlayerIds = "", int top = 50, int skip = 0)
        {
            List<EventBlockGroupPlayer> players = new List<EventBlockGroupPlayer>();
            IEnumerable<Patron> result = ApiHelper.RestApiAccess.GetGroupPlayer(groupMasterId, PlayerIds, top, skip);
            if (result != null && result.Count() > 0)
            {
                players = result.Select(s => new EventBlockGroupPlayer()
                {
                    Id = s.PlayerID.GetValueOrDefault(),
                    UniversalPlayerID = s.UniversalPlayerID,
                    PlayerName = $"{s.FirstName} {s.MiddleName} {s.LastName} " + GetSuffix(s.Suffix),
                    IsEarner = s.IsEarner.GetValueOrDefault(),
                    IsRedeemer = s.IsRedeemer.GetValueOrDefault(),
                    GroupMasterId = groupMasterId
                }).ToList();
                players = players.OrderBy(p => p.PlayerName).ToList();
            }
            return players;
        }

        #endregion

        #region " Public methods"

        /// <summary>
        /// Closes the offer search popup.
        /// </summary>
        public void CloseOfferSearchPopup()
        {
            lblMessage.Text = "";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divOfferSearchPopup');", true);
        }

        /// <summary>
        /// Determines whether [is player tier valid] [the specified universal player identifier].
        /// </summary>
        /// <param name="UniversalPlayerID">The universal player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player tier valid] [the specified universal player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerTierValid(string universalPlayerID)
        {
            bool result = false;
            try
            {
                if (!drpTier.Visible)
                {
                    return true;
                }
                List<PlayerInfo> lstPlayerTierInfo = PlayerDAL.getPlayerTierInfo(universalPlayerID);
                if (lstPlayerTierInfo.Any())
                {
                    result = (lstPlayerTierInfo[0].TierId == Convert.ToInt64(drpTier.SelectedValue)) ? true : false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Resource.IS_PLAYER_TIER_VALID, Resource.VIEW_BLOCK, ex.Message);
            }
            return result;

        }

        #endregion

        #region " Protected methods"
        /// <summary>
        /// Validates this instance.
        /// </summary>
        /// <returns></returns>
        protected new bool Validate()
        {

            if (FormValidator.IsRequired(txtBlockName, lblMessage, "Block Name")) return false;
            if (FormValidator.IsRequired(txtBlockCount, lblMessage, "Block Count")) return false;
            if (!string.IsNullOrEmpty(txtBlockCount.Text))
            {
                if (Convert.ToInt32(txtBlockCount.Text) < (Convert.ToInt32(txtRSVP.Text) + Convert.ToInt32(txtPickedUp.Text) + Convert.ToInt32(txtNoShow.Text)))
                {
                    lblMessage.Text = Localize("BlockCountErrMsg");
                    return false;
                }
            }
            return true;
        }

        #endregion
        /// <summary>
        /// Players the restriction.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="overrideRestriction">if set to <c>true</c> [override restriction].</param>
        /// <returns></returns>
        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        private List<PlayerRestriction> GetPlayerRestrictions(long playerId, long propertyId, List<Restrictions> restrictions, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            List<PlayerRestriction> playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, string.Empty, restrictions, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }
    }
}