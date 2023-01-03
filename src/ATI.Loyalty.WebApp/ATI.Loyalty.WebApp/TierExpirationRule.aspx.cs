using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class TierExpirationRule : System.Web.UI.Page
    {

        #region PUBLIC DECLARATIONS

        GroupPermissionInfo objGroupPermission;

        #endregion

        #region 
       /// <summary>
       /// Events
       /// </summary>
       /// <param name="sender"></param>
       /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Session["PlayerId"] = null;

                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }
                    setPermissions();

                    BindExpirationRules();
                    webTabTierExpirationRules.SelectedIndex = 0;
                    webTabTierExpirationRules.Tabs[0].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[0].TabCssClasses.CenterCssClass = "igtab_THTailSelRight1";
                    webTabTierExpirationRules.Tabs[1].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[1].TabCssClasses.CenterCssClass = "igtab_THCenterArrow1";
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.CenterCssClass = "igtab_THCenterGray1";
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.TailCssClass = "igtab_THTabGrey1";
                }
                if (Session["TierExpirationObj"] != null)
                {
                    TierExpirationRuleInfo objTierExpRuleInfo = (TierExpirationRuleInfo)Session["TierExpirationObj"];
                    txtExpirationRule.Text = objTierExpRuleInfo.ExpirationRuleName;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Tier Expiration Rule", ex.Message);
            }
        }

        protected void lstExpirationRules_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet dsTierExpRules = new DataSet();
            try
            {
                dsTierExpRules = TierExpirationRuleDAL.GetTierExpirationRule(Convert.ToInt64(lstExpirationRules.SelectedValue));
                if (dsTierExpRules.Tables.Count > 0)
                {
                    if (dsTierExpRules.Tables[0].Rows.Count > 0)
                    {
                        TierExpirationRuleInfo objTierExpRuleInfo = new TierExpirationRuleInfo();
                        foreach (DataRow row in dsTierExpRules.Tables[0].Rows)
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(row["TierExpirationRuleID"])))
                                objTierExpRuleInfo.TierExpirationRuleID = Convert.ToInt64(row["TierExpirationRuleID"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["ExpirationRuleName"])))
                                objTierExpRuleInfo.ExpirationRuleName = Convert.ToString(row["ExpirationRuleName"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["FrequencyTimePeriodID"])))
                                objTierExpRuleInfo.FrequencyTimePeriodID = Convert.ToInt64(row["FrequencyTimePeriodID"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["FrequencyTimePeriodValue"])))
                                objTierExpRuleInfo.FrequencyTimePeriodValue = Convert.ToInt32(row["FrequencyTimePeriodValue"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["ScheduleTimePeriodID"])))
                                objTierExpRuleInfo.ScheduleTimePeriodID = Convert.ToInt64(row["ScheduleTimePeriodID"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["ScheduleTimePeriodValue"])))
                                objTierExpRuleInfo.ScheduleTimePeriodValue = Convert.ToInt32(row["ScheduleTimePeriodValue"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["ScheduleStartTime"])))
                                objTierExpRuleInfo.ScheduleStartTime = Convert.ToInt32(row["ScheduleStartTime"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["SkipMonday"])))
                                objTierExpRuleInfo.SkipMonday = Convert.ToBoolean(row["SkipMonday"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["SkipTuesday"])))
                                objTierExpRuleInfo.SkipTuesday = Convert.ToBoolean(row["SkipTuesday"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["SkipWednesday"])))
                                objTierExpRuleInfo.SkipWednesday = Convert.ToBoolean(row["SkipWednesday"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["SkipThursday"])))
                                objTierExpRuleInfo.SkipThursday = Convert.ToBoolean(row["SkipThursday"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["SkipFriday"])))
                                objTierExpRuleInfo.SkipFriday = Convert.ToBoolean(row["SkipFriday"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["SkipSaturday"])))
                                objTierExpRuleInfo.SkipSaturday = Convert.ToBoolean(row["SkipSaturday"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["SkipSunday"])))
                                objTierExpRuleInfo.SkipSunday = Convert.ToBoolean(row["SkipSunday"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["Active"])))
                                objTierExpRuleInfo.Active = Convert.ToBoolean(row["Active"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["ExBegining"])))
                                objTierExpRuleInfo.ExBeginning = Convert.ToBoolean(row["ExBegining"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["ExMiddle"])))
                                objTierExpRuleInfo.ExMiddle = Convert.ToBoolean(row["ExMiddle"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["ExEnd"])))
                                objTierExpRuleInfo.ExEnd = Convert.ToBoolean(row["ExEnd"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["ScheduleStartDate"])))
                                objTierExpRuleInfo.ScheduleStartDate = Convert.ToDateTime(row["ScheduleStartDate"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["PlayerInactivity"])))
                                objTierExpRuleInfo.PlayerInactivity = Convert.ToBoolean(row["PlayerInactivity"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["PlayerInactivityPeriodID"])))
                                objTierExpRuleInfo.PlayerInactivityPeriodID = Convert.ToInt64(row["PlayerInactivityPeriodID"]);

                            if (!string.IsNullOrEmpty(Convert.ToString(row["PlayerInactivityPeriodValue"])))
                                objTierExpRuleInfo.PlayerInactivityPeriodValue = Convert.ToInt32(row["PlayerInactivityPeriodValue"]);
                        }

                        ExpirationRulesDAL ObjExpiration = new ExpirationRulesDAL();
                        DataSet ds = ObjExpiration.GetDateTypeInfo();
                        if (ds.Tables.Count > 0)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                DataView dv = ds.Tables[0].DefaultView;
                                dv.RowFilter = "DateTypeID = " + objTierExpRuleInfo.ScheduleTimePeriodID;
                                if (dv[0] != null)
                                    objTierExpRuleInfo.ScheduleTimePeriodName = Convert.ToString(dv[0]["DateTypeDesc"]);
                            }
                        }
                        Session["TierExpirationObj"] = objTierExpRuleInfo;
                        txtExpirationRule.Text = objTierExpRuleInfo.ExpirationRuleName;
                        txtExpirationRule.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstExpirationRules_SelectedIndexChanged", "TierExpirationRule", ex.Message);
            }
        }

        protected void btnEdit_Click(object sender, ImageClickEventArgs e)
        {
            txtExpirationRule.Enabled = true;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            //btnEdit.Visible = false;
            Session.Remove("TierExpirationObj");
            txtExpirationRule.Enabled = true;
            txtExpirationRule.Text = "";
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            if (txtExpirationRule.Text != "")
            {
                TierExpirationRuleInfo objExpirationRuleInfo;// = new ExpirationRuleInfo();
                if (Session["TierExpirationObj"] != null)
                {
                    objExpirationRuleInfo = (TierExpirationRuleInfo)Session["TierExpirationObj"];
                    objExpirationRuleInfo.ExpirationRuleName = txtExpirationRule.Text;
                }
                else
                {
                    objExpirationRuleInfo = new TierExpirationRuleInfo();
                    objExpirationRuleInfo.ExpirationRuleName = txtExpirationRule.Text;
                }

                Session["TierExpirationObj"] = objExpirationRuleInfo;
                txtExpirationRule.Text = "";
                webTabTierExpirationRules.SelectedIndex = 1;
                ToggleTabImages();
                transferPage(1);
            }
            else
             ScriptManager.RegisterStartupScript(this, typeof(string), "PageTransfer", "ValidateRules();", true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (txtExpirationRule.Enabled == true)
            {
                txtExpirationRule.Text = string.Empty;
                txtExpirationRule.Enabled = false;
                //btnEdit.Visible = false;

            }
            else if (txtExpirationRule.Enabled == false)
            {
                txtExpirationRule.Text = string.Empty;
                txtExpirationRule.Enabled = false;
                //btnEdit.Visible = false;
            }
            else
            {

                Session.Remove("TierExpirationObj");
                Response.Redirect("Home.aspx");
            }
        }

        protected void lnkTab2_Click(object sender, EventArgs e)
        {
            if (webTabTierExpirationRules.SelectedIndex == 2)
            {
                webTabTierExpirationRules.SelectedIndex = 0;
                lstExpirationRules.ClearSelection();
                txtExpirationRule.Text = string.Empty;
            }
            else
            {
                int oldIdx = webTabTierExpirationRules.SelectedIndex;
                webTabTierExpirationRules.SelectedIndex = webTabTierExpirationRules.SelectedIndex + 1;
                transferPage(webTabTierExpirationRules.SelectedIndex);

            }
            ToggleTabImages();
        }

        protected void lnkTierExpiration_Click(object sender, EventArgs e)
        {

            if (Session["TierExpirationObj"] != null)
            {
                if (webTabTierExpirationRules.SelectedIndex == 2)
                {
                    webTabTierExpirationRules.SelectedIndex = 1;
                    transferPage(webTabTierExpirationRules.SelectedIndex);
                }
                else if (webTabTierExpirationRules.SelectedIndex == 1)
                {
                    webTabTierExpirationRules.SelectedIndex = 0;
                    transferPage(webTabTierExpirationRules.SelectedIndex);
                }
            }
            else
                Response.Redirect("Home.aspx", true);
            ToggleTabImages();
        }

        #endregion

        #region
        /// <summary>
        /// Functions
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BindExpirationRules()
        {
            try
            {
                ExpirationRulesBucketManager objExpirationRulesBucketManager = new ExpirationRulesBucketManager();
                DataSet dsExpirationRules = new DataSet();
                dsExpirationRules = TierExpirationRuleDAL.GetAllTierExpirationRule(0);
                if (dsExpirationRules.Tables[0].Rows.Count > 0)
                {
                    lstExpirationRules.DataSource = dsExpirationRules;
                    lstExpirationRules.DataTextField = "ExpirationRuleName";
                    lstExpirationRules.DataValueField = "TierExpirationRuleID";
                    lstExpirationRules.DataBind();
                }
                if (Session["TierExpirationObj"] != null)
                {
                    ExpirationRuleInfo objExpirationRuleInfo = (ExpirationRuleInfo)Session["TierExpirationObj"];
                    lstExpirationRules.Items.FindByValue(Convert.ToString(objExpirationRuleInfo.ExpirationRuleID)).Selected = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindExpirationRules", "TierExpirationRule", ex.Message);
            }
        }

        protected void webTabTierExpirationRules_SelectedIndexChanged(object sender, Infragistics.Web.UI.LayoutControls.TabSelectedIndexChangedEventArgs e)
        {
            ToggleTabImages();
            transferPage(e.NewIndex);
        }

        private void ToggleTabImages()
        {
            try
            {
                if (webTabTierExpirationRules.SelectedIndex == 0)
                {

                    webTabTierExpirationRules.Tabs[0].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[0].TabCssClasses.CenterCssClass = "igtab_THTailSelRight1";
                    webTabTierExpirationRules.Tabs[1].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[1].TabCssClasses.CenterCssClass = "igtab_THCenterArrow1";
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.CenterCssClass = "igtab_THCenterGray1";
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.TailCssClass = "igtab_THTabGrey1";

                }
                else if (webTabTierExpirationRules.SelectedIndex == 1)
                {
                    webTabTierExpirationRules.Tabs[0].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[0].TabCssClasses.CenterCssClass = "igtab_THCenterOver1";
                    webTabTierExpirationRules.Tabs[0].TabCssClasses.CssClass = "igtab_THTabNew1";
                    webTabTierExpirationRules.Tabs[1].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[1].TabCssClasses.CenterCssClass = "igtab_THTailSelRight1";
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.CenterCssClass = "igtab_THCenterGray1";
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.TailCssClass = "igtab_THTabGrey1";



                }
                else if (webTabTierExpirationRules.SelectedIndex == 2)
                {
                    webTabTierExpirationRules.Tabs[0].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[0].TabCssClasses.CenterCssClass = "igtab_THCenterArrow1";
                    webTabTierExpirationRules.Tabs[1].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[1].TabCssClasses.CenterCssClass = "igtab_THCenterOver1";
                    webTabTierExpirationRules.Tabs[1].TabCssClasses.CssClass = "igtab_THTabNew1";
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.Reset();
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.CenterCssClass = "igtab_THCenterRed1";
                    webTabTierExpirationRules.Tabs[2].TabCssClasses.TailCssClass = "igtab_THTabNew1";

                }

            }
            catch (Exception)
            {

            }
        }

        private void transferPage(int index)
        {
            if (index == 1)
            {

                iFrame.Attributes.Add("src", "TierExpirationRuleRules.aspx");
                iFrame1.Attributes.Remove("src");
                
            }
            else if (index == 2)
            {
                iFrame1.Attributes.Add("src", "TierExpirationTestAndSave.aspx");
                iFrame.Attributes.Remove("src");
              
            }

        }

        #endregion

        #region SET PERMISSIONS

        private void setPermissions()
        {
            try
            {
                if (!objGroupPermission.ADDTIEREXPIRATIONRULES)
                {
                    btnAdd.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("setPermissions", "Tier Expiration Rule", ex.Message);
            }
        }

        #endregion
    }
}
