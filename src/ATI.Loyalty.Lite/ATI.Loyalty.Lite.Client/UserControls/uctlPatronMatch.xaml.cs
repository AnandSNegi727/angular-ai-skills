using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.Manager;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPatronMatch.xaml
    /// </summary>
    public partial class uctlPatronMatch : UserControl
    {
        ClientManager clientManager = new ClientManager();
        public uctlPatronMatch()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            UIHelper.RemoveComponent(this.Parent);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            //List<PlayerSearch> Searchlist = new List<PlayerSearch>();
            //Searchlist.Add(new PlayerSearch() { City = "Tvm", DateOfBirth = DateTime.Now.Date, FirstName = "varun", HasDAPPlan = true, IsPlayerMerged = true, LastName = "Satish", MiddleName = "", PlayerId = "100", PropertyName = "Tvm", State = "tvm", StateCode = "10", TierName = "Tyre", UniversalPlayerId = "100" });
            //PatronMatchxamGrid.ItemsSource = Searchlist.ToList();
            //PatronMatchxamGrid.ItemsSource = ClientManager.PlayerSearchList;
        }
    }
}
