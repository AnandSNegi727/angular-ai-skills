using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using BalanceLookupWidget.DAL;
using BalanceLookupWidget.Entity;
using BalanceLookupWidget.svcOpen;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared.WPFCommonSupport.ViewModels;
using commonBusinessObject = ATI.Loyalty.Common.Shared.BusinessObjects;
namespace BalanceLookupWidget.UserConrols
{
    /// <summary>
    /// Interaction logic for uctlPlayerBalanceLookup.xaml
    /// </summary>
    public partial class uctlPlayerBalanceLookup : UserControl
    {
        #region Constants
        private const string MsgBucketNotFound = "Please select correct Bucket.";
        #endregion

        #region Private fields
        string[] corp = new string[5];
        List<BucketViewInfo> _validBucketViews = null;
        List<BucketInfo> _bucketInfos = null;
        List<Currencies> _currencies = null;
        IConfigurationBLL _configurationBll;
        decimal _cashbackMultiplierValue;
        decimal _s2sMoney;
        #endregion

        public uctlPlayerBalanceLookup()
        {
            InitializeComponent();
            InitilizeButtons();
            BindBucketDropDown();
        }

        public decimal S2SMoney
        {
            get
            {
                if (this._s2sMoney.Equals(0))
                {
                    _configurationBll = new ConfigurationBLL();
                    var s2sConfig = _configurationBll.LoadConfigurationByName(ConfigSectionNames.S2SMoney151);
                    if (s2sConfig != null)
                    {
                        decimal.TryParse(s2sConfig.ConfigValue1, out this._s2sMoney);
                    }
                }
                return this._s2sMoney;
            }
        }

        public decimal CashbackMultiplierValue
        {
            get
            {
                if (this._cashbackMultiplierValue.Equals(0))
                {
                    _configurationBll = new ConfigurationBLL();
                    var s2sConfig = _configurationBll.LoadConfigurationByName(ConfigSectionNames.CashbackMultiplierValue);
                    if (s2sConfig != null)
                    {
                        decimal.TryParse(s2sConfig.ConfigValue1, out this._cashbackMultiplierValue);
                    }
                }
                return this._cashbackMultiplierValue;
            }
        }

        public List<BucketViewInfo> ValidBucketViews
        {
            get
            {
                _validBucketViews = this.GetValidBucketViews();
                return _validBucketViews;
            }
        }

        public List<BucketInfo> BucketInfos
        {
            get
            {
                _bucketInfos = AtiBucketApiHandler.AccessApi(null).GetAllExtendedBuckets();
                return _bucketInfos;
            }
        }

        public List<Currencies> Currencies
        {
            get
            {
                var bucketLookups = AtiBucketApiHandler.AccessApi(null).GetBucketLookUps();
                _currencies = bucketLookups?.Currencies.ToList();
                return _currencies;
            }
        }

        private void BindBucketDropDown()
        {
            ObservableCollection<MultiSelectComboBoxItemViewModel> items = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
            this.ValidBucketViews.ForEach(x =>
            items.Add(
                new MultiSelectComboBoxItemViewModel()
                {
                    ItemDisplay = x.DisplayName,
                    ItemId = x.Id,
                    IsSelected = false
                }));

            ddBucket.DataContext = new MultiSelectComboBoxViewModel(items);
        }
        private void InitilizeButtons()
        {
            for (int i = 0; i < 5; i++)
            {
                if (i < 5 - Properties.Settings.Default.CorpCode.Count)
                    corp[i] = string.Empty;
                else
                    corp[i] = Properties.Settings.Default.CorpCode[i + Properties.Settings.Default.CorpCode.Count - 5];
            }
            btnA.Visibility = string.IsNullOrWhiteSpace(corp[0]) ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
            btnB.Visibility = string.IsNullOrWhiteSpace(corp[1]) ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
            btnC.Visibility = string.IsNullOrWhiteSpace(corp[2]) ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
            btnD.Visibility = string.IsNullOrWhiteSpace(corp[3]) ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
            btnE.Visibility = string.IsNullOrWhiteSpace(corp[4]) ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;

            btnA.Content = corp[0];
            btnB.Content = corp[1];
            btnC.Content = corp[2];
            btnD.Content = corp[3];
            btnE.Content = corp[4];
        }

        #region Button Click
        private void btn1_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += "1";
        }

