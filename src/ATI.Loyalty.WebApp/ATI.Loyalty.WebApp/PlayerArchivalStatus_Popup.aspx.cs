using BUSINESS.DAL;
using BUSINESS.PlayerArchivalStatusModels;
using HA.Flex.DAL;
using HA.Flex.Data;
using ATI.Loyalty.Common.Shared;
using HA.HALo.WebApp.App_Constants;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using HA.HALo.WebApp.CommonBase;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using HA.HALo.WebApp.BUSINESS;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Utilities;
using BUSINESS.Manager;
using System.Linq;
using Entity;
using EncryptionUtil = HA.HALo.WebApp.Business.EncryptionUtil;
using ATI.Loyalty.Common.Shared.Utilities;

namespace HA.HALo.WebApp
{
    public partial class PlayerArchivalStatus_Popup : BasePage
    {
        #region " Variable, Properties, Object "

        private GroupPermissionInfo objGroupPermission;
        private SessionInfo objSessionInfo;
        long playerId = 0;
        private long _overridesessionid;
        PlayerArchivalStatusDAL playerArchival = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
        DataTable dtPlayerArchivalStatus = new DataTable();
        long universePropertyId = 0;
        PlayerStatusFlagsDAL objPlayerStatusFlagsDAL = new PlayerStatusFlagsDAL();
        private const string FLAG_TYPE_ID = "FlagTypeID";
        private const string FLAG_TYPE_NAME = "FlagTypeName";
        private int SessionUserId
        {
            get
            {
                int res = 0;
                int.TryParse(Session["LoginUserId"].ToString(), out res);
                return res;
            }
        }
        #endregion " Variable, Properties "


        #region "String Constant"
        private const string PLAYER_ID = "PlayerID";
        private const string DEFAULT_PROP = "DefaultProp";
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string DECEASED = "Deceased";
        private const string RecoverPlayer = "RecoverPlayer";
        private const string DoNotArchive = "DoNotArchive";
        private const String SELECT_REASON = "SELECT_REASON";
        private const String ErrorMsg = "ErrorMsg";
        private const String ErrorMsg1 = "ErrorMsg1";
        private const String SuccessMsg = "SuccessMsg";
        private const String SuccessMessage = "SuccessMessage";
        private const String ErrorMessage = "ErrorMessage";
        private const string AD_GROUP_LIST = "ADGroupList";
        private const string AUTHORITY = "Authority";
        private const string AUTHORIZE_PLAYER = "AuthorizePlayer";
        private const string ISOVERRIDE = "IsOverride";
        private const string PLAYER_ARCHIVAL_STATUS = "PlayerArchivalStatus";
        private const string UNIVERSAL_PLAYER_ID = "str_UniversalPlayerID";
        private const string InProgressMsg = "InProgressMsg";
        private const string InProgressUnArchiveMsg = "InProgressUnArchiveMsg"; 
        private const string RemoveDoNotArchiveMessage = "RemoveDoNotArchiveMessage";
        private const string RemoveDoNotFailure = "RemoveDoNotFailure";
        private const string Archived = "Archived";
        private const string UnarchiveErrorMsg = "UnarchiveErrorMsg";
        private const string UnarchiveSuccessMsg = "UnarchiveSuccessMsg";
        private const string DapMsg = "DapMsg";
        private const string NotAllowedAccountStatus = "NotAllowedAccountStatus";
        private const string ssnMaskedValue = "XXX-XX-XXXX";
        private const string AddressValue = "AddressValue";
        private const string IdValue = "IdValue";
        private const string DONOTARCHIVEVALUE = "Do Not Archive";
        private ExclusionManagementManager _manager;
        #endregion
        private bool Dap
        {
            get
            {
                if (Session["DAP"] != null)
                {
                    return (bool)Session["DAP"];
                }
                else
                {
                    DateTime clientTime = DateTime.Now;
                    if (Session["TimeZone"] != null)
                    {
                        TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                        clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                    }
                    playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                    List<PlayerExclusionFlagStatus> exclusionFlagStatus = _manager.GetPatronExclusionsPlanStatus(playerId, clientTime);
                    if (exclusionFlagStatus != null && exclusionFlagStatus.Any())
                    {
                        var playerExclusionDap = exclusionFlagStatus.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == false).FirstOrDefault();
                        if (playerExclusionDap != null)
                        {
                            Dap = true;
                            return true;
                        }
                        else
                        {
                            Dap = false;
                            return false;
                        }
                    }
                    else
                    {
                        Dap = false;
                        return false;
                    }
                }
            }
            set
            {
                Session["DAP"] = value;
            }
        }

