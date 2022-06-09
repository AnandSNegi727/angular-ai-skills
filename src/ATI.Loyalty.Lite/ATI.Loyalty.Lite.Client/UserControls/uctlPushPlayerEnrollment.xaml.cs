using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    //public delegate bool AdjustPlayerStatusdel(StatusInfo objstatus);
    /// <summary>
    /// Interaction logic for UctlAdjustPlayerStatus.xaml
    /// </summary>
    public partial class UctlPushPlayerEnrollment : UserControl
    {

        ClientManager clientManager = new ClientManager();
        StatusInfo objstatus = new StatusInfo();
        delegate void LoadDataDel();

        List<propertyIdDet> AvailableProperties = new List<propertyIdDet>();

        public UctlPushPlayerEnrollment()
        {
            InitializeComponent();
            this.DataContext = new PushPlayerEnrollmentVM() { IsSubmitButtonVisible = Visibility.Collapsed };
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPushPlayerEnrollment CloseButton_Click -->" + ex.Message);
            }
        }

        private void SyncButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.ConfirmUpdateMessage = "Push player";
                ClientManager.ConfirmReasonCode = null;
                ConfirmBox.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPushPlayerEnrollment YesButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                //SyncButton.Opacity = 0.5;
                //SyncButton.IsEnabled = false;
                LoadDataDel objLoadDataDel = new LoadDataDel(LoadData);
                objLoadDataDel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                ClientManager.logEvent(LogLevel.INFO, "UctlPlayerInformationSync.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPushPlayerEnrollment UserControl_Loaded -->" + ex.Message);
            }
        }

        class PropCompare : IEqualityComparer<propertyIdDet>
        {
            public bool Equals(propertyIdDet x, propertyIdDet y)
            {
                return x.PropertyID == y.PropertyID;
            }

            public int GetHashCode(propertyIdDet x)
            {
                return (int)x.PropertyID;
            }
        }

        public void LoadData()
        {
            try
            {
                //Dispatcher.Invoke(new Action(() =>
                //{
                //    AvailableProperties.Clear();

                //    try
                //    {
                //        var info = clientManager.GetPushEnrollmentData(ClientManager.objPlayerSearch.UniversalPlayerId);

                //        if (info != null)
                //        {
                //            var visibleProp = info.Properties.Intersect(ClientManager.allowedProperties, new PropCompare());
                //            AvailableProperties.AddRange(visibleProp);
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPushPlayerEnrollment LoadData :: " + ex.Message);
                //    }

                //    AvailableProperties.Sort(new Comparison<propertyIdDet>((x, y) => { return String.Compare(x.PropertyName, y.PropertyName); }));

                //    AvailablePropertiesComboBox.DisplayMemberPath = "PropertyName";
                //    AvailablePropertiesComboBox.SelectedValuePath = "PropertyID";
                //    AvailablePropertiesComboBox.ItemsSource = AvailableProperties;

                //}), null);

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPushPlayerEnrollment LoadData :: " + ex.Message);
            }
        }

        void LoadComplete(IAsyncResult result)
        {
            try
            {
                App.PageLoading = false;
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate ()
                {
                    this.Visibility = Visibility.Visible;
                }));
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPushPlayerEnrollment LoadData :: " + ex.Message);
            }
        }

        private void AvailablePropertiesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0)
            {
                SyncButton.Opacity = 1.0;
                SyncButton.IsEnabled = true;
            }
            else
            {
                SyncButton.Opacity = 0.5;
                SyncButton.IsEnabled = false;
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            try
            {
                var vm = (PushPlayerEnrollmentVM)this.DataContext;
                var properties = vm.ExclusionPlanNameViewModel.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0);
                List<propertyIdDet> propertylist = new List<propertyIdDet>();
                List<string> propertiesName = new List<string>();
                foreach (var item in properties)
                {
                    propertyIdDet property = new propertyIdDet { PropertyID = item.ItemId, PropertyName = item.ItemDisplay };
                    propertylist.Add(property);
                    propertiesName.Add(property.PropertyName);

                    clientManager.EnrollForeignPlayer(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), ClientManager.objPlayerSearch.UniversalPlayerId, item.ItemId);
                }                
                //Add Player User Transaction Log
                clientManager.AddUserPlayerTransactionLog(string.Join(",", propertiesName), Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                UIHelper.RemoveComponent(this.Parent);
                ClientManager.logEvent(LogLevel.WARN, "Player " + ClientManager.objPlayerSearch.UniversalPlayerId + " syncing successful");

                ClientManager.Insertcompleted();
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function UctlPushPlayerEnrollment.xaml");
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPushPlayerEnrollment Completed -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPushPlayerEnrollment ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }


        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "UctlPushPlayerEnrollment.xaml Unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPushPlayerEnrollment UserControl_Unloaded -->" + ex.Message);
            }
        }


    }
}
