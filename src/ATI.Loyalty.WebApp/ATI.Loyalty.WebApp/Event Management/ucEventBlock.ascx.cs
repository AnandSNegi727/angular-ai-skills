using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.UserControls;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Utility;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class ucEventBlock : BaseUserControl
    {
        #region " Private Variables"

        private GroupPermissionInfo groupPermission = null;
        private SessionInfo _objSessionInfo;
        private EventManagementDal eventManagementDal = new EventManagementDal();
        bool Enabletier;
        bool EnableHotelroomType;
        bool EnableReservationStart;
        bool EnableReservationEnd;
        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();

        private static List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewInfo;

        #endregion

        #region " Public  Variables"
        public TextBox BlockOffer { get { return txtAddChangeOffer; } }

        public long BlockOfferSearchId
        {
            get
            {
                if (ViewState["BlockOfferSearchId"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(ViewState["BlockOfferSearchId"])))
                    return (long)ViewState["BlockOfferSearchId"];
                else
                    return 0;
            }
            set { ViewState["BlockOfferSearchId"] = value; }
        }

        public long EventScheduleId
        {
            get
            {
                if (ViewState["EventScheduleId"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(ViewState["EventScheduleId"])))
                    return (long)ViewState["EventScheduleId"];
                else
                    return 0;
            }
            set { ViewState["EventScheduleId"] = value; }
        }

        public long EventId
        {
            get
            {
                if (ViewState["EventId"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(ViewState["EventId"])))
                    return (long)ViewState["EventId"];
                else
                    return 0;
            }
            set { ViewState["EventId"] = value; }
        }

        public long BlockMasterEventID
        {
            get
            {
                if (ViewState["BlockMasterEventID"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(ViewState["BlockMasterEventID"])))
                    return (long)ViewState["BlockMasterEventID"];
                else
                    return 0;
            }
            set { ViewState["BlockMasterEventID"] = value; }
        }

        public string Control
        {
            get
            {
                if (ViewState["Control"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(ViewState["Control"])))
                    return (string)ViewState["EventScheduleId"];
                else
                    return string.Empty;
            }
            set { ViewState["Control"] = value; }
        }
        #endregion

        #region " Page Load"
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            txtAddBlockOverage.Enabled = groupPermission.EBM_EVENTBLOCKOVERAGE;

            if (!IsPostBack)
            {
                BindTier();
            }
        }

        #endregion

        #region " Public method"
        public void ResetControlls()
        {
            txtAddBlockName.Text = string.Empty;
            txtAddBlockCount.Text = string.Empty;
            txtAddBlockOverage.Text = string.Empty;
            txtAddMaxAlowed.Text = string.Empty;
            txtAddBlockValue.Text = string.Empty;
            txtCostToPatron.Text = string.Empty;
            txtAddNotificationEmailAddress.Text = string.Empty;
            txtAddNotifyAvailableCount.Text = string.Empty;
            txtAddReservationStart.Text = string.Empty;
            txtAddReservationEnd.Text = string.Empty;
            txtaddReservationStartTime.Text = string.Empty;
            txtaddReservationEndTime.Text = string.Empty;
            lblAddErrorMsg.Text = string.Empty;
            TxtHotelRoomType.Text = string.Empty;
            //ddlSubBucketToCharge.Items.Clear();
            ddlBucketToCharge.SelectedIndex = -1;
        }

        //public void EnableDisableSubBucket(bool isEnable)
        //{
        //    ddlSubBucketToCharge.Enabled = isEnable;
        //}

        public void BindEventScheduleByEventID()
        {
            Event eventDetail = new Event();
            eventDetail = new EventManagementDal().GetEvent(EventId);
            if (eventDetail != null)
            {
                txtAddEventName.Text = eventDetail.EventName;
                txtAddEventCode.Text = eventDetail.EventCode;
                if (eventDetail.OfferlevelID == 0)
                {
                    txtAddChangeOffer.Text = "";
                    btnAddChangeOffer.Enabled = false;
                }
                else if (eventDetail.OfferlevelID == 1 || eventDetail.OfferlevelID == 2)
                {
                    txtAddChangeOffer.Text = Convert.ToString(eventDetail.OfferName);
                    BlockOfferSearchId = Convert.ToInt64(eventDetail.EventOfferID);
                    btnAddChangeOffer.Enabled = false;
                }
                else if (eventDetail.OfferlevelID == 3)
                {
                    bool isMasterEventActive = eventManagementDal.GetMasterEventActiveStatus(eventDetail.EventMasterID ?? 0);
                    if (isMasterEventActive)
                    {
                        btnAddChangeOffer.Enabled = false;
                    }
                    else
                    {
                        btnAddChangeOffer.Enabled = true;
                    }
                }
                else
                {
                    btnAddChangeOffer.Enabled = false;
                }
                DateTime onlyStartDate = eventDetail.StartDateTime ?? DateTime.MinValue;
                txtAddEventStart.Text = onlyStartDate.Date.ToShortDateString();
                txtAddStartTime.Text = eventDetail.StartDateTime.Value.TimeOfDay.ToString();
                DateTime onlyEndDate = eventDetail.EndDateTime ?? DateTime.MinValue;
                txtAddEventEnd.Text = onlyEndDate.Date.ToShortDateString();
                txtAddEventEndTime.Text = eventDetail.EndDateTime.Value.TimeOfDay.ToString();
                long EventTypeId = Convert.ToInt64(eventDetail.EventTypeID);
                EventTypeDetail eventtypedetail = new EventTypeDetail();
                eventtypedetail = new EventManagementDal().GetEventTypeByEventTypeID(EventTypeId);
                Enabletier = eventtypedetail.IsTier;
                EnableHotelroomType = eventtypedetail.IsHotelRoomType;
                EnableReservationStart = eventtypedetail.IsReservationStartDateTime;
                EnableReservationEnd = eventtypedetail.IsReservationEndDateTime;
                if (Enabletier)
                {
                    lblTier.Visible = true;
                    ddlAddTier.Visible = true;
                }
                if (EnableHotelroomType)
                {
                    lblHotel.Visible = true;
                    TxtHotelRoomType.Visible = true;
                }
                if (EnableReservationStart)
                {
                    lblReservationStart.Visible = true;
                    txtAddReservationStart.Visible = true;
                    txtaddReservationStartTime.Visible = true;
                }
                else
                {
                    divReserveStartTime.Visible = false;
                    divReserveStart.Visible = false;
                }
                if (EnableReservationEnd)
                {
                    lblReservationEnd.Visible = true;
                    txtAddReservationEnd.Visible = true;
                    txtaddReservationEndTime.Visible = true;
                }
                else
                {
                    divReserveEndTime.Visible = false;
                    divReserveEnd.Visible = false;
                }
            }

        }

        public void BindEventScheduleByEventScheduleID()
        {
            List<EventScheduleOneTime> lsteventSchedule = new List<EventScheduleOneTime>();
            lsteventSchedule = new EventManagementDal().GetOneTimeEventSchedule(EventScheduleId);
            ViewState["BlockMasterEventID"] = lsteventSchedule.SingleOrDefault().MasterEventID;
            if (ViewState["BlockMasterEventID"] != null)
                BlockMasterEventID = (long)ViewState["BlockMasterEventID"];
            txtAddEventName.Text = lsteventSchedule[0].EventName;
            txtAddEventCode.Text = lsteventSchedule[0].EventCode;
            DateTime onlyStartDate = lsteventSchedule[0].StartDateTime;
            txtAddEventStart.Text = onlyStartDate.Date.ToShortDateString();
            txtAddStartTime.Text = lsteventSchedule[0].StartTime.ToString();
            DateTime onlyEndDate = lsteventSchedule[0].EndDateTime;
            txtAddEventEnd.Text = onlyEndDate.Date.ToShortDateString();
            txtAddEventEndTime.Text = lsteventSchedule[0].EndTime.ToString();
            long EventTypeId = Convert.ToInt64(lsteventSchedule[0].EventTypeID);
            EventTypeDetail eventtypedetail = new EventTypeDetail();
            eventtypedetail = new EventManagementDal().GetEventTypeByEventTypeID(EventTypeId);
            Enabletier = eventtypedetail.IsTier;
            EnableHotelroomType = eventtypedetail.IsHotelRoomType;
            EnableReservationStart = eventtypedetail.IsReservationStartDateTime;
            EnableReservationEnd = eventtypedetail.IsReservationEndDateTime;
            if (Enabletier)
            {
                lblTier.Visible = true;
                ddlAddTier.Visible = true;
            }
            if (EnableHotelroomType)
            {
                lblHotel.Visible = true;
                TxtHotelRoomType.Visible = true;
            }
            if (EnableReservationStart)
            {
                lblReservationStart.Visible = true;
                txtAddReservationStart.Visible = true;
                txtaddReservationStartTime.Visible = true;
            }
            else
            {
                divReserveStartTime.Visible = false;
                divReserveStart.Visible = false;
            }
            if (EnableReservationEnd)
            {
                lblReservationEnd.Visible = true;
                txtAddReservationEnd.Visible = true;
                txtaddReservationEndTime.Visible = true;
            }
            else
            {
                divReserveEndTime.Visible = false;
                divReserveEnd.Visible = false;
            }

        }

        #endregion

        #region " Private methods"

        private void BindTier()
        {
            ListItem objList = new ListItem(text: "Select One", value: "0");

            DataSet ds = new DataSet();
            ds = new EventManagementDal().GetTier();
            ddlAddTier.DataSource = ds;
            ddlAddTier.DataTextField = "TierName";
            ddlAddTier.DataValueField = "TierID";
            ddlAddTier.Items.Insert(0, objList);
            ddlAddTier.DataBind();
        }


        private bool validate()
        {
            if (FormValidator.IsRequired(txtAddBlockName, lblAddErrorMsg, "Block Name")) return false;
            if (FormValidator.IsRequired(txtAddBlockCount, lblAddErrorMsg, "Block Count")) return false;
            if (FormValidator.IsRequired(txtAddMaxAlowed, lblAddErrorMsg, "Max # Allowed")) return false;
            if (FormValidator.IsValidEmail(txtAddNotificationEmailAddress.Text, lblAddErrorMsg, "Notification Email Address")) return false;
            if (txtAddReservationStart.Enabled && txtAddReservationEnd.Enabled && !string.IsNullOrEmpty(txtAddReservationStart.Text) && !string.IsNullOrEmpty(txtAddReservationEnd.Text))
            {
                if (FormValidator.IsValidFromTo(txtAddReservationStart, txtAddReservationEnd, "Reservation Start date and End Date", lblAddErrorMsg)) return false;
            }
            if (!txtCostToPatron.Text.IsNullOrEmpty() && Convert.ToInt16(txtCostToPatron.Text) <= 0)
            {
                lblAddErrorMsg.Text = Globalize("EBMCostToPatron");
                lblAddErrorMsg.ForeColor = System.Drawing.Color.Red;
                return false;

            }
            if (Convert.ToInt16(ddlBucketToCharge.SelectedValue) > 0 && txtCostToPatron.Text.IsNullOrEmpty()) //making Cost to Patron mandtory if there exists a bucket 
            {
                lblAddErrorMsg.Text = Globalize("EBMCostToPatronRequired");
                lblAddErrorMsg.ForeColor = System.Drawing.Color.Red;
                return false;

            }

            if (!txtCostToPatron.Text.IsNullOrEmpty() && Convert.ToInt16(txtCostToPatron.Text) > 0 && Convert.ToInt16(ddlBucketToCharge.SelectedValue) < 0) //making bucket mandtory if there exists a cost
            {
                lblAddErrorMsg.Text = Globalize("EBMBucketRequired");
                lblAddErrorMsg.ForeColor = System.Drawing.Color.Red;
                return false;

            }
          
            return true;
        }

        #endregion       

        #region " Bind/Validate BucketView Status & Permission "
        public void BindBucketToCharge()
        {
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                   ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                   !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                   !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                   )?.ToList();

            if (extendedBucketViewList != null)
            {
                extendedBucketViewList = bucketViewInfo = ValidateBucketViews(extendedBucketViewList);

                ddlBucketToCharge.Items.Clear();
                ddlBucketToCharge.AppendDataBoundItems = true;
                ddlBucketToCharge.Items.Add(new ListItem("--Select--", "-1"));
                ddlBucketToCharge.DataSource = extendedBucketViewList.OrderBy(x => x.DisplayName);
                ddlBucketToCharge.DataTextField = "DisplayName";
                ddlBucketToCharge.DataValueField = "Id";
                ddlBucketToCharge.DataBind();
            }
        }

        private List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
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

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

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

            Session["FreePlayDict"] = dictFreePlay;
            Session["AuthorisationDict"] = dictAuthorisation;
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

        #region " Control Events"
        protected void btnAddEventBlockSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    EventSheduleBlock objEventBlock = new EventSheduleBlock
                    {
                        EventID = EventId,
                        EventScheduleID = EventScheduleId,
                        BlockName = txtAddBlockName.Text,
                        BlockCode = DateTime.Now.ToString().GetHashCode().ToString("x").ToUpper(),
                        BlockCount = Convert.ToInt32(txtAddBlockCount.Text),
                        MaxAllowedPerPlayer = Convert.ToInt32(txtAddMaxAlowed.Text)
                    };

                    if (!string.IsNullOrEmpty(txtAddBlockValue.Text))
                        objEventBlock.BlockValue = Convert.ToDecimal(txtAddBlockValue.Text);

                    if (!string.IsNullOrEmpty(txtCostToPatron.Text))
                        objEventBlock.CostToPlayer = Convert.ToDecimal(txtCostToPatron.Text);

                    if (!string.IsNullOrEmpty(ddlBucketToCharge.SelectedValue))
                        objEventBlock.BucketViewID = Convert.ToInt64(ddlBucketToCharge.SelectedValue);

                    if (!string.IsNullOrEmpty(txtAddNotificationEmailAddress.Text))
                        objEventBlock.NotificationEmailAddress = txtAddNotificationEmailAddress.Text;

                    if (!string.IsNullOrEmpty(txtAddNotifyAvailableCount.Text))
                        objEventBlock.NotifyAvailableCount = Convert.ToInt32(txtAddNotifyAvailableCount.Text);

                    if (!string.IsNullOrEmpty(txtAddBlockOverage.Text))
                    {
                        objEventBlock.BlockOverage = Convert.ToInt32(txtAddBlockOverage.Text);
                        objEventBlock.BlockOverageType = Convert.ToInt32(ddlAddBlockOverage.SelectedValue);
                    }
                    if (!string.IsNullOrEmpty(txtAddChangeOffer.Text))
                        objEventBlock.OfferID = BlockOfferSearchId;

                    if (!string.IsNullOrEmpty(ddlAddTier.SelectedValue) && ddlAddTier.Visible)
                        objEventBlock.TierID = Convert.ToInt64(ddlAddTier.SelectedValue);

                    if (!string.IsNullOrEmpty(TxtHotelRoomType.Text) && TxtHotelRoomType.Visible)
                        objEventBlock.HotelRoomType = TxtHotelRoomType.Text;

                    string ReservationStartDate = txtAddReservationStart.Text;
                    string ReservationStartTime = txtaddReservationStartTime.Text;
                    if (!string.IsNullOrEmpty(txtAddReservationStart.Text) && txtAddReservationStart.Visible)
                        objEventBlock.ReservationStartDateTime = Convert.ToDateTime(DateTime.Parse(ReservationStartDate + ' ' + ReservationStartTime, CultureInfo.InvariantCulture, DateTimeStyles.None));

                    string ReservationEndDate = txtAddReservationEnd.Text;
                    string ReservationEndTime = txtaddReservationEndTime.Text;
                    if (!string.IsNullOrEmpty(txtAddReservationEnd.Text) && txtAddReservationEnd.Visible)
                        objEventBlock.ReservationEndDateTime = Convert.ToDateTime(DateTime.Parse(ReservationEndDate + ' ' + ReservationEndTime, CultureInfo.InvariantCulture, DateTimeStyles.None));

                    objEventBlock.CreatedBy = _objSessionInfo.LoginName;
                    objEventBlock.Active = true;
                    long result = new EventManagementDal().InsertEventBlock(objEventBlock);
                    if (result.Equals(-1))
                    {
                        lblAddErrorMsg.Text = "Record inserted Successfully.Please refresh page to get updated records.";
                        lblAddErrorMsg.ForeColor = System.Drawing.Color.Green;
                        //ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Record inserted Successfully.',1);", true);
                    }
                }
                updPnlEvntBlck.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ucEventBlock", ex.Message);
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes has not been saved.',0);", true);
            }
        }

        protected void btnAddChangeOffer_Click(object sender, EventArgs e)
        {
            string currentPageFileName = new FileInfo(this.Request.Url.LocalPath).Name;
            if (currentPageFileName == "EVTManageEventsEdit.aspx")
            {
                var masterEvent = (EVTManageEventsEdit)this.Page;
                masterEvent.btnAddOffer_Click(null, null);
            }
            else if (currentPageFileName == "EVTEventScheduleSummary.aspx")
            {
                var masterEvent = (EVTEventScheduleSummary)this.Page;
                masterEvent.CloseBlockPopup();
                masterEvent.OpenOfferSearchPopup("ScheduleBlock");
            }
            else if (currentPageFileName == "EVTManageOnetimeSchedule.aspx")
            {
                var masterEvent = (EVTManageOnetimeSchedule)this.Page;

                masterEvent.OpenOfferSearchPopup("ScheduleBlock");
            }
            else if (currentPageFileName == "EVTManageEventSchedule.aspx")
            {
                var masterEvent = (EVTManageEventSchedule)this.Page;
                masterEvent.btnAddOffer_Click(null, null);
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                string currentPageFileName = new FileInfo(this.Request.Url.LocalPath).Name;
                if (currentPageFileName == "EVTManageEventsEdit.aspx")
                {
                    var award = (EVTManageEventsEdit)this.Page;

                    Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + BlockMasterEventID, false);
                }
                else if (currentPageFileName == "EVTManageOnetimeSchedule.aspx")
                {
                    Response.Redirect("EVTManageEventsEdit.aspx?MasterEventID=" + BlockMasterEventID, false);
                }
                else if (currentPageFileName == "EVTManageEventSchedule.aspx")
                {
                    var objEventSchedule = (EVTManageEventSchedule)this.Page;
                }
                else
                {
                    var award = (EVTManageEventsEdit)this.Page;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnClose_Click", "ucEventBlock", ex.Message);
            }
        }

        //protected void ddlBucketToCharge_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlBucketToCharge.SelectedIndex > 1)
        //    {
        //        int bucketViewId = Convert.ToInt32(ddlBucketToCharge.SelectedValue);
        //        List<BucketViewBucketInfo> lstBucketInfo = bucketViewInfo.FirstOrDefault(x => x.Id.Equals(bucketViewId))?.BucketInfo.ToList();

        //        ddlSubBucketToCharge.Items.Clear();
        //        ddlSubBucketToCharge.Enabled = lstBucketInfo.Count > 1 ? true : false;
        //        ddlSubBucketToCharge.DataSource = lstBucketInfo.OrderBy(od => od.ConsumptionOrder);
        //        ddlSubBucketToCharge.DataTextField = "Name";
        //        ddlSubBucketToCharge.DataValueField = "Id";
        //        ddlSubBucketToCharge.DataBind();
        //        PnlSubBucketToCharge.Update();
        //    }
        //}

        #endregion
    }
}