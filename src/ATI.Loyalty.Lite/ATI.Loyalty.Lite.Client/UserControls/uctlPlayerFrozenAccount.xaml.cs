using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System.Data;
using ATI.Loyalty.Lite.Entity;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared.Entity;
using System.Linq;
using ATI.Loyalty.Common.Shared.WPFCommonSupport.Models;
using System.ComponentModel;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerFrozenAccount.xaml
    /// </summary>
    public partial class uctlPlayerFrozenAccount : UserControl
    {
        #region Constants
        private const string UNFREEZE_ACCOUNT = "SC_UNFREEZEACCOUNT";
        #endregion
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager clientManager = new ClientManager();
        List<PlayerFrozenBucket> PlayerFrozenBuckets = new List<PlayerFrozenBucket>();

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlPlayerFrozenAccount"/> class.
        /// </summary>
        public uctlPlayerFrozenAccount()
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerFrozenAccount CloseButton_Click");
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
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerFrozenAccount.xaml loaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerFrozenAccount UserControl_Loaded");
            }

        }

        /// <summary>
        /// Binds the grid.
        /// </summary>
        private void BindGrid()
        {
            PlayerUnFrozenAccountXamGrid.ItemsSource = null;
            PlayerFrozenBuckets = new List<PlayerFrozenBucket>();
            if (ClientManager.FrozenBuckets != null && ClientManager.FrozenBuckets.Count > 0)
            {
                ClientManager.FrozenBuckets?.ForEach(fb =>
                {
                    var bucketView = ClientManager.AllBucketViews?.FirstOrDefault(f => f.Id.Equals(fb.BucketViewID));
                    if (bucketView != null)
                    {
                        var item = new PlayerFrozenBucket()
                        {
                            BucketViewId = fb.BucketViewID,
                            BucketViewName = bucketView.DisplayName,
                            FrozenPropertyId = fb.FrozenPropertyID,
                            FrozenDateTime = GetDateTime(fb.FrozenDTO, TimeZoneInfo.Local),
                            FrozenDTO = fb.FrozenDTO,
                            Property = GetProperty(fb.FrozenPropertyID)
                        };
                        item.PropertyChanged += Item_PropertyChanged;
                        PlayerFrozenBuckets.Add(item);
                    }
                });

                PlayerUnFrozenAccountXamGrid.ItemsSource = PlayerFrozenBuckets;
                PlayerUnFrozenAccountXamGrid.Rows[0].IsSelected = true;
                //btnUnfrozen.IsEnabled = true;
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
                if (PlayerFrozenBuckets.Any(p => p.IsSelected) && isUnfrozenEnabled)
                {
                    btnUnfrozen.Visibility = Visibility.Visible;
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
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerFrozenAccount.xaml Unloaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerFrozenAccount UserControl_Unloaded");
            }
        }

        /// <summary>
        /// Handles the Click event of the btnUnfrozen control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnUnfrozen_Click(object sender, RoutedEventArgs e)
        {
            clientManager.UnFreezePlayerFrozenBuckets(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), PlayerFrozenBuckets);
            BindGrid();
            btnUnfrozen.Visibility = Visibility.Collapsed;
            MessageBox.Show("Bucket unfrozen.");
        }

        private void CheckBox_SelectAll(object sender, RoutedEventArgs e)
        {
            var cb = e.Source as CheckBox;
            foreach (var row in PlayerUnFrozenAccountXamGrid.Rows)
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
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  uctlPlayerFrozenAccount GetProperty - {ex.StackTrace}");
                propertyName = string.Empty;

            }
            return propertyName;
        }

    }
}
