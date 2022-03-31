using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using HA.HALo.WebApp.Entity;
using BUSINESS.DAL;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using System.Reflection;
using BUSINESS.Utitlity;
using HA.HALo.WebApp.CommonBase;
using BUSINESS.PlayerArchiveModels;
using ClosedXML.Excel;
using System.IO;
using System.Text;
using HA.HALo.WebApp.Enums;
using ATI.Loyalty.Common.Shared;
using System.Linq;
using System.Globalization;
using System.Collections;
using HA.HALo.WebApp.App_Constants;
using ATI.Loyalty.Common.Shared.Utilities;

namespace HA.HALo.WebApp
{
    public partial class ConfigPlayerArchiveSettings : BasePage
    {
        #region " Variable, Properties, Enum "

        private SessionInfo _objGetSessionInfo;
        private GroupPermissionInfo _objGroupPermission;          
        private readonly ConfigurationPlayerArchiveDAL _dal = new ConfigurationPlayerArchiveDAL(new LoggingManagerWrapper());


        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        DataSet dsGlobal = new DataSet();

        #endregion " Variable, Properties, ViewState "


        #region Integer Constant

        private const int ErrorTable = 1;
        private const int DuplicateTable = 2;

        #endregion


        #region "String Constant"


        private const string WarningHeaderSchedule = "WarningHeaderSchedule";
        private const string ConfigurationWarningHeader = "ConfigurationWarningHeader";
        private const string MenuName = "CONFIGPLAYERARCHIVESETTINGS";
        private const string PlayerArchiveRuleName = "PlayerArchivingRule";
        private const string UserSessionData = "UserSessionData";
        private const string GroupPermission = "GROUPPERMISSIONS";
        private const string Nav_Link_Active = "nav-link active";
        private const string Nav_link = "nav-link";
        private const string Nav_Active = "active";
        private const string LnkConfigurationButtonText = "lnkConfiguration";
        private const string LnkScheduleText = "lnkSchedule";
        private const string LnkBulkUploadText = "lnkBulkUpload";        
        private const string DtGlobal = "dtGlobal";
        private const string PurgeBalance = "PurgeBalance";
        private const string InActivityPeriod = "InactivityPeriod";
        private const string TimePeriodID = "TimePeriodID";
        private const string ScheduleTypeID = "ScheduleTypeID";
        private const string ScheduleDate = "ScheduleDate";
        private const string ScheduleTime = "ScheduleTime";
        private const string MmDdYy = "MM/dd/yyyy";
        private const string HhMmSs = "HH:mm:ss";
        private const string Frequencyy = "Frequency";
        private const string Value = "Value";
        private const string ScheduleMonth = "ScheduleMonth";
        private const string PlayerArchivingEventName = "PlayerArchivingEventName";
        private const string PlayerArchivingEventID = "PlayerArchivingEventID";
        private const string ErrorMsg1 = "ErrorMsg1";
        private const string PlayerArchivingRuleID = "PlayerArchivingRuleID";
        private const string PlayerArchivingScheduleID = "PlayerArchivingScheduleID";
        private const string TimePeriodDesc = "TimePeriodDesc";
        private const string ScheduleSaved = "ScheduleSaved";
        private const string ScheduleUpdate = "ScheduleUpdate";
        private const string SelectAtleastOneScheduleType = "SelectAtleastOneScheduleType";
        private const string NoConfigActivitySelectOnConfigTab = "NoConfigActivitySelectOnConfigTab";
        private const string ActivityNotLessThenOneConfigTab = "ActivityNotLessThenOneConfigTab";
        private const string ConfigDataNotSaved = "ConfigDataNotSaved";
        private const string SelectScheduleDate = "SelectScheduleDate";
        private const string SelectScheduleTime = "SelectScheduleTime";
        private const string SelectScheduleDay = "SelectScheduleDay";
        private const string SelectScheduleMonth = "SelectScheduleMonth";
        private const string SelectScheduleWeek = "SelectScheduleWeek";
        private const string SelectScheduleMonthDate = "SelectScheduleMonthDate";
        private const string NoConfigActivitySelect = "NoConfigActivitySelect";
        private const string InActivity = "Inactivity";
        private const string ActivityNotLessThenOne = "ActivityNotLessThenOne";
        private const string SaveConfigurationMsg = "SaveConfigurationMsg";
        private const string UpdateConfigurationMsg = "UpdateConfigurationMsg";
        private const string UpLoadFilePath = "~/Uploads/";
        private const string FileExtension = "xlsx";
                
        private const string ExcelFileOnly = "ExcelFileOnly";
        private const string InvalidUniversalID = "Invalid PlayerId or PlayerId does not exist in system";
        private const string ValidExcelFile = "ValidExcelFile";
        private const string InvalidUploadedFile = "InvalidUploadedFile";
        private const string NumberOfColumnAreInvalid = "NumberOfColumnAreInvalid";
        private const string PlayerOfColumnMissed = "PlayerOfColumnMissed";
        private const string DuplicateRecords = "Duplicate Universal ID";
        
        private const string PlayerId = "Universal IDs";
        private const string ErrorMsg = "Error Message";
        private const string ErrorMsg2 = "ErrorMessage";
        private const string UniversalPlayerID = "UniversalPlayerID";


        


        private const string Error_ResultSet = "Error_ResultSet";
        private const string NoOfRecordsProcessed = "NoOfRecordsProcessed";
        private const string NoOfErrorRecords = "NoOfErrorRecords";
        private const string NoDataFound = "No data Found";
        private const string BlankFile = "File is blank";
        private const string Table1 = "Table1";
        private const string Content_Type = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        private const string Content_Disposition = "content-disposition";
        private const string Aarchive = "Archive";
        private const string DoNotArchive = "Do Not Archive";
        private const string NoDataToDownLoad = "No Data to DownLoad";
        private const string PlayerArchiveSheetName = "PlayerArchiveSheetName";
        private const string PlayerArchiveSampleFile = "PlayerArchiveSampleFile";
        private const string ErrorListSheetName = "ErrorListSheetName";
        private const string AttachmentFile = "attachment;filename=";
        private const string ErrorListFile = "ErrorListFile";
        private const string WarningHeaderFileUpload = "WarningHeaderFileUpload";
        private const string PlayerUploadTitle = "PlayerUpload";

        #endregion

        #region "Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objGetSessionInfo = new SessionInfo();
                if (Session[UserSessionData] != null)
                {
                    _objGetSessionInfo = (SessionInfo)Session[UserSessionData];
                }

                if (Session[GroupPermission] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session[GroupPermission];
                }

               
                hidFileUploadHeaderTitle.Value = Localize(PlayerUploadTitle);
                hidFileUploadContent.Value = Localize(WarningHeaderFileUpload);
                lblUpdateMessage.Text = "";
                
