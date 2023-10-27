using ATI.Loyalty.Common.Shared.WPFCommonSupport.Models;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerFrozenAccount.xaml
    /// </summary>
    public partial class uctlPlayerFrozenGroups : UserControl
    {
        #region Constants
        private const string UNFREEZE_ACCOUNT = "SC_UNFREEZEACCOUNT";
        #endregion
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager clientManager = new ClientManager();
        List<PlayerFrozenGroup> PlayerFrozenGroups = new List<PlayerFrozenGroup>();

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlPlayerFrozenGroups"/> class.
        /// </summary>
        public uctlPlayerFrozenGroups()
        {
            InitializeComponent();
            this.DataContext = this;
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
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerFrozenGroups CloseButton_Click");
            }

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
                BindGrid();

                var isUnfrozenEnabled = false;
                if (ClientManager.allowedPermissions != null && ClientManager.allowedPermissions.Count > 0)
                {
                    ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == UNFREEZE_ACCOUNT);
                    isUnfrozenEnabled = function != null ? true : false;
                }
                if (isUnfrozenEnabled)
                {
                    btnUnfrozen.Visibility = Visibility.Visible;
                    btnUnfrozen.IsEnabled = false;
                    btnUnfrozen.Foreground = new SolidColorBrush(Colors.DarkGray);
                }
                else
                {
                    btnUnfrozen.Visibility = Visibility.Collapsed;
                }
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerFrozenGroups.xaml loaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerFrozenGroups UserControl_Loaded");
            }

        }

        /// <summary>
        /// Binds the grid.
        /// </summary>
        private void BindGrid()
        {
            PlayerUnFrozenGroupXamGrid.ItemsSource = null;
            PlayerFrozenGroups = new List<PlayerFrozenGroup>();
            if (ClientManager.FrozenGroups != null && ClientManager.FrozenGroups.Count > 0)
            {
                ClientManager.FrozenGroups?.ForEach(fb =>
                {
                    if (PlayerFrozenGroups.Where(x => x.GroupMasterId == fb.GroupMasterID).Count() == 0)
                    {
                        var item = new PlayerFrozenGroup()
                        {
                            GroupMasterId = fb.GroupMasterID,
                            GroupName = fb.GroupName,
                            FrozenPropertyId = fb.FrozenPropertyID,
                            FrozenDateTime = GetDateTime(fb.FrozenDTO, TimeZoneInfo.Local),
                            FrozenDTO = fb.FrozenDTO,
                            Property = GetProperty(fb.FrozenPropertyID)
                        };
                        item.PropertyChanged += Item_PropertyChanged;
                        PlayerFrozenGroups.Add(item);
                    }
                });

                PlayerUnFrozenGroupXamGrid.ItemsSource = PlayerFrozenGroups;
                PlayerUnFrozenGroupXamGrid.Rows[0].IsSelected = true;
            }
        }

        private void Item_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            var isUnfrozenEnabled = false;
            if (ClientManager.allowedPermissions != null && ClientManager.allowedPermissions.Count > 0)
            {
                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == UNFREEZE_ACCOUNT);
                isUnfrozenEnabled = function != null ? true : false;
            }

            if (e.PropertyName.Equals("IsSelected"))
            {
                if (PlayerFrozenGroups.Any(p => p.IsSelected) && isUnfrozenEnabled)
                {
                    btnUnfrozen.IsEnabled = true;
                    btnUnfrozen.Foreground = new SolidColorBrush(Colors.White);
                }
                else if (isUnfrozenEnabled)
                {
                    btnUnfrozen.IsEnabled = false;
                    btnUnfrozen.Foreground = new SolidColorBrush(Colors.DarkGray);
                }
                else
                {
                    btnUnfrozen.Visibility = Visibility.Collapsed;
                }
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
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerFrozenGroups.xaml Unloaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerFrozenGroups UserControl_Unloaded");
            }
        }

        /// <summary>
        /// Handles the Click event of the btnUnfrozen control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnUnfrozen_Click(object sender, RoutedEventArgs e)
        {
            clientManager.UnFreezePlayerFrozenGroups(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), PlayerFrozenGroups);
            BindGrid();
            btnUnfrozen.IsEnabled = false;
            btnUnfrozen.Foreground = new SolidColorBrush(Colors.DarkGray);

            var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
            home.DashBoardLoading(ClientManager.objPlayerSearch);
            ClientManager.Message = "Group unfrozen.";
            ClientManager.Title = "Frozen Group";
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.MESSAGEBOX);
        }

        private void CheckBox_SelectAll(object sender, RoutedEventArgs e)
        {
            var cb = e.Source as CheckBox;
            foreach (var row in PlayerUnFrozenGroupXamGrid.Rows)
            {
                var rowData = row.Data as PlayerFrozenBucket;
                if (rowData != null) { rowData.IsSelected = cb.IsChecked.GetValueOrDefault(); }
            }
        }

        private void CheckBox_Select(object sender, RoutedEventArgs e)
        {
            
        }

        private DateTime GetDateTime(DateTimeOffset frozenDTO, TimeZoneInfo localZone)
        {
            if (localZone != null && frozenDTO != null)
            {
                return TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(frozenDTO.UtcDateTime), localZone);
            }
            else
            {
                return frozenDTO.UtcDateTime.ToLocalTime();
            }
        }

        private string GetProperty(long? frozenPropertyId)
        {
            string propertyName = string.Empty;
            try
            {
                var properties = clientManager.GetProperties(App.AssignedPropertyIDs, false);
                if (frozenPropertyId is null) { return string.Empty; }
                propertyName = properties?.FirstOrDefault(p => p.PropertyId == frozenPropertyId)?.PropertyName;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  uctlPlayerFrozenGroups GetProperty - {ex.StackTrace}");
                propertyName = string.Empty;

            }
            return propertyName;
        }

        private FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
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

    }
}
