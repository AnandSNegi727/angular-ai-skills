using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web.UI;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utitlity;
using ATI.Loyalty.PlayerPin;
using BUSINESS.SyncPlayer;
using System.Threading;
using ATI.Loyalty.Common.Shared;
using System.Web;

namespace HA.HALo.WebApp
{
    public partial class PinEntry : Page
    {
        #region Private Members
        private PlayerPin _objPin;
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

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                PlayerID = Convert.ToInt64(Session["PlayerId"]);
                if (PlayerID != 0)
                {
                    _objPin = new PlayerPin();
                    _objPin.connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ToString();
                    _objPin.PlayerID = PlayerID;
                    _objPin.EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                    _objPin.GetPin();
                }

                ConfigInfo objCinfig = ConfigDetailsDAL.Get("PINCHANGEVERIFY");
                PinEntryMode = (objCinfig.PINVERIFY != 0) ? objCinfig.PINVERIFY : 0;
                if (!IsPostBack)
                {
                    if (!string.IsNullOrEmpty(_objPin.Pin))
                    {
                        if (PinEntryMode == 2 && (Session["UnlockPin"] == null || Session["UnlockPin"].ToString() != "1"))
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "OldPinEntry", "OldPinEntry();", true);
                        else
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "NewPinEntry", "NewPinEntry();", true);
                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "NewPinEntry", "NewPinEntry();", true);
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
                ConfigInfo badPin = ConfigDetailsDAL.Get("BadPinValidateLimit");

                long propertyID = 1;
                string propcode = "";

                if (Session["DefaultProp"] != null)
                {
                    PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                    propertyID = Convert.ToInt64(Session["DefaultProp"]);
                    DataSet ds = _propertyDetailManager.GetPropertyByPropID(propertyID);
                    propcode = ds.Tables[0].Rows[0]["CorpProp"].ToString();
                }

                if (Session["UserSessionData"] != null && Session["str_UniversalPlayerID"] != null)
                {
                    SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    if (Session["DefaultProp"] != null)
                        PropId = Convert.ToInt64(Session["DefaultProp"]);
                    DataSet dsTransaction = null;
                    ConfigInfo objInfo = null;
                    int PlayerMode = 0;
                    string StrPinValidMsg = "";
                    string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                    string strUniversalPlayerId = Convert.ToString(Session["str_UniversalPlayerID"]);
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
                                    PlayerMode = (int)_objPin.PlayerID % objInfo.LAWS_ENGINE_PLAYERMOD;
                                }

