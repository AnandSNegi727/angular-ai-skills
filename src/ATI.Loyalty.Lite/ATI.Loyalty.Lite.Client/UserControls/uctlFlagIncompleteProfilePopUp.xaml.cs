using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlFlagsPopUp.xaml
    /// </summary>
    public partial class uctlFlafIncompleteProfilePopUp : UserControl
    {
        public uctlFlafIncompleteProfilePopUp()
        {
            InitializeComponent();

        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            List<IncompleteProfileFlags> _objIncompleteFlags;
            try
            {
                long PlayerID = ClientManager.AccountDetails.PlayerId;
                _objIncompleteFlags = ClientManager.GetIncompleteProfileFlags(PlayerID);
                if (_objIncompleteFlags[0].BadEmailAddress == false)
                {
                    lblBadEmail.Visibility = Visibility.Collapsed;
                }
                if (_objIncompleteFlags[0].BadPhysicalAddress == false)
                {
                    lblBadPhysical.Visibility = Visibility.Collapsed;
                }
                if (_objIncompleteFlags[0].BadSMS == false)
                {
                    lblBadSMS.Visibility = Visibility.Collapsed;
                }
                if (_objIncompleteFlags[0].BadSocialNetwork == false)
                {
                    lblBadSocial.Visibility = Visibility.Collapsed;
                }
                if (_objIncompleteFlags[0].BadTelephoneNumber == false)
                {
                    lblBadTelephone.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in UserControl_Loaded -->" + ex.Message);
            }
        }

        private void brnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlafIncompleteProfilePopUp brnCancel_Click -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlafIncompleteProfilePopUp CloseButton_Click -->" + ex.Message);
            }
        }

        private void TxtBlockOpenContactInfo_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
        }
    }
}
