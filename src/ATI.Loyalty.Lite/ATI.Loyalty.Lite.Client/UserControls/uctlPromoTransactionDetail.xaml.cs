using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Linq;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared.Entity;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using Ati.Buckets.Models.BO;
using ATI.Loyalty.Lite.Client.Entities;
using System.Globalization;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPromoTransactionDetail.xaml
    /// </summary>
    public partial class uctlPromoTransactionDetail : UserControl
    {
        readonly ClientManager _clientManager = new ClientManager();

        #region Constants
        private const string NO_PROMO_TRANSACTION = "No Promo Ledger details found.";
        private const string USER_CONTROL_LOADED_MESSAGE = "uctlPromoTransactionDetail.xaml loaded.";
        private const string USER_CONTROL_LOADED_ERROR_MESSAGE = "Error in  uctlPromoTransactionDetail UserControl_Loaded.";
        private const string USER_CONTROL_UNLOADED_MESSAGE = "uctlPromoTransactionDetail.xaml unloaded.";
        private const string USER_CONTROL_UNLOADED_ERROR_MESSAGE = "Error in  uctlPromoTransactionDetail UserControl_Unloaded.";
        private const string CLOSE_BUTTON_CLICK_ERROR_MESSAGE = "Error in  uctlPromoTransactionDetail CloseButton_Click.";
        private const string BUCKET_Type = "Promo";
        private const string NOT_APPLICABLE = "NA";
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlPromoTransactionDetail"/> class.
        /// </summary>
        public uctlPromoTransactionDetail()
        {
            InitializeComponent();
            _clientManagerWrapper = new ClientManagerWrapper();
            this.DataContext = App.PromoTransactionDetail;
        }
        #endregion

        #region Variable/Property Declaration

        private IClientManagerWrapper _clientManagerWrapper;
        /// <summary>
        /// Gets or sets the client manager wrapper.
        /// </summary>
        /// <value>
        /// The client manager wrapper.
        /// </value>
        public IClientManagerWrapper ClientManagerWrapper
        {
            get { return _clientManagerWrapper; }
            set { _clientManagerWrapper = value; }
        }
        #endregion

        #region Events
        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BindPromoLedgerTransactions();
                _clientManagerWrapper.LogEvent(LogLevel.INFO, USER_CONTROL_LOADED_MESSAGE);
            }
            catch (Exception)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, USER_CONTROL_LOADED_ERROR_MESSAGE);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void BindPromoLedgerTransactions()
        {

            List<PlayerPromoTransactionDetail> promoTransactions = _clientManager.GetPlayerPromoTransactionDetail(App.PlayerPromoTransaction.TransactionID);
            if (promoTransactions != null && promoTransactions.Count > 0)
            {
                foreach (var promo in promoTransactions)
                {
                    promo.DataPrecision = App.PlayerPromoTransaction.DataPrecision;
                    promo.CurrencySymbol = App.PlayerPromoTransaction.CurrencySymbol;
                    promo.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(promo.TransactionDTO.UtcDateTime), TimeZoneInfo.Local);
                    if (promo.ExpirationDTO != null)
                    {
                        promo.ExpirationDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(promo.ExpirationDTO.Value.UtcDateTime), TimeZoneInfo.Local);
                    }
                    else
                    {
                        promo.ExpirationDateTime = null;
                    }

                    if(App.PlayerPromoTransaction != null && App.PlayerPromoTransaction.TransactionID == App.PlayerPromoTransaction.TransactionID)
                    {
                        if (promo.TransactionType.IsIn(BucketTransactionType.NCEPIn.Description(), BucketTransactionType.NCEPOut.Description(), BucketTransactionType.Reward.ToString()))
                        {
                            if (!promo.Property.Contains("Machine"))
                            {
                                promo.Property = App.PlayerPromoTransaction.Property;
                            }
                        }
                    }
                }
            }

            List<PromoTransactionsDetail> lstPromoTransactionsDetail = promoTransactions.ConvertAll(x => new PromoTransactionsDetail
            {
                TransactionDateTime = x.TransactionDateTime,
                Property = x.Property,
                TransactionType = x.TransactionType,
                Source = x.Source,
                AmountStr = GetFormattedAmount(x.Amount, x.DataPrecision, x.CurrencySymbol),
                ExpirationDateTimeStr = x.ExpirationDateTime != null ? x.ExpirationDateTime.ToString() : "NA",
                PropertyGroupID = x.PropertyGroupID,
                IsUniversal = x.PropertyGroupID == 0 ? "Y" : "N",
            });

            if (lstPromoTransactionsDetail == null || lstPromoTransactionsDetail.Count == 0)
            {
                NoTransaction.Content = NO_PROMO_TRANSACTION;
                playerLedgerXamlGrid.Visibility = Visibility.Collapsed;
            }
            else
            {
                playerLedgerXamlGrid.ItemsSource = lstPromoTransactionsDetail.OrderBy(o => o.TransactionDateTime).ToList(); ;
                playerLedgerXamlGrid.Visibility = Visibility.Visible;
                NoTransaction.Content = string.Empty;
            }
        }

        /// <summary>
        /// Handles the Unloaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _clientManagerWrapper.LogEvent(LogLevel.INFO, USER_CONTROL_UNLOADED_MESSAGE);
            }
            catch (Exception)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, USER_CONTROL_UNLOADED_ERROR_MESSAGE);
            }
        }

        /// <summary>
        /// Handles the Click event of the CloseButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                (this.Parent as Grid).Children.Remove(this);
                App.PromoTransactionDetail = null;
            }
            catch (Exception)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, CLOSE_BUTTON_CLICK_ERROR_MESSAGE);
            }
        }

        private string GetFormattedAmount(decimal amount, short precision, string currencySymbol)
        {
            string formattedAmount = string.Empty;
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            amount = (Math.Truncate(step * amount)) / step;
            if (amount >= 0)
            {
                formattedAmount = string.Format("{0}{1}", currencySymbol?.ToString() ?? string.Empty, amount.ToString(decimalFormat));
            }
            else
            {
                amount = -amount;
                formattedAmount = string.Format("{0}{1}", currencySymbol?.ToString() ?? string.Empty, amount.ToString(decimalFormat));
            }
            return formattedAmount;
        }

        #endregion
    }
}
