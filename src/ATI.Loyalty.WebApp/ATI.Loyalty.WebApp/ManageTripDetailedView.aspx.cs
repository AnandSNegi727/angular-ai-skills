using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using EBBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EBBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.WebApp.Common;
using TripsModelsRef = Ati.Buckets.Models.BO.TripConfiguration;
using BUSINESS.Utility;
using BUSINESS.Enums;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Authentication;
using System.Data;
using System.Text;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using BUSINESS.ExtendedBucketModels;
using System.Reflection;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageTripDetailedView : BasePage
    {


        //TO DO- will remove commented code which is not required for Detailed View --- Updated page level events

        private const char TripPrdAttributeType = 'D';
        private const char TripDataPntType = 'D';

        #region " Variable, Properties and View State "

        const char default_tripDataPointType = 'D';

        #endregion

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAndResetPageControls();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            BindAndResetPageControls();
        }

        protected void ddlDateRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtDateRngInput.Text = string.Empty;
            txtDateRngInput.Visible = false;
            //to do - Will change hard coded value
            if (ddlDateRange.SelectedValue.Equals("3"))
            {
                txtDateRngInput.Visible = true;
                txtDateRngInput.Attributes.Add("placeholder", "Range 1-550");
                hdnMaxValue.Value = "550";
            }
            else if (ddlDateRange.SelectedValue.Equals("4"))
            {
                txtDateRngInput.Visible = true;
                txtDateRngInput.Attributes.Add("placeholder", "Range 1-18");
                hdnMaxValue.Value = "18";
            }
            else if (ddlDateRange.SelectedValue.Equals("2"))
            {
                txtDateRngInput.Visible = true;
                txtDateRngInput.Attributes.Add("placeholder", "Range 1 - 999");
                hdnMaxValue.Value = "999";
            }
        }
        #endregion

        #region " Page level functions "

        private void BindAndResetPageControls()
        {
            ResetAllControls();
            BindPropertyGroup();
            BindPeriodAttributes();
            BindRatingTypes();
            BindTripDataPoints();
        }

        private void ResetAllControls()
        {
            ddlPropertyGroup.Items.Clear();
            ddlRatingType.Items.Clear();
            ddlDateRange.Items.Clear();
            lstDtaPntNotIncluded.Items.Clear();
            lstDtPntIncluded.Items.Clear();
            txtDtaPntNotIncluded.Text = String.Empty;
            txtDtaPntIncluded.Text = String.Empty;
            txtDateRngInput.Text = string.Empty;
            txtDateRngInput.Visible = false;
        }

        private void BindPropertyGroup()
        {
            try
            {
                List<TripsModelsRef.PropertyGroups> propertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true)?.Where(x => x.Active).ToList();

                ddlPropertyGroup.Items.Clear();
                if (propertyGroups != null && propertyGroups.Count != 0)
                {
                    ddlPropertyGroup.DataSource = propertyGroups.OrderBy(p => p.Name);
                    ddlPropertyGroup.DataTextField = "Name";
                    ddlPropertyGroup.DataValueField = "ID";
                    ddlPropertyGroup.DataBind();

                    foreach (ListItem bucket in ddlPropertyGroup.Items)
                    {
                        bucket.Selected = true;
                    }

                    //foreach (ListItem item in ddlPropertyGroup.Items)
                    //{
                    //    if (item.Value != "-1")
                    //    {
                    //        item.Attributes.Add("title", item.Text);
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindRatingTypes()
        {
            try
            {
                List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();

                ddlRatingType.Items.Clear();
                if (ratingTypes != null && ratingTypes.Count != 0)
                {
                    ddlRatingType.DataSource = ratingTypes.OrderBy(p => p.RatingTypeName);
                    ddlRatingType.DataTextField = "RatingTypeName";
                    ddlRatingType.DataValueField = "RatingTypeID";
                    ddlRatingType.DataBind();

                    foreach (ListItem bucket in ddlRatingType.Items)
                    {
                        bucket.Selected = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindPeriodAttributes()
        {
            try
            {
                List<TripPeriodAttributes> periodAttributes = ApiHelper.RestApiAccess.GetAllPeriodAttributes(TripPrdAttributeType);

                ddlDateRange.Items.Clear();
                if (periodAttributes != null && periodAttributes.Count != 0)
                {
                    ddlDateRange.DataSource = periodAttributes.OrderBy(p => p.TripPeriodAttributeDisplayName);
                    ddlDateRange.DataTextField = "TripPeriodAttributeDisplayName";
                    ddlDateRange.DataValueField = "TripPeriodAttributeID";
                    ddlDateRange.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindTripDataPoints()
        {
            try
            {
                List<TripDataPoints> periodAttributes = ApiHelper.RestApiAccess.GetAllTripDataPoints(TripDataPntType).Where(x => x.TripDataPointType == default_tripDataPointType).ToList();

                pnlTrpDtaPnt.Enabled = (periodAttributes.Count > 0);
                lstDtaPntNotIncluded.Items.Clear();
                if (periodAttributes != null && periodAttributes.Count != 0)
                {
                    lstDtaPntNotIncluded.DataSource = periodAttributes.OrderBy(p => p.TripDataPointDisplayName);
                    lstDtaPntNotIncluded.DataTextField = "TripDataPointDisplayName";
                    lstDtaPntNotIncluded.DataValueField = "TripDataPointID";
                    lstDtaPntNotIncluded.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<BucketIds> GetSelectedBuckets()
        {
            List<BucketIds> selectedBuckets = new List<BucketIds>();
            var bucketsSeleted = ddlPropertyGroup.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (bucketsSeleted > 0)
            {
                foreach (ListItem item in ddlPropertyGroup.Items)
                {
                    if (item.Selected)
                    {
                        BucketIds bucket = new BucketIds { BucketId = Convert.ToInt32(item.Value) };
                        selectedBuckets.Add(bucket);
                    }
                }
            }
            return selectedBuckets;
        }

        private void MoveUp()
        {
            if (lstDtPntIncluded.Items.Count == 1)
            {
                return;
            }

            if (lstDtPntIncluded.SelectedIndex != -1)
            {
                lblErrorMsg.Text = string.Empty;
                int selectedItemIndex = lstDtPntIncluded.SelectedIndex;
                List<ListItem> selectedItems = new List<ListItem>();
                int repositionIndex = 0;

                foreach (ListItem item in lstDtPntIncluded.Items)
                {
                    if (item.Selected)
                    {
                        selectedItems.Add(item);
                    }
                }

                repositionIndex = selectedItemIndex - 1;
                foreach (ListItem item in selectedItems)
                {
                    lstDtPntIncluded.Items.Remove(item);
                    if (selectedItemIndex != 0)
                        lstDtPntIncluded.Items.Insert(repositionIndex, item);
                    repositionIndex++;
                }

                if (selectedItemIndex == 0)
                {
                    repositionIndex = lstDtPntIncluded.Items.Count;
                    foreach (ListItem item in selectedItems)
                    {
                        lstDtPntIncluded.Items.Insert(repositionIndex, item);
                        repositionIndex++;
                    }
                }
            }
        }

        private void MoveDown()
        {
            if (lstDtPntIncluded.Items.Count == 1)
            {
                return;
            }

            if (lstDtPntIncluded.SelectedIndex != -1)
            {
                lblErrorMsg.Text = string.Empty;
                int selectedItemIndex = lstDtPntIncluded.SelectedIndex;
                List<ListItem> selectedItems = new List<ListItem>();
                int repositionIndex = 0;
                bool isContainLastElement = false;
                foreach (ListItem item in lstDtPntIncluded.Items)
                {
                    if (item.Selected)
                    {
                        if (lstDtPntIncluded.Items.IndexOf(item) == lstDtPntIncluded.Items.Count - 1)
                        {
                            isContainLastElement = true;
                        }

                        selectedItems.Add(item);
                    }
                }

                repositionIndex = selectedItemIndex + 1;
                foreach (ListItem item in selectedItems)
                {
                    lstDtPntIncluded.Items.Remove(item);
                }

                repositionIndex = isContainLastElement ? 0 : repositionIndex;
                foreach (ListItem item in selectedItems)
                {
                    lstDtPntIncluded.Items.Insert(repositionIndex, item);
                    repositionIndex++;
                }
            }
        }

        private void MoveDataPointItems(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = lstDtaPntNotIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstDtaPntNotIncluded.Items[i].Selected)
                        {
                            lstDtPntIncluded.Items.Add(lstDtaPntNotIncluded.Items[i]);
                            lstDtPntIncluded.ClearSelection();
                            lstDtaPntNotIncluded.Items.Remove(lstDtaPntNotIncluded.Items[i]);
                        }
                    }
                }
                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstDtPntIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstDtPntIncluded.Items[i].Selected)
                        {
                            lstDtaPntNotIncluded.Items.Add(lstDtPntIncluded.Items[i]);
                            lstDtaPntNotIncluded.ClearSelection();
                            lstDtPntIncluded.Items.Remove(lstDtPntIncluded.Items[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveAllDataPointItems(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = lstDtaPntNotIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        lstDtPntIncluded.Items.Add(lstDtaPntNotIncluded.Items[i]);
                        lstDtPntIncluded.ClearSelection();
                        lstDtaPntNotIncluded.Items.Remove(lstDtaPntNotIncluded.Items[i]);
                    }
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstDtPntIncluded.Items.Count - 1; i >= 0; i--)
                    {
                        lstDtaPntNotIncluded.Items.Add(lstDtPntIncluded.Items[i]);
                        lstDtaPntNotIncluded.ClearSelection();
                        lstDtPntIncluded.Items.Remove(lstDtPntIncluded.Items[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion

        #region " List Box Events "

        #region Event List Box
        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            MoveDataPointItems(true);
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            MoveAllDataPointItems(true);
        }

        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            MoveDataPointItems(false);
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            MoveAllDataPointItems(false);
        }

        protected void btnUp_Click(object sender, EventArgs e)
        {
            try
            {
                MoveUp();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnDown_Click(object sender, EventArgs e)
        {
            try
            {
                MoveDown();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #endregion

        #endregion

        #region " CRUD Operation Events "

        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string errorMsg = string.Empty;
        //        if (!ValidateTripStartSetup(out errorMsg))
        //        {
        //            lblErrorMsg.Text = errorMsg;
        //            lblErrorMsg.ForeColor = System.Drawing.Color.Red;
        //            return;
        //        }
        //        else
        //        {
        //            long selectedTripID = Convert.ToInt64(lstTrips.SelectedValue);
        //            InsertUpdateTripStartData(GetTripStartModelData(), selectedTripID, IsTripStartCreate);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
        //    }

        //}

        //private TripsModelsRef.TripStart GetTripStartModelData()
        //{
        //    HA.HALo.WebApp.Entity.SessionInfo sessionInfo = null;
        //    if (Session[USER_SESSION_DATA] != null)
        //    {
        //        sessionInfo = (HA.HALo.WebApp.Entity.SessionInfo)Session[USER_SESSION_DATA];
        //    }

        //    TripsModelsRef.TripStart tripStart = new TripsModelsRef.TripStart();


        //    if (Session[USER_SESSION_DATA] != null)
        //    {
        //        sessionInfo = (HA.HALo.WebApp.Entity.SessionInfo)Session[USER_SESSION_DATA];
        //        tripStart.CreatedBy = sessionInfo.LoginName;
        //        tripStart.CreatedDate = DateTime.Now.ToString();
        //    }

        //    //Get selected event list
        //    var tripEventsList = new List<TripsModelsRef.TripEvents>();
        //    foreach (ListItem item in lstEventsIncluded.Items)
        //    {
        //        if (long.TryParse(item.Value, out long tripEventId))
        //        {
        //            if (tripEventId.ToString().Equals(checkIn_Value, StringComparison.InvariantCultureIgnoreCase))
        //            {
        //                tripStart.CloseAtCheckout = chkCloseTrip.Checked;
        //            }
        //            tripEventsList.Add(new TripsModelsRef.TripEvents() { TripEventID = tripEventId });
        //        }
        //    }

        //    //Get selected bucket list
        //    var tripBucketList = new List<TripsModelsRef.BucketEvents>();
        //    foreach (ListItem item in lstBucketsIncluded.Items)
        //    {
        //        if (int.TryParse(item.Value, out int tripBucketId))
        //        {
        //            tripBucketList.Add(new TripsModelsRef.BucketEvents() { BucketViewID = tripBucketId });
        //        }
        //    }

        //    tripStart.TripsEvents = tripEventsList;
        //    tripStart.BucketEvents = tripBucketList;

        //    return tripStart;
        //}
        #endregion

        #region " API Functions "

        private TripsModelsRef.TripStart GetTripStartDetailsFromAPIById(long selectedTripID)
        {
            TripsModelsRef.TripStart tripStart = new TripsModelsRef.TripStart();
            if (selectedTripID > 0)
            {
                tripStart = ApiHelper.RestApiAccess.GetTripStartById(selectedTripID);
            }
            return tripStart;
        }


        //private long InsertUpdateTripStartData(TripsModelsRef.TripStart tripStart, long selectedTripID, bool isCreateOnly)
        //{
        //    long result = -1;
        //    tripStart.TripId = selectedTripID;
        //    if (isCreateOnly)
        //    {
        //        result = ApiHelper.RestApiAccess.CreateTripStart(tripStart);
        //    }
        //    else if (!isCreateOnly)
        //    {
        //        result = ApiHelper.RestApiAccess.UpdateTripStart(selectedTripID, tripStart);
        //    }

        //    if (result == -1)
        //    {
        //        lblErrorMsg.ForeColor = System.Drawing.Color.Red;
        //        lblErrorMsg.Text = Localize("Error_InSaving");
        //    }
        //    else
        //    {
        //        lstTrips.SelectedItem.Value = result.ToString();
        //        lstTrips_SelectedIndexChanged(null, null);
        //        lblErrorMsg.Text = Localize("TripStart_Save_Msg");
        //        lblErrorMsg.ForeColor = System.Drawing.Color.Green;
        //    }
        //    return result;
        //}

        #endregion

    }
}