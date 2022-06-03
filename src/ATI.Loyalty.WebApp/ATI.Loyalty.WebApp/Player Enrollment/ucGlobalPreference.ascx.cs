using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    public partial class ucGlobalPreference : System.Web.UI.UserControl
    {
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";
        SessionInfo _objSessionInfo;
        private PlayerStatusFlags objPlayerStatusFlags = new PlayerStatusFlags();
        private PlayerStatusFlagsDAL objPlayerStatusFlagsDAL = new PlayerStatusFlagsDAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ucGlobalPreference", ex.Message);
            }
        }

        public void BindData(string control)
        {
            try
            {
                RadioButton rb = new RadioButton();
                if (control == "rbAddress")
                {
                    rb = rbAddress;
                }
                else if (control == "rbEmail")
                {
                    rb = rbEmail;
                }
                else if (control == "rbTelephone")
                {
                    rb = rbTelephone;
                }
                else if (control == "rbSocial")
                {
                    rb = rbSocial;
                }
                else if (control == "rbSMS")
                {
                    rb = rbSMS;
                }
                rb.Checked = true;

                var _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                if (Convert.ToBoolean(Session["IsCreditOrLimited"]) && !_objGroupPermission.EDITCREDITACCOUNT)
                    rbAddress.Enabled = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "ucGlobalPreference", ex.Message);
            }
        }
        public bool Save(long playerId, long addressId, long emailId, long telephoneId, long socialId, long smsId)
        {
            bool result = false;
            try
            {
                #region Player Flags

                DataSet dsStatus = EnrollmentDAL.GetPlayerStatusFlagsList(playerId);
                objPlayerStatusFlags.FlagTypeID = dsStatus.Tables[0].AsEnumerable().FirstOrDefault(x => x.Field<string>("FlagTypeName") == "Do Not Contact").Field<long>("FlagTypeID");
                objPlayerStatusFlags.Active = chckDoNotContact.Checked;
                objPlayerStatusFlags.PlayerId = playerId;
                objPlayerStatusFlags.CreatedBy = _objSessionInfo.LoginName;
                objPlayerStatusFlags.userId = _objSessionInfo.LoginName;
                objPlayerStatusFlags.authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName;
                objPlayerStatusFlags.sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;               
                objPlayerStatusFlagsDAL.UpdatePlayerStatusFlags(objPlayerStatusFlags);
                #endregion

                if (rbAddress.Checked)
                {
                    PlayerAddress lstPlayerAddress = EnrollmentDAL.GetAddress(playerId, addressId).FirstOrDefault(x => x.ID==addressId);
                    bool isTemporary = false;
                    if(lstPlayerAddress.TempAddressEndDateTime > DateTime.MinValue && lstPlayerAddress.TempAddressStartDateTime > DateTime.MinValue)
                        isTemporary = true;
                    else
                        isTemporary = false;
                    var objPlayerAddress = new PlayerAddress
                    {
                        ID = addressId,
                        Primary = true,
                        GlobalPrefrence = true,
                        UpdatedBy = _objSessionInfo.LoginName,
                        UpdatedDate = DateTime.Now,
                        Active = true,
                        OptIn = lstPlayerAddress.OptIn,
                        IsTempAddress = isTemporary,
                        PlayerId = playerId,
                        sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null,
                        userId = _objSessionInfo.LoginName,
                        authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName
                    };
                    result = Convert.ToBoolean(EnrollmentDAL.UpdateAddress(objPlayerAddress));
                }
                else if (rbEmail.Checked)
                {
                    var emailAddress = EnrollmentDAL.GetEmail(playerId, emailId).FirstOrDefault();
                    var objPlayerEmail = new PlayerEmail
                    {
                        ID = emailId,
                        Primary = true,
                        GlobalPrefrence = true,
                        UpdatedBy = _objSessionInfo.LoginName,
                        UpdatedDate = DateTime.Now,
                        Active = true,
                        OptIn = emailAddress.OptIn,
                        PlayerId = playerId,
                        sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null,
                        userId = _objSessionInfo.LoginName,
                        authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName
                    };
                    result = Convert.ToBoolean(EnrollmentDAL.UpdateEmail(objPlayerEmail));
                }
                else if (rbTelephone.Checked)
                {
                    var playerPhone = EnrollmentDAL.GetPhone(playerId, telephoneId).FirstOrDefault();
                    var objPlayerPhone = new PlayerPhone
                    {
                        ID = telephoneId,
                        Primary = true,
                        GlobalPrefrence = true,
                        UpdatedBy = _objSessionInfo.LoginName,
                        UpdatedDate = DateTime.Now,
                        Active = true,
                        OptIn = playerPhone.OptIn,
                        PlayerId = playerId,
                        sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null,
                        userId = _objSessionInfo.LoginName,
                        authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName
                    };
                    result = Convert.ToBoolean(EnrollmentDAL.UpdatePhone(objPlayerPhone));
                }
                else if (rbSocial.Checked)
                {
                    var playerSocial = EnrollmentDAL.GetSocial(playerId,socialId).FirstOrDefault();
                    var objContactSocial = new ContactSocial
                    {
                        PlayerSocialID = socialId,
                        Preferred = true,
                        GlobalPreferences = true,
                        UpdatedBy = _objSessionInfo.LoginName,
                        UpdatedDate = DateTime.Now,
                        Status = true,
                        OptIn = playerSocial.OptIn,
                        PlayerID = playerId,                                       
                    };
                    result = Convert.ToBoolean(EnrollmentDAL.UpdateSocial(objContactSocial));
                }
                else if (rbSMS.Checked)
                {
                    var playerSms = EnrollmentDAL.GetSms(playerId,smsId).FirstOrDefault();
                    var objContactSms = new ContactSMS
                    {
                        PlayerSMSID = smsId,
                        Preferred = true,
                        GlobalPreferences = true,
                        UpdatedBy = _objSessionInfo.LoginName,
                        UpdatedDate = DateTime.Now,
                        Status = true,
                        OptIn = playerSms.OptIn,
                        PlayerID = playerId,                    
                    };
                    result = Convert.ToBoolean(EnrollmentDAL.UpdateSms(objContactSms));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ucGlobalPreference", ex.Message);
            }
            return result;
        }

        public RadioButton GetRadio(string control)
        {
            RadioButton rb = new RadioButton();
            try
            {
                if (control == "rbAddress")
                {
                    rb = rbAddress;
                }
                else if (control == "rbEmail")
                {
                    rb = rbEmail;
                }
                else if (control == "rbTelephone")
                {
                    rb = rbTelephone;
                }
                else if (control == "rbSocial")
                {
                    rb = rbSocial;
                }
                else if (control == "rbSMS")
                {
                    rb = rbSMS;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRadio", "ucGlobalPreference", ex.Message);
            }
            return rb;
        }
    }
}