using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlIdExpiredPopup.xaml
    /// </summary>
    public partial class uctlIdExpiredPopup : UserControl
    {
        public uctlIdExpiredPopup()
        {
            InitializeComponent();

            ClientManager _manager = new ClientManager();
            ADGroupFunctions SC_DapOverride = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_DAPOVERRIDE");
            ADGroupFunctions SC_DapPropOverride = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "DAPPROPOVERRIDE");
            long playerID = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId);
            List<PropertyDAPPlayerPlans> propertyExclusion = _manager.GetPropertyDAPbyPlayerID(playerID);
            bool isPropertyExcluded = propertyExclusion.Any(row => row.PropertyID == ClientManager.PropertyID);
            string exclusionPlanName;
            if (UIHelper.IsRestrictedAction(Restrictions.EditPatronData, out exclusionPlanName) || ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId) || ClientManager.objPlayerSearch.IsPlayerMerged)
            {
                lblEdit.Visibility = Visibility.Collapsed;
            }
            else
            {
                lblEdit.Visibility = Visibility.Visible;
            }
        }

        private void LblIgnore_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIdExpiredPopup LblIgnore_OnMouseLeftButtonUp -->" + ex.Message);
            }
        }

        private void LblEdit_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                ClientManager.EnrollmentMode = "edit";
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.EnrollPlayer);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIdExpiredPopup LblEdit_OnMouseLeftButtonUp -->" + ex.Message);
            }
        }

        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlIdExpiredPopup CloseButton_OnClick -->" + ex.Message);
            }
        }

        private void UctlIdExpiredPopup_OnLoaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
