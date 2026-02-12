using System;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ATI.Loyalty.Lookup.Properties;
using Lookup.svcOpen;
using Lookup.Common;
using Lookup.DAL;
using Lookup.Entity;
using Lookup.Logging;
using Shared = ATI.Loyalty.Common.Shared;

namespace Lookup.UserControls
{
    /// <summary>
    /// Interaction logic for uctlRedeemBalance.xaml
    /// </summary>    
    public partial class UctlRedeemBalance : UserControl
    {
        #region Local Used Entity
        private RedeemCouponEntity RedeemCoupons
        {
            get;
            set;
        }
        private bool CouponIsScanned
        {
            get;
            set;
        }
        private string RedeemMessage
        {
            get;
            set;
        }

        private string CorpProp
        {
            get;
            set;
        }
        #endregion

        public UctlRedeemBalance()
        {
            InitializeComponent();
        }

        #region Button Events
        /// <summary>
        /// Barcode Scan and Enter Key
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtDocumentId_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                VerifyOffer(true);
            }
        }

        /// <summary>
        /// Initialize the form height
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RedeemCoupon_OnLoaded(object sender, RoutedEventArgs e)
        {
            //this.Height = 155;
        }

        /// <summary>
        /// Redeem Document ID
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnRedeem_OnClick(object sender, RoutedEventArgs e)
        {
            VerifyOffer(false);
        }

        /// <summary>
        /// Cancel
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NotificationGrid.Visibility = Visibility.Collapsed;
            ClearNotification.Visibility = Visibility.Collapsed;
            lblLongText.Text = string.Empty;
            txtDocumentId.Focus();
        }
        #endregion

        #region Custom Methods
        /// <summary>
        /// Clear All Textbox, and Collapse the OnScreen Keyboard
        /// </summary>
        public void ResetControl()
        {
            txtDocumentId.Text = string.Empty;
            txtDocumentId.Focus();
        }

        /// <summary>
        /// Check Offer Existence and expiration
        /// </summary>
        private void VerifyOffer(bool isScanned)
        {
            try
            {
                ClearNotification.Background = NotificationGrid.Background = Brushes.LightYellow;
                string requestorId = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["RequestorID"]);
                if (string.IsNullOrEmpty(txtDocumentId.Text.Trim()))
                {
                    SetMessge(string.Empty, MessageConstants.MsgEnterBarcode);
                    txtDocumentId.Text = string.Empty;
                    txtDocumentId.Focus();
                }
                else
                {
                    CorpProp = ConfigurationManager.AppSettings["CorpProp"].ToString();
                    RedeemCouponEntity _out = RedeemCouponDAL.GetOfferByBarCode(new RedeemCouponEntity
                    {
                        BarCode = txtDocumentId.Text,
                        RequestorId =
                            Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["RequestorID"])
                    }, CorpProp);

                    if (_out != null && _out.ResponseMessage != null)
                    {
                        _out.ResponseMessage = _out.ResponseMessage.Replace("\\n", "\n");
                        if(string.IsNullOrWhiteSpace(_out.OutletName))
                        {
                            _out.ResponseMessage=_out.ResponseMessage.Replace("<Location>", _out.RequestorId);
                        }
                        _out.ResponseMessage = _out.ResponseMessage.Replace("<LOCATIONDATETIME>",
                            DateTime.Now.ToString("MMMM dd, yyyy hh:mm:ss"));
                    }
                    //Active = 1
                    //Redeemed = 2
                    if (_out != null && _out.PlayerOfferId > 0 && (_out.ResponseCode == 1 || _out.ResponseCode == -3))
                    {
                        RedeemCoupons = _out;
                        CouponIsScanned = isScanned;
                        RedeemMessage = _out.ResponseMessage;
                        Shared.LoggingManager.NewCorrelationId();
                        Shared.ContextCorrelator.CurrentUniversalPlayerID = RedeemCoupons.UniversalPlayerId;
                        _out.ResponseCode = RedeemCoupon(RedeemCoupons, CouponIsScanned ? "Scanned" : "Manual");
                    }

                    else if (_out != null && _out.PlayerOfferId > 0 && (_out.ResponseCode == 2))
                    {
                        RedeemCoupons = _out;
                        CouponIsScanned = isScanned;
                        SetMessge(Convert.ToString(_out.ResponseCode), _out.ResponseMessage);
                    }
                    else
                    {
                        if (_out != null && _out.ResponseCode != 1)
                        {
                            LoggingManager.LogEvent(LogLevel.Info,
                                "User = " + Environment.UserName + ", Date/Time of Redemption = " + DateTime.Now +
                                ", Location = " + _out.OutletName + ", Document ID = " + txtDocumentId.Text +
                                ", Redeemption By = " + (isScanned ? "Scanned" : "Manual") + ", Redeemption Response = " +
                                _out.ResponseMessage);
                            SetMessge(Convert.ToString(_out.ResponseCode), _out.ResponseMessage);
                        }
                        txtDocumentId.Text = string.Empty;
                        txtDocumentId.Focus();
                    }

                    if (_out != null && _out.ResponseCode < 0)
                        ClearNotification.Background = NotificationGrid.Background = Brushes.Tomato;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex);
            }
        }

        /// <summary>
        /// Redeem Coupon
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="redeemptionType">Manual Or Scanned</param>
        private int RedeemCoupon(RedeemCouponEntity entity, string redeemptionType)
        {
            int errorCode = 1;
            try
            {
                using (var client = new OpenGatewayMessageClient())
                {
                    bool error;
                    string errmsg;
                    string clientid = System.Configuration.ConfigurationManager.AppSettings["Client"]; // "Jon";
                    string authorzationcode = App.DecryptedPassword;
                    string sessionid = client.OpenSession(out error, out errmsg, clientid, authorzationcode);
                    if (error)
                    {
                        errorCode = -1;
                        MessageBox.Show(errmsg);
                        txtDocumentId.Text = string.Empty;
                    }
                    else
                    {
                        string requestorId = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["RequestorID"]);
                        var one = client.RedeemOffer(sessionid, new PlayerOfferSettlementRequest
                        {
                            accountBalance = 0,
                            accountId = 0,
                            actualDateTime = DateTime.Now,
                            offerAmount = Convert.ToInt64(entity.Amount) * 100000,
                            offerAutoRedeem = false,
                            offerDesc = entity.OfferDescription,
                            offerExpDate = entity.ExpirationDate,
                            offerGross = Convert.ToInt64(entity.Amount) * 100000,
                            offerLocId = entity.RequestorId,
                            offerMemo = string.Format("Redeeemed at {0}", entity.RequestorId),
                            offerName = entity.OfferName,
                            offerQuantity = entity.Quantity,
                            offerStatus = "settled",
                            // employeeId = clientid,
                            employeeId = "WIDGET",
                            playerOfferId = entity.PlayerOfferId,
                            playerId = entity.UniversalPlayerId,
                            requestSource = "WIDGET",
                            gamingDate = DateTime.Now,
                        });

                        if (one.errorCode != null)
                        {
                            errorCode = -1;
                            LoggingManager.LogEvent(LogLevel.Info, "User = " + Environment.UserName + ", Date/Time of Redemption = " + DateTime.Now + ", Location = " + entity.OutletName + ", Document ID = " + txtDocumentId.Text + ", Redeemption By = " + redeemptionType + ", Redeemption Response = " + one.errorText);
                        }
                        else
                        {
                            LoggingManager.LogEvent(LogLevel.Info, "User = " + Environment.UserName + ", Date/Time of Redemption = " + DateTime.Now + ", Location = " + entity.OutletName + ", Document ID = " + txtDocumentId.Text + ", Redeemption By = " + redeemptionType + ", Redeemption Response = Success");
                            one.errorText = RedeemMessage;
                        }

                        SetMessge(errorCode.ToString(), one.errorText);
                        txtDocumentId.Text = string.Empty;
                        txtDocumentId.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                errorCode = -1;
                LoggingManager.LogEvent(LogLevel.Error,ex);
                MessageBox.Show(Settings.Default.MsgGatewayError + ex.Message);
            }

            return errorCode;
        }

        /// <summary>
        /// Set and Show Message
        /// </summary>
        /// <param name="responseCode"></param>
        /// <param name="message"></param>
        private void SetMessge(string responseCode, string message)
        {
            NotificationGrid.Visibility = Visibility.Visible;
            ClearNotification.Visibility = Visibility.Visible;

            lblLongText.Text = message;

            if (responseCode == "1" || responseCode == "2")
            {
                ClearNotification.Background = NotificationGrid.Background = Brushes.PaleGreen;
            }
        }
        #endregion
    }
}