        private void btn2_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += "2";
        }

        private void btn3_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += "3";
        }

        private void btn0_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += "0";
        }

        private void btn4_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += "4";
        }

        private void btn5_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += "5";
        }

        private void btn6_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += "6";
        }

        private void btn7_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += "7";
        }

        private void btn8_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += "8";
        }

        private void btn9_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += "9";
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text = string.Empty;
            var multiSelectViewModel = ddBucket.DataContext as MultiSelectComboBoxViewModel;
            if (multiSelectViewModel != null && !multiSelectViewModel.DropDownItems.IsNullOrEmpty())
            {
                foreach (var item in multiSelectViewModel.DropDownItems.Where(x=>x.IsSelected))
                {
                    item.IsSelected = false;
                }
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtPlayerID.Text))
                txtPlayerID.Text = txtPlayerID.Text.Substring(0, txtPlayerID.Text.Length - 1);
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application curApp = Application.Current;
            curApp.Shutdown();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            this.LookupPlayer();
        }

        public List<BucketViewInfo> GetValidBucketViews()
        {
            List<long> adGroupIds = new List<long>();
            List<BucketViewInfo> validBucketViews = new List<BucketViewInfo>();
			try
			{
				List<BucketInfo> bucketInfoCollection = AtiBucketApiHandler.AccessApi(null).GetAllExtendedBuckets();
				List<BucketViewInfo> extendedBucketViewList = AtiBucketApiHandler.AccessApi(null).GetAllBucketViews();
				if (extendedBucketViewList != null)
				{
					extendedBucketViewList = extendedBucketViewList.Where(x =>
						x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
					var _bucketPermissionDal = new BucketPermissionDal(LoggingManagerSerilog.Log, GlobalConstants.PennDB);
					var bucketViewAdGroups = _bucketPermissionDal.GetAllBucketViewAdGroup(adGroupIds);

					ValidateBucketViewRequest request = new ValidateBucketViewRequest()
					{
						BucketViewsToValidate = extendedBucketViewList,
						Buckets = bucketInfoCollection,
						BucketViewAdGroups = bucketViewAdGroups,
						BucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active },
						CurrentPropertyDateTime = DateTime.Now,
						ExcludeDComp = true,
						ExcludeFreePlayBuckets = true,
						ExcludePromo = false,
						ExcludeTierPoint = false
					};

					var response = BucketViewsHelper.Instance().ValidateBucketViews(request);
					response.ValidBucketViews.RemoveAll(bv => bv.BucketInfo.Any(y => y.IsPrimaryBucket && this.BucketInfos.Any(z => z.ID.Equals(y.Id) && !z.IsVisibleToPlayers)));
					validBucketViews = response.ValidBucketViews;
				}
			}
			catch (Exception ex)
			{
				LoggingManager.WriteError("Error Loading Buckets", ex);
			}
            return validBucketViews;
        }
        private void LookupPlayer()
        {
            string uPlayerID = string.Empty;
            bool corpCodeFound = false;
            var multiSelectViewModel = ddBucket.DataContext as MultiSelectComboBoxViewModel;
            if (multiSelectViewModel == null || multiSelectViewModel.DropDownItems.IsNullOrEmpty() || !multiSelectViewModel.DropDownItems.Any(x=>x.IsSelected))
            {
                MessageBox.Show(MsgBucketNotFound);
                return;
            }
            
            if (!string.IsNullOrEmpty(txtPlayerID.Text))
            {
                txtPlayerID.Text = txtPlayerID.Text.Trim();
            }

            foreach (string corp in Properties.Settings.Default.CorpCode)
            {
                if (!string.IsNullOrEmpty(txtPlayerID.Text) && txtPlayerID.Text.Substring(0, 1).ToUpper() == corp.Substring(0, 1).ToUpper())
                {
                    corpCodeFound = true;
                }
            }

            if (txtPlayerID.Text.Length == 11 && corpCodeFound)
            {
                uPlayerID = txtPlayerID.Text.ToUpper();
            }
            else
            {
                int playerid;
                if (int.TryParse(txtPlayerID.Text, out playerid))
                {
                    try
                    {
                        List<ExternalIDName> list = ATIDAL.usp_ExternalIDNameByPlayerID_sel(playerid);
                        if (list.Count() > 0)
                        {
                            uPlayerID = list[0].ExternalID;
                        }
                        else
                        {
                            MessageBox.Show(Properties.Settings.Default.MsgPlayerNotFount);
                            return;
                        }
                    }
                    catch
                    {
                        MessageBox.Show(Properties.Settings.Default.MsgDatabaseError);
                        return;
                    }

                }
                else
                {
                    MessageBox.Show(Properties.Settings.Default.MsgInvalidPlayerID);
                    return;
                }
            }

            LoggingManager.NewCorrelationId();
            ContextCorrelator.CurrentUniversalPlayerID = uPlayerID;
            try
            {
                using (OpenGatewayMessageClient client = new svcOpen.OpenGatewayMessageClient())
                {
                    bool error;
                    string errmsg;
                    string clientid = System.Configuration.ConfigurationManager.AppSettings["Client"].ToString();
                    string authorzationcode = App.DecryptedPassword;
                    string sessionid = client.OpenSession(out error, out errmsg, clientid, authorzationcode);
                    if (error)
                    {
                        MessageBox.Show(errmsg);
                    }
                    else
                    {
                        PlayerBalanceResponse one = null;
                        GetPlayerInfoResponse one1 = null;
                        List<Thread> threads = new List<Thread>();
                        threads.Add(new Thread(() => one = client.GetPlayerBalance(sessionid, new PlayerBalanceRequest() { playerId = uPlayerID, includeAll = true })));
                        threads.Add(new Thread(() => one1 = client.GetPlayerInfo(sessionid, new GetPlayerInfoRequest() { playerId = uPlayerID })));
                        foreach (var thread in threads)
                            thread.Start();
                        foreach (var thread in threads)
                            thread.Join();

                        if (one.errorCode != null)
                        {
                            MessageBox.Show(one.errorText);
                        }
                        else
                        {
                            ObservableCollection<commonBusinessObject.PopupBucketViewBalance> bucketBalances = new ObservableCollection<commonBusinessObject.PopupBucketViewBalance>();
                            if (one != null && !one.playerBalanceList.IsNullOrEmpty())
                            {
                                var localBucketViews = this.ValidBucketViews;
                                if (multiSelectViewModel != null && !multiSelectViewModel.DropDownItems.IsNullOrEmpty())
                                {
                                    foreach (var item in multiSelectViewModel.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0))
                                    {
                                        int bucketViewId = (int)item.ItemId;
                                        var bucketView = localBucketViews.FirstOrDefault(x => x.Id.Equals(bucketViewId));
                                        if (bucketView != null)
                                        {
                                            var balanceDetail = one.playerBalanceList.FirstOrDefault(b => b.accountId.Equals(bucketView.XmlName, StringComparison.InvariantCultureIgnoreCase));
                                            if (balanceDetail != null)
                                            {
                                                var bucket = bucketView.IsDefaultBucketView ? bucketView.BucketInfo.FirstOrDefault() : bucketView.BucketInfo.FirstOrDefault(x => x.IsPrimaryBucket);
                                                var bucketDetail = this.BucketInfos.FirstOrDefault(b => b.ID.Equals(bucket.Id));
                                                if (bucketDetail != null)
                                                {
                                                    var bucketCurrencyDetail = BucketInfosHelper.Instance().GetBucketPrecisionAndCurrencyId(bucket.Id, this.BucketInfos);
                                                    decimal balance = bucketDetail.IsRedeemableAtEGM ? (balanceDetail.accountBalance / this.CashbackMultiplierValue) : balanceDetail.accountBalance;
                                                    balance = bucketDetail.IsCompBucket ? (balance / this.S2SMoney) : balance;
                                                    bucketBalances.Add(new commonBusinessObject.PopupBucketViewBalance()
                                                    {
                                                        Name = bucketView.DisplayName,
                                                        TruncationLength = 16,
                                                        Balance = FormatUtility.GetFormattedAmount(balance, (short)bucketCurrencyDetail.Item1, CurrencyHelper.Instance().GetCurrencySymbolById(bucketCurrencyDetail.Item2, this.Currencies))
                                                    }); 
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            BalancePopup popup = new BalancePopup();
                            popup.lblName.Text = one1.playerProfile.fullName;
                            popup.lblPlayerID.Text = uPlayerID;
                            popup.BalanceGrid.ItemsSource = bucketBalances;
                            popup.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                            popup.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Properties.Settings.Default.MsgGatewayError + ex.Message);
            }
        }

        #endregion

        private void btnA_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += btnA.Content;
        }

        private void btnB_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += btnB.Content;
        }

        private void btnC_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += btnC.Content;
        }

        private void btnD_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += btnD.Content;
        }

        private void btnE_Click(object sender, RoutedEventArgs e)
        {
            txtPlayerID.Text += btnE.Content;
        }
    }
}
