using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerInterests.xaml
    /// </summary>
    public partial class uctlPlayerInterests : UserControl
    {

        ClientManager clientManager = new ClientManager();
        StatusInfo objstatus = new StatusInfo();
        delegate void LoadDataDel();

        List<Interest> UnSelectedInterests = new List<Interest>();
        List<Interest> SelectedInterests = new List<Interest>();

        public uctlPlayerInterests()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                LoadDataDel objLoadDataDel = new LoadDataDel(LoadData);
                objLoadDataDel.BeginInvoke(new AsyncCallback(LoadComplete), null);
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerInterests.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerInterests UserControl_Loaded -->" + ex.Message);
            }
        }

        public void LoadData()
        {
            try
            {
                Dispatcher.Invoke(new Action(() =>
                {
                    UnSelectedInterests.Clear();
                    SelectedInterests.Clear();

                    try
                    {
                        UnSelectedInterests = clientManager.GetPlayerUnSelectedInterest(ClientManager.objPlayerSearch.PlayerId);
                        SelectedInterests = clientManager.GetPlayerSelectedInterest(ClientManager.objPlayerSearch.PlayerId);
                    }
                    catch (Exception ex)
                    {
                        ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerInterests LoadData :: " + ex.Message);
                    }

                    ReBindListBox();

                }), null);

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerInterests LoadData :: " + ex.Message);
            }
        }

        private void ReBindListBox()
        {
            AvaiableInterestsListBox.ItemsSource = null;
            AvaiableInterestsListBox.ItemsSource = UnSelectedInterests;
            SelectedInterestsListBox.ItemsSource = null;
            SelectedInterestsListBox.ItemsSource = SelectedInterests;
        }

        private void EnableSaveCancelButton(bool isEnabled = true)
        {
            SubmitButton.IsEnabled = isEnabled;
            CancelButton.IsEnabled = isEnabled;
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerInterests LoadData :: " + ex.Message);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerInterests CloseButton_Click -->" + ex.Message);
            }
        }

        private void AddInterestButton_Click(object sender, RoutedEventArgs e)
        {
            if (AvaiableInterestsListBox.SelectedItems.Count > 0)
            {
                foreach (var item in AvaiableInterestsListBox.SelectedItems)
                {
                    var selItem = item as Interest;

                    SelectedInterests.Add(selItem);
                    UnSelectedInterests.Remove(selItem);
                }

                ReBindListBox();
                EnableSaveCancelButton();
            }
        }

        private void AddAllInterestButton_Click(object sender, RoutedEventArgs e)
        {
            if (UnSelectedInterests.Count > 0)
            {
                foreach (Interest item in UnSelectedInterests) { SelectedInterests.Add(item); }

                UnSelectedInterests.Clear();
                ReBindListBox();
                EnableSaveCancelButton();
            }

        }

        private void RemoveInterestButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedInterestsListBox.SelectedItems.Count > 0)
            {
                foreach (var item in SelectedInterestsListBox.SelectedItems)
                {
                    var selitem = item as Interest;

                    UnSelectedInterests.Add(selitem);
                    SelectedInterests.Remove(selitem);
                }
                ReBindListBox();
                EnableSaveCancelButton();
            }
        }

        private void RemoveAllInterestButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedInterests.Count > 0)
            {
                foreach (Interest item in SelectedInterests) { UnSelectedInterests.Add(item); }

                SelectedInterests.Clear();
                ReBindListBox();
                EnableSaveCancelButton();
            }
        }
        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.ConfirmUpdateMessage = "Save Player Interest?";
                ClientManager.ConfirmReasonCode = null;
                ConfirmBox.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerInterests YesButton_Click -->" + ex.Message);
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            try
            {
                long playerID = 0;
                if (long.TryParse(ClientManager.objPlayerSearch.PlayerId, out playerID))
                {
                    string interestList = string.Empty;
                    foreach (var item in SelectedInterests)
                    {
                        interestList += item.ID.ToString() + ",";
                    }

                    interestList = interestList.TrimEnd(',');

                    bool status = clientManager.SavePlayerInterest(playerID, interestList, ClientManager.LogedInUser);

                    if (!status)
                    {
                        App.getMessage("SaveFail");
                        UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        ClientManager.logEvent(LogLevel.WARN, "Player " + ClientManager.objPlayerSearch.UniversalPlayerId + " Save unsuccessful");
                    }
                    else
                    {
                        UIHelper.RemoveComponent(this.Parent);
                        ClientManager.logEvent(LogLevel.WARN, "Player " + ClientManager.objPlayerSearch.UniversalPlayerId + " Save successful");
                    }

                    ClientManager.Insertcompleted();
                }
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function uctlPlayerInterests.xaml");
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerInterests Completed -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerInterests ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }


        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerInterests.xaml Unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerInterests.xaml UserControl_Unloaded -->" + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDataDel objLoadDataDel = new LoadDataDel(LoadData);
            objLoadDataDel.BeginInvoke(new AsyncCallback(LoadComplete), null);
            EnableSaveCancelButton(false);
        }
    }
}
