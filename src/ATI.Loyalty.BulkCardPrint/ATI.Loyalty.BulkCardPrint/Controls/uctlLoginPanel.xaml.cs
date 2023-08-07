using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Configuration;
using BulkCardPrint.DAL;
using System.Data;
using BulkCardPrint.Common;
using BulkCardPrint.Entities;
using System.Collections.Generic;
using System.Net;
using ATI.Loyalty.Common.Shared;

namespace BulkCardPrint.Controls
{
    /// <summary>
    /// Interaction logic for uctlLoginPanel.xaml
    /// </summary>
    public partial class uctlLoginPanel : UserControl
    {
        /// <summary>
        /// The invalid message
        /// </summary>
        private string _invalidMessage = null;

        /// <summary>
        /// The host name
        /// </summary>
        string HostName = string.Empty;
        /// <summary>
        /// The ip address
        /// </summary>
        string IpAddress = string.Empty;
        /// <summary>
        /// The failed
        /// </summary>
        private const string FAILED = "Failed";
        /// <summary>
        /// The successfull
        /// </summary>
        private const string SUCCESSFUL = "Successful";
        /// <summary>
        /// The bulkcardprint
        /// </summary>
        private const string BULKCARDPRINT = "Bulk Card Print";
        /// <summary>
        /// The filter
        /// </summary>
        private const string FILTER = "DefaultFlag = 1";
        /// <summary>
        /// The propertyid
        /// </summary>
        private const string PROPERTYID = "PropertyID";
        /// <summary>
        /// The signin button click
        /// </summary>
        private const string SIGNIN_BUTTON_CLICK = "SignInButton_Click";
        /// <summary>
        /// The utclloginpanel
        /// </summary>
        private const string UTCLLOGINPANEL = "BulkCardPrint.uctlLoginPanel";

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlLoginPanel"/> class.
        /// </summary>
        public uctlLoginPanel()
        {
            InitializeComponent();

            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }

            Loaded += uctlLoginPanel_Loaded;
        }

        /// <summary>
        /// Handles the Loaded event of the uctlLoginPanel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void uctlLoginPanel_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if(App.IsConnectionStringFetched)
                {
                    HostName = Dns.GetHostName();
                    IpAddress = Dns.GetHostEntry(HostName).AddressList[0].ToString();
                    LoadDomains();
                    txtUserName.Focus();
                }
               
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("uctlLoginPanel_Loaded", UTCLLOGINPANEL, ex.Message);
            }
        }

        /// <summary>
        /// Loads the domains.
        /// </summary>
        private void LoadDomains()
        {
            try
            {
                string connString = ConfigurationManager.ConnectionStrings["LoyaltyDB"].ConnectionString;
                var domainFactory = new ATI.Loyalty.Common.Authentication.Factory.DomainListFactory(connString);
                var domainList = domainFactory.Get();
                if (domainList.Count > 0)
                {
                    var domains = domainList.Select(d => new Domain
                    {
                        Id = d.ID,
                        Name = d.Name,
                    }).ToList();
                    lstDomain.ItemsSource = domains;
                    lstDomain.DisplayMemberPath = "Name";
                    lstDomain.SelectedValuePath = "Id";

                    if (domains.Count > 0)
                    {
                        lstDomain.SelectedIndex = 0;
                    }
                }
                else
                {
                    ControlRedirect.ShowMessage("Database connectivity problem (server failed to communicate. Try again later)");
                    SignInButton.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadDomains", UTCLLOGINPANEL, ex.Message);
            }
        }

        /// <summary>
        /// Validates this instance.
        /// </summary>
        /// <returns></returns>
        private bool Validate()
        {
            //Fields all filled out
            if (String.IsNullOrWhiteSpace(txtUserName.Text))
            {
                _invalidMessage = "Username required.";
                return false;
            }

            if (String.IsNullOrWhiteSpace(txtPassword.Password))
            {
                _invalidMessage = "Password required.";
                return false;
            }

            if (lstDomain.SelectedItem == null)
            {
                _invalidMessage = "Select domain";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Handles the Click event of the SignInButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void SignInButton_Click(object sender, RoutedEventArgs e)
        {
            if (Validate())
            {
                string userId = txtUserName.Text;
                string password = txtPassword.Password;
                string domain = ((Domain)lstDomain.SelectedItem).Name;
                AuthorizationUser loginSuccess = new AuthorizationUser();

                if (!String.IsNullOrWhiteSpace(userId) && !String.IsNullOrWhiteSpace(password) &&
                    !String.IsNullOrWhiteSpace(domain))
                {
                    using (new OverrideCursor(Cursors.Wait))
                    {
                        string groupList;
                        List<string> permissions;

                       loginSuccess = AuthenticationDAL.AuthorizeUser(userId, password, domain, out groupList,
                            out permissions);

                        if (loginSuccess.IsValid)
                        {
                            //get user default property id from ad group list
                            try
                            {
                                AuthenticationDAL authenticationDal = new AuthenticationDAL();
                                UserLoginDataStore userLogin = authenticationDal.GetUserLoginDetail(domain, userId);
                                if (userLogin != null && userLogin.UserId > 0)
                                {
                                    App.SessionUserId = userLogin.UserId;
                                }

                                App.AdGroupList = groupList;

                                DataSet dsProperty = AuthenticationDAL.ADGroupUserPropertyAccess(groupList);

                                DataView dv = dsProperty.Tables[0].DefaultView;
                                dv.RowFilter = FILTER;

                                App.AssociatedPropertyIDs = String.Join(",", dsProperty.Tables[0].AsEnumerable().Select(row => row.Field<int>(PROPERTYID)));

                                App.UserDefaultPropId =
                                    Convert.ToInt64(dv.Table.Rows.Count > 0 ? dv[0][0] : dsProperty.Tables[0].Rows[0][0]);

                                App.StatesList = StateDAL.Get();
                            }
                            catch (Exception ex)
                            {
                                ErrorLoggerDAL.ErrorLog(SIGNIN_BUTTON_CLICK, UTCLLOGINPANEL,ex.Message);
                            }

                            AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult(txtUserName.Text, BULKCARDPRINT, SUCCESSFUL, App.UserDefaultPropId, IpAddress);
                            App.Permissions = permissions;
                            App.CurrentUserId = userId;
                            App.CurrentDomain = domain;
                            App.IpAddress = IpAddress;
                            ControlRedirect.Redirect(this, Constants.UcHome);
                        }
                    }
                }
                if (!loginSuccess.IsValid)
                {
                    if(loginSuccess.Message== Constants.InvalidPermission)
                    {
                        ControlRedirect.ShowMessage(Constants.InvalidPermission);
                    }
                    else
                    {
                        ControlRedirect.ShowMessage(Constants.InvalidLogin);
                    }
                    AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult(txtUserName.Text, BULKCARDPRINT, FAILED, 0, IpAddress);
                }
            }
            else
            {
                ControlRedirect.ShowMessage(_invalidMessage);
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.IDisposable" />
    public class OverrideCursor : IDisposable
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="OverrideCursor"/> class.
        /// </summary>
        /// <param name="changeToCursor">The change to cursor.</param>
        public OverrideCursor(Cursor changeToCursor)
        {
            Mouse.OverrideCursor = changeToCursor;
        }

        #region IDisposable Members

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Mouse.OverrideCursor = null;
        }

        #endregion
    }
}
