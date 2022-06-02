using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp
{
    public partial class TierExpirationRuleRules : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["PlayerId"] = null;
                ExpirationRulesDAL ObjExpiration = new ExpirationRulesDAL();
                try
                {
                    DataSet ds = ObjExpiration.GetDateTypeInfo();
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {

                            ddlFrequencyTime.DataSource = ds.Tables[0];
                            ddlFrequencyTime.DataValueField = "DateTypeID";
                            ddlFrequencyTime.DataTextField = "DateTypeDesc";
                            ddlFrequencyTime.DataBind();

                            DataView dv = ds.Tables[0].DefaultView;
                            dv.RowFilter = "DateType <> 'Years'";
                            ddlSchedule.DataSource = dv;
                            ddlSchedule.DataValueField = "DateTypeID";
                            ddlSchedule.DataTextField = "DateTypeDesc";
                            ddlSchedule.DataBind();
                        }
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("Page_Load", "TierExpirationRuleRules", ex.Message);
                }
                if (Session["TierExpirationObj"] != null)
                {
                    PopulateExpirationRules();
                }
            }
        }

        protected void BtnNext_Click(object sender, EventArgs e)
        {
            if (Session["TierExpirationObj"] != null)
            {
                try
                {
                    TierExpirationRuleInfo ExpirationRuleObj = (TierExpirationRuleInfo)Session["TierExpirationObj"]; //new ExpirationRuleInfo();
                    if (!string.IsNullOrEmpty(txtFrequency.Text) && !string.IsNullOrEmpty(txtSchedule.Text)
                        && txtScheduleStartTime.Text != "  :    M" )
                    {
                               

                                ExpirationRuleObj.FrequencyTimePeriodID = Convert.ToInt64(ddlFrequencyTime.SelectedValue);
                                ExpirationRuleObj.FrequencyTimePeriodValue = CheckNull(txtFrequency); //Convert.ToInt32(txtFrequency.Text);
                                ExpirationRuleObj.ExEnd = true;
                                

                                ExpirationRuleObj.ScheduleTimePeriodID = Convert.ToInt64(ddlSchedule.SelectedValue);
                                ExpirationRuleObj.ScheduleTimePeriodValue = CheckNull(txtSchedule); //Convert.ToInt32(txtSchedule.Text);
                                ExpirationRuleObj.ScheduleTimePeriodName = ddlSchedule.SelectedItem.Text;
                                if (txtScheduleStartTime.Text != "  :    M")
                                {
                                    string strHour = txtScheduleStartTime.Text.Substring(0, 2).Trim();
                                    string strMinute = txtScheduleStartTime.Text.Substring(3, 2).Trim();
                                    string timemode = txtScheduleStartTime.Text.Substring(6, 2).Trim();
                                    int int_Actualhour = 0;
                                    if (timemode.ToUpper() == "PM")
                                    {
                                        if (strHour != "12")
                                        {
                                            int_Actualhour = Convert.ToInt32(strHour) + 12;
                                            strHour = Convert.ToString(int_Actualhour);
                                        }
                                        strHour = strHour + strMinute;
                                    }
                                    else
                                    {
                                        if (strHour == "12")
                                            strHour = "00";

                                        strHour = strHour + strMinute;
                                    }
                                    ExpirationRuleObj.ScheduleStartTime = Convert.ToInt32(strHour);
                                }
                                int k = 0;
                                for (int i = 0; i < ChkSkiplst.Items.Count; i++)
                                {
                                    if (ChkSkiplst.Items[i].Selected)
                                    {
                                        switch (ChkSkiplst.Items[i].Text)
                                        {
                                            case "Monday":
                                                ExpirationRuleObj.SkipMonday = true;
                                                break;
                                            case "Tuesday":
                                                ExpirationRuleObj.SkipTuesday = true;
                                                break;
                                            case "Wednesday":
                                                ExpirationRuleObj.SkipWednesday = true;
                                                break;
                                            case "Thursday":
                                                ExpirationRuleObj.SkipThursday = true;
                                                break;
                                            case "Friday":
                                                ExpirationRuleObj.SkipFriday = true;
                                                break;
                                            case "Saturday":
                                                ExpirationRuleObj.SkipSaturday = true;
                                                break;
                                            case "Sunday":
                                                ExpirationRuleObj.SkipSunday = true;
                                                break;
                                        }
                                        k++;
                                    }
                                    else
                                    {
                                        switch (ChkSkiplst.Items[i].Text)
                                        {
                                            case "Monday":
                                                ExpirationRuleObj.SkipMonday = false;
                                                break;
                                            case "Tuesday":
                                                ExpirationRuleObj.SkipTuesday = false;
                                                break;
                                            case "Wednesday":
                                                ExpirationRuleObj.SkipWednesday = false;
                                                break;
                                            case "Thursday":
                                                ExpirationRuleObj.SkipThursday = false;
                                                break;
                                            case "Friday":
                                                ExpirationRuleObj.SkipFriday = false;
                                                break;
                                            case "Saturday":
                                                ExpirationRuleObj.SkipSaturday = false;
                                                break;
                                            case "Sunday":
                                                ExpirationRuleObj.SkipSunday = false;
                                                break;
                                        }
                                    }
                                }
                                if (k == 7)
                                {
                                    ExpirationRuleObj.SkipMonday = false;
                                    ExpirationRuleObj.SkipTuesday = false;
                                    ExpirationRuleObj.SkipWednesday = false;
                                    ExpirationRuleObj.SkipThursday = false;
                                    ExpirationRuleObj.SkipFriday = false;
                                    ExpirationRuleObj.SkipSaturday = false;
                                    ExpirationRuleObj.SkipSunday = false;
                                }
                                Session["TierExpirationObj"] = ExpirationRuleObj;
                    }

                    ScriptManager.RegisterStartupScript(this, typeof(string), "PageTransfer", "ValidateRules();", true);
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("BtnNext_Click", "TierExpirationRuleRules", ex.Message);
                }
            }
        }

        #region Populate Expiration Rule Attributes from session during page load
        private int CheckNull(TextBox txtval)
        {
            int intVal = 0;
            try
            {
                if (txtval.Text != "")
                    intVal = Convert.ToInt32(txtval.Text);
                return intVal;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckNull", "TierExpirationRuleRules", ex.Message);
                return intVal;
            }
        }

        public void PopulateExpirationRules()
        {
            try
            {
                TierExpirationRuleInfo objTierExpRuleInfo = new TierExpirationRuleInfo();
                objTierExpRuleInfo = (TierExpirationRuleInfo)Session["TierExpirationObj"];

                if (objTierExpRuleInfo.FrequencyTimePeriodValue != 0)
                {
                    if (objTierExpRuleInfo.FrequencyTimePeriodID != Int64.MinValue)
                        ddlFrequencyTime.SelectedValue = Convert.ToString(objTierExpRuleInfo.FrequencyTimePeriodID);
                    txtFrequency.Text = Convert.ToString(objTierExpRuleInfo.FrequencyTimePeriodValue);
                }

                if (objTierExpRuleInfo.ScheduleTimePeriodValue != 0)
                {
                    if (objTierExpRuleInfo.ScheduleTimePeriodID != Int64.MinValue)
                        ddlSchedule.SelectedValue = Convert.ToString(objTierExpRuleInfo.ScheduleTimePeriodID);
                    txtSchedule.Text = Convert.ToString(objTierExpRuleInfo.ScheduleTimePeriodValue);
                }

                if (objTierExpRuleInfo.ScheduleStartTime != Int32.MinValue)
                {
                    int nLength = Convert.ToString(objTierExpRuleInfo.ScheduleStartTime).Trim().Length;
                    string strhh = "";
                    string strmm = "";
                    int int_Actualhour = 0;
                    switch (nLength)
                    {
                        case 4:
                            strhh = Convert.ToString(objTierExpRuleInfo.ScheduleStartTime).Substring(0, 2);
                            strmm = Convert.ToString(objTierExpRuleInfo.ScheduleStartTime).Substring(2, 2);
                            if (Convert.ToInt32(strhh) < 12)
                                strhh = strhh + ":" + strmm + " " + "AM";
                            else if (Convert.ToInt32(strhh) > 12)
                            {
                                int_Actualhour = Convert.ToInt32(strhh) - 12;
                                if (int_Actualhour > 9)
                                    strhh = Convert.ToString(int_Actualhour) + ":" + strmm + " " + "PM";
                                else
                                    strhh = "0" + Convert.ToString(int_Actualhour) + ":" + strmm + " " + "PM";
                            }
                            else
                                strhh = strhh + ":" + strmm + " " + "PM";
                            break;
                        case 3:
                            strhh = Convert.ToString(objTierExpRuleInfo.ScheduleStartTime).Substring(0, 1);
                            strmm = Convert.ToString(objTierExpRuleInfo.ScheduleStartTime).Substring(1, 2);
                            strhh = "0" + strhh + ":" + strmm + " " + "AM";
                            break;
                        case 2:
                            strhh = "12" + ":" + Convert.ToString(objTierExpRuleInfo.ScheduleStartTime) + " " + "AM";
                            break;
                        case 1:
                            strmm = Convert.ToString(objTierExpRuleInfo.ScheduleStartTime);
                            strhh = "12" + ":" + "0" + strmm + " " + "AM";
                            break;
                    }
                    txtScheduleStartTime.Text = strhh;
                }

                for (int i = 0; i < ChkSkiplst.Items.Count; i++)
                {
                    switch (i)
                    {
                        case 0:
                            if (objTierExpRuleInfo.SkipMonday)
                                ChkSkiplst.Items[0].Selected = true;
                            break;
                        case 1:
                            if (objTierExpRuleInfo.SkipTuesday)
                                ChkSkiplst.Items[1].Selected = true;
                            break;
                        case 2:
                            if (objTierExpRuleInfo.SkipWednesday)
                                ChkSkiplst.Items[2].Selected = true;
                            break;
                        case 3:
                            if (objTierExpRuleInfo.SkipThursday)
                                ChkSkiplst.Items[3].Selected = true;
                            break;
                        case 4:
                            if (objTierExpRuleInfo.SkipFriday)
                                ChkSkiplst.Items[4].Selected = true;
                            break;
                        case 5:
                            if (objTierExpRuleInfo.SkipSaturday)
                                ChkSkiplst.Items[5].Selected = true;
                            break;
                        case 6:
                            if (objTierExpRuleInfo.SkipSunday)
                                ChkSkiplst.Items[6].Selected = true;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PopulateExpirationRules", "TierExpirationRuleRules", ex.Message);
            }

        }
        #endregion

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
