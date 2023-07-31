using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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
    /// Interaction logic for uctlPlayerGroups.xaml
    /// </summary>
    public partial class uctlPlayerGroups : UserControl
    {
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager clientManager = new ClientManager();

        private List<PlayerGroupParticipationFlags> _participationFlags = new List<PlayerGroupParticipationFlags>();

        private List<GroupModel> PlayerGroups = new List<GroupModel>();        

        public uctlPlayerGroups()
        {
            InitializeComponent();
            BindPlayerAssociatedGroups();
        }

        private void BindPlayerAssociatedGroups(bool isResetErrorMessage = true)
        {
            try
            {
                if (isResetErrorMessage)
                {
                    //lblRemoveErrorMessage.Text = string.Empty;
                }
                //pnlPlayerGroup.Visible = true;
                //pnlGroups.Visible = false;
                //btnRemovePlayerGroup.Enabled = false;
                ClearDataSource();               
                BindPlayerGroups(isForceLoad: true);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        public void ClearDataSource()
        {
            PlayerGroupDataGrid.ItemsSource = null;            
        }        

        private List<GroupModel> GetUIPlayerGroups(bool isActive)
        {            
            var lstPlayerGroups = new List<PlayerGroupParticipationFlags>();
            var lstGroupModel = new List<GroupModel>();

            long PlayerID = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId);
            DateTime todaysDate = DateTime.Now;
            DateTime.TryParseExact(todaysDate.ToString(GlobalConstants.MM_DD_YYYY_DateFormat), GlobalConstants.MM_DD_YYYY_DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out todaysDate);
            lstPlayerGroups = clientManager.GetPlayerGroupParticipationFlags(PlayerID, DateTime.Now.Date, active: isActive);            

            if (lstPlayerGroups != null && lstPlayerGroups.Count > 0)
            {
                lstGroupModel = lstPlayerGroups.Select(x => new GroupModel
                {
                    GroupMasterID = x.GroupMasterID,
                    GroupName = x.GroupName,
                    GroupTypeName = x.GroupTypeName,
                    StartDate = x.StartDate.ToString("d", CultureInfo.InvariantCulture),
                    EndDate = x.EndDate.ToString("d", CultureInfo.InvariantCulture),
                    Status = isActive ? "Active" : "Inactive"
                }).ToList();
            }
            return lstGroupModel?.OrderBy(t => t.GroupName).ToList();
        }

        private void BindPlayerGroups(bool isForceLoad)
        {
            try
            {
                if (isForceLoad || PlayerGroups?.Count == 0)
                {
                    var playerGroups = this.GetUIPlayerGroups(isActive: ActiveCheckBox.IsChecked ?? false);
                    if (playerGroups != null)
                    {
                        PlayerGroups = playerGroups;
                    }
                }
                BindCustomGrid(PlayerGroups);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void BindCustomGrid(List<GroupModel> data)
        {
            PlayerGroupDataGrid.ItemsSource = data;            
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {                
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in uctlPlayerGroups CloseButton_Click -->" + ex.Message);
            }
        }

        private void ActiveCheckBox_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void AddActiveGroupBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ActiveCheckBox_Click(object sender, RoutedEventArgs e)
        {
            BindPlayerAssociatedGroups();
        }

        private void PlayerGroupDataGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {

        }

        private void DeletePlayerGroupBtn_Click(object sender, RoutedEventArgs e)
        {
            string errorMessage;
            bool result = clientManager.DeletePlayerFromGroup(Convert.ToInt32(((GroupModel)PlayerGroupDataGrid.ActiveItem).GroupMasterID), Convert.ToString(ClientManager.objPlayerSearch.UniversalPlayerId), out errorMessage);
            //ShowActionMessage(isAdd: false, result: result, message: errorMessage);
            //ScriptManager.RegisterStartupScript(this.Page, GetType(), "ManagePlayerGroups", "HideWarningModalPatron();", true);
            BindPlayerAssociatedGroups(isResetErrorMessage: false);
        }

        private void PlayerGroupDataGrid_SelectedRowsCollectionChanged(object sender, Infragistics.Controls.Grids.SelectionCollectionChangedEventArgs<Infragistics.Controls.Grids.SelectedRowsCollection> e)
        {

        }
    }
}