                if (!IsPostBack)
                {

                    if (!_objGroupPermission.PLAYERBULKARCHIVE)
                    {
                        btnAddArchive.Enabled = false;
                        btnDonotArchive.Enabled = false;
                        lnkBulkUpload.Visible = false;
                    }

                    SetAccessMenuID();

                    pnlBulkUpload.Visible = false;
                    pnlSchedule.Visible = false;
                    GetAllPlayerActivityRuleViews();
                    

                }

            }
            catch (Exception ex)
            {

                lblMessage.Text = (string)Localize(ErrorMsg1);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }        
        protected void lstLinkInvntry_SelectedIndexChanged(object sender, EventArgs e)
        {
            lnkConfiguration.CssClass =Nav_Link_Active;
            lnkSchedule.CssClass = Nav_link;

            pnlLinkTypeDetail.AddCssClass(Nav_Active);

        }

        protected void LnkBtn_OnClick(object sender, EventArgs e)
        {
            var lnkBtn = (LinkButton)sender;
            switch (lnkBtn.ID)
            {
                case LnkConfigurationButtonText:
                    lnkConfiguration.CssClass = Nav_Link_Active;
                    lnkSchedule.CssClass = Nav_link;
                    lnkBulkUpload.CssClass = Nav_link;

                    pnlLinkTypeDetail.Visible = true;
                    
                    spnSelectact.Visible = true;
                    pnlSchedule.Visible = false;
                    pnlConfiguration.Visible = true;
                    pnlScheduleTab.Visible = false;

                    pnlBulkPlayerUpload.Visible = false;
                    pnlBulkUpload.Visible = false;

                    lblMessage.Text = string.Empty;
                    break;

                case LnkScheduleText:
                        GetScheduleData();
                        lnkConfiguration.CssClass = Nav_link;
                        lnkBulkUpload.CssClass = Nav_link;
                        lnkSchedule.CssClass = Nav_Link_Active;
                        spnSelectact.Visible = false;
                       
                        pnlSchedule.Visible = true;
                        pnlConfiguration.Visible = false;


                    pnlBulkPlayerUpload.Visible = false;
                    pnlBulkUpload.Visible = false;

                    pnlScheduleTab.Visible = true;
                        pnlLinkTypeDetail.Visible = false;
                        lblUpdateMessage.Text = string.Empty;
                    break;
                case LnkBulkUploadText:

                    lnkConfiguration.CssClass = Nav_link;
                    lnkSchedule.CssClass = Nav_link;
                    lnkBulkUpload.CssClass = Nav_Link_Active;

                    pnlBulkPlayerUpload.Visible = true;
                    pnlBulkUpload.Visible = true;

                    pnlSchedule.Visible = false;
                    pnlConfiguration.Visible = false;

                    pnlScheduleTab.Visible = false;
                    pnlLinkTypeDetail.Visible = false;


                    pnlConfigurationCancel.Visible = false;
                    pnlScheduleCancel.Visible = false;

                    lblUpdateMessage.Text = string.Empty;
                    lblarchiveMessage.Text = string.Empty;
                    break;
            }
        }

        #endregion " Page Events "

        #region "Activities  Selection/De-Selection "

