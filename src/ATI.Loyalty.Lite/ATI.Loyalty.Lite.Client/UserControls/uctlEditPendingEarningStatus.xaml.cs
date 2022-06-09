using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlEditPendingEarningStatus.xaml
    /// </summary>
    public partial class uctlEditPendingEarningStatus : UserControl
    {
        private const string DAP_PLAYER_DENY = "DAPPlDeny";

        public delegate void statusConfirmed();
        public event statusConfirmed StatusConfirmed;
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
        PlayerInfo Player = new PlayerInfo();
        List<PlayerSearch> PlayerSearchList = new List<PlayerSearch>();
        PlayerSearch objPlayerSearch = new PlayerSearch();
        ClientManager clientManager = new ClientManager();

        public uctlEditPendingEarningStatus()
        {
            InitializeComponent();
            _Victim = ClientManager.objPlayerSearch.IsPlayerMerged;
            _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            _Archived = ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var list = new List<DisplayStatus>
                {
                     new DisplayStatus { StatusCode = "O", Status = "Pending" },
                     new DisplayStatus { StatusCode = "P", Status = "Active" },
                     new DisplayStatus { StatusCode = "V", Status = "Inactive" }
                };
                StatusComboBox.ItemsSource = list;

                ClientManager.logEvent(LogLevel.INFO, "uctlEditPendingEarningStatus.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer UserControl_Loaded -->" + ex.Message);
            }
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (this.Visibility == Visibility.Visible)
                {
                    DateTimeTextBox.Text = ClientManager.earningStatus.TransactionDTO.LocalDateTime.ToString("MM/dd/yyyy hh:mm:ss tt");
                    LocationTextBox.Text = ClientManager.earningStatus.Property;
                    TransactionTypeTextBox.Text = ClientManager.earningStatus.TransactionType;
                    EarnedOnTextBox.Text = ClientManager.earningStatus.TransactionDTO.LocalDateTime.ToString("MM/dd/yyyy");
                    ValueTextBox.Text = ClientManager.earningStatus.FormattedAmount;
                    TransactionTypeTextBox.Text = ClientManager.earningStatus.TransactionType;
                    StatusComboBox.SelectedValue = (ClientManager.earningStatus.Status == "Pending") ? "O" : (ClientManager.earningStatus.Status == "Active") ? "P" : (ClientManager.earningStatus.Status == "Inactive") ? "V" : null;
                }
                else
                {
                    ClientManager.ConfirmStatus = true;
                }
                ClientManager.confirm();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEditPendingEarningStatus UserControl_IsVisibleChanged -->" + ex.Message);
            }
        }


        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer CloseButton_Click -->" + ex.Message);
            }
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.earningStatus.Status = StatusComboBox.SelectedValue.ToString();
                ADGroupFunctions function;
                if (StatusComboBox.SelectedValue.ToString() == "P")
                {
                    if (_Victim || _Deceased || _Archived)
                    {
                        App.getMessage(DAP_PLAYER_DENY);
                        ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                        UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        return;
                    }

                    if (UIHelper.ValidatePlayerRestriction
                        (clientManager.ResolveRestrictionFromTransactionInitiator(ClientManager.earningStatus.TransactionInitiator),
                        this.Parent))
                    {
                        return;
                    }

                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_PROCESSPENDINGEARN");
                    if (function != null && StatusComboBox.SelectedValue.ToString() == "P")
                    {
                        ClientManager.ConfirmUpdateMessage = "change status";
                        ConfirmBox.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        if (function == null && (StatusComboBox.SelectedValue.ToString() == "P" || StatusComboBox.SelectedValue.ToString() == "V"))
                        {

                            MessageBox.Show("User Don't have permission to edit status");
                        }
                    }
                }
                else if (StatusComboBox.SelectedValue.ToString() == "V")
                {
                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VOIDPENDINGEARN");
                    if (function != null && StatusComboBox.SelectedValue.ToString() == "V")
                    {
                        ClientManager.ConfirmUpdateMessage = "change status";
                        ConfirmBox.Visibility = Visibility.Visible;

                    }
                    if (function == null && (StatusComboBox.SelectedValue.ToString() == "P" || StatusComboBox.SelectedValue.ToString() == "V"))
                    {

                        MessageBox.Show("User Don't have permission to edit status");
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer YesButton_Click -->" + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer CancelButton_Click -->" + ex.Message);
            }
        }

        private void Completed(IAsyncResult result)
        {
            try
            {
                ClientManager.Insertcompleted();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer Completed -->" + ex.Message);
            }

        }
        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.EditPendingEarningStatus;
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        private void AuthorizationBox_UserConfirmed()
        {
            try
            {
                string errorMessage = string.Empty;
                if(StatusComboBox.SelectedValue.ToString() == "P")
                {
                    Ati.Buckets.Models.Messages.Request.PendingEarningActivateRequestMessage requestMessage = new Ati.Buckets.Models.Messages.Request.PendingEarningActivateRequestMessage();
                    requestMessage.Amount = ClientManager.earningStatus.Amount;
                    requestMessage.BucketViewId = (int)ClientManager.earningStatus.BucketViewId;
                    requestMessage.PlayerId = ClientManager.AccountDetails.PlayerId;
                    requestMessage.PropertyId = ClientManager.earningStatus.PropertyId;
                    requestMessage.UserId = ClientManager.LoggedInUserId;
                    requestMessage.PropertyGroupList = ClientManager.earningStatus.PropertyId.ToString();
                    requestMessage.TransactionTypeId = TransactionTypesEnum.Earning;
                    requestMessage.InterfaceId = InterfacesEnum.LoyaltyLite;
                    requestMessage.RuleID = ClientManager.earningStatus.RuleId;
                    requestMessage.RatingID = ClientManager.earningStatus.RatingID;
                    requestMessage.GamingDate = ClientManager.earningStatus.GamingDate;
                    requestMessage.RatingType = ClientManager.earningStatus.TransactionInitiator;
                    requestMessage.TransactionDateTime = ClientManager.earningStatus.TransactionDateTime;
                    requestMessage.IsActivatingPendingEarning = true;
                    requestMessage.TransactionDTO = ClientManager.earningStatus.TransactionDTO;
                    requestMessage.EarningTypeName = EarningTypesEnum.Base.ToString();
                    requestMessage.UserIp = null;
                    requestMessage.PendingTransactionId = ClientManager.earningStatus.TransactionID;
                    requestMessage.Status = 'P';
                    requestMessage.DefaultPropertyId = ClientManager.PropertyID;
                    requestMessage.ReasonID = ClientManager.ConfirmReasonCodeId;
                    requestMessage.PasswordUsed = ClientManager.ValidatePasswordEntered;
                    requestMessage.Comments = ClientManager.ValidateComments;
                    requestMessage.OverrideTypeId = (long)ClientManager.OverrideType;
                    errorMessage = clientManager.PendingEarning_Activate(ClientManager.AccountDetails.PlayerId, new List<Ati.Buckets.Models.Messages.Request.PendingEarningActivateRequestMessage> { requestMessage });
                }

                if (string.IsNullOrEmpty(errorMessage))
                {
                    ClientManager.IsPendingEarningActivated = true;
                    if (StatusConfirmed != null)
                    {
                        StatusConfirmed();
                    }

                    Reset();              
                    AuthorizationBox.Visibility = Visibility.Hidden;
                    this.Visibility = Visibility.Hidden;
                }
                else
                {
                    ClientManager.IsPendingEarningActivated = false;
                    AuthorizationBox.Visibility = Visibility.Hidden;
                    MessageBox.Show(errorMessage, "ERROR!");
                }
            }
            catch(Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function in uctlLinkPlayer.xaml");
            }
        }

        private void Reset()
        {
            DateTimeTextBox.Text = string.Empty;
            LocationTextBox.Text = string.Empty;
            TransactionTypeTextBox.Text = string.Empty;
            EarnedOnTextBox.Text = string.Empty;
            ValueTextBox.Text = string.Empty;
            TransactionTypeTextBox.Text = string.Empty;
            StatusComboBox.SelectedValue = null;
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEdidPendingEarningStatus ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }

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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlLinkPlayer.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkPlayer UserControl_Unloaded -->" + ex.Message);
            }
        }
    }

}
