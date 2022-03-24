using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using HA.Lounge.Common.Sql;
using HA.HALo.WebApp.Entity;
using HA.Flex.Data;
using HA.Flex.DAL;
using System.Data;
using HA.HALo.WebApp.BUSINESS;
using HA.HALo.WebApp.Business;
using BUSINESS.Manager;
using HA.Lounge.Common;

namespace HA.HALo.WebApp
{
    public partial class ManageFreeSlotPlayExpiration : System.Web.UI.Page
    {
        #region PUBLIC DECLARATIONS     
        SessionInfo _objSessionInfo;   
        GroupPermissionInfo _objGroupPermission;
        TierConfigManager _objTierConfigManager = new TierConfigManager();

        #endregion

        protected void Page_Init(object sender, EventArgs e)
        {
            BindCalendar();
        }

        #region SET PERMISSIONS

        private void setPermissions()
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("setPermissions", "Configuration Tier Slice", ex.Message);
            }
        }

        #endregion

        private void BindCalendar()
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptFixedFrom", Utility.addcalendar(txtFixedDate), true);
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptRangeFrom", Utility.addcalendar(txtRangeFromDate), true);
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptRangeTo", Utility.addcalendar(txtRangeToDate), true);
        }

        private void BindStaticData()
        {
            try
            {
                PointToCashDAL p2cash = new PointToCashDAL();

                var expireTypes = p2cash.GetPointToCashScheduleTypeLookup();
                ddlExpirationMethod.DataSource = expireTypes;
                ddlExpirationMethod.DataTextField = "Name";
                ddlExpirationMethod.DataValueField = "ID";
                ddlExpirationMethod.DataBind();

                var periodTypes = p2cash.GetPointToCashExpirePeriodTypeLookup();
                ddlRelativeTimePeriod.DataSource = periodTypes;
                ddlRelativeTimePeriod.DataTextField = "Name";
                ddlRelativeTimePeriod.DataValueField = "ID";
                ddlRelativeTimePeriod.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTier", "Configuration Tier Slices", ex.Message);
            }
        }

        private void LoadCurrentState()
        {
            try
            {
                PointToCashDAL p2cash = new PointToCashDAL();
                var scheduleType = p2cash.GetPointToCash();

                if (scheduleType != null && scheduleType.ID != -1)
                {
                    ddlExpirationMethod.SelectedValue = scheduleType.PointToCashScheduleTypeID.ToString();
                    string scheduleTypeName = ddlExpirationMethod.Items.FindByValue(scheduleType.PointToCashScheduleTypeID.ToString()).Text;
                    LoadSavedExpirationDetails(scheduleTypeName);
                }
                else
                {
                    ddlExpirationMethod.SelectedIndex = 0;
                    string scheduleTypeName = ddlExpirationMethod.SelectedItem.Text;
                    LoadSavedExpirationDetails(scheduleTypeName);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTier", "Configuration Tier Slices", ex.Message);
            }
        }

        private void LoadSavedExpirationDetails(string scheduleType)
        {
            try
            {
                PointToCashDAL p2cash = new PointToCashDAL();

                //Load Fixed and Relative Data
                var fixedSchedule = p2cash.GetPointToCashFixedSchedule();
                
                var relativeSchedule = p2cash.GetPointToCashRelativeSchedule();

                //Fill Relative Data Fields.
                if (relativeSchedule.ID != -1)
                {
                    txtRelativeTime.Text = relativeSchedule.Expire.ToString();
                    ddlRelativeTimePeriod.SelectedValue = relativeSchedule.ExpirePeriodTypeID.ToString();
                }
                else
                {
                    txtRelativeTime.Text = "1";
                    ddlRelativeTimePeriod.SelectedIndex = 0;
                }
                
                //Fill Fixed Data Fields
                if (fixedSchedule.ID != -1)
                {
                    txtFixedDate.Text = string.Format("{0:MM/dd/yyyy}", fixedSchedule.ToDate);
                    txtFixedTime.Text = string.Format("{0:hh:mm tt}", fixedSchedule.ToDate);
                }
                else
                {
                    txtFixedDate.Text = string.Format("{0:MM/dd/yyyy}", DateTime.Now);
                    txtFixedTime.Text = string.Format("{0:hh:mm tt}", DateTime.Today);
                }

                //Fill Range Data Fields
                if (fixedSchedule.ID != -1)
                {
                    if (fixedSchedule.FromDate.HasValue)
                    {
                        txtRangeFromDate.Text = string.Format("{0:MM/dd/yyyy}", fixedSchedule.FromDate.Value);
                        txtRangeFromTime.Text = string.Format("{0:hh:mm tt}", fixedSchedule.FromDate.Value);
                    }
                    else
                    {
                        txtRangeFromDate.Text = string.Format("{0:MM/dd/yyyy}", DateTime.Now);
                        txtRangeFromTime.Text = string.Format("{0:hh:mm tt}", DateTime.Today);
                    }

                    txtRangeToDate.Text = string.Format("{0:MM/dd/yyyy}", fixedSchedule.ToDate);
                    txtRangeToTime.Text = string.Format("{0:hh:mm tt}", fixedSchedule.ToDate);
                }
                else
                {
                    txtRangeFromDate.Text = string.Format("{0:MM/dd/yyyy}", DateTime.Now);
                    txtRangeFromTime.Text = string.Format("{0:hh:mm tt}", DateTime.Today);

                    txtRangeToDate.Text = string.Format("{0:MM/dd/yyyy}", DateTime.Now);
                    txtRangeToTime.Text = string.Format("{0:hh:mm tt}", DateTime.Today);
                }

                //Darken Text Boxes that are PM
                Utility.DisplayTime(txtFixedTime);
                Utility.DisplayTime(txtRangeFromTime);
                Utility.DisplayTime(txtRangeToTime);

                pnlFixedRange.Visible = false;
                pnlFixedExpiration.Visible = false;
                pnlRelative.Visible = false;

                switch (scheduleType)
                {
                    case "Fixed Date/Time":
                        pnlFixedExpiration.Visible = true;
                        break;
                    case "Fixed Date/Time Range":
                        pnlFixedRange.Visible = true;
                        break;
                    case "Relative":
                        pnlRelative.Visible = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTier", "Configuration Tier Slices", ex.Message);
            }
        }

        #region ALL CODE
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                setPermissions();

                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    BindStaticData();
                    LoadCurrentState();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Configuration Tier Slice", ex.Message);
            }
            lblMessage.Text = "";
        }


        #region Saving & Validation
        private bool IsRequired(TextBox one, string Msg)
        {
            if (one.Text == "")
            {
                lblMessage.Text = Msg + " is required";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsValidInt(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }
        private bool IsValidDecimal(TextBox one, string Msg)
        {
            Decimal tmp;
            if (!Decimal.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }
        private bool IsValidDateTime(TextBox one, string Msg)
        {
            DateTime tmp;
            if (!DateTime.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool ValidTier()
        {
            
            return true;
        }

        private DateTime CombineDateAndTime(string Date, string Time)
        {
            DateTime date = Convert.ToDateTime(Date);
            DateTime time = Convert.ToDateTime(Time);
            return new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (_objGroupPermission.EDITPROPCONFIG && ValidTier())
            {
                PointToCash p2cash = new PointToCash();
                p2cash.PointToCashScheduleTypeID = Convert.ToInt64(ddlExpirationMethod.SelectedValue);

                PointToCashFixedSchedule fixedSched = null;
                PointToCashRelativeSchedule relativeSched = null;

                switch (ddlExpirationMethod.SelectedItem.Text)
                {
                    case "Fixed Date/Time":
                        {
                            fixedSched = new PointToCashFixedSchedule();

                            if (IsValidDateTime(txtFixedDate, "Expire Date")) return;
                            if (IsValidDateTime(txtFixedTime, "Expire Time")) return;

                            fixedSched.FromDate = null;
                            fixedSched.ToDate = CombineDateAndTime(txtFixedDate.Text, txtFixedTime.Text);
                        }
                        break;
                    case "Fixed Date/Time Range":
                        {
                            fixedSched = new PointToCashFixedSchedule();

                            if (IsValidDateTime(txtRangeFromDate, "From Date")) return;
                            if (IsValidDateTime(txtRangeFromTime, "From Time")) return;

                            if (IsValidDateTime(txtRangeToDate, "To Date")) return;
                            if (IsValidDateTime(txtRangeToTime, "To Time")) return;

                            fixedSched.FromDate = CombineDateAndTime(txtRangeFromDate.Text, txtRangeFromTime.Text);
                            fixedSched.ToDate = CombineDateAndTime(txtRangeToDate.Text, txtRangeToTime.Text);
                        }
                        break;
                    case "Relative":
                        {
                            relativeSched = new PointToCashRelativeSchedule();

                            if (IsValidInt(txtRelativeTime, "Relative Time")) return;

                            relativeSched.Expire = Convert.ToInt32(txtRelativeTime.Text);
                            relativeSched.ExpirePeriodTypeID = Convert.ToInt64(ddlRelativeTimePeriod.SelectedValue);
                        }
                        break;
                }

                PointToCashDAL p2cashDal = new PointToCashDAL();

                var result = p2cashDal.SavePointToCash(ref p2cash, ref fixedSched, ref relativeSched);

                if (result == null || result.ID == -1)
                {
                    lblMessage.Text = "Error Saving Free Slot Play Expiration";
                }
                else
                {
                    lblMessage.Text = "Free Slot Play Expiration Saved";
                }

                //Reload Data after Save
                BindStaticData();
                LoadCurrentState();
            }
        }
        #endregion

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            LoadCurrentState();
        }

        #endregion

        protected void ddlExpirationMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSavedExpirationDetails(ddlExpirationMethod.SelectedItem.Text);
        }
    }
}