using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlViewPatronAccount.xaml
    /// </summary>
    public partial class uctlViewPatronAccount : UserControl
    {
        ClientManager clientManager = new ClientManager();
        public uctlViewPatronAccount()
        {
            InitializeComponent();
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {

        }

        public void BindPlayerDetails(long playerID)
        {
            if (playerID > 0)
            {
                string decryptionKey = ClientManager.EncryptionKey;
                DataSet ds = clientManager.GetDuplicateAccountDetail(playerID);
                if (ds.HasData() && ds.Tables[0].Rows.Count > 0)
                {
                    txtAccount.Text = DBUtil.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.UNIVERSAL_PLAYER_ID], string.Empty);
                    txtName.Text = DBUtil.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.PLAYER_NAME], string.Empty);

                    if (ds.Tables[0].Rows[0][GlobalConstants.BIRTHDATE] != null && Convert.ToString(ds.Tables[0].Rows[0][GlobalConstants.BIRTHDATE]) != "")
                        txtDob.Text = DBUtil.Parse<DateTime>(ds.Tables[0].Rows[0][GlobalConstants.BIRTHDATE]).ToString(GlobalConstants.MM_DD_YYYY_DateFormat);

                    txtGender.Text = DBUtil.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.GENDER], string.Empty);

                    string IdentificationType = string.Format("{0}{1}{2}", DBUtil.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.IDENTIFICATION_TYPE], string.Empty),
                        (string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0][GlobalConstants.IDENTIFICATION_TYPE])) ? "" : " - "),
                        EncryptionUtil.Decrypt(Convert.ToString(ds.Tables[0].Rows[0][GlobalConstants.ID_NUMBER]), decryptionKey));

                    txtIdentificationType.Text = IdentificationType;
                    txtAddressType.Text = DBUtil.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.ADDRESS], string.Empty);
                    txtTierLevel.Text = DBUtil.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.TIER_NAME], string.Empty);
                    txtTelephoneType.Text = DBUtil.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.TELEPHONE], string.Empty);
                    txtEmailType.Text = DBUtil.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.EMAIL], string.Empty);
                    txtSocialtype.Text = DBUtil.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.SOCIAL_NETWORK], string.Empty);
                    txtSmsType.Text = DBUtil.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.SMS], string.Empty);
                    txtStatus.Text = CommonMethods.GetAccountStatusString(ds.Tables[0].Rows[0]);
                }
            }
        }

        private void LblOk_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                UIHelper.RemoveCommentComponent(this.Parent);
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlViewPatronAccount LblOk_OnMouseLeftButtonUp");
            }

        }

        private void LblClose_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (!String.IsNullOrEmpty(App.UniversalId))
                {
                    ClientManager.CurrentLoadControl = UIHelper.ViewPatronAccount;
                    UIHelper.LoadComponent(this.Parent, UIHelper.CancelEnrollPlayerPopup);
                }
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlViewPatronAccount LblClose_OnMouseLeftButtonUp");
            }
        }

        private void UctlViewPatronAccount_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BindPlayerDetails(App.PlayerID);
                if (this.Visibility == Visibility.Visible)
                {
                    ((uctlEnrollPlayer)((Grid)this.Parent).Parent).DialogPanel.Visibility = Visibility.Hidden;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (this.Visibility != Visibility.Visible)
            {
                ((uctlEnrollPlayer)((Grid)this.Parent).Parent).DialogPanel.Visibility = Visibility.Visible;
            }
        }
    }
}
