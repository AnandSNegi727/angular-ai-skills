using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TransactionType = ATI.Loyalty.Lite.Entity.Enums.TransactionType;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlDiscretionaryComps.xaml
    /// </summary>
    public partial class uctlDiscretionaryComps : UserControl
    {
        #region constraint Declaration
        private const string ISSUE = "ISSUE";
        private const string REDEEM = "REDEEM";
        private const string VOID = "VOID";
        private const string DCOMP = "DCOMP";
        private const string PARAM_PROPERTY_NAME = "PropertyName";
        private const string PARAM_PROPERTY_ID = "PropertyId";
        private const string No_DCOMPTRANSACTION_AVAILABLE = "No Discretionary Comp Transactions available for the Player";
        private const string VOID_DCOMP_TITLE = "Void Discretionary Comp";
        private string _btnSearchGridRows = "2";
        private List<PlayerCompTransaction> _playerCompTransaction;
        private int pageCount = 0;
        public List<PlayerCompTransaction> PlayerCompTransaction
        {
            get { return _playerCompTransaction; }
            set { _playerCompTransaction = value; }
        }

        public string BTN_SEARCH_GRID_ROWS
        {
            get { return this._btnSearchGridRows; }
            set
            {
                this._btnSearchGridRows = value;
            }
        }


        /// <summary>
        /// The dap player deny
        /// </summary>
        private const string DAP_PLAYER_DENY = "DAPPlDeny";

        ClientManager clientManager = new ClientManager();

        // N.B.: This enum is directly bound to the the Date Range dropdown
        // To get the display value the text is split at upper case letters
        // So make sure the names match the text required to be displayed
        public enum DateFilter
        {
            /// <summary>
            /// Month to date
            /// </summary>
            MTD = 1,
            /// <summary>
            /// The past month
            /// </summary>
            PastMonth = 2,
            /// <summary>
            /// The past two months
            /// </summary>
            PastTwoMonths = 3,

            /// <summary>
            /// The past Three months
            /// </summary>
            PastThreeMonths = 4,
            /// <summary>
            /// The past six months
            /// </summary>
            PastSixMonths = 5,
            /// <summary>
            /// The Year To Date
            /// </summary>
            YTD = 6,
            /// <summary>
            /// The past year
            /// </summary>
            PastYear = 7,
            /// <summary>
            /// The past Two year
            /// </summary>
            PastTwoYear = 8,
            /// <summary>
            /// Life to date
            /// </summary>
            LTD = 9,
            /// <summary>
            /// The custom
            /// </summary>
            Custom = 10
        }
        #endregion

        #region Variable Declaration
        /// <summary>
        /// The deceased
        /// </summary>
        bool _Deceased = false;
        /// <summary>
        /// The victim
        /// </summary>
        bool _Victim = false;
        /// <summary>
        /// The archived
        /// </summary>
        bool _Archived = false;
        /// <summary>
        /// The clientmanger
        /// </summary>
        ClientManager clientmanger = new ClientManager();

        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlDiscretionaryComps"/> class.
        /// </summary>
        public uctlDiscretionaryComps()
        {
            InitializeComponent();
            _Victim = ClientManager.objPlayerSearch.IsPlayerMerged;
            _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            _Archived = ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);
            this.DataContext = new MultiSelectSearchFiltersVM();
        }
        #endregion

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlDiscretionaryComps CloseButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                PlayerCompTransaction = null;
                BindDateRange();
                BindDCompDataGrid(0, false);
                ClientManager.logEvent(LogLevel.INFO, "uctlDiscretionaryComps.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlDiscretionaryComps UserControl_Loaded -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlDiscretionaryComps.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlDiscretionaryComps UserControl_Unloaded -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the BtnCompRedeem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnCompRedeem_OnClick(object sender, RoutedEventArgs e)
        {
            if (_Victim || _Deceased || _Archived)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            else if (UIHelper.ValidatePlayerRestriction(Restrictions.RedeemDiscretionaryComp, this.Parent))
            {
                return;
            }
            PlayerCompTransaction DComp = (PlayerCompTransaction)this.DiscretionaryCompsxamGrid.ActiveItem;
            ClientManager.CurrentSelectedCompTransaction = ClientManager.playerEBTransaction = DComp;
            RedeemComp.Visibility = Visibility.Visible;
        }

        private void btnViewCompDetail_Click(object sender, RoutedEventArgs e)
        {
            PlayerCompTransaction DComp = (PlayerCompTransaction)this.DiscretionaryCompsxamGrid.ActiveItem;
            ClientManager.CurrentSelectedCompTransaction = ClientManager.playerEBTransaction = DComp;
            ClientManager.IsCompViewDetails = false;
            ClientManager.Dcomps.Type = DCOMP;
            ViewCompDetails.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Handles the Click event of the VoidableButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void VoidableButton_Click(object sender, RoutedEventArgs e)
        {
            PlayerCompTransaction DComp = (PlayerCompTransaction)this.DiscretionaryCompsxamGrid.ActiveItem;
            ClientManager.playerEBTransaction = DComp;
            ClientManager.Dcomps.Type = DCOMP;
            ClientManager.IsCompViewDetails = false;
            long transactionId = ClientManager.playerEBTransaction.TransactionID;
            if (_Victim || _Deceased || _Archived)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            else if (UIHelper.ValidatePlayerRestriction(Restrictions.VoidBucketTransaction, this.Parent))
            {
                return;
            }

            PopulateVoidConfirmData(transactionId);
        }

        private void PopulateVoidConfirmData(long transactionId)
        {
            decimal compValue = 0;
            string currencySymbol = ClientManager.playerEBTransaction.CurrencySymbol;
            string decimalFormat = $"F{ClientManager.playerEBTransaction.DataPrecision}";
            PlayerCompTransactionDetail transaction = ClientManager.PlayerTransactionDetail(transactionId).FirstOrDefault();


            var data = ClientManager.playerEBTransaction;

            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName == data.Bucket).FirstOrDefault();
            bool numeric = false;
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
            {
                numeric = true;
            }

            if (transaction != null)
            {
                compValue = Math.Abs(Convert.ToDecimal(transaction.RedeemedAmount ?? transaction.IssuedAmount));
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VOIDCOMP");
                if (function != null)
                {
                    try
                    {
                        ConfirmBox.DialogTitleLabel.Text = VOID_DCOMP_TITLE;
                        string amt = string.Empty;
                        if (numeric)
                        {
                            amt = data.FormattedCompValue;
                        }
                        else
                        {
                            amt = data.FormattedCompAmount;
                        }
                        ClientManager.ConfirmVoidUpdateMessage = $"Do you want to Void {transaction.CompItem} for {amt.Replace(")", "").Replace("(", "")} at the {transaction.Outlet} on the {transaction.Property} on {DateTime.Now.ToShortDateString()}?";
                        ConfirmBox.Visibility = Visibility.Visible;
                    }
                    catch (Exception ex)
                    {
                        ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlHACompTransaction btnCompRedeem_Click -->" + ex.Message);
                    }
                }

            }

        }

        private void DiscretionaryComps_Clicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            PlayerCompTransaction DComp = (PlayerCompTransaction)this.DiscretionaryCompsxamGrid.ActiveItem;
            ClientManager.playerEBTransaction = DComp;
            ClientManager.Dcomps.Type = DCOMP;
            ClientManager.IsCompViewDetails = false;
            ADGroupFunctions function = new ADGroupFunctions();
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VOIDCOMP");
            ClientManager.IsBucketFunctionEnabled = IsFunctionalAuthorizationEnabled(GetBucketViewId(DComp.Bucket));
            PlayerCompTransactionDetail transaction = ClientManager.PlayerTransactionDetail(DComp.TransactionID).FirstOrDefault();

            if (e.Cell.Column.HeaderText.Equals("Voidable"))
            {
                if (function != null)
                {
                    if (DComp.Status.Equals(REDEEM, StringComparison.InvariantCultureIgnoreCase) ||
                        DComp.Status.Equals(ISSUE, StringComparison.InvariantCultureIgnoreCase)
                        )
                    {

                        PopulateVoidConfirmData(DComp.TransactionID);
                    }
                }
                else
                {
                    ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.VOID_DCOMP_DISABLED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return;
                }
            }


            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REDEEMCOMP");
            if (function != null)
            {
                if (DComp.Status.Equals(ISSUE, StringComparison.InvariantCultureIgnoreCase) && DComp.CompAmount >= 0 && transaction != null && DateTimeOffset.Now >= transaction.IssuedDate)
                {
                    btnCompRedeem.IsEnabled = true;
                    btnCompRedeem.Background = System.Windows.Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
                    btnCompRedeem.Foreground = Brushes.White;
                }
                else
                {
                    btnCompRedeem.IsEnabled = false;
                    btnCompRedeem.Background = Brushes.Silver;
                    btnCompRedeem.Foreground = Brushes.Black;
                }
            }
            else
            {
                btnCompRedeem.IsEnabled = false;
                btnCompRedeem.Background = Brushes.Silver;
                btnCompRedeem.Foreground = Brushes.Black;
            }
            if (btnViewCompDetail.IsEnabled == false)
            {
                btnViewCompDetail.IsEnabled = true;
                btnViewCompDetail.Background = System.Windows.Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
                btnViewCompDetail.Foreground = Brushes.White;
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.VoidBucketBalance;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (ConfirmBox.Visibility == Visibility.Visible)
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }
        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            try
            {
                if (AuthorizationBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = true;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void ConfirmBoxRemove_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            if (ConfirmBoxRemove.Visibility == Visibility.Hidden)
            {
                UIHelper.LoadComponent(this.Parent, UIHelper.DISCRETIONARYCOMPTRANSACTIONS);
            }
            else
            {
                ConfirmBoxRemove.DialogTitleLabel.Text = "Information";
                ConfirmBoxRemove.MessageTextBlock.Text = string.Format("Discretionary comp voided for player {0}", ClientManager.AccountDetails.PlayerName);
            }
        }

        /// <summary>
        /// Authorization Box Authorization Confirmed
        /// </summary>
        private void AuthorizationBox_AuthorizationConfirmed()
        {
            string currencySymbol = ClientManager.playerEBTransaction.CurrencySymbol;
            string errorMessage = string.Empty;
            int bucketViewId = GetBucketViewId(ClientManager.playerEBTransaction.Bucket);
            long playerId = ClientManager.AccountDetails.PlayerId;
            long transactionId = ClientManager.playerEBTransaction.TransactionID;


            PlayerCompTransactionDetail transaction = ClientManager.PlayerTransactionDetail(transactionId).FirstOrDefault();

            if (transaction != null)
            {
                ConfirmBoxRemove.Visibility = Visibility.Visible;
                bool result = clientManager.EBVoidComp(bucketViewId,
                    Math.Abs(Convert.ToDecimal(transaction.RedeemedAmount ?? transaction.IssuedAmount)),
                    playerId,
                    ClientManager.PropertyID,
                    transactionId,
                    ClientManager.ValidateComments,
                    ClientManager.ConfirmReasonCodeId,
                    ref errorMessage);

                if (result)
                {
                    if (ConfirmBoxRemove.Visibility == Visibility.Hidden)
                    {
                        UIHelper.LoadComponent(this.Parent, UIHelper.DISCRETIONARYCOMPTRANSACTIONS);
                    }
                    else
                    {
                        ConfirmBoxRemove.DialogTitleLabel.Text = "Information";
                        ConfirmBoxRemove.MessageTextBlock.Text = string.Format("{0} voided for player {1}", ClientManager.playerEBTransaction.Bucket, ClientManager.AccountDetails.PlayerName);
                    }
                }
                else
                {
                    ConfirmBoxRemove.DialogTitleLabel.Text = "Information";
                    ConfirmBoxRemove.MessageTextBlock.Text = errorMessage;
                }
            }




        }

        private List<PlayerCompTransaction> BindDCompTransaction(int skip = 0)
        {
            var vm = (MultiSelectSearchFiltersVM)this.DataContext;

            List<int> bucketViewIds = vm.DCompBucketsViewModel.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0).Select(y => Convert.ToInt32(y.ItemId)).ToList();
            List<string> statusList = vm.StatusViewModel.DropDownItems.Where(x => x.IsSelected && !(string.IsNullOrEmpty(x.ItemDisplay))).Select(y => y.ItemDisplay).ToList();
            List<long> propertyIds = vm.PropertyViewModel.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0).Select(y => y.ItemId).ToList();
            long? outletId = 0;

            if (cmbOutlet.SelectedIndex > 0)
            {
                outletId = Convert.ToInt64(cmbOutlet.SelectedValue);
            }

            List<PlayerCompTransaction> lstPLayerComp = new List<PlayerCompTransaction>();
            DateTimeOffset startDate = new DateTime(1900, 6, 6);
            DateTimeOffset endDate = new DateTime(2079, 6, 6);

            DateTime fromDate = new DateTime(1900, 1, 1);
            DateTime toDate = DateTime.Now.AddDays(1);

            switch ((int)cmbdateRange.SelectedValue)
            {
                case (int)DateFilter.PastMonth:
                    fromDate = DateTime.Now.AddMonths(-1);
                    break;
                case (int)DateFilter.PastTwoMonths:
                    fromDate = DateTime.Now.AddMonths(-2);
                    break;
                case (int)DateFilter.PastSixMonths:
                    fromDate = DateTime.Now.AddMonths(-6);
                    break;
                case (int)DateFilter.PastYear:
                    fromDate = DateTime.Now.AddYears(-1);
                    break;
                case (int)DateFilter.Custom:
                    if (!string.IsNullOrEmpty(txtFromDate.Text))
                    {
                        fromDate = Convert.ToDateTime(txtFromDate.Text);
                    }

                    if (!string.IsNullOrEmpty(txtToDate.Text))
                    {
                        toDate = Convert.ToDateTime(txtToDate.Text);
                    }

                    break;
                case (int)DateFilter.PastThreeMonths:
                    startDate = DateTime.Today.AddMonths(-3).Date;
                    break;
                case (int)DateFilter.PastTwoYear:
                    startDate = DateTime.Today.AddYears(-2).Date;
                    break;

                case (int)DateFilter.YTD:
                    int year = DateTime.Now.Year;
                    startDate = new DateTime(year, 1, 1).Date;
                    break;

                case (int)DateFilter.MTD:
                    var now = DateTime.Now;
                    startDate = new DateTime(now.Year, now.Month, 1);
                    break;

                default:
                    endDate = DateTime.Now.AddDays(1);
                    break;
            }

            startDate = fromDate;
            endDate = toDate;

            PlayerTransactionSearchOption playerTransactionSearch = new PlayerTransactionSearchOption()
            {
                BucketViewIds = bucketViewIds,
                Status = statusList,
                PropertyIds = propertyIds,
                OutletId = (outletId > 0) ? outletId : null,
                FromDTO = startDate,
                ToDTO = endDate,
                Skip = 0,
                Top = 54
            };

            return lstPLayerComp = ClientManager.PlayerTransaction(ClientManager.AccountDetails.PlayerId, playerTransactionSearch);

        }

        private void BindDCompDataGrid(int skip = 0, bool skipDataCall = false)
        {
            ResetMessageControl();
            List<PlayerCompTransaction> lstPLayerComp = new List<PlayerCompTransaction>();
            lstPLayerComp = PlayerCompTransaction ?? new List<PlayerCompTransaction>();
            if (skip != 0 || PlayerCompTransaction == null)
            {
                List<PlayerCompTransaction> newTransaction = new List<PlayerCompTransaction>();
                newTransaction = BindDCompTransaction(skip);
                if (newTransaction != null)
                {
                    lstPLayerComp.AddRange(new List<PlayerCompTransaction>(newTransaction));
                    PlayerCompTransaction = lstPLayerComp;
                }
            }

            foreach (var playerComp in lstPLayerComp)
            {
                bool isNegativeAmount = playerComp.CompAmount < 0;
                if (TimeZoneInfo.Local != null)
                {
                    playerComp.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(playerComp.TransactionDTO.UtcDateTime), TimeZoneInfo.Local);
                }
                else
                {
                    playerComp.TransactionDateTime = playerComp.TransactionDTO.UtcDateTime.ToLocalTime();
                }
                if (playerComp.Status.ToUpper() == TransactionType.Issue.ToString().ToUpper()
                   || playerComp.Status.ToUpper() == TransactionType.Void.ToString().ToUpper())
                {
                    isNegativeAmount = false;
                    playerComp.CompAmount = Math.Abs(playerComp.CompAmount);
                    playerComp.FormattedCompAmount = FormatUtility.GetFormattedAmount(playerComp.CompAmount, playerComp.DataPrecision, playerComp.CurrencySymbol);
                }
                if (playerComp.Status.ToUpper() == TransactionType.Redeem.ToString().ToUpper())
                {
                    playerComp.CompAmount = playerComp.CompAmount;
                }
                if (string.IsNullOrWhiteSpace(playerComp.CurrencySymbol))
                {
                    playerComp.CurrencySymbol = string.Empty;
                }
                GetFormattedCompValue(playerComp, isNegativeAmount, skip);
                playerComp.CompAmount = Convert.ToDecimal(GetFormattedAmount(null, playerComp.CompAmount, playerComp.DataPrecision));
            }

            if (lstPLayerComp.Count == 0)
            {
                ClientManager.Message = No_DCOMPTRANSACTION_AVAILABLE;
                DiscretionaryCompsxamGrid.Visibility = Visibility.Hidden;
                NoDiscretionaryComps.Content = ClientManager.Message;
                //UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else
            {
                pageCount = lstPLayerComp.Count;
                DiscretionaryCompsxamGrid.ItemsSource = lstPLayerComp;
                DiscretionaryCompsxamGrid.Visibility = Visibility.Visible;
                NoDiscretionaryComps.Content = "";
            }
        }


        private void GetFormattedCompValue(PlayerCompTransaction compTransaction, bool isNegativeAmount, int skip = 0)
        {
            bool isNumericBucket = false;
            decimal numericBucketCoversionRate = 1;
            string numericBucketCurrencySymbol = String.Empty;
            string formattedCompValue = string.Empty;
            var bucketViewInfo = ClientManager.BucketViewInfoCollection.Where(x => x.DisplayName == compTransaction.Bucket).FirstOrDefault();
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
            {
                isNumericBucket = true;
                var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                       where bucket.IsPrimaryBucket
                                       select bucket.Id)?.FirstOrDefault();
                var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                if (bucketInfo != null)
                {
                    numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                    numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                }
            }

            if (compTransaction.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase) && isNumericBucket)
            {
                bool isNegative = compTransaction.CompAmount < 0;
                if (compTransaction.CompAmount < 0 && skip != 0)
                    compTransaction.CompAmount = compTransaction.CompAmount * -1;
                bool isValidInterface = compTransaction.InterfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                                          InterfacesEnum.LoyaltyLite.GetDescription(),
                                                          InterfacesEnum.MassImport.GetDescription());
                if (isValidInterface)
                {
                    string compValue = FormatUtility.GetFormattedAmount(numericBucketCurrencySymbol, Math.Abs(compTransaction.CompAmount * numericBucketCoversionRate), compTransaction.DataPrecision);
                    compTransaction.FormattedCompValue = isNegativeAmount ? $"{"(" + compValue + ")"}" : compValue;
                }
                else
                {
                    compTransaction.FormattedCompValue = "N/A";
                }
            }
            else if (compTransaction.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase))
            {
                compTransaction.FormattedCompValue = compTransaction.FormattedCompAmount;
            }
            else
            {
                compTransaction.FormattedCompValue = "N/A";
            }
        }



        private string GetFormattedAmount(string symbol, decimal amount, int precision)
        {
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;
            formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            return formattedAmount;
        }

        private void BindDateRange()
        {
            // Bind DateFilter to the date range combo box by converting it into a Dictionay<int,string>
            // To get the value, it takes the string representation of the enum and splits it at every capital letter
            cmbdateRange.ItemsSource = Enum.GetValues(typeof(DateFilter))
                                                .Cast<DateFilter>()
                                                .ToDictionary(i => (int)i, i => string.Concat(i.ToString().Select(x => Char.IsUpper(x) ? " " + x : x.ToString())));

            cmbdateRange.DisplayMemberPath = "Value";
            cmbdateRange.SelectedValuePath = "Key";
            cmbdateRange.SelectedIndex = 8;
        }

        private void cmbdateRange_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Thickness margin = ButtonSearch.Margin;
            margin.Right = 5;
            margin.Top = 5;
            margin.Bottom = 0;
            txtFromDate.Text = txtToDate.Text = string.Empty;
            ResetMessageControl();

            if ((int)cmbdateRange.SelectedValue == (int)DateFilter.Custom)
            {
                DialogLabelFromDate.Visibility = DialogLabelToDate.Visibility = txtFromDate.Visibility = txtToDate.Visibility = Visibility.Visible;
                BTN_SEARCH_GRID_ROWS = "3";
                margin.Left = 845;
                ButtonSearch.Margin = margin;
            }
            else
            {
                DialogLabelFromDate.Visibility = DialogLabelToDate.Visibility = txtFromDate.Visibility = txtToDate.Visibility = Visibility.Collapsed;
                BTN_SEARCH_GRID_ROWS = "2";
                margin.Left = 710;
                ButtonSearch.Margin = margin;
            }
        }

        private int GetBucketViewId(string bucketName)
        {
            return ClientManager.BucketViewInfoCollection.Where(x => x.Name.Equals(bucketName, StringComparison.InvariantCultureIgnoreCase)).Select(y => y.Id).FirstOrDefault();

        }

        private void ButtonSearch_Click(object sender, RoutedEventArgs e)
        {
            PlayerCompTransaction = null;
            ResetMessageControl();
            if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                DateTime startDate = Convert.ToDateTime(txtFromDate.Text);
                DateTime endDate = Convert.ToDateTime(txtToDate.Text);
                if (startDate > endDate)
                {
                    ErrorMessage.Content = GlobalConstants.INVALID_DATE_RANGE;
                    PnlErrorMessage.Visibility = Visibility.Visible;
                    DiscretionaryCompsxamGrid.Visibility = Visibility.Hidden;
                    return;
                }
            }

            BindDCompDataGrid(0, false);
        }

        private void DiscretionaryCompsxamGrid_PageIndexChanged(object sender, Infragistics.Controls.Grids.PageChangedEventArgs e)
        {
            int skip = 0;
            if (e.OldPageIndex + 1 == DiscretionaryCompsxamGrid.PagerSettings.PageSize)
            {
                skip = DiscretionaryCompsxamGrid.PagerSettings.PageSize * pageCount * ((e.OldPageIndex + 1) / pageCount);
            }
            if (skip == 0)
            {
                BindDCompDataGrid(skip, true);
            }
            else
            {
                BindDCompDataGrid(skip, false);
            }
        }

        private bool IsFunctionalAuthorizationEnabled(int bucketId)
        {
            var DCompBuckets = ClientManager.DCompBucketViews;

            var selectedBucketView = DCompBuckets.Where(x => x.Id == bucketId).FirstOrDefault();
            var isFunctionAuthEnabled = false;
            try
            {
                Dictionary<int, bool> dictFunctionAuthEnabledBuckets = new Dictionary<int, bool>();
                var bucketViewBuckets = selectedBucketView?.BucketInfo.ToList();

                if (bucketViewBuckets != null && ClientManager.BucketInfoCollection != null)
                {
                    bucketViewBuckets.ForEach(bb =>
                    {
                        var bucketSettings = ClientManager.BucketInfoCollection?.FirstOrDefault(b => b.ID == bb.Id);
                        var isFuncEnabled = bucketSettings?.IsFunctionalAuthorization ?? false;
                        dictFunctionAuthEnabledBuckets.Add(bb.Id, isFuncEnabled);
                    });

                    if (dictFunctionAuthEnabledBuckets.ContainsValue(true))
                    {
                        isFunctionAuthEnabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");
            }
            return isFunctionAuthEnabled;
        }

        private void ResetMessageControl()
        {
            ErrorMessage.Content = string.Empty;
            PnlErrorMessage.Visibility = Visibility.Collapsed;
        }
    }
}
