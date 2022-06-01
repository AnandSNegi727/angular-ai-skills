using ATI.Loyalty.PlayerPin;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    public partial class ucPlayerPin : System.Web.UI.UserControl
    {
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";
        SessionInfo _objSessionInfo;
        private const string PLAYER_PIN = "PlayerPIN";

        public string PlayerPin
        {
            get { return hdnPin.Value.Trim(); }
            set { txtEnterPIN.Text = value; txtEnterPINAgain.Text = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }
                //if(!Page.IsPostBack)
                //{
                //    txtEnterPIN.Text = string.Empty;
                //}
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ucPlayerPin", ex.Message);
            }
        }

        public void BindData()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                lblRequired.Visible = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "PIN").IsRequired;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "ucPlayerPin", ex.Message);
            }
        }

        public string Validate()
        {
            var _out = string.Empty;
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                bool playerPin = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "PIN").IsRequired;
                var sb = new StringBuilder();
                var lbl = new Label();
                if (playerPin)
                {
                    if(string.IsNullOrEmpty(txtEnterPIN.Text) && !string.IsNullOrEmpty(PlayerPin.Trim()))
                    {
                        //Due to OnFocus property on TxtEnterPin, value is non persistent sometimes.
                        //Set hidden Pin to PIN
                        txtEnterPIN.Text = PlayerPin.Trim();
                        txtEnterPINAgain.Text = PlayerPin.Trim();
                    }

                    if (FormValidator.IsRequired(txtEnterPIN, lbl, "Enter Pin"))
                    {
                        sb.Append(string.Format("{0}", ",PIN"));
                        txtEnterPIN.CssClass += " ValidationError";
                    }
                    else
                    {
                        if (txtEnterPIN.Text.Length < 4 || txtEnterPIN.Text.Length > 4)
                        {
                            sb.Append(string.Format("{0}", ",PINs must be 4 digit"));
                            txtEnterPIN.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtEnterPIN.CssClass = txtEnterPIN.CssClass.Replace("ValidationError", "");
                        }
                    }

                    if (FormValidator.IsRequired(txtEnterPINAgain, lbl, "Enter Pin Again"))
                    {
                        sb.Append(string.Format("{0}", ",Confirm PIN"));
                        txtEnterPINAgain.CssClass += " ValidationError";
                    }
                    else
                    {
                        if (txtEnterPINAgain.Text.Length < 4 || txtEnterPINAgain.Text.Length > 4)
                        {
                            sb.Append(string.Format("{0}", ",PINs Again must be 4 digit"));
                            txtEnterPINAgain.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtEnterPINAgain.CssClass = txtEnterPINAgain.CssClass.Replace("ValidationError", "");
                        }
                    }

                    if (sb.ToString() == "")
                    {
                        if (txtEnterPIN.Text.Trim()  != txtEnterPINAgain.Text.Trim())
                        {
                            sb.Append(string.Format("{0}", ",PINs Do Not Match"));
                            txtEnterPINAgain.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtEnterPINAgain.CssClass = txtEnterPINAgain.CssClass.Replace("ValidationError", "");
                        }
                    }

                    if (sb.ToString() == "")
                    {
                        string str_msg = ValidatePin();
                        sb.Append(string.Format("{0}", str_msg == string.Empty ? string.Empty : "," + str_msg));
                    }
                }
                else
                {
                    if (FormValidator.IsRequired(txtEnterPIN, lbl, "Enter Pin"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtEnterPIN.CssClass = txtEnterPIN.CssClass.Replace("ValidationError", "");
                    }
                    else
                    {
                        if (txtEnterPIN.Text.Length < 4 || txtEnterPIN.Text.Length > 4)
                        {
                            sb.Append(string.Format("{0}", ",PINs must be 4 digit"));
                            txtEnterPIN.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtEnterPIN.CssClass = txtEnterPIN.CssClass.Replace("ValidationError", "");
                        }
                    }

                    if (FormValidator.IsRequired(txtEnterPINAgain, lbl, "Enter Pin Again"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtEnterPINAgain.CssClass = txtEnterPINAgain.CssClass.Replace("ValidationError", "");
                    }
                    else
                    {
                        if (txtEnterPINAgain.Text.Length < 4 || txtEnterPINAgain.Text.Length > 4)
                        {
                            sb.Append(string.Format("{0}", ",PINs Again must be 4 digit"));
                            txtEnterPINAgain.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtEnterPINAgain.CssClass = txtEnterPINAgain.CssClass.Replace("ValidationError", "");
                        }
                    }

                    if (sb.ToString() == "")
                    {
                        if (txtEnterPIN.Text.Trim() != txtEnterPINAgain.Text.Trim())
                        {
                            sb.Append(string.Format("{0}", ",PINs Do Not Match"));
                            txtEnterPINAgain.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtEnterPINAgain.CssClass = txtEnterPINAgain.CssClass.Replace("ValidationError", "");
                        }
                    }

                    if (sb.ToString() == "")
                    {
                        string str_msg = ValidatePin();
                        sb.Append(string.Format("{0}", str_msg == string.Empty ? string.Empty : "," + str_msg));
                    }
                }
                _out = sb.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validate", "ucPlayerPin", ex.Message);
            }
            return (_out.Length > 1 ? _out : string.Empty);
        }

        public bool Save(long playerId)
        {
            bool result = false;
            try
            {              
                if (!string.IsNullOrEmpty(Session["PlayerPin"].ToString()))
                {
                    var objPin = new ATI.Loyalty.PlayerPin.PlayerPin();
                    objPin.connectionString =
                        ConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ToString();
                    objPin.PlayerID = playerId;
                    objPin.EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                    objPin.PropertyID = Convert.ToInt64(Session["DefaultProp"]);
                    objPin.Pin = Session[PLAYER_PIN].ToString();
                    objPin.TransStation = Request.UserHostAddress;
                    objPin.TransEmployee = _objSessionInfo.LoginName;
                    objPin.ModifiedBy = _objSessionInfo.LoginName;
                    objPin.Authorizer = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName;
                    result = Convert.ToBoolean(objPin.AddPin());
                    Session[PLAYER_PIN] = null;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ucPlayerPin", ex.Message);
            }           
            return result;
        }

        public string ValidatePin()
        {
            string StrPin = txtEnterPIN.Text;
            ValidatePin objValidate = new ValidatePin();
            string Str_Message = "";
            DateTime? playerDOB = null;
            try
            {
                if (Session["PlayerDOB"] != null)
                {
                    playerDOB = Convert.ToDateTime(Session["PlayerDOB"].ToString());
                }

                if (StrPin.Length == 4) 
                {
                    if (!objValidate.AscSeqValidation(StrPin))
                        Str_Message = "The PIN cannot be sequential. Example 0123 or 1234 or 2345";
                    else if (!objValidate.DescSeqValidation(StrPin))
                        Str_Message = "The PIN cannot be sequential. Example 0987 or 9876 or 8765...";
                    else if (!objValidate.SameDigitVallidation(StrPin))
                        Str_Message = "The PIN cannot be all of the same digits. Example 0000 or 1111 or 2222...";

                    if (Convert.ToDateTime(playerDOB) != DateTime.MinValue)
                    {
                        if (!objValidate.BirthdayCombinationValidation(StrPin, Convert.ToDateTime(playerDOB)))
                            Str_Message = "The PIN cannot be combination of Birth Date.";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidatePin", "ucPlayerPin", ex.Message);
            }
            return Str_Message;
        }

        protected void btnClearPIN_Click(object sender, EventArgs e)
        {
            try
            {
                txtEnterPIN.Text = string.Empty;
                txtEnterPINAgain.Text = string.Empty;
                hdnPin.Value = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnClearPIN_Click", "ucPlayerPin", ex.Message);
            }
        }

        public void RemoveValidationClass()
        {
            try
            {
                txtEnterPIN.CssClass = txtEnterPIN.CssClass.Replace("ValidationError", "");
                txtEnterPINAgain.CssClass = txtEnterPINAgain.CssClass.Replace("ValidationError", "");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("RemoveValidationClass", "ucPlayerPin", ex.Message);
            }
        }
    }
}