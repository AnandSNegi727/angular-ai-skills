using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Entities;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using static System.String;
using TransactionType = ATI.Loyalty.Lite.Entity.Enums.TransactionType;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPromoTransactions.xaml
    /// </summary>
    public partial class uctlPromoTransactions : UserControl
    {
        readonly ClientManager _clientManager = new ClientManager();

        #region Constants
        private const string NO_PROMO_TRANSACTION = "No Promo Transactions found.";
        private const string USER_CONTROL_LOADED_MESSAGE = "uctlPromoTransactions.xaml loaded.";
        private const string USER_CONTROL_LOADED_ERROR_MESSAGE = "Error in  uctlPromoTransactions UserControl_Loaded.";
        private const string USER_CONTROL_UNLOADED_MESSAGE = "uctlPromoTransactions.xaml unloaded.";
        private const string USER_CONTROL_UNLOADED_ERROR_MESSAGE = "Error in  uctlPromoTransactions UserControl_Unloaded.";
        private const string CLOSE_BUTTON_CLICK_ERROR_MESSAGE = "Error in  uctlPromoTransactions CloseButton_Click.";
        private const string NOT_APPLICABLE = "NA";
        private const string CELL_STYLE = "LinkStyle";
        private const string ASSET_NUMBER = "Asset Number";
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlPromoTransactions"/> class.
        /// </summary>
        public uctlPromoTransactions()
        {
            InitializeComponent();
            _clientManagerWrapper = new ClientManagerWrapper();
        }
        #endregion

        #region Variable/Property Declaration

        /// <summary>
        /// The client manager wrapper
        /// </summary>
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
                DialogTitleLabel.Text = Format($"{_clientManagerWrapper.AccountDetailInfo.PlayerName}                    {_clientManagerWrapper.AccountDetailInfo.UniversalId}");
                BindMasterData();
                BindPromoTransactions();

                _clientManagerWrapper.LogEvent(LogLevel.INFO, USER_CONTROL_LOADED_MESSAGE);
            }
            catch (Exception)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, USER_CONTROL_LOADED_ERROR_MESSAGE);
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
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception)
            {
                _clientManagerWrapper.LogEvent(LogLevel.ERROR, CLOSE_BUTTON_CLICK_ERROR_MESSAGE);
            }
        }

        /// <summary>
        /// Handles the CellClicked event of the PlayerPointXamlGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="Infragistics.Controls.Grids.CellClickedEventArgs"/> instance containing the event data.</param>
        private void PlayerPointXamlGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            if (e.Cell.Column.Key.Equals("TransactionDateTime", StringComparison.InvariantCultureIgnoreCase))
            {
                App.PlayerPromoTransaction = (PlayerPromoTransactions)this.playerPointXamlGrid.ActiveItem;
                if (App.PlayerPromoTransaction.TransactionID != 0)
                {
                    UIHelper.LoadComponent(this.Parent, UIHelper.PromoTransactionDetail);
                }
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Binds the promo transactions.
        /// </summary>
        private void BindPromoTransactions()
        {
            #region Get Promo Transactions Search Option
            var source = string.Empty;
            var transactionType = string.Empty;
            long? propertyId = null;
            DateTime? fromDate = null;
            DateTime? toDate = null;

            if (cmbTransactionType.SelectedIndex != 0)
            {
                transactionType = cmbTransactionType.SelectedItem.ToString();
            }
            if (cmbSource.SelectedIndex != 0)
            {
                source = cmbSource.SelectedValue.ToString();
            }
            if (cmbProperty.SelectedIndex != 0)
            {
                propertyId = Convert.ToInt64(cmbProperty.SelectedValue.ToString());
            }

            if (!string.IsNullOrEmpty(txtFromDate.Text))
            {
                fromDate = Convert.ToDateTime(txtFromDate.Text);
            }

            if (!string.IsNullOrEmpty(txtToDate.Text))
            {
                toDate = Convert.ToDateTime(txtToDate.Text);
            }

            PlayerPromoTransactionSearchOption playerPromoTransactionSearchOption = new PlayerPromoTransactionSearchOption()
            {
                Source = source,
                TransactionType = transactionType,
                PropertyID = propertyId,
                FromDate = fromDate,
                ToDate = toDate,
                Skip = 0,
                Top = 1000000
            };
            #endregion

            List<PlayerPromoTransactions> promoTransactions = _clientManager.GetPlayerPromoTransactions(ClientManager.AccountDetails.PlayerId, playerPromoTransactionSearchOption);

            if (promoTransactions != null && promoTransactions.Count > 0)
            {
                foreach (var promo in promoTransactions)
                {
                    promo.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(promo.TransactionDTO.UtcDateTime), TimeZoneInfo.Local);
                    if (promo.ExpirationDTO != null)
                    {
                        promo.ExpirationDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(promo.ExpirationDTO.Value.UtcDateTime), TimeZoneInfo.Local);
                    }
                    else
                    {
                        promo.ExpirationDateTime = null;
                    }

                    if (promo.TransactionTypeName.IsIn(BucketTransactionType.NCEPOut.Description() , BucketTransactionType.Void.Description()))
                    {
                        promo.ExpirationDateTime = null;
                    }

                    if (promo.TransactionTypeName.IsIn(BucketTransactionType.NCEPIn.Description(),BucketTransactionType.NCEPOut.Description(),BucketTransactionType.Reward.ToString()))
                    {
                        if (promo.MachineID != null)
                        {
                            promo.Property = $"{promo.Property} {ASSET_NUMBER}-{promo.MachineID}";
                        }

                        promo.UserName = promo.TransactionTypeName.IsIn(BucketTransactionType.Reward.ToString()) ? promo.InterfaceName ?? string.Empty : promo.UserName;
                    }
                    if (promo.TransactionTypeName.IsIn(BucketTransactionType.NCEPIn.Description(), BucketTransactionType.NCEPOut.Description()))
                    {
                        promo.Originator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.Slots.ToString();
                    }
                    if (promo.TransactionTypeName == BucketTransactionType.Void.Description() && promo.InterfaceName.IsIn(InterfacesEnum.Mobility.GetDescription()))
                    {
                        promo.UserName = promo.InterfaceName;
                    }
                }
            }
            List<PromoTransaction> lstPromoTransaction = promoTransactions.ConvertAll(x => new PromoTransaction
            {
                TransactionDateTime = x.TransactionDateTime,
                Property = x.Property,
                TransactionTypeName = x.TransactionTypeName,
                Originator = x.Originator,
                Source = x.Source,
                UserName = x.UserName,
                AmountStr = GetFormattedAmount(x.Amount, x.DataPrecision, x.CurrencySymbol),
                ExpirationDateTimeStr = x.ExpirationDateTime != null ? x.ExpirationDateTime.ToString() : "NA",
                PropertyGroupID = x.PropertyGroupID,
                IsUniversal = (x.TransactionTypeName.Replace(" ", string.Empty).IsIn(BucketTransactionType.Void.ToString(), BucketTransactionType.NCEPIn.ToString()) 
                               || (x.TransactionTypeName.Replace(" ", string.Empty).IsIn(BucketTransactionType.NCEPOut.ToString()) && x.PropertyGroupID != 0))
                              ? "NA" 
                              : ((x.TransactionTypeName.Replace(" ", string.Empty).IsIn(BucketTransactionType.NCEPOut.ToString()) && x.PropertyGroupID == 0) || x.PropertyGroupID == 0) ? "Y" : "N",



                TransactionID = x.TransactionID,
                CurrencySymbol = x.CurrencySymbol,
                DataPrecision = x.DataPrecision
            });

            if (lstPromoTransaction == null || lstPromoTransaction.Count == 0)
            {
                NoPlayerPromos.Content = NO_PROMO_TRANSACTION;
                playerPointXamlGrid.Visibility = Visibility.Collapsed;
            }
            else
            {
                playerPointXamlGrid.ItemsSource = lstPromoTransaction;
                playerPointXamlGrid.Visibility = Visibility.Visible;
                NoPlayerPromos.Content = string.Empty;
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
                formattedAmount = string.Format("({0}{1})", currencySymbol?.ToString() ?? string.Empty, amount.ToString(decimalFormat));
            }
            return formattedAmount;
        }

        #endregion

        private void BindMasterData()
        {
            //BindStatus
            List<string> lstStatus = new List<string>();
            lstStatus.Add(TransactionType.Adjustment.ToString());
            lstStatus.Add(TransactionType.Deposit.ToString());
            lstStatus.Add(TransactionType.Reward.ToString());
            lstStatus.Add(TransactionType.NCEPIn.GetDisplayName().ToString());
            lstStatus.Add(TransactionType.NCEPOut.GetDisplayName().ToString());
            lstStatus.Add(TransactionType.Void.ToString());
            lstStatus.Add(TransactionType.Expired.ToString());
            lstStatus.Add(TransactionType.Deleted.ToString());
            lstStatus.Add(TransactionType.Purge.GetDescription().ToString());
            lstStatus.Add(TransactionType.Recovered.GetDescription().ToString());
            //lstStatus = lstStatus.OrderBy(x => x).ToList();
            lstStatus.Insert(0, "-Select Transaction Type-");

            cmbTransactionType.ItemsSource = lstStatus;
            cmbTransactionType.SelectedIndex = 0;

            var properties = _clientManager.GetProperties(App.AssignedPropertyIDs, true);
            properties = properties.OrderBy(m => m.PropertyName).ToList();
            var item = new PropertyInfo { PropertyId = -1, PropertyName = "-Select Property-" };
            properties.Insert(0, item);
            cmbProperty.ItemsSource = properties;
            cmbProperty.DisplayMemberPath = "PropertyName";
            cmbProperty.SelectedValuePath = "PropertyId";
            cmbProperty.SelectedIndex = 0;

            ////BindIsUniversal
            var lstSourceMasterData = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            lstSourceMasterData.Add(new ATI.Loyalty.Lite.Entity.TypeInfo { TypeName = "Awards" });
            lstSourceMasterData.Add(new ATI.Loyalty.Lite.Entity.TypeInfo { TypeName = "Offers" });
            lstSourceMasterData.Add(new ATI.Loyalty.Lite.Entity.TypeInfo { TypeName = "Bucket" });
            lstSourceMasterData.OrderBy(x => x.TypeName).ToList();
            lstSourceMasterData.Insert(0, new ATI.Loyalty.Lite.Entity.TypeInfo { TypeName = "-Select Source-" });

            cmbSource.ItemsSource = lstSourceMasterData;
            cmbSource.DisplayMemberPath = "TypeName";
            cmbSource.SelectedValuePath = "TypeName";
            cmbSource.SelectedIndex = 0;

            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
        }

        private void ButtonSearch_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                DateTime startDate = Convert.ToDateTime(txtFromDate.Text);
                DateTime endDate = Convert.ToDateTime(txtToDate.Text);
                if (startDate > endDate)
                {
                    NoPlayerPromos.Content = GlobalConstants.INVALID_DATE_RANGE;
                    playerPointXamlGrid.Visibility = Visibility.Collapsed;
                    return;
                }
            }
            BindPromoTransactions();
        }

    }
}