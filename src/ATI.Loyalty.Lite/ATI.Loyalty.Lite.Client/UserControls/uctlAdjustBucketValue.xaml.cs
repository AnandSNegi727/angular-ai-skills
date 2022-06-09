using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages.Request.Transactions;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using EbBucketStore = Ati.Buckets.Models.BO.BucketStore;
using EbBucketView = Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.Lite.Entity;
namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Delegate adjustBucketValuesdel
    /// </summary>
    /// <param name="objBucketInfo">The object bucket information.</param>
    /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
    public delegate bool adjustBucketValuesdel(BucketInfo objBucketInfo);
    public delegate string PromoAdjustment(PromoAdjustmentRequestMessage requestMessage);
    public delegate string BucketAdjustment(AdjustmentRequestMessage requestMessage);

    public partial class uctlAdjustBucketValue : UserControl
    {
        #region Constants
        private const string ERROR_CLOSE_BUTTON_CLICK = "Error in  uctlAdjustBucketValue CloseButton_Click -->";
        private const string MESSAGE = "Adjustment needs to meet following criteria:\n 1. Non-zero number in range from -9999999.99 to 9999999.99 \n 2. Up to 2 digits after decimal point";
        private const string ERROR_YES_BUTTON_CLICK = "Error in  uctlAdjustBucketValue YesButton_Click -->";
        private const string ERROR_CONFIRMBOX = "Error in ConfirmBox_UserConfirmed function in uctlAdjustBucketValue.xaml";
        private const string SC_ADJUST_PROPERTY_SELECT = "SC_ADJUSTPROPERTYSELECT";
        private const string USER = @"\user";
        private const string LOYALTYLITE = "LoyaltyLite";
        private const string SAVEFAIL = "SaveFail";
        private const string ACCOUNT_FROZEN_MESSAGE = "Promo Account Frozen for Player/Linked Player";
        private const string NOTADJUSTEDFOR = " not adjusted for ";
        private const string ADJUSTEDFOR = " adjusted for ";
        private const string ADJUSTBUCKETVALUE = "Adjust {0}";
        private const string BUCKETVALUEADJUST = "{0} Adjustment";
        private const string PROMO = "Promo";
        private const string SC_PROMOADJLOCAL = "SC_PROMOADJLOCAL";
        private const string SC_EDITADJEXPIRATION = "SC_EDITADJEXPIRATION";
        private const string CONTROL_LOADED = "uctlAdjustBucketValue.xaml loaded.";
        private const string ERROR_CONTROL_LOADED = "Error in  uctlAdjustBucketValue UserControl_Loaded -->";
        private const string ERROR_CONFIRMBOX_VISIBLECHANGED = "Error in  uctlAdjustChoiceCredits ConfirmBox_IsVisibleChanged -->";
        private const string ERROR_AUTHBOX_VISIBLECHANGED = "Error in  uctlAdjustBucketValue AuthorizationBox_IsVisibleChanged -->";
        private const string ERROR_BUCKET_TEXTCHANGED = "Error in  uctlAdjustBucketValue BucketAdjustmentTextBox_TextChanged -->";
        private const string CONTROL_UNLOADED = "uctlAdjustBucketValue.xaml unloaded.";
        private const string ERROR_CONTROL_UNLOADED = "Error in  uctlAdjustBucketValue UserControl_Unloaded -->";
        private const string PARAM_PROPERTY_NAME = "PropertyName";
        private const string PARAM_PROPERTY_ID = "PropertyId";
        private const string ERROR_INSUFFICIENT_BALANCE = "InsufPromo";
        private const string ADJUST_BY = "Adjust {1} by ${0:0.00}";
        private const string WITHDRAW = "W";
        private const string DEPOSIT = "D";
        private const string LOCAL_PROPERTY = "N";
        private const string UniverseLocalControlled = "L";
        private const string PromoFreze = "PromoFreze";
        private const string PROMOLOCALCONTROLLED = "PROMOLOCAL";
        private const string ERROR_INVALID_EXPIRATION_DATE = "Please enter valid Expiration date.";
        private const string INVALID_BUCKET_MESSAGE = "Please select a Bucket.";
        private const string INVALID_BUCKET_VIEW_MESSAGE = "Please select a bucket/consolidated Bucket.";
        private const string PROMO_LOCAL_CONTROLLED = "Universal Promo cannot be adjusted for Promo Local Controlled property";

        private const string PROCESSED_SUCCESSFULLY = "Processed Successfully";
        private const string INVALID_NUMBER_MESSAGE = "Please enter a valid number!";
        private const string ENTER_VALUE_MESSAGE = "You need to enter a value.";
        private const string INVALID_PROPERTY_MESSAGE = "Please select a property.";

        #endregion
        bool _defaultPropertyLocalControlled = false;
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager clientManager = new ClientManager();

        TimeSpan _gamingTime;

        /// <summary>
        /// The promo expiration date
        /// </summary>
        ExpirationRule promoExpirationRule = null;
        /// <summary>
        /// The function property select
        /// </summary>
        ADGroupFunctions function_PropertySelect, function_PromoAdjLocal, function_EditAdjExpiration;
        private List<EbBucketView.BucketViewInfo> _bucketViewInfos;
        private List<EbBucketStore.BucketInfo> _bucketInfos;

        private List<EbBucketView.BucketViewInfo> DefaultAndConsolidatedBucketViewCollection
        {
            get
            {
                if (_bucketViewInfos == null)
                {
                    _bucketViewInfos = ClientManager.DefaultAndConsolidatedBucketViewInfoCollection;
                }

                return _bucketViewInfos;
            }
            set => _bucketViewInfos = value;
        }

        private List<EbBucketStore.BucketInfo> BucketInfoCollection
        {
            get
            {
                if (_bucketInfos == null)
                {
                    _bucketInfos = ClientManager.BucketInfoCollection;
                }

                return _bucketInfos;
            }
            set => _bucketInfos = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlAdjustBucketValue"/> class.
        /// </summary>
        public uctlAdjustBucketValue()
        {
            InitializeComponent();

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
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, ERROR_CLOSE_BUTTON_CLICK + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the YesButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ValidateAdjustment())
                {
                    int.TryParse(BucketViewComboBox.SelectedValue.ToString(), out int bucketViewId);
                    int bucketId = Convert.ToInt32(BucketComboBox.SelectedValue);
                    if (bucketId.Equals(0))
                    {
                        bucketId = DefaultAndConsolidatedBucketViewCollection.SingleOrDefault(bv => bv.Id.Equals(bucketViewId)).BucketInfo.SingleOrDefault().Id;
                    }
                    var bucketInfo = BucketInfoCollection.FirstOrDefault(b => b.ID.Equals(bucketId));
                    var balance = ClientManager.GetFormatedBalance(Decimal.Parse(BucketAdjustmentTextBox.Text.Trim()), bucketInfo.DataPrecision, bucketInfo.CurrencySymbol);
                    ClientManager.ConfirmUpdateMessage = $"Adjust { ((EbBucketView.BucketViewInfo)BucketViewComboBox.SelectedItem).DisplayName } by {balance}";
                    ConfirmBox.Visibility = Visibility.Visible;
                }

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, ERROR_YES_BUTTON_CLICK + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the CancelButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// Confirms the box user confirmed.
        /// </summary>
        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            var dict = ClientManager.AuthorisationBucketViews.FirstOrDefault(x => x.Key == Convert.ToInt64(BucketViewComboBox.SelectedValue));
            ClientManager.OverrideType = ClientManager.OverRideType.AdjustBucketBalance;
            ClientManager.IsBucketFunctionEnabled = dict.Value;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Authorizations the box user confirmed.
        /// </summary>
        private void AuthorizationBox_UserConfirmed()
        {
            try
            {
                AuthorizationBox.Visibility = Visibility.Hidden;
                AdjustBucketValue();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"{ERROR_CONFIRMBOX} - {ex.Message}");
            }
        }
        /// <summary>
        /// Completeds the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        private void Completed(IAsyncResult result)
        {
            ClientManager.Insertcompleted();

        }
        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BucketInfoCollection = ClientManager.BucketInfoCollection;
                DialogTitleLabel.Text = Constants.AdjustBucketValue;
                BucketAdjLabel.Text = Constants.AdjustmentValue;
                DisplayPromoControls(Visibility.Hidden);
                BindBucketViews();
                BindProperties();
                ClientManager.logEvent(LogLevel.INFO, CONTROL_LOADED);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, ERROR_CONTROL_LOADED + ex.Message);
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the ConfirmBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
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
                ClientManager.logEvent(LogLevel.ERROR, ERROR_CONFIRMBOX_VISIBLECHANGED + ex.Message);
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the AuthorizationBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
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
                ClientManager.logEvent(LogLevel.ERROR, ERROR_AUTHBOX_VISIBLECHANGED + ex.Message);
            }
        }

        /// <summary>
        /// Handles the TextChanged event of the BucketAdjustmentTextBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void BucketAdjustmentTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                var dict = ClientManager.FreePlayBucketViews.Where(x => x.Key == Convert.ToInt64(BucketViewComboBox.SelectedValue)).FirstOrDefault();

                BucketAdjustmentTextBox.Background = Brushes.White;
                BucketAdjustmentTextBox.Foreground = Brushes.Black;

                if (dict.Value)
                {
                    if (function_PromoAdjLocal != null)
                        IsUniversalCheckBox.IsEnabled = true;
                    if (_defaultPropertyLocalControlled)
                        IsUniversalCheckBox.IsEnabled = false;

                    if (BucketAdjustmentTextBox.Text.Contains("-"))
                    {
                        ExpirationDateLabel.Visibility = Visibility.Hidden;
                        ExpirationDatePicker.Visibility = Visibility.Hidden;
                        IsDefaultExpirationCheckBox.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        ExpirationDateLabel.Visibility = Visibility.Visible;
                        ExpirationDatePicker.Visibility = Visibility.Visible;
                        if (function_EditAdjExpiration != null)
                            IsDefaultExpirationCheckBox.Visibility = Visibility.Visible;

                        PropertyComboBox.IsEnabled = !IsUniversalCheckBox.IsChecked.GetValueOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, ERROR_BUCKET_TEXTCHANGED + ex.Message);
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
                ClientManager.logEvent(LogLevel.INFO, CONTROL_UNLOADED);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, ERROR_CONTROL_UNLOADED + ex.Message);
            }
        }

        /// <summary>
        /// Binds the properties.
        /// </summary>
        private void BindProperties()
        {
            if (App.AssignedProperty != null)
            {
                var propIds = (from p in App.AssignedProperty select p.PropertyID);
                var properties = clientManager.GetProperties(string.Join(",", propIds));
                var dict = ClientManager.FreePlayBucketViews.FirstOrDefault(x => x.Key == Convert.ToInt64(BucketViewComboBox.SelectedValue));

                if (properties != null && properties.Count > 0 && dict.Value)
                {
                    List<ATI.Loyalty.Lite.Entity.PropertyInfo> localProperties = properties.Where(p => p.PBTPromoMethod.Equals(LOCAL_PROPERTY)).ToList();
                    foreach (var property in localProperties.ToList())
                        properties.Remove(property);

                    var localProperty = properties.FirstOrDefault(p => p.PBTPromoMethod.Equals(UniverseLocalControlled, StringComparison.InvariantCulture) && p.PropertyId == ClientManager.PropertyID);
                    if (localProperty != null)
                        _defaultPropertyLocalControlled = true;
                    else
                        _defaultPropertyLocalControlled = false;
                }

                properties = properties.OrderBy(m => m.PropertyName).ToList();
                properties.Insert(0, new ATI.Loyalty.Lite.Entity.PropertyInfo { PropertyId = 0, PropertyName = "--Select Property--" });

                PropertyComboBox.ItemsSource = properties;
                PropertyComboBox.DisplayMemberPath = PARAM_PROPERTY_NAME;
                PropertyComboBox.SelectedValuePath = PARAM_PROPERTY_ID;

                PropertyComboBox.SelectedValue = properties.Any(x => x.PropertyId.Equals(ClientManager.PropertyID)) ? ClientManager.PropertyID : properties[0].PropertyId;
            }
        }

        /// <summary>
        /// Displays the promo controls.
        /// </summary>
        /// <param name="visibility">The visibility.</param>
        private void DisplayPromoControls(Visibility visibility)
        {
            IsUniversalCheckBox.Visibility = visibility;
            IsUniversalCheckBox.IsEnabled = (visibility == Visibility.Visible) ? true : false;
            IsDefaultExpirationCheckBox.Visibility = visibility;
            ExpirationDateLabel.Visibility = visibility;
            ExpirationDatePicker.Visibility = visibility;
            if (ExpirationDatePicker.IsVisible)
            {
                ExpirationDatePicker.DisplayDateStart = DateTime.Now.Date;
            }
        }

        /// <summary>
        /// Handles the Checked event of the IsDefaultExpirationCheckBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void IsDefaultExpirationCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (promoExpirationRule.Active)
            {
                ExpirationDatePicker.SelectedDate = promoExpirationRule.ExpirationDate.Equals(DateTime.MinValue) ? DateTime.Now.AddDays(1) : promoExpirationRule.ExpirationDate;
                ExpirationDatePicker.DisplayDate = ExpirationDatePicker.SelectedDate ?? ExpirationDatePicker.DisplayDate;
            }
            else
            {
                ExpirationDatePicker.SelectedDate = null;
            }
            ExpirationDatePicker.IsEnabled = false;
        }

        /// <summary>
        /// Handles the Unchecked event of the IsDefaultExpirationCheckBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void IsDefaultExpirationCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            ExpirationDatePicker.IsEnabled = true;
            ExpirationDatePicker.SelectedDate = promoExpirationRule.ExpirationDate.Equals(DateTime.MinValue) ? DateTime.Now.AddDays(1) : promoExpirationRule.ExpirationDate;
        }

        /// <summary>
        /// Handles the SelectionChanged event of the PropertyComboBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void PropertyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            long propertyId = Convert.ToInt64(PropertyComboBox.SelectedValue);
            long bucketViewId = Convert.ToInt64(BucketViewComboBox.SelectedValue);

            #region // if Promo
            if (bucketViewId > 0 && propertyId > 0)
            {
                var bucketViewInfo = DefaultAndConsolidatedBucketViewCollection.Where(x => x.Id == bucketViewId).FirstOrDefault();

                if (bucketViewInfo != null
                    && bucketViewInfo.IsActive
                    && bucketViewInfo.Name.Equals(Constants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))
                {
                    ConfigurePromoBucketAdjustment(propertyId);
                }
            }

            #endregion

        }

        private void BucketViewComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int bucketViewId;
            BucketComboBox.Visibility = Visibility.Hidden;
            YesButton.Visibility = Visibility.Visible;
            lblBucket.Visibility = Visibility.Hidden;
            BucketAdjustmentTextBox.Text = string.Empty;
            PropertyComboBox.SelectedValue = ClientManager.PropertyID;

            DisplayPromoControls(Visibility.Hidden);

            var selectedValue = BucketViewComboBox.SelectedValue;
            BindProperties();
            if (selectedValue != null
                && !selectedValue.Equals("0")
                && int.TryParse(selectedValue.ToString(), out bucketViewId))
            {
                BindBucket(bucketViewId);
            }
        }

        /// <summary>
        /// Handles the Checked event of the IsUniversalCheckBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void IsUniversalCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            PropertyComboBox.IsEnabled = false;
            PropertyComboBox.SelectedValue = ClientManager.PropertyID;
        }

        /// <summary>
        /// Handles the UnChecked event of the IsUniversalCheckBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void IsUniversalCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            PropertyComboBox.IsEnabled = true;
        }

        private void BindBucketViews()
        {
            try
            {
                if (DefaultAndConsolidatedBucketViewCollection != null)
                {
                    var extendedBucketViewList = DefaultAndConsolidatedBucketViewCollection;
                    extendedBucketViewList = extendedBucketViewList.Where(x =>
                        x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();

                    // bucketViewInfo = extendedBucketViewList;
                    extendedBucketViewList = extendedBucketViewList.OrderBy(m => m.DisplayName).ToList();
                    extendedBucketViewList.Insert(0, new EbBucketView.BucketViewInfo { DisplayName = "--Select Bucket/Consolidated Bucket--", Id = 0 });
                    BucketViewComboBox.ItemsSource = extendedBucketViewList;
                    BucketViewComboBox.DisplayMemberPath = "DisplayName";
                    BucketViewComboBox.SelectedValuePath = "Id";
                    BucketViewComboBox.SelectedValue = "0";
                }
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in { nameof(uctlAdjustBucketValue)} - {MethodBase.GetCurrentMethod().Name}");
            }
        }

        private void BindBucket(int bucketViewId)
        {

            List<EbBucketStore.BucketInfo> buckets = new List<EbBucketStore.BucketInfo>();
            var bucketViewInfo = DefaultAndConsolidatedBucketViewCollection.Where(x => x.Id == bucketViewId).FirstOrDefault();

            #region // For Promo

            if (bucketViewInfo != null
                && bucketViewInfo.IsActive
                && bucketViewInfo.Name.Equals(Constants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture))
            {
                isUniversalPromo.Text = "true";
                IsUniversalCheckBox.IsChecked = _defaultPropertyLocalControlled ? false : true;
                ConfigurePromoBucketAdjustment();
            }

            #endregion

            else if (bucketViewInfo != null
                 && bucketViewInfo.IsActive
                 && bucketViewInfo.IsConsolidatedBucketView)
            {
                lblBucket.Visibility = Visibility.Visible;
                BucketComboBox.Visibility = Visibility.Visible;

                bucketViewInfo.BucketInfo.ToList().ForEach(b =>
                {
                    var bucketInfo = BucketInfoCollection.FirstOrDefault(bkt => bkt.ID.Equals(b.Id));
                    if (bucketInfo != null && (new ClientManager().IsBucketValid(bucketInfo)))
                    {
                        #region Get Default BucketView Display Name
                        var extendedBucketViewList = ClientManager.AllBucketViews.Where(y => y.IsDefaultBucketView).ToList();
                        var defaultbucketView = extendedBucketViewList.Where(z => z.BucketInfo.Where(a => a.Id == b.Id).FirstOrDefault() != null).FirstOrDefault();
                        if (defaultbucketView != null)
                        {
                            bucketInfo.Name = defaultbucketView.DisplayName;
                        }
                        #endregion
                        buckets.Add(bucketInfo);
                    }
                });

                if (buckets.Any())
                {
                    buckets = buckets.OrderBy(b => b.Name).ToList();
                    buckets.Insert(0, new EbBucketStore.BucketInfo { ID = 0, Name = "--Select Bucket--" });

                    BucketComboBox.ItemsSource = buckets;
                    BucketComboBox.DisplayMemberPath = "Name";
                    BucketComboBox.SelectedValuePath = "ID";
                    BucketComboBox.SelectedIndex = 0;
                }


            }
        }

        private void ConfigurePromoBucketAdjustment(long propertyID = 0)
        {
            function_PropertySelect = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_ADJUST_PROPERTY_SELECT);
            propertyID = function_PropertySelect != null ? Convert.ToInt64(PropertyComboBox.SelectedValue) : ClientManager.PropertyID;
            PropertyComboBox.IsEnabled = (function_PropertySelect != null) ? true : false;

            DisplayPromoControls(Visibility.Visible);
            promoExpirationRule = clientManager.GetDefaultPromoExpirationDate(DateTime.Now, propertyID);
            _gamingTime = promoExpirationRule.ExpirationDate.TimeOfDay;

            if (promoExpirationRule.Active)
            {
                IsDefaultExpirationCheckBox.Content = "Default Expiration";
                ExpirationDatePicker.SelectedDate = promoExpirationRule.ExpirationDate.Equals(DateTime.MinValue) ? DateTime.Now.AddDays(1) : promoExpirationRule.ExpirationDate;
            }
            else
            {
                IsDefaultExpirationCheckBox.Content = "No Expiration";
            }

            IsDefaultExpirationCheckBox.IsChecked = true;

            function_PromoAdjLocal = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.Equals(SC_PROMOADJLOCAL, StringComparison.InvariantCultureIgnoreCase));
            if (function_PromoAdjLocal == null || _defaultPropertyLocalControlled)
            {
                IsUniversalCheckBox.IsEnabled = false;
            }
            function_EditAdjExpiration = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.Equals(SC_EDITADJEXPIRATION, StringComparison.InvariantCultureIgnoreCase));
            if (function_EditAdjExpiration == null)
            {
                ExpirationDatePicker.IsEnabled = false;
                IsDefaultExpirationCheckBox.Visibility = Visibility.Hidden;
            }
            if (IsUniversalCheckBox.IsChecked == true)
            {
                PropertyComboBox.IsEnabled = false;
            }
            if (_defaultPropertyLocalControlled && function_PromoAdjLocal == null)
            {
                YesButton.Visibility = Visibility.Hidden;
            }
            else
            {
                YesButton.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Adjusts the bucket value.
        /// </summary>
        private void AdjustBucketValue()
        {
            int bucketViewId = 0, bucketId = 0;
            int.TryParse(BucketViewComboBox.SelectedValue.ToString(), out bucketViewId);
            if (BucketComboBox.SelectedValue != null)
            {
                int.TryParse(BucketComboBox.SelectedValue.ToString(), out bucketId);
            }

            if (bucketId.Equals(0)
                && DefaultAndConsolidatedBucketViewCollection != null)
            {
                var bucketViewInfoSelected = DefaultAndConsolidatedBucketViewCollection.SingleOrDefault(x => x.Id == bucketViewId);
                if (bucketViewInfoSelected != null)
                {
                    if (bucketViewInfoSelected.BucketInfo != null)
                    {
                        bucketId = Convert.ToInt16(bucketViewInfoSelected.BucketInfo.FirstOrDefault().Id);
                    }
                }
            }

            long playerID = ClientManager.AccountDetails.PlayerId;
            long AdGroupId = Convert.ToInt64(ClientManager.adGroupIDs);
            long propertyID = 1;
            decimal adjustmentValue = (!string.IsNullOrEmpty(BucketAdjustmentTextBox.Text)) ? Convert.ToDecimal(BucketAdjustmentTextBox.Text) : 0;

            try
            {
                string strUserName = ClientManager.LogedInUser;
                string propcode = "";

                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_ADJUST_PROPERTY_SELECT);
                if (function != null)
                {
                    long.TryParse(PropertyComboBox.SelectedValue.ToString(), out propertyID);
                }
                else if (ClientManager.PropertyID != 0)
                {
                    propertyID = ClientManager.PropertyID;
                }

                if (propertyID != 0)
                {
                    DataSet ds = clientManager.GetPropertyByPropID(propertyID);
                    propcode = ds.Tables[0].Rows[0][5].ToString();
                }

                if (!bucketViewId.Equals(0) && !bucketId.Equals(0))
                {
                    string transactionMessage = string.Empty;
                    if (isUniversalPromo.Text == "true")
                    {
                        ClientManager.logEvent(LogLevel.INFO, IsUniversalCheckBox.IsChecked == true ? "Universal checkbox is checked" : "Universal checkbox is not checked");
                        PromoAdjustmentRequestMessage requestMessage = new PromoAdjustmentRequestMessage
                        {
                            PlayerID = playerID,
                            BucketID = bucketId,
                            BucketViewID = bucketViewId,
                            AdjustmentAmount = adjustmentValue,
                            UserId = (int)ClientManager.LoggedInUserId,
                            TransactionTypeId = TransactionTypesEnum.Adjustment,
                            AdGroupId = AdGroupId,
                            PropertyID = propertyID,
                            InterfaceId = InterfacesEnum.LoyaltyLite,
                            IsDefaultExpiration = IsDefaultExpirationCheckBox.IsChecked.HasValue,
                            Comments = ClientManager.ValidateComments,
                            PropertyGroupList = IsUniversalCheckBox.IsChecked == true ? null : propertyID.ToString(),
                            OverrideTypeId = (Int64)ClientManager.OverRideType.AdjustBucketBalance,
                            PasswordUsed = ClientManager.ValidatePasswordEntered,
                            ReasonID = ClientManager.ConfirmReasonCodeId,
                            //UserIp = ClientManager.
                            IsVoid = false,
                            TransactionInitiatorId = TransactionInitiatorsEnum.Adjustment,
                            ExpirationDTO = GetExpirationDate(adjustmentValue),
                            DefaultPropertyId = ClientManager.PropertyID,
                        };
                        PromoAdjustment promoAdjustment = new PromoAdjustment(clientManager.PostPromoAdjustment);
                        transactionMessage = promoAdjustment.Invoke(requestMessage);
                    }
                    else
                    {
                        AdjustmentRequestMessage requestMessage = new AdjustmentRequestMessage()
                        {
                            PlayerId = playerID,
                            BucketId = bucketId,
                            BucketViewId = bucketViewId,
                            Amount = adjustmentValue,
                            UserId = (int)ClientManager.LoggedInUserId,
                            TransactionTypeId = TransactionTypesEnum.Adjustment,
                            AdGroupId = AdGroupId,
                            PropertyId = propertyID,
                            InterfaceId = InterfacesEnum.LoyaltyLite,
                            ExpirationDTO = DateTimeOffset.MaxValue,
                            IsVoid = false,
                            Comments = ClientManager.ValidateComments,
                            PasswordUsed = ClientManager.ValidatePasswordEntered,
                            ReasonID = ClientManager.ConfirmReasonCodeId,
                            //UserIp = Request.UserHostAddress,
                            OverrideTypeId = (Int64)ClientManager.OverRideType.AdjustBucketBalance,
                            PropertyGroupList = propertyID.ToString(),
                            DefaultPropertyId = ClientManager.PropertyID,
                            TransactionInitiatorId = TransactionInitiatorsEnum.Adjustment
                        };

                        BucketAdjustment bucketAdjustment = new BucketAdjustment(clientManager.PostAdjustment);
                        transactionMessage = bucketAdjustment.Invoke(requestMessage);
                    }

                    if (!string.IsNullOrEmpty(transactionMessage))
                    {
                        ClientManager.Message = transactionMessage;
                        ClientManager.Title = Constants.AdjustBucketValue;
                        UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    }
                    else
                    {
                        if (ClientManager.objPlayerSearch.HasDAPPlan && !ClientManager.HasDapOverridePermissionGranted)
                            clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, (ClientManager.objPlayerSearch.HasDAPPlan) ? "Inactive" : "Active", true, "LoyaltyLite_AdjustBucketValue");

                        ClientManager.Message = PROCESSED_SUCCESSFULLY;
                        ClientManager.Title = Constants.AdjustBucketValue;
                        UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                        home.DashBoardLoading(ClientManager.objPlayerSearch);
                    }

                }
            }
            catch (Exception ex)
            {
                App.getMessage("SaveFail");
                if (ClientManager.objPlayerSearch.HasDAPPlan)
                    clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", true, "LoyaltyLite_AdjustBucketValue");
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                ClientManager.logEvent(LogLevel.WARN, $"Bucket balance not adjusted for {playerID}  - {ex.Message}");
            }
        }

        public static FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            if (count < 1)
                return null;

            FrameworkElement fe;

            for (int i = 0; i < count; i++)
            {
                fe = VisualTreeHelper.GetChild(parent, i) as FrameworkElement;
                if (fe != null)
                {
                    if (fe.Name == name)
                        return fe;

                    fe = GetDescendantFromName(fe, name);
                    if (fe != null)
                        return fe;
                }
            }

            return null;
        }
        private bool ValidateAdjustment()
        {
            bool isValid = true;
            int.TryParse(BucketViewComboBox.SelectedValue.ToString(), out int bucketViewId);
            int bucketId = Convert.ToInt32(BucketComboBox.SelectedValue);
            long propertyId = Convert.ToInt64(PropertyComboBox.SelectedValue);

            PlayerRestriction adjustBucketRestriction = clientManager.GetPlayerRestriction(ClientManager.PropertyID, ClientManager.objPlayerSearch.UniversalPlayerId, Restrictions.AdjustBucketBalance, ClientManager.HasDapOverridePermissionGranted);

            if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId)
                || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId)
                || ClientManager.objPlayerSearch.IsPlayerMerged
                || adjustBucketRestriction.IsRestricted
                || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
            {
                App.getMessage("DAPPlDeny");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else if (bucketViewId.Equals(0))
            {
                isValid = false;
                ClientManager.Message = INVALID_BUCKET_VIEW_MESSAGE;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else if (bucketViewId > 0 && DefaultAndConsolidatedBucketViewCollection.Any(b => b.Id.Equals(bucketViewId) && b.IsConsolidatedBucketView) && bucketId.Equals(0))
            {
                var bucketViewInfo = DefaultAndConsolidatedBucketViewCollection.SingleOrDefault(bv => bv.Id.Equals(bucketViewId));
                if (bucketViewInfo != null
                    && bucketViewInfo.IsConsolidatedBucketView
                    && BucketComboBox.SelectedValue.Equals(0))
                {
                    isValid = false;
                    ClientManager.Message = INVALID_BUCKET_MESSAGE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
            }

            else if (!string.IsNullOrEmpty(ExpirationDatePicker.Text))
            {
                var isValidDate = DateTime.TryParse(ExpirationDatePicker.Text, out DateTime dateTime);
                if (!isValidDate || dateTime < DateTime.Now.Date)
                {
                    isValid = false;
                    ClientManager.Message = ERROR_INVALID_EXPIRATION_DATE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
            }

            else if (!decimal.TryParse(BucketAdjustmentTextBox.Text, out decimal tmp))
            {
                isValid = false;
                ClientManager.Message = INVALID_NUMBER_MESSAGE;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }

            else if (tmp.Equals(0))
            {
                isValid = false;
                ClientManager.Message = ENTER_VALUE_MESSAGE;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }

            else if (propertyId.Equals(0))
            {
                isValid = false;
                ClientManager.Message = INVALID_PROPERTY_MESSAGE;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }

            if (ClientManager.FreePlayBucketViews != null)
            {
                var dict = ClientManager.FreePlayBucketViews.Where(x => x.Key == Convert.ToInt64(BucketViewComboBox.SelectedValue)).FirstOrDefault();
                if (dict.Value)
                {
                    if (Convert.ToInt64(PropertyComboBox.SelectedValue) != Convert.ToInt64(ClientManager.PropertyID)
                        && IsUniversalCheckBox.IsChecked.Equals(true))
                    {
                        isValid = false;
                        ClientManager.Message = PROMO_LOCAL_CONTROLLED;
                        UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    }
                }
            }

            return isValid;
        }

        private DateTimeOffset? GetExpirationDate(decimal adjustmentValue)
        {
            TimeZoneWrapper timeZoneWrapper = new TimeZoneWrapper();
            DateTimeOffset? expirationDate = null;
            long propertyId;
            long.TryParse(PropertyComboBox.SelectedValue.ToString(), out propertyId);

            if (ExpirationDatePicker.IsVisible && adjustmentValue > 0)
            {
                if (!IsDefaultExpirationCheckBox.Content.Equals("No Expiration") && IsDefaultExpirationCheckBox.IsChecked.HasValue && IsDefaultExpirationCheckBox.IsChecked.Value)
                {
                    ExpirationRule expirationRule;
                    expirationRule = (new ClientManager()).GetDefaultPromoExpirationDate(DateTime.Now, propertyId);
                    string timeZone = clientManager.GetPropTimeZoneInfo(propertyId);
                    expirationDate = timeZoneWrapper.GetPropertyTimeZoneDate(timeZone, expirationRule.ExpirationDate);
                }
                else if (IsDefaultExpirationCheckBox.Content.Equals("No Expiration") && IsDefaultExpirationCheckBox.IsChecked.HasValue && IsDefaultExpirationCheckBox.IsChecked.Value)
                {
                    expirationDate = null;
                }
                else
                {
                    DateTime gamingEndTime;
                    DateTime.TryParse(_gamingTime.ToString(), out gamingEndTime);
                    var expirationDateTime = Convert.ToDateTime(ExpirationDatePicker.Text).Add(gamingEndTime.TimeOfDay);
                    string timeZone = clientManager.GetPropTimeZoneInfo(propertyId);
                    expirationDate = timeZoneWrapper.GetPropertyTimeZoneDate(timeZone, expirationDateTime);
                }
            }

            return expirationDate;
        }

        private void BucketAdjustmentTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            string pattern = $"{@"^([-]?[\d]*[.]?[\d]{0," }{App.DecimalScalingLength}{@"})$"}";
            var matches = Regex.Matches((sender as TextBox).Text.Insert((sender as TextBox).SelectionStart, e.Text), pattern);
            e.Handled = !(matches != null && matches.Count == 1 && matches[0].Length > 0);
        }
    }
}
