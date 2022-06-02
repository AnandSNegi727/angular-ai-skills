using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
namespace ATI.Loyalty.WebApp
{
    public partial class TierExpirationTestAndSave : System.Web.UI.Page
    {
        #region PUBLIC DECLARATION
        GroupPermissionInfo objGroupPermission;
        TierExpirationRuleInfo objTierExpirationRuleInfo = new TierExpirationRuleInfo();

        #endregion

        #region Event
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }
                    bool ret = setPermissions();
                    BindValues();
                }
                if (Session["TierExpirationObj"] != null)
                {
                    if (chkOk.Checked)
                        imgbtnSave.Visible = true;
                    else
                        imgbtnSave.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "TierExpirationTestAndSave", ex.Message);
            }
        }


        protected void imgbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                //EnableDisable(false);
                lblchkOk.Visible = false;
                chkOk.Visible = false;
                imgbtnStop.Visible = true;
                imgbtnSave.Visible = false;
                imgbtnCancel.Enabled = false;
                hdnSave.Value = "0";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "doTimer();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imgbtnSave_Click", "Tier Expiration Test And Save", ex.Message);
            }
        }

        protected void imgbtnStop_Click(object sender, EventArgs e)
        {
            try
            {
                imgbtnStop.Visible = false;
                imgbtnSave.Visible = true;
                imgbtnCancel.Enabled = true;
                hdnSave.Value = "1";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "imgbtnStop_Click", "DisableTimer();", true);
                lblchkOk.Visible = true;
                chkOk.Visible = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imgbtnStop_Click", "Tier Expiration Test And Save", ex.Message);
            }
        }

        protected void imgbtnRetry_Click(object sender, EventArgs e)
        {
            try
            {
                lblchkOk.Visible = false;
                chkOk.Visible = false;
                imgbtnStop.Visible = true;
                imgbtnSave.Visible = false;
                imgbtnRetry.Visible = false;
                imgbtnCancel.Enabled = false;
                hdnSave.Value = "0";
                lblMessage.Text = string.Empty;
                tdDisplay.BgColor = "";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "doTimer();", true);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imgbtnRetry_Click", "Tier Expiration Test And Save", ex.Message);
            }
        }
        protected void chkOk_CheckedChanged(object sender, EventArgs e)
        {
            string strMessage = string.Empty;
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (!setPermissions())
                {
                    return;
                }
                strMessage = TierExpirationValidate();
                if (chkOk.Checked)
                {
                    if (Session["TierExpirationObj"] != null)
                    {
                        if (string.IsNullOrEmpty(strMessage))
                            imgbtnSave.Visible = true;
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "ChkOk", "PumaMessage('" + strMessage + "','Tier Expiration Mandatory Fields');", true);
                            imgbtnSave.Visible = false;
                            chkOk.Checked = false;
                        }
                    }
                }
                else
                    imgbtnSave.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("chkOk_CheckedChanged", "Tier Expiration Test And Save", ex.Message);
            }
        }
        protected void hdnLnk_Click(object sender, EventArgs e)
        {
            if (hdnSave.Value == "0")
            {
                Save();
                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Save", "_onunload();", true);
            }
        }
        #endregion

        #region User Define Function
        /// <summary>
        /// Function to validate data
        /// </summary>
        /// <returns></returns>
        private string TierExpirationValidate()
        {
            string strMessage = string.Empty;
            try
            {
                if (Session["TierExpirationObj"] != null)
                {
                    //objTierExpirationRuleInfo = (TierExpirationRuleInfo)Session["TierExpirationObj"];
                    //if (string.IsNullOrEmpty(objTierExpirationRuleInfo.ExpirationRuleName))
                    //    strMessage = strMessage + "Expiration Rule Name";

                    //if (objTierExpirationRuleInfo.ExpireMethodID == 0)
                    //    strMessage = strMessage + "<br/>Expire Method";

                    //if (objTierExpirationRuleInfo.BucketID == 0)
                    //    strMessage = strMessage + "<br/>Bucket";

                    //if (objTierExpirationRuleInfo.ScheduleTimePeriodValue == 0)
                    //    strMessage = strMessage + "<br/>Schedule Time Period";

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("TierExpirationValidate", "Tier Expiration Test And Save", ex.Message);
            }
            return strMessage;
        }

        /// <summary>
        /// Function to check the permission is enable or not
        /// </summary>
        /// <returns>true/false</returns>
        private bool setPermissions()
        {
            if (!objGroupPermission.EDITTIEREXPIRATIONRULES)
            {
                imgbtnSave.Visible = false;
            }
            return objGroupPermission.EDITTIEREXPIRATIONRULES;

        }
        /// <summary>
        /// Inserts / Updates into Tier Expiration to Database
        /// </summary>

        private void Save()
        {
            string UserName = string.Empty;
            TierExpirationTestManager objTierExpirationTestManager = new TierExpirationTestManager();
            try
            {

                SessionInfo objgetSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] != null)
                {
                    objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
                    UserName = objgetSessionInfo.LoginName;
                }
                //bool bSwitch = false;

                if (Session["TierExpirationObj"] != null)
                {
                    objTierExpirationRuleInfo = (TierExpirationRuleInfo)Session["TierExpirationObj"];
                    objTierExpirationRuleInfo.CreatedBy = UserName;
                    if (chkActive.Checked)
                        objTierExpirationRuleInfo.Active = true;
                    else
                        objTierExpirationRuleInfo.Active = false;

                    if (objTierExpirationTestManager.InsertTierExpirationRules(objTierExpirationRuleInfo))
                    {
                        Session["TierExpirationObj"] = null;
                        imgbtnSave.Visible = false;
                        imgbtnStop.Visible = false;
                        imgbtnRetry.Visible = false;
                        tdDisplay.BgColor = "#009900";
                        chkOk.Visible = false;
                        lblMessage.Visible = true;
                        lblMessage.Text = "<strong>Save<br />Successful</strong>";
                        lblchkOk.Visible = false;
                        ClearValues();
                    }
                    else
                    {
                        tdDisplay.BgColor = "#FFFF00";
                        chkOk.Visible = false;
                        lblMessage.Visible = true;
                        lblMessage.Text = "<strong>Save<br />Failed</strong>";
                        imgbtnSave.Visible = false;
                        imgbtnRetry.Visible = true;
                        lblchkOk.Visible = false;
                        imgbtnStop.Visible = false;

                    }
                }
                imgbtnCancel.Enabled = true;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save()", "Tier Expiration Test And Save", ex.Message);
            }
        }
        /// <summary>
        /// Function to clear the values of the field
        /// </summary>
        private void ClearValues()
        {
            try
            {
                chkOk.Checked = false;
                //ltrBME.Text = string.Empty;
                ltrScheduleValue.Text = string.Empty;
                ltrSchedule.Text = string.Empty;
                ltrScheduleTime.Text = string.Empty;
                ltrSkipMon.Text = string.Empty;
                ltrSkipTue.Text = string.Empty;
                ltrSkipWen.Text = string.Empty;
                ltrSkipThur.Text = string.Empty;
                ltrSkipFri.Text = string.Empty;
                ltrSkipSat.Text = string.Empty;
                ltrSkipSun.Text = string.Empty;
                ltrExpTime.Text = string.Empty;
                ltrExpDate.Text = string.Empty;
                chkActive.Checked = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ClearValues()", "Tier Expiration Test And Save", ex.Message);
            }
        }
        //Function to Populate the values
        private void BindValues()
        {
            DateTime DtExpiration = new DateTime();
            string strRuleTranscationids = string.Empty;
            string strHour = string.Empty;
            string strMinute = string.Empty;
            int iHour = Int32.MinValue;
            try
            {
                if (Session["TierExpirationObj"] != null)
                {
                    objTierExpirationRuleInfo = (TierExpirationRuleInfo)Session["TierExpirationObj"];

                    //if (objTierExpirationRuleInfo.ExBeginning == true)
                    //    ltrBME.Text = "beginning";
                    //else if (objTierExpirationRuleInfo.ExMiddle == true)
                    //    ltrBME.Text = "middle";
                    //else if (objTierExpirationRuleInfo.ExEnd == true)
                    //    ltrBME.Text = "end";
                    //else
                    //    ltrBME.Text = string.Empty;

                    ltrScheduleValue.Text = Convert.ToString(objTierExpirationRuleInfo.ScheduleTimePeriodValue);
                    ltrSchedule.Text = Convert.ToString(objTierExpirationRuleInfo.ScheduleTimePeriodName);
                    if (objTierExpirationRuleInfo.ScheduleStartTime != 0)
                    {
                        if (objTierExpirationRuleInfo.ScheduleStartTime.ToString().Length == 1)
                        {
                            strHour = objTierExpirationRuleInfo.ScheduleStartTime.ToString();
                            ltrScheduleTime.Text = "00:0" + strHour + "&nbsp;AM";
                        }
                        else if (objTierExpirationRuleInfo.ScheduleStartTime.ToString().Length == 2)
                        {
                            strHour = objTierExpirationRuleInfo.ScheduleStartTime.ToString();
                            ltrScheduleTime.Text = "00:" + strHour + "&nbsp;AM";
                        }
                        else if (objTierExpirationRuleInfo.ScheduleStartTime.ToString().Length == 3)
                        {
                            strHour = objTierExpirationRuleInfo.ScheduleStartTime.ToString().Substring(0, 1);
                            ltrScheduleTime.Text = "0" + strHour + ":" + objTierExpirationRuleInfo.ScheduleStartTime.ToString().Substring(1, 2) + "&nbsp;AM";

                        }
                        else
                        {
                            strHour = objTierExpirationRuleInfo.ScheduleStartTime.ToString().Substring(0, 2);
                            if (Convert.ToInt32(strHour) > 12)
                            {
                                iHour = Convert.ToInt32(strHour) - 12;
                                ltrScheduleTime.Text = Convert.ToString(iHour) + ":" + objTierExpirationRuleInfo.ScheduleStartTime.ToString().Substring(2, 2) + "&nbsp;PM";
                            }
                            else
                            {
                                ltrScheduleTime.Text = strHour + ":" + objTierExpirationRuleInfo.ScheduleStartTime.ToString().Substring(2, 2) + "&nbsp;AM";
                            }

                        }
                    }
                    else
                        ltrScheduleTime.Text = "12:00 AM";
                    if (objTierExpirationRuleInfo.SkipMonday == true)
                        ltrSkipMon.Text = "Monday,";
                    if (objTierExpirationRuleInfo.SkipTuesday == true)
                        ltrSkipTue.Text = "Tuesday,";
                    if (objTierExpirationRuleInfo.SkipWednesday == true)
                        ltrSkipWen.Text = "Wednesday,";
                    if (objTierExpirationRuleInfo.SkipThursday == true)
                        ltrSkipThur.Text = "Thursday,";
                    if (objTierExpirationRuleInfo.SkipFriday == true)
                        ltrSkipFri.Text = "Friday,";
                    if (objTierExpirationRuleInfo.SkipSaturday == true)
                        ltrSkipSat.Text = "Saturday,";
                    if (objTierExpirationRuleInfo.SkipSunday == true)
                        ltrSkipSun.Text = "Sunday,";
                    string strExpirationDate = ExpirationDate(objTierExpirationRuleInfo);
                    if (strExpirationDate != string.Empty)
                    {
                        DtExpiration = Convert.ToDateTime(strExpirationDate);
                        ltrExpDate.Text = DtExpiration.ToLongDateString();
                        ltrExpTime.Text = DtExpiration.ToLongTimeString();
                    }


                    if (objTierExpirationRuleInfo.Active == true)
                        chkActive.Checked = true;
                    else
                        chkActive.Checked = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindValues", "Tier Expiration Test And Save", ex.Message);
            }
        }
        /// <summary>
        /// Function to Pick the TimePeriod Name From the Period Id for display purpose
        /// </summary>
        /// <param name="RangeTimePeriodID"></param>
        /// <returns>PeriodName as string</returns>
        private string GetRangePeriodString(int RangeTimePeriodID)
        {
            string strValue = string.Empty;
            try
            {

                switch (RangeTimePeriodID)
                {
                    case 1: strValue = "Days";
                        break;
                    case 2: strValue = "Weeks";
                        break;
                    case 3: strValue = "Months";
                        break;
                    case 4: strValue = "Quarters";
                        break;
                    case 5: strValue = "Years";
                        break;
                    case 6: strValue = "Lifetime";
                        break;
                }
                return strValue;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRangePeriodString", "Tier Expiration Test And Save", ex.Message);
            }
            return strValue;

        }
        /// <summary>
        /// Function to Pick the TimePeriod  From the Period Id for display purpose
        /// </summary>
        /// <param name="RangeTimePeriodID"></param>
        /// <returns>TimePeriod as string</returns>
        private string GetPeriodShort(int RangeTimePeriodID)
        {
            string strValue = string.Empty;
            try
            {

                switch (RangeTimePeriodID)
                {
                    case 1: strValue = "DD";
                        break;
                    case 2: strValue = "MM";
                        break;
                    case 3: strValue = "QT";
                        break;
                    case 4: strValue = "YY";
                        break;
                    case 5: strValue = "WK";
                        break;
                    case 6: strValue = "LT";
                        break;
                    default: strValue = "NA";
                        break;
                }
                return strValue;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPeriodShort", "Tier Expiration Test And Save", ex.Message);
            }
            return strValue;

        }
        /// <summary>
        /// Function to find the Expiration Date and Time
        /// </summary>
        /// <param name="objTierExpirationRuleInfo"></param>
        /// <returns></returns>
        private string ExpirationDate(TierExpirationRuleInfo objTierExpirationRuleInfo)
        {
            ExpirationRuleTestManager ExpirationRuleTestManager = new ExpirationRuleTestManager();
            string strExpirationDate = string.Empty;
            DataSet dsRetrieve = new DataSet();
            try
            {
                if (Session["TierExpirationObj"] != null)
                {
                    objTierExpirationRuleInfo = (TierExpirationRuleInfo)Session["TierExpirationObj"];
                    //dsRetrieve = ExpirationRuleTestManager.GetExpirationDate(Convert.ToString(GetPeriodShort(Convert.ToInt32(objTierExpirationRuleInfo.ScheduleTimePeriodID))), Convert.ToInt64(objTierExpirationRuleInfo.ScheduleTimePeriodValue), Convert.ToInt64(objTierExpirationRuleInfo.ScheduleStartTime), Convert.ToBoolean(objTierExpirationRuleInfo.ExBeginning), Convert.ToBoolean(objTierExpirationRuleInfo.ExMiddle), Convert.ToBoolean(objTierExpirationRuleInfo.ExEnd));
                    dsRetrieve = ExpirationRuleTestManager.GetExpirationDate(Convert.ToInt64(objTierExpirationRuleInfo.ScheduleTimePeriodID), Convert.ToInt64(objTierExpirationRuleInfo.ScheduleTimePeriodValue), Convert.ToInt64(objTierExpirationRuleInfo.ScheduleStartTime), false, false, true, objTierExpirationRuleInfo.SkipSunday, objTierExpirationRuleInfo.SkipMonday, objTierExpirationRuleInfo.SkipTuesday, objTierExpirationRuleInfo.SkipWednesday, objTierExpirationRuleInfo.SkipThursday, objTierExpirationRuleInfo.SkipFriday, objTierExpirationRuleInfo.SkipSaturday);
                    if (dsRetrieve.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in dsRetrieve.Tables[0].Rows)
                        {
                            strExpirationDate = Convert.ToString(row["ExpirationDate"]);
                        }
                    }
                    return strExpirationDate;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ExpirationDate", "Tier Expiration Test And Save", ex.Message);
            }
            return strExpirationDate;
        }

        #endregion
    }
}