        PlayerManager objPlayerManager = new PlayerManager();

        private bool Deceased
        {
            get
            {
                if (Session[DECEASED] != null)
                {
                    return (bool)Session[DECEASED];
                }
                else
                {
                    playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                    Deceased = objPlayerManager.PlayerDeceased(playerId);
                    return Deceased;
                }
            }
            set
            {
                Session[DECEASED] = value;
            }
        }

        private bool IsMergeVictim
        {
            get
            {
                if (Session["IsMergeVictim"] != null)
                {
                    return (bool)Session["IsMergeVictim"];
                }
                else
                {
                    playerId = Convert.ToInt64(Session[PLAYER_ID].ToString());
                    MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                    bool result = IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(playerId);
                    return result;
                }
            }
            set
            {
                Session["IsMergeVictim"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {

            playerId = Convert.ToInt64(Session[PLAYER_ID]);       
            OverrideDAL overridedal = new OverrideDAL();
            OverRideType overRideType = OverRideType.ManualPlayerArchive;
            var manualPlayerArchive = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(overRideType))[0];
            OverRideType overRideTypeRecover = OverRideType.ManualPlayerRecovery;
            var manualPlayerRecover = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(overRideTypeRecover))[0];
            
            dtPlayerArchivalStatus = playerArchival.FetchPlayerArchivalStatus(playerId);
            if (Session[GROUP_PERMISSIONS] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
                objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
            }
            if ((Session[UNIVERSAL_PLAYER_ID] != null) && (Session[PLAYER_ID] != null))
            {
                hdUniversalPlayerId.Value = Session[UNIVERSAL_PLAYER_ID].ToString();
                hdPlayerId.Value = Session[PLAYER_ID].ToString();
            }
            if (!IsPostBack)
            {
                
                GetPlayerArchivalStatus(Convert.ToInt64(Session[PLAYER_ID]));
                if (Session[PLAYER_ID] != null)
                {
                    bool archived = false;
                    bool notarchived = false;
                    dtPlayerArchivalStatus = playerArchival.FetchPlayerArchivalStatus(playerId);
                    notarchived = Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["DoNotArchived"]);
                    archived = dtPlayerArchivalStatus.Rows[0]["Archived"].ToString() != "" ? Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"]) : false;

                    btnArchive.Enabled = archived == true ? false : true;
                    btnNotArchive.Enabled = notarchived == true ? false : true;
                    if (notarchived)
                    {
                        btnArchive.Enabled = false;
                        btnNotArchive.Text = (string)Localize(DoNotArchive);
                        btnNotArchive.Enabled = true;
                    }
                    else if (archived)
                    {

                        btnArchive.Visible = false;
                        btnRecover.Visible = true;
                        btnNotArchive.Enabled = false;
                    }
                    else if (Deceased || IsMergeVictim)
                    {
                        btnNotArchive.Enabled = false;
                    }

                }
                if (!objGroupPermission.ARCHIVEPLAYER)
                {
                    btnArchive.Enabled = false;
                }
                if (!objGroupPermission.DONOTARCHIVE)
                {
                    btnNotArchive.Enabled = false;
                }
                if (!objGroupPermission.RECOVERARCHIVEDPLAYER)
                {
                    btnRecover.Enabled = false;
                }

                if (btnRecover.Visible == true)
                {
                    ShowHideAuthorisePanel(manualPlayerRecover);
                    BindRecoveryReasonDropDown();
                }
                else
                {
                    ShowHideAuthorisePanel(manualPlayerArchive);
                    BindReasonDropDown();
                }
            }
        }
        
