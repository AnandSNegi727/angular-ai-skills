using ATI.Loyalty.Lite.Client.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;


namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlFlagPlayerTR.xaml
    /// </summary>
    public partial class uctlFlagPlayerTR : UserControl
    {
        ClientManager clientmanger = new ClientManager();
        private Dictionary<int, string> tempList = new Dictionary<int, string>();
        private Dictionary<int, string> PatrontoEventEntity = new Dictionary<int, string>();
        public Dictionary<int, string> PatrontoEventList
        {
            get { return PatrontoEventEntity != null ? (Dictionary<int, string>)PatrontoEventEntity : new Dictionary<int, string>(); }
            set { PatrontoEventEntity = value; }
        }
        public uctlFlagPlayerTR()
        {
            InitializeComponent();

        }

        private void BindData()
        {
            int lastKey = 1;

            var lstGuestList = clientmanger.GetScheduledToursByPlayerId(ClientManager.AccountDetails.PlayerId);
            stkpnlUniversalId.Children.Clear();
            foreach (var guest in lstGuestList)
            {
                var userContAdd = new TransportDetail();
                tempList = PatrontoEventList;
                tempList[lastKey] = "TransportDetail" + lastKey;
                PatrontoEventList = tempList;
                userContAdd.Name = PatrontoEventList[lastKey];
                userContAdd.BindGuest(guest);
                stkpnlUniversalId.Children.Add(userContAdd);
                lastKey++;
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

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            BindData();
        }
    }
}
