using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    /// Interaction logic for uctlConfirmEncoreNumber.xaml
    /// </summary>
    public partial class uctlConfirmEncoreNumber : UserControl
    {
        uctlLinkEncoreAccount_Popup objEncoreAccount;
        ClientManager clientmgr = new ClientManager();
        public uctlConfirmEncoreNumber()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            txtEncoreID.Text = Convert.ToString(Convert.ToInt64(ClientManager.EncoreID));
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                var LinkEncoreAccountCtrl = (uctlLinkEncoreAccount_Popup)GetDescendantFromName(App.Current.MainWindow, "LinkEncoreAccountCtrl");
                LinkEncoreAccountCtrl.txtCardSwipeInput.Focusable = true;
                LinkEncoreAccountCtrl.txtCardSwipeInput.Focus();
                ClientManager.CardID = string.Empty;
                LinkEncoreAccountCtrl.txtCardSwipeInput.Text = string.Empty;
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkEncoreAccount_Popup CloseButton_Click");
            }
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {            
            DataSet result = null;
            if (!string.IsNullOrEmpty(txtEncoreID.Text))
                result = clientmgr.CheckDuplicateEncoreID(Convert.ToString(Convert.ToInt64(txtEncoreID.Text)), ClientManager.AccountDetails.PlayerId, null);

            if (string.IsNullOrEmpty(txtEncoreID.Text))
            {
                txtErrorMsg.Visibility = Visibility.Visible;
                txtErrorMsg.Text = "Please enter Encore ID.";
            }
            else if (txtEncoreID.Text.Length > 12)
            {
                txtErrorMsg.Visibility = Visibility.Visible;
                txtErrorMsg.Text = "Please provide valid encore id";
            }
            else if (result != null && Convert.ToInt32(result.Tables[0].Rows[0]["Result"]) > 0)
            {
                txtErrorMsg.Visibility = Visibility.Visible;
                txtErrorMsg.Text = Convert.ToString(result.Tables[0].Rows[0]["Messages"]);
                txtEncoreID.Text = Convert.ToString(Convert.ToInt64(txtEncoreID.Text));
            }           
            else
            {
                ClientManager.EncoreID = Convert.ToString(Convert.ToInt64(txtEncoreID.Text));
                txtErrorMsg.Visibility = Visibility.Collapsed;
                ClientManager.IsConfirmEncoreID = true;
                UIHelper.RemoveComponent(this.Parent);
                objEncoreAccount = new uctlLinkEncoreAccount_Popup();
                objEncoreAccount.InsertEncoreCard();
            }
        }
        private void OverrideButton_Click(object sender, RoutedEventArgs e)
        {
            txtEncoreID.IsEnabled = true;
            txtEncoreID.Focus();
        }
        private void NumericOnly(System.Object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = IsTextNumeric(e.Text);
        }
        private static bool IsTextNumeric(string str)
        {
            System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("[^0-9]");
            return reg.IsMatch(str);
        }

        public static FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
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
