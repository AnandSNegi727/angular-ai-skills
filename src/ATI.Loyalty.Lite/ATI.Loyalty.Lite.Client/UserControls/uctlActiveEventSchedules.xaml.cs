using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlActiveEventSchedules.xaml
    /// </summary>
    public partial class uctlActiveEventSchedules : UserControl
    {
        ClientManager clientmanager = new ClientManager();
        public uctlActiveEventSchedules()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BindGrid();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlActiveEventSchedules UserControl_Loaded-->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {

        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlActiveEventSchedules CloseButton_OnClick -->" + ex.Message);
            }
        }

        private void ActiveEventSchedulesxamGrid_OnCellClicked(object sender, CellClickedEventArgs e)
        {
            EventSchedule selectedEvent = (EventSchedule)this.ActiveEventSchedulesxamGrid.ActiveItem;
            ClientManager.EventScheduleDetail = selectedEvent;
            if (selectedEvent != null)
                ClientManager.EventID = selectedEvent.EventScheduleId;
        }

        private void ActiveEventSchedulesxamGrid_OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (((XamGrid)sender).ActiveItem != null && ((XamGrid)sender).ActiveItem is EventSchedule)
            {
                EventSchedule selectedEvent = (EventSchedule)this.ActiveEventSchedulesxamGrid.ActiveItem;
                ClientManager.EventScheduleDetail = selectedEvent;
                if (selectedEvent != null)
                {
                    ClientManager.EventID = selectedEvent.EventScheduleId;
                    btnEventDetails.IsEnabled = true;
                }
            }
            else { btnEventDetails.IsEnabled = false; }

        }

        private void BindGrid()
        {
            try
            {
                List<EventSchedule> lstEventSchedules = new List<EventSchedule>();
                lstEventSchedules = clientmanager.GetEventSchedule(ClientManager.AccountDetails.PlayerId, ClientManager.adGroups);
                if (lstEventSchedules.Count > 0)
                    ActiveEventSchedulesxamGrid.ItemsSource = lstEventSchedules;
                else
                    ActiveEventSchedulesxamGrid.ItemsSource = null;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlActiveEventSchedules BindGrid-->" + ex.Message);
            }
        }

        private void BtnEventDetails_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                lblMesage.Content = "";
                if (ClientManager.EventScheduleDetail.Transactions != null)
                {
                    ClientManager.EventDetailMove = string.Empty;
                    UIHelper.LoadComponent(this.Parent, UIHelper.AddPatrontoEvent);
                }
                else
                {
                    lblMesage.Content = "There is no block in this Event";
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlActiveEventSchedules BtnEventDetails_OnClick -->" + ex.Message);
            }

        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                lblMesage.Content = "";
                BindGrid();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlActiveEventSchedules UserControl_Loaded-->" + ex.Message);
            }
        }
    }
}
