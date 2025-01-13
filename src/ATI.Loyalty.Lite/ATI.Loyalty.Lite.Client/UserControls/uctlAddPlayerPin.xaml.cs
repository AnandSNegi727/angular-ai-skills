using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.PlayerPin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlAddPlayerPin.xaml
    /// </summary>
    public partial class uctlAddPlayerPin : UserControl
    {
        #region Constants
        private const string PIN_REPEAT_VALIDATION_MESSAGE = "The PIN cannot be the same as previous PINs.";
        #endregion
        public uctlAddPlayerPin()
        {
            InitializeComponent();
            DialogTitleLabel.Text = App.PinStatus;
            if(App.PinStatus == "RESET PIN" && App.PinEntryMode == 2 && !App.ResetBadPin)
            {
                OldPinLabel.Visibility = Visibility.Visible;
                OldPinTextBox.Visibility = Visibility.Visible;
            }
            else
            {
                OldPinLabel.Visibility = Visibility.Collapsed;
                OldPinTextBox.Visibility = Visibility.Collapsed;
            }
            App.ResetBadPin = false;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion CloseButton_Click -->" + ex.Message);
            }
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            if (UIHelper.ValidatePlayerRestriction(Restrictions.AddOrResetPin, this.Parent))
            {
                return;
            }

            ClientManager.OverrideType = ClientManager.OverRideType.PinUpdate;
            AuthorizationBox.Visibility = Visibility.Visible;            
        }

        private void AuthorizationBox_UserConfirmed()
        {
            if (!string.IsNullOrEmpty(NewPinTextBox.Password) && !string.IsNullOrEmpty(VerifyPinTextBox.Password))
            {
                ATI.Loyalty.PlayerPin.PlayerPin objPin = new ATI.Loyalty.PlayerPin.PlayerPin();
                ClientManager clientManager = new ClientManager();
                objPin = clientManager.GetPlayerPin(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), ClientManager.EncryptionKey);
                if (!string.IsNullOrEmpty(objPin.Pin) && OldPinTextBox.Visibility == Visibility.Visible)
                {
                    if (OldPinTextBox.Password != objPin.Pin && App.PinEntryMode == 2)
                    {
                        txtError.Text = "Old PIN not valid, Cannot Process PIN Change";
                        #region Bad Pin Update
                        //update Bad Pin Count
                        objPin.BadPinCount++;
                        clientManager.UpdateBadPinCount(objPin.PinID, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, objPin.BadPinCount, ClientManager.PropertyID, "Loyalty Lite", ClientManager.LogedInUser);
                        if (objPin.BadPinCount >= clientManager.getBadPinLimitValidate())
                        {
                            List<TypeInfo> lstTransType = clientManager.GetType("UNIVERSEPINUPDATE");
                            List<TypeInfo> lstUniverseProp = clientManager.GetUniversePropCode(true);
                            DataSet dsBadPinTransaction = null;
                            int playerMod = (int)(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId)) % clientManager.getLawsModConfig();

                            DataSet ds = clientManager.GetPropertyByPropID(lstUniverseProp[0].ln_Value);
                            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                                dsBadPinTransaction = clientManager.TransactionInsert(DateTime.Now.Ticks, lstUniverseProp[0].ln_Value, objPin.PlayerID, playerMod, "1.0.0", "UNIVERSEPINUPDATE", "Universe", ClientManager.objPlayerSearch.UniversalPlayerId, Convert.ToString(ds.Tables[0].Rows[0]["CorpProp"]), lstTransType[0].Value);
                            }
                            ClientManager.Message = "PIN has been locked.";
                            App.PinStatus = "RESET PIN";
                            App.ResetBadPin = true;
                            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        }
                        #endregion
                        CancelButton_Click(null, null);
                        lblError.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        string validateMessage = ValidatePin();
                        if (!string.IsNullOrEmpty(validateMessage))
                        {
                            txtError.Text = validateMessage;
                            lblError.Visibility = Visibility.Visible;
                        }
                        else
                        {

                            if (PinCreateUpdate(objPin))
                            {
                                ClientManager.Message = "PIN Updated Successfully";
                                App.PinStatus = "RESET PIN";
                                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            }
                            else
                            {
                                ClientManager.Message = "The process did not complete successfully";
                                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            }
                        }
                    }
                }

                else if (string.IsNullOrEmpty(objPin.Pin) && objPin.PinID != 0 && OldPinTextBox.Visibility == Visibility.Visible)
                {
                    string validateMessage = ValidatePin();
                    if (!string.IsNullOrEmpty(validateMessage))
                    {
                        txtError.Text = validateMessage;
                        lblError.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        if (PinCreateUpdate(objPin))
                        {
                            ClientManager.Message = "PIN Inserted Successfully";
                            App.PinStatus = "RESET PIN";
                            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        }
                        else
                        {
                            ClientManager.Message = "The process did not complete successfully";
                            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        }

                    }
                }
                else
                {
                    string validateMessage = ValidatePin();
                    if (!string.IsNullOrEmpty(validateMessage))
                    {
                        txtError.Text = validateMessage;
                        lblError.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        if (PinCreateUpdate(objPin))
                        {
                            ClientManager.Message = "PIN Inserted Successfully";
                            App.PinStatus = "RESET PIN";
                            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        }
                        else
                        {
                            ClientManager.Message = "The process did not complete successfully";
                            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        }
                    }
                }
            }
        }
        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (AuthorizationBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddPlayerPin AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }
        private bool PinCreateUpdate(ATI.Loyalty.PlayerPin.PlayerPin objPin)
        {
            bool result = true;
            DataSet dsTransaction = null;      
            ClientManager _clientManager = new ClientManager();
            objPin.PropertyID = ClientManager.PropertyID;
            objPin.Pin = ATI.Loyalty.PlayerPin.EncryptionUtil.Encrypt(VerifyPinTextBox.Password.ToString(), ClientManager.EncryptionKey);
            objPin.TransStation = string.Empty;
            objPin.TransEmployee = ClientManager.LogedInUser;
            objPin.ModifiedBy = ClientManager.LogedInUser;
            DataSet dsPinCrUp = _clientManager.ProcessPINCreateUpdateUniverse(ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.PropertyName, objPin.Pin, ClientManager.LogedInUser, ClientManager.PropertyID, ClientManager.LogedInUser, null);
            if (dsPinCrUp != null && dsPinCrUp.Tables.Count > 0 && dsPinCrUp.Tables[0].Rows.Count > 0)
            {
                long transactionid = Convert.ToInt64(dsPinCrUp.Tables[0].Rows[0][0]);
                _clientManager.InsertOverridingLog(string.Empty, ClientManager.ValidateComments, ClientManager.LogedInUser, ClientManager.LogedInUser, string.Empty, string.Empty, Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), ClientManager.PropertyID, ClientManager.OverRideType.PinUpdate, ClientManager.LogedInUser, transactionid, ClientManager.ConfirmReasonCodeId, ClientManager.ValidatePasswordEntered);
                int playerMod = (int)(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId)) % _clientManager.getLawsModConfig();
                List<TypeInfo> lstTransType = _clientManager.GetType("UNIVERSEPINUPDATE");
                List<TypeInfo> lstUniverseProp = _clientManager.GetUniversePropCode(true);
                if (lstTransType.Count > 0 && lstUniverseProp.Count > 0)
                {                
                    DataSet ds = _clientManager.GetPropertyByPropID(lstUniverseProp[0].ln_Value);
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        dsTransaction = _clientManager.TransactionInsert(DateTime.Now.Ticks, lstUniverseProp[0].ln_Value, objPin.PlayerID, playerMod, "1.0.0", "UNIVERSEPINUPDATE", "Universe", ClientManager.objPlayerSearch.UniversalPlayerId, Convert.ToString(ds.Tables[0].Rows[0]["CorpProp"]), lstTransType[0].Value);
                        List<UC_ST_OutboundTransaction> lstTransactions = new List<UC_ST_OutboundTransaction>();
                        for (int i = 0; i < dsTransaction.Tables[0].Rows.Count; i++)
                        {
                            UC_ST_OutboundTransaction transactionObject = new UC_ST_OutboundTransaction();
                            transactionObject.MessageID = Convert.ToInt64(dsTransaction.Tables[0].Rows[i]["MessageID"]);
                            transactionObject.PropertyID = Convert.ToInt64(dsTransaction.Tables[0].Rows[i]["PropertyID"]);
                            transactionObject.PlayerID = Convert.ToInt64(dsTransaction.Tables[0].Rows[i]["PlayerID"]);
                            transactionObject.PlayerMod = Convert.ToInt32(dsTransaction.Tables[0].Rows[i]["PlayerMod"]);
                            transactionObject.OutboundQueue = dsTransaction.Tables[0].Rows[i]["OutboundQueue"].ToString();
                            transactionObject.OutboundTransactionTypeID = Convert.ToInt64(dsTransaction.Tables[0].Rows[i]["OutboundTransactionTypeID"]);
                            if (!string.IsNullOrEmpty(Convert.ToString(dsTransaction.Tables[0].Rows[i]["TransactionDateTime"])))
                            {
                                transactionObject.TransactionDateTime = Convert.ToDateTime(dsTransaction.Tables[0].Rows[i]["TransactionDateTime"]);
                            }
                            transactionObject.TransactionXML = dsTransaction.Tables[0].Rows[i]["TransactionXML"].ToString();
                            transactionObject.TransactionXML = transactionObject.TransactionXML.Replace("{OUTBOUNDTRANSACTIONID}", IdGenerator.Next().ToString());
                            if (!string.IsNullOrEmpty(Convert.ToString(dsTransaction.Tables[0].Rows[i]["CreatedDate"])))
                            {
                                transactionObject.CreatedDate = Convert.ToDateTime(dsTransaction.Tables[0].Rows[i]["CreatedDate"]);
                            }
                            transactionObject.CreatedBy = dsTransaction.Tables[0].Rows[i]["CreatedBy"].ToString();
                            if (!string.IsNullOrEmpty(Convert.ToString(dsTransaction.Tables[0].Rows[i]["UpdatedDate"])))
                            {
                                transactionObject.UpdatedDate = Convert.ToDateTime(dsTransaction.Tables[0].Rows[i]["UpdatedDate"]);
                            }
                            transactionObject.UpdatedBy = dsTransaction.Tables[0].Rows[i]["UpdatedBy"].ToString();
                            transactionObject.PropertyMod = Convert.ToInt32(dsTransaction.Tables[0].Rows[i]["PropertyMod"]);
                            lstTransactions.Add(transactionObject);
                           }
                        if(lstTransactions != null && lstTransactions.Any())
                        {
                            result = _clientManager.PublishRequestToOutbound(lstTransactions);
                        }
                        
                    }
                }

            }
            return result;
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NewPinTextBox.Password = string.Empty;
            VerifyPinTextBox.Password = string.Empty;
            OldPinTextBox.Password = string.Empty;
            lblError.Visibility = Visibility.Collapsed;
        }

        private void NewPinTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!NewPinTextBox.Password.Equals(VerifyPinTextBox.Password) && !String.IsNullOrEmpty(VerifyPinTextBox.Password))
            {
                txtError.Text = "Your New PIN and Verify PIN do not match. Please try again.";
                lblError.Visibility = Visibility.Visible;
                YesButton.IsEnabled = false;
            }
            else
            {
                lblError.Visibility = Visibility.Collapsed;
                YesButton.IsEnabled = true;
            }
        }

        private void VerifyPinTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!NewPinTextBox.Password.Equals(VerifyPinTextBox.Password))
            {
                txtError.Text = "Your New PIN and Verify PIN do not match. Please try again.";
                lblError.Visibility = Visibility.Visible;
                YesButton.IsEnabled = false;
            }
            else
            {
                lblError.Visibility = Visibility.Collapsed;
                YesButton.IsEnabled = true;
            }
        }

        private string ValidatePin()
        {
            string strPin = NewPinTextBox.Password;
            ValidatePin objValidate = new ValidatePin();
            string str_Message = string.Empty;
            DateTime? playerDOB = null;
            try
            {
                if (ClientManager.objPlayerSearch.DateOfBirth != DateTime.MinValue)
                {
                    playerDOB = ClientManager.objPlayerSearch.DateOfBirth;
                }

                if (!objValidate.HasOnlyFourDigitsInPin(strPin))
                {
                    str_Message = Client.Resources.Resource.NumericalPinValidationMsg;
                }
                else if (!objValidate.AscSeqValidation(strPin))
                {
                    str_Message = Client.Resources.Resource.ASCSequentialPinValidationMsg;
                }
                else if (!objValidate.DescSeqValidation(strPin))
                {
                    str_Message = Client.Resources.Resource.DESCSequentialPinValidationMsg;
                }
                else if (!objValidate.SameDigitVallidation(strPin))
                {
                    str_Message = Client.Resources.Resource.SameDigitPinValidationMsg;
                }
                else if (!objValidate.BirthdayCombinationValidation(strPin, Convert.ToDateTime(playerDOB)))
                {
                    str_Message = Client.Resources.Resource.BDayCombinationPinValidationMsg;
                }

                if (str_Message == string.Empty && Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId) > 0)
                {
                    bool isPlayerPinValid;
                    var _clientManager = new ClientManager();
                    string _encryptedPIN = EncryptionUtil.Encrypt(strPin, ClientManager.EncryptionKey);
                    isPlayerPinValid = _clientManager.ProcessPINRepeatValidate(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), _encryptedPIN);
                    if (!isPlayerPinValid)
                    {
                        str_Message = PIN_REPEAT_VALIDATION_MESSAGE;
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ValidatePin. -->" + ex.Message);
            }
            return str_Message;
        }

        private void NewPinTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[0-9]+");
            if (!regex.IsMatch(e.Text))
            {
                e.Handled = true;
            }
        }
        private void OldPinTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if(OldPinTextBox.Password.Length == OldPinTextBox.MaxLength)
            {
                NewPinTextBox.Focus();
            }
        }
        
        private void NewPinTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if(NewPinTextBox.Password.Length == NewPinTextBox.MaxLength)
            {
                VerifyPinTextBox.Focus();
            }
        }
        private void VerifyPinTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (VerifyPinTextBox.Password.Length == VerifyPinTextBox.MaxLength)
            {
                YesButton.Focus();
            }
        }

        private void NewPinTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = e.Key == Key.Space;
        }
    }
}
