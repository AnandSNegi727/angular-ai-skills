using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for uctlCompItemSearchGrid.xaml
    /// </summary>
    public partial class uctlCompItemSearchGrid : UserControl
    {
        public uctlCompItemSearchGrid()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            CompItemSearchGrid.ItemsSource = ClientManager.CompItemSearchList;
            if (ClientManager.CompItemSearchList == null || !ClientManager.CompItemSearchList.Any())
                lblMessage.Visibility = Visibility.Visible;
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {

        }

        private void CompItemSearchGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            CompItemSearch _selectedRow = (CompItemSearch)CompItemSearchGrid.ActiveCell.Row.Data;
            if (e.Cell.Column.Key.Equals("CompItemName"))
            {
                if (_selectedRow != null)
                {
                    CompItemSearch compItemSearch = new CompItemSearch();
                    compItemSearch.OutletId = _selectedRow.OutletId;
                    compItemSearch.BucketViewId = _selectedRow.BucketViewId;
                    compItemSearch.PropertyId = _selectedRow.PropertyId;
                    compItemSearch.CompTypeId = _selectedRow.CompTypeId;
                    compItemSearch.CompItemId = _selectedRow.CompItemId;
                    ClientManager.SelectedCompItemSearch = compItemSearch;
                    UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ISSUECOMP);
                }
            }

        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ISSUECOMP);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlCompItemSearchGrid CloseButton_Click -->" + ex.Message);
            }
        }
    }
}
