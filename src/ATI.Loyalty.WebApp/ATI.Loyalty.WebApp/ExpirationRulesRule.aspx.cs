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
using ATI.Loyalty.Common.Shared.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class ExpirationRulesRule : System.Web.UI.Page
    {
        #region Events

        #region 
        /// <summary>
        /// In page load populate the dropdown lists of Range,Frequency,Schedule
        /// if session is not null populate rules attributes from session to controls
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
          
                ExpirationRulesDAL ObjExpiration = new ExpirationRulesDAL();
                try
                {
                    DataSet ds = ObjExpiration.GetDateTypeInfo();
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            ddlRangeTime.DataSource = ds.Tables[0];
                            ddlRangeTime.DataValueField = "DateTypeID";
                            ddlRangeTime.DataTextField = "DateTypeDesc";
                            ddlRangeTime.DataBind();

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

                            ddlinactivity.DataSource = ds.Tables[0];
                            ddlinactivity.DataValueField = "DateTypeID";
                            ddlinactivity.DataTextField = "DateTypeDesc";
                            ddlinactivity.DataBind();
                        }
                    }
                }
                catch(Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("Page_Load", "ExpirationRulesRule", ex.Message);
                }
                if (Session["ExpirationRuleObj"] != null)
                {
                    PopulateExpirationRules();
                }
            }
        }
        #endregion
        protected void BtnNext_Click(object sender, EventArgs e)
        {
            if (Session["ExpirationRuleObj"] != null)
            {
                try
                {
                    ExpirationRuleInfo ExpirationRuleObj = (ExpirationRuleInfo)Session["ExpirationRuleObj"]; //new ExpirationRuleInfo();
                    if (!string.IsNullOrEmpty(txtRange.Text) && !string.IsNullOrEmpty(txtFrequency.Text) && !string.IsNullOrEmpty(txtSchedule.Text)
                        && txtScheduleStartTime.Text != "  :    M")
                    {
                        if (chkInactivity.Checked)
                        {
                            if (!string.IsNullOrEmpty(txtInactivityPeriodValue.Text))
                            {
                                ExpirationRuleObj.RangeTimePeriodID = Convert.ToInt64(ddlRangeTime.SelectedValue);
                                ExpirationRuleObj.RangeTimePeriodValue = CheckNull(txtRange);// Convert.ToInt32(txtRange.Text);
                                ExpirationRuleObj.RangeTimePeriodName = ddlRangeTime.SelectedItem.Text;

                                ExpirationRuleObj.FrequencyTimePeriodID = Convert.ToInt64(ddlFrequencyTime.SelectedValue);
                                ExpirationRuleObj.FrequencyTimePeriodValue = CheckNull(txtFrequency); //Convert.ToInt32(txtFrequency.Text);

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
                                if (chkInactivity.Checked)
                                {
                                    ExpirationRuleObj.PlayerInactivity = true;
                                    ExpirationRuleObj.PlayerInactivityPeriodValue = CheckNull(txtInactivityPeriodValue); //Convert.ToInt32(txtInactivityPeriodValue.Text);
                                    ExpirationRuleObj.PlayerInactivityPeriodID = Convert.ToInt32(ddlinactivity.SelectedValue);
                                }
                                Session["ExpirationRuleObj"] = ExpirationRuleObj;
                            }
                        }
                        else
                        {
                            ExpirationRuleObj.RangeTimePeriodID = Convert.ToInt64(ddlRangeTime.SelectedValue);
                            ExpirationRuleObj.RangeTimePeriodValue = CheckNull(txtRange);// Convert.ToInt32(txtRange.Text);
                            ExpirationRuleObj.RangeTimePeriodName = ddlRangeTime.SelectedItem.Text;

                            ExpirationRuleObj.FrequencyTimePeriodID = Convert.ToInt64(ddlFrequencyTime.SelectedValue);
                            ExpirationRuleObj.FrequencyTimePeriodValue = CheckNull(txtFrequency); //Convert.ToInt32(txtFrequency.Text);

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
                            int j = 0;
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
                                    j++;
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
                            if (j == 7)
                            {
                                ExpirationRuleObj.SkipMonday = false;
                                ExpirationRuleObj.SkipTuesday = false;
                                ExpirationRuleObj.SkipWednesday = false;
                                ExpirationRuleObj.SkipThursday = false;
                                ExpirationRuleObj.SkipFriday = false;
                                ExpirationRuleObj.SkipSaturday = false;
                                ExpirationRuleObj.SkipSunday = false;
                            }
                            ExpirationRuleObj.PlayerInactivity = false;
                            ExpirationRuleObj.PlayerInactivityPeriodValue = CheckNull(txtInactivityPeriodValue); //Convert.ToInt32(txtInactivityPeriodValue.Text);
                            ExpirationRuleObj.PlayerInactivityPeriodID = Convert.ToInt32(ddlinactivity.SelectedValue);
                            Session["ExpirationRuleObj"] = ExpirationRuleObj;
                        }
                    }

                    ScriptManager.RegisterStartupScript(this, typeof(string), "PageTransfer", "ValidateRules();", true);
                }
                catch(Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("BtnNext_Click", "ExpirationRulesRule", ex.Message);
                }
            }
        }
        #endregion

        #region Functions
        #region Check whether the fields in ExpirationRules are valid or not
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
                ErrorLoggerDAL.ErrorLog("CheckNull", "ExpirationRulesRule", ex.Message);
                return intVal;
            }
        }
        #endregion

        #region Populate Expiration Rule Attributes from session during page load
        public void PopulateExpirationRules()
        {
            try
            {
                ExpirationRuleInfo ExpirationRuleObj = (ExpirationRuleInfo)Session["ExpirationRuleObj"];
                if (ExpirationRuleObj.RangeTimePeriodValue != 0)
                {
                    if (ExpirationRuleObj.RangeTimePeriodID != 0)
                        ddlRangeTime.SelectedValue = Convert.ToString(ExpirationRuleObj.RangeTimePeriodID);
                    txtRange.Text = Convert.ToString(ExpirationRuleObj.RangeTimePeriodValue);
                }
                if (ExpirationRuleObj.FrequencyTimePeriodValue != 0)
                {
                    if (ExpirationRuleObj.FrequencyTimePeriodID != Int64.MinValue)
                        ddlFrequencyTime.SelectedValue = Convert.ToString(ExpirationRuleObj.FrequencyTimePeriodID);
                    txtFrequency.Text = Convert.ToString(ExpirationRuleObj.FrequencyTimePeriodValue);
                }
                if (ExpirationRuleObj.ScheduleTimePeriodValue != 0)
                {
                    if (ExpirationRuleObj.ScheduleTimePeriodID != Int64.MinValue)
                        ddlSchedule.SelectedValue = Convert.ToString(ExpirationRuleObj.ScheduleTimePeriodID);
                    txtSchedule.Text = Convert.ToString(ExpirationRuleObj.ScheduleTimePeriodValue);
                }
                if (ExpirationRuleObj.ScheduleStartTime != Int32.MinValue)
                {
                    int nLength = Convert.ToString(ExpirationRuleObj.ScheduleStartTime).Trim().Length;
                    string strhh = "";
                    string strmm = "";
                    int int_Actualhour = 0;
                    switch (nLength)
                    {
                        case 4:
                            strhh = Convert.ToString(ExpirationRuleObj.ScheduleStartTime).Substring(0, 2);
                            strmm = Convert.ToString(ExpirationRuleObj.ScheduleStartTime).Substring(2, 2);
                            if (Convert.ToInt32(strhh) < 12)
                                strhh = strhh + ":" + strmm + " " + "AM";
                            else if (Convert.ToInt32(strhh) > 12)
                            {
                                int_Actualhour = Convert.ToInt32(strhh) - 12;
                                if(int_Actualhour >9)
                                    strhh = Convert.ToString(int_Actualhour) + ":" + strmm + " " + "PM";
                                else
                                    strhh = "0" + Convert.ToString(int_Actualhour) + ":" + strmm + " " + "PM";
                            }
                            else
                                strhh = strhh + ":" + strmm + " " + "PM";
                        break;
                        case 3:
                        strhh = Convert.ToString(ExpirationRuleObj.ScheduleStartTime).Substring(0, 1);
                        strmm = Convert.ToString(ExpirationRuleObj.ScheduleStartTime).Substring(1, 2);
                        strhh = "0"+strhh + ":" + strmm + " " + "AM";
                        break;
                        case 2:
                        strhh = "12" + ":" + Convert.ToString(ExpirationRuleObj.ScheduleStartTime) + " " + "AM";
                        break;
                        case 1:
                        strmm = Convert.ToString(ExpirationRuleObj.ScheduleStartTime);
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
                            if (ExpirationRuleObj.SkipMonday)
                                ChkSkiplst.Items[0].Selected = true;
                            break;
                        case 1:
                            if (ExpirationRuleObj.SkipTuesday)
                                ChkSkiplst.Items[1].Selected = true;
                            break;
                        case 2:
                            if (ExpirationRuleObj.SkipWednesday)
                                ChkSkiplst.Items[2].Selected = true;
                            break;
                        case 3:
                            if (ExpirationRuleObj.SkipThursday)
                                ChkSkiplst.Items[3].Selected = true;
                            break;
                        case 4:
                            if (ExpirationRuleObj.SkipFriday)
                                ChkSkiplst.Items[4].Selected = true;
                            break;
                        case 5:
                            if (ExpirationRuleObj.SkipSaturday)
                                ChkSkiplst.Items[5].Selected = true;
                            break;
                        case 6:
                            if (ExpirationRuleObj.SkipSunday)
                                ChkSkiplst.Items[6].Selected = true;
                            break;
                    }
                }

                if (ExpirationRuleObj.PlayerInactivity)
                {
                    if (ExpirationRuleObj.PlayerInactivityPeriodValue != 0)
                    {
                        chkInactivity.Checked = true;
                        if (ExpirationRuleObj.PlayerInactivityPeriodID != Int64.MinValue)
                            ddlinactivity.SelectedValue = Convert.ToString(ExpirationRuleObj.PlayerInactivityPeriodID);
                        ddlinactivity.Enabled = true;
                        txtInactivityPeriodValue.Text = Convert.ToString(ExpirationRuleObj.PlayerInactivityPeriodValue);
                        txtInactivityPeriodValue.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PopulateExpirationRules", "ExpirationRulesRule", ex.Message);
            }

        }
        #endregion
        #endregion 
    }
}
