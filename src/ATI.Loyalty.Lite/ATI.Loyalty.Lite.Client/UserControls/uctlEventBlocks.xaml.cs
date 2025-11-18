using ATI.Loyalty.Common.Shared.BusinessObjects.Exclusion;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlEventBlocks.xaml
    /// </summary>
    public partial class uctlEventBlocks : UserControl
    {
        private const long ZERO = 0;
        ClientManager clientManager = new ClientManager();
        public uctlEventBlocks()
        {
            InitializeComponent();
        }
        ///// <summary>
        ///// The client manager
        ///// </summary>
        //private ClientManager _clientManager;

        ///// <summary>
        ///// Gets or sets the client manager.
        ///// </summary>
        ///// <value>
        ///// The client manager.
        ///// </value>
        //public ClientManager ClinetManagerBLL
        //{
        //    get { return _clientManager; }
        //    set { _clientManager = value; }
        //}
        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEventBlocks CloseButton_OnClick -->" + ex.Message);
            }
        }

        private void EventsBlocksXamlGrid_OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (((XamGrid)sender).ActiveItem != null && ((XamGrid)sender).ActiveItem is EventBlocks)
            {
                btnView.IsEnabled = true;
            }

        }

        private void BtnAdd_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
               
                if (ClientManager.objPlayerSearch.IsPlayerMerged ||  ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                {
                    ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return;
                }// check for exclusions and restrictions                 
                else if (UIHelper.ValidatePlayerRestriction(Restrictions.IssueEventBlockManagementReservations, this.Parent))
                {
                    return;
                }

                ClientManager.BlockAllocationID = ZERO;
                PatrontoEventSchedule.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEventBlocks BtnAdd_OnClick -->" + ex.Message);
            }
        }

        private void BtnView_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {

                if (ClientManager.objPlayerSearch.IsPlayerMerged || ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId) || ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId))
                {
                    ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return;
                }// check for exclusions and restrictions                 
                else if (UIHelper.ValidatePlayerRestriction(Restrictions.RsvpEventBlockManagementReservations, this.Parent))
                {
                    return;
                }

                EventBlocks selectedEvent = (EventBlocks)this.eventsBlocksXamlGrid.ActiveItem;
                ClientManager.EventID = selectedEvent.EventID;
                ClientManager.BlockAllocationID = selectedEvent.BlockAllocationID;
                ClientManager.EventDetailMove = "event";
                ClientManager.EventBucketViewId = selectedEvent.BucketViewId;
                ClientManager.EventStatus = selectedEvent.Status;
                PatrontoEvent.Visibility = Visibility.Visible;
                //UIHelper.LoadComponent(this.Parent, UIHelper.AddPatrontoEvent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEventBlocks BtnView_OnClick -->" + ex.Message);
            }
        }

        private void UctlEventBlocks_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                DialogTitleLabel.Text = Convert.ToString(ClientManager.AccountDetails.PlayerName);
                DialogTitleLabelUniversal.Text = Convert.ToString(ClientManager.AccountDetails.UniversalId);
                ADGroupFunctions function = new ADGroupFunctions();
                function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EVENTBLOCKEDIT");
                if (function == null) { btnAdd.IsEnabled = false; }
                else { btnAdd.IsEnabled = true; }
                Filter_OnClick(null, null);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEventBlocks UctlEventBlocks_OnLoaded -->" + ex.Message);
            }
        }

        private void Filter_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                string statusList = string.Empty;

                statusList = (bool)ShowInvited.IsChecked ? "6" : "";
                statusList = (bool)ShowRSVP.IsChecked ? statusList + ",1" : statusList;
                statusList = (bool)ShowWaitlist.IsChecked ? statusList + ",5" : statusList;
                statusList = (bool)ShowPickedUp.IsChecked ? statusList + ",2" : statusList;
                statusList = (bool)ShowNoShow.IsChecked ? statusList + ",3" : statusList;
                statusList = (bool)ShowCancelled.IsChecked ? statusList + ",4" : statusList;
                statusList = (bool)ShowAccepted.IsChecked ? statusList + ",7" : statusList;
                statusList = (bool)ShowDeclined.IsChecked ? statusList + ",8" : statusList;
                if (statusList.Length > 0 && statusList.Substring(0, 1) == ",")
                    statusList = statusList.Substring(1, statusList.Length - 1);

                List<EventBlocks> lstBlocks = new List<EventBlocks>();
                lstBlocks = clientManager.GetEventBlocks(Convert.ToInt64(ClientManager.AccountDetails.PlayerId), statusList);
                if (lstBlocks.Count > 0)
                    eventsBlocksXamlGrid.ItemsSource = lstBlocks;
                else
                    eventsBlocksXamlGrid.ItemsSource = null;

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEventBlocks Filter_OnClick -->" + ex.Message);
            }
        }

    }
}
