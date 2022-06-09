using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System.Data;
using ATI.Loyalty.Lite.Entity;
using System.Collections.Generic;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPropertyDapPlans.xaml
    /// </summary>
    public partial class uctlPropertyDapPlans : UserControl
    {
        ClientManager clientManager = new ClientManager();        

        public uctlPropertyDapPlans()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPropertyDAPPlans CloseButton_Click");
            }

        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BindGrid();
                ClientManager.logEvent(LogLevel.INFO, "uctlPropertyDAPPlans.xaml loaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPropertyDAPPlans UserControl_Loaded");
            }

        }

        private void BindGrid()
        {
            List<PropertyDAPPlayerPlans> propertDAPPlanList = new List<PropertyDAPPlayerPlans>();
            long playerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId);
            propertDAPPlanList = clientManager.GetPropertyDAPbyPlayerID(playerId);
            if (propertDAPPlanList != null && propertDAPPlanList.Count > 0)
            {
                PropertyDAPPlansXamGrid.ItemsSource = propertDAPPlanList;
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlPropertyDAPPlans.xaml Unloaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPropertyDAPPlans UserControl_Unloaded");
            }

        }
    }
}
