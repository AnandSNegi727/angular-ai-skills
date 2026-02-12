using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static ATI.Loyalty.Lite.Client.Resources.Resource;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlAuthorizationBox.xaml
    /// </summary>
    public partial class uctlAuthorizationBox : UserControl
    {
        /// <summary>
        /// 
        /// </summary>
        public delegate void authorizationconfirmed();
        /// <summary>
        /// Occurs when [authorization confirmed].
        /// </summary>
        public event authorizationconfirmed AuthorizationConfirmed;

        /// <summary>
        /// The reason description
        /// </summary>
        private const string REASON_DESCRIPTION = "ReasonDesc";
        /// <summary>
        /// The reasoncode identifier
        /// </summary>
        private const string REASONCODE_ID = "ReasoncodeID";
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager clientManager = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlAuthorizationBox"/> class.
        /// </summary>
        public uctlAuthorizationBox()
        {
            InitializeComponent();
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
                if (!DesignerProperties.GetIsInDesignMode(this))
                {
                    clientManager = new ClientManager();
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeInfoList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    ClientManager.logEvent(LogLevel.INFO, "uctlAuthorizationBox.xaml loaded.");
                }
            }
            catch (Exception ex)
            {
                if (!DesignerProperties.GetIsInDesignMode(this))
                {
                    ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAuthorizationBox UserControl_Loaded -->" + ex.Message);
                }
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
                IsSecondaryAuthorization_Visible(Visibility.Hidden);
                this.Visibility = Visibility.Hidden;
                App.IsComp = false;
                App.CompAvailable = 0;
                App.CompValue = 0;
                App.CompItemId = 0;
                App.CompTypeId = 0;
                App.OutletId = 0;
                App.SecondaryUserADGroup = 0;
                App.IsSecondaryAuthorizationRequired = false;
                App.SecondaryAuthorizer = string.Empty;
                App.Message = string.Empty;
                App.Comment = string.Empty;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAuthorizationBox CloseButton_Click -->" + ex.Message);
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
                ClientManager.SecondaryAuthUser = string.Empty;
                List<propertyIdDet> allowedProperties;
                List<ADGroupFunctions> functions = new List<ADGroupFunctions>();
                List<string> adGroups = new List<string>();
                int sessionUserId = 0;
                // password required but nothing entered
                if (PasswordRequiredTextBlock.Visibility == Visibility.Visible && PasswordTextBox.Password.Trim() == string.Empty)
                {
                    lblErrors.Text = "Password required.";
                    return;
                }
                else if (UserIDRequiredTextBlock.Visibility == Visibility.Visible && UserIDTextBox.Text.Trim() == string.Empty)
                {
                    lblErrors.Text = "UserID required.";
                    return;
                }
                else if (UserIDRequiredTextBlock.Visibility == Visibility.Visible && UserIDTextBox.Text.Trim() == App.UserName)
                {
                    lblErrors.Text = "UnAuthorized Access";
                    return;
                }
                // password required something entered
                if ((PasswordRequiredTextBlock.Visibility == Visibility.Visible ||
                        // password visible not required something entered (validate)
                        (PasswordTextBox.Visibility == Visibility.Visible && PasswordTextBox.Password.Trim() != string.Empty)))
                {
                    if (UserIDTextBox.Visibility == Visibility.Visible)
                        ClientManager.SecondaryAuthUser = UserIDTextBox.Text;
                    else
                        ClientManager.SecondaryAuthUser = string.Empty;

                    bool validated = false;
                    if (App.IsSecondaryAuthorizationRequired)
                    {
                        bool UserMatch = (UserIDTextBox.Text.ToUpper().Equals(App.UserName.ToUpper(), StringComparison.CurrentCultureIgnoreCase));
                        if (!UserMatch)
                        {
                            validated = clientManager.validateOverrideUser((UserIDTextBox.Visibility == Visibility.Visible ? UserIDTextBox.Text : App.UserName), PasswordTextBox.Password.Trim(), App.DomainName, out allowedProperties, out functions, out adGroups, out sessionUserId);
                        }
                    }
                    else
                    {
                        validated = clientManager.validateUser((UserIDTextBox.Visibility == Visibility.Visible ? UserIDTextBox.Text : App.UserName), PasswordTextBox.Password.Trim(), App.DomainName);
                    }

                    if (!validated && App.IsSecondaryAuthorizationRequired)
                    {
                        clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.AccountDetails.UniversalId, ((UserIDTextBox.Visibility == Visibility.Hidden || UserIDTextBox.Text == string.Empty) ? ClientManager.LogedInUser : UserIDTextBox.Text), ClientManager.PropertyID, "Inactive", true, "Failed : " + ClientManager.SecondaryAuthOperation);
                        lblErrors.Text = "UnAuthorized Access";
                        return;
                    }
                    else if (!validated)
                    {
                        if (ClientManager.objPlayerSearch.HasDAPPlan
                            && (ClientManager.OverrideType == ClientManager.OverRideType.AdjustCashbackPoint
                                || ClientManager.OverrideType == ClientManager.OverRideType.AdjustChoiceCredit
                                || ClientManager.OverrideType == ClientManager.OverRideType.AdjustCompEarning
                                || ClientManager.OverrideType == ClientManager.OverRideType.AdjustGiftPoints
                                || ClientManager.OverrideType == ClientManager.OverRideType.AdjustTierPoint
                                || ClientManager.OverrideType == ClientManager.OverRideType.Adjustplayertier
                               )
                            )
                        {
                            clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", true, "LoyaltyLite_AdjustBucketValue");
                        }


                        lblErrors.Text = "Invalid password.";
                        return;
                    }
                    else
                    {
                        ClientManager.ValidatePasswordEntered = true;
                    }
                }
                // password visible not required nothing entered (no need to validate)
                else if (PasswordTextBox.Visibility == Visibility.Visible)
                {
                    ClientManager.ValidatePasswordEntered = false;
                }
                // password not visible
                else
                {
                    ClientManager.ValidatePasswordEntered = null;
                }
                // reason required but nothing chosen
                if (AuthReasonCodeRequiredTextBlock.Visibility == Visibility.Visible && AuthReasonCodeComboBox.SelectedIndex == -1)
                {
                    lblErrors.Text = "Reason required.";
                    return;
                }
                // reason visible but not required
                else if (AuthReasonCodeComboBox.Visibility == Visibility.Visible)
                {
                    if (AuthReasonCodeComboBox.SelectedIndex != -1)
                    {
                        ClientManager.ConfirmReasonCode = AuthReasonCodeComboBox.Text;
                        ClientManager.ConfirmReasonCodeId = Convert.ToInt64(AuthReasonCodeComboBox.SelectedValue);
                    }
                    else
                    {
                        ClientManager.ConfirmReasonCode = string.Empty;
                        ClientManager.ConfirmReasonCodeId = null;
                    }
                }
                // reason not visible
                else
                {
                    ClientManager.ConfirmReasonCode = string.Empty;
                    ClientManager.ConfirmReasonCodeId = null;
                }

                // comment required but nothing entered
                if (CommentRequiredTextBlock.Visibility == Visibility.Visible && CommentTextBox.Text.Trim() == string.Empty)
                {
                    lblErrors.Text = "Comments required.";
                    return;
                }
                // comment visible but not required
                else if (CommentTextBox.Visibility == Visibility.Visible)
                {
                    ClientManager.ValidateComments = CommentTextBox.Text;
                }
                // comment not visible
                else
                {
                    ClientManager.ValidateComments = null;
                }


                bool success = true;
                if (AuthorizationConfirmed != null)
                {
                    App.Comment = CommentTextBox.Text.Trim();
                    if (App.IsSecondaryAuthorizationRequired && ClientManager.OverrideType == ClientManager.OverRideType.IssueComp)
                    {
                        App.CompIssueInfo.SupervisorUserId = sessionUserId;
                        App.CompIssueInfo.SupervisorAdGroupIds = GetADGroupsIds(adGroups);
                        App.CompIssueInfo.SupervisorComments = App.Comment;
                        App.CompIssueInfo.UserId = sessionUserId;
                        if (AuthReasonCodeComboBox.SelectedIndex > -1)
                            App.CompIssueInfo.SupervisorReasonID = Convert.ToInt64(AuthReasonCodeComboBox.SelectedValue);
                        //success = IssueComp(App.IsComp, UserIDTextBox.Text, string.Join(",", adGroups), App.CompValue, App.CompAvailable);
                        var isChargelessPermission = functions?.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ISSUECASHLESSCOMP") != null;
                        success = IssueComp(App.CompValue, App.CompAvailable, App.IsChargelessComp, isChargelessPermission);
                    }
                    else
                    {
                        AuthorizationConfirmed();
                    }

                }
                if (success)
                {
                    Reset();
                    this.Visibility = Visibility.Hidden;
                }

            }
            catch (Exception ex)
            {
                lblErrors.Text = ISSUE_COMP_ERROR;
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAuthorizationBox YesButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            PasswordTextBox.Password = string.Empty;
            AuthReasonCodeComboBox.SelectedIndex = -1;
            CommentTextBox.Text = string.Empty;
            UserIDTextBox.Text = string.Empty;
            IsSecondaryAuthorization_Visible(Visibility.Hidden);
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
                IsSecondaryAuthorization_Visible(Visibility.Hidden);
                this.Visibility = Visibility.Hidden;
                App.IsComp = false;
                App.CompAvailable = 0;
                App.CompValue = 0;
                App.CompItemId = 0;
                App.CompTypeId = 0;
                App.OutletId = 0;
                App.SecondaryUserADGroup = 0;
                App.IsSecondaryAuthorizationRequired = false;
                App.SecondaryAuthorizer = string.Empty;
                App.Message = string.Empty;
                App.Comment = string.Empty;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAuthorizationBox CancelButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the SelectionChanged event of the AuthReasonCodeComboBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void AuthReasonCodeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                AuthReasonCodeComboBox.Background = Brushes.White;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAuthorizationBox AuthReasonCodeComboBox_SelectionChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Binds the reason codes.
        /// </summary>
        private void BindReasonCodes()
        {
            switch (ClientManager.OverrideType)
            {
                case ClientManager.OverRideType.ReserveOffer:
                case ClientManager.OverRideType.AssignOffer:
                case ClientManager.OverRideType.DeleteOffer:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeAssignOffersList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.AdjustTierPoint:
                case ClientManager.OverRideType.AdjustCompEarning:
                case ClientManager.OverRideType.AdjustChoiceCredit:
                case ClientManager.OverRideType.AdjustGiftPoints:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeInfoList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.Adjustplayertier:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeAdjustInfoList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.Linkplayer:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeLinkList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.Unlinkplayer:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeUnLinkList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.AddPlayerPromotion:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeAddPlayerPromotion;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.AdjustCashbackPoint:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeCashbackPointsList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.AdjustActivated:
                case ClientManager.OverRideType.AdjustAwarded:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeAdjustEntriesList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.AdjustTheoEarning:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeTheoEarningCreditList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.VoidPointComp:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeForVoidComp;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.VoidBucketBalance:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeForVoidBucketBalance;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.EditPendingEarningStatus:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeViewPendingEarningList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.OverflowEarningsReassign:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeViewReassignList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.OverflowEarningsReinstate:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeViewReinstateList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.EventBlock:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeEventBlockList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.EBMUpdateStatus:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeEventBlockStatusList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.LoyaltyLiteTheoEarning:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeTheoEarningCreditList;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.SecondaryUserAuthorization:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeForSecondayUserAuthorization;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.AdjustPromoDollars:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeAdjustPromoDollars;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.IssueComp:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeIssueComp;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.AddConfigExclusion:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonAddPlayerExclusion;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.RemoveConfigExclusion:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonRemovePlayerExclusion;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.AdjustBucketBalance:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodeAdjustBucketBalance;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                case ClientManager.OverRideType.PinUpdate:
                    AuthReasonCodeComboBox.ItemsSource = App.ReasonCodePinUpdate;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
                default:
                    AuthReasonCodeComboBox.ItemsSource = null;
                    AuthReasonCodeComboBox.DisplayMemberPath = REASON_DESCRIPTION;
                    AuthReasonCodeComboBox.SelectedValuePath = REASONCODE_ID;
                    break;
            }
        }

        /// <summary>
        /// Handles the IsVisibleChanged event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (this.Visibility == Visibility.Visible)
                {
                    BindReasonCodes();
                    ClientManager.ConfirmStatus = false;
                    OverrideTypeInfo auth;

                    var overrideTypes = clientManager.getOverrideTypes();
                    App.OverrideTypeInfoList = (overrideTypes != null && overrideTypes.Count > 0) ? overrideTypes : App.OverrideTypeInfoList;
                    auth = App.OverrideTypeInfoList.FirstOrDefault(t => t.OverrideTypeId == Convert.ToInt64(ClientManager.OverrideType));

                    List<ClientManager.OverRideType> bucketDependentOverrideTypes = new List<ClientManager.OverRideType>()
                    {
                        ClientManager.OverRideType.AdjustBucketBalance,
                        ClientManager.OverRideType.IssueComp,
                        ClientManager.OverRideType.VoidBucketBalance,
                    };

                    // Bucket level function authorization
                    if (bucketDependentOverrideTypes.Any(x => x.Equals(ClientManager.OverrideType)))
                    {
                        auth.ShowComment = ClientManager.IsBucketFunctionEnabled && auth.ShowComment ? true : false;
                        auth.ShowPassword = ClientManager.IsBucketFunctionEnabled && auth.ShowPassword ? true : false;
                        auth.ShowReason = ClientManager.IsBucketFunctionEnabled && auth.ShowReason ? true : false;

                        auth.RequireComment = ClientManager.IsBucketFunctionEnabled && auth.RequireComment ? true : false;
                        auth.RequirePassword = ClientManager.IsBucketFunctionEnabled && auth.RequirePassword ? true : false;
                        auth.RequireReason = ClientManager.IsBucketFunctionEnabled && auth.RequireReason ? true : false;

                    }

                    //Specific Handling for the Secondary Auth in case of Issue Comp
                    if (App.IsSecondaryAuthorizationRequired && ClientManager.OverrideType == ClientManager.OverRideType.IssueComp)
                    {
                        auth.ShowComment = auth.ShowPassword = auth.ShowReason =
                        auth.RequireComment = auth.RequirePassword = auth.RequireReason = true;
                        auth.IsActiveSecondaryUserAuthorization = auth.IsVisibleSecondaryUserAuthorization = true;
                    }
                    if ((auth.ShowComment || auth.ShowPassword || auth.ShowReason)
                        && ClientManager.OverrideType == ClientManager.OverRideType.IssueComp)
                    {
                        App.IsAuthorizationRequired = true;
                    }
                    else
                    {
                        App.IsAuthorizationRequired = false;
                    }
                    PasswordTextBlock.Visibility = auth.ShowPassword ? Visibility.Visible : Visibility.Collapsed;
                    PasswordTextBox.Visibility = auth.ShowPassword ? Visibility.Visible : Visibility.Collapsed;
                    PasswordRequiredTextBlock.Visibility = auth.RequirePassword ? Visibility.Visible : Visibility.Collapsed;

                    ReasonTextBlock.Visibility = auth.ShowReason ? Visibility.Visible : Visibility.Collapsed;
                    AuthReasonCodeComboBox.Visibility = auth.ShowReason ? Visibility.Visible : Visibility.Collapsed;
                    AuthReasonCodeRequiredTextBlock.Visibility = auth.RequireReason ? Visibility.Visible : Visibility.Collapsed;

                    CommentTextBlock.Visibility = auth.ShowComment ? Visibility.Visible : Visibility.Collapsed;
                    CommentTextBox.Visibility = auth.ShowComment ? Visibility.Visible : Visibility.Collapsed;
                    CommentRequiredTextBlock.Visibility = auth.RequireComment ? Visibility.Visible : Visibility.Collapsed;

                    if (auth.IsVisibleSecondaryUserAuthorization && auth.IsActiveSecondaryUserAuthorization)
                    {
                        IsSecondaryAuthorization_Visible(Visibility.Visible);
                        App.IsSecondaryAuthorizationRequired = true;
                    }
                    else
                    {
                        IsSecondaryAuthorization_Visible(Visibility.Hidden);
                        App.IsSecondaryAuthorizationRequired = false;
                    }
                    if (!auth.ShowPassword && !auth.ShowReason && !auth.ShowComment)
                    {
                        YesButton_Click(null, null);
                    }

                    if (!string.IsNullOrEmpty(App.Message))
                    {
                        lblErrors.Text = App.Message;
                        App.Message = string.Empty;
                    }


                }
                else
                {
                    ClientManager.ConfirmStatus = true;
                }
                ClientManager.confirm();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAuthorizationBox UserControl_IsVisibleChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Determines whether [is secondary authorization visible] [the specified visible].
        /// </summary>
        /// <param name="visible">The visible.</param>
        private void IsSecondaryAuthorization_Visible(Visibility visible)
        {
            UserIDRequiredTextBlock.Visibility = visible;
            UserIdTextBlock.Visibility = visible;
            UserIDTextBox.Visibility = visible;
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
                if (!DesignerProperties.GetIsInDesignMode(this))
                {
                    IsSecondaryAuthorization_Visible(Visibility.Hidden);
                    ClientManager.logEvent(LogLevel.INFO, "uctlAuthorizationBox.xaml unloaded.");
                }
            }
            catch (Exception ex)
            {
                if (!DesignerProperties.GetIsInDesignMode(this))
                {
                    IsSecondaryAuthorization_Visible(Visibility.Hidden);
                    ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAuthorizationBox UserControl_Unloaded -->" + ex.Message);
                }
            }
        }

        /// <summary>
        /// Issues the comp.
        /// </summary>
        /// <param name="compValue">The comp value.</param>
        /// <param name="compAvailable">The comp available.</param>
        private bool IssueComp(decimal compValue, decimal compAvailable, bool isChargelessComp, bool isChargelessPermission)
        {
            bool success = false;
            try
            {
                long.TryParse(App.CompIssueInfo.PropertyId, out long propertyId);
                var gamingDate = ClientManager.GetPropertyGamingDate(propertyId, App.CompIssueInfo.CompIssueDTO.Value);
                //List<ADGroup> GetPlayerCompLimits(long playerId, List<long> adGroupIDs, int bucketViewId,DateTime gamingDate, long userId)
                var adgroupCompLimitDetails = clientManager.GetPlayerCompLimits(App.CompIssueInfo.PlayerId, App.CompIssueInfo.SupervisorAdGroupIds, App.CompIssueInfo.BucketViewId, gamingDate, App.CompIssueInfo.SupervisorUserId);

                decimal userRemainingLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.Where(item => item.CompDollarUserLimitOverride == true).OrderByDescending(item => item.CompDollarUserLimit).FirstOrDefault()?.CompDollarUserLimit ?? 0 : 0;
                decimal guestRemainingimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.Where(item => item.CompDollarGuestLimitOverride == true).OrderByDescending(item => item.CompDollarGuestLimit).FirstOrDefault()?.CompDollarGuestLimit ?? 0 : 0;
                decimal transactionLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.Where(item => item.CompDollarLimitOverride == true).OrderByDescending(item => item.CompDollarLimit).FirstOrDefault()?.CompDollarLimit ?? 0 : 0;
                decimal negativeLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.Where(item => item.CompDollarNegativeLimitOverride == true).OrderByDescending(item => item.CompDollarNegativeLimit).FirstOrDefault()?.CompDollarNegativeLimit ?? 0 : 0;

                if (compValue <= transactionLimit && transactionLimit == 0 && App.PerTransactionLimitExhausted)
                {
                    lblErrors.Text = TRANSACTION_LIMIT_OVERRIDE;
                }
                else if (compValue <= userRemainingLimit && userRemainingLimit == 0 && App.PerUserLimitExhausted)
                {
                    lblErrors.Text = USER_LIMIT_OVERRIDE;
                }
                else if (compValue <= guestRemainingimit && guestRemainingimit == 0 && App.PerGuestLimitExhausted)
                {
                    lblErrors.Text = GUEST_LIMIT_OVERRIDE;
                }
                else if (!isChargelessComp && compAvailable - compValue >= (negativeLimit * -1) && negativeLimit == 0 && App.NegativeLimitExhausted)
                {
                    lblErrors.Text = NEGATIVE_LIMIT_OVERRIDE;
                }
                else if (compValue > transactionLimit)
                {
                    lblErrors.Text = TRANSACTION_LIMIT_REACHED;
                }
                else if (compValue > userRemainingLimit)
                {
                    lblErrors.Text = USER_LIMIT_REACHED;
                }
                else if (compValue > guestRemainingimit)
                {
                    lblErrors.Text = GUEST_LIMIT_REACHED;
                }
                else if (!isChargelessComp && compAvailable - compValue < (negativeLimit * -1))
                {
                    lblErrors.Text = NEGATIVE_LIMIT_REACHED;
                }
                else if (isChargelessComp && !isChargelessPermission)
                {
                    lblErrors.Text = CHARGELESSCOMP_PERMISSION;
                }
                else
                {
                    success = true;
                    AuthorizationConfirmed();
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAuthorizationBox IssueComp -->" + ex);
            }

            return success;
        }

        private List<long> GetADGroupsIds(List<string> adGroupNames)
        {
            List<long> adGroupIds = new List<long>();
            if (!adGroupNames.IsNullOrEmpty())
            {
                var groupDetails = ClientManager.GetActiveDirectoryGroups();
                adGroupIds.AddRange(groupDetails.Where(x => adGroupNames.Any(y => y.Equals(x.GroupName))).Select(z => z.GroupId).ToList<long>());
            }
            return adGroupIds;
        }
    }
}
