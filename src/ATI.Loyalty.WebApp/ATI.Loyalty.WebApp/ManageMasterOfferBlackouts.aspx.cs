using System;
using System.Linq;
using System.Web.UI;
using BUSINESS.Manager;
using System.Data;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using System.Globalization;
using Infragistics.Web.UI.ListControls;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageMasterOfferBlackouts : BasePage
    {
        #region Members
        CampaignManagementManager cMgr = new CampaignManagementManager();
        SessionInfo objSessionInfo = new SessionInfo();
        OfferDetails objOfferDetail = new OfferDetails();
        GroupPermissionInfo _objGroupPermission;
        DataSet ds = null;

        long BlackOutOfferID = 0;
        string campaignName = string.Empty;
        string segmentName = string.Empty;
        string offerName = string.Empty;
        private long OfferID
        {
            get { return (long)ViewState["offerID"]; }
            set { ViewState["offerID"] = value; }
        }
        private long CampaignId
        {
            get { return (long)ViewState["campaignId"]; }
            set { ViewState["campaignId"] = value; }
        }

        private string Status
        {
            get { return (string)ViewState["status"]; }
            set { ViewState["status"] = value; }
        }

        private long SegmentId
        {
            get { return (long)ViewState["segmentId"]; }
            set { ViewState["segmentId"] = value; }
        }
        #endregion

        #region Page Load Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");

            if (Session["UserSessionData"] != null)
            {
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
            }
            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (!_objGroupPermission.UPDATECAMPAIGN)
            {
                btnSave.Enabled = false;
                btnSave.CssClass = "btn btnBlack disableButton";
                lnkAddNewBlackout.Enabled = false;
            }
            lblMessage.Text = "";

            if (this.ValidatePageOnInitialization("VIEWOFFEREXCLUDEDTIMEPERIOD", "VIEW OFFER EXCLUDED TIME PERIOD", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
            {
                if (!Page.IsPostBack)
                {
                    DisplayScheduleType();
                    if (Request.QueryString["oid"] != "" && Request.QueryString["oid"] != null)
                    {
                        OfferID = Convert.ToInt64(Request.QueryString["oid"]);
                        objOfferDetail.OfferID = OfferID;
                        hdnOfferMasterID.Value = Request.QueryString["oid"];
                        BindStatus();
                        LoadBlackOutDates(objOfferDetail);
                        GetBreadCrumb(OfferID);
                        ds = cMgr.GetCampaignDetails(CampaignId);
                        ViewState["SavedcampaignId"] = Convert.ToString(CampaignId);
                        EnableDisableControls(false);
                    }
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        if (Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Suspended") || Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Inactive") || Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Expired"))
                        {
                            EnableDisableControls(false);
                            btnSave.Enabled = false;
                            btnCancel.Enabled = true;
                            lnkAddNewBlackout.Enabled = false;
                        }
                    }
                }
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #endregion

        #region Page Events

        protected void linkButtonFilters_Click(object sender, EventArgs e)
        {
            ResetAllFilters();
            ResetAll();
            rblistBlackouts.ClearSelection();
            if (Request.QueryString["oid"] != "" && Request.QueryString["oid"] != null)
            {
                OfferID = Convert.ToInt64(Request.QueryString["oid"]);
                objOfferDetail.OfferID = OfferID;
                LoadBlackOutDates(objOfferDetail);
            }

        }

        protected void lnkAddNewBlackout_Click(object sender, EventArgs e)
        {
            ResetAll();
            rblistBlackouts.ClearSelection();
            ResetAllFilters();
            EnableDisableControls(true);
            if (Request.QueryString["oid"] != "" && Request.QueryString["oid"] != null)
            {
                OfferID = Convert.ToInt64(Request.QueryString["oid"]);
                objOfferDetail.OfferID = OfferID;
                LoadBlackOutDates(objOfferDetail);
            }
            txtBlackOutName.Focus();
        }

        protected void linkbtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                OfferDetails objOfferDetails = new OfferDetails();
                if (hdnOfferMasterID.Value.Trim() == "")
                    hdnOfferMasterID.Value = "0";
                objOfferDetails.OfferID = Convert.ToInt64(hdnOfferMasterID.Value);
                objOfferDetails.StartDate = txtStartDateFilter.Text == string.Empty ? (DateTime?)null : Convert.ToDateTime(txtStartDateFilter.Text);
                objOfferDetails.EndDate = txtEndDateFilter.Text == string.Empty ? (DateTime?)null : Convert.ToDateTime(txtEndDateFilter.Text);
                // objOfferDetails.IsActive = hdnStatus.Value.TrimEnd(',') == string.Empty ? null : hdnStatus.Value.TrimEnd(',');
                var statuslist = string.Join(", ", wddStatus.Items.Cast<Infragistics.Web.UI.ListControls.DropDownItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());
                objOfferDetails.IsActive = statuslist == string.Empty ? null : statuslist;
                LoadBlackOutDates(objOfferDetails);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("linkbtnSearch_Click", "ManageMasterOfferBlackouts", ex.Message);

            }
        }

        protected void rblistBlackouts_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ds = cMgr.GetCampaignDetails(Convert.ToInt64(ViewState["SavedcampaignId"]));
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Suspended") || Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Inactive") || Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Expired"))
                    {
                        EnableDisableControls(false);
                        btnSave.Enabled = false;
                        btnCancel.Enabled = true;
                        lnkAddNewBlackout.Enabled = false;
                    }
                    else
                    {
                        EnableDisableControls(true);
                    }
                }


                BlackOutOfferID = Convert.ToInt64(rblistBlackouts.SelectedValue);
                if (BlackOutOfferID > 0)
                {
                    ResetAll(false);
                    DataSet dsBlackOutOfferDetails = new DataSet();
                    hdnBlackOutOfferID.Value = Convert.ToString(BlackOutOfferID);
                    dsBlackOutOfferDetails = cMgr.GetOfferBlackoutsByID(BlackOutOfferID);
                    if (dsBlackOutOfferDetails != null && dsBlackOutOfferDetails.Tables.Count > 0)
                    {
                        ddlScheduleType.SelectedValue = dsBlackOutOfferDetails.Tables[0].Rows[0]["ScheduleType"].ToString();
                        txtBlackOutName.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["BlackoutName"].ToString();
                        ddlStatus.SelectedValue = Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["Active"]) == true ? "1" : "0";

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
            Response.Redirect("ManageMasterOffers.aspx?cid=" + CampaignId + "&sid=" + SegmentId, true);

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Validation())
                {
                    switch (ddlScheduleType.SelectedItem.Text)
                    {
                        case "Fixed":
                            OfferDetails objOfferDetails = new OfferDetails();
                            if (hdnOfferMasterID.Value.Trim() == "")
                                hdnOfferMasterID.Value = "0";
                            objOfferDetails.OfferID = Convert.ToInt64(hdnOfferMasterID.Value);

                            string dte = txtStartDate.Text;
                            string tme = txtStarttime.Text;
                            objOfferDetails.StartDate = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            string dtend = txtEndDate.Text;
                            string tmeend = txtEndTime.Text;
                            objOfferDetails.EndDate = DateTime.Parse(dtend + ' ' + tmeend, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            objOfferDetails.IsActive = ddlStatus.SelectedValue;
                            objOfferDetails.ScheduleType = Convert.ToInt64(ddlScheduleType.SelectedValue);
                            objOfferDetails.BlackOutName = txtBlackOutName.Text;
                            if ((hdnBlackOutOfferID.Value != "") && (hdnBlackOutOfferID.Value != "0"))
                            {
                                objOfferDetails.BlackOutOfferID = Convert.ToInt64(hdnBlackOutOfferID.Value);
                                objOfferDetails.UpdatedBy = objSessionInfo.LoginName;
                                long result = cMgr.UpdateOfferMasterBlackOutDate(objOfferDetails);
                                if (result > 0)
                                {
                                    objOfferDetail.OfferID = Convert.ToInt64(hdnOfferMasterID.Value);
                                    LoadBlackOutDates(objOfferDetail);
                                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes have been successfully saved.');", true);
                                }
                            }
                            else
                            {
                                objOfferDetails.CreatedBy = objSessionInfo.LoginName;
                                long result = cMgr.InsertOfferMasterBlackOutDate(objOfferDetails);
                                if (result > 0)
                                {
                                    objOfferDetail.OfferID = Convert.ToInt64(hdnOfferMasterID.Value);
                                    LoadBlackOutDates(objOfferDetail);
                                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes have been successfully saved.');", true);
                                }

                            }
                            break;
                        case "Repeating":
                            OfferDetails objOfferDetailRep = new OfferDetails();

                            if (hdnOfferMasterID.Value.Trim() == "")
                                hdnOfferMasterID.Value = "0";
                            objOfferDetailRep.OfferID = Convert.ToInt64(hdnOfferMasterID.Value);
                            objOfferDetailRep.BlackOutName = txtBlackOutName.Text;
                            objOfferDetailRep.IsActive = ddlStatus.SelectedValue;

                            if ((hdnBlackOutOfferID.Value != "") && (hdnBlackOutOfferID.Value != "0"))
                            {
                                objOfferDetailRep.BlackOutOfferID = Convert.ToInt64(hdnBlackOutOfferID.Value);
                                objOfferDetailRep.UpdatedBy = objSessionInfo.LoginName;
                                objOfferDetailRep.ScheduleType = Convert.ToInt64(ddlScheduleType.SelectedValue);
                                if (txtStartTime1.Text != "")
                                    objOfferDetailRep.MondayStart = Convert.ToDateTime(txtStartTime1.Text);
                                if (txtEndTime1.Text != "")
                                    objOfferDetailRep.MondayEnd = Convert.ToDateTime(txtEndTime1.Text);
                                if (txtStartTime2.Text != "")
                                    objOfferDetailRep.TuesdayStart = Convert.ToDateTime(txtStartTime2.Text);
                                if (txtEndTime2.Text != "")
                                    objOfferDetailRep.TuesdayEnd = Convert.ToDateTime(txtEndTime2.Text);
                                if (txtStartTime3.Text != "")
                                    objOfferDetailRep.WednesdayStart = Convert.ToDateTime(txtStartTime3.Text);
                                if (txtEndTime3.Text != "")
                                    objOfferDetailRep.WednesdayEnd = Convert.ToDateTime(txtEndTime3.Text);
                                if (txtStartTime4.Text != "")
                                    objOfferDetailRep.ThursdayStart = Convert.ToDateTime(txtStartTime4.Text);
                                if (txtEndTime4.Text != "")
                                    objOfferDetailRep.ThursdayEnd = Convert.ToDateTime(txtEndTime4.Text);
                                if (txtStartTime5.Text != "")
                                    objOfferDetailRep.FridayStart = Convert.ToDateTime(txtStartTime5.Text);
                                if (txtEndTime5.Text != "")
                                    objOfferDetailRep.FridayEnd = Convert.ToDateTime(txtEndTime5.Text);
                                if (txtStartTime6.Text != "")
                                    objOfferDetailRep.SaturdayStart = Convert.ToDateTime(txtStartTime6.Text);
                                if (txtEndTime6.Text != "")
                                    objOfferDetailRep.SaturdayEnd = Convert.ToDateTime(txtEndTime6.Text);
                                if (txtStartTime7.Text != "")
                                    objOfferDetailRep.SundayStart = Convert.ToDateTime(txtStartTime7.Text);
                                if (txtEndTime7.Text != "")
                                    objOfferDetailRep.SundayEnd = Convert.ToDateTime(txtEndTime7.Text);

                                objOfferDetailRep.MondayEnabled = chk1.Checked;
                                objOfferDetailRep.TuesdayEnabled = chk2.Checked;
                                objOfferDetailRep.WednesdayEnabled = chk3.Checked;
                                objOfferDetailRep.ThursdayEnabled = chk4.Checked;
                                objOfferDetailRep.FridayEnabled = chk5.Checked;
                                objOfferDetailRep.SaturdayEnabled = chk6.Checked;
                                objOfferDetailRep.SundayEnabled = chk7.Checked;
                                objOfferDetailRep.MondayAllday = chkMondayAllDay.Checked;
                                objOfferDetailRep.TuesdayAllDay = chkTuesdayAllDay.Checked;
                                objOfferDetailRep.WednesdayAllDay = chkWednesdayAllDay.Checked;
                                objOfferDetailRep.ThursdayAllDay = chkThursdayAllDay.Checked;
                                objOfferDetailRep.FridayAllDay = chkFridayAllDay.Checked;
                                objOfferDetailRep.SaturdayAllDay = chkSaturdayAllDay.Checked;
                                objOfferDetailRep.SundayAllDay = chkSundayAllDay.Checked;
                                long result = cMgr.UpdateOfferMasterBlackOutDate(objOfferDetailRep);
                                if (result > 0)
                                {
                                    objOfferDetail.OfferID = Convert.ToInt64(hdnOfferMasterID.Value);
                                    LoadBlackOutDates(objOfferDetail);
                                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes have been successfully saved.');", true);
                                }
                            }
                            else
                            {
                                objOfferDetailRep.CreatedBy = objSessionInfo.LoginName;
                                objOfferDetailRep.ScheduleType = Convert.ToInt64(ddlScheduleType.SelectedValue);
                                if (txtStartTime1.Text != "")
                                    objOfferDetailRep.MondayStart = Convert.ToDateTime(txtStartTime1.Text);
                                if (txtEndTime1.Text != "")
                                    objOfferDetailRep.MondayEnd = Convert.ToDateTime(txtEndTime1.Text);
                                if (txtStartTime2.Text != "")
                                    objOfferDetailRep.TuesdayStart = Convert.ToDateTime(txtStartTime2.Text);
                                if (txtEndTime2.Text != "")
                                    objOfferDetailRep.TuesdayEnd = Convert.ToDateTime(txtEndTime2.Text);
                                if (txtStartTime3.Text != "")
                                    objOfferDetailRep.WednesdayStart = Convert.ToDateTime(txtStartTime3.Text);
                                if (txtEndTime3.Text != "")
                                    objOfferDetailRep.WednesdayEnd = Convert.ToDateTime(txtEndTime3.Text);
                                if (txtStartTime4.Text != "")
                                    objOfferDetailRep.ThursdayStart = Convert.ToDateTime(txtStartTime4.Text);
                                if (txtEndTime4.Text != "")
                                    objOfferDetailRep.ThursdayEnd = Convert.ToDateTime(txtEndTime4.Text);
                                if (txtStartTime5.Text != "")
                                    objOfferDetailRep.FridayStart = Convert.ToDateTime(txtStartTime5.Text);
                                if (txtEndTime5.Text != "")
                                    objOfferDetailRep.FridayEnd = Convert.ToDateTime(txtEndTime5.Text);
                                if (txtStartTime6.Text != "")
                                    objOfferDetailRep.SaturdayStart = Convert.ToDateTime(txtStartTime6.Text);
                                if (txtEndTime6.Text != "")
                                    objOfferDetailRep.SaturdayEnd = Convert.ToDateTime(txtEndTime6.Text);
                                objOfferDetailRep.MondayEnabled = chk1.Checked;
                                objOfferDetailRep.TuesdayEnabled = chk2.Checked;
                                objOfferDetailRep.WednesdayEnabled = chk3.Checked;
                                objOfferDetailRep.ThursdayEnabled = chk4.Checked;
                                objOfferDetailRep.FridayEnabled = chk5.Checked;
                                objOfferDetailRep.SaturdayEnabled = chk6.Checked;
                                objOfferDetailRep.SundayEnabled = chk7.Checked;
                                objOfferDetailRep.MondayAllday = chkMondayAllDay.Checked;
                                objOfferDetailRep.TuesdayAllDay = chkTuesdayAllDay.Checked;
                                objOfferDetailRep.WednesdayAllDay = chkWednesdayAllDay.Checked;
                                objOfferDetailRep.ThursdayAllDay = chkThursdayAllDay.Checked;
                                objOfferDetailRep.FridayAllDay = chkFridayAllDay.Checked;
                                objOfferDetailRep.SaturdayAllDay = chkSaturdayAllDay.Checked;
                                objOfferDetailRep.SundayAllDay = chkSundayAllDay.Checked;
                                long result = cMgr.InsertOfferMasterBlackOutDate(objOfferDetailRep);
                                if (result > 0)
                                {
                                    objOfferDetail.OfferID = Convert.ToInt64(hdnOfferMasterID.Value);
                                    LoadBlackOutDates(objOfferDetail);
                                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes have been successfully saved.');", true);
                                }

                            }
                            break;
                    }

                    ResetAll();
                    ClearStatus();
                    EnableDisableControls(false);
                    OfferID = Convert.ToInt64(Request.QueryString["oid"]);
                    objOfferDetail.OfferID = OfferID;
                    hdnOfferMasterID.Value = Request.QueryString["oid"];
                    LoadBlackOutDates(objOfferDetail);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageSegment", ex.Message);
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes haven't been saved.');", true);
            }
        }

        protected void wddStatus_SelectionChanged(object sender, Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs e)
        {
            if (e.NewSelection is DropDownItem[])
            {
                var items = e.NewSelection as DropDownItem[];
                Status = string.Join(", ", items.Select(i => i.Value));

            }
        }

        protected void ddlScheduleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayScheduleType();

        }

        private void DisplayScheduleType()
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
        #endregion

        #region Methods

        private void EnableDisableControls(bool isControlEnabled)
        {
            pnlOfferBlackout.Enabled = isControlEnabled;
            ddlStatus.Enabled = isControlEnabled;
            ddlScheduleType.Enabled = isControlEnabled;
            txtBlackOutName.Enabled = isControlEnabled;
            txtStartDate.Enabled = isControlEnabled;
            txtStarttime.Enabled = isControlEnabled;
            txtEndDate.Enabled = isControlEnabled;
            txtEndTime.Enabled = isControlEnabled;

            if (_objGroupPermission.UPDATECAMPAIGN)
            {
                btnSave.Enabled = isControlEnabled;
            }
            if (!_objGroupPermission.UPDATEOFFEREXCLUDEDTIMEPERIOD)
            {
                btnSave.Enabled = false;
                btnSave.CssClass = "btn btnBlack disableButton";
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
                hdnBlackOutOfferID.Value = string.Empty;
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
        }

        public void ResetAllFilters()
        {
            txtStartDateFilter.Text = string.Empty;
            txtEndDateFilter.Text = string.Empty;
            ClearStatus();
            hdnBlackOutOfferID.Value = string.Empty;
            txtBlackOutName.Text = string.Empty;
        }

        private void LoadBlackOutDates(OfferDetails objOfferDetails)
        {
            try
            {
                DataSet dsBlackOutOffers = cMgr.GetMasterOffersBlackOutDates(objOfferDetails);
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

        private void BindStatus()
        {
            DataTable dtStatus = new DataTable();
            dtStatus.Columns.Add(new DataColumn("Name", typeof(System.String)));
            dtStatus.Columns.Add(new DataColumn("ID", typeof(System.String)));

            dtStatus.Rows.Add(new string[] { "Active", "1" });
            dtStatus.Rows.Add(new string[] { "Inactive", "0" });

            wddStatus.DataSource = dtStatus;
            wddStatus.TextField = "Name";
            wddStatus.ValueField = "ID";
            wddStatus.DataBind();
            ClearStatus();
        }

        private bool Validation()
        {
            if (FormValidator.IsRequired(txtBlackOutName, lblMessage, "Excluded Time Period Name")) return false;
            switch (ddlScheduleType.SelectedItem.Text)
            {
                case "Fixed":
                    if (FormValidator.IsRequired(txtStartDate, lblMessage, "Start Date")) return false;
                    if (FormValidator.IsRequired(txtStarttime, lblMessage, "Start Time")) return false;
                    if (FormValidator.IsRequired(txtEndDate, lblMessage, "End Date")) return false;
                    if (FormValidator.IsRequired(txtEndTime, lblMessage, "End Time")) return false;

                    string dte = txtStartDate.Text;
                    string tme = txtStarttime.Text;
                    DateTime StartDate = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    string dtend = txtEndDate.Text;
                    string tmeend = txtEndTime.Text;
                    DateTime EndDate = DateTime.Parse(dtend + ' ' + tmeend, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    if (StartDate > EndDate)
                    {
                        lblMessage.Text = "Excluded Time Period end date/time must be greater start date";
                        return false;
                    }

                    if (!CheckBlackOutDate())
                    {
                        lblMessage.Text = "Excluded Time Period date(s) must be within the range of offer Start/End date or before Expiration Date for Promo Offers.";
                        return false;
                    }
                    break;
                case "Repeating":
                    if (chk1.Checked)
                    {
                        if (txtStartTime1.Text == "")
                        {
                            lblMessage.Text = "Please Enter Monday Start Time.";
                            return false;
                        }
                        if (txtEndTime1.Text == "")
                        {
                            lblMessage.Text = "Please Enter Monday End Time.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime1.Text != "") || (txtEndTime1.Text != ""))
                        {
                            lblMessage.Text = "Please Pick The Monday Checkbox.";
                            return false;
                        }
                    }
                    if (chk2.Checked)
                    {
                        if (txtStartTime2.Text == "")
                        {
                            lblMessage.Text = "Please Enter Tuesday Start Time.";
                            return false;
                        }
                        if (txtEndTime2.Text == "")
                        {
                            lblMessage.Text = "Please Enter Tuesday End Time.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime2.Text != "") || (txtEndTime2.Text != ""))
                        {
                            lblMessage.Text = "Please Pick The Tuesday Checkbox.";
                            return false;
                        }
                    }

                    if (chk3.Checked)
                    {
                        if (txtStartTime3.Text == "")
                        {
                            lblMessage.Text = "Please Enter Wednesday Start Time.";
                            return false;
                        }
                        if (txtEndTime3.Text == "")
                        {
                            lblMessage.Text = "Please Enter Wednesday End Time.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime3.Text != "") || (txtEndTime3.Text != ""))
                        {
                            lblMessage.Text = "Please Pick The Wednesday Checkbox.";
                            return false;
                        }
                    }
                    if (chk4.Checked)
                    {
                        if (txtStartTime4.Text == "")
                        {
                            lblMessage.Text = "Please Enter Thursday Start Time.";
                            return false;
                        }
                        if (txtEndTime4.Text == "")
                        {
                            lblMessage.Text = "Please Enter Thursday End Time.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime4.Text != "") || (txtEndTime4.Text != ""))
                        {
                            lblMessage.Text = "Please Pick The Thursday Checkbox.";
                            return false;
                        }
                    }
                    if (chk5.Checked)
                    {
                        if (txtStartTime5.Text == "")
                        {
                            lblMessage.Text = "Please Enter Friday Start Time.";
                            return false;
                        }
                        if (txtEndTime5.Text == "")
                        {
                            lblMessage.Text = "Please Enter Friday End Time.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime5.Text != "") || (txtEndTime5.Text != ""))
                        {
                            lblMessage.Text = "Please Pick The Friday Checkbox.";
                            return false;
                        }
                    }
                    if (chk6.Checked)
                    {
                        if (txtStartTime6.Text == "")
                        {
                            lblMessage.Text = "Please Enter Saturday Start Time.";
                            return false;
                        }
                        if (txtEndTime6.Text == "")
                        {
                            lblMessage.Text = "Please Enter Saturday End Time.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime6.Text != "") || (txtEndTime6.Text != ""))
                        {
                            lblMessage.Text = "Please Pick The Saturday Checkbox.";
                            return false;
                        }
                    }
                    if (chk7.Checked)
                    {
                        if (txtStartTime7.Text == "")
                        {
                            lblMessage.Text = "Please Enter Sunday Start Time.";
                            return false;
                        }
                        if (txtEndTime7.Text == "")
                        {
                            lblMessage.Text = "Please Enter Sunday End Time.";
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime7.Text != "") || (txtEndTime7.Text != ""))
                        {
                            lblMessage.Text = "Please Pick The Sunday Checkbox.";
                            return false;
                        }
                    }

                    if (!(chk1.Checked || chk2.Checked || chk3.Checked || chk4.Checked || chk5.Checked || chk6.Checked || chk7.Checked))
                    {
                        lblMessage.Text = "Please select atleast one day.";
                        return false;
                    }
                    if (chk1.Checked && FormValidator.IsValidFromTo(txtStartTime1, txtEndTime1, "Monday Time", lblMessage)) return false;
                    if (chk2.Checked && FormValidator.IsValidFromTo(txtStartTime2, txtEndTime2, "Tuesday Time", lblMessage)) return false;
                    if (chk3.Checked && FormValidator.IsValidFromTo(txtStartTime3, txtEndTime3, "Wednesday Time", lblMessage)) return false;
                    if (chk4.Checked && FormValidator.IsValidFromTo(txtStartTime4, txtEndTime4, "Thursday Time", lblMessage)) return false;
                    if (chk5.Checked && FormValidator.IsValidFromTo(txtStartTime5, txtEndTime5, "Friday Time", lblMessage)) return false;
                    if (chk6.Checked && FormValidator.IsValidFromTo(txtStartTime6, txtEndTime6, "Saturday Time", lblMessage)) return false;
                    if (chk7.Checked && FormValidator.IsValidFromTo(txtStartTime7, txtEndTime7, "Sunday Time", lblMessage)) return false;
                    break;
            }
            return true;
        }

        private bool CheckBlackOutDate()
        {
            bool result = false;
            DataSet dsOfferDetails = new DataSet();
            OfferDetails objOfferDetails = new OfferDetails();
            objOfferDetails.OfferID = Convert.ToInt64(hdnOfferMasterID.Value);
            dsOfferDetails = cMgr.GetOfferDetailbyOfferId(objOfferDetails);
            if (dsOfferDetails != null && dsOfferDetails.Tables.Count > 0)
            {
                string ofrStartDate = dsOfferDetails.Tables[0].Rows[0]["AvailableStartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["AvailableStartDate"]).ToString("MM/dd/yyyy");
                string ofrStartTime = dsOfferDetails.Tables[0].Rows[0]["AvailableStartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["AvailableStartDate"]).ToShortTimeString();
                string ofrEndDate = dsOfferDetails.Tables[0].Rows[0]["AvailableEndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["AvailableEndDate"]).ToString("MM/dd/yyyy");
                string ofrEndTime = dsOfferDetails.Tables[0].Rows[0]["AvailableEndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["AvailableEndDate"]).ToShortTimeString();

                string ofrExpirationDate = dsOfferDetails.Tables[0].Rows[0]["ExpirationDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["ExpirationDate"]).ToString();
                int ofrExpiryDays = dsOfferDetails.Tables[0].Rows[0]["ExpiryDays"] == DBNull.Value ? 0 : Convert.ToInt16(dsOfferDetails.Tables[0].Rows[0]["ExpiryDays"]);
                int ofrExpiryHours = dsOfferDetails.Tables[0].Rows[0]["ExpiryHours"] == DBNull.Value ? 0 : Convert.ToInt16(dsOfferDetails.Tables[0].Rows[0]["ExpiryHours"]);

                DateTime? ofrStartDateTime = DateTime.Parse(ofrStartDate + ' ' + ofrStartTime, CultureInfo.InvariantCulture, DateTimeStyles.None);
                DateTime? ofrEndDateTime = DateTime.Parse(ofrEndDate + ' ' + ofrEndTime, CultureInfo.InvariantCulture, DateTimeStyles.None);
                string dte = txtStartDate.Text;
                string tme = txtStarttime.Text;
                string dtend = txtEndDate.Text;
                string tmeend = txtEndTime.Text;

                DateTime? blkStartDateTime = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                DateTime? blkEndDateTime = DateTime.Parse(dtend + ' ' + tmeend, CultureInfo.InvariantCulture, DateTimeStyles.None);

                if (ofrExpirationDate != string.Empty)
                {
                    DateTime? ofrExpirationDateTime = DateTime.Parse(ofrExpirationDate);
                    if (ofrExpirationDateTime > ofrEndDateTime)
                    {
                        ofrEndDateTime = ofrExpirationDateTime;
                    }
                }
                else
                {
                    ofrEndDateTime = ofrEndDateTime.Value.AddDays(ofrExpiryDays).AddHours(ofrExpiryHours);
                }

                if ((blkStartDateTime >= ofrStartDateTime && blkStartDateTime <= ofrEndDateTime) && (blkEndDateTime >= ofrStartDateTime && blkEndDateTime <= ofrEndDateTime))
                    result = true;
            }
            return result;
        }

        public void ClearStatus()
        {
            wddStatus.ClearSelection();
            wddStatus.SelectedItemIndex = 0;
            wddStatus.SelectedItems.Clear();
            wddStatus.CurrentValue = "Active";
        }

        public void GetBreadCrumb(long OfferID)
        {


            var offerDetail = cMgr.GetOfferDetailbyOfferId(OfferID);

            if (offerDetail != null && offerDetail.Tables.Count > 0)
            {
                CampaignId = Convert.ToInt64(offerDetail.Tables[0].Rows[0]["CampaignID"]);
                SegmentId = Convert.ToInt64(offerDetail.Tables[0].Rows[0]["SegmentID"]);
                OfferID = Convert.ToInt64(offerDetail.Tables[0].Rows[0]["ID"]);
                campaignName = Convert.ToString(offerDetail.Tables[0].Rows[0]["campaignName"]);
                offerName = Convert.ToString(offerDetail.Tables[0].Rows[0]["OfferName"]);
                segmentName = Convert.ToString(offerDetail.Tables[0].Rows[0]["SegmentName"]);
            }

            dvBCofferBlacout.InnerHtml = string.Format("<span><a class='breadcrumb' href='ManageCampaignEdit.aspx?Campid={0}&mode=View'>{1}</a></span><span>  >>  </span><span><a class='breadcrumb' href='ManageSegment.aspx?cid={0}&sid={2}'>{3}</a></span>" +
                                                "<span>  >>  </span><span><a class='breadcrumb' href='ManageMasterOffers.aspx?cid={0}&sid={2}&oid={4}'>{5}</a></span>" +
                                                  "<span>  >>  Offer Excluded Time Period</span>", CampaignId.ToString(), campaignName, SegmentId.ToString(), segmentName, OfferID, offerName);
        }

        protected void chkAllDay_Clicked(Object sender, EventArgs e)
        {

        }

        #endregion

    }
}