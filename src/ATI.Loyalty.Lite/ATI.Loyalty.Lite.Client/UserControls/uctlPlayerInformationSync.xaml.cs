using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    //public delegate bool AdjustPlayerStatusdel(StatusInfo objstatus);
    /// <summary>
    /// Interaction logic for UctlAdjustPlayerStatus.xaml
    /// </summary>
    public partial class UctlPlayerInformationSync : UserControl
    {

        ClientManager clientManager = new ClientManager();
        StatusInfo objstatus = new StatusInfo();
        delegate void LoadDataDel();

        List<propertyIdDet> AvailableProperties = new List<propertyIdDet>();
        List<propertyIdDet> SelectedProperties = new List<propertyIdDet>();

        public UctlPlayerInformationSync()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
            UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync CloseButton_Click -->" + ex.Message);
            }
        }

        private void AddPropertyButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in AvaiablePropertiesListBox.SelectedItems)
            {
                var selItem = item as propertyIdDet;

                SelectedProperties.Add(selItem);
                AvailableProperties.Remove(selItem);
            }

            SelectedProperties.Sort(new Comparison<propertyIdDet>((x, y) => { return String.Compare(x.PropertyName, y.PropertyName); }));

            AvaiablePropertiesListBox.ItemsSource = null;
            AvaiablePropertiesListBox.ItemsSource = AvailableProperties;
            SelectedPropertiesListBox.ItemsSource = null;
            SelectedPropertiesListBox.ItemsSource = SelectedProperties;

            if (SelectedProperties.Count > 0)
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

        private void RemovePropertyButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in SelectedPropertiesListBox.SelectedItems)
            {
                var selItem = item as propertyIdDet;

                AvailableProperties.Add(selItem);
                SelectedProperties.Remove(selItem);
            }

            AvailableProperties.Sort(new Comparison<propertyIdDet>((x, y) => { return String.Compare(x.PropertyName, y.PropertyName); }));
            
            AvaiablePropertiesListBox.ItemsSource = null;
            AvaiablePropertiesListBox.ItemsSource = AvailableProperties;
            SelectedPropertiesListBox.ItemsSource = null;
            SelectedPropertiesListBox.ItemsSource = SelectedProperties;

            if (SelectedProperties.Count > 0)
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

        private void SyncButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.ConfirmUpdateMessage = "Sync Player Information?";
                ClientManager.ConfirmReasonCode = null;
                ConfirmBox.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync YesButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                SyncButton.Opacity = 0.5;
                SyncButton.IsEnabled = false;
                LoadDataDel objLoadDataDel = new LoadDataDel(LoadData);
                objLoadDataDel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                ClientManager.logEvent(LogLevel.INFO, "UctlPlayerInformationSync.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync UserControl_Loaded -->" + ex.Message);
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
                Dispatcher.Invoke(new Action(() =>
                {
                    AvailableProperties.Clear();
                    SelectedProperties.Clear();

                    try
                    {
                        var info = clientManager.GetPlayerInformationSyncData(ClientManager.objPlayerSearch.UniversalPlayerId);

                        if (info != null)
                        {
                            var visibleProp = info.Properties.Intersect(ClientManager.allowedProperties, new PropCompare());
                            AvailableProperties.AddRange(visibleProp);
                        }
                    }
                    catch (Exception ex)
                    {
                        ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync LoadData :: " + ex.Message);
                    }

                    AvailableProperties.Sort(new Comparison<propertyIdDet>((x, y) => { return String.Compare(x.PropertyName, y.PropertyName); }));

                    AvaiablePropertiesListBox.DisplayMemberPath = "PropertyName";
                    AvaiablePropertiesListBox.SelectedValuePath = "PropertyID";
                    AvaiablePropertiesListBox.ItemsSource = AvailableProperties;

                    SelectedPropertiesListBox.DisplayMemberPath = "PropertyName";
                    SelectedPropertiesListBox.SelectedValuePath = "PropertyID";
                    SelectedPropertiesListBox.ItemsSource = SelectedProperties;

                }), null);
                
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync LoadData :: " + ex.Message);
            }
        }

        void LoadComplete(IAsyncResult result)
        {
            try
            {
                App.PageLoading = false;
                this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate()
                {
                    this.Visibility = Visibility.Visible;
                }));
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync LoadData :: " + ex.Message);
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            try
            {
                bool status = clientManager.SyncPlayer(ClientManager.objPlayerSearch.UniversalPlayerId, SelectedProperties);
                if (!status)
                {
                    App.getMessage("SaveFail");
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    ClientManager.logEvent(LogLevel.WARN, "Player " + ClientManager.objPlayerSearch.UniversalPlayerId + " syncing unsuccessful");
                }
                else
                {
                    UIHelper.RemoveComponent(this.Parent);
                    ClientManager.logEvent(LogLevel.WARN, "Player " + ClientManager.objPlayerSearch.UniversalPlayerId + " syncing successful");
                }

                ClientManager.Insertcompleted();
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function UctlPlayerInformationSync.xaml");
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync Completed -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "UctlAdjustPlayerStatus.xaml Unloaded.");
             }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlPlayerInformationSync UserControl_Unloaded");
            }
        }


    }
}
