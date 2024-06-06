using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Enums;
using ATI.Loyalty.WebApp.Utitlity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageBucketAwardBlackouts : BasePage
    {
        SessionInfo objSessionInfo = new SessionInfo();
        GroupPermissionInfo _objGroupPermission;
        BucketAwardBlackoutDAL dal = new BucketAwardBlackoutDAL();
        BucketAwardBlackoutDetails objBucketAwardDetail = new BucketAwardBlackoutDetails();

        long BlackoutDateID = 0;
        string bucketName = string.Empty;
        const string BLACKOUT_DATEID = "BlackOutDateId";
        const string STARTDATE = "StartDate";
        const string ENDDATE = "EndDate";
        const string BLACKOUT_NAME = "BlackOutName";
        const string ACTIVE = "Active";
        const string SCHEDULETYPE = "ScheduleType";
        const string NOCHANGES_TO_SAVEMESSAGE = "NoChangesToSaveMessage";
        const string ACTIVE_STATUS = "1";

        private long BucketID
        {
            get { return (long)ViewState["bucketID"]; }
            set { ViewState["bucketID"] = value; }
        }

        private string Status
        {
            get { return (string)ViewState["status"]; }
            set { ViewState["status"] = value; }
        }

        private List<BucketAwardBlackoutTransactions> BucketAwardBlackoutTransactionsStore
        {
            get => ViewState["BucketAwardBlackoutTransactionsStore"] != null ? (List<BucketAwardBlackoutTransactions>)ViewState["BucketAwardBlackoutTransactionsStore"] 
                                                                             : new List<BucketAwardBlackoutTransactions>();
            set => ViewState["BucketAwardBlackoutTransactionsStore"] = value;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("VIEWBUCKETAWARDEXCLUDEDTIMEPERIOD", "VIEW BUCKET AWARD BLACKOUTS", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
            {

                if (!_objGroupPermission.MANAGEBUCKETAWARDEXCLUDEDTIMEPERIOD)
                {
                    Response.Redirect("Login.aspx", false);

                    btnSave.Enabled = false;
                    btnSave.CssClass = "InactiveCommandButton";
                    lnkAddNewBlackout.Enabled = false;
                }
                lblErrorMessage.Text = string.Empty;
                lblErrorMessage.ForeColor = Color.Red;
                if (!Page.IsPostBack)
                {
                    DisplayScheduleType();
                    GetBucketsByFilter();
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void linkButtonFilters_Click(object sender, EventArgs e)
        {            
            ResetAllFilters();
        }

        protected void lstBucketAwards_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                long bucketAwardTypeID = 0;
                foreach (GridViewRow row in lstBucketAwards.Rows)
                {
                    if (row.RowIndex == lstBucketAwards.SelectedIndex)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                        row.ToolTip = string.Empty;
                        long.TryParse((row.Cells[0].FindControl("lblBucketAwardsId") as Label).Text,out bucketAwardTypeID);
                    }
                    else
                    {
                        row.BackColor = ColorTranslator.FromHtml("#ffffff");
                    }
                }
                if (bucketAwardTypeID > 0)
                {
                    hdnBucketAwardTypeID.Value = bucketAwardTypeID.ToString();
                    LoadBlackOutDates(bucketAwardTypeID);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstBucketAwards_SelectedIndexChanged", "ManageMasterOfferBlackouts", ex.Message);
            }
        }

        protected void lnkAddNewBlackout_Click(object sender, EventArgs e)
        {
            ResetAll();
            rblistBlackouts.ClearSelection();

            txtBlackOutName.Focus();
        }

        protected void linkbtnSearch_Click(object sender, EventArgs e)
        {
            if (txtBucketFilter.Text != string.Empty || txtStartDateFilter.Text != string.Empty || txtEndDateFilter.Text != string.Empty)
                ViewState["BucketAwardBlackoutTransactionsStore"] = null;

            GetBucketsByFilter();
        }

        protected void rblistBlackouts_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BlackoutDateID = Convert.ToInt64(rblistBlackouts.SelectedValue);
                if (BlackoutDateID > 0)
                {
                    ResetAll(false);
                    DataSet dsBlackOutOfferDetails = new DataSet();
                    hdnBlackoutID.Value = Convert.ToString(BlackoutDateID);
                    dsBlackOutOfferDetails = dal.GetBucketAwardBlackoutDatesByID(BlackoutDateID);

                    if (dsBlackOutOfferDetails != null && dsBlackOutOfferDetails.Tables.Count > 0)
                    {
                        ddlScheduleType.SelectedValue = dsBlackOutOfferDetails.Tables[0].Rows[0]["ScheduleType"].ToString();
                        txtBlackOutName.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["BlackoutName"].ToString();
                        ddlStatus.SelectedValue = Convert.ToString(dsBlackOutOfferDetails.Tables[0].Rows[0]["Active"]).ToUpper() == "TRUE" ? "1" : "0";
                        if (dsBlackOutOfferDetails.Tables[0].Rows[0]["ScheduleType"].ToString() == "1")
                        {
                            pnlDateTime.Visible = true;
                            pnlDays.Visible = false;
                            txtStartDate.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["StartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["StartDate"]).ToString("MM/dd/yyyy");
                            txtStarttime.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["StartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["StartDate"]).ToShortTimeString();
                            txtEndDate.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["EndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["EndDate"]).ToString("MM/dd/yyyy");
                            txtEndTime.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["EndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["EndDate"]).ToShortTimeString();
                        }
                        else
                        {
                            pnlDateTime.Visible = false;
                            pnlDays.Visible = true;

                            chk1.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayEnabled"]);
                            txtStartTime1.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayStart"].ToString()).ToShortTimeString();
                            txtEndTime1.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayEnd"].ToString()).ToShortTimeString();

                            chk2.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayEnabled"]);
                            txtStartTime2.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayStart"].ToString()).ToShortTimeString();
                            txtEndTime2.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayEnd"].ToString()).ToShortTimeString();

                            chk3.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayEnabled"]);
                            txtStartTime3.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayStart"].ToString()).ToShortTimeString();
                            txtEndTime3.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayEnd"].ToString()).ToShortTimeString();

                            chk4.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayEnabled"]);
                            txtStartTime4.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayStart"].ToString()).ToShortTimeString();
                            txtEndTime4.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayEnd"].ToString()).ToShortTimeString();

                            chk5.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayEnabled"]);
                            txtStartTime5.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayStart"].ToString()).ToShortTimeString();
                            txtEndTime5.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayEnd"].ToString()).ToShortTimeString();

                            chk6.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayEnabled"]);
                            txtStartTime6.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayStart"].ToString()).ToShortTimeString();
                            txtEndTime6.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayEnd"].ToString()).ToShortTimeString();

                            chk7.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayEnabled"]);
                            txtStartTime7.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayStart"].ToString()).ToShortTimeString();
                            txtEndTime7.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayEnd"].ToString()).ToShortTimeString();

                            chkMondayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayAllDay"]);
                            chkTuesdayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayAllDay"]);
                            chkWednesdayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayAllDay"]);
                            chkThursdayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayAllDay"]);
                            chkFridayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayAllDay"]);
                            chkSaturdayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayAllDay"]);
                            chkSundayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayAllDay"]);
                        }
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "OfferBlackOut", "disableTexboxes();", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("rblistSegment_SelectedIndexChanged", "ManageMasterOfferBlackouts", ex.Message);

            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //Response.Redirect("ManageMasterOffers.aspx?cid=" + CampaignId + "&sid=" + SegmentId, true);

        }

        protected void ddlScheduleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayScheduleType();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (!_objGroupPermission.MANAGEBUCKETAWARDEXCLUDEDTIMEPERIOD)
            {
                //this.InvokeMessagePopup(ucMessage1, false, true, string.Empty, Globalize(GlobalResourceKeys.OK_KEY), Localize("PermissionNotFound"), Localize("Error"), Enums.ModalType.Error);
                lblErrorMessage.Text = Localize("PermissionNotFound");
                return;
            }
            BucketAwardBlackoutDetails objBucketAwardDetails = new BucketAwardBlackoutDetails();
            string message = string.Empty;
            try
            {
                if (Validation(objBucketAwardDetails))
                {
                    switch (ddlScheduleType.SelectedItem.Text)
                    {
                        case "Fixed":
                            
                            if ((hdnBlackoutID.Value != "") && (hdnBlackoutID.Value != "0"))
                            {                                                                
                                objBucketAwardDetails.BlackoutDateID = Convert.ToInt64(hdnBlackoutID.Value);
                                objBucketAwardDetails.UpdatedBy = objSessionInfo.LoginName;
                                long result = dal.UpdateBucketAwardBlackOutDate(objBucketAwardDetails);
                                if (result > 0)
                                {

                                    objBucketAwardDetail.BucketAwardTypeID = Convert.ToInt64(hdnBucketAwardTypeID.Value);
                                    LoadBlackOutDates(objBucketAwardDetail.BucketAwardTypeID);
                                    message = Localize("ChangesSavedSuccessfully");
                                }
                            }
                            else
                            {
                                objBucketAwardDetails.CreatedBy = objSessionInfo.LoginName;
                                long result = dal.InsertBucketAwardBlackOutDate(objBucketAwardDetails);
                                if (result > 0)
                                {
                                    objBucketAwardDetail.BucketAwardTypeID = Convert.ToInt64(hdnBucketAwardTypeID.Value);
                                    LoadBlackOutDates(objBucketAwardDetail.BucketAwardTypeID);
                                    message = Localize("ChangesSavedSuccessfully");
                                }

                            }
                            break;
                        case "Repeating":
                            if (hdnBucketAwardTypeID.Value.Trim() == "")
                                hdnBucketAwardTypeID.Value = "0";
                            objBucketAwardDetails.BucketAwardTypeID = Convert.ToInt64(hdnBucketAwardTypeID.Value);
                            objBucketAwardDetails.BlackoutName = txtBlackOutName.Text;
                            objBucketAwardDetails.Active = ddlStatus.SelectedValue;

                            if ((hdnBlackoutID.Value != "") && (hdnBlackoutID.Value != "0"))
                            {
                                objBucketAwardDetails.BlackoutDateID = Convert.ToInt64(hdnBlackoutID.Value);
                                objBucketAwardDetails.UpdatedBy = objSessionInfo.LoginName;
                                objBucketAwardDetails.ScheduleType = Convert.ToInt64(ddlScheduleType.SelectedValue);
                                if (txtStartTime1.Text != "")
                                    objBucketAwardDetails.MondayStart = Convert.ToDateTime(txtStartTime1.Text);
                                if (txtEndTime1.Text != "")
                                    objBucketAwardDetails.MondayEnd = Convert.ToDateTime(txtEndTime1.Text);
                                if (txtStartTime2.Text != "")
                                    objBucketAwardDetails.TuesdayStart = Convert.ToDateTime(txtStartTime2.Text);
                                if (txtEndTime2.Text != "")
                                    objBucketAwardDetails.TuesdayEnd = Convert.ToDateTime(txtEndTime2.Text);
                                if (txtStartTime3.Text != "")
                                    objBucketAwardDetails.WednesdayStart = Convert.ToDateTime(txtStartTime3.Text);
                                if (txtEndTime3.Text != "")
                                    objBucketAwardDetails.WednesdayEnd = Convert.ToDateTime(txtEndTime3.Text);
                                if (txtStartTime4.Text != "")
                                    objBucketAwardDetails.ThursdayStart = Convert.ToDateTime(txtStartTime4.Text);
                                if (txtEndTime4.Text != "")
                                    objBucketAwardDetails.ThursdayEnd = Convert.ToDateTime(txtEndTime4.Text);
                                if (txtStartTime5.Text != "")
                                    objBucketAwardDetails.FridayStart = Convert.ToDateTime(txtStartTime5.Text);
                                if (txtEndTime5.Text != "")
                                    objBucketAwardDetails.FridayEnd = Convert.ToDateTime(txtEndTime5.Text);
                                if (txtStartTime6.Text != "")
                                    objBucketAwardDetails.SaturdayStart = Convert.ToDateTime(txtStartTime6.Text);
                                if (txtEndTime6.Text != "")
                                    objBucketAwardDetails.SaturdayEnd = Convert.ToDateTime(txtEndTime6.Text);
                                if (txtStartTime7.Text != "")
                                    objBucketAwardDetails.SundayStart = Convert.ToDateTime(txtStartTime7.Text);
                                if (txtEndTime7.Text != "")
                                    objBucketAwardDetails.SundayEnd = Convert.ToDateTime(txtEndTime7.Text);

                                objBucketAwardDetails.MondayEnabled = chk1.Checked;
                                objBucketAwardDetails.TuesdayEnabled = chk2.Checked;
                                objBucketAwardDetails.WednesdayEnabled = chk3.Checked;
                                objBucketAwardDetails.ThursdayEnabled = chk4.Checked;
                                objBucketAwardDetails.FridayEnabled = chk5.Checked;
                                objBucketAwardDetails.SaturdayEnabled = chk6.Checked;
                                objBucketAwardDetails.SundayEnabled = chk7.Checked;
                                objBucketAwardDetails.MondayAllday = chkMondayAllDay.Checked;
                                objBucketAwardDetails.TuesdayAllDay = chkTuesdayAllDay.Checked;
                                objBucketAwardDetails.WednesdayAllDay = chkWednesdayAllDay.Checked;
                                objBucketAwardDetails.ThursdayAllDay = chkThursdayAllDay.Checked;
                                objBucketAwardDetails.FridayAllDay = chkFridayAllDay.Checked;
                                objBucketAwardDetails.SaturdayAllDay = chkSaturdayAllDay.Checked;
                                objBucketAwardDetails.SundayAllDay = chkSundayAllDay.Checked;
                                long result = dal.UpdateBucketAwardBlackOutDate(objBucketAwardDetails);
                                if (result > 0)
                                {
                                    objBucketAwardDetail.BucketAwardTypeID = Convert.ToInt64(hdnBucketAwardTypeID.Value);
                                    LoadBlackOutDates(objBucketAwardDetail.BucketAwardTypeID);
                                    message = Localize("ChangesSavedSuccessfully");
                                }
                            }
                            else
                            {
                                objBucketAwardDetails.CreatedBy = objSessionInfo.LoginName;
                                objBucketAwardDetails.ScheduleType = Convert.ToInt64(ddlScheduleType.SelectedValue);
                                if (txtStartTime1.Text != "")
                                    objBucketAwardDetails.MondayStart = Convert.ToDateTime(txtStartTime1.Text);
                                if (txtEndTime1.Text != "")
                                    objBucketAwardDetails.MondayEnd = Convert.ToDateTime(txtEndTime1.Text);
                                if (txtStartTime2.Text != "")
                                    objBucketAwardDetails.TuesdayStart = Convert.ToDateTime(txtStartTime2.Text);
                                if (txtEndTime2.Text != "")
                                    objBucketAwardDetails.TuesdayEnd = Convert.ToDateTime(txtEndTime2.Text);
                                if (txtStartTime3.Text != "")
                                    objBucketAwardDetails.WednesdayStart = Convert.ToDateTime(txtStartTime3.Text);
                                if (txtEndTime3.Text != "")
                                    objBucketAwardDetails.WednesdayEnd = Convert.ToDateTime(txtEndTime3.Text);
                                if (txtStartTime4.Text != "")
                                    objBucketAwardDetails.ThursdayStart = Convert.ToDateTime(txtStartTime4.Text);
                                if (txtEndTime4.Text != "")
                                    objBucketAwardDetails.ThursdayEnd = Convert.ToDateTime(txtEndTime4.Text);
                                if (txtStartTime5.Text != "")
                                    objBucketAwardDetails.FridayStart = Convert.ToDateTime(txtStartTime5.Text);
                                if (txtEndTime5.Text != "")
                                    objBucketAwardDetails.FridayEnd = Convert.ToDateTime(txtEndTime5.Text);
                                if (txtStartTime6.Text != "")
                                    objBucketAwardDetails.SaturdayStart = Convert.ToDateTime(txtStartTime6.Text);
                                if (txtEndTime6.Text != "")
                                    objBucketAwardDetails.SaturdayEnd = Convert.ToDateTime(txtEndTime6.Text);
                                objBucketAwardDetails.MondayEnabled = chk1.Checked;
                                objBucketAwardDetails.TuesdayEnabled = chk2.Checked;
                                objBucketAwardDetails.WednesdayEnabled = chk3.Checked;
                                objBucketAwardDetails.ThursdayEnabled = chk4.Checked;
                                objBucketAwardDetails.FridayEnabled = chk5.Checked;
                                objBucketAwardDetails.SaturdayEnabled = chk6.Checked;
                                objBucketAwardDetails.SundayEnabled = chk7.Checked;
                                objBucketAwardDetails.MondayAllday = chkMondayAllDay.Checked;
                                objBucketAwardDetails.TuesdayAllDay = chkTuesdayAllDay.Checked;
                                objBucketAwardDetails.WednesdayAllDay = chkWednesdayAllDay.Checked;
                                objBucketAwardDetails.ThursdayAllDay = chkThursdayAllDay.Checked;
                                objBucketAwardDetails.FridayAllDay = chkFridayAllDay.Checked;
                                objBucketAwardDetails.SaturdayAllDay = chkSaturdayAllDay.Checked;
                                objBucketAwardDetails.SundayAllDay = chkSundayAllDay.Checked;
                                long result = dal.InsertBucketAwardBlackOutDate(objBucketAwardDetails);
                                if (result > 0)
                                {
                                    objBucketAwardDetail.BucketAwardTypeID = Convert.ToInt64(hdnBucketAwardTypeID.Value);
                                    LoadBlackOutDates(objBucketAwardDetail.BucketAwardTypeID);
                                    message = Localize("ChangesSavedSuccessfully");
                                }

                            }
                            break;
                    }
                    ResetAll();
                    lblErrorMessage.Text = message;
                    lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                    //this.InvokeMessagePopup(ucMessage1, false, true, string.Empty, Globalize(GlobalResourceKeys.OK_KEY), message, Globalize("Success"), Enums.ModalType.Success);
                }                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageBucketAwardBlackout", ex.Message);
                message = Localize("ChangesHaventSaved");
                lblErrorMessage.Text = message;
                //this.InvokeMessagePopup(ucMessage1, false, true, string.Empty, Globalize(GlobalResourceKeys.OK_KEY), message, Localize("Error"), Enums.ModalType.Error);
            }
            
        }

        protected void wddStatus_SelectionChanged(object sender, Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs e)
        {
            GetBucketsByFilter();
        }

        #region
        protected void lstBucketAwards_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            lstBucketAwards.SelectedIndex = -1;
            if (lstBucketAwards.PageIndex + 1 == lstBucketAwards.PageCount)
            {
                skip = lstBucketAwards.PageSize * lstBucketAwards.PageCount * ((lstBucketAwards.PageIndex + 1) / lstBucketAwards.PageCount);
            }
            GetBucketsByFilter(skip);
        }

        protected void lstBucketAwards_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            lstBucketAwards.PageIndex = e.NewPageIndex;
        }
        #endregion


        private void GetBucketsByFilter(int skip = 0)
        {
            try
            {  
                    DataSet dsBucketAwardsBlackout = null;
                    List<BucketAwardBlackoutTransactions> lstBucketAwardBlackoutTransactions = new List<BucketAwardBlackoutTransactions>();
                    lstBucketAwardBlackoutTransactions = BucketAwardBlackoutTransactionsStore;

                    if (skip != 0 || !BucketAwardBlackoutTransactionsStore.Any())
                    {
                        dsBucketAwardsBlackout = dal.GetBucketsByFilter(txtBucketFilter.Text, txtStartDateFilter.Text, txtEndDateFilter.Text, skip, 1000);
                        if (dsBucketAwardsBlackout != null && dsBucketAwardsBlackout.Tables[0].Rows.Count > 0)
                        {
                            var newBatch = dsBucketAwardsBlackout.Tables[0].AsEnumerable().Select(newRow => new BucketAwardBlackoutTransactions
                            {
                                ID = newRow.Field<long>("ID"),
                                Name = newRow.Field<string>("Name")
                            });

                            if (newBatch != null && newBatch.Any())
                            {
                                lstBucketAwardBlackoutTransactions.AddRange(newBatch);
                                BucketAwardBlackoutTransactionsStore = lstBucketAwardBlackoutTransactions;
                            }
                        }
                    }                
                    lstBucketAwards.DataSource = null;
                    lstBucketAwards.DataSource = lstBucketAwardBlackoutTransactions;
                    lstBucketAwards.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketsByFilter", "ManageBucketAwardBlackout", ex.Message);
            }
        }

        private void DisplayScheduleType()
        {
            try
            {
                switch (ddlScheduleType.SelectedItem.Text)
                {
                    case "Fixed":
                        pnlDateTime.Visible = true;
                        pnlDays.Visible = false;
                        break;
                    case "Repeating":
                        pnlDateTime.Visible = false;
                        pnlDays.Visible = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DisplayScheduleType", "ManageBucketAwardBlackout", ex.Message);
            }
        }

        public void ResetAllFilters()
        {
            txtBucketFilter.Text = string.Empty;
            hdnBlackoutID.Value = string.Empty;
            hdnBucketAwardTypeID.Value = string.Empty;

            txtBlackOutName.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtStarttime.Text = string.Empty;
            txtEndTime.Text = string.Empty;

            txtStartDateFilter.Text = string.Empty;
            txtEndDateFilter.Text = string.Empty;

            lblErrorMessage.Text = string.Empty;

            ViewState["BucketAwardBlackoutTransactionsStore"] = null;

            lstBucketAwards.SelectedIndex = -1;
            lstBucketAwards.DataSource = null;

            rblistBlackouts.SelectedIndex = -1;
            rblistBlackouts.ClearSelection();
            rblistBlackouts.Items.Clear();

            GetBucketsByFilter();
        }

        private void LoadBlackOutDates(long bucketAwardTypeID)
        {
            try
            {
                DataSet dsBlackOutOffers = dal.GetBucketAwardBlackoutDates(bucketAwardTypeID);
                rblistBlackouts.DataSource = dsBlackOutOffers;
                rblistBlackouts.DataValueField = "BlackOutDateID";
                rblistBlackouts.DataTextField = "BlackoutName";
                rblistBlackouts.DataBind();
                ResetAll();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadSegmentSearchData", "ManageSegment", ex.Message);
            }
        }


        public void ResetAll(bool forSchedule = true)
        {
            txtBlackOutName.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtStarttime.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtEndTime.Text = string.Empty;           
            if (forSchedule)
            {
                hdnBlackoutID.Value = string.Empty;
                rblistBlackouts.ClearSelection();
            }
            ddlStatus.SelectedIndex = -1;

            chk1.Checked = false;
            txtStartTime1.Text = string.Empty;
            txtEndTime1.Text = string.Empty;
            chk2.Checked = false;
            txtStartTime2.Text = string.Empty;
            txtEndTime2.Text = string.Empty;
            chk3.Checked = false;
            txtStartTime3.Text = string.Empty;
            txtEndTime3.Text = string.Empty;
            chk4.Checked = false;
            txtStartTime4.Text = string.Empty;
            txtEndTime4.Text = string.Empty;
            chk5.Checked = false;
            txtStartTime5.Text = string.Empty;
            txtEndTime5.Text = string.Empty;
            chk6.Checked = false;
            txtStartTime6.Text = string.Empty;
            txtEndTime6.Text = string.Empty;
            chk7.Checked = false;
            txtStartTime7.Text = string.Empty;
            txtEndTime7.Text = string.Empty;
            chkMondayAllDay.Checked = false;
            chkTuesdayAllDay.Checked = false;
            chkWednesdayAllDay.Checked = false;
            chkThursdayAllDay.Checked = false;
            chkFridayAllDay.Checked = false;
            chkSaturdayAllDay.Checked = false;
            chkSundayAllDay.Checked = false;
            lblErrorMessage.Text = string.Empty;           
        }

        private bool Validation(BucketAwardBlackoutDetails bucketAwardBlackoutDetails)
        {

            if (FormValidator.IsRequired(txtBlackOutName, lblErrorMessage, "Excluded Time Period Name")) return false;
            if (lstBucketAwards.SelectedRow == null)
            {
                lblErrorMessage.Text = Localize("ValidateAwardSelection");
                return false;
            }          
            switch (ddlScheduleType.SelectedItem.Text)
            {
                case "Fixed":                    
                    if (FormValidator.IsRequired(txtStartDate, lblErrorMessage, "Start Date")) return false;
                    if (FormValidator.IsRequired(txtStarttime, lblErrorMessage, "Start Time")) return false;
                    if (FormValidator.IsRequired(txtEndDate, lblErrorMessage, "End Date")) return false;
                    if (FormValidator.IsRequired(txtEndTime, lblErrorMessage, "End Time")) return false;

                    if (!ValidateDataChange(bucketAwardBlackoutDetails))
                    {
                        return false;
                    }

                    if (string.Equals(ddlStatus.SelectedValue, ACTIVE_STATUS) && !CheckBlackOutDate() )
                    {
                        lblErrorMessage.Text = Localize("BlackoutDatesMustBeInRange");
                        return false;
                    }
                    if(string.Equals(ddlStatus.SelectedValue, ACTIVE_STATUS) && !CheckBlackOutDateRange())
                    {
                        lblErrorMessage.Text = Localize("ValidateDateRangeMessage");
                        return false;
                    }


                    break;
                case "Repeating":
                    if (!chk1.Checked && !chk2.Checked && !chk3.Checked && !chk4.Checked && !chk5.Checked && !chk6.Checked && !chk7.Checked)
                    {
                        lblErrorMessage.Text = Localize("PleaseSelectAtleastOneDay");
                        return false;
                    }
                    if (chk1.Checked)
                    {
                        if (txtStartTime1.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Monday")} {Localize("StartTime")}.";
                            return false;
                        }
                        if (txtEndTime1.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Monday")} {Localize("EndTime")}.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime1.Text != "") || (txtEndTime1.Text != ""))
                        {
                            lblErrorMessage.Text = $"{Localize("PleasePickThe")} {Localize("Monday")} {Localize("CheckBox")}.";
                            return false;
                        }
                    }
                    if (chk2.Checked)
                    {
                        if (txtStartTime2.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Tuesday")} {Localize("StartTime")}.";
                            return false;
                        }
                        if (txtEndTime2.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Tuesday")} {Localize("EndTime")}.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime2.Text != "") || (txtEndTime2.Text != ""))
                        {
                            lblErrorMessage.Text = $"{Localize("PleasePickThe")} {Localize("Tuesday")} {Localize("CheckBox")}.";
                            return false;
                        }
                    }

                    if (chk3.Checked)
                    {
                        if (txtStartTime3.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Wednesday")} {Localize("StartTime")}.";
                            return false;
                        }
                        if (txtEndTime3.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Wednesday")} {Localize("EndTime")}.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime3.Text != "") || (txtEndTime3.Text != ""))
                        {
                            lblErrorMessage.Text = $"{Localize("PleasePickThe")} {Localize("Wednesday")} {Localize("CheckBox")}.";
                            return false;
                        }
                    }
                    if (chk4.Checked)
                    {
                        if (txtStartTime4.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Thursday")} {Localize("StartTime")}.";
                            return false;
                        }
                        if (txtEndTime4.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Thursday")} {Localize("EndTime")}.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime4.Text != "") || (txtEndTime4.Text != ""))
                        {
                            lblErrorMessage.Text = $"{Localize("PleasePickThe")} {Localize("Thursday")} {Localize("CheckBox")}.";
                            return false;
                        }
                    }
                    if (chk5.Checked)
                    {
                        if (txtStartTime5.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Friday")} {Localize("StartTime")}.";
                            return false;
                        }
                        if (txtEndTime5.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Friday")} {Localize("EndTime")}.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime5.Text != "") || (txtEndTime5.Text != ""))
                        {
                            lblErrorMessage.Text = $"{Localize("PleasePickThe")} {Localize("Friday")} {Localize("CheckBox")}.";
                            return false;
                        }
                    }
                    if (chk6.Checked)
                    {
                        if (txtStartTime6.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Saturday")} {Localize("StartTime")}.";
                            return false;
                        }
                        if (txtEndTime6.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Saturday")} {Localize("EndTime")}.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime6.Text != "") || (txtEndTime6.Text != ""))
                        {
                            lblErrorMessage.Text = $"{Localize("PleasePickThe")} {Localize("Saturday")} {Localize("CheckBox")}.";
                            return false;
                        }
                    }
                    if (chk7.Checked)
                    {
                        if (txtStartTime7.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Sunday")} {Localize("StartTime")}.";
                            return false;
                        }
                        if (txtEndTime7.Text == "")
                        {
                            lblErrorMessage.Text = $"{Localize("PleaseEnter")} {Localize("Sunday")} {Localize("EndTime")}.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime7.Text != "") || (txtEndTime7.Text != ""))
                        {
                            lblErrorMessage.Text = $"{Localize("PleasePickThe")} {Localize("Sunday")} {Localize("CheckBox")}.";
                            return false;
                        }
                    }
                    if (chk1.Checked && FormValidator.IsValidFromTo(txtStartTime1, txtEndTime1, $"{Localize("Monday")} {Localize("Time")}", lblErrorMessage)) return false;
                    if (chk2.Checked && FormValidator.IsValidFromTo(txtStartTime2, txtEndTime2, $"{Localize("Tuesday")} {Localize("Time")}", lblErrorMessage)) return false;
                    if (chk3.Checked && FormValidator.IsValidFromTo(txtStartTime3, txtEndTime3, $"{Localize("Wednesday")} {Localize("Time")}", lblErrorMessage)) return false;
                    if (chk4.Checked && FormValidator.IsValidFromTo(txtStartTime4, txtEndTime4, $"{Localize("Thursday")} {Localize("Time")}", lblErrorMessage)) return false;
                    if (chk5.Checked && FormValidator.IsValidFromTo(txtStartTime5, txtEndTime5, $"{Localize("Friday")} {Localize("Time")}", lblErrorMessage)) return false;
                    if (chk6.Checked && FormValidator.IsValidFromTo(txtStartTime6, txtEndTime6, $"{Localize("Saturday")} {Localize("Time")}", lblErrorMessage)) return false;
                    if (chk7.Checked && FormValidator.IsValidFromTo(txtStartTime7, txtEndTime7, $"{Localize("Sunday")} {Localize("Time")}", lblErrorMessage)) return false;
                    break;
            }
            return true;
        }

        private bool ValidateDataChange(BucketAwardBlackoutDetails bucketAwardBlackoutDetails)
        {
            if (hdnBucketAwardTypeID.Value.Trim() == "")
                hdnBucketAwardTypeID.Value = "0";
            bucketAwardBlackoutDetails.BucketAwardTypeID = Convert.ToInt64(hdnBucketAwardTypeID.Value);

            string dte = txtStartDate.Text;
            string tme = txtStarttime.Text;
            bucketAwardBlackoutDetails.StartDate = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
            string dtend = txtEndDate.Text;
            string tmeend = txtEndTime.Text;
            bucketAwardBlackoutDetails.EndDate = DateTime.Parse(dtend + ' ' + tmeend, CultureInfo.InvariantCulture, DateTimeStyles.None);
            bucketAwardBlackoutDetails.Active = ddlStatus.SelectedValue;
            bucketAwardBlackoutDetails.ScheduleType = Convert.ToInt64(ddlScheduleType.SelectedValue);
            bucketAwardBlackoutDetails.BlackoutName = txtBlackOutName.Text;
            if ((hdnBlackoutID.Value != "") && (hdnBlackoutID.Value != "0"))
            {
                DataSet dsBlackOutOffers = dal.GetBucketAwardBlackoutDates(bucketAwardBlackoutDetails.BucketAwardTypeID);

                if (dsBlackOutOffers != null && dsBlackOutOffers.Tables != null && dsBlackOutOffers.Tables.Count > 0)
                {
                    DataRow blackOutDataRow = (from row in dsBlackOutOffers.Tables[0].AsEnumerable()
                                               where row.Field<Int64>(BLACKOUT_DATEID).Equals(Convert.ToInt64(hdnBlackoutID.Value))
                                               select row).FirstOrDefault();

                    var startDate = Convert.ToDateTime(blackOutDataRow[STARTDATE]);
                    var endDate = Convert.ToDateTime(blackOutDataRow[ENDDATE]);
                    var name = Convert.ToString(blackOutDataRow[BLACKOUT_NAME]);
                    var isActive = Convert.ToBoolean(blackOutDataRow[ACTIVE]);
                    var type = Convert.ToInt32(blackOutDataRow[SCHEDULETYPE]);

                    if (bucketAwardBlackoutDetails.StartDate.Equals(startDate) && bucketAwardBlackoutDetails.EndDate.Equals(endDate) && bucketAwardBlackoutDetails.BlackoutName.Equals(name, StringComparison.InvariantCultureIgnoreCase)
                        && Convert.ToBoolean(Convert.ToInt32(bucketAwardBlackoutDetails.Active)).Equals(isActive) && bucketAwardBlackoutDetails.ScheduleType.Equals(type))
                    {
                        lblErrorMessage.Text = Localize(NOCHANGES_TO_SAVEMESSAGE);
                        return false;
                    }

                }
            }
            return true;
        }

        private bool CheckBlackOutDateRange()
        {
            bool result = false;
            try
            {
                string dte = txtStartDate.Text;
                string tme = txtStarttime.Text;
                string dtend = txtEndDate.Text;
                string tmeend = txtEndTime.Text;
                DateTime? blkStartDateTime = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                DateTime? blkEndDateTime = DateTime.Parse(dtend + ' ' + tmeend, CultureInfo.InvariantCulture, DateTimeStyles.None);
                if (blkStartDateTime.HasValue && blkEndDateTime.HasValue && blkEndDateTime > blkStartDateTime && blkStartDateTime > DateTime.Now.AddHours(-1))
                    result = true;
            }
            catch
            {
                result = false;
            }
            return result;
        }

        private bool CheckBlackOutDate()
        {
            bool result = false;
            try
            {
                DataSet dsBucketAwardDetails = new DataSet();
                BucketAwardBlackoutDetails objBucketAwardDetails = new BucketAwardBlackoutDetails();
                objBucketAwardDetails.BucketAwardTypeID = Convert.ToInt64(hdnBucketAwardTypeID.Value);
                dsBucketAwardDetails = dal.GetBucketAwardTypeByID(objBucketAwardDetails.BucketAwardTypeID);
                if (dsBucketAwardDetails != null && dsBucketAwardDetails.Tables.Count > 0)
                {
                    string baStartDate = dsBucketAwardDetails.Tables[0].Rows[0]["StartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBucketAwardDetails.Tables[0].Rows[0]["StartDate"]).ToString("MM/dd/yyyy");
                    string baStartTime = dsBucketAwardDetails.Tables[0].Rows[0]["StartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBucketAwardDetails.Tables[0].Rows[0]["StartDate"]).ToShortTimeString();
                    string baEndDate = dsBucketAwardDetails.Tables[0].Rows[0]["EndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBucketAwardDetails.Tables[0].Rows[0]["EndDate"]).ToString("MM/dd/yyyy");
                    string baEndTime = dsBucketAwardDetails.Tables[0].Rows[0]["EndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBucketAwardDetails.Tables[0].Rows[0]["EndDate"]).ToShortTimeString();
                    DateTime? baStartDateTime = DateTime.Parse(baStartDate + ' ' + baStartTime, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    DateTime? baEndDateTime = DateTime.Parse(baEndDate + ' ' + baEndTime, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    string dte = txtStartDate.Text;
                    string tme = txtStarttime.Text;
                    string dtend = txtEndDate.Text;
                    string tmeend = txtEndTime.Text;
                    DateTime? blkStartDateTime = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    DateTime? blkEndDateTime = DateTime.Parse(dtend + ' ' + tmeend, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    if ((blkStartDateTime >= baStartDateTime && blkStartDateTime <= baEndDateTime) && (blkEndDateTime >= baStartDateTime && blkEndDateTime <= baEndDateTime))
                        result = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckBlackOutDate", "ManageSegment", ex.Message);
            }
            return result;
        }

        protected void lstBucketAwards_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(lstBucketAwards, "Select$" + e.Row.RowIndex);
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            // Register controls for event validation
            foreach (GridViewRow row in lstBucketAwards.Rows)
            {
                this.Page.ClientScript.RegisterForEventValidation(lstBucketAwards.UniqueID.ToString(), "Select$" + row.RowIndex);

            }
            base.Render(writer);
        }

        protected void ucMessage1_Proceed(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }
    }
}