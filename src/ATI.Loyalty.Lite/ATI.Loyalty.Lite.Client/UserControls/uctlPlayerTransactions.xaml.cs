using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Common.Shared.Enum;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using TransactionType = ATI.Loyalty.Lite.Entity.Enums.TransactionType;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerTransactions.xaml
    /// </summary>
    public partial class uctlPlayerTransactions : UserControl
    {
        private const string DAP_PLAYER_DENY = "DAPPlDeny";
        private const string MSG_NON_COMP_VOID_SUCCESS = "Non Comp voided successfully";
        private const string MSG_COMP_VOID_SUCCESS = "Comp voided successfully";

        private string _btnSearchGridRows = "2";

        public string BTN_SEARCH_GRID_ROWS
        {
            get { return this._btnSearchGridRows; }
            set
            {
                this._btnSearchGridRows = value;
            }
        }

        readonly ClientManager _clientManager = new ClientManager();
        bool _Deceased = false;
        /// <summary>
        /// The victim
        /// </summary>
        bool _Victim = false;
        bool _Archived = false;
        bool isNonComp = false;
        public uctlPlayerTransactions()
        {
            InitializeComponent();
            _Victim = ClientManager.objPlayerSearch.IsPlayerMerged;
            _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            _Archived = ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);
            this.DataContext = new MultiSelectSearchFiltersVM();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            BindDateRange();
            BindBucketType();
            Transactions_OnSelectionChanged();
            DialogPlayerIDLabel.Text = ClientManager.AccountDetails.PlayerName + " - " + ClientManager.AccountDetails.UniversalId;
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {

        }
        private void PropertyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            Transactions_OnSelectionChanged();
        }

        public void Transactions_OnSelectionChanged()
        {
            msgNoRecordFound.Content = string.Empty;
            var bucketViewId = CmbBucketType.SelectedValue != null ? ((BucketViewInfo)CmbBucketType.SelectedValue).Id : 0;

            #region Get Transactions Search Option
            List<int> bucketViewID = new List<int>();
            bucketViewID.Add(bucketViewId);

            var vm = (MultiSelectSearchFiltersVM)this.DataContext;
            List<string> statusList = vm.TransactionStatusViewModel.DropDownItems.Where(x => x.IsSelected && !(string.IsNullOrEmpty(x.ItemDisplay))).Select(y => y.ItemDisplay).ToList();
            List<long> propertyIds = vm.PropertyViewModel.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0).Select(y => y.ItemId).ToList();

            long? outletId = null;
            if (cmbOutlet.SelectedIndex > 0)
            {
                outletId = Convert.ToInt64(cmbOutlet.SelectedValue);
            }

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

            PlayerTransactionSearchOption playerTransactionSearchOption = new PlayerTransactionSearchOption()
            {
                BucketViewIds = bucketViewID,
                Status = statusList,
                OutletId = outletId,
                PropertyIds = propertyIds,
                FromDTO = startDate,
                ToDTO = endDate,
                Skip = 0,
                Top = 1000000
            };

            #endregion

            var bucketInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.Id == bucketViewId).FirstOrDefault();
            if (bucketInfo != null)
            {
                if (bucketInfo.IsComp)
                {
                    List<PlayerCompTransaction> playerCompTransactions = _clientManager.GetPlayerCompTransactions(ClientManager.AccountDetails.PlayerId, playerTransactionSearchOption);
                    playerCompTransactions = GetModifiedPlayerCompTransaction(playerCompTransactions, bucketInfo);
                    CompTransactionsxamGrid.Columns["Bucket"].Visibility = bucketInfo.IsConsolidatedBucketView ? Visibility.Visible : Visibility.Collapsed;
                    CompTransactionsxamGrid.ItemsSource = playerCompTransactions;
                    CompTransactionsxamGrid.Visibility = Visibility.Visible;
                    NonCompTransactionsxamGrid.Visibility = Visibility.Collapsed;

                    if (playerCompTransactions.IsNullOrEmpty())
                    {
                        msgNoRecordFound.Content = "No Transactions Available";
                    }
                }
                else
                {
                    List<PlayerNonCompTransaction> playerNonCompTransactions = _clientManager.GetPlayerNonCompTransactions(ClientManager.AccountDetails.PlayerId, playerTransactionSearchOption);
                    playerNonCompTransactions = GetModifiedPlayerNonCompTransaction(playerNonCompTransactions);
                    NonCompTransactionsxamGrid.Columns["Bucket"].Visibility = bucketInfo.IsConsolidatedBucketView ? Visibility.Visible : Visibility.Collapsed;
                    NonCompTransactionsxamGrid.ItemsSource = playerNonCompTransactions;
                    NonCompTransactionsxamGrid.Visibility = Visibility.Visible;
                    CompTransactionsxamGrid.Visibility = Visibility.Collapsed;

                    if (playerNonCompTransactions.IsNullOrEmpty())
                    {
                        msgNoRecordFound.Content = "No Transactions Available";
                    }
                }
            }
        }

        private void CmbBucketType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Transactions_OnSelectionChanged();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlRunningBalances CloseButton_Click -->" + ex.Message);
            }
        }

        private List<PlayerCompTransaction> GetModifiedPlayerCompTransaction(List<PlayerCompTransaction> lstPLayerComp, BucketViewInfo bucketViewInfo)
        {
            bool _isNumericBucket = false;
            decimal _numericBucketCoversionRate = 0;
            string _numericBucketCurrencySymbol = String.Empty;
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
            {
                _isNumericBucket = true;
                var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                       where bucket.IsPrimaryBucket
                                       select bucket.Id)?.FirstOrDefault();
                var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                if (bucketInfo != null)
                {
                    _numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                    _numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                }
            }
            foreach (var playerComp in lstPLayerComp)
            {
                playerComp.TransactionDateTime = playerComp.TransactionDTO.LocalDateTime;
                if (playerComp.Status.ToUpper() == "VOID")
                {
                    playerComp.CompAmount = playerComp.CompAmount * -1;
                }
                else if (playerComp.Status.ToUpper() == "ISSUE")
                {
                    playerComp.CompAmount = Math.Abs(playerComp.CompAmount);
                }
                else if (playerComp.Status.ToUpper() == "REDEEM")
                {
                    playerComp.CompAmount = playerComp.CompAmount;
                }
                playerComp.FormattedCompAmount = GetFormattedAmount(playerComp.CompAmount, playerComp.DataPrecision, playerComp.CurrencySymbol);
                playerComp.Outlet = string.IsNullOrEmpty(playerComp.Outlet) ? "N/A" : playerComp.Outlet;

                ModifyTransactionInformation(playerComp);

                if (_isNumericBucket)
                {
                    if (playerComp.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase)
                        && playerComp.InterfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(), InterfacesEnum.LoyaltyLite.GetDescription(),
                        InterfacesEnum.MassImport.GetDescription()))
                    {
                        playerComp.FormattedCompValue = GetFormattedAmount(playerComp.CompAmount * _numericBucketCoversionRate,
                            playerComp.DataPrecision, _numericBucketCurrencySymbol);
                    }
                    else
                    {
                        playerComp.FormattedCompValue = "N/A";
                    }
                }
                else if (playerComp.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase))
                {
                    playerComp.FormattedCompValue = playerComp.FormattedCompAmount;
                }
                else
                {
                    playerComp.FormattedCompValue = "N/A";
                }

                playerComp.Status = playerComp.Status == playerComp.TransactionType ? "N/A" : playerComp.Status;
                playerComp.ApprovedBy = string.IsNullOrWhiteSpace(playerComp.ApprovedBy) ? "N/A" : playerComp.ApprovedBy;
            }
            return lstPLayerComp;
        }

        private static void ModifyTransactionInformation(PlayerTransaction playerTransaction)
        {
            bool isDownloadTransactionType = !string.IsNullOrWhiteSpace(playerTransaction.TransactionType) && playerTransaction.TransactionType.ToUpper() == TransactionType.CEPIn.GetDisplayName().ToUpper();
            if ((!string.IsNullOrWhiteSpace(playerTransaction.TransactionType) && playerTransaction.TransactionType.Equals(TransactionType.Reward.ToString(), StringComparison.InvariantCultureIgnoreCase)) ||
                                                                (!string.IsNullOrWhiteSpace(playerTransaction.InterfaceName) && playerTransaction.InterfaceName.IsIn(InterfacesEnum.Kiosk.ToString(), InterfacesEnum.MassImport.GetDescription())))
            {
                playerTransaction.UserName = playerTransaction.InterfaceName;
            }
            if (!string.IsNullOrWhiteSpace(playerTransaction.TransactionInitiatorStatusName))
            {
                playerTransaction.TransactionType = isDownloadTransactionType ? playerTransaction.TransactionType :
                                                        GetTransactionType(playerTransaction);
                playerTransaction.Status = playerTransaction.TransactionInitiatorStatusName;
            }
            else if (!string.IsNullOrWhiteSpace(playerTransaction.TransactionInitiator) && playerTransaction.TransactionInitiator.ToUpper() == TransactionInitiatorsEnum.TierBonus.GetDescription().ToUpper())
            {
                playerTransaction.TransactionType = playerTransaction.TransactionInitiator;
                playerTransaction.Status = "N/A";
            }
            else
            {
                playerTransaction.Status = isDownloadTransactionType ? "N/A" : playerTransaction.TransactionInitiator;
            }
        }

        private static string GetTransactionType(PlayerTransaction playerTransaction)
        {
            string transactionType = playerTransaction.TransactionInitiator;

            //In case of TransactionType.Mobility
            if (playerTransaction.InterfaceName.Equals(InterfacesEnum.Mobility.ToString(), StringComparison.InvariantCultureIgnoreCase)
                && playerTransaction.TransactionInitiatorStatusName.Equals(GlobalConstants.VOID, StringComparison.InvariantCultureIgnoreCase)
                && playerTransaction.TransactionType.Equals(TransactionType.Reward.ToString(), StringComparison.CurrentCultureIgnoreCase))
            {
                transactionType = TransactionType.Reward.ToString();
            }

            return transactionType;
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

        private string GetFormattedValue(PlayerNonCompTransaction playerNonComp)
        {
            string formattedValue = string.Empty;
            var bucketViewInfo = ClientManager.AllBucketViews.Where(x => x.DisplayName == playerNonComp.Bucket).FirstOrDefault();
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null)
            {
                if (bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
                {
                    int bucketId = bucketViewInfo.BucketInfo.FirstOrDefault()?.Id ?? 0;
                    if (bucketId > 0)
                    {
                        var bucketInfo = ClientManager.BucketInfoCollection.Where(x => x.ID == bucketId).FirstOrDefault();
                        if (bucketInfo != null)
                        {
                            formattedValue = GetFormattedAmount(playerNonComp.Amount * Convert.ToDecimal(bucketInfo.ConversionRate), playerNonComp.DataPrecision, bucketInfo.ConversionCurrencySymbol);
                        }
                    }
                }
                else  //Money Bucket
                {
                    formattedValue = GetFormattedAmount(playerNonComp.Value, playerNonComp.DataPrecision, playerNonComp.CurrencySymbol);
                }
            }
            return formattedValue;
        }

        private List<PlayerNonCompTransaction> GetModifiedPlayerNonCompTransaction(List<PlayerNonCompTransaction> lstPLayerNonComp)
        {
            foreach (var playerNonComp in lstPLayerNonComp)
            {

                playerNonComp.TransactionDateTime = playerNonComp.TransactionDTO.LocalDateTime;

                if (playerNonComp.Status.Equals(TransactionType.Void.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    playerNonComp.Amount = playerNonComp.Amount * -1;
                    playerNonComp.Value = playerNonComp.Value * -1;
                }
                playerNonComp.FormattedAmount = GetFormattedAmount(playerNonComp.Amount, playerNonComp.DataPrecision, playerNonComp.CurrencySymbol);
                playerNonComp.FormattedValue = GetFormattedValue(playerNonComp);
                playerNonComp.Outlet = string.IsNullOrEmpty(playerNonComp.Outlet) ? "N/A" : playerNonComp.Outlet;
                ModifyTransactionInformation(playerNonComp);
                playerNonComp.Status = playerNonComp.Status == playerNonComp.TransactionType ? "N/A" : playerNonComp.Status;
                playerNonComp.ApprovedBy = string.IsNullOrWhiteSpace(playerNonComp.ApprovedBy) ? "N/A" : playerNonComp.ApprovedBy;
            }
            return lstPLayerNonComp;
        }
        public void BindBucketType()
        {
            var list = this.GetValidBucketViews();
            CmbBucketType.ItemsSource = list;
            CmbBucketType.DisplayMemberPath = "DisplayName";
            if (ClientManager.CurrentSelectedBucketViewId != 0)
            {
                var selectedBucketView = list.FirstOrDefault(lst => lst.Id == ClientManager.CurrentSelectedBucketViewId);
                CmbBucketType.SelectedValue = selectedBucketView;
            }
            else
            {
                CmbBucketType.SelectedIndex = 0;
            }
        }

        public List<BucketViewInfo> GetValidBucketViews()
        {
            List<BucketViewInfo> extendedBucketViewList = ClientManager.AllBucketViews?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0))?.ToList();
            ValidateBucketViewRequest request = new ValidateBucketViewRequest()
            {
                BucketViewsToValidate = extendedBucketViewList,
                Buckets = ClientManager.BucketInfoCollection,
                BucketViewAdGroups = _clientManager.GetAllBucketViewAdGroups(),
                BucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active },
                CurrentPropertyDateTime = _clientManager.GetPropertyDateTime(ClientManager.PropertyID),
                ExcludeDComp = true,
                ExcludeFreePlayBuckets = true,
                ExcludePromo = true,
                ExcludeTierPoint = true
            };

            var response = BucketViewsHelper.Instance().ValidateBucketViews(request);
            extendedBucketViewList = response.ValidBucketViews;
            return extendedBucketViewList;
        }

        private void CompTransactionsxamGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            PlayerCompTransaction _selectedRow = (PlayerCompTransaction)CompTransactionsxamGrid.ActiveCell.Row.Data;

            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName.Equals(_selectedRow.Bucket, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

            bool _isNumericBucket = false;
            decimal _numericBucketCoversionRate = 0;
            string _numericBucketCurrencySymbol = String.Empty;
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
            {
                _isNumericBucket = true;
                var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                       where bucket.IsPrimaryBucket
                                       select bucket.Id)?.FirstOrDefault();
                var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                if (bucketInfo != null)
                {
                    _numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                    _numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                }
            }



            if (e.Cell.Column.Key.Equals("TransactionDateTime"))
            {
                if (_selectedRow != null)
                {
                    PlayerCompTransactionDetail transactionDetail = _clientManager.GetPlayerCompTransactionsDetail(_selectedRow.TransactionID);
                    ATI.Loyalty.Lite.Entity.CompDetail tranDetail = new ATI.Loyalty.Lite.Entity.CompDetail
                    {
                        Comments = transactionDetail.Comment,
                        CompItem = string.IsNullOrEmpty(transactionDetail.CompItem) ? _selectedRow.TransactionInitiator : transactionDetail.CompItem,
                        CompNumber = transactionDetail.CompNumber,
                        CompValue = transactionDetail.CompValue.HasValue ? GetFormattedAmount(transactionDetail.CompValue.Value * transactionDetail.CompCount, _selectedRow.DataPrecision, _isNumericBucket && _selectedRow.FormattedCompValue != "N/A" ? _numericBucketCurrencySymbol : _selectedRow.CurrencySymbol) : string.Empty,
                        CostToPlayer = GetCostToPlayerAmount(transactionDetail, _selectedRow.CurrencySymbol, _selectedRow.DataPrecision),
                        ExpirationDate = transactionDetail.TransactionStatus.Equals("EXPIRED", StringComparison.InvariantCultureIgnoreCase) ? transactionDetail.ExpirationDate.HasValue ? transactionDetail.ExpirationDate.Value.LocalDateTime.ToString() : string.Empty : string.Empty,
                        IssuedAmount = _selectedRow.TransactionInitiator.IsIn(TransactionType.Adjustment.ToString(), TransactionInitiatorsEnum.TierBonus.GetDescription())
                                        ? _selectedRow.FormattedCompAmount
                                        : GetFormattedAmount(Math.Abs(transactionDetail.IssuedAmount), _selectedRow.DataPrecision, _selectedRow.CurrencySymbol),
                        IssuedBy = transactionDetail.IssuedBy,
                        IssuedDate = transactionDetail.IssuedDate.HasValue ? transactionDetail.IssuedDate.Value.LocalDateTime.ToShortDateString() : string.Empty,
                        CompRemaining = GetRemainingComp(transactionDetail.TransactionStatus, (transactionDetail.TransactionStatus.Equals("Adjustment", StringComparison.InvariantCultureIgnoreCase)) ? _selectedRow.FormattedCompAmount : GetFormattedAmount(Math.Abs(transactionDetail.IssuedAmount), _selectedRow.DataPrecision, _selectedRow.CurrencySymbol)),
                        RedeemedAmount = transactionDetail.RedeemedAmount.HasValue ? GetFormattedAmount(Math.Abs(transactionDetail.RedeemedAmount.Value), _selectedRow.DataPrecision, _selectedRow.CurrencySymbol) : string.Empty,
                        VoidedBy = transactionDetail.VoidedBy,
                        OutletName = _selectedRow.Outlet,
                        OutletType = string.IsNullOrEmpty(transactionDetail.OutletType) ? "N/A" : transactionDetail.OutletType,
                        Property = transactionDetail.Property,
                        Reason = transactionDetail.Reason,
                        RedeemedBy = transactionDetail.RedeemedBy,
                        RedeemedDate = transactionDetail.RedeemedDate.HasValue ? transactionDetail.RedeemedDate.Value.LocalDateTime.ToShortDateString() : string.Empty,
                        Status = _selectedRow.Status ?? transactionDetail.TransactionStatus,
                        VoidedDate = transactionDetail.VoidedDate.HasValue ? transactionDetail.VoidedDate.Value.LocalDateTime.ToString() : string.Empty,

                        ActualIssuedAmount = _selectedRow.FormattedCompValue == "N/A" ? string.Empty : GetActualIssuedAmount(_selectedRow, Math.Abs(transactionDetail.IssuedAmount)),
                        ActualRedeemedAmount = _selectedRow.FormattedCompValue == "N/A" ? string.Empty : GetActualRedeemAmount(_selectedRow, transactionDetail.RedeemedAmount.HasValue ? Math.Abs(Convert.ToDecimal(transactionDetail.RedeemedAmount)) : transactionDetail.RedeemedAmount),
                        ActualCostToPlayer = _selectedRow.FormattedCompValue == "N/A" ? string.Empty : transactionDetail.RedeemedAmount.HasValue ? GetActualRedeemAmount(_selectedRow, Math.Abs(Convert.ToDecimal(transactionDetail.RedeemedAmount))) : GetActualIssuedAmount(_selectedRow, Math.Abs(transactionDetail.IssuedAmount)),
                        ActualCompRemaining = _selectedRow.FormattedCompValue == "N/A" ? string.Empty : GetActualIssuedAmount(_selectedRow, Math.Abs(transactionDetail.IssuedAmount)),
                        IsNumericBucket = CheckIfNumericBucket(_selectedRow)
                    };
                    ClientManager.IsCompViewDetails = true;
                    ClientManager.playerCompTransaction = tranDetail;
                    ViewCompDetails.Visibility = Visibility.Visible;
                }
            }

            EnableButtons(_selectedRow);
        }

        private bool CheckIfNumericBucket(PlayerCompTransaction selectedRow)
        {
            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName.Equals(selectedRow.Bucket, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

            return bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric;
        }

        private string GetActualRedeemAmount(PlayerCompTransaction selectedRow, decimal? redeemedAmount)
        {
            string res = string.Empty;

            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName.Equals(selectedRow.Bucket, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

            bool _isNumericBucket = false;
            decimal _numericBucketCoversionRate = 0;
            string _numericBucketCurrencySymbol = String.Empty;
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
            {
                _isNumericBucket = true;
                var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                       where bucket.IsPrimaryBucket
                                       select bucket.Id)?.FirstOrDefault();
                var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                if (bucketInfo != null)
                {
                    _numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                    _numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                }

                if (selectedRow.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase)
               && selectedRow.InterfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(), InterfacesEnum.LoyaltyLite.GetDescription(),
                  InterfacesEnum.MassImport.GetDescription()) &&
                   _isNumericBucket && redeemedAmount.HasValue)
                {
                    res = GetFormattedAmount(redeemedAmount.Value * _numericBucketCoversionRate, selectedRow.DataPrecision, _numericBucketCurrencySymbol);
                }

                else if (redeemedAmount.HasValue)
                {
                    res = GetFormattedAmount(redeemedAmount.Value, selectedRow.DataPrecision, _numericBucketCurrencySymbol);
                }
            }



            return res;
        }

        private string GetActualIssuedAmount(PlayerCompTransaction selectedRow, decimal amt)
        {
            string res = string.Empty;

            var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName.Equals(selectedRow.Bucket, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

            bool _isNumericBucket = false;
            decimal _numericBucketCoversionRate = 0;
            string _numericBucketCurrencySymbol = String.Empty;
            if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
            {
                _isNumericBucket = true;
                var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                       where bucket.IsPrimaryBucket
                                       select bucket.Id)?.FirstOrDefault();
                var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                if (bucketInfo != null)
                {
                    _numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                    _numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                }


                if (selectedRow.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase)
               && selectedRow.InterfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(), InterfacesEnum.LoyaltyLite.GetDescription(),
                  InterfacesEnum.MassImport.GetDescription()) &&
               _isNumericBucket)
                {
                    res = GetFormattedAmount(amt * _numericBucketCoversionRate, selectedRow.DataPrecision, _numericBucketCurrencySymbol);
                }
                else
                {
                    res = GetFormattedAmount(amt, selectedRow.DataPrecision, _numericBucketCurrencySymbol);
                }
            }

            return res;
        }

        private string GetCostToPlayerAmount(PlayerCompTransactionDetail detail, string currencySymbol, int dataPrecisionValue)
        {
            if (detail.TransactionStatus.ToLower() == "issue")
            {
                return GetFormattedAmount(Math.Abs(detail.IssuedAmount), (short)dataPrecisionValue, currencySymbol);
            }
            else if (detail.TransactionStatus.ToLower() == "redeem")
            {
                return GetFormattedAmount(Math.Abs(detail.RedeemedAmount.Value), (short)dataPrecisionValue, currencySymbol);
            }
            else if (detail.TransactionStatus.ToLower() == "void")
            {
                var amount = detail.RedeemedAmount == null ? detail.IssuedAmount : detail.RedeemedAmount.Value;
                return GetFormattedAmount(Math.Abs(amount), (short)dataPrecisionValue, currencySymbol);
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetRemainingComp(string transactionStatus, string issuedAmount)
        {
            string remainingComp = string.Empty;
            try
            {
                if (transactionStatus.Equals("Adjustment", StringComparison.InvariantCultureIgnoreCase))
                {
                    remainingComp = string.Empty;
                }
                else if (transactionStatus.Equals("Issue", StringComparison.InvariantCultureIgnoreCase))
                {
                    remainingComp = issuedAmount;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  GetRemainingComp CloseButton_Click -->" + ex.Message);
            }
            return remainingComp;
        }

        private void NonCompTransactionsxamGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            if (e.Cell.Column.Key.Equals("TransactionDateTime"))
            {
                PlayerNonCompTransaction _selectedRow = (PlayerNonCompTransaction)NonCompTransactionsxamGrid.ActiveCell.Row.Data;
                if (_selectedRow != null)
                {
                    PlayerNonCompTransactionDetail transactionDetail = _clientManager.GetPlayerNonCompTransactionsDetail(_selectedRow.TransactionID);
                    PointTransactionDetail tranDetail = new PointTransactionDetail
                    {
                        Amount = _selectedRow.FormattedAmount,
                        BucketView = _selectedRow.Bucket,
                        Comments = transactionDetail.Comment,
                        Reason = transactionDetail.Reason,
                        GamingDate = _selectedRow.GamingDate,
                        Outlet = _selectedRow.Outlet,
                        PropertyName = _selectedRow.Property,
                        TransactionDate = _selectedRow.TransactionDateTime,
                        TransactionType = _selectedRow.TransactionType
                    };
                    PointTransactionDetailVM pointTransactionDetailViewModel = new PointTransactionDetailVM
                        ((PointTransactionDetailPanel.Content != null && PointTransactionDetailPanel.Content is IPointTransactionDetailView) ? PointTransactionDetailPanel.Content as IPointTransactionDetailView : new uctlPointTransactionDetail(),
                        null,
                        null,
                        ClientManager.logEvent)
                    {
                        ViewVisible = true,
                        TransactionDetailData = tranDetail
                    };

                    PointTransactionDetailPanel.Content = pointTransactionDetailViewModel.MyView;
                }
                else
                {
                    PointTransactionDetailPanel.Content = null;
                }
            }
        }

        private void BtnCompRedeem_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_Victim || _Deceased || _Archived)
                {
                    App.getMessage(DAP_PLAYER_DENY);
                    ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return;
                }
                else if (UIHelper.ValidatePlayerRestriction(Restrictions.RedeemComp, this.Parent))
                {
                    return;
                }

                var selectedComps = (PlayerCompTransaction)this.CompTransactionsxamGrid.ActiveItem;
                (long groupTransactioniId, decimal amount) = ClientManager.GetTransactionToVoid(null, selectedComps.TransactionID);
                var totalCompAmount = selectedComps.CompAmount;
                if (groupTransactioniId > 0)
                    totalCompAmount += Math.Abs(amount);
                // ClientManager.CurrentSelectedCompTransaction.CompAmount = totalCompAmount;
                ClientManager.CurrentSelectedPlayerCompAmount = totalCompAmount;
                ClientManager.CurrentSelectedCompStatus = selectedComps.Status;
                ClientManager.CurrentSelectedCompTransaction = selectedComps;
                ClientManager.CurrentSelectedBucketViewId = ((BucketViewInfo)CmbBucketType.SelectedValue).Id;
                UIHelper.LoadComponent(this.Parent, UIHelper.REDEEMCOMP);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerTransactions btnCompRedeem_Click -->" + ex.Message);
            }
        }

        private void BtnCompVoid_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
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

                var selectedComps = (PlayerCompTransaction)this.CompTransactionsxamGrid.ActiveItem;
                if (selectedComps == null) return;

                var playerTransactionDetail = _clientManager.GetPlayerCompTransactionsDetail(selectedComps.TransactionID);
                if (playerTransactionDetail == null) return;

                var bucketViewInfo = ClientManager.BucketViewInfoCollection.ToList().Where(x => x.DisplayName == selectedComps.Bucket).FirstOrDefault();

                bool isnumeric = false;

                if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric
                    && selectedComps.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase)
                        && selectedComps.InterfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(), InterfacesEnum.LoyaltyLite.GetDescription(),
                        InterfacesEnum.MassImport.GetDescription()))
                {
                    isnumeric = true;
                }

                ClientManager.ConfirmUpdateMessage = string.Format("Void {0} for {1} at the {2} on the {3}", playerTransactionDetail.CompItem, (isnumeric ? selectedComps.FormattedCompValue : selectedComps.FormattedCompAmount).Replace("(", string.Empty).Replace(")", string.Empty), selectedComps.Outlet, selectedComps.Property);

                ConfirmBox.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerTransactions BtnCompVoid_OnClick -- > " + ex.Message);
            }
        }

        private void EnableButtons(PlayerCompTransaction compTransaction)
        {
            var isRedeemAllowed = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REDEEMCOMP") != null;
            var isVoidAllowed = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VOIDCOMP") != null;
            var bucketViewId = ((BucketViewInfo)CmbBucketType.SelectedValue).Id;

            try
            {
                EnableRedeemButton(false);
                EnableVoidButton(false);
                if (compTransaction == null) return;

                var initiatorStatus = compTransaction.TransactionInitiator;
                var transType = compTransaction.Status;
                var transactionDetail = compTransaction;

                var playerTransactionDetail = _clientManager.GetPlayerCompTransactionsDetail(compTransaction.TransactionID);
                if (playerTransactionDetail == null) return;

                var interfaceEnum = DBUtil.ToEnum<InterfacesEnum>(compTransaction.InterfaceName);

                if (compTransaction.Status.Equals("Issue"))
                {
                    if (isRedeemAllowed && IsValidRedeemption(bucketViewId)
                         && DateTimeOffset.Now > playerTransactionDetail.IssuedDate)
                    {
                        EnableRedeemButton(true);
                    }
                    if (isVoidAllowed && interfaceEnum != InterfacesEnum.Kiosk) //For Kiosk, Do not show Void button                    
                    {
                        EnableVoidButton(true);
                    }

                }
                else if (initiatorStatus.Equals(TransactionInitiatorsEnum.Prize.ToString(), StringComparison.InvariantCultureIgnoreCase) &&
                        (transType.Equals(TransactionInitiatorStatusEnum.Redeem.ToString(), StringComparison.InvariantCultureIgnoreCase)
                       || transType.Equals(TransactionInitiatorStatusEnum.Return.ToString(), StringComparison.InvariantCultureIgnoreCase)))
                {
                    //todo 
                    //linkVoid.ToolTip = Localize("NO_VOID_REDEEMED_MSG");
                    EnableVoidButton(false);
                }
                else if (transType.Equals("Redeem") && isVoidAllowed && interfaceEnum != InterfacesEnum.Kiosk) //For Kiosk, Do not show Void button     
                {
                    EnableVoidButton(true);
                }

                if (initiatorStatus.Equals("EventBlock", StringComparison.InvariantCultureIgnoreCase) ||
                    initiatorStatus.Equals("Doorman", StringComparison.InvariantCultureIgnoreCase))
                {
                    EnableVoidButton(false);
                }

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerTransactions EnableButtons -- > " + ex);
            }
        }

        private bool IsValidRedeemption(int bucketViewId)
        {
            bool isValidRedeemption = false;
            try
            {
                var bucketRedeemStartDates = new List<DateTime>();
                var bucketRedeemEndDates = new List<DateTime>();
                if (!ClientManager.AllBucketViews.IsNullOrEmpty()
                    && !ClientManager.BucketInfoCollection.IsNullOrEmpty())
                {
                    var bucketViewInfos = ClientManager.AllBucketViews.FirstOrDefault(bv => bv.Id.Equals(bucketViewId))?.BucketInfo;
                    if (bucketViewInfos != null)
                    {
                        bucketViewInfos.ToList().ForEach(bi =>
                        {
                            var bucket = ClientManager.BucketInfoCollection.FirstOrDefault(b => b.ID.Equals(bi.Id));

                            DateTime bucketRedeemStartDate = bucket.RedeemBeginDateTime;
                            if (!bucketRedeemStartDates.Any(a => a.Equals(bucketRedeemStartDate)))
                            {
                                bucketRedeemStartDates.Add(bucketRedeemStartDate);
                            }

                            DateTime bucketRedeemEndDate = bucket.RedeemEndDateTime != null ? bucket.RedeemEndDateTime.Value : new DateTime();
                            if (!bucketRedeemEndDates.Any(a => a.Equals(bucketRedeemEndDate)))
                            {
                                bucketRedeemEndDates.Add(bucketRedeemEndDate);
                            }
                        });
                    }
                }
                var maxRedeemDate = bucketRedeemEndDates.Max(x => x);
                bool isValidStartDate = (bucketRedeemStartDates != null && bucketRedeemStartDates.Any(sd => DateTime.Now >= sd)) ? true : false;
                bool isValidEndDate = (bucketRedeemEndDates.Any(brd => brd.Equals(DateTime.MinValue)) || (DateTime.Now <= maxRedeemDate)) ? true : false;
                isValidRedeemption = (isValidStartDate && isValidEndDate) ? true : false;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerTransactions IsValidRedeemption -- > " + ex);
            }
            return isValidRedeemption;
        }

        private void EnableVoidButton(bool isEnabled)
        {
            if (isEnabled)
            {
                btnCompVoid.IsEnabled = true;
                btnCompVoid.Background = System.Windows.Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
                btnCompVoid.Foreground = Brushes.White;
            }
            else
            {
                btnCompVoid.IsEnabled = false;
                btnCompVoid.Background = Brushes.Silver;
                btnCompVoid.Foreground = Brushes.Black;
            }
        }

        private void EnableRedeemButton(bool isEnabled)
        {
            if (isEnabled)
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

        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.VoidBucketBalance;
            ClientManager.IsBucketFunctionEnabled = IsFunctionalAuthorizationEnabled();
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        private void AuthorizationBox_AuthorizationConfirmed()
        {
            var selectedComps = (PlayerCompTransaction)this.CompTransactionsxamGrid.ActiveItem;
            if (selectedComps == null) return;

            isNonComp = NonCompTransactionsxamGrid.ActiveItem != null;
            ClientManager.CurrentSelectedBucketViewId = ((BucketViewInfo)CmbBucketType.SelectedValue).Id;
            List<CompIssueReversal> voidRequest = new List<CompIssueReversal>();

            var voidcomp = new CompIssueReversal()
            {
                Amount = (Math.Abs(selectedComps.CompAmount) > 0) ? (int?)null : 0,
                BucketViewId = ((BucketViewInfo)CmbBucketType.SelectedValue).Id,
                DefaultPropertyId = ClientManager.PropertyID,
                InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.LoyaltyLite,
                OverrideTypeId = (long)ClientManager.OverRideType.VoidBucketBalance,
                ParentTransactionId = selectedComps.TransactionID,
                PlayerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId),
                UserId = ClientManager.LoggedInUserId,
                ReasonId = ClientManager.IsBucketFunctionEnabled ? ClientManager.ConfirmReasonCodeId : (long?)null,
                Comments = ClientManager.IsBucketFunctionEnabled ? ClientManager.ValidateComments : string.Empty,
                TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem
            };

            voidRequest.Add(voidcomp);

            (long groupTransactioniId, decimal amount) = ClientManager.GetTransactionToVoid(null, selectedComps.TransactionID);

            if (groupTransactioniId > 0)
            {


                var voidGroupComp = new CompIssueReversal()
                {
                    Amount = null,
                    BucketViewId = ((BucketViewInfo)CmbBucketType.SelectedValue).Id,
                    DefaultPropertyId = ClientManager.PropertyID,
                    InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.LoyaltyLite,
                    OverrideTypeId = (long)ClientManager.OverRideType.VoidBucketBalance,
                    ParentTransactionId = groupTransactioniId,
                    PlayerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId),
                    UserId = ClientManager.LoggedInUserId,
                    ReasonId = ClientManager.IsBucketFunctionEnabled ? ClientManager.ConfirmReasonCodeId : (long?)null,
                    Comments = ClientManager.IsBucketFunctionEnabled ? ClientManager.ValidateComments : string.Empty,
                    TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem,
                    GroupTranReversal = true
                };
                voidRequest.Add(voidGroupComp);


            }
            (bool isSuccess, string message, _) = ClientManager.VoidComp(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), voidRequest);


            if (isSuccess)
            {
                ConfirmBoxRemove.Visibility = Visibility.Visible;
            }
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
                UIHelper.LoadComponent(this.Parent, UIHelper.PlayerTransactions);
            }
            else
            {
                ConfirmBoxRemove.DialogTitleLabel.Text = "VOID COMP";
                ConfirmBoxRemove.MessageTextBlock.Text = (isNonComp) ? MSG_NON_COMP_VOID_SUCCESS : MSG_COMP_VOID_SUCCESS;
            }
        }

        private bool IsFunctionalAuthorizationEnabled()
        {
            var selectedBucketView = (BucketViewInfo)CmbBucketType.SelectedValue;
            var isFunctionAuthEnabled = false;
            try
            {
                Dictionary<int, bool> dictFunctionAuthEnabledBuckets = new Dictionary<int, bool>();
                var bucketViewBuckets = selectedBucketView?.BucketInfo.ToList();

                if (!bucketViewBuckets.IsNullOrEmpty()
                    && ClientManager.BucketInfoCollection != null)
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

        private void cmbdateRange_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Thickness margin = ButtonSearch.Margin;
            margin.Right = 5;
            margin.Top = 5;
            margin.Bottom = 0;
            txtFromDate.Text = txtToDate.Text = string.Empty;
            pnlErrorMessage.Visibility = Visibility.Collapsed;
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

        private void ButtonSearch_Click(object sender, RoutedEventArgs e)
        {
            pnlErrorMessage.Visibility = Visibility.Collapsed;
            errorMessage.Content = string.Empty;

            if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                DateTime startDate = Convert.ToDateTime(txtFromDate.Text);
                DateTime endDate = Convert.ToDateTime(txtToDate.Text);
                if (startDate > endDate)
                {
                    pnlErrorMessage.Visibility = Visibility.Visible;
                    errorMessage.Content = GlobalConstants.INVALID_DATE_RANGE;
                    return;
                }
            }

            Transactions_OnSelectionChanged();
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

    }
}