        protected void BindAddress(long playerId)
        {
            string decryptionKey = "", originalvalue = "";
            dynamic add = "";
            try
            {
                List<PlayerAddress> listPlayerAddress = UpdateContactInformationDAL.GetPlayerAddress(playerId);                
                if (listPlayerAddress.Count > 0)
                {
                    add = listPlayerAddress.FirstOrDefault(x => Convert.ToBoolean(x.Preferred));
                    string strAddress2 = string.IsNullOrEmpty(add.Address2) ? "" : (" " + add.Address2);
                    string strAddress3 = string.IsNullOrEmpty(add.Address3) ? "" : (" " + add.Address3);
                    string strCity = string.IsNullOrEmpty(add.City) ? "" : (" " + add.City);
                    string strState = string.IsNullOrEmpty(add.StateCode) ? "" : (", " + add.StateCode);
                    string strZip = string.IsNullOrEmpty(add.ZipCode) ? "" : (" " + add.ZipCode);
                    string strcountry = string.IsNullOrEmpty(add.CountryCode) ? "" : (", " + add.CountryCode);
                    string country = "", state="";
                    DataSet dsCountry = EnrollmentDAL.GetCountryName(add.CountryCode);
                    DataTable dtCountryName = dsCountry.Tables["Table"];
                    var countryName = from p in dtCountryName.AsEnumerable()
                                      select new {
                                         selectedCountry = p.Field<string>("CountryName")
                                      };
                    country = ", " + countryName.Select(x => x.selectedCountry).FirstOrDefault();
                    DataSet dsState = EnrollmentDAL.GetStateName(add.StateCode);
                    DataTable dtStateName = dsState.Tables["Table"];
                    var stateName = from p in dtStateName.AsEnumerable()
                                      select new
                                      {
                                          selectedState = p.Field<string>("StateCodeDesc")
                                      };
                    state = ", " + stateName.Select(x => x.selectedState).FirstOrDefault();
                    string completeaddress = add.Address1 + strAddress2 + strAddress3 + strCity + state + strZip +
                                             country;
                    txtAddress.Text = completeaddress;
                }
                else
                {
                    txtAddress.Text = (string)Localize(AddressValue);
                }
                var identifications = EnrollmentDAL.GetIdentification(playerId, null);
                long identificationTypeId = 0;
                if (identifications.Count > 0)
                {
                    var idTypeListdataSet = EnrollmentDAL.GetIdentificationTypeList(Convert.ToInt64(Session["DefaultProp"]));
                    foreach (var identi in identifications)
                    {
                        if (identi.Primary)
                        {
                            decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                            originalvalue = EncryptionUtil.Decrypt(identi.IDNumber, decryptionKey);
                            identificationTypeId = identi.IdentificationTypeId;
                            break;
                        }
                    }
                    DataTable dtIdentification = idTypeListdataSet.Tables["Table"];
                    if (originalvalue == "" || originalvalue == null)
                    {
                        identificationTypeId = identifications.Select(x => x.IdentificationTypeId).FirstOrDefault();  //Rows[0].Field<long>("IdentificationTypeID");
                        var idNumber = identifications.Select(x => x.IDNumber).FirstOrDefault(); //dtIdentification.Rows[0].Field<string>("IDNumber");
                        decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                        originalvalue = EncryptionUtil.Decrypt(idNumber, decryptionKey);                       
                    }                                                                         
                    var result = from p in dtIdentification.AsEnumerable()
                                 where p.Field<long>("IdentificationTypeID") == identificationTypeId
                                 select new
                                 {
                                     idType = p.Field<string>("IdentificationType")
                                 };
                    string idTypes = result.Select(x => x.idType).FirstOrDefault();
                    txtID.Text = idTypes + ":" + " " + originalvalue;
                }
                else
                {
                    txtID.Text = (string)Localize(IdValue);
                }
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnArchivePlayer_Click(object sender, EventArgs e)
        {
            int flag = 0;
            string operationType = "Archive";
            int userID = SessionUserId;     
            string source = AppConstants.APPLICATION_NAME;
            string authorizerID = objSessionInfo.LoginName;
            string stopCodeStatus = "P";
            string fromStopCodeStatus = "O";
            int isUniverse = 1;
            int archiveFlag = 1;
            long propertyId = universePropertyId;
            PlayerAchiveData playerArchive = new PlayerAchiveData();
            bool result = false;
            List<PlayerAchiveData> lstPlayerArchive = new List<PlayerAchiveData>();
            DataTable playerArchiveData = new DataTable();
            bool propertyResult = false;
            bool archived = false;
            try
            {
                if (Dap)
                {
                    ScriptManager.RegisterClientScriptBlock(Page, typeof(Page), DapMsg, "parent.hideModalPopup('lgCommonModalPopup1');parent.showModelPopup('Alert', '', 'warn', '" + (string)GetGlobalResourceObject("Global", NotAllowedAccountStatus).ToString() + "');", true);
                    return;
                }
                var propertyIdList = PropertyUtils.PropertyAll();
                foreach (var item in propertyIdList)
                {
                    propertyResult = PropertyUtils.IsUniverse(item.PropertyID);
                    if (propertyResult == true)
                    {
                        universePropertyId = item.PropertyID;
                        break;
                    }
                }

                long transactionid = 0;
                dtPlayerArchivalStatus = playerArchival.FetchPlayerArchivalStatus(playerId);
                bool flagArchive = dtPlayerArchivalStatus.Rows[0]["OperationType"].ToString() == "Archive" ? true : false;
                bool flagUnArchive = dtPlayerArchivalStatus.Rows[0]["OperationType"].ToString() == "UnArchive" ? true : false;
                playerArchive.UniversalPlayerID = Convert.ToString(Session[UNIVERSAL_PLAYER_ID]);
                lstPlayerArchive.Add(playerArchive);
                playerArchiveData = ConversionHelper.ToDataTable(lstPlayerArchive);
                flag = AuthorizePlayer(false);
                if (flag == 1)
                {
                    if (flagArchive)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('" + (string)Localize(InProgressMsg) + "');", true);                        
                    }
                    else if (flagUnArchive)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('" + (string)Localize(InProgressUnArchiveMsg) + "');", true);                        
                    }
                    else
                    {
                        result = playerArchival.SetPlayerArchive(playerArchiveData, operationType, userID, source, authorizerID, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, universePropertyId);
                        if (result)
                        {
                            FormDAL.InsertOverridingLog(Request.UserHostAddress, Session["AuthComments"] as string, objSessionInfo.LoginName, objSessionInfo.LoginName, string.Empty, string.Empty, Convert.ToInt64(Session[PLAYER_ID]), propertyId, OverRideType.ManualPlayerArchive, objSessionInfo.LoginName, transactionid, FormDAL.longornull(Session["AuthReason"]), FormDAL.longornull(Session["AuthPassword"]));
                            GetPlayerArchivalStatus(Convert.ToInt64(playerId));
                            dtPlayerArchivalStatus = playerArchival.FetchPlayerArchivalStatus(playerId);
                            if (dtPlayerArchivalStatus.Rows.Count > 0)
                            {
                                archived = dtPlayerArchivalStatus.Rows[0]["Archived"].ToString() != "" ? Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"]) : false;
                            }
                            if (archived)
                            {
                                Session[Archived] = true;
                                btnArchive.Visible = false;
                                btnRecover.Enabled = true;
                                btnNotArchive.Enabled = false;
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('" + (string)Localize(SuccessMsg) + "');", true);                               
                            }
                            else
                            {
                                lbl_Message.Text = (string)Localize(ErrorMsg1);
                                lbl_Message.ForeColor = System.Drawing.Color.Red;
                            }
                        }
                        else
                        {
                            lbl_Message.Text = (string)Localize(ErrorMsg);
                            lbl_Message.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lbl_Message.Text = (string)Localize(ErrorMsg);
                lbl_Message.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnUnarchivePlayer_Click(object sender, EventArgs e)
        {
            int flag = 0;
            string operationType = "UnArchive";
            int userID = SessionUserId;  
            string source = AppConstants.APPLICATION_NAME;
            string authorizerID = objSessionInfo.LoginName;
            string stopCodeStatus = "P";
            string fromStopCodeStatus = "O";
            int isUniverse = 1;
            int archiveFlag = 0;
            long propertyId = universePropertyId;
            PlayerAchiveData playerArchive = new PlayerAchiveData();
            bool result = false;
            bool propertyResult = false;
            bool unArchived = false;
            List<PlayerAchiveData> lstPlayerArchive = new List<PlayerAchiveData>();
            DataTable playerArchiveData = new DataTable();
            try
            {
                var propertyIdList = PropertyUtils.PropertyAll();
                foreach (var item in propertyIdList)
                {
                    propertyResult = PropertyUtils.IsUniverse(item.PropertyID);
                    if (propertyResult == true)
                    {
                        universePropertyId = item.PropertyID;
                        break;
                    }
                }

                long transactionid = 0;
                dtPlayerArchivalStatus = playerArchival.FetchPlayerArchivalStatus(playerId);
                bool flagUnArchive = dtPlayerArchivalStatus.Rows[0]["OperationType"].ToString() == "Archive" ? true : false;
                playerArchive.UniversalPlayerID = Convert.ToString(Session[UNIVERSAL_PLAYER_ID]);
                lstPlayerArchive.Add(playerArchive);
                playerArchiveData = ConversionHelper.ToDataTable(lstPlayerArchive);
                flag = AuthorizePlayer(true);
                if (flag == 1)
                {
                    if (flagUnArchive)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('" + (string)Localize(InProgressMsg) + "');", true);                       
                    }
                    else
                    {
                        result = playerArchival.SetPlayerArchive(playerArchiveData, operationType, userID, source, authorizerID, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, universePropertyId);
                        if (result)
                        {
                            FormDAL.InsertOverridingLog(Request.UserHostAddress, Session["AuthComments"] as string, objSessionInfo.LoginName, objSessionInfo.LoginName, string.Empty, string.Empty, Convert.ToInt64(Session[PLAYER_ID]), propertyId, OverRideType.ManualPlayerRecovery, objSessionInfo.LoginName, transactionid, FormDAL.longornull(Session["AuthReason"]), FormDAL.longornull(Session["AuthPassword"]));
                            GetPlayerArchivalStatus(Convert.ToInt64(playerId));
                            dtPlayerArchivalStatus = playerArchival.FetchPlayerArchivalStatus(playerId);
                            if (dtPlayerArchivalStatus.Rows.Count > 0)
                            {
                                unArchived = dtPlayerArchivalStatus.Rows[0]["Archived"].ToString() != "" ? Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"]) : false;
                            }                            
                            if (unArchived)
                            {
                                lbl_Message.Text = (string)Localize(UnarchiveErrorMsg);
                                lbl_Message.ForeColor = System.Drawing.Color.Red;
                            }
                            else
                            {
                                Session[Archived] = false;
                                btnArchive.Visible = true;
                                btnArchive.Enabled = true;
                                btnRecover.Visible = false;
                                btnNotArchive.Enabled = true;
                                BindAddress(playerId);
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "RecoverDisplayStatus", "RecoverDisplayStatus();", true);                               
                            }
                        }
                        else
                        {
                            lbl_Message.Text = (string)Localize(UnarchiveErrorMsg);
                            lbl_Message.ForeColor = System.Drawing.Color.Red;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                lbl_Message.Text = (string)Localize(UnarchiveErrorMsg);
                lbl_Message.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        
        protected void btnNotArchivePlayer_Click(object sender, EventArgs e)
        {
            bool result = false;
            bool notarchived = false;
            PlayerUnArchive unarchiveObj = new PlayerUnArchive();
            try
            {
                dtPlayerArchivalStatus = playerArchival.FetchPlayerArchivalStatus(playerId);
                bool flagDoNotArchive = dtPlayerArchivalStatus.Rows[0]["OperationType"].ToString() == "Archive" ? true : false;
                unarchiveObj.PlayerID = playerId;             

                long id = 0;
                DataSet dsStatus = objPlayerStatusFlagsDAL.GetPlayerStatusFlagsList(playerId);
                if (dsStatus.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsStatus.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToString(dsStatus.Tables[0].Rows[i][FLAG_TYPE_NAME]) == DONOTARCHIVEVALUE)
                        {
                            id = Convert.ToInt64(dsStatus.Tables[0].Rows[i][FLAG_TYPE_ID]);
                            break;
                        }
                    }
                }
                unarchiveObj.FlagTypeId = id;
                
                if (btnNotArchive.Text == (string)Localize(DoNotArchive))
                {
                    unarchiveObj.Active = 0;
                }
                else
                {
                    unarchiveObj.Active = 1;
                }
                unarchiveObj.CreatedBy = objSessionInfo.LoginName;
                unarchiveObj.Source = AppConstants.APPLICATION_NAME;
                unarchiveObj.SourcePropertyID = Convert.ToInt64(Session["DefaultProp"]);
                unarchiveObj.UserId = objSessionInfo.LoginName;
                unarchiveObj.AuthorizerID = objSessionInfo.LoginName;
                unarchiveObj.TransactionDate = DateTime.Now;

                if (flagDoNotArchive)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('" + (string)Localize(InProgressMsg) + "');", true);
                }
                else
                {
                    result = playerArchival.UpdateNotArchivePlayer(unarchiveObj);
                    if (result)
                    {
                        GetPlayerArchivalStatus(Convert.ToInt64(playerId));
                        dtPlayerArchivalStatus = playerArchival.FetchPlayerArchivalStatus(playerId);
                        if (dtPlayerArchivalStatus.Rows.Count > 0)
                        {
                            notarchived = dtPlayerArchivalStatus.Rows[0]["DoNotArchived"].ToString() != "" ? Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["DoNotArchived"]) : false;
                        }
                        if (notarchived)
                        {
                            btnNotArchive.Text = (string)Localize(DoNotArchive);
                            btnArchive.Enabled = false;
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('" + (string)Localize(SuccessMessage) + "');", true);
                        }
                        else
                        {

                            if (btnNotArchive.Text.ToLower() != (string)Localize(DoNotArchive).ToLower())
                            {
                                lbl_Message.Text = (string)Localize(ErrorMessage);
                                lbl_Message.ForeColor = System.Drawing.Color.Red;
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('" + (string)Localize(RemoveDoNotArchiveMessage) + "');", true);
                            }
                        }
                    }
                    else
                    {
                        if (btnNotArchive.Text.ToLower() != (string)Localize(DoNotArchive).ToLower())
                        {
                            lbl_Message.Text = (string)Localize(ErrorMessage);
                            lbl_Message.ForeColor = System.Drawing.Color.Red;
                        }
                        else
                        {
                            lbl_Message.Text = (string)Localize(RemoveDoNotFailure);
                            lbl_Message.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lbl_Message.Text = (string)Localize(ErrorMessage);
                lbl_Message.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }


        /// <summary>
        /// This function is used for fetching the archival status of a player
        /// </summary>
        /// <returns></returns>
        protected void GetPlayerArchivalStatus(long playerId)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = playerArchival.FetchPlayerArchivalStatus(playerId, Convert.ToInt64(Session["DefaultProp"]));
                if (Convert.ToString(dt.Rows[0]["PlayerLastUpdatedDate"]) == "")
                {
                    txtPlayerActivity.Text = "";
                }
                else
                {
                    var datePlayer = Convert.ToString(dt.Rows[0]["PlayerLastUpdatedDate"]);
                    DateTime dTime = DateTime.Parse(datePlayer, System.Globalization.CultureInfo.InvariantCulture);
                    txtPlayerActivity.Text = dTime.ToString("MM/dd/yyyy");

                }

                string archived = Convert.ToString(dt.Rows[0]["Archived"]);
                if (archived == "1")
                {
                    btnArchive.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void ShowHideAuthorisePanel(UC_X_OverrideType overridetype)
        {
            dvReason.Visible = overridetype.ShowReason;
            dvPass.Visible = overridetype.ShowPassword;
            dvComment.Visible = overridetype.ShowComment;
            reqReason.Visible = overridetype.RequireReason;
            reqPass.Visible = overridetype.RequirePassword;
            reqComment.Visible = overridetype.RequireComment;
            TxtAuthComment.Text = string.Empty;
            TxtAuthorisationPwd.Text = string.Empty;
        }
        private int AuthorizePlayer(bool isArchive)
        {
            DataSet dsfun = new DataSet();
            OverRideType overRideType = new OverRideType();
            int ret = 0;
            try
            {
                dsfun.Clear();
                string _GroupList = string.Empty;
                if (Session[AD_GROUP_LIST] != null)
                {
                    _GroupList = Convert.ToString(Session[AD_GROUP_LIST]);
                }
                GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
                objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                DataSet dtPermission = objGroupPermissionManager.GetFunctionPermissionswithPwdComments(_GroupList);

                if (dtPermission.Tables.Count > 0)
                    if (dtPermission.Tables[0].Rows.Count > 0)
                        Session[AUTHORITY] = dtPermission.Tables[0];
                if (isArchive)
                {
                    overRideType = OverRideType.ManualPlayerRecovery;
                }
                else
                {
                    overRideType = OverRideType.ManualPlayerArchive;
                }

                ret = 1;
                var func = new PlayerFunction() { Authorized = false, FunctionValue1 = txtPlayerActivity.Text, PlayerID = Session[PLAYER_ID] as string, PlayerFunctionType = overRideType };
                OverrideDAL overridedal = new OverrideDAL();
                var one = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(overRideType))[0];
                if ((one.ShowReason || one.ShowComment || one.ShowPassword))
                {
                    if (one.ShowPassword && one.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                    {
                        lbl_Message.Text = Localize("ENTER_PASSWORD");
                        dvMessage.Visible = true;
                        ret = -1;
                    }
                    else if (one.ShowComment && one.RequireComment && TxtAuthComment.Text == string.Empty)
                    {
                        lbl_Message.Text = Localize("ENTER_COMMENT");
                        dvMessage.Visible = true;
                        ret = -1;
                    }
                    else if (one.ShowReason && one.RequireReason && ddlReasons.SelectedValue == "0")
                    {
                        lbl_Message.Text = Localize("SELECT_REASONS");
                        dvMessage.Visible = true;
                        ret = -1;
                    }
                    else
                    {
                        bool isPasswordRequired = false;
                        if ((one.ShowPassword && one.RequirePassword && !string.IsNullOrEmpty(TxtAuthorisationPwd.Text)) || (one.ShowPassword && TxtAuthorisationPwd.Text != string.Empty))
                        {
                            isPasswordRequired = true;
                        }
                        if (DoAuthorisation(isPasswordRequired))
                        {
                            Session["AuthComments"] = TxtAuthComment.Text;
                            if (TxtAuthorisationPwd.Text != string.Empty)
                            {
                                Session["AuthPassword"] = 1;
                            }
                            else
                            {
                                Session["AuthPassword"] = 0;
                            }
                            Session["AuthReason"] = ddlReasons.SelectedValue;
                        }
                        else
                        {
                            ret = -1;
                        }
                    }
                }
                else
                {
                    Session[ISOVERRIDE] = false;
                    Session["AuthComments"] = null;
                    Session["AuthReason"] = null;
                    Session["AuthPassword"] = null;

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(PLAYER_ARCHIVAL_STATUS, AUTHORIZE_PLAYER, ex.ToString());
            }
            return ret;
        }
        private bool DoAuthorisation(bool IsPasswordRequired)
        {
            if (IsPasswordRequired)
            {
                return GetUsers();
            }
            return true;
        }

        private bool GetUsers()
        {
            bool result = true;
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lbl_Message.Text = "";
            dvMessage.Visible = false;
            string AdGroupSites = string.Empty;
            string AdSessionId = string.Empty;
            string LoginName = string.Empty;

            //Getting Session values
            SessionInfo objSessionInfoNew = new SessionInfo();
            try
            {
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                UserSessionManager objUserSessionManager = new UserSessionManager();
                UserSessionInfo objUserSessionInfo = new UserSessionInfo();
                objUserSessionInfo.Userid = objSessionInfoNew.LoginName;
                objUserSessionInfo.UpdatedDate = DateTime.Now;
                objUserSessionInfo.UpdatedBy = objSessionInfoNew.LoginName;
                objUserSessionInfo.LoginDateTime = DateTime.Now;
                objUserSessionInfo.LastActivitydatetime = DateTime.Now;
                objUserSessionInfo.IPAddress = lstrDeviceIP;
                objUserSessionInfo.UserGroups = objSessionInfoNew.ADGroups;
                objUserSessionInfo.ADGroupName = objSessionInfoNew.ADGroupName;

                if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "1")
                {
                    //SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                    Response.Redirect("Home.aspx");
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "2")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "3")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else
                {
                    result = GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (Exception ex)
            {
                result = false;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return result;
        }

        private bool GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {
            bool result = true;
            string adsgroup = null;
            string AdGroupSites = string.Empty;
            string LoginName = string.Empty;
            bool _loginSuccess = false;
            string AdSessionId = string.Empty;
            string domainName = string.Empty;
            PlayerManager objPlayerManager = new PlayerManager();

            UserSessionManager objUserSessionManager = new UserSessionManager();
            try
            {
                LoginManager objLoginManager = new LoginManager();

                #region GET ActiveDirectoryGroups

                domainName = objUserSessionInfo.ADGroupName;
                ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(domainName);
                List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, TxtAuthorisationPwd.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO

                #endregion GET ActiveDirectoryGroups

                if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {

                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }

                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    Session["ADGroupList"] = adsgroup;

                    ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                    LoginName = objUserSessionInfo.Userid;

                    ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;

                    #region Check Password Expiration

                    try
                    {
                        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                        {
                            ViewState["PasswordValidity1"] = "3";
                            Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                            string Message = "You are required to change your password at first log on"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                        }
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            _loginSuccess = true;
                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {
                            ViewState["PasswordValidity1"] = "1";

                            objUserSessionInfo.UserGroups = adsgroup;
                            _overridesessionid = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            AdSessionId = Convert.ToString(_overridesessionid);
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = "2";

                            string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        result = false;
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.ToString());
                    }

                    #endregion Check Password Expiration
                }
                else
                {
                    result = false;
                    lbl_Message.Text = "Invalid Password";
                    dvMessage.Visible = true;
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override", "Invalid Password");
                }
            }
            catch (Exception ex)
            {
                result = false;
                lbl_Message.Text = "Invalid Password";
                dvMessage.Visible = true;
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override Invalid Password", ex.ToString());
            }
            if (_loginSuccess)
            {
                SessionInfo objSessInfoNew = new SessionInfo();
                objSessInfoNew = (SessionInfo)Session["UserSessionData"];
                string entityName = string.Empty;

                SessionInfo objSessionInfoNew = new SessionInfo();
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                long _lnPropId = Convert.ToInt64(Session["DefaultProp"]);
            }
            else
            {
                result = false;
                lbl_Message.Text = "Invalid Password";
                dvMessage.Visible = true;
                ViewState["password1"] = string.Empty;
            }

            return result;
        }
        private void BindReasonDropDown()
        {
            ddlReasons.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.ManualPlayerArchive);
            ddlReasons.DataTextField = "OverrideReason";
            ddlReasons.DataValueField = "ID";
            ddlReasons.DataBind();
            ddlReasons.Items.Insert(0, new ListItem((string)Localize(SELECT_REASON), "0"));
            ddlReasons.SelectedValue = "0";
        }
        private void BindRecoveryReasonDropDown()
        {
            ddlReasons.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.ManualPlayerRecovery);
            ddlReasons.DataTextField = "OverrideReason";
            ddlReasons.DataValueField = "ID";
            ddlReasons.DataBind();
            ddlReasons.Items.Insert(0, new ListItem((string)Localize(SELECT_REASON), "0"));
            ddlReasons.SelectedValue = "0";
        }
    }
}