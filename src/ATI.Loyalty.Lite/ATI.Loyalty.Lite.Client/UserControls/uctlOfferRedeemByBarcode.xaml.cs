using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlMessageBox.xaml
    /// </summary>
    public partial class uctlOfferRedeemByBarcode : UserControl
    {
        readonly ClientManager _clientManager = new ClientManager();
        private bool _Deceased = false;
        private bool _Archived = false;
        private const string DAP_PLAYER_MSG = "Deceased player can not redeem offer";
        private const string SC_DAPOVERRIDE = "SC_DAPOVERRIDE";
        private const string ASSIGNED = "Assigned";
        private const string OFFER_ASSIGNED_SUCCESSFULLY = "Offer {0} assigned successfully to Player {1} {2}";
        private const string OFFER_CANNOT_REDEEMED = "Offer cannot be redeemed before {0}";
        private const string DAPPROPOVERRIDE = "DAPPROPOVERRIDE";
        private const string PLAYER_SUCCESSFULLY_REDEEMED = "Player {0}  {1} has successfully redeemed {2} for {3} ";
        private const string PLAYER_PROPERTYDAP = "Player is Property Dapped at this property. Offer Redemption Failed";
        private const string PROCESS_DID_NOT_COMPLETE = "This process did not complete successfully, Please contact IT.";
        private const string OFFER_SUCCESSFULLY_PLAYER = "Offer {0} assigned successfully to Player {1} {2}. ";
        private const string VIEWASSIGNPLAYERPRIVATEOFFERPERMISSION = "SC_VIEWASSIGNPLAYERPRIVATEOFFER";

        public uctlOfferRedeemByBarcode()
        {
            InitializeComponent();
            _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            _Archived= ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
        }

        /// <summary>
        /// Assign and Redeem Offers
        /// </summary>
        /// <param name="objAssignedOffer"></param>
        private void OfferRedeem(AssignedOffer objAssignedOffer)
        {
            long _lnPropId = 0;
            _lnPropId = ClientManager.PropertyID;

            if (_Deceased || _Archived)
            {
                ClientManager.Message = DAP_PLAYER_MSG;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            if (objAssignedOffer != null && objAssignedOffer.AutoRedeem)
            {
                if (UIHelper.ValidatePlayerRestriction(Restrictions.RedeemOffer, this.Parent))
                {
                    this.SetOfferAssignedMessage(objAssignedOffer);
                    return;
                }

                if (objAssignedOffer.AvailableStartDate > DateTime.Now)
                {
                    lblBarcodeMessage.Foreground = new SolidColorBrush(Colors.Black);
                    if (objAssignedOffer.ResponseMessage == ASSIGNED)
                        lblBarcodeMessage.Text =
                        String.Format(OFFER_ASSIGNED_SUCCESSFULLY,
                            objAssignedOffer.OfferName,
                            objAssignedOffer.PlayerName,
                            objAssignedOffer.UniversalPlayerID);
                    lblMsg.Content = String.Format(OFFER_CANNOT_REDEEMED,
                        Convert.ToString(objAssignedOffer.AvailableStartDate));
                }
                else
                {
                    if (objAssignedOffer.PartialRedeem)
                    {
                        lblBarcodeMessage.Text = string.Empty;
                        ClientManager.Message = string.Empty;
                        DateTime propertyNow = ClientManager.usp_UC_X_Property_CurrentDatetime(ClientManager.PropertyID);

                        if (objAssignedOffer.AvailableStartDate > propertyNow)
                        {
                            ClientManager.Message = string.Format(OFFER_CANNOT_REDEEMED, objAssignedOffer.AvailableStartDate);
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        }
                        else
                        {
                            ClientManager.CurrentSelectedOfferMasterId = objAssignedOffer.OfferMasterId;
                            ClientManager.CurrentSelectedPlayerOfferId = objAssignedOffer.PlayerOfferID;
                            UIHelper.LoadComponent(this.Parent, UIHelper.REDEEMOFFER);
                        }
                    }
                    else
                    {
                        ADGroupFunctions functionDapProp = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == DAPPROPOVERRIDE);
                        
                        bool IsDapPropOverride = functionDapProp != null ? true : false;
                        long result = _clientManager.RedeemOffer(objAssignedOffer.PlayerOfferID, objAssignedOffer.OfferValue, ClientManager.LogedInUser,null, ClientManager.PropertyID, null, Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), ClientManager.PropertyID, null
                            , ClientManager.Source, ClientManager.PropertyID, ClientManager.OverRideType.RedeemOffer.ToString(), IsDapPropOverride);
                        if (result > 0)
                        {
                            lblBarcodeMessage.Foreground = new SolidColorBrush(Colors.Black);
                            lblBarcodeMessage.Text =
                                String.Format(PLAYER_SUCCESSFULLY_REDEEMED,
                                    objAssignedOffer.PlayerName,
                                    objAssignedOffer.UniversalPlayerID,
                                    Convert.ToString(objAssignedOffer.OfferName),
                                    _clientManager.GetFormatedOfferBalance(objAssignedOffer.OfferType, objAssignedOffer.OfferValue));

                        }
                        else if (result == -1)
                        {
                            ClientManager.Message = string.Format(PLAYER_PROPERTYDAP);
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            
                        }
                        else
                        {
                            lblBarcodeMessage.Foreground = new SolidColorBrush(Colors.Red);
                            lblBarcodeMessage.Text = PROCESS_DID_NOT_COMPLETE;
                        }
                        txtBarcode.Text = string.Empty;
                        txtBarcode.Focus();
                    }
                }
            }
            else
            {
                this.SetOfferAssignedMessage(objAssignedOffer);
            }
        }

        /// <summary>
        /// Sets the offer assigned message.
        /// </summary>
        /// <param name="objAssignedOffer">The object assigned offer.</param>
        private void SetOfferAssignedMessage(AssignedOffer objAssignedOffer)
        {
            lblBarcodeMessage.Foreground = new SolidColorBrush(Colors.Black);
            if (objAssignedOffer != null)
                lblBarcodeMessage.Text =
                    String.Format(OFFER_SUCCESSFULLY_PLAYER,
                        Convert.ToString(objAssignedOffer.OfferName),
                        objAssignedOffer.PlayerName,
                        objAssignedOffer.UniversalPlayerID);
        }

        /// <summary>
        /// Auto Hit Enter If BarCode is Scanned
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtBarcode_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {
                    btnYes_OnClick(null, null);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOfferRedeemByBarcode txtBarcode_KeyDown -->" + ex.Message);
            }
        }

        /// <summary>
        /// Close PopUp and Refresh Player offer window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCancel_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PLAYEROFFERS);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOfferRedeemByBarcode CloseButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Manually asssign BarCode
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnYes_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UIHelper.ValidatePlayerRestriction(Restrictions.IssueOffer, this.Parent))
                {
                    return;
                }

                AssignedOffer objAssignedOffer = new AssignedOffer();
                lblBarcodeMessage.Text = string.Empty;
                lblMsg.Content = string.Empty;
                long _lnPropId = ClientManager.PropertyID;
                string propertyIDs = App.AssignedPropertyIDs;
                string UpdatedBy = Convert.ToString(App.UserName);
                if (txtBarcode.Text == string.Empty)
                {
                    lblBarcodeMessage.Foreground = new SolidColorBrush(Colors.Red);
                    lblBarcodeMessage.Text = "Please enter Barcode";
                    return;
                }
                else
                {
                  ADGroupFunctions  function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == VIEWASSIGNPLAYERPRIVATEOFFERPERMISSION);

                    objAssignedOffer = _clientManager.AssignedOfferByBarcode(txtBarcode.Text.Trim(), ClientManager.AccountDetails.PlayerId, UpdatedBy, _lnPropId, propertyIDs,function!=null);
                }
                if (objAssignedOffer != null && objAssignedOffer.ResponseMessage == ASSIGNED)
                {
                    OfferRedeem(objAssignedOffer);
                }
                else if (objAssignedOffer != null && string.IsNullOrWhiteSpace(objAssignedOffer.ResponseMessage))
                {
                    OfferRedeem(objAssignedOffer);
                }
                else if (objAssignedOffer != null)
                {
                    lblBarcodeMessage.Foreground = new SolidColorBrush(Colors.Red);
                    lblBarcodeMessage.Text = objAssignedOffer.ResponseMessage;
                    return;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOfferRedeemByBarcode YesButton_Click -->" + ex.ToString());
            }

        }

        /// <summary>
        /// On Control Loaded
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UctlOfferRedeemByBarcode_OnLoaded(object sender, RoutedEventArgs e)
        {
            txtBarcode.Focus();
        }
    }
}
