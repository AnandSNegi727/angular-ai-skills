using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.PlayerPin;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.UserControls;
using ATI.Loyalty.WebApp.Utitlity;
using System;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    public partial class ucPlayerPin : BaseUserControl
    {
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";
        SessionInfo _objSessionInfo;
        private const string PLAYER_PIN = "PlayerPIN";

        public string PlayerPin
        {
            get { return hdnPin.Value.Trim(); }
            set { txtEnterPIN.Text = value; }

        }

        public string PlayerPinAgain
        {
            get { return hdnPinAgain.Value.Trim(); }
            set { txtEnterPINAgain.Text = value; }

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
                if (string.IsNullOrEmpty(txtEnterPIN.Text) && !string.IsNullOrEmpty(PlayerPin.Trim()))
                {
                    //Due to OnFocus property on TxtEnterPin, value is non persistent sometimes.
                    //Set hidden Pin to PIN
                    txtEnterPIN.Text = PlayerPin.Trim();
                    txtEnterPINAgain.Text = PlayerPinAgain.Trim();
                }
                if (playerPin)
                {
                    if (FormValidator.IsRequired(txtEnterPIN, lbl, "Enter Pin"))
                    {
                        sb.Append(string.Format("{0}", ",PIN"));
                        txtEnterPIN.CssClass += " ValidationError";
                    }
                    else
                    {
                        if (txtEnterPIN.Text.Length < 4 || txtEnterPIN.Text.Length > 4)
                        {
                            sb.Append($",{this.Globalize(AppConstants.NumericalPinValidationMsgKey, AppConstants.GlobalResourceKey)}");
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
                            sb.Append($",{this.Globalize(AppConstants.NumericalPinValidationMsgKey, AppConstants.GlobalResourceKey)}");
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
                            sb.Append($",{this.Globalize(AppConstants.NumericalPinValidationMsgKey, AppConstants.GlobalResourceKey)}");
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
                            sb.Append($",{this.Globalize(AppConstants.NumericalPinValidationMsgKey, AppConstants.GlobalResourceKey)}");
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
                    var objPin = new PlayerPin.PlayerPin();
                    objPin.ConnectionString =
                        ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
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

        private string ValidatePin()
        {
            string strPin = txtEnterPIN.Text;
            ValidatePin objValidate = new ValidatePin();
            string str_Message = string.Empty;
            DateTime? playerDOB = null;
            try
            {
                if (Session["PlayerDOB"] != null)
                {
                    playerDOB = Convert.ToDateTime(Session["PlayerDOB"].ToString());
                }

                if (!string.IsNullOrEmpty(strPin))
                {
                    if (!objValidate.HasOnlyFourDigitsInPin(strPin))
                        str_Message = this.Globalize(AppConstants.NumericalPinValidationMsgKey, AppConstants.GlobalResourceKey);
                    else if (!objValidate.AscSeqValidation(strPin))
                        str_Message = this.Globalize(AppConstants.ASCSequentialPinValidationMsgKey, AppConstants.GlobalResourceKey);
                    else if (!objValidate.DescSeqValidation(strPin))
                        str_Message = this.Globalize(AppConstants.DESCSequentialPinValidationMsgKey, AppConstants.GlobalResourceKey);
                    else if (!objValidate.SameDigitVallidation(strPin))
                        str_Message = this.Globalize(AppConstants.SameDigitPinValidationMsgKey, AppConstants.GlobalResourceKey);
                    else if (Convert.ToDateTime(playerDOB) != DateTime.MinValue
                        && !objValidate.BirthdayCombinationValidation(strPin, Convert.ToDateTime(playerDOB)))
                    {
                        str_Message = this.Globalize(AppConstants.BDayCombinationPinValidationMsgKey, AppConstants.GlobalResourceKey);
                    } 
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidatePin", "ucPlayerPin", ex.ToString());
            }
            return str_Message;
        }

        protected void btnClearPIN_Click(object sender, EventArgs e)
        {
            try
            {
                txtEnterPIN.Text = string.Empty;
                txtEnterPINAgain.Text = string.Empty;
                hdnPin.Value = string.Empty;
                hdnPinAgain.Value = string.Empty;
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