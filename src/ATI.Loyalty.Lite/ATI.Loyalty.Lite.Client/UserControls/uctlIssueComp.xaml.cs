using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static ATI.Loyalty.Lite.Client.Resources.Resource;
using PropertyInfo = ATI.Loyalty.Lite.Entity.PropertyInfo;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlIssueComp.xaml
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class uctlIssueComp : UserControl
    {
        #region private constants
        /// <summary>
        /// The maximum comp qty
        /// </summary>
        public const string MAX_COMP_QTY = "MAXCOMPQTY";
        /// <summary>
        /// The comp type required
        /// </summary>
        private const string COMP_TYPE_REQUIRED = "Comp Type required.";
        /// <summary>
        /// The comp item required
        /// </summary>
        private const string COMP_ITEM_REQUIRED = "Comp Item required.";
        /// <summary>
        /// The comp count required
        /// </summary>
        private const string COMP_COUNT_REQUIRED = "Comp Count required.";
        /// <summary>
        /// The issued date required
        /// </summary>
        private const string ISSUED_DATE_REQUIRED = "Issued Date required.";
        /// <summary>
        /// The redeem
        /// </summary>
        private const string REDEEM = "REDEEM";
        /// <summary>
        /// The issue
        /// </summary>
        private const string ISSUE = "ISSUE";
        /// <summary>
        /// The sc fnissueearncompneg
        /// </summary>
        private const string SC_FNISSUEEARNCOMPNEG = "SC_FNISSUEEARNCOMPNEG";

        /// <summary>
        /// The sc fnissuecompearning
        /// </summary>
        private const string SC_FNISSUECOMPEARNING = "SC_FNISSUECOMPEARNING";
        /// <summary>
        /// The sc fnissuediscompneg
        /// </summary>
        private const string SC_FNISSUEDISCOMPNEG = "SC_FNISSUEDISCOMPNEG";
        /// <summary>
        /// The dredeem
        /// </summary>
        private const string DREDEEM = "DREDEEM";
        /// <summary>
        /// The dissue
        /// </summary>
        private const string DISSUE = "DISSUE";
        /// <summary>
        /// The sc fnissuediscretionarycomp
        /// </summary>
        private const string SC_FNISSUEDISCRETIONARYCOMP = "SC_FNISSUEDISCRETIONARYCOMP";

        /// <summary>
        /// The wish to proceed
        /// </summary>
        private const string WISH_TO_PROCEED = " Do you want to proceed?";

        /// <summary>
        /// The not allowed for negative balance
        /// </summary>
        private const string NOT_ALLOWED_NEGATIVE_BALANCE = "User doesn't have the permission to issue comps with negative balances.";
        /// <summary>
        /// The comp issuance failed
        /// </summary>
        private const string COMP_ISSUANCE_FAILED = "COMP ISSUANCE FAILED.";
        private const string COMP_COUNT_INTEGER = "Comp Count should be Integer";
        private const string AUTHOPERATION_ISSUECOMP = "LoyaltyLite_IssueComp";
        private const string ZERO = "0";
        private const string MSG_SELECT_COMPITEM = "Please select comp item";
        private const string MSG_SELECT_BUCKET = "Please select bucket";
        private const string MSG_BUCKET_COMPITEM = "Invalid bucket and comp item selected";
        private const string AllowedCompCount = "Comp count cannot be greater than {0}.";
        private const string AllowedDcompCount = "Discretionary Comp count cannot be greater than {0}.";
        private const string MSG_BUCKET_LIMIT_NEGATIVE = "Bucket negative limit has reached.";
        private const string IssueDcompNegativeMessage = "User doesn't have the permission to Issue Discretionary Comps which takes Balance to negative.";
        private const string IssueCompSuccess = "Comp Number, {0} of {1} was issued successfully.";
        private const string IssueDcompSuccess = "Discretionary Comp Number, {0} of {1} was issued successfully.";
        private const string MSG_ERROR = "Unable to issue comp";
        private const string DEFAULT_FLAG = "DefaultFlag = 1";
        private const long No_Print = 1000020;

        #endregion
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager clientManager = new ClientManager();
        /// <summary>
        /// The player identifier
        /// </summary>
        long PlayerId;
        /// <summary>
        /// The automatic settle
        /// </summary>
        bool autoSettle = false;
        /// <summary>
        /// The total comp
        /// </summary>
        decimal totalComp = 0;

        /// <summary>
        /// The remaining comp
        /// </summary>
        decimal remainingComp = 0;
        /// <summary>
        /// The available comp
        /// </summary>
        decimal availableComp = 0;

        /// <summary>
        /// The outlet identifier
        /// </summary>
        long outletId = 0;
        ///// <summary>
        ///// The comp item identifier
        ///// </summary>
        //long compItemId = 0;
        ///// <summary>
        ///// The comp count
        ///// </summary>
        //int compCount = 0;
        /// <summary>
        /// The comp item desc
        /// </summary>
        string compItemDesc = string.Empty;
        /// <summary>
        /// The status
        /// </summary>
        string status = string.Empty;
        ///// <summary>
        ///// The comp detail identifier
        ///// </summary>
        //long compDetailId = 0;
        /// <summary>
        /// Actual Comp Value
        /// </summary>
        decimal actualCompValue = 0;

        /// <summary>
        /// The user
        /// </summary>
        string user = string.Empty;

        /// <summary>
        /// The issue comp allowed
        /// </summary>
        bool issueCompAllowed = false;
        /// <summary>
        /// The issue disc comp allowed
        /// </summary>
        bool issueDiscCompAllowed = false;
        /// <summary>
        /// The allow issue comp neg
        /// </summary>
        bool allowIssueCompNeg = false;
        /// <summary>
        /// The allow issue disc comp neg
        /// </summary>
        bool allowIssueDiscCompNeg = false;
        /// <summary>
        /// The comp modify pre
        /// </summary>
        bool compModifyPre = false;
        /// <summary>
        /// The comp modify post
        /// </summary>
        bool compModifyPost = false;
        /// <summary>
        /// The disc comp modify pre
        /// </summary>
        bool discCompModifyPre = false;
        /// <summary>
        /// The disc comp modify post
        /// </summary>
        bool discCompModifyPost = false;
        /// <summary>
        /// The issue cashless comp
        /// </summary>
        bool issueCashlessComp = false;
        /// <summary>
        /// The sc compdatemodifypre
        /// </summary>
        private const string SC_COMPDATEMODIFYPRE = "SC_COMPDATEMODIFYPRE";
        /// <summary>
        /// The sc compdatemodifypost
        /// </summary>
        private const string SC_COMPDATEMODIFYPOST = "SC_COMPDATEMODIFYPOST";
        /// <summary>
        /// The sc disccompdatemodifypre
        /// </summary>
        private const string SC_DISCCOMPDATEMODIFYPRE = "SC_DISCCOMPDATEMODIFYPRE";
        /// <summary>
        /// The sc disccompdatemodifypost
        /// </summary>
        private const string SC_DISCCOMPDATEMODIFYPOST = "SC_DISCCOMPDATEMODIFYPOST";
        /// <summary>
        /// The sc issuecashlesscomp
        /// </summary>
        private const string SC_ISSUECASHLESSCOMP = "SC_ISSUECASHLESSCOMP";

        private bool IsBindBucket = true;
        private bool IsBindCompItem = true;
        private bool IsLoad = false;
        private bool IsCompCountChanged = false;
        private decimal manualTotalCompValue = 0;

        public ObservableCollection<CompItem> CompItems { get; set; }
        public ObservableCollection<BucketViewInfo> BucketViews { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlIssueComp" /> class.
        /// </summary>
        public uctlIssueComp()
        {
            InitializeComponent();

            App.CompIssueInfo = null;
            App.PerTransactionLimitExhausted = false;
            App.PerUserLimitExhausted = false;
            App.PerGuestLimitExhausted = false;
            App.NegativeLimitExhausted = false;

            App.IsComp = false;
            App.CompAvailable = 0;
            App.CompValue = 0;
            App.CompItemId = 0;
            App.CompTypeId = 0;
            App.OutletId = 0;
            App.IsChargelessComp = false;
            App.SecondaryUserADGroup = 0;
            App.IsSecondaryAuthorizationRequired = false;
            App.SecondaryAuthorizer = string.Empty;
            App.Message = string.Empty;
            App.Comment = string.Empty;
        }

        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            IssueCompPanel.Visibility = Visibility.Visible;
            ProceedPanel.Visibility = Visibility.Collapsed;
            CommentPanel.Visibility = Visibility.Collapsed;
            SuccessPanel.Visibility = Visibility.Collapsed;
            user = App.UserName;

            ADGroupFunctions functionCompNeg = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_FNISSUEEARNCOMPNEG);
            allowIssueCompNeg = functionCompNeg != null;

            ADGroupFunctions functionDiscCompNeg = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_FNISSUEDISCOMPNEG);
            allowIssueDiscCompNeg = functionDiscCompNeg != null;

            ADGroupFunctions functionComp = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_FNISSUECOMPEARNING);
            issueCompAllowed = functionComp != null;

            ADGroupFunctions functionDiscComp = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_FNISSUEDISCRETIONARYCOMP);
            issueDiscCompAllowed = functionDiscComp != null;

            ADGroupFunctions functionCompModifyPre = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_COMPDATEMODIFYPRE);
            compModifyPre = functionCompModifyPre != null;

            ADGroupFunctions functionCompModifyPost = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_COMPDATEMODIFYPOST);
            compModifyPost = functionCompModifyPost != null;

            ADGroupFunctions functionDiscCompModifyPre = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_DISCCOMPDATEMODIFYPRE);
            discCompModifyPre = functionDiscCompModifyPre != null;

            ADGroupFunctions functionDiscCompModifyPost = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_DISCCOMPDATEMODIFYPOST);
            discCompModifyPost = functionDiscCompModifyPost != null;

            ADGroupFunctions functionIssueChargelessComp = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_ISSUECASHLESSCOMP);
            issueCashlessComp = functionIssueChargelessComp != null;

            if (!issueCompAllowed && !issueDiscCompAllowed)
            {
                btnIssueComp.IsEnabled = false;
            }

            LoadData();
            this.issueComp.AuthorizationConfirmed += new uctlAuthorizationBox.authorizationconfirmed(AuthorizeIssueComp);
        }

        /// <summary>
        /// Handles the Unloaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlIssueComp.xaml unloaded.");
                App.IsComp = false;
                App.CompAvailable = 0;
                App.CompValue = 0;
                App.CompItemId = 0;
                App.CompTypeId = 0;
                App.OutletId = 0;
                App.IsChargelessComp = false;
                App.SecondaryUserADGroup = 0;
                App.IsSecondaryAuthorizationRequired = false;
                App.SecondaryAuthorizer = string.Empty;
                App.Message = string.Empty;
                App.Comment = string.Empty;
                App.CompIssueInfo = null;
                App.PerTransactionLimitExhausted = false;
                App.PerUserLimitExhausted = false;
                App.PerGuestLimitExhausted = false;
                App.NegativeLimitExhausted = false;

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIssueComp UserControl_Unloaded -->" + ex.Message);
            }
        }
        /// <summary>
        /// Gets as formatted currency.
        /// </summary>
        /// <param name="Value">The value.</param>
        /// <returns></returns>
        private string GetAsFormattedCurrency(decimal Value)
        {
            return Math.Round(Value, 2).ToString("C2");
        }
        /// <summary>
        /// Handles the Click event of the btnIssueComp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void btnIssueComp_Click(object sender, RoutedEventArgs e)
        {
            if (RDCompEarning.IsChecked.GetValueOrDefault() && UIHelper.ValidatePlayerRestriction(Restrictions.IssueComp, this.Parent)) return;
            if (RDDiscretionaryComp.IsChecked.GetValueOrDefault() && UIHelper.ValidatePlayerRestriction(Restrictions.IssueDiscretionaryComp, this.Parent)) return;
            if (!IsTextAllowed(txtCompCount.Text))
            {
                MessageBox.Show(COMP_COUNT_INTEGER);
                return;
            }

            if ((bool)RDCompEarning.IsChecked)
            {
                App.IsComp = true;
                status = autoSettle ? REDEEM : ISSUE;
            }
            else if ((bool)RDDiscretionaryComp.IsChecked)
            {
                App.IsComp = false;
                status = autoSettle ? DREDEEM : DISSUE;
            }

            if (IsValidCompItem())
            {
                App.Message = string.Empty;
                App.IsSecondaryAuthorizationRequired = false;
                ClientManager.OverrideType = ClientManager.OverRideType.IssueComp;
                IssueCompPanel.Visibility = Visibility.Collapsed;
                DialogPanel.Visibility = Visibility.Collapsed;
                this.issueComp.Visibility = System.Windows.Visibility.Visible;
            }

        }

        /// <summary>
        /// Authorizes the issue comp.
        /// </summary>
        private void AuthorizeIssueComp()
        {
            this.issueComp.Visibility = System.Windows.Visibility.Hidden;
            string message = string.Empty;
            if (availableComp - totalComp < 0)
            {
                message = $"The account will be taken {remainingComp.ToString("C")} into the negative.{WISH_TO_PROCEED}";
            }

            if (remainingComp < 0 && !App.IsAuthorizationRequired)
            {
                DialogPanel.Visibility = Visibility.Visible;
                ProceedPanel.Visibility = Visibility.Visible;
                ProceedTextBlock.Text = message;
            }
            else
            {
                //DoIssueComp();
                IssueCompToPlayer();
            }
        }

        /// <summary>
        /// Completeds this instance.
        /// </summary>
        private void Completed()
        {
            try
            {
                ClientManager.Insertcompleted();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIssueComp Completed -->" + ex.Message);
            }

        }

        /// <summary>
        /// Handles the Click event of the btnProceed control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void btnProceed_Click(object sender, RoutedEventArgs e)
        {
            ProceedPanel.Visibility = Visibility.Collapsed;
            CommentPanel.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Handles the Click event of the btnIssueComp2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void btnIssueComp2_Click(object sender, RoutedEventArgs e)
        {
            if (txtCompComment.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Please enter a comment");
            }
            if (((bool)RDCompEarning.IsChecked && !allowIssueCompNeg) || ((bool)RDDiscretionaryComp.IsChecked && !allowIssueDiscCompNeg))
            {
                CommentPanel.Visibility = Visibility.Collapsed;
                SuccessPanel.Visibility = Visibility.Visible;
                SetBackground(true);
                SuccessTextBlock.Text = NOT_ALLOWED_NEGATIVE_BALANCE;
            }
            else
            {
                CommentPanel.Visibility = Visibility.Collapsed;
                //DoIssueComp();
                IssueCompToPlayer();
                SuccessPanel.Visibility = Visibility.Visible;
                SetBackground(true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIssueComp CloseButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnProceedCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void btnProceedCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ProceedPanel.Visibility = Visibility.Collapsed;
                IssueCompPanel.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIssueComp CloseButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void btnCancel2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CommentPanel.Visibility = Visibility.Collapsed;
                IssueCompPanel.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIssueComp CloseButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                SetBackground(false);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIssueComp CloseButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the CloseButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIssueComp CloseButton_Click -->" + ex.Message);
            }
        }

        private void BindCompTypes()
        {
            var outletTypes = clientManager.GetOutletTypes();
            cmbCompType.DisplayMemberPath = "TypeName";
            cmbCompType.ItemsSource = outletTypes.Where(x => x.Active == true);
            cmbCompType.SelectedIndex = 0;
        }

        /// <summary>
        /// Loads the data.
        /// </summary>
        private void LoadData(bool isDropdownChanged = false)
        {
            PlayerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId);
            ResetControls(true);
            SetData(isDropdownChanged);
            BindProperty();
            BindCompTypes();
            BindOutlets();
            IsLoad = true;

            IssuedDateEditor.Text = DateTime.Now.ToString();
            if (ClientManager.SelectedCompItemSearch != null)
            {
                AutocompleteDropdowns(ClientManager.SelectedCompItemSearch);
            }
        }

        /// <summary>
        /// Handles the SelectionChanged event of the cmbCompType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs" /> instance containing the event data.</param>
        private void cmbCompType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbCompType.ItemsSource != null && cmbCompType.SelectedValue != null)
            {
                if (((ATI.Loyalty.Lite.Entity.TypeInfo)cmbCompType.SelectedValue).TypeID.Equals(0)) return;
                IsLoad = true;
                ResetControls(true);
                BindOutlets();
            }
        }
        private void cmbProperty_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ResetControls(true);
            BindOutlets();
        }
        private void cmbOutlet_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedOutlet = (Outlet)cmbOutlet.SelectedValue;
            if (selectedOutlet == null) return;
            BindCompItem(sender == null);
            BindBuckets();
            if (selectedOutlet?.ID > 0) IsLoad = false;
        }
        private void cmbBucket_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var bucketViewId = ((BucketViewInfo)cmbBucket.SelectedValue)?.Id ?? 0;
            var selectedCompItem = ((CompItem)cmbCompItem.SelectedValue);
            if (!IsBindBucket && bucketViewId <= 0) return;
            if (selectedCompItem?.ID > 0 && bucketViewId > 0)
            {
                //CompItem compItem = _compItems.FirstOrDefault(com => com.ID.Equals(selectedCompItem));
                if (!selectedCompItem.BucketViews.Any(bkt => bkt.BucketViewID.Equals(bucketViewId)))
                {
                    BindCompItem();
                }
            }
            else if (bucketViewId == 0)
            {
                BindCompItem();
                BindBuckets();
            }
            else
            {
                BindCompItem();
            }

            CalculateBalance();

            // Enable function authorization controls
            ClientManager.IsBucketFunctionEnabled = IsFunctionalAuthorizationEnabled();

        }

        /// <summary>
        /// Handles the SelectionChanged event of the cmbCompItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs" /> instance containing the event data.</param>
        private void cmbCompItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ResetControls(true);
            txtTotalCompValue.IsEnabled = true;
            var bucketViewId = 0;
            if (sender != null)
            {
                bucketViewId = ((BucketViewInfo)cmbBucket.SelectedValue)?.Id ?? 0;
            }
            var selectedCompItem = (CompItem)cmbCompItem.SelectedValue;
            if (!IsBindCompItem && selectedCompItem?.ID <= 0) return;

            if (cmbCompItem.SelectedIndex != -1 && cmbCompItem.SelectedValue.ToString() != "0")
            {
                if (selectedCompItem != null && selectedCompItem.CustomerValue.Equals(0))
                {
                    txtTotalCompValue.IsEnabled = false;
                }
                BindBuckets();
            }

            if (bucketViewId == 0)
            {
                BindBuckets();
            }
            else if (selectedCompItem?.ID == 0)
            {
                BindBuckets();
                BindCompItem();
            }
            else
            {
                CalculateBalance();
            }
        }

        /// <summary>
        /// Handles the Checked event of the RDCompEarning control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void RDCompEarning_Checked(object sender, RoutedEventArgs e)
        {
            RDDiscretionaryComp.IsChecked = false;
            ResetControls(true, isDropDownChanged: true);
            LoadData(true);
        }

        /// <summary>
        /// Handles the Checked event of the RDDiscretionaryComp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void RDDiscretionaryComp_Checked(object sender, RoutedEventArgs e)
        {
            RDCompEarning.IsChecked = false;
            ResetControls(true, isDropDownChanged: true);
            LoadData(true);
        }

        /// <summary>
        /// Sets the data.
        /// </summary>
        private void SetData(bool isDropdownChanged)
        {
            if (!isDropdownChanged)
            {
                #region // groupPermission.SC_FNISSUECOMPEARNING
                if (issueCompAllowed)
                {
                    RDCompEarning.IsEnabled = true;
                    RDCompEarning.IsChecked = true;
                }
                else
                {
                    RDCompEarning.IsEnabled = false;
                    RDCompEarning.IsChecked = false;
                }

                #endregion
                #region // (groupPermission.SC_FNISSUEDISCRETIONARYCOMP)
                if (issueDiscCompAllowed)
                {
                    RDDiscretionaryComp.IsEnabled = true;
                    RDDiscretionaryComp.IsChecked = !RDCompEarning.IsChecked;
                }
                else
                {
                    RDDiscretionaryComp.IsEnabled = false;
                    RDDiscretionaryComp.IsChecked = false;
                }
                #endregion
            }
        }

        /// <summary>
        /// Handles the OnTextChanged event of the TxtCompCount control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs" /> instance containing the event data.</param>
        private void TxtCompCount_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (IsLoad && (txtCompCount.Text == ZERO || string.IsNullOrEmpty(txtCompCount.Text))) return;
                IsCompCountChanged = true;

                manualTotalCompValue = 0;
                if (cmbCompItem.SelectedValue != null && cmbCompItem.SelectedValue.Equals("0"))
                {
                    ClientManager.Message = MSG_SELECT_COMPITEM;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else if (cmbCompItem.SelectedValue != null && cmbBucket.SelectedValue.Equals("0"))
                {
                    ClientManager.Message = MSG_SELECT_BUCKET;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else
                {
                    CalculateBalance();
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");

            }
        }
        /// <summary>
        /// Determines whether [is text allowed] [the specified text].
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        ///   <c>true</c> if [is text allowed] [the specified text]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsTextAllowed(string text)
        {
            Regex regex = new Regex("[^0-9]");
            return !regex.IsMatch(text);
        }

        /// <summary>
        /// Prints the comp.
        /// </summary>
        /// <param name="transactionId">Comp issuance transactionId</param>
        /// <param name="userName">userName</param>
        /// <param name="autheriser">autheriser</param>
        /// <param name="formId">form Id</param>
        /// <param name="isDcomp">is Dcomp or not</param>
        /// <param name="compCount">comp Count</param>
        /// <param name="outletId">outlet Id</param>
        private void PrintComp(long transactionId, string userName, string autheriser, long formId, bool isDcomp, int compCount, long outletId, string currSymbol, string compAmount)
        {
            System.Diagnostics.Process proc = new System.Diagnostics.Process();
            proc.EnableRaisingEvents = false;
            proc.StartInfo.CreateNoWindow = true;
            proc.StartInfo.UseShellExecute = false;
            Encoding enc = Encoding.GetEncoding("UTF-8");
            byte[] utf8Byte = enc.GetBytes(currSymbol);
            currSymbol = enc.GetString(utf8Byte);
            string prntTemplate = ClientManager.AccountDetails.UniversalId.Trim() + "$" + transactionId + "$" + userName + "$" + autheriser + "$" + formId + "$" + isDcomp + "$" + compCount + "$" + outletId + "$" + currSymbol + "$" + compAmount;

            proc.StartInfo.Arguments = "ATI.Loyalty.Assist:PRN[" + clientManager.GetLoyaltyConnectionString() + "] [" + prntTemplate + "] [C]";
            proc.StartInfo.FileName = ConfigurationManager.AppSettings[GlobalConstants.OasisLoyaltyAssistExecutablePath32BitKey] ?? string.Empty;
            if (!File.Exists(proc.StartInfo.FileName))
            {
                proc.StartInfo.FileName = ConfigurationManager.AppSettings[GlobalConstants.OasisLoyaltyAssistExecutablePath64BitKey] ?? string.Empty;
                if (!File.Exists(proc.StartInfo.FileName))
                {
                    MessageBox.Show("Loyalty Assist not installed.");
                    return;
                }
            }
            proc.Start();
        }

        private void txtTotalCompValue_TextChanged(object sender, TextChangedEventArgs e)
        {
            decimal dCompValue = 0;
            txtCompCount.IsEnabled = true;
            manualTotalCompValue = 0;
            if (IsLoad && (txtTotalCompValue.Text == ZERO || string.IsNullOrEmpty(txtTotalCompValue.Text))) return;

            try
            {
                if (cmbCompItem.SelectedValue != null && cmbCompItem.SelectedValue.Equals("0"))
                {
                    ClientManager.Message = MSG_SELECT_COMPITEM;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else if (cmbBucket.SelectedValue != null && cmbBucket.SelectedValue.Equals("0"))
                {
                    ClientManager.Message = MSG_SELECT_BUCKET;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }

                if (!string.IsNullOrWhiteSpace(txtTotalCompValue.Text))
                {
                    decimal.TryParse(txtTotalCompValue.Text, out manualTotalCompValue);

                    if (!IsCompCountChanged && manualTotalCompValue > 0)
                    {
                        txtCompCount.Text = "1";
                        txtCompCount.IsEnabled = false;
                    }

                    if (decimal.TryParse(txtTotalCompValue.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out dCompValue))
                    {
                        //if (decimal.TryParse(txtCompAvailable.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out dCompAvailable))
                        //{
                        //    if (txtCompRemaining.Text == string.Empty)
                        //        txtCompRemaining.Text = GetAsFormattedCurrency(0);

                        //    decimal.TryParse(txtCompRemaining.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out dCompRemaining);
                        //    dCompRemaining = dCompAvailable - dCompValue;

                        //    txtCompRemaining.Text = GetAsFormattedCurrency(dCompRemaining);
                        //    txtCompRemaining.Foreground = dCompRemaining >= 0 ? Brushes.Black : Brushes.Red;
                        //}
                    }
                    else
                    {
                        txtTotalCompValue.Text = GetAsFormattedCurrency(0);
                    }
                }
                // CalculateBalance();
                //IsCompCountChanged = false;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");
            }
        }

        private void BindProperty()
        {
            try
            {
                var propIds = (from p in App.AssignedProperty select p.PropertyID);
                var properties = clientManager.GetProperties(string.Join(",", propIds));

                if (properties != null && properties.Any() && RDDiscretionaryComp.IsChecked.GetValueOrDefault())
                {
                    properties = properties.Where(p => p.DiscComp)?.ToList();
                }
                if (properties == null || !properties.Any())
                {
                    properties.Insert(0, new PropertyInfo() { PropertyId = 0, PropertyName = "--Select--" });
                }
                else
                {
                    cmbProperty.IsEnabled = properties.Count > 1;
                }
                cmbProperty.ItemsSource = properties;
                cmbProperty.DisplayMemberPath = "PropertyName";
                cmbProperty.SelectedValuePath = "PropertyId";
                if (properties.Any(p => p.PropertyId == ClientManager.PropertyID))
                {
                    cmbProperty.SelectedValue = ClientManager.PropertyID;
                }
                else
                {
                    cmbProperty.SelectedIndex = 0;
                }
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name}");
            }
        }

        private void BindOutlets()
        {
            try
            {
                if (cmbCompType.ItemsSource != null)
                {
                    var outletTypeId = ((ATI.Loyalty.Lite.Entity.TypeInfo)cmbCompType.SelectedValue).TypeID;
                    var propertyId = Convert.ToInt64(cmbProperty.SelectedValue);
                    var lstOutlets = new List<Outlet>();

                    // getting authorized outlets
                    var authorizedOutlets = new Dictionary<long, string>();
                    if (!ClientManager.CompLimits.IsNullOrEmpty())
                    {
                        var authOutlets = (from comp in ClientManager.CompLimits
                                           where comp.AuthorizedOutlets != null && comp.AuthorizedOutlets.Count > 0
                                           from aOutlet in comp.AuthorizedOutlets
                                           select aOutlet).ToList();

                        authOutlets?.ForEach(o =>
                        {
                            if (!authorizedOutlets.ContainsKey(o.OutletID))
                            {
                                authorizedOutlets.Add(o.OutletID, o.OutletName);
                            }
                        });
                    }

                    if (!ClientManager.Outlets.IsNullOrEmpty())
                    {
                        // Getting outlet based on outlet type and property
                        var outlets = ClientManager.Outlets.Where(o => o.OutletTypeId.Equals(outletTypeId) && o.PropertyID.Equals(propertyId)).ToList();
                        lstOutlets = outlets?.Where(o => authorizedOutlets.ContainsKey(o.ID))?.OrderBy(o => o.Name).ToList();
                    }
                    if (lstOutlets == null || !lstOutlets.Any())
                    {
                        lstOutlets.Insert(0, new Outlet() { ID = 0, Name = "--Select--" });
                    }
                    cmbOutlet.ItemsSource = lstOutlets;
                    cmbOutlet.DisplayMemberPath = "Name";
                    cmbOutlet.SelectedIndex = 0;
                    if (lstOutlets != null && lstOutlets.Any())
                    {
                        cmbOutlet_SelectionChanged(null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");
            }
        }

        private void BindBuckets()
        {
            try
            {
                var isAutoSettle = false;
                var lstBucketViews = new List<BucketViewInfo>();
                var selectedOutletId = ((Outlet)cmbOutlet.SelectedValue).ID;
                var selectedCompItem = (CompItem)cmbCompItem.SelectedValue;
                var allBucketViews = ClientManager.AllBucketViews.Where(b => b.IsActive).ToList();
                if (!ClientManager.Outlets.IsNullOrEmpty() && selectedOutletId > 0)
                {
                    isAutoSettle = ClientManager.Outlets.SingleOrDefault(o => o.ID.Equals(selectedOutletId)).AutoSettle;
                }

                // getting all comp limits based on selected outlet
                var dictAuthorizedOutletsAndBuckets = new Dictionary<int, long>();
                var compLimits = ClientManager.CompLimits?.Where(comp => comp.AuthorizedOutlets.Any(aOut => aOut.OutletID.Equals(selectedOutletId))).ToList();

                if (!compLimits.IsNullOrEmpty())
                {
                    compLimits?.ForEach(comp =>
                    {
                        if (!dictAuthorizedOutletsAndBuckets.ContainsKey(comp.BucketViewID))
                            dictAuthorizedOutletsAndBuckets.Add(comp.BucketViewID, selectedOutletId);
                    });
                }

                if (selectedCompItem?.ID > 0)
                {
                    #region // Getting buckets based on selected comp item

                    if (!selectedCompItem.BucketViews.IsNullOrEmpty())
                    {
                        lstBucketViews.AddRange((from buc in selectedCompItem.BucketViews.ToList()
                                                 where dictAuthorizedOutletsAndBuckets.ContainsKey(buc.BucketViewID) && !allBucketViews.IsNullOrEmpty()
                                                 from bv in allBucketViews
                                                 where bv.Id.Equals(buc.BucketViewID)
                                                 select bv).ToList());
                    }

                    #endregion
                }
                else if (selectedCompItem?.ID == 0 && selectedOutletId > 0)
                {
                    #region // getting all comp limits based on selected outlet

                    // getting all authorized bucketViews
                    if (!dictAuthorizedOutletsAndBuckets.IsNullOrEmpty())
                    {
                        lstBucketViews.AddRange(from bucket in dictAuthorizedOutletsAndBuckets
                                                where !allBucketViews.IsNullOrEmpty() && allBucketViews.Any(b => b.Id.Equals(bucket.Key))
                                                select allBucketViews.FirstOrDefault(bv => bv.Id.Equals(bucket.Key)));
                    }

                    #endregion
                }

                if (!lstBucketViews.IsNullOrEmpty())
                {
                    var validBucketViews = clientManager.ValidateCompDcompBucketViews(lstBucketViews, false, isAutoSettle, RDDiscretionaryComp.IsChecked.GetValueOrDefault());

                    lstBucketViews = new List<BucketViewInfo>();
                    if (!validBucketViews.IsNullOrEmpty())
                    {
                        lstBucketViews = validBucketViews.OrderBy(o => o.DisplayName).ToList();
                    }
                }
                if (lstBucketViews == null || !lstBucketViews.Any())
                {
                    lstBucketViews.Insert(0, new BucketViewInfo() { Id = 0, DisplayName = "--Select--" });
                }

                cmbBucket.ItemsSource = lstBucketViews;
                cmbBucket.DisplayMemberPath = "DisplayName";

                IsBindCompItem = false;
                cmbBucket.SelectedIndex = 0;

                if (lstBucketViews != null && lstBucketViews.Any())
                {
                    cmbBucket_SelectionChanged(null, null);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");
            }
        }

        private void BindCompItem(bool isAutoComplete = false)
        {
            try
            {
                var selectedOutletId = ((Outlet)cmbOutlet.SelectedValue)?.ID ?? 0;
                var bucketViewId = 0;
                if (!isAutoComplete)
                {
                    bucketViewId = ((BucketViewInfo)cmbBucket.SelectedValue)?.Id ?? 0;
                }
                var lstCompItems = new List<CompItem>();

                if (!ClientManager.CompItems.IsNullOrEmpty())
                {
                    lstCompItems = ClientManager.CompItems.Where(c => c.Active).ToList();

                    // Getting comp items based on outlet
                    if (selectedOutletId > 0)
                    {
                        lstCompItems = lstCompItems.Where(c => c.OutletID.Equals(selectedOutletId)).ToList();
                    }
                    else
                    {
                        lstCompItems = new List<CompItem>();
                    }

                    // filtering comp items based on selected bucket
                    if (bucketViewId > 0)
                    {
                        lstCompItems = lstCompItems.Where(comp => comp.BucketViews != null && comp.BucketViews.Any(b => b.BucketViewID.Equals(bucketViewId))).ToList();
                    }
                }

                if (!lstCompItems.IsNullOrEmpty())
                {
                    lstCompItems = lstCompItems.OrderBy(comp => comp.Name).ToList();
                }
                if (lstCompItems == null || !lstCompItems.Any())
                {
                    lstCompItems.Insert(0, new CompItem() { ID = 0, Name = "--Select--" });
                }


                IsBindBucket = false;
                cmbCompItem.ItemsSource = lstCompItems;
                cmbCompItem.DisplayMemberPath = "Name";
                cmbCompItem.SelectedIndex = 0;

                if (lstCompItems != null && lstCompItems.Any())
                {
                    cmbCompItem_SelectionChanged(null, null);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");
            }

        }

        private void ResetControls(bool isResetPricing = false, bool isDropDownChanged = false)
        {
            if (isResetPricing)
            {
                txtCompCount.Text = ZERO;
                txtTotalCompValue.Text = ZERO;
                txtCompRemaining.Text = ZERO;
                txtCompAvailable.Text = ZERO;
                txtCompRemaining.Foreground = Brushes.Black;
                txtCompAvailable.Foreground = Brushes.Black;
                btnIssueComp.IsEnabled = false;
                txtActualTotalCompValue.Text = txtActualCompRemaining.Text = txtActualCompAvailable.Text = string.Empty;
            }
            if (isDropDownChanged)
            {
                cmbCompType.ItemsSource = null;
                cmbProperty.ItemsSource = null;
            }

        }

        private void CalculateBalance()
        {
            try
            {
                if (cmbCompItem.SelectedValue != null && cmbBucket.SelectedValue != null)
                {
                    var selectedCompItem = (CompItem)cmbCompItem.SelectedValue;
                    var selectedBucketView = (BucketViewInfo)cmbBucket.SelectedValue;
                    var bucketViewId = selectedBucketView?.Id ?? 0;

                    if (bucketViewId == 0 && selectedCompItem?.ID == 0) return;

                    decimal bucketViewBalance = 0, compAmount = 0, compRemainingAmount = 0;
                    var isCompCountValid = false;

                    int.TryParse(txtCompCount.Text, out var compCount);
                    isCompCountValid = (compCount > 0) ? true : false;
                    var propertyId = Convert.ToInt64(cmbProperty.SelectedValue);

                    var primaryBucketId = (from bucketView in ClientManager.AllBucketViews
                                           where bucketView.Id.Equals(bucketViewId)
                                           from bucket in bucketView.BucketInfo
                                           where bucket.IsPrimaryBucket
                                           select bucket.Id)?.FirstOrDefault();

                    var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));

                    if (txtTotalCompValue.IsEnabled
                        && manualTotalCompValue.Equals(0))
                    {
                        // selected comp item amount
                        if (selectedCompItem?.CustomerValue > 0)
                        {
                            compAmount = (compCount > 0) ? (compCount * selectedCompItem.CustomerValue) : 0;
                        }
                    }
                    else
                    {
                        compAmount = manualTotalCompValue;
                    }
                    if (bucketInfo != null && !string.IsNullOrWhiteSpace(bucketInfo?.ConversionCurrencySymbol))
                    {
                        txtActualTotalCompValue.Text = ClientManager.GetFormatedBalance(compAmount, bucketInfo?.DataPrecision ?? 0, bucketInfo?.ConversionCurrencySymbol);
                        compAmount = compAmount / (bucketInfo?.ConversionRate ?? 1);
                    }
                    else
                    {
                        txtActualTotalCompValue.Text = string.Empty;
                    }

                    if (RDCompEarning.IsChecked.GetValueOrDefault())
                    {
                        bucketViewBalance = ClientManager.GetBucketViewBalance(PlayerId, bucketViewId);
                    }
                    else if (RDDiscretionaryComp.IsChecked.GetValueOrDefault())
                    {
                        bucketViewBalance = ClientManager.GetDcompBalance(PlayerId, Convert.ToString(cmbProperty.SelectedValue), Convert.ToString(bucketViewId));
                    }

                    // calculating comp remaining balance amount
                    compRemainingAmount = bucketViewBalance - compAmount;

                    // setting total comp value
                    txtTotalCompValue.Text = ClientManager.GetFormatedBalance(compAmount, bucketInfo?.DataPrecision ?? 0, bucketInfo?.CurrencySymbol);
                    //hdnTotalCompValue.Value = compAmount.ToString();

                    decimal compRemainAmount = (!isCompCountValid && (compRemainingAmount <= 0)) ? 0 : compRemainingAmount;
                    txtCompRemaining.Text = ClientManager.GetFormatedBalance(compRemainAmount, bucketInfo?.DataPrecision ?? 0, bucketInfo?.CurrencySymbol);
                    txtCompRemaining.Foreground = (compRemainAmount < 0) ? Brushes.Red : Brushes.Black;
                    txtCompAvailable.Text = ClientManager.GetFormatedBalance(bucketViewBalance, bucketInfo?.DataPrecision ?? 0, bucketInfo?.CurrencySymbol);
                    txtCompAvailable.Foreground = (bucketViewBalance < 0) ? Brushes.Red : Brushes.Black;
                    if (!string.IsNullOrEmpty(bucketInfo?.ConversionCurrencySymbol))
                    {
                        txtActualCompRemaining.Text = ClientManager.GetFormatedBalance(compRemainAmount * (bucketInfo?.ConversionRate ?? 1), bucketInfo?.DataPrecision ?? 0, bucketInfo?.ConversionCurrencySymbol);
                        txtActualCompRemaining.Foreground = (compRemainAmount < 0) ? Brushes.Red : Brushes.Black;
                        txtActualCompAvailable.Text = ClientManager.GetFormatedBalance(bucketViewBalance * (bucketInfo?.ConversionRate ?? 1), bucketInfo?.DataPrecision ?? 0, bucketInfo?.ConversionCurrencySymbol);
                        txtActualCompAvailable.Foreground = (bucketViewBalance < 0) ? Brushes.Red : Brushes.Black;
                    }
                    else
                    {
                        txtActualCompRemaining.Text = txtActualCompAvailable.Text = string.Empty;
                    }
                    btnIssueComp.IsEnabled = (selectedCompItem?.ID > 0 && isCompCountValid) ? true : false;
                }
                if (!issueCompAllowed && !issueDiscCompAllowed)
                {
                    btnIssueComp.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");
            }
        }

        private bool IsValidBucketAndCompItem()
        {
            var selectedCompItem = (CompItem)cmbCompItem.SelectedValue;
            var selectedBucketViewId = ((BucketViewInfo)cmbBucket.SelectedValue)?.Id ?? 0;
            var isValid = selectedCompItem?.BucketViews.Any(c => c.BucketViewID.Equals(selectedBucketViewId)) ?? false;
            return isValid;
        }

        private bool IsValidCompIssueDate(BucketViewInfo bucketViewInfo, DateTime compIssuedDate)
        {
            bool isValidIssueCompDate = false;
            try
            {
                var bucketStartDates = new List<DateTime>();
                var bucketEndDates = new List<DateTime>();
                var selectedBucketInfo = bucketViewInfo?.BucketInfo;

                if (selectedBucketInfo != null
                    && !ClientManager.BucketInfoCollection.IsNullOrEmpty())
                {
                    var propertyId = Convert.ToInt64(cmbProperty.SelectedValue);
                    var currDefaultPropertyTime = clientManager.GetPropertyDateTime(propertyId);
                    compIssuedDate = Convert.ToDateTime($"{IssuedDateEditor.Text} {currDefaultPropertyTime.ToString("hh:mm:ss tt")}");

                    selectedBucketInfo.ToList().ForEach(bi =>
                    {
                        var bucket = ClientManager.BucketInfoCollection.FirstOrDefault(b => b.ID.Equals(bi.Id));
                        if (bucket == null) return;

                        DateTime bucketStartDate = bucket.EarningBeginDateTime;
                        if (!bucketStartDates.Any(a => a.Equals(bucketStartDate)))
                        {
                            bucketStartDates.Add(bucketStartDate);
                        }

                        DateTime bucketEndDate = bucket.RedeemEndDateTime != null ? bucket.RedeemEndDateTime.Value : new DateTime();
                        if (!bucketEndDates.Any(a => a.Equals(bucketEndDate)))
                        {
                            bucketEndDates.Add(bucketEndDate);
                        }
                    });
                }
                var maxRedeemDate = bucketEndDates.Max(x => x);
                bool isValidStartDate = (!bucketStartDates.IsNullOrEmpty() && bucketStartDates.Any(sd => compIssuedDate >= sd)) ? true : false;
                bool isValidEndDate = (bucketEndDates.Any(brd => brd.Equals(DateTime.MinValue)) || (compIssuedDate <= maxRedeemDate)) ? true : false;

                isValidIssueCompDate = (isValidStartDate && isValidEndDate) ? true : false;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");

            }
            return isValidIssueCompDate;
        }

        private bool IsNegativeBalanceAllowed(BucketViewInfo selectedBcuketView, ref decimal maxNegativeAmount)
        {
            var isNegativeAllowed = false;
            decimal bucketMaxNegativeBalance = 0;
            // <bucketviewId, consumptionorder>
            Dictionary<int, int> negativeAllowedBuckets = new Dictionary<int, int>();
            // <negativebalance, consumptionorder>
            Dictionary<int, decimal> bucketNegativeLimits = new Dictionary<int, decimal>();

            var selectedBucketInfo = selectedBcuketView?.BucketInfo.ToList();
            try
            {
                if (!selectedBucketInfo.IsNullOrEmpty())
                {
                    selectedBucketInfo?.ForEach(bi =>
                    {
                        var bucket = ClientManager.BucketInfoCollection?.FirstOrDefault(b => b.ID.Equals(bi.Id));
                        isNegativeAllowed = bucket != null && bucket.IsNegativeBalanceAllowed;
                        if (isNegativeAllowed)
                        {
                            negativeAllowedBuckets.Add(bi.Id, bi.ConsumptionOrder);
                        }
                    });

                    if (negativeAllowedBuckets.Count > 0)
                    {
                        isNegativeAllowed = true;
                        foreach (var bucketId in negativeAllowedBuckets)
                        {
                            var bucketLimit = ClientManager.AllBucketLimits?.SelectMany(w => w.BucketLimit?.Where(k => k.BucketId.Equals(bucketId.Key))?.Select(s => s))?.FirstOrDefault();
                            bucketMaxNegativeBalance = (bucketLimit != null) ? bucketLimit.MaxNegativeBalance : 0;
                            bucketNegativeLimits.Add(bucketId.Value, bucketMaxNegativeBalance);
                        }

                    }
                    maxNegativeAmount = bucketNegativeLimits.OrderByDescending(x => x.Key).FirstOrDefault().Value;
                }

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");

            }
            return isNegativeAllowed;
        }

        private bool IsFunctionalAuthorizationEnabled()
        {
            var selectedBucketView = (BucketViewInfo)cmbBucket.SelectedValue;
            var isFunctionAuthEnabled = false;
            try
            {
                Dictionary<int, bool> dictFunctionAuthEnabledBuckets = new Dictionary<int, bool>();
                var bucketViewBuckets = selectedBucketView?.BucketInfo.ToList();

                if (!bucketViewBuckets.IsNullOrEmpty() && ClientManager.BucketInfoCollection != null)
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

        private bool IsValidCompItem()
        {
            bool isValidComp = true;
            bool isChargeLessComp = false;
            try
            {
                if (!IsValidBucketAndCompItem())
                {
                    ClientManager.Message = MSG_BUCKET_COMPITEM;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return false;
                }

                if (!DateTime.TryParse(IssuedDateEditor.Text, out DateTime issuedDateTime))
                {
                    ClientManager.Message = INVALID_ISSUE_DATE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return false;
                }

                var selectedCompItem = (CompItem)cmbCompItem.SelectedValue;

                if (selectedCompItem.CustomerValue.Equals(0))
                {
                    isChargeLessComp = true;
                }

                var selectedBucketView = (BucketViewInfo)cmbBucket.SelectedValue;

                String currentDate = DateTime.Now.ToString(MM_DD_YYYY_FORMAT);
                DateTime compIssueDate = new DateTime(issuedDateTime.Year, issuedDateTime.Month, issuedDateTime.Day);

                DateTime MinDate, MaxDate;
                MinDate = Convert.ToDateTime(SQL_MIN_DATE);
                MaxDate = DateTime.MaxValue;

                decimal availableBucketBalance = 0, remainingBalance = 0;

                int.TryParse(txtCompCount.Text, out int compCount);
                decimal totalCompValue = GetTotalCompValue(selectedCompItem, compCount, selectedBucketView.Id, true);

                if (RDCompEarning.IsChecked.GetValueOrDefault())
                {
                    availableBucketBalance = ClientManager.GetBucketViewBalance(PlayerId, selectedBucketView.Id);
                }
                else if (RDDiscretionaryComp.IsChecked.GetValueOrDefault())
                {
                    availableBucketBalance = ClientManager.GetDcompBalance(PlayerId, Convert.ToString(cmbProperty.SelectedValue), selectedBucketView.Id.ToString());
                }

                // getting  remaining bucket balance
                remainingBalance = availableBucketBalance - totalCompValue;
                List<long> adGroupIds = clientManager.GetAdgroupIds();

                // getting ADGroup Comp Limit Details
                var propertyId = Convert.ToInt64(cmbProperty.SelectedValue);

                var gamingDate = ClientManager.GetPropertyGamingDate(propertyId, new DateTimeOffset(compIssueDate));
                var adgroupCompLimitDetails = clientManager.GetPlayerCompLimits(PlayerId, adGroupIds, selectedBucketView.Id, gamingDate, ClientManager.LoggedInUserId);

                // LimitsPerUser
                decimal userRemainingLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0
                    ? adgroupCompLimitDetails.OrderByDescending(item => item.CompDollarUserLimit).First().CompDollarUserLimit
                    : 0;

                // LimitsPerGuest
                decimal guestRemainingimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0
                    ? adgroupCompLimitDetails.OrderByDescending(item => item.CompDollarGuestLimit).First().CompDollarGuestLimit
                    : 0;

                // LimitsPerTransaction
                decimal transactionLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0
                    ? adgroupCompLimitDetails.OrderByDescending(item => item.CompDollarLimit).First().CompDollarLimit : 0;

                // MaxNegativeLimits
                decimal compNegativeLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.OrderByDescending(item => item.CompDollarNegativeLimit).First().CompDollarNegativeLimit : 0;

                // Getting bucket negative balance limit
                decimal bucketNegativeAmount = 0;
                var isNegativeBucketBalanceAllowed = IsNegativeBalanceAllowed(selectedBucketView, ref bucketNegativeAmount);

                // getting minimum negative limit for issue comp
                decimal negativeLimit = Math.Min(compNegativeLimit, bucketNegativeAmount);

                // checking for limitless
                negativeLimit = (bucketNegativeAmount.Equals(0)) ? compNegativeLimit : negativeLimit;

                int.TryParse(txtCompCount.Text, out int count);
                var allowedCount = clientManager.getMaxCompQty();
                if (issuedDateTime < MinDate || issuedDateTime > MaxDate)
                {
                    ClientManager.Message = INVALID_DATE_RANGE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if (!IsValidCompIssueDate(selectedBucketView, compIssueDate))
                {
                    ClientManager.Message = INVALID_DATE_RANGE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if (!isChargeLessComp && RDCompEarning.IsChecked.GetValueOrDefault() && !allowIssueCompNeg
                    && (remainingBalance < 0))
                {
                    ClientManager.Message = ISSUE_COMP_NEGATIVE_MESSAGE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                // groupPermission.COMPDATEMODIFYPRE 
                else if (RDCompEarning.IsChecked.GetValueOrDefault() && !compModifyPre && issuedDateTime < Convert.ToDateTime(currentDate))
                {
                    ClientManager.Message = ISSUE_COMP_PAST_DATE_ERROR;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                // groupPermission.COMPDATEMODIFYPOST
                else if (RDCompEarning.IsChecked.GetValueOrDefault() && !compModifyPost && issuedDateTime > Convert.ToDateTime(currentDate))
                {
                    ClientManager.Message = ISSUE_COMP_FUTURE_DATE_ERROR;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                // groupPermission.DISCCOMPDATEMODIFYPRE
                else if (RDDiscretionaryComp.IsChecked.GetValueOrDefault() && !discCompModifyPre && issuedDateTime < Convert.ToDateTime(currentDate))
                {
                    ClientManager.Message = ISSUE_DCOMP_PAST_DATE_ERROR;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                // groupPermission.DISCCOMPDATEMODIFYPOST
                else if (RDDiscretionaryComp.IsChecked.GetValueOrDefault() && !discCompModifyPost && issuedDateTime > Convert.ToDateTime(currentDate))
                {
                    ClientManager.Message = ISSUE_DCOMP_FUTURE_DATE_ERROR;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if (RDCompEarning.IsChecked.GetValueOrDefault() && !issueCompAllowed)
                {
                    ClientManager.Message = ISSUE_COMP_PERMISSION_DISABLED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if (!isChargeLessComp && RDDiscretionaryComp.IsChecked.GetValueOrDefault() && !isNegativeBucketBalanceAllowed && remainingBalance < 0)
                {
                    ClientManager.Message = MSG_BUCKET_LIMIT_NEGATIVE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if (!isChargeLessComp && isNegativeBucketBalanceAllowed && txtTotalCompValue.IsEnabled && (!bucketNegativeAmount.Equals(0) && remainingBalance < (bucketNegativeAmount * -1)))
                {
                    ClientManager.Message = MSG_BUCKET_LIMIT_NEGATIVE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if (!isChargeLessComp && RDCompEarning.IsChecked.GetValueOrDefault()
                    && (!isNegativeBucketBalanceAllowed) // || !groupPermission.FNISSUEEARNEDCOMPNEG
                    && (availableBucketBalance - totalCompValue < 0) && totalCompValue != 0 && txtTotalCompValue.IsEnabled)
                {
                    ClientManager.Message = ISSUE_COMP_NEGATIVE_MESSAGE;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if (RDDiscretionaryComp.IsChecked.GetValueOrDefault() && !issueDiscCompAllowed)
                {
                    ClientManager.Message = ISSUE_DCOMP_PERMISSION_DISABLED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if (!isChargeLessComp && RDDiscretionaryComp.IsChecked.GetValueOrDefault() && !allowIssueDiscCompNeg
                    && (remainingBalance < 0))
                {
                    ClientManager.Message = IssueDcompNegativeMessage;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if (!isChargeLessComp && RDDiscretionaryComp.IsChecked.GetValueOrDefault()
                    && (!isNegativeBucketBalanceAllowed) // || !groupPermission.FNISSUEEARNEDCOMPNEG
                    && ((remainingBalance < 0) && totalCompValue != 0) && txtTotalCompValue.IsEnabled)
                {
                    ClientManager.Message = IssueDcompNegativeMessage;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if ((RDCompEarning.IsChecked.GetValueOrDefault() && !clientManager.ValidatePropertyConfig(App.AssignedPropertyIDs, PlayerId, SC_FNISSUECOMPEARNING))
                         || RDDiscretionaryComp.IsChecked.GetValueOrDefault() && !clientManager.ValidatePropertyConfig(App.AssignedPropertyIDs, PlayerId, SC_FNISSUEDISCOMPNEG))
                {
                    ClientManager.Message = PLAYER_PROPERTY_RELATION_ERROR;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                //Permission for chargeless comp
                else if (isChargeLessComp && !issueCashlessComp)
                {
                    ClientManager.Message = CHARGELESSCOMP_PERMISSION;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    isValidComp = false;
                }
                else if ((totalCompValue > userRemainingLimit)
                    || (totalCompValue > guestRemainingimit)
                    || (totalCompValue > transactionLimit)
                    || (txtTotalCompValue.IsEnabled && remainingBalance < (negativeLimit * -1)))
                {
                    // Secondary Authrization will be required.
                    // Call the generic Pop Up and pass some basic details.

                    string message = SECONDARY_AUTHORIZATION_MESSAGE;
                    if (totalCompValue > 0 && (txtTotalCompValue.IsEnabled && (availableBucketBalance - totalCompValue) < 0))
                    {
                        string actualRemainingBalance = !string.IsNullOrWhiteSpace(txtActualCompRemaining.Text) ? txtActualCompRemaining.Text : txtCompRemaining.Text;
                        message += string.Format(ISSUE_COMP_ACCOUNT_NEGATIVE_MESSAGE, actualRemainingBalance);
                    }

                    if (totalCompValue > transactionLimit)
                    {
                        App.PerTransactionLimitExhausted = true;
                    }
                    if (totalCompValue > userRemainingLimit)
                    {
                        App.PerUserLimitExhausted = true;
                    }
                    if (totalCompValue > guestRemainingimit)
                    {
                        App.PerGuestLimitExhausted = true;
                    }
                    if (!isChargeLessComp && (availableBucketBalance - totalCompValue) < (negativeLimit * -1))
                    {
                        App.NegativeLimitExhausted = true;
                    }

                    App.CompIssueInfo = GetCompIssueInfoEntity();
                    App.IsSecondaryAuthorizationRequired = true;
                    App.Message = message;
                    App.CompAvailable = availableBucketBalance;
                    App.CompValue = totalCompValue;
                    App.CompItemId = selectedCompItem.ID;
                    App.OutletId = outletId;
                    App.IsChargelessComp = isChargeLessComp;
                    App.CompTypeId = ((ATI.Loyalty.Lite.Entity.TypeInfo)cmbCompType.SelectedValue).TypeID;
                    ClientManager.OverrideType = ClientManager.OverRideType.IssueComp;
                    ClientManager.SecondaryAuthOperation = AUTHOPERATION_ISSUECOMP;
                    this.issueComp.Visibility = System.Windows.Visibility.Visible;
                    IssueCompPanel.Visibility = Visibility.Collapsed;
                    DialogPanel.Visibility = Visibility.Collapsed;

                    isValidComp = false;
                }
                else
                {
                    isValidComp = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");
                isValidComp = false;
            }
            return isValidComp;
        }

        private CompIssueInfo GetCompIssueInfoEntity()
        {
            var compIssueInfo = new CompIssueInfo();
            try
            {
                // getting selected outlet
                var selectedOutlet = (Outlet)cmbOutlet.SelectedValue;
                var selectedCompItem = (CompItem)cmbCompItem.SelectedValue;
                var selectedBucketView = (BucketViewInfo)cmbBucket.SelectedValue;
                bool isAutoSet = selectedOutlet?.AutoSettle ?? false;

                int.TryParse(txtCompCount.Text, out int compCount);
                DateTime.TryParse(IssuedDateEditor.Text, out DateTime compIssueDto);
                DateTime compIssueDate;
                DateTimeOffset compIssuedOffset;
                string timeZone = string.Empty;
                if (new DateTime(compIssueDto.Year, compIssueDto.Month, compIssueDto.Day) == new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day))
                {
                    compIssueDate = new DateTime(compIssueDto.Year, compIssueDto.Month, compIssueDto.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);

                    //Get property timezone                 
                    timeZone = TimeZone.CurrentTimeZone.StandardName;
                    compIssuedOffset = clientManager.GetPropertyTimeZoneDate(timeZone, compIssueDate).Value;
                    compIssuedOffset = TimeZoneInfo.ConvertTime(compIssuedOffset, TimeZoneInfo.FindSystemTimeZoneById(clientManager.GetPropTimeZoneInfo(Convert.ToInt64(cmbProperty.SelectedValue))));
                }
                else
                {
                    compIssueDate = new DateTime(compIssueDto.Year, compIssueDto.Month, compIssueDto.Day);

                    //Get property timezone
                    timeZone = clientManager.GetPropTimeZoneInfo(Convert.ToInt64(cmbProperty.SelectedValue));
                    compIssuedOffset = clientManager.GetPropertyTimeZoneDate(timeZone, compIssueDate).Value;
                }
                compIssueInfo.CompItemId = selectedCompItem.ID;
                compIssueInfo.CompCount = compCount;
                compIssueInfo.CompIssueDTO = compIssuedOffset;
                compIssueInfo.CompValue = GetTotalCompValue(selectedCompItem, compCount, selectedBucketView.Id);
                compIssueInfo.BucketViewId = selectedBucketView.Id;
                compIssueInfo.UserId = ClientManager.LoggedInUserId;
                compIssueInfo.PlayerId = PlayerId;
                compIssueInfo.UserPropertyId = ClientManager.PropertyID;
                compIssueInfo.PropertyId = (Convert.ToInt64(cmbProperty.SelectedValue)).ToString();
                compIssueInfo.InterfaceId = InterfacesEnum.LoyaltyLite;
                compIssueInfo.ADGroupIDs = clientManager.GetAdgroupIds();
                compIssueInfo.AutoSet = isAutoSet;
                ///compIssueInfo.UserIp = GetUserIP();
                compIssueInfo.OverrideTypeId = (Int64)ClientManager.OverRideType.IssueComp;

                if (App.IsAuthorizationRequired)
                {
                    compIssueInfo.ReasonId = ClientManager.ConfirmReasonCodeId;
                    compIssueInfo.Comments = ClientManager.ValidateComments;
                    compIssueInfo.PasswordUsed = ClientManager.ValidatePasswordEntered;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");
            }

            return compIssueInfo;
        }

        private decimal GetTotalCompValue(CompItem compItem, int compCount, int bucketViewId, bool isValidating = false)
        {
            decimal compValue = 0;
            // for the charge less comp item
            if (compItem.CustomerValue.Equals(0) && isValidating)
            {
                compValue = compCount * compItem.InternalValue;
            }
            else if (!compItem.CustomerValue.Equals(0))
            {
                if (manualTotalCompValue > 0 && compCount.Equals(1))
                {
                    compValue = manualTotalCompValue;
                }
                else
                {
                    compValue = compCount * compItem.CustomerValue;
                }
            }
            var primaryBucketId = (from bucketView in ClientManager.AllBucketViews
                                   where bucketView.Id.Equals(bucketViewId)
                                   from bucket in bucketView.BucketInfo
                                   where bucket.IsPrimaryBucket
                                   select bucket.Id)?.FirstOrDefault();

            var bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
            if (compValue > 0)
            {
                actualCompValue = compValue;
                compValue = compValue / (bucketInfo?.ConversionRate ?? 1);
            }
            return compValue;
        }

        private void IssueCompToPlayer()
        {
            CompIssueInfo compIssueInfo = !App.IsSecondaryAuthorizationRequired ? GetCompIssueInfoEntity() : App.CompIssueInfo;
            bool isSuccess = false;
            var compMessage = string.Empty;
            Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo = null;
            try
            {
                string compNumber = string.Empty;
                string formattedValue = string.Empty;
                long transactionId = 0;

                var result = ClientManager.IssueCompToPlayer(compIssueInfo, ref compNumber, ref transactionId);
                isSuccess = result.Item1;
                compMessage = result.Item2;
                var selectedCompItem = (CompItem)cmbCompItem.SelectedValue;
                if (isSuccess)
                {
                    // setting total comp value
                    var primaryBucketId = (from bucketView in ClientManager.AllBucketViews
                                           where bucketView.Id.Equals(compIssueInfo.BucketViewId)
                                           from bucket in bucketView.BucketInfo
                                           where bucket.IsPrimaryBucket
                                           select bucket.Id)?.FirstOrDefault();

                    bucketInfo = ClientManager.BucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                    formattedValue = ClientManager.GetFormatedBalance(selectedCompItem.CustomerValue.Equals(default(decimal)) ? 0 : actualCompValue, bucketInfo?.DataPrecision ?? 0, bucketInfo?.ConversionCurrencySymbol ?? bucketInfo?.CurrencySymbol ?? string.Empty);

                    if (RDDiscretionaryComp.IsChecked.GetValueOrDefault())
                        compMessage = string.Format(IssueDcompSuccess, compNumber, formattedValue);
                    else
                        compMessage = string.Format(IssueCompSuccess, compNumber, formattedValue);
                }
                else
                {
                    if (compIssueInfo.SupervisorUserId > 0)
                    {
                        compMessage = compMessage.Replace("'", string.Empty);
                    }
                }

                if (isSuccess && !string.IsNullOrEmpty(compNumber))
                {
                    outletId = ((Outlet)cmbOutlet.SelectedValue).ID;
                    var outlets = ClientManager.Outlets;
                    long formId = 0;

                    if (outlets != null)
                    {
                        var outlet = outlets.FirstOrDefault(o => o.ID == outletId);
                        formId = (outlet != null) ? outlet.FormId : 0;
                    }

                    if (formId != 0 && formId != No_Print)
                    {
                        string currencySymbol = GetCurrencySymbol(bucketInfo);
                        if (selectedCompItem.CustomerValue.Equals(default(decimal)))
                        {
                            formattedValue = ClientManager.GetFormatedBalance(actualCompValue, bucketInfo?.DataPrecision ?? 0, bucketInfo?.ConversionCurrencySymbol ?? bucketInfo?.CurrencySymbol ?? string.Empty);
                        }
                        string amt = formattedValue.Replace(currencySymbol, string.Empty);
                        PrintComp(transactionId, App.UserName, string.IsNullOrEmpty(App.SecondaryAuthorizer) ? user : App.SecondaryAuthorizer, formId, bucketInfo.IsPointInTime, compIssueInfo.CompCount, outletId, currencySymbol, amt);
                    }
                    DialogPanel.Visibility = Visibility.Visible;
                    SuccessPanel.Visibility = Visibility.Visible;
                    SetBackground(true);
                    SuccessTextBlock.Text = compMessage;
                    Completed();
                }
                else
                {
                    DialogPanel.Visibility = Visibility.Visible;
                    SuccessPanel.Visibility = Visibility.Visible;
                    SetBackground(true);
                    SuccessTextBlock.Text = compMessage;
                }

                App.IsComp = false;
                App.CompAvailable = 0;
                App.CompValue = 0;
                App.CompItemId = 0;
                App.CompTypeId = 0;
                App.OutletId = 0;
                App.IsChargelessComp = false;
                App.SecondaryUserADGroup = 0;
                App.IsSecondaryAuthorizationRequired = false;
                App.SecondaryAuthorizer = string.Empty;
                App.Message = string.Empty;
                App.Comment = string.Empty;
                App.CompIssueInfo = null;
                App.PerTransactionLimitExhausted = false;
                App.PerUserLimitExhausted = false;
                App.PerGuestLimitExhausted = false;
                App.NegativeLimitExhausted = false;

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in {nameof(uctlIssueComp)} - {MethodBase.GetCurrentMethod().Name} - {ex}");
                compMessage = MSG_ERROR;
            }

        }
        private string GetCurrencySymbol(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo)
        {
            return bucketInfo?.CurrencySymbol ?? bucketInfo?.ConversionCurrencySymbol;
        }
        private void CompItemSearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender != null && string.IsNullOrEmpty(CompItemSearchTextBox.Text))
            {
                ClientManager.Message = "Please input a comp item to search.";
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            if (BindGrid())
            {
                UIHelper.LoadComponent(this.Parent, UIHelper.CompItemSearch);
            }
        }

        private bool BindGrid()
        {
            bool showGrid = true;
            List<CompItemSearch> validCompItems = new List<CompItemSearch>();
            List<CompItemSearch> lstCompItemSearch = clientManager.GetCompItemsByCompName(CompItemSearchTextBox.Text.Trim(), App.AssignedPropertyIDs);
            if (lstCompItemSearch != null && lstCompItemSearch.Any())
            {
                var lstBucketViews = new List<BucketViewInfo>();
                foreach (var compItemSearch in lstCompItemSearch)
                {
                    Dictionary<int, long> dictAuthorizedOutletsAndBuckets = new Dictionary<int, long>();

                    var compLimits = ClientManager.CompLimits?.Where(comp => comp.AuthorizedOutlets.Any(aOut => aOut.OutletID.Equals(compItemSearch.OutletId))).ToList();

                    if (compLimits != null)
                    {
                        compLimits.ForEach(comp =>
                        {
                            dictAuthorizedOutletsAndBuckets.Add(comp.BucketViewID, compItemSearch.OutletId);
                        });
                    }

                    bool isAutoSettle = false;

                    isAutoSettle = ClientManager.Outlets.SingleOrDefault(o => o.ID.Equals(compItemSearch.OutletId)).AutoSettle;
                    int bucketViewId = compItemSearch.BucketViewId;
                    var bucketView = ClientManager.AllBucketViews?.FirstOrDefault(b => b.Id == bucketViewId && b.IsActive);
                    if (bucketView != null && dictAuthorizedOutletsAndBuckets.ContainsKey(bucketViewId))
                    {
                        var validBucketViews = clientManager.ValidateCompDcompBucketViews(new List<BucketViewInfo> { bucketView }, false, isAutoSettle, RDDiscretionaryComp.IsChecked.GetValueOrDefault());

                        if (validBucketViews != null && validBucketViews.Any())
                        {
                            validBucketViews.ForEach(vb =>
                            {
                                lstBucketViews.Add(new BucketViewInfo()
                                {
                                    Id = vb.Id,
                                    Name = vb.DisplayName
                                });
                            });
                            if (lstBucketViews != null && lstBucketViews.Any())
                            {
                                validCompItems.Add(compItemSearch);
                            }
                        }
                    }
                }
                if (validCompItems != null && validCompItems.Count == 1)
                {
                    showGrid = false;
                    CompItemSearch compItemSearch = new CompItemSearch();
                    compItemSearch.OutletId = validCompItems[0].OutletId;
                    compItemSearch.PropertyId = validCompItems[0].PropertyId;
                    compItemSearch.BucketViewId = validCompItems[0].BucketViewId;
                    compItemSearch.CompItemId = validCompItems[0].CompItemId;
                    compItemSearch.CompTypeId = validCompItems[0].CompTypeId;
                    AutocompleteDropdowns(compItemSearch);
                }
                else
                {
                    ClientManager.CompItemSearchList = validCompItems;
                }
            }
            else
            {
                ClientManager.CompItemSearchList = validCompItems;
            }
            return showGrid;
        }

        private void AutocompleteDropdowns(CompItemSearch compItemSearch)
        {
            cmbCompType.SelectedItem = cmbCompType.Items.Cast<ATI.Loyalty.Lite.Entity.TypeInfo>().Select(item => item).ToList().FirstOrDefault(x => x.TypeID == compItemSearch.CompTypeId);
            cmbCompType_SelectionChanged(null, null);
            cmbProperty.SelectedItem = cmbProperty.Items.Cast<ATI.Loyalty.Lite.Entity.PropertyInfo>().Select(item => item).ToList().FirstOrDefault(x => x.PropertyId == compItemSearch.PropertyId); ;
            cmbProperty_SelectionChanged(null, null);
            cmbOutlet.SelectedItem = cmbOutlet.Items.Cast<Outlet>().Select(item => item).ToList().FirstOrDefault(x => x.ID == compItemSearch.OutletId);
            cmbOutlet_SelectionChanged(null, null);
            cmbCompItem.SelectedItem = cmbCompItem.Items.Cast<CompItem>().Select(item => item).ToList().FirstOrDefault(x => x.ID == compItemSearch.CompItemId);
            cmbCompItem_SelectionChanged(null, null);
            cmbBucket.SelectedItem = cmbBucket.Items.Cast<BucketViewInfo>().Select(item => item).ToList().FirstOrDefault(x => x.Id == compItemSearch.BucketViewId); ;
            cmbBucket_SelectionChanged(null, null);
            CompItemSearchTextBox.Text = string.Empty;
        }

        private void CompItemSearchTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
        }

        private void SetBackground(bool isNotification)
        {
            DialogPanel.Background = isNotification ? (SolidColorBrush)(new BrushConverter().ConvertFrom("#FFD0D0D0")) : (SolidColorBrush)(new BrushConverter().ConvertFrom("#FFF"));
        }
    }
}
