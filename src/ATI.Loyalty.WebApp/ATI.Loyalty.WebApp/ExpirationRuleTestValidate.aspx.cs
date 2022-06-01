using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using ATI.Loyalty.Common.Shared.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class ExpirationRuleTestValidate : System.Web.UI.Page
    {
        #region PUBLIC DECLARATION

        GroupPermissionInfo objGroupPermission;
        ExpirationRuleInfo objExpirationRuleInfo = new ExpirationRuleInfo();

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindValues();
                }
                if (Session["ExpirationRuleObj"] != null)
                {
                    if (chkOk1.Checked && chkOk2.Checked)
                        btnSave.Visible = true;
                    else
                        btnSave.Visible = false;
                }
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                bool ret = setPermissions();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Expiration Rules Test and Validate", ex.Message);
            }
        }

        #region User Define Function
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
                if (Session["ExpirationRuleObj"] != null)
                {
                    objExpirationRuleInfo = (ExpirationRuleInfo)Session["ExpirationRuleObj"];
                    ltrTierPointingErng.Text = Convert.ToString(objExpirationRuleInfo.ExpirationRuleName);
                    ltrRangeNum.Text = Convert.ToString(objExpirationRuleInfo.RangeTimePeriodValue);
                    ltrRangePeriod.Text = Convert.ToString(objExpirationRuleInfo.RangeTimePeriodName);
                    if (objExpirationRuleInfo.ScheduleBeginning == true)
                        ltrBME.Text = "beginning";
                    else if (objExpirationRuleInfo.ScheduleMiddle == true)
                        ltrBME.Text = "middle";
                    else if (objExpirationRuleInfo.ScheduleEnd == true)
                        ltrBME.Text = "end";
                    else
                        ltrBME.Text = string.Empty;

                    ltrSchNum.Text = Convert.ToString(objExpirationRuleInfo.ScheduleTimePeriodValue);
                    ltrSchPeriod.Text = Convert.ToString(objExpirationRuleInfo.ScheduleTimePeriodName);
                    if (objExpirationRuleInfo.ScheduleStartTime != 0)
                    {
                        if (objExpirationRuleInfo.ScheduleStartTime.ToString().Length == 1)
                        {
                            strHour = objExpirationRuleInfo.ScheduleStartTime.ToString();
                            ltrTime.Text = "00:0" + strHour + "&nbsp;AM";
                        }
                        else if (objExpirationRuleInfo.ScheduleStartTime.ToString().Length == 2)
                        {
                            strHour = objExpirationRuleInfo.ScheduleStartTime.ToString();
                            ltrTime.Text = "00:" + strHour + "&nbsp;AM";
                        }
                        else if (objExpirationRuleInfo.ScheduleStartTime.ToString().Length == 3)
                        {
                            strHour = objExpirationRuleInfo.ScheduleStartTime.ToString().Substring(0, 1);
                            ltrTime.Text = "0" + strHour + ":" + objExpirationRuleInfo.ScheduleStartTime.ToString().Substring(1, 2) + "&nbsp;AM";

                        }
                        else
                        {
                            strHour = objExpirationRuleInfo.ScheduleStartTime.ToString().Substring(0, 2);
                            if (Convert.ToInt32(strHour) > 12)
                            {
                                iHour = Convert.ToInt32(strHour) - 12;
                                ltrTime.Text = Convert.ToString(iHour) + ":" + objExpirationRuleInfo.ScheduleStartTime.ToString().Substring(2, 2) + "&nbsp;PM";
                            }
                            else
                            {
                                ltrTime.Text = strHour + ":" + objExpirationRuleInfo.ScheduleStartTime.ToString().Substring(2, 2) + "&nbsp;AM";
                            }

                        }
                    }
                    else
                        ltrTime.Text = "12:00 AM";
                    if (objExpirationRuleInfo.SkipMonday == true)
                        ltrSkipMon.Text = "Monday,";
                    if (objExpirationRuleInfo.SkipTuesday == true)
                        ltrSkipTue.Text = "Tuesday,";
                    if (objExpirationRuleInfo.SkipWednesday == true)
                        ltrSkipWen.Text = "Wednesday,";
                    if (objExpirationRuleInfo.SkipThursday == true)
                        ltrSkipThur.Text = "Thursday,";
                    if (objExpirationRuleInfo.SkipFriday == true)
                        ltrSkipFri.Text = "Friday,";
                    if (objExpirationRuleInfo.SkipSaturday == true)
                        ltrSkipSat.Text = "Saturday,";
                    if (objExpirationRuleInfo.SkipSunday == true)
                        ltrSkipSun.Text = "Sunday,";
                    string strExpirationDate = ExpirationDate(objExpirationRuleInfo);
                    if (strExpirationDate != string.Empty)
                    {
                        DtExpiration = Convert.ToDateTime(strExpirationDate);
                        ltrExpDate.Text = DtExpiration.ToLongDateString();
                        ltrExpTime.Text = DtExpiration.ToLongTimeString();
                    }

                    List<ExpirationRuleTransactionTypeInfo> lstTranctionTypeInfo = objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo;
                    if (lstTranctionTypeInfo != null)
                    {
                        for (int i = 0; i < objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo.Count; i++)
                        {
                            strRuleTranscationids = strRuleTranscationids + lstTranctionTypeInfo[i].TransactionIDAndName + "<br/>";
                        }
                    }
                    ltrTranInfoItems.Text = strRuleTranscationids;
                    //lstTaransType.DataSource = lstTranctionTypeInfo;
                    //lstTaransType.DataTextField = "TransactionIDAndName";
                    //lstTaransType.DataValueField = "TransactionTypeID";
                    //lstTaransType.DataBind();

                    if (objExpirationRuleInfo.Active == true)
                        chkActive.Checked = true;
                    else
                        chkActive.Checked = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindValues", "Expiration Rule Test Validate", ex.Message);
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
                    case 2: strValue = "Months";
                        break;
                    case 3: strValue = "Quarters";
                        break;
                    case 4: strValue = "Years";
                        break;
                    case 5: strValue = "Weeks";
                        break;
                    case 6: strValue = "Lifetime";
                        break;
                }
                return strValue;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRangePeriodString", "Expiration Rule Test Validate", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("GetPeriodShort", "Expiration Rule Test Validate", ex.Message);
            }
            return strValue;

        }
        /// <summary>
        /// Function to find the Expiration Date and Time
        /// </summary>
        /// <param name="objExpirationRuleInfo"></param>
        /// <returns></returns>
        private string ExpirationDate(ExpirationRuleInfo objExpirationRuleInfo)
        {
            ExpirationRuleTestManager ExpirationRuleTestManager = new ExpirationRuleTestManager();
            string strExpirationDate = string.Empty;
            DataSet dsRetrieve = new DataSet();
            try
            {
                if (Session["ExpirationRuleObj"] != null)
                {
                    objExpirationRuleInfo = (ExpirationRuleInfo)Session["ExpirationRuleObj"];
                    //dsRetrieve = ExpirationRuleTestManager.GetExpirationDate(Convert.ToString(GetPeriodShort(Convert.ToInt32(objExpirationRuleInfo.ScheduleTimePeriodID))), Convert.ToInt64(objExpirationRuleInfo.ScheduleTimePeriodValue), Convert.ToInt64(objExpirationRuleInfo.ScheduleStartTime), Convert.ToBoolean(objExpirationRuleInfo.ScheduleBeginning), Convert.ToBoolean(objExpirationRuleInfo.ScheduleMiddle), Convert.ToBoolean(objExpirationRuleInfo.ScheduleEnd));
                    dsRetrieve = ExpirationRuleTestManager.GetExpirationDate(Convert.ToInt64(objExpirationRuleInfo.ScheduleTimePeriodID), Convert.ToInt64(objExpirationRuleInfo.ScheduleTimePeriodValue), Convert.ToInt64(objExpirationRuleInfo.ScheduleStartTime), false, false, true, objExpirationRuleInfo.SkipSunday, objExpirationRuleInfo.SkipMonday, objExpirationRuleInfo.SkipTuesday, objExpirationRuleInfo.SkipWednesday, objExpirationRuleInfo.SkipThursday, objExpirationRuleInfo.SkipFriday, objExpirationRuleInfo.SkipSaturday);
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
                ErrorLoggerDAL.ErrorLog("ExpirationDate", "Expiration Rule Test Validate", ex.Message);
            }
            return strExpirationDate;
        }
        /// <summary>
        /// Function to validate data
        /// </summary>
        /// <returns></returns>
        private string ExpirationValidation()
        {
            string strMessage = string.Empty;
            try
            {
                if (Session["ExpirationRuleObj"] != null)
                {
                    objExpirationRuleInfo = (ExpirationRuleInfo)Session["ExpirationRuleObj"];
                    if (string.IsNullOrEmpty(objExpirationRuleInfo.ExpirationRuleName))
                        strMessage = strMessage + "Expiration Rule Name";

                    if (objExpirationRuleInfo.ExpireMethodID == 0)
                        strMessage = strMessage + "<br/>Expire Method";

                    if (objExpirationRuleInfo.BucketID == 0)
                        strMessage = strMessage + "<br/>Bucket";

                    if (objExpirationRuleInfo.ScheduleTimePeriodValue == 0)
                        strMessage = strMessage + "<br/>Schedule Time Period";

                    //if (objExpirationRuleInfo.ScheduleStartTime == 0)
                    //    strMessage = strMessage + "<br/>Schedule Start Time";

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ExpirationValidation", "Expiration Rule Test Validate", ex.Message);
            }
            return strMessage;
        }
        public void ClearValues()
        {
            try
            {
                chkOk1.Checked = false;
                chkOk2.Checked = false;
                ltrTierPointingErng.Text = string.Empty;
                ltrRangeNum.Text = string.Empty;
                ltrRangePeriod.Text = string.Empty;
                ltrBME.Text = string.Empty;
                ltrSchNum.Text = string.Empty;
                ltrSchPeriod.Text = string.Empty;
                ltrTime.Text = string.Empty;
                ltrSkipMon.Text = string.Empty;
                ltrSkipTue.Text = string.Empty;
                ltrSkipWen.Text = string.Empty;
                ltrSkipThur.Text = string.Empty;
                ltrSkipFri.Text = string.Empty;
                ltrSkipSat.Text = string.Empty;
                ltrSkipSun.Text = string.Empty;
                ltrExpDate.Text = string.Empty;
                ltrExpTime.Text = string.Empty;
                chkActive.Checked = false;
                btnSave.Visible = false;
                ltrTranInfoItems.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ClearValues", "Expiration Rule Test Validate", ex.Message);
            }
        }
        #endregion

        #region Events

        protected void btnSave_Click(object sender, ImageClickEventArgs e)
        {
            string UserName = string.Empty;
            ExpirationRuleTestManager objExpirationRuleTestManager = new ExpirationRuleTestManager();
            try
            {
                SessionInfo objgetSessionInfo = new SessionInfo();
                objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
                UserName = objgetSessionInfo.LoginName;

                if (Session["ExpirationRuleObj"] != null)
                {
                    objExpirationRuleInfo = (ExpirationRuleInfo)Session["ExpirationRuleObj"];
                    objExpirationRuleInfo.CreatedBy = UserName;
                    if (chkActive.Checked)
                        objExpirationRuleInfo.Active = true;
                    else
                        objExpirationRuleInfo.Active = false;
                    objExpirationRuleTestManager.InsertExpirationRules(objExpirationRuleInfo);
                    Session.Remove("ExpirationRuleObj");
                    ClearValues();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "Expiration Rule Test Validate", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, ImageClickEventArgs e)
        {
            //Session.Remove("ExpirationRuleObj");
        }

        protected void chkOk2_CheckedChanged(object sender, EventArgs e)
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
                strMessage = ExpirationValidation();
                if (chkOk1.Checked && chkOk2.Checked)
                {
                    if (Session["ExpirationRuleObj"] != null)
                    {
                        if (string.IsNullOrEmpty(strMessage))
                            btnSave.Visible = true;
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "ERTV1", "PumaMessage('" + strMessage + "','Expiration Rule Mandatory Fields');", true);
                            btnSave.Visible = false;
                            chkOk2.Checked = false;
                        }
                    }
                }
                else
                    btnSave.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("chkOk2_CheckedChanged", "Expiration Rule Test Validate", ex.Message);
            }
        }

        protected void chkOk1_CheckedChanged(object sender, EventArgs e)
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
                strMessage = ExpirationValidation();
                if (chkOk1.Checked && chkOk2.Checked)
                {
                    if (Session["ExpirationRuleObj"] != null)
                    {
                        if (string.IsNullOrEmpty(strMessage))
                            btnSave.Visible = true;
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "ERTV", "PumaMessage('" + strMessage + "','Expiration Rule Mandatory Fields');", true);
                            btnSave.Visible = false;
                            chkOk1.Checked = false;
                        }
                    }
                }
                else
                    btnSave.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("chkOk1_CheckedChanged", "Expiration Rule Test Validate", ex.Message);
            }
        }
        #endregion


        #region SET PERMISSIONS

        private bool setPermissions()
        {
            if (!objGroupPermission.EDITEXPIRATIONRULES)
            {
                btnSave.Visible = false;
            }
            return objGroupPermission.EDITEXPIRATIONRULES;
            //if (!objGroupPermission.ADDEXPIRATIONRULES)
            //{
            //    btnSave.Visible = false;
            //}
        }

        #endregion
    }
}
