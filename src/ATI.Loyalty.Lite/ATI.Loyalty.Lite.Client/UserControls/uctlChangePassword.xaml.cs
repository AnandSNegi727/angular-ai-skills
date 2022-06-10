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

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlChangePassword.xaml
    /// </summary>
    public partial class uctlChangePassword : UserControl
    {
        ClientManager clientmanager = new ClientManager();
        public uctlChangePassword()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            DomainNameComboBox.ItemsSource = App.DomainInfoList;
            DomainNameComboBox.DisplayMemberPath = "DomainName";
            DomainNameComboBox.SelectedValuePath = "DomainId";
        }

        private void Cancelbutton_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Hidden;
            ClientManager.IsConfirm = true;
        }

        /// <summary>
        /// Handles the Click event of the ChangePasswordbutton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ChangePasswordbutton_Click(object sender, RoutedEventArgs e)
        {
            lblError.Text = "";
            if (UserIDTextBox.Text == string.Empty)
            {
                lblError.Text = "Enter the  User ID";
            }
            else if (OldPasswordTextBox.Password == string.Empty)
            {
                lblError.Text = "Enter Existing Password";
            }
            else if (EnterNewPasswordTextBox.Password == string.Empty)
            {
                lblError.Text = "Enter New Password";
            }
            else if (EnterNewPasswordAgainTextBox.Password == string.Empty)
            {
                lblError.Text = "Enter New Password Again";
            }
            else if (DomainNameComboBox.SelectedIndex == -1)
            {
                lblError.Text = "Please select the Domain";
            }
            else if (EnterNewPasswordTextBox.Password != EnterNewPasswordAgainTextBox.Password)
            {
                lblError.Text = "New password and confirmation password do not match";
            }
            else if(EnterNewPasswordTextBox.Password == OldPasswordTextBox.Password)
            {
                lblError.Text = "New password should not be same as current password";
            }
            else
            {
                ChangeUserPassword();
            }
        }
        #region Change Password
        private void ChangeUserPassword()
        {
            string message = string.Empty;
            try
            {
                message = clientmanager.ChangePassword(UserIDTextBox.Text.Trim(), OldPasswordTextBox.Password.Trim(), EnterNewPasswordTextBox.Password.Trim(), DomainNameComboBox.Text);
                if (message == "Success")
                {
                    ClientManager.IsConfirm = true;
                    MessageBox.Show("Password changed successfully.");
                    this.Visibility = Visibility.Hidden;
                }
                else
                    lblError.Text = message;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlChangePasswordPopup ChangePasswordbutton_Click: " + ex.Message);
            }
        }
        #endregion

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Hidden;
            ClientManager.IsConfirm = true;
        }
    }
}
