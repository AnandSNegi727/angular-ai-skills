using System;
using System.Collections.Generic;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.MassImporter.Resources;
using MassImporter = ATI.Loyalty.MassImporter;

namespace ATI.Loyalty.BulkUpdateUtility
{
    /// <summary>
    /// Interaction logic for LoginPanel.xaml
    /// </summary>
    public partial class LoginPanel : UserControl
    {   
        private const string DB_CONNECTION_STRING = GlobalConstants.LOYALTY_DB;
        private string errorString = string.Empty;
        public event EventHandler LoginSuccessful;

        public LoginPanel()
        {
            InitializeComponent();
        }

        public void WillShow()
        {
            UserNameTextBox.Text = "";
            UserPasswordBox.Password = "";

            RememberUserIdCheckBox.IsChecked = MassImporter.Properties.Settings.Default.RememberUser;
            if (MassImporter.Properties.Settings.Default.RememberUser)
            {
                UserNameTextBox.Text = MassImporter.Properties.Settings.Default.UserID;
                UserPasswordBox.Focus();
            }
            else
            {
                UserNameTextBox.Focus();
            }

            LoadDomains();

            RememberDomainCheckBox.IsChecked = MassImporter.Properties.Settings.Default.RememberDomain;
            if (MassImporter.Properties.Settings.Default.RememberDomain)
            {
                DomainComboBox.SelectedValue = MassImporter.Properties.Settings.Default.Domain;
            }
        }

        public void WillHide()
        {
            UserPasswordBox.Password = "";
        }

        public void LoadDomains()
        {
            try
            {
                string connString = ConfigurationManager.ConnectionStrings[DB_CONNECTION_STRING].ConnectionString;

                ATI.Loyalty.Common.Authentication.Factory.DomainListFactory domainFactory = new ATI.Loyalty.Common.Authentication.Factory.DomainListFactory(connString);

                var domainList = domainFactory.Get();

                DomainComboBox.ItemsSource = domainList;
                DomainComboBox.DisplayMemberPath = "Name";
                DomainComboBox.SelectedValuePath = "Name";

                if (domainList.Count > 0)
                {
                    DomainComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// Handles the Click event of the SignInButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void SignInButton_Click(object sender, RoutedEventArgs e)
        {
            string userId = UserNameTextBox.Text;
            string password = UserPasswordBox.Password;
            string domain = DomainComboBox.SelectedValue as string;

            bool loginSuccess = false;

            if (!String.IsNullOrWhiteSpace(userId) && !String.IsNullOrWhiteSpace(password) && !String.IsNullOrWhiteSpace(domain))
            {
                using (OverrideCursor cursor = new OverrideCursor(Cursors.Wait))
                {
                    string groupList;
                    long defaultPropertyID;
                    bool isRestrictedTransaction;
                    loginSuccess = AuthenticationDAL.AuthorizeUser(userId, password, domain, out groupList, out defaultPropertyID, out isRestrictedTransaction);

                    if (loginSuccess)
                    {
                        //Save Settings
                        MassImporter.Properties.Settings.Default.Domain = DomainComboBox.SelectedValue as string;
                        MassImporter.Properties.Settings.Default.UserID = UserNameTextBox.Text;
                        MassImporter.Properties.Settings.Default.RememberUser = RememberUserIdCheckBox.IsChecked.Value;
                        MassImporter.Properties.Settings.Default.RememberDomain = RememberDomainCheckBox.IsChecked.Value;

                        MassImporter.Properties.Settings.Default.Save();
                        App.UserDefaultPropId = defaultPropertyID;
                        App.IsRestrictTransaction = isRestrictedTransaction;
                        App.ADGroups = groupList;

                        if (LoginSuccessful != null)
                        {
                            BulkUpdateDAL.usp_UC_L_OverrideLog_LoginResult(userId, "Successful", (int)App.UserDefaultPropId);

                            App.CurrentUserID = userId;
                            App.CurrentDomain = domain;
                            LoginSuccessful(this, new EventArgs());
                        }

                        AddUpdateUserLogin(domain, userId);
                        UserLoginDataStore userlogin = GetUserLogin(domain, userId);
                        if (userlogin != null && userlogin.UserId > 0)
                        {
                            App.UserIdForApi = userlogin.UserId;
                        }
                    }
                }
            }

            if (!loginSuccess)
            {
                BulkUpdateDAL.usp_UC_L_OverrideLog_LoginResult(userId, "Failed", 0);
                errorString = Resource.INVALIDLOGINTRYAGAIN;
                LoggingManager.WriteError(errorString);
                MessageBox.Show(errorString);
            }
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                SignInButton_Click(this, new RoutedEventArgs());
            }
        }

        private void AddUpdateUserLogin(string domain, string userName)
        {
            try
            {
                IUserLoginDAL userLoginDAL = new UserLoginDAL(DB_CONNECTION_STRING);
                List<UserLoginDataStore> userLogins = new List<UserLoginDataStore>();
                UserLoginDataStore userLogin = new UserLoginDataStore();
                userLogin.Domain = domain;
                userLogin.UserName = userName;
                userLogins.Add(userLogin);
                userLoginDAL.AddUpdateUserLogin(userLogins);
            }
            catch (Exception ex)
            {
                errorString = Resource.FAILTOLOGIN;
                LoggingManager.WriteError($"{errorString} due to following error : {ex.ToString()}");
                MessageBox.Show(errorString);
            }
        }

        private UserLoginDataStore GetUserLogin(string domain, string userName)
        {
            UserLoginDataStore userLogin = new UserLoginDataStore();
            try
            {
                IUserLoginDAL userLoginDAL = new UserLoginDAL(DB_CONNECTION_STRING);
                userLogin = userLoginDAL.GetLoginDetails(domain, userName);
            }
            catch (Exception)
            {
                MessageBox.Show(Resource.FAILTOGETUSERDETAILS);
            }
            return userLogin;
        }
    }

    public class OverrideCursor : IDisposable
    {

        public OverrideCursor(Cursor changeToCursor)
        {
            Mouse.OverrideCursor = changeToCursor;
        }

        #region IDisposable Members

        public void Dispose()
        {
            Mouse.OverrideCursor = null;
        }

        #endregion
    }
}
