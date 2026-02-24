using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.PlayerPin;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS;
using BUSINESS.SyncPlayer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;

namespace ATI.Loyalty.WebApp
{
    public partial class PinEntry : BasePage
    {
        #region Private Members
        private PlayerPin.PlayerPin _objPin;
        private const string AUTH_REASON = "AuthReason";
        private const string AUTH_COMMENTS = "AuthComments";
        private const string AUTH_PASSWORD = "AuthPassword";
        private long PinEntryMode
        {
            get { return (long)ViewState["PinEntryMode"]; }
            set { ViewState["PinEntryMode"] = value; }
        }
        private long PropId
        {
            get { return (long)ViewState["PropId"]; }
            set { ViewState["PropId"] = value; }
        }
        private long PlayerID
        {
            get { return (long)ViewState["_lnPlayerID"]; }
            set { ViewState["_lnPlayerID"] = value; }
        }

        #endregion Private Members

        #region Variables
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo = null;
        #endregion Variables

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization("PINADD,PINRESET", "ADD PIN", ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    PlayerID = Convert.ToInt64(Session["PlayerId"]);
                    if (PlayerID != 0)
                    {
                        _objPin = new PlayerPin.PlayerPin();
                        _objPin.ConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
                        _objPin.PlayerID = PlayerID;
                        _objPin.EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                        _objPin.GetPin();
                    }

                    ConfigInfo objCinfig = ConfigDetailsDAL.Get("PINCHANGEVERIFY");
                    PinEntryMode = (objCinfig.PINVERIFY != 0) ? objCinfig.PINVERIFY : 0;
                    if (!IsPostBack)
                    {
                        //Changing player pin after Auth sucess
                        PlayerFunction func = Session["PlayerFunction"] as PlayerFunction;
                        if (func != null && func.PlayerFunctionType == OverRideType.PinUpdate && func.Authorized && func.PlayerID == Session["PlayerId"] as string)
                        {
                            Session["PlayerFunction"] = null;
                            txtPin.Text = func.FunctionValue1;
                            txtNewPin.Text = func.FunctionValue2;
                            txtConfirmPin.Text = func.FunctionValue3;
                            AddUpdatePlayerPin();
                        }

                        if (!string.IsNullOrEmpty(_objPin.Pin))
                        {
                            if (PinEntryMode == 2 && (Session["UnlockPin"] == null || Session["UnlockPin"].ToString() != "1"))
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "OldPinEntry", "OldPinEntry();", true);
                            else
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "NewPinEntry", "NewPinEntry();", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "NewPinEntry", "NewPinEntry();", true);
                        }                        
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "PinEntry.aspx.cs", ex.Message);

            }

        }

        protected void Btnchangepwd_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["PlayerId"] != null)
                    PlayerID = Convert.ToInt64(Session["PlayerId"]);
                if (PlayerID != 0)
                {
                    _objPin.GetPin();
                }

                if (Session["UserSessionData"] != null && Session["str_UniversalPlayerID"] != null)
                {
                    PlayerFunction func = new PlayerFunction()
                    {
                        Authorized = false,
                        FunctionValue1 = txtPin.Text,
                        FunctionValue2 = txtNewPin.Text,
                        FunctionValue3 = txtConfirmPin.Text,
                        FunctionValue4 = _objPin.Pin == null ? "ADD PIN" : "RESET PIN",
                        FunctionValue5= _objPin.Pin == null ? "275px" : "350px",
                        PlayerID = Session["PlayerId"] as string,
                        PlayerFunctionType = OverRideType.PinUpdate
                    };

                    string js = FormDAL.OverrideJS(OverRideType.PinUpdate);
                    if (js != string.Empty)
                    {
                        Session["PlayerFunction"] = func;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", js, true);
                    }
                    else
                    {                       
                        AddUpdatePlayerPin();
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Btnchangepwd_Click", "PinEntry.aspx.cs", ex.Message);

            }
        }

        private void AddUpdatePlayerPin()
        {
            long loginUserId;
            var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
            long.TryParse(loginId, out loginUserId);
            ConfigInfo badPin = ConfigDetailsDAL.Get("BadPinValidateLimit");
            PublishHelper publishHelper = new PublishHelper();
            DataSet dsTransaction = null;
            ConfigInfo objInfo = null;
            int PlayerMode = 0;
            string StrPinValidMsg = "";

            string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
            string strUniversalPlayerId = Convert.ToString(Session["str_UniversalPlayerID"]);

            long propertyID = 1;
            string propcode = "";

            if (Session["DefaultProp"] != null)
            {
                PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                propertyID = Convert.ToInt64(Session["DefaultProp"]);
                DataSet ds = _propertyDetailManager.GetPropertyByPropID(propertyID);
                propcode = ds.Tables[0].Rows[0]["CorpProp"].ToString();
            }
            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (Session["DefaultProp"] != null)
                PropId = Convert.ToInt64(Session["DefaultProp"]);

            if (txtNewPin.Text != txtConfirmPin.Text)
            {
                lblError.Text = "Your New PIN and Verify PIN \n do not match. Please try again.";
                if (!string.IsNullOrEmpty(_objPin.Pin) && PinEntryMode == 2 && (Session["UnlockPin"] == null || Session["UnlockPin"].ToString() != "1"))
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "OldPinEntry", "OldPinEntry();", true);
                }
            }
            else if (!string.IsNullOrEmpty(_objPin.Pin))
            {
                if (txtPin.Text != _objPin.Pin && PinEntryMode == 2 && (Session["UnlockPin"] == null || Session["UnlockPin"].ToString() != "1"))
                {
                    lblError.Text = "Old PIN not valid, Cannot Process PIN Change";
                    #region Bad Pin Update
                    //update Bad Pin Count
                    _objPin.BadPinCount++;
                    PlayerPinDAL.UpdateBadPinCount(_objPin.PinID, strUniversalPlayerId, objSessionInfo.LoginName, _objPin.BadPinCount, propertyID, GlobalConstants.OasisLoyaltyApp, objSessionInfo.LoginName);
                    if (_objPin.BadPinCount >= badPin.BadPinLimitValidate)
                    {
                        List<TypeInfo> lstTransType = PlayerPinDAL.GetType("UNIVERSEPINUPDATE");
                        List<TypeInfo> lstUniverseProp = PlayerPinDAL.GetUniversePropCode(true);
                        DataSet dsBadPinTransaction = null;
                        objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
                        if (objInfo != null)
                        {
                            PlayerMode = (int)_objPin.PlayerID % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                        }

                        if (lstTransType.Count > 0 && lstUniverseProp.Count > 0)
                        {
                            PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                            DataSet ds = _propertyDetailManager.GetPropertyByPropID(lstUniverseProp[0].ln_Value);
                            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                                dsBadPinTransaction = PlayerPinDAL.TransactionInsert(DateTime.Now.Ticks, lstUniverseProp[0].ln_Value, _objPin.PlayerID, PlayerMode, "1.0.0", "UNIVERSEPINUPDATE", "Universe", strUniversalPlayerId, Convert.ToString(ds.Tables[0].Rows[0]["CorpProp"]), lstTransType[0].Value);
                                if (dsBadPinTransaction != null && dsBadPinTransaction.Tables.Count > 0)
                                {
                                    publishHelper.PublishMessageToOutbound(dsBadPinTransaction, string.Empty, loginUserId);
                                }
                            }
                        }
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('PIN has been locked.');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "OldPinEntry", "OldPinEntry();", true);
                    }
                    #endregion

                }
                else
                {
                    StrPinValidMsg = ValidatePin(txtNewPin.Text);
                    if (StrPinValidMsg == "")
                    {
                        _objPin.PropertyID = PropId;
                        _objPin.Pin = PlayerPin.EncryptionUtil.Encrypt(txtConfirmPin.Text, encryptionKey);
                        _objPin.TransStation = Request.UserHostAddress;
                        _objPin.TransEmployee = objSessionInfo.LoginName;
                        _objPin.ModifiedBy = objSessionInfo.LoginName;
                        DataSet dsPinCrUp = PlayerPinDAL.ProcessPINCreateUpdateUniverse(strUniversalPlayerId, propcode, _objPin.Pin, objSessionInfo.LoginName, propertyID, objSessionInfo.LoginName, null);
                        if (dsPinCrUp.Tables.Count > 0 && dsPinCrUp.Tables[0].Rows.Count > 0)
                        {
                            long transactionid = Convert.ToInt64(dsPinCrUp.Tables[0].Rows[0][0]);
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('PIN Updated successfully');", true);
                            FormDAL.InsertOverridingLog(Request.UserHostAddress, Session[AUTH_COMMENTS] as string, objSessionInfo.LoginName, objSessionInfo.LoginName, string.Empty, string.Empty, Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.PinUpdate, objSessionInfo.LoginName, transactionid, FormDAL.longornull(Session[AUTH_REASON]), FormDAL.longornull(Session[AUTH_PASSWORD]));
                            objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
                            if (objInfo != null)
                            {
                                PlayerMode = (int)PlayerID % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                            }
                            List<TypeInfo> lstTransType = PlayerPinDAL.GetType("UNIVERSEPINUPDATE");
                            List<TypeInfo> lstUniverseProp = PlayerPinDAL.GetUniversePropCode(true);

                            if (lstTransType.Count > 0 && lstUniverseProp.Count > 0)
                            {
                                PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                                DataSet ds = _propertyDetailManager.GetPropertyByPropID(lstUniverseProp[0].ln_Value);
                                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                                {
                                    dsTransaction = PlayerPinDAL.TransactionInsert(DateTime.Now.Ticks, lstUniverseProp[0].ln_Value, _objPin.PlayerID, PlayerMode, "1.0.0", "UNIVERSEPINUPDATE", "Universe", strUniversalPlayerId, Convert.ToString(ds.Tables[0].Rows[0]["CorpProp"]), lstTransType[0].Value);

                                    if (dsTransaction != null && dsTransaction.Tables.Count > 0)
                                    {
                                        publishHelper.PublishMessageToOutbound(dsTransaction, string.Empty, loginUserId);
                                    }
                                }
                            }
                        }
                        Session["UnlockPin"] = null;
                    }
                    else
                    {
                        lblError.Text = StrPinValidMsg;
                    }
                }
            }
            else if (string.IsNullOrEmpty(_objPin.Pin) && _objPin.PinID != 0)
            {

                StrPinValidMsg = ValidatePin(txtNewPin.Text);

                if (StrPinValidMsg == "")
                {
                    _objPin.PropertyID = PropId;
                    _objPin.Pin = PlayerPin.EncryptionUtil.Encrypt(txtConfirmPin.Text, encryptionKey);
                    _objPin.TransStation = Request.UserHostAddress;
                    _objPin.TransEmployee = objSessionInfo.LoginName;
                    _objPin.ModifiedBy = objSessionInfo.LoginName;
                    DataSet dsPinCrUp = PlayerPinDAL.ProcessPINCreateUpdateUniverse(strUniversalPlayerId, propcode, _objPin.Pin, objSessionInfo.LoginName, propertyID, objSessionInfo.LoginName, null);
                    if (dsPinCrUp.Tables.Count > 0 && dsPinCrUp.Tables[0].Rows.Count > 0)
                    {
                        long transactionid = Convert.ToInt64(dsPinCrUp.Tables[0].Rows[0][0]);
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('PIN Inserted successfully');", true);
                        FormDAL.InsertOverridingLog(Request.UserHostAddress, Session[AUTH_COMMENTS] as string, objSessionInfo.LoginName, objSessionInfo.LoginName, string.Empty, string.Empty, Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.PinUpdate, objSessionInfo.LoginName, transactionid, FormDAL.longornull(Session[AUTH_REASON]), FormDAL.longornull(Session[AUTH_PASSWORD]));
                        objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
                        if (objInfo != null)
                        {
                            PlayerMode = (int)PlayerID % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                        }
                        List<TypeInfo> lstTransType = PlayerPinDAL.GetType("UNIVERSEPINUPDATE");
                        List<TypeInfo> lstUniverseProp = PlayerPinDAL.GetUniversePropCode(true);

                        if (lstTransType.Count > 0 && lstUniverseProp.Count > 0)
                        {
                            PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                            DataSet ds = _propertyDetailManager.GetPropertyByPropID(lstUniverseProp[0].ln_Value);
                            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                                dsTransaction = PlayerPinDAL.TransactionInsert(DateTime.Now.Ticks, lstUniverseProp[0].ln_Value, _objPin.PlayerID, PlayerMode, "1.0.0", "UNIVERSEPINUPDATE", "Universe", strUniversalPlayerId, Convert.ToString(ds.Tables[0].Rows[0]["CorpProp"]), lstTransType[0].Value);

                                if (dsTransaction != null && dsTransaction.Tables.Count > 0)
                                {
                                    publishHelper.PublishMessageToOutbound(dsTransaction, string.Empty, loginUserId);
                                }
                            }
                        }
                    }
                }
                else
                {
                    lblError.Text = StrPinValidMsg;
                }
            }
            else
            {

                StrPinValidMsg = ValidatePin(txtNewPin.Text);

                if (StrPinValidMsg == "")
                {
                    _objPin.PropertyID = PropId;
                    _objPin.Pin = PlayerPin.EncryptionUtil.Encrypt(txtConfirmPin.Text, encryptionKey);
                    _objPin.TransStation = Request.UserHostAddress;
                    _objPin.TransEmployee = objSessionInfo.LoginName;
                    _objPin.ModifiedBy = objSessionInfo.LoginName;
                    DataSet dsPinCrUp = PlayerPinDAL.ProcessPINCreateUpdateUniverse(strUniversalPlayerId, propcode, _objPin.Pin, objSessionInfo.LoginName, propertyID, objSessionInfo.LoginName, null);
                    if (dsPinCrUp.Tables.Count > 0 && dsPinCrUp.Tables[0].Rows.Count > 0)
                    {
                        long transactionid = Convert.ToInt64(dsPinCrUp.Tables[0].Rows[0][0]);
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('PIN Inserted successfully');", true);
                        FormDAL.InsertOverridingLog(Request.UserHostAddress, Session[AUTH_COMMENTS] as string, objSessionInfo.LoginName, objSessionInfo.LoginName, string.Empty, string.Empty, Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.PinUpdate, objSessionInfo.LoginName, transactionid, FormDAL.longornull(Session[AUTH_REASON]), FormDAL.longornull(Session[AUTH_PASSWORD]));
                        objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
                        if (objInfo != null)
                        {
                            PlayerMode = (int)PlayerID % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                        }
                        List<TypeInfo> lstTransType = PlayerPinDAL.GetType("UNIVERSEPINUPDATE");
                        List<TypeInfo> lstUniverseProp = PlayerPinDAL.GetUniversePropCode(true);

                        if (lstTransType.Count > 0 && lstUniverseProp.Count > 0)
                        {
                            PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                            DataSet ds = _propertyDetailManager.GetPropertyByPropID(lstUniverseProp[0].ln_Value);
                            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                                dsTransaction = PlayerPinDAL.TransactionInsert(DateTime.Now.Ticks, lstUniverseProp[0].Value, PlayerID, PlayerMode, "1.0.0", "UNIVERSEPINUPDATE", "Universe", strUniversalPlayerId, Convert.ToString(ds.Tables[0].Rows[0]["CorpProp"]), lstTransType[0].Value);
                                if (dsTransaction != null && dsTransaction.Tables.Count > 0)
                                {
                                    publishHelper.PublishMessageToOutbound(dsTransaction, string.Empty, loginUserId);
                                }
                            }
                        }
                    }
                }
                else
                {
                    lblError.Text = StrPinValidMsg;
                }
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }        

        private string ValidatePin(string strPin)
        {
            ValidatePin objValidate = new ValidatePin();
            string strMessage = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(strPin))
                {
                    if (!objValidate.HasOnlyFourDigitsInPin(strPin))
                        strMessage = (string)this.GetGlobalResourceObject(AppConstants.GlobalResourceKey, AppConstants.NumericalPinValidationMsgKey).ToString();
                    else if (!objValidate.AscSeqValidation(strPin))
                        strMessage = (string)this.GetGlobalResourceObject(AppConstants.GlobalResourceKey, AppConstants.ASCSequentialPinValidationMsgKey).ToString();
                    else if (!objValidate.DescSeqValidation(strPin))
                        strMessage = (string)this.GetGlobalResourceObject(AppConstants.GlobalResourceKey, AppConstants.DESCSequentialPinValidationMsgKey).ToString();
                    else if (!objValidate.SameDigitVallidation(strPin))
                        strMessage = (string)this.GetGlobalResourceObject(AppConstants.GlobalResourceKey, AppConstants.SameDigitPinValidationMsgKey).ToString();

                    if (string.IsNullOrWhiteSpace(strMessage) && PlayerID != 0)
                    {
                        string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                        string _encryptedPIN = PlayerPin.EncryptionUtil.Encrypt(txtConfirmPin.Text, encryptionKey);
                        bool isPlayerPinValid = PlayerPinDAL.ProcessPINRepeatValidate(PlayerID, _encryptedPIN);
                        if (!isPlayerPinValid)
                        {
                            strMessage = (string)this.GetGlobalResourceObject(AppConstants.GlobalResourceKey, AppConstants.SameAsPreviousPinValidationMsg).ToString();
                        }

                        if (string.IsNullOrWhiteSpace(strMessage))
                        {
                            DataSet dsPlayerHistory = PlayerDAL.GetPlayerHistory(PlayerID);
                            if (dsPlayerHistory.Tables.Count > 0)
                            {
                                if (dsPlayerHistory.Tables[0].Rows.Count > 0)
                                {
                                    if (dsPlayerHistory.Tables[0].Rows[0]["BirthDate"] != DBNull.Value)
                                    {
                                        if (!objValidate.BirthdayCombinationValidation(strPin, Convert.ToDateTime(dsPlayerHistory.Tables[0].Rows[0]["BirthDate"])))
                                            strMessage = (string)this.GetGlobalResourceObject(AppConstants.GlobalResourceKey, AppConstants.BDayCombinationPinValidationMsgKey).ToString();
                                    }
                                }
                            }
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(strMessage))
                    {
                        if (!string.IsNullOrEmpty(_objPin.Pin) && PinEntryMode == 2 && (Session["UnlockPin"] == null || Session["UnlockPin"].ToString() != "1"))
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "OldPinEntry", "OldPinEntry();", true);
                        else
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "NewPinEntry", "NewPinEntry();", true);
                        txtNewPin.Text = string.Empty;
                        txtConfirmPin.Text = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidatePin", "PinEntry.aspx.cs", ex.ToString());
            }

            return strMessage;
        }

        private void DeliveryPlayerEnrollment(long playerID, string universalPlayerID, long propertyId)
        {
            try
            {
                long loginUserId;
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out loginUserId);
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];

                SyncPlayerData syncPlayer = new SyncPlayerData(playerID, universalPlayerID, "", objSessionInfo.LoginName, propertyId, true, true, true, true, false, true, true);
                syncPlayer.EnrollForeignPlayer(propertyId, loginUserId, true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ForceUpdate", "EnrollNewPlayer", ex.Message);
            }
        }
    }

}
