using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlAddPlayerPromotion.xaml
    /// </summary>
    public partial class uctlAddPlayerPromotion : UserControl
    {
        public uctlAddPlayerPromotion()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (App.HurdleTypesList != null)
                {
                    cmbHurdleTypes.ItemsSource = App.HurdleTypesList;
                    cmbHurdleTypes.DisplayMemberPath = "HurdleTypeName";
                    cmbHurdleTypes.SelectedValuePath = "HurdleTypeId";
                }

                if (ClientManager.AccountDetails != null)
                {
                    this.txtPlayerID.Text = ClientManager.AccountDetails.UniversalId;

                    this.DialogTitleLabel.Text = "Invitation List Details for " + ClientManager.AccountDetails.PlayerName + " - " + ClientManager.AccountDetails.UniversalId;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in UserControl_Loaded -->" + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion CloseButton_Click -->" + ex.Message);
            }
        }
    }
}