        private void MoveBucketTypeItems(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = lstConfigActivityTypeNotShared.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstConfigActivityTypeNotShared.Items[i].Selected)
                        {
                            lstConfigActivityTypeShared.Items.Add(lstConfigActivityTypeNotShared.Items[i]);
                            lstConfigActivityTypeShared.ClearSelection();
                            lstConfigActivityTypeNotShared.Items.Remove(lstConfigActivityTypeNotShared.Items[i]);
                        }
                    }
                }
                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstConfigActivityTypeShared.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstConfigActivityTypeShared.Items[i].Selected)
                        {
                            lstConfigActivityTypeNotShared.Items.Add(lstConfigActivityTypeShared.Items[i]);
                            lstConfigActivityTypeNotShared.ClearSelection();
                            lstConfigActivityTypeShared.Items.Remove(lstConfigActivityTypeShared.Items[i]);
                        }
                    }
                }

                //Tooltip for all items of listbox
                foreach (ListItem list in lstConfigActivityTypeShared.Items)
                {
                    list.Attributes.Add(Title, list.Text);

                }
                //Tooltip for all items of listbox
                foreach (ListItem list in lstConfigActivityTypeNotShared.Items)
                {
                    list.Attributes.Add(Title, list.Text);

                }
            }
            catch (Exception ex)
            {

                lblMessage.Text = (string)Localize(ErrorMsg1);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void MoveAllBucketTypeItems(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = lstConfigActivityTypeNotShared.Items.Count - 1; i >= 0; i--)
                    {
                        lstConfigActivityTypeShared.Items.Add(lstConfigActivityTypeNotShared.Items[i]);
                        lstConfigActivityTypeShared.ClearSelection();
                        lstConfigActivityTypeNotShared.Items.Remove(lstConfigActivityTypeNotShared.Items[i]);
                    }
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstConfigActivityTypeShared.Items.Count - 1; i >= 0; i--)
                    {
                        lstConfigActivityTypeNotShared.Items.Add(lstConfigActivityTypeShared.Items[i]);
                        lstConfigActivityTypeNotShared.ClearSelection();
                        lstConfigActivityTypeShared.Items.Remove(lstConfigActivityTypeShared.Items[i]);
                    }
                }

                //Tooltip for all items of listbox
                foreach (ListItem list in lstConfigActivityTypeShared.Items)
                {
                    list.Attributes.Add(Title, list.Text);

                }
                //Tooltip for all items of listbox
                foreach (ListItem list in lstConfigActivityTypeNotShared.Items)
                {
                    list.Attributes.Add(Title, list.Text);

                }
            }
            catch (Exception ex)
            {

                lblMessage.Text = (string)Localize(ErrorMsg1);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnAssignBucketType_Click(object sender, EventArgs e)
        {
            MoveBucketTypeItems(true);
        }

        protected void btnAssignAllBucketType_Click(object sender, EventArgs e)
        {
            MoveAllBucketTypeItems(true);
        }

        protected void btnDeAssignBucketType_Click(object sender, EventArgs e)
        {
            MoveBucketTypeItems(false);
        }

        protected void btnDeAssignAllBucketType_Click(object sender, EventArgs e)
        {
            MoveAllBucketTypeItems(false);
        }

        #endregion " Configuration Activity  Selection/De-Selection "

        #region "Save/Cancel/ Configuration Tab "

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateArchivingConfiguration())
                {
                    SaveAndUpdatePlayerArchiveConfiguration();
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {

                lblMessage.Text = (string)Localize(ErrorMsg1);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlScheduleCancel.Visible = false;
            lblMessage.Text = "";
            string title = Localize(ConfigurationWarningHeader);

            if (string.IsNullOrEmpty(hidID.Value))
            { 
                int flgConfigure = 0;
                if (lstConfigActivityTypeShared.Items.Count != 0 || chkPurgeBlnc.Checked || !string.IsNullOrEmpty(txtArchieveActivity.Text))
                {
                    flgConfigure = 1;
                }

                if (flgConfigure == 1)
                {
                    pnlConfigurationCancel.Visible = true;
                    ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "');", true);
                }

            }
            else
            {
                if (ComparisionWithOldValue())
                {
                     
                    if (!string.IsNullOrEmpty(hidSelectedListName.Value))
                    {
                        hidSelectedListName.Value = "";
                        
                    }
                    else
                    {
                        pnlConfigurationCancel.Visible = true;
                        ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "');", true);
                    }

                }

            }
        }        
        protected void btnConfigurationCancelYes_Click(object sender, EventArgs e)
        {

            GetAllPlayerActivityRuleViews();
          
        }
       
        #endregion " Save/Cancel/CancelYes/CancelNo Configuration Tab "        

        #region "Save/Cancel/ Schedule Tab "
        protected void btnSaveSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateArchivingSchedule())
                {
                    if (ddlDays.SelectedValue == "2")
                    {
                        ddlWeek.Attributes.Add("style", "display:none");
                        txtMonthDays2.Attributes.Add("style", "display:none");
                    }
                    
                    SaveAndUpdateSchedule();
                }
                else
                {
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {

                lblUpdateMessage.Text = (string)Localize(ErrorMsg1);
                lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        protected void btnCancelSchedule_Click(object sender, EventArgs e)
        {
            pnlConfigurationCancel.Visible = false;
            lblUpdateMessage.Text = "";
            string title = Localize(WarningHeaderSchedule);

            if (string.IsNullOrEmpty(hidScheduleID.Value))
            {
                int flag = 0;
                if (rbOneTime.Checked == true)
                {
                    if(txtScheduleStartDate.Text!="" || txtClock1.Text != "")
                    {
                        flag = 1;
                    }

                }
                if (rbDaily.Checked == true)
                {

                    if (txtRunDays.Text != "" || ddlDays.SelectedValue != "2" || ddlWeek.SelectedValue != "0" || txtMonthDays2.Text != "" || txtClock2.Text != "")
                    {
                        flag = 1;
                    }
                   
                }
                if (rbYearly.Checked == true)
                {
                    if(ddlMonth.SelectedValue != "0" || txtMonthDays.Text != "" || txtClock3.Text != "")
                    {
                        flag = 1;
                    }
                }
                if (flag == 1)
                {

                    pnlScheduleCancel.Visible = true;
                    ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "');", true);
                }
                

            }
            else
            {
                if (ComparisionWithOldValueSchedule())
                {
                    
                    pnlScheduleCancel.Visible = true;
                    ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "');", true);
                }
            }

        }
        
        protected void btnScheduleDlgCancelYs_Click(object sender, EventArgs e)
        {
            ResetSchedule();
            GetAllPlayerActivityRuleViews();

            
        }
       

        #endregion " Save/Cancel/ Schedule Tab "

        #region " All Private Functions "

        /// <summary>
        /// This function is used for checking the controls with old value in schedule Tab
        /// </summary>
        /// <returns></returns>
        protected bool ComparisionWithOldValueSchedule()
        {
            bool changeFlag = false;
            DataSet ds = new DataSet();

            if (!string.IsNullOrEmpty(hidPlayerArchivingRuleID.Value))
            {
                try
                {

                    DataTable dtGlobalSchedule = _dal.GetAllPlayerArchivalSchedule(Convert.ToInt32(hidPlayerArchivingRuleID.Value));
                    if (dtGlobalSchedule.Rows.Count > 0)
                    {

                        int rdbFrequency = Convert.ToInt32(dtGlobalSchedule.Rows[0][ScheduleTypeID]);
                        if (txtScheduleStartDate.Text == "")
                        {
                            if (rdbFrequency == 1)
                            {
                                changeFlag = true;
                                return true;
                            }
                        }
                        if (txtScheduleStartDate.Text != "")
                        {
                            if (rdbFrequency == 1)
                            {
                                DateTime dt = System.Convert.ToDateTime(Convert.ToString(dtGlobalSchedule.Rows[0][ScheduleDate]));
                                if (dt.ToString(MmDdYy) != txtScheduleStartDate.Text)
                                {
                                    changeFlag = true;
                                    return true;
                                }
                            }
                        }

                        if (txtClock1.Text == "" && Convert.ToString(dtGlobalSchedule.Rows[0][ScheduleTime]) != "" && rbOneTime.Checked == true)
                        {
                            changeFlag = true;
                            return true;
                        }
                        if (txtClock1.Text != "")
                        {
                            DateTime Hr1 = System.Convert.ToDateTime(txtClock1.Text);
                            if (Hr1.ToString(HhMmSs) != Convert.ToString(dtGlobalSchedule.Rows[0][ScheduleTime]))
                            {
                                changeFlag = true;
                                return true;
                            }
                        }

                        if (txtRunDays.Text != "" && txtRunDays.Text != dtGlobalSchedule.Rows[0][Frequencyy].ToString() && Convert.ToInt32(txtRunDays.Text) > 0)
                        {
                            changeFlag = true;
                            return true;
                        }
                        if (Convert.ToInt32(ddlDays.SelectedValue) != rdbFrequency)
                        {
                            if (Convert.ToInt32(ddlDays.SelectedValue) != 2)
                            {
                                if (rdbFrequency != 2 || rdbFrequency != 3 || rdbFrequency != 4)
                                {
                                    changeFlag = true;
                                    return true;
                                }
                            }

                            if (rdbFrequency != 2 && Convert.ToInt32(ddlDays.SelectedValue) > 2)
                            {
                                changeFlag = true;
                                return true;
                            }
                        }

                        if (ddlWeek.SelectedValue != Convert.ToString(dtGlobalSchedule.Rows[0][Value]) && (ddlDays.SelectedValue == "4"))
                        {
                            changeFlag = true;
                            return true;
                        }
                        if (txtMonthDays2.Text != Convert.ToString(dtGlobalSchedule.Rows[0][Value]) && (ddlDays.SelectedValue == "3"))
                        {
                            changeFlag = true;
                            return true;
                        }

                        if (txtClock2.Text == "" && Convert.ToString(dtGlobalSchedule.Rows[0][ScheduleTime]) != "" && rbDaily.Checked == true)
                        {
                            changeFlag = true;
                            return true;
                        }
                        if (txtClock2.Text != "")
                        {
                            DateTime Hr2 = System.Convert.ToDateTime(txtClock2.Text);
                            if (Hr2.ToString(HhMmSs) != Convert.ToString(dtGlobalSchedule.Rows[0][ScheduleTime]))
                            {

                                changeFlag = true;
                                return true;
                            }
                        }
                        if (Convert.ToInt32(ddlMonth.SelectedValue) != Convert.ToInt32(dtGlobalSchedule.Rows[0][ScheduleMonth]))
                        {
                            changeFlag = true;
                            return true;
                        }
                        if (txtMonthDays.Text == "" && rdbFrequency == 5)
                        {
                            changeFlag = true;
                            return true;
                        }
                        if (txtMonthDays.Text != "")
                        {
                            if (rdbFrequency == 5)
                            {
                                if (txtMonthDays.Text != Convert.ToString(dtGlobalSchedule.Rows[0][Value]))
                                {
                                    changeFlag = true;
                                    return true;
                                }

                            }
                            else if (rdbFrequency == 3 || rdbFrequency == 4 || rdbFrequency == 2 || rdbFrequency == 1)
                            {
                                changeFlag = true;
                                return true;
                            }
                        }

                        if (txtClock3.Text == "" && Convert.ToString(dtGlobalSchedule.Rows[0][ScheduleTime]) != "" && rbYearly.Checked == true)
                        {
                            changeFlag = true;
                            return true;
                        }
                        if (txtClock3.Text != "")
                        {
                            DateTime Hr3 = System.Convert.ToDateTime(txtClock3.Text);
                            if (Hr3.ToString(HhMmSs) != Convert.ToString(dtGlobalSchedule.Rows[0][ScheduleTime]))
                            {
                                changeFlag = true;
                                return true;
                            }
                        }
                    }
                }
                catch(Exception ex)
                {

                  lblUpdateMessage.Text = (string)Localize(ErrorMsg1);
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                }
            }
            return changeFlag;
        }

        /// <summary>
        /// This function is used for reset the controls of schedule Tab
        /// </summary>
        protected void ResetSchedule()
        {

            txtScheduleStartDate.Text = string.Empty;
            txtClock1.Text = string.Empty;
            txtRunDays.Text = string.Empty;
            txtClock2.Text = string.Empty;
            txtClock3.Text = string.Empty;
            ddlWeek.SelectedIndex = 0;
            txtMonthDays2.Text = string.Empty;
            ddlMonth.SelectedIndex = 0;
            txtMonthDays.Text = string.Empty;
            rbOneTime.Checked = true;
            rbDaily.Checked = false;
            rbYearly.Checked = false;
            ddlDays.SelectedValue = "2";
            
        }

        /// <summary>
        /// this Function is used for checking old and any new change in controls
        /// </summary>
        /// <returns></returns>
        public bool ComparisionWithOldValue()
        {
            bool changeFlag = false;

            if (Session[DtGlobal] != null)
            {
                dsGlobal = (DataSet)Session[DtGlobal];
                if (dsGlobal.Tables[1].Rows.Count > 0)
                {
                    if (chkPurgeBlnc.Checked != Convert.ToBoolean(dsGlobal.Tables[1].Rows[0][PurgeBalance]))
                    {
                        changeFlag = true;
                        return true;
                    }
                    if (txtArchieveActivity.Text != Convert.ToString(dsGlobal.Tables[1].Rows[0][InActivityPeriod]))
                    {
                        changeFlag = true;
                        return true;
                    }
                    if (ddlDDMM.SelectedValue != Convert.ToString(dsGlobal.Tables[1].Rows[0][TimePeriodID]))
                    {

                        changeFlag = true;
                        return true;
                    }
                    if (dsGlobal.Tables[2].Rows.Count > 0)
                    {
                        if (lstConfigActivityTypeShared.Items.Count != dsGlobal.Tables[2].Rows.Count && lstConfigActivityTypeShared.Items.Count > 0)
                        {

                            changeFlag = true;
                            return true;
                        }

                    }

                }

            }
            return changeFlag;
        }

        /// <summary>
        /// This function is used to reset the configuration Tab controls
        /// </summary>
        protected void ResetConfiguration()
        {
            txtArchieveActivity.Text = "";
            chkPurgeBlnc.Checked = false;
            ddlDDMM.SelectedValue = "1";
            GetAllPlayerActivityRuleViews();
            hidSelectedListName.Value="";
        }

        /// <summary>
        /// This function is used for to select all the data ,during page load for configuation tab and schedule 
        /// </summary>
        private void GetAllPlayerActivityRuleViews()
        {
           
            DataSet dsResultSet = _dal.GetAllPlayerArchivalRuleEvents();
             
            try
            {
                if (dsResultSet != null)
                {
                    dsGlobal = dsResultSet.Copy();
                    Session[DtGlobal] = dsGlobal;

                    DataTable dtPlayerArchivalRulEventSet = dsResultSet.Tables[0];
                    if (dtPlayerArchivalRulEventSet != null)
                    {
                        
                        lstConfigActivityTypeNotShared.DataSource = _dal.GetAllPlayerArchivalRuleEvents().Tables[0];
                        lstConfigActivityTypeNotShared.DataTextField = PlayerArchivingEventName;
                        lstConfigActivityTypeNotShared.DataValueField = PlayerArchivingEventID;
                        lstConfigActivityTypeNotShared.DataBind();
                    }
                    if (dsResultSet.Tables.Count > 2)
                    {

                        GetSelectActivity(dsResultSet.Tables[2]);
                        GetDayMonth(dsResultSet.Tables[3]);
                        GetSelectedData(dsResultSet.Tables[1]);
                    }

                }
                else
                {

                    lstConfigActivityTypeNotShared.DataSource = null;
                    lstConfigActivityTypeNotShared.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = (string)Localize(ErrorMsg1);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }

        }

        /// <summary>
        /// This function is used to select the activity ,during pageload
        /// </summary>
        /// <param name="dtSelectActivity"></param>
        public void GetSelectActivity(DataTable dtSelectActivity)
        {
            try
            {
                
                lstConfigActivityTypeShared.DataSource = dtSelectActivity;
                lstConfigActivityTypeShared.DataTextField = PlayerArchivingEventName;
                lstConfigActivityTypeShared.DataValueField = PlayerArchivingEventID;
                lstConfigActivityTypeShared.DataBind();

                for (int i = lstConfigActivityTypeShared.Items.Count - 1; i >= 0; i--)
                {
                    lstConfigActivityTypeNotShared.Items.Remove(lstConfigActivityTypeShared.Items[i]);
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = (string)Localize(ErrorMsg1);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// This function is used for to get selected all controls data on page load
        /// </summary>
        /// <param name="dtSaveData"></param>
        private void GetSelectedData(DataTable dtSaveData)
        {
            try
            {
                if (dtSaveData.Rows.Count > 0)
                {
                    chkPurgeBlnc.Checked = Convert.ToBoolean(dtSaveData.Rows[0][PurgeBalance]);
                    txtArchieveActivity.Text = Convert.ToString(dtSaveData.Rows[0][InActivityPeriod]);
                    
                    ddlDDMM.SelectedValue = Convert.ToString(dtSaveData.Rows[0][TimePeriodID]);
                    hidID.Value = Convert.ToString(dtSaveData.Rows[0][PlayerArchivingRuleID]);
                    
                    GetScheduleData();

                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = (string)Localize(ErrorMsg1);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// This Function is used for to get schdule data
        /// </summary>
        private void GetScheduleData()
        {
            ResetSchedule();
            DataTable dt = new DataTable();
           
          
            if (!string.IsNullOrEmpty(hidID.Value))
            {
                try
                {
                    dt = _dal.GetAllPlayerArchivalSchedule(Convert.ToInt32(hidID.Value));
                    if (dt != null)
                    {
                        int rdbFrequency = 0;
                        try
                        {
                            if (dt.Rows.Count > 0)
                            {
                                hidPlayerArchivingRuleID.Value = Convert.ToString(dt.Rows[0][PlayerArchivingRuleID]); 
                                hidScheduleID.Value = Convert.ToString(dt.Rows[0][PlayerArchivingScheduleID]);
                                rdbFrequency = Convert.ToInt32(dt.Rows[0][ScheduleTypeID]);
                                hidRdb.Value = Convert.ToString(dt.Rows[0][ScheduleTypeID]);

                                object val2 = dt.Rows[0][ScheduleTime];

                                if (val2 != DBNull.Value)
                                {
                                    //TimeSpan timespan = new TimeSpan();
                                    TimeSpan interval = TimeSpan.Parse(dt.Rows[0][ScheduleTime].ToString());
                                    DateTime time = DateTime.Today.Add(interval);
                                    string displayTime = time.ToString("hh:mm tt");
                                    hidClock.Value = displayTime;
                                    //  DateTime dateTime = DateTime.ParseExact(val2), CultureInfo.InvariantCulture);
                                }
                                
                                //hidClock.Value = Convert.ToString(dt.Rows[0][ScheduleTime]);
                                object val = dt.Rows[0][ScheduleDate];
                                if (val!=DBNull.Value)
                                {
                                    hidCalendar.Value = Convert.ToDateTime(dt.Rows[0][ScheduleDate]).ToString("MM/dd/yyyy");
                                }

                                hidValue.Value = Convert.ToString(dt.Rows[0][Value]);
                                hidRunDays.Value = Convert.ToString(dt.Rows[0][Frequencyy]);
                                hidDdlMonth.Value = Convert.ToString(dt.Rows[0][ScheduleMonth]);
                                if (rdbFrequency == 1)
                                {
                                    rbOneTime.Checked = true;
                                    txtClock1.Text = Convert.ToString(dt.Rows[0][ScheduleTime]);
                                    txtScheduleStartDate.Text = Convert.ToString(dt.Rows[0][ScheduleDate]);

                                }
                                if (rdbFrequency == 2 || rdbFrequency == 3 || rdbFrequency == 4)
                                {
                                    rbDaily.Checked = true;
                                    txtRunDays.Text = Convert.ToString(dt.Rows[0][Frequencyy]);
                                    txtClock2.Text = Convert.ToString(dt.Rows[0][ScheduleTime]);
                                    
                                    if (!string.IsNullOrEmpty(Convert.ToString(dt.Rows[0][Value])))
                                    {
                                        if (Convert.ToInt32(Convert.ToString(dt.Rows[0][Value])) > 4)
                                        {

                                            ddlDays.SelectedValue = Convert.ToString(dt.Rows[0][ScheduleTypeID]);
                                        }
                                        else
                                        {
                                            ddlDays.SelectedValue = Convert.ToString(dt.Rows[0][ScheduleTypeID]);
                                            
                                        }
                                    }
                                    //to do
                                    if (Convert.ToString(dt.Rows[0][ScheduleTypeID]) == "3")
                                    {
                                        txtMonthDays2.Text = Convert.ToString(dt.Rows[0][Value]);
                                    }
                                    if (Convert.ToString(dt.Rows[0][ScheduleTypeID]) == "4")
                                    {
                                        ddlWeek.SelectedValue = Convert.ToString(dt.Rows[0][Value]);
                                    }


                                    if (rdbFrequency == 3)
                                    {
                                        ddlDays.SelectedValue = Convert.ToString(rdbFrequency);
                                        txtMonthDays2.Text = Convert.ToString(dt.Rows[0][Value]);
                                    }
                                    if (rdbFrequency == 4)
                                    {
                                        ddlDays.SelectedValue = Convert.ToString(rdbFrequency);
                                        ddlWeek.SelectedValue = Convert.ToString(dt.Rows[0][Value]);
                                        
                                    }

                                }
                                if (rdbFrequency == 5)
                                {
                                    rbYearly.Checked = true;
                                    txtMonthDays.Text = Convert.ToString(dt.Rows[0][Value]);
                                    ddlMonth.SelectedValue = Convert.ToString(dt.Rows[0][ScheduleMonth]);
                                    txtClock3.Text = Convert.ToString(dt.Rows[0][ScheduleTime]);
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            lblMessage.Text = (string)Localize(ErrorMsg1);
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                        }
                    }
                }
                catch(Exception ex)
                {

                    lblMessage.Text = (string)Localize(ErrorMsg1);
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                }
            }
        }

        /// <summary>
        /// this function is used for binding the day and month data
        /// </summary>
        /// <param name="dtDayMonth"></param>
        private void GetDayMonth(DataTable dtDayMonth)
        {
            try
            {
                ddlDDMM.DataSource = dtDayMonth;
                ddlDDMM.DataTextField = TimePeriodDesc;
                ddlDDMM.DataValueField = TimePeriodID;
                ddlDDMM.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (string)Localize(ErrorMsg1);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        /// <summary>
        /// This funtion is used for to setting the menu access
        /// </summary>
        private void SetAccessMenuID()
        {
            try
            {
                List<MenuDetailsInfo> menuList = MenuDAL.getAccessMenu(Session["ADGroupList"] as string, false);
                hidMenuID.Value = menuList?.Find(x => x.MenuName.ToUpper() == MenuName)?.AccessMenuId.ToString();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (string)Localize(ErrorMsg1);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// This fuction is used for to save the  schedule tab controls data
        /// </summary>
        public void SaveAndUpdateSchedule()
        {
            try
            {
                PlayerArchivingSchedule playerobj = new PlayerArchivingSchedule();
                int rdbPlayerFrequency = 0;
                string playerScheduleTime = string.Empty;
                int playerScheduleYearlyMonth = 0;
                int playerScheduleType = 0;
                int playerScheduleDayType = 0;
                int playerArchivingScheduleID = 0;
                if (rbOneTime.Checked)
                {
                    rdbPlayerFrequency = Convert.ToInt32(PlayerArchiveScheduleEnum.rbOneTime);
                    playerScheduleTime = Convert.ToString(txtClock1.Text);
                    playerobj.ScheduleDate = Convert.ToDateTime(txtScheduleStartDate.Text);

                }
                if (rbDaily.Checked)
                {
                    rdbPlayerFrequency = Convert.ToInt32(PlayerArchiveScheduleEnum.rbDaily);
                    playerScheduleTime = Convert.ToString(txtClock2.Text);
                    playerScheduleType = Convert.ToInt32(txtRunDays.Text);


                    if (Convert.ToInt32(ddlDays.SelectedValue) == 3)
                    {
                        rdbPlayerFrequency = Convert.ToInt32(ddlDays.SelectedValue);
                        playerobj.Value = Convert.ToString(txtMonthDays2.Text);
                    }

                    if (Convert.ToInt32(ddlDays.SelectedValue) == 4)
                    {
                        rdbPlayerFrequency = Convert.ToInt32(ddlDays.SelectedValue);
                        playerobj.Value = Convert.ToString(ddlWeek.SelectedValue);
                    }
                    playerScheduleDayType = Convert.ToInt32(ddlDays.SelectedValue);

                }
                if (rbYearly.Checked)
                {
                    rdbPlayerFrequency = Convert.ToInt32(PlayerArchiveScheduleEnum.rbYearly);
                    playerScheduleTime = Convert.ToString(txtClock3.Text);
                    playerScheduleYearlyMonth = Convert.ToInt32(ddlMonth.SelectedValue);
                    playerobj.Value = Convert.ToString(txtMonthDays.Text);

                }
                if (!string.IsNullOrEmpty(hidScheduleID.Value))
                {
                    playerobj.PlayerArchivingScheduleID = Convert.ToInt32(hidScheduleID.Value);
                }
                else
                {
                    playerobj.PlayerArchivingScheduleID = 0;
                }
                if (!string.IsNullOrEmpty(hidID.Value))
                {
                    playerobj.PlayerArchivingRuleID = Convert.ToInt32(hidID.Value);
                }

                playerobj.ScheduleTypeID = rdbPlayerFrequency;
                playerobj.ScheduleTime = Convert.ToDateTime(playerScheduleTime);
                playerobj.Frequency = playerScheduleType;
                playerobj.ScheduleMonth = playerScheduleYearlyMonth;


                playerobj.UserID = SessionUserId;
                playerobj.MenuID = Convert.ToInt32(hidMenuID.Value);

                playerArchivingScheduleID = _dal.SaveAndUpdateSchedule(playerobj);

                if (playerArchivingScheduleID == 1 && string.IsNullOrEmpty(hidScheduleID.Value))
                {
                    hidScheduleID.Value = Convert.ToString(playerArchivingScheduleID);
                    lblUpdateMessage.Text = Localize(ScheduleSaved);
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    
                    lblUpdateMessage.Text = Localize(ScheduleUpdate);
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Green;
                }
                hidRdb.Value = "";
                hidClock.Value = "";
                hidCalendar.Value = "";
                hidValue.Value = "";
                hidRunDays.Value = "";
                hidDdlMonth.Value = "";
                GetScheduleData();
            }
            catch (Exception ex)
            {
               lblUpdateMessage .Text = (string)Localize(ErrorMsg1);
                lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
        }

        /// <summary>
        /// this function is used to validate the controls of scheduling tab
        /// </summary>
        /// <returns></returns>
        private bool ValidateArchivingSchedule()
        {
            int rdbFrequency = 0;
            try
            {
                if (rbOneTime.Checked)
                {
                    rdbFrequency = Convert.ToInt32(PlayerArchiveScheduleEnum.rbOneTime);
                }
                if (rbDaily.Checked)
                {
                    if (ddlDays.SelectedValue == "2")
                    {
                        rdbFrequency = 2;

                    }

                    if (ddlDays.SelectedValue == "3")
                    {
                        rdbFrequency = 3;

                    }
                    if (ddlDays.SelectedValue == "4")
                    {
                        rdbFrequency = 4;

                    }

                }
                if (rbYearly.Checked)
                {
                    rdbFrequency = Convert.ToInt32(PlayerArchiveScheduleEnum.rbYearly);
                }
                if (rbOneTime.Checked == false && rbDaily.Checked == false && rbYearly.Checked == false)
                {
                    
                    lblUpdateMessage.Text = Localize(SelectAtleastOneScheduleType);
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                    return false;

                }
                if (lstConfigActivityTypeShared.Items.Count == 0)
                {
                    
                    lblUpdateMessage.Text = Localize(NoConfigActivitySelectOnConfigTab);
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (Convert.ToInt32(txtArchieveActivity.Text) < 0)
                {
                    
                    lblUpdateMessage.Text = Localize(ActivityNotLessThenOneConfigTab);
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (string.IsNullOrEmpty(hidID.Value))
                {
                    lblUpdateMessage.Text = Localize(ConfigDataNotSaved);
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
                if (rbOneTime.Checked)
                {
                    if (txtScheduleStartDate.Text == "")
                    {
                        lblUpdateMessage.Text = Localize(SelectScheduleDate);
                        lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                        return false;

                    }
                    else if (txtClock1.Text == "")
                    {
                        lblUpdateMessage.Text = Localize(SelectScheduleTime);
                        lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }
                }
                if (rbDaily.Checked)
                {

                    if (txtRunDays.Text == "")
                    {
                        lblUpdateMessage.Text = Localize(SelectScheduleDay);
                        lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }
                    if (txtClock2.Text == "")
                    {
                        lblUpdateMessage.Text = Localize(SelectScheduleTime);
                        lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }

                    if (rdbFrequency == 3)
                    {
                        if (txtMonthDays2.Text == "")
                        {
                            lblUpdateMessage.Text = Localize(SelectScheduleMonth);
                            lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                            return false;

                        }
                    }
                    if (rdbFrequency == 4)
                    {
                        if (ddlWeek.SelectedValue == "0")
                        {
                            lblUpdateMessage.Text = Localize(SelectScheduleWeek);
                            lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                            return false;
                        }
                    }
                }
                if (rbYearly.Checked)
                {
                    if (ddlMonth.SelectedValue == "0")
                    {
                        lblUpdateMessage.Text = Localize(SelectScheduleMonth);
                        lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }
                    if (txtClock3.Text == "")
                    {
                        lblUpdateMessage.Text = Localize(SelectScheduleTime);
                        lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }
                    if (txtMonthDays.Text == "")
                    {
                        lblUpdateMessage.Text = Localize(SelectScheduleMonthDate);
                        lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                lblUpdateMessage.Text = (string)Localize(ErrorMsg1);
                lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return true;
        }

        /// <summary>
        /// This function is used for validationg the configuration tab controls
        /// </summary>
        /// <returns></returns>
        private bool ValidateArchivingConfiguration()
        {

            if (lstConfigActivityTypeShared.Items.Count == 0)
            {
                lblMessage.Text = Localize(NoConfigActivitySelect);
                return false;

            }
            if (string.IsNullOrEmpty(txtArchieveActivity.Text))
            {
                lblMessage.Text = Localize(InActivity);
                return false;
            }
            if (Convert.ToInt32(txtArchieveActivity.Text) < 0)
            {
                lblMessage.Text = Localize(ActivityNotLessThenOne);
                return false;
            }

            return true;
        }

        /// <summary>
        /// This Function is used to save configuration Tab data
        /// </summary>
        public void SaveAndUpdatePlayerArchiveConfiguration()
        {
            DataTable dtSaveData = new DataTable();

            string playerArchivingRuleName = PlayerArchiveRuleName;
            int inactivityPeriod = Convert.ToInt32(txtArchieveActivity.Text);
            int timePeriodID = Convert.ToInt32(ddlDDMM.SelectedValue);
            bool purgeBalance = chkPurgeBlnc.Checked;
            bool active = true;

            List<PlayerArchivingRuleEvents> lstArchive = new List<PlayerArchivingRuleEvents>();
            int playerArchivingRuleID = 0;

            try
            {

                if (!string.IsNullOrEmpty(hidID.Value))
                    playerArchivingRuleID = Convert.ToInt32(hidID.Value);
                foreach (ListItem item in lstConfigActivityTypeShared.Items)
                {
                    PlayerArchivingRuleEvents playerArchivingRuleViews = new PlayerArchivingRuleEvents();
                    playerArchivingRuleViews.PlayerArchivingRuleID = playerArchivingRuleID;
                    playerArchivingRuleViews.PlayerArchivingEventID = Convert.ToInt32(item.Value);
                    lstArchive.Add(playerArchivingRuleViews);
                }
                dtSaveData = ConversionHelper.ToDataTable(lstArchive);
                
                playerArchivingRuleID = _dal.SaveAndUpdatePlayerArchiveConfiguration(dtSaveData, SessionUserId, playerArchivingRuleID, Convert.ToInt32(hidMenuID.Value), playerArchivingRuleName, inactivityPeriod, timePeriodID, purgeBalance, active);
                if (playerArchivingRuleID == 1 && string.IsNullOrEmpty(hidID.Value))
                {
                    hidID.Value = Convert.ToString(playerArchivingRuleID);
                    lblMessage.Text = Localize(SaveConfigurationMsg);
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    hidSelectedListName.Value = "1";
                    lblMessage.Text = Localize(UpdateConfigurationMsg);
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = (string)Localize(ErrorMsg1);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
        }

        /// <summary>
        /// This Function is used for to Upload a player archival file
        /// </summary>
        /// <param name="OperationType"></param>
        private void PlayerUpload(string operationType)
        {
            ClearArchiveData();
            
            try
            {
                string source = AppConstants.APPLICATION_NAME;
                string authorizerId = _objGetSessionInfo.LoginName;
                if (fileUploadBulk.HasFile)
                {
                    string filePath = UpLoadFilePath + fileUploadBulk.FileName;
                    string path = Server.MapPath(filePath);
                    fileUploadBulk.SaveAs(path);
                    string[] playerIds = { };

                    if (fileUploadBulk.FileName.EndsWith(FileExtension))
                    {
                        var response = ValidateFile(path);
                        var message = response.Item1;
                        if (message.Length == 0)
                        {
                            var dsFileContent = response.Item2;
                            DataTable dtPlayerIds = dsFileContent.Tables.Count > 0 ? dsFileContent.Tables[1].DefaultView.ToTable(true, PlayerId): null;
                            bool maxlegnth=false;
                            if (dtPlayerIds != null && dtPlayerIds.Rows.Count > 0)
                            {
                               
                                foreach (DataRow row in dtPlayerIds.Rows)
                                {
                                    string playerId = row.ItemArray[0].ToString();
                                    int legnth = playerId.Length;
                                    string[] resstr = playerId.Split('/');
                                    int strLegnth = playerId.Length;
                                    if(strLegnth > 12)
                                    {
                                        maxlegnth = true;
                                    }
                                }
                                if (!maxlegnth)
                                {
                                    ArchiveBulkUploadSave(dtPlayerIds, operationType, dsFileContent.Tables[DuplicateTable], authorizerId, source);
                                }
                                else
                                {
                                    lblarchiveMessage.Text = InvalidUniversalID;
                                    lblarchiveMessage.ForeColor = System.Drawing.Color.Red;
                                }
                                }
                            else
                            {
                                lblarchiveMessage.Text = BlankFile;
                                lblarchiveMessage.ForeColor = System.Drawing.Color.Red;
                            }
                           
                        }
                        else
                        {

                            lblarchiveMessage.Text = Convert.ToString(message);
                            lblarchiveMessage.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                        lblarchiveMessage.Text = Localize(ExcelFileOnly);
                        lblarchiveMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                }
                else
                {
                    lblarchiveMessage.Text = Localize(ValidExcelFile);
                    lblarchiveMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch(Exception ex)
            {
                lblarchiveMessage.Text = (string)Localize(ErrorMsg1);
                lblarchiveMessage.ForeColor = System.Drawing.Color.Red;

                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
        }

        /// <summary>
            /// Converts Excel To DataSet.
            /// </summary>
            /// <param name="fileName">Excel File Name</param>
            /// <returns>DataSet</returns>
         private DataSet ExcelAsDataSet(string fileName)
        {
            Excel.IExcelDataReader excelReader = null;
            if (fileName.ToLower().EndsWith(".xlsx"))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            DataSet result = null;
            DataTable dt = new DataTable();            
            dt.Columns.Add(PlayerId, typeof(string));

            if (excelReader != null)
            {
                excelReader.IsFirstRowAsColumnNames = true;
                result = excelReader.AsDataSet();
                
            }

            if (result != null)
            {
                foreach (DataTable table in result.Tables)
                {
                    foreach (DataRow row in table.Rows)
                    {
                        if (string.IsNullOrEmpty(row.ItemArray[0].ToString()))
                        {
                            row.Delete();
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(row.ItemArray[0].ToString().Trim()))
                            {
                                dt.Rows.Add(row.ItemArray[0].ToString().Trim());
                            }
                            
                        }
                    }
                }

                for (int i = 0; i < result.Tables.Count; i++)
                {
                    result.Tables[i].AcceptChanges();
                }
            }
            
            result.Tables.Add(dt);
            return result;
        }


        private Tuple<StringBuilder, DataSet> ValidateFile(string filePath)
        {
            string strExtension = string.Empty;
            StringBuilder message = new StringBuilder();
            DataSet dsFileContent = new DataSet();
            strExtension = Path.GetExtension(filePath);

            string path = Server.MapPath(@"Uploads");
            string actualFileName = Path.GetFileName(filePath);
            string saveFileName = Guid.NewGuid().ToString();
            string completeFilePath = Path.Combine(path, saveFileName + strExtension);

            fileUploadBulk.SaveAs(completeFilePath);
            dsFileContent = ExcelAsDataSet(completeFilePath);
            File.Delete(completeFilePath);
            if (dsFileContent == null || dsFileContent.Tables.Count == 0 || dsFileContent.Tables[0] == null || dsFileContent.Tables[0].Rows.Count == 0)
            {
                message.Append((string)GetLocalResourceObject(InvalidUploadedFile));
            }
            else if (dsFileContent.Tables[0].Columns.Count != 1)
            {
                message.Append((string)GetLocalResourceObject(NumberOfColumnAreInvalid));
            }
            else if (dsFileContent.Tables[0].Columns[0].ColumnName.Trim() != PlayerId)
            {
                message.Append((string)GetLocalResourceObject(PlayerOfColumnMissed));
            }
            if (dsFileContent.Tables.Count==2)
            {
                
                    ArrayList arrContainer = new ArrayList();
                    ArrayList arrDuplicate = new ArrayList();

                    foreach (var item in dsFileContent.Tables[ErrorTable].AsEnumerable())
                    {
                        if (arrContainer.Contains(Convert.ToString(item[0])))
                        {
                            arrDuplicate.Add(Convert.ToString(item[0]));
                        }
                        else
                        {
                           arrContainer.Add(Convert.ToString(item[0]));
                        }
                    }

                    DataTable dtDuplicateRecords = new DataTable();

                    dtDuplicateRecords.Columns.Add(UniversalPlayerID, typeof(string));
                    dtDuplicateRecords.Columns.Add(ErrorMsg2, typeof(string));

                    DataRow dr = null;

                    foreach (var item in arrDuplicate)
                    {
                    
                        dr = dtDuplicateRecords.NewRow();
                        dr[UniversalPlayerID] = Convert.ToString(item);
                        dr[ErrorMsg2] = DuplicateRecords;
                        dtDuplicateRecords.Rows.Add(dr);
                    }
                    dsFileContent.Tables.Add(dtDuplicateRecords);

                }

            return Tuple.Create(message, dsFileContent);
        }


        /// <summary>
        /// Below function is used to upload archive and unarchive file data using excel
        /// </summary>
        /// <param name="">excel file</param>
        /// <returns></returns>
        public void ArchiveBulkUploadSave(DataTable dtPlayerData, string operationType,DataTable dtDistinctRecords, string authorizerId, string source)
        {   
            DataSet ds = new DataSet();
            try
            {
                
                ds = _dal.SaveBulkPlayerArchive(dtPlayerData, SessionUserId, operationType, authorizerId, source);

                if (ds != null)
                {
                    if ((ds.Tables.Count == 2 && ds.Tables[ErrorTable].Rows.Count > 0)|| dtDistinctRecords.Rows.Count>0)
                    {
                        DataTable dtErrrorLog = new DataTable();

                        dtErrrorLog = ds.Tables[ErrorTable].Copy();
                        dtErrrorLog.Merge(dtDistinctRecords);
                        dtErrrorLog.AcceptChanges();
                        Session[Error_ResultSet] = dtErrrorLog;
                    }
                    lblTotalRecords.Text = Convert.ToString(dtPlayerData.Rows.Count+ dtDistinctRecords.Rows.Count);
                    lblProcessedRecords.Text = Convert.ToString(ds.Tables[0].Rows[0][NoOfRecordsProcessed]);
                    lblErrorRecords.Text = Convert.ToString(Convert.ToInt32(ds.Tables[0].Rows[0][NoOfErrorRecords])+ dtDistinctRecords.Rows.Count);
                    int noOfError = Convert.ToInt32(ds.Tables[0].Rows[0][NoOfErrorRecords]) + dtDistinctRecords.Rows.Count;
                    if (noOfError > 0)
                    {
                        lnkErrorFile.Visible = true;
                    }
                }
                else
                {
                    lblarchiveMessage.Text = NoDataFound;
                    lblarchiveMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {

                lblarchiveMessage.Text = (string)Localize(ErrorMsg1);
                lblarchiveMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }



        /// <summary>
        /// Below function is used to clear file upload and total records,
        /// </summary>
        /// <param name="">excel file</param>
        /// <returns></returns>
        public void ClearArchiveData()
        {
            lblarchiveMessage.Text = string.Empty;
            lblProcessedRecords.Text = string.Empty;
            lblTotalRecords.Text = string.Empty;
            lblErrorRecords.Text = string.Empty;
            lnkErrorFile.Visible = false;
            Session[Error_ResultSet] = null;
        }


        protected void lbDownloadSampleXls_Click(object sender, EventArgs e)
        {
            string sheetName = Localize(PlayerArchiveSheetName);
            string playerArchiveSampleFiles= Localize(PlayerArchiveSampleFile);

            DataTable dtDummyData = new DataTable(sheetName);
            dtDummyData.Columns.Add(PlayerId, typeof(string));
           
            
            DataRow dr = null;

            dr = dtDummyData.NewRow();
            dr[PlayerId] ="";

            dtDummyData.Rows.Add(dr);
            

            using (XLWorkbook wb = new XLWorkbook())
            {
                 
               var sheet1 = wb.Worksheets.Add(dtDummyData);
                sheet1.Table(Table1).ShowAutoFilter = false;
                sheet1.Table(Table1).Theme = XLTableTheme.None;
                sheet1.Columns().AdjustToContents();


                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = Content_Type;
                Response.AddHeader(Content_Disposition, AttachmentFile+ playerArchiveSampleFiles);
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }

        protected void btnAddArchive_Click(object sender, EventArgs e)
        {
            PlayerUpload(Aarchive);
        }

        protected void btnDonotArchive_Click(object sender, EventArgs e)
        {
            PlayerUpload(DoNotArchive);
        }


        protected void lnkError_Click(object sender, EventArgs e)
        {
            if(Session[Error_ResultSet]!=null)
            {
                string errorListSheetNames = Localize(ErrorListSheetName);
                string errorListFiles = Localize(ErrorListFile);
                DataTable dt = new DataTable(errorListSheetNames);
                dt = (DataTable)Session[Error_ResultSet];

                if(dt.Rows.Count>0)
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                                                                                          
                        var sheet1 = wb.Worksheets.Add(dt, errorListSheetNames);

                        
                        sheet1.Cell("A1").Value = PlayerId;
                        sheet1.Cell("B1").Value = ErrorMsg;
                        sheet1.Table(Table1).ShowAutoFilter = false;
                        sheet1.Table(Table1).Theme = XLTableTheme.None;
                        sheet1.Columns().AdjustToContents();

                        Response.Clear();
                        Response.Buffer = true;
                        Response.Charset = "";
                        Response.ContentType = Content_Type;
                        Response.AddHeader(Content_Disposition, AttachmentFile  + errorListFiles);
                        using (MemoryStream MyMemoryStream = new MemoryStream())
                        {
                            wb.SaveAs(MyMemoryStream);
                            MyMemoryStream.WriteTo(Response.OutputStream);
                            Response.Flush();
                            Response.End();
                        }
                    }
                }
                else
                {
                    lblarchiveMessage.Text =NoDataToDownLoad;
                    lblarchiveMessage.ForeColor = System.Drawing.Color.Red;
                }


            }
            else
            {

                lblarchiveMessage.Text = NoDataToDownLoad;
                lblarchiveMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnArchiveCanclYs_Click(object sender, EventArgs e)
        {
            fileUploadBulk.Attributes.Clear();
            ClearArchiveData();
        }
        protected void btnArchiveDlgCanclNo_Click(object sender, EventArgs e)
        {
            

        }
    }

    #endregion " All Private Functions "

}
