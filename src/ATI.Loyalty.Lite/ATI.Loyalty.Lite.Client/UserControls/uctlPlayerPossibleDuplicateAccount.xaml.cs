using System;
using System.Collections.Generic;
using System.Data;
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
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerPossibleDuplicateAccount.xaml
    /// </summary>
    public partial class uctlPlayerPossibleDuplicateAccount : UserControl
    {
        ClientManager clientmanger = new ClientManager();
        private uctlPlayerPossibleDuplicateAccount Self;
        public uctlPlayerPossibleDuplicateAccount()
        {
            Self = this;
            InitializeComponent();
        }

        private void CloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPossibleDuplicateAccount CloseButton_Click -->" + ex.Message);
            }
        }

        private void PossibleDuplicateAccount_OnCellClicked(object sender, CellClickedEventArgs e)
        {
            try
            {
                var cell = e.Cell as Infragistics.Controls.Grids.Cell;
                var playerId = cell.Row.Data as PlayerDuplicateAccount;
                App.UniversalId = playerId.AccountNumber;
                if (cell.Row.Level == 0 && cell.Column.Key == "AccountNumber")
                {
                    ViewPatronAccount.BindPlayerDetails(playerId.PlayerID);
                    App.PlayerID = playerId.PlayerID;
                    UIHelper.LoadComponent(this.Parent, UIHelper.ViewPatronAccount);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPossibleDuplicateAccount PossibleDuplicateAccount_OnCellClicked -->" + ex.Message);
            }
        }

        private void UctlPlayerPossibleDuplicateAccount_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClientManager.duplicateAccountList != null && ClientManager.duplicateAccountList.Count > 0)
                {                   
                    PossibleDuplicateAccount.ItemsSource = ClientManager.duplicateAccountList;                  
                }               
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPossibleDuplicateAccount BindDuplicateAccountGrid -->" + ex.Message);
            }
        }
        public void BindDuplicateAccountGrid(string firstName, string lastName, DateTime? birthDate, string gender, string city, string state, string add)
        {
            try
            {
                if (ClientManager.duplicateAccountList != null && ClientManager.duplicateAccountList.Count > 0)
                {
                    PossibleDuplicateAccount.PagerSettings.CurrentPageIndex = 1;
                    PossibleDuplicateAccount.ItemsSource = ClientManager.duplicateAccountList;                    
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPossibleDuplicateAccount BindDuplicateAccountGrid -->" + ex.Message);
            }

        }

        private void LblOk_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;

                if (ClientManager.IsEnrollClicked && ((uctlEnrollPlayer)((Grid)Self.Parent).Parent).IsContactVerificationEnabled()) return;
                
                ((uctlEnrollPlayer)((Grid)Self.Parent).Parent).IgnoreAndSave();                               
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPossibleDuplicateAccount LblOk_OnMouseLeftButtonUp -->" + ex.Message);
            }
        }

        private void LblClose_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (!String.IsNullOrEmpty(App.UniversalId))
                {
                    ClientManager.CurrentLoadControl = UIHelper.PossibleDuplicateAccount;
                    UIHelper.LoadComponent(this.Parent, UIHelper.CancelEnrollPlayerPopup);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPossibleDuplicateAccount LblOk_OnMouseLeftButtonUp -->" + ex.Message);
            }
        }
    }
}