                                if (lstTransType.Count > 0 && lstUniverseProp.Count > 0)
                                {
                                    PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                                    DataSet ds = _propertyDetailManager.GetPropertyByPropID(lstUniverseProp[0].ln_Value);
                                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                                    {
                                        dsBadPinTransaction = PlayerPinDAL.TransactionInsert(DateTime.Now.Ticks, lstUniverseProp[0].ln_Value, _objPin.PlayerID, PlayerMode, "1.0.0", "UNIVERSEPINUPDATE", "Universe", strUniversalPlayerId, Convert.ToString(ds.Tables[0].Rows[0]["CorpProp"]), lstTransType[0].Value);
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
                                _objPin.Pin = ATI.Loyalty.PlayerPin.EncryptionUtil.Encrypt(txtConfirmPin.Text, encryptionKey);
                                _objPin.TransStation = Request.UserHostAddress;
                                _objPin.TransEmployee = objSessionInfo.LoginName;
                                _objPin.ModifiedBy = objSessionInfo.LoginName;
                                DataSet dsPinCrUp = PlayerPinDAL.ProcessPINCreateUpdateUniverse(strUniversalPlayerId, propcode, _objPin.Pin, objSessionInfo.LoginName, propertyID, objSessionInfo.LoginName, null);
                                if (dsPinCrUp.Tables.Count > 0 && dsPinCrUp.Tables[0].Rows.Count > 0)
                                {
                                    long transactionid = Convert.ToInt64(dsPinCrUp.Tables[0].Rows[0][0]);
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('PIN Updated successfully');", true);
                                    FormDAL.InsertOverridingLog(Request.UserHostAddress, string.Empty, objSessionInfo.LoginName, objSessionInfo.LoginName, string.Empty, string.Empty, Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.PinUpdate, objSessionInfo.LoginName, transactionid, 0, 0);
                                    objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
                                    if (objInfo != null)
                                    {
                                        PlayerMode = (int)PlayerID % objInfo.LAWS_ENGINE_PLAYERMOD;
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

                                            if (dsTransaction.Tables.Count > 0 && dsTransaction.Tables[0].Rows.Count > 0)
                                            {
                                                if (Convert.ToInt64(dsTransaction.Tables[0].Rows[0][0]) != 0)
                                                {
                                                    PlayerPinDAL.TransactionControlInsert(Convert.ToInt64(dsTransaction.Tables[0].Rows[0][0]));
                                                }
                                                PushPlayerEnrollment(PlayerID, strUniversalPlayerId, propertyID);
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
                    else if (string.IsNullOrEmpty(_objPin.Pin) && _objPin.PinID != 0)
                    {

                        StrPinValidMsg = ValidatePin(txtNewPin.Text);

                        if (StrPinValidMsg == "")
                        {
                            _objPin.PropertyID = PropId;
                            _objPin.Pin = ATI.Loyalty.PlayerPin.EncryptionUtil.Encrypt(txtConfirmPin.Text, encryptionKey);
                            _objPin.TransStation = Request.UserHostAddress;
                            _objPin.TransEmployee = objSessionInfo.LoginName;
                            _objPin.ModifiedBy = objSessionInfo.LoginName;
                            DataSet dsPinCrUp = PlayerPinDAL.ProcessPINCreateUpdateUniverse(strUniversalPlayerId, propcode, _objPin.Pin, objSessionInfo.LoginName, propertyID, objSessionInfo.LoginName, null);
                            if (dsPinCrUp.Tables.Count > 0 && dsPinCrUp.Tables[0].Rows.Count > 0)
                            {
                                long transactionid = Convert.ToInt64(dsPinCrUp.Tables[0].Rows[0][0]);
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('PIN Inserted successfully');", true);
                                FormDAL.InsertOverridingLog(Request.UserHostAddress, string.Empty, objSessionInfo.LoginName, objSessionInfo.LoginName, string.Empty, string.Empty, Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.PinUpdate, objSessionInfo.LoginName, transactionid, 0, 0);
                                objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
                                if (objInfo != null)
                                {
                                    PlayerMode = (int)PlayerID % objInfo.LAWS_ENGINE_PLAYERMOD;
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

                                        if (dsTransaction.Tables.Count > 0 && dsTransaction.Tables[0].Rows.Count > 0)
                                        {
                                            if (Convert.ToInt64(dsTransaction.Tables[0].Rows[0][0]) != 0)
                                            {
                                                PlayerPinDAL.TransactionControlInsert(Convert.ToInt64(dsTransaction.Tables[0].Rows[0][0]));
                                            }
                                            PushPlayerEnrollment(PlayerID, strUniversalPlayerId, propertyID);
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
                            _objPin.Pin = ATI.Loyalty.PlayerPin.EncryptionUtil.Encrypt(txtConfirmPin.Text, encryptionKey);
                            _objPin.TransStation = Request.UserHostAddress;
                            _objPin.TransEmployee = objSessionInfo.LoginName;
                            _objPin.ModifiedBy = objSessionInfo.LoginName;
                            DataSet dsPinCrUp = PlayerPinDAL.ProcessPINCreateUpdateUniverse(strUniversalPlayerId, propcode, _objPin.Pin, objSessionInfo.LoginName, propertyID, objSessionInfo.LoginName, null);
                            if (dsPinCrUp.Tables.Count > 0 && dsPinCrUp.Tables[0].Rows.Count > 0)
                            {
                                long transactionid = Convert.ToInt64(dsPinCrUp.Tables[0].Rows[0][0]);
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "DisplayStatus", "DisplayStatus('PIN Inserted successfully');", true);
                                FormDAL.InsertOverridingLog(Request.UserHostAddress, string.Empty, objSessionInfo.LoginName, objSessionInfo.LoginName, string.Empty, string.Empty, Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.PinUpdate, objSessionInfo.LoginName, transactionid, 0, 0);
                                objInfo = ConfigDetailsDAL.Get("LAWS_ENGINE_TOTAL_PLAYERMOD");
                                if (objInfo != null)
                                {
                                    PlayerMode = (int)PlayerID % objInfo.LAWS_ENGINE_PLAYERMOD;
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

                                        if (dsTransaction.Tables.Count > 0 && dsTransaction.Tables[0].Rows.Count > 0)
                                        {
                                            if (Convert.ToInt64(dsTransaction.Tables[0].Rows[0][0]) != 0)
                                            {
                                                PlayerPinDAL.TransactionControlInsert(Convert.ToInt64(dsTransaction.Tables[0].Rows[0][0]));
                                            }
                                            PushPlayerEnrollment(PlayerID, strUniversalPlayerId, propertyID);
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
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Btnchangepwd_Click", "PinEntry.aspx.cs", ex.Message);

            }
        }

        public string ValidatePin(string StrPin)
        {
            ValidatePin objValidate = new ValidatePin();
            string strMessage = "";
            try
            {
                if (StrPin.Length >= 4)
                {
                    if (!objValidate.AscSeqValidation(StrPin))
                        strMessage = "The PIN cannot be sequential. Example 0123,1234,2345";
                    else if (!objValidate.DescSeqValidation(StrPin))
                        strMessage = "The PIN cannot be sequential. Example 0987,9876,8765...";
                    else if (!objValidate.SameDigitVallidation(StrPin))
                        strMessage = "The PIN cannot be all of the same digits. Example 0000, 1111, 2222...";
                    else if (strMessage == "")
                    {
                        if (PlayerID != 0)
                        {
                            string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                            string _encryptedPIN = ATI.Loyalty.PlayerPin.EncryptionUtil.Encrypt(txtConfirmPin.Text, encryptionKey);
                            bool isPlayerPinValid;

                            isPlayerPinValid = PlayerPinDAL.ProcessPINRepeatValidate(PlayerID, _encryptedPIN);

                            if (!isPlayerPinValid)
                            {
                                strMessage = "The PIN cannot be the same as previous PINs.";
                            }

                            if (strMessage == "")
                            {
                                DataSet dsPlayerHistory = PlayerDAL.GetPlayerHistory(PlayerID);
                                if (dsPlayerHistory.Tables.Count > 0)
                                {
                                    if (dsPlayerHistory.Tables[0].Rows.Count > 0)
                                    {
                                        if (dsPlayerHistory.Tables[0].Rows[0]["BirthDate"] != DBNull.Value)
                                        {
                                            if (!objValidate.BirthdayCombinationValidation(StrPin, Convert.ToDateTime(dsPlayerHistory.Tables[0].Rows[0]["BirthDate"])))
                                                strMessage = "The PIN cannot be a combination of the players date of birth month,day or year(MMDDYY).";
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (strMessage != "")
                    {
                        if (!string.IsNullOrEmpty(_objPin.Pin) && PinEntryMode == 2 && (Session["UnlockPin"] == null || Session["UnlockPin"].ToString() != "1"))
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "OldPinEntry", "OldPinEntry();", true);
                        else
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "NewPinEntry", "NewPinEntry();", true);
                        txtNewPin.Text = "";
                        txtConfirmPin.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidatePin", "PinEntry.aspx.cs", ex.Message);
            }
            return strMessage;
        }

        private void PushPlayerEnrollment(long playerID, string universalPlayerID, long propertyId)
        {
            try
            {
                long loginUserId;
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out loginUserId);
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];

                SyncPlayerData syncPlayer = new SyncPlayerData(playerID, universalPlayerID, "", objSessionInfo.LoginName, propertyId, true, true, true, true, false, true, true);
                syncPlayer.EnrollForeignPlayer(propertyId,loginUserId, true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ForceUpdate", "EnrollNewPlayer", ex.Message);
            }
        }
    }


}
