using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.BO.Filter.Group;
using GroupsAndRewards = ATI.Loyalty.Models.BO.GroupsAndRewards;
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
using ATI.Loyalty.Models.BO.Group;
using Ati.Buckets.Models.Messages;
using ATI.Loyalty.Lite.Client.ViewModel;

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
        private List<GroupModel> ActiveGroups = new List<GroupModel>();
        private const string GroupBenefits = "tx.groupbenefits";

        public uctlPlayerGroups()
        {
            InitializeComponent();

            #region Permissions

            var functionGroupManagement = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "GROUPMANAGEMENT");

            if (functionGroupManagement != null)
            {                
                AddActiveGroupBtn.IsEnabled = true;
            }
            else
            {                
                AddActiveGroupBtn.IsEnabled = false;
            }

            #endregion

            BindPlayerAssociatedGroups();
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

        private void AddActiveGroupBtn_Click(object sender, RoutedEventArgs e)
        {
            PlayerValid playerValidStatus = PlayerInactiveStatus();
            if (!string.IsNullOrEmpty(playerValidStatus.ErrorMessage))
            {
                //TODO : show message
            }
            else
            {
                GroupsSp.Visibility = Visibility.Visible;
                PlayerGroupsSp.Visibility = Visibility.Collapsed;
                ResetGroupsGrid();
                BindUnassignedGroups();
            }
        }

        private void ActiveCheckBox_Click(object sender, RoutedEventArgs e)
        {
            BindPlayerAssociatedGroups();
        }

        private void PlayerGroupDataGrid_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            GroupModel selectedGroup = (GroupModel)this.PlayerGroupDataGrid.ActiveItem;            
            var functionGroupManagement = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "GROUPMANAGEMENT");            
            if(functionGroupManagement != null && selectedGroup.Active)
            {
                DeletePlayerGroupBtn.IsEnabled = true;                
            }
            else
            {
                DeletePlayerGroupBtn.IsEnabled = false;                
            }            
        }

        private void DeletePlayerGroupBtn_Click(object sender, RoutedEventArgs e)
        {
            ConfirmBox.DialogTitleLabel.Text = "PLAYER GROUPS";            
            ConfirmBox.Visibility = Visibility.Visible;
        }              

        #region Group view related       

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            ResetGroupsGrid();            
            BindUnassignedGroups();
        }

        private void ResetGroupsGrid()
        {
            GroupDataGrid.ItemsSource = null;
            GroupDataGrid.PagerSettings.CurrentPageIndex = 1;
        }

        private void BindUnassignedGroups(int top = 1000, int skip = 0, bool isPageChanged = false)
        {
            List<GroupModel> lstPlayersActiveGroups = GetUIPlayerGroups(isActive: true);
            
            var groupMasterIds = lstPlayersActiveGroups?.Select(x => x.GroupMasterID).ToList();

            if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtendDate.Text))
            {
                DateTime startDate = Convert.ToDateTime(txtStartDate.Text);
                DateTime endDate = Convert.ToDateTime(txtendDate.Text);
                if (startDate > endDate)
                {
                    GroupDataGrid.ItemsSource = null;
                    NoGroups.Content = "No active group exist";
                    ClientManager.Message = GlobalConstants.INVALID_DATE_RANGE;
                    ClientManager.Title = "Validation";
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    return;
                }
            }

            if (isPageChanged && ClientManager.allGroup.Count > 0 && top <= ClientManager.allGroup.Count)
            {
                PlayerGroups = ClientManager.allGroup;
            }
            else
            {
                skip = isPageChanged ? ClientManager.allGroup.Count : skip;
                top = isPageChanged && top > ClientManager.allGroup.Count ? top - ClientManager.allGroup.Count : top;

                PlayerGroups = GetUIGroups(top, skip, groupMasterIds);

                if (isPageChanged && PlayerGroups != null && PlayerGroups.Any())
                {
                    ClientManager.allGroup.AddRange(PlayerGroups.Where(x => ClientManager.allGroup.FirstOrDefault(y => y.GroupMasterID == x.GroupMasterID) == null).ToList());
                }
                else if (PlayerGroups != null && PlayerGroups.Any())
                {
                    ClientManager.allGroup = new List<GroupModel>(PlayerGroups);
                }
                else if (!isPageChanged && (PlayerGroups == null || !PlayerGroups.Any()))
                {
                    ClientManager.allGroup = new List<GroupModel>();
                }
                PlayerGroups = ClientManager.allGroup;
            }
            if (PlayerGroups.IsNullOrEmpty())
            {
                GroupDataGrid.ItemsSource = PlayerGroups;
                App.getMessage("NoActOffr");//This message has to be changed
                ClientManager.Message = string.Format(ClientManager.Message, App.DisplayComp.BucketName);
                NoGroups.Content = ClientManager.Message;
            }
            else
            {
                GroupDataGrid.ItemsSource = null;
                GroupDataGrid.ItemsSource = PlayerGroups;
                GroupDataGrid.Visibility = Visibility.Visible;
                NoGroups.Content = "";
            }
        }

        private List<GroupModel> GetUIGroups(int top = 1000, int skip = 0, List<int> groupMasterIds = null)
        {
            List<GroupModel> groups = new List<GroupModel>();
            if (groupMasterIds != null)
            {
                skip = skip + groupMasterIds.Count;
            }
            GroupFilter groupFilter = new GroupFilter()
            {
                Active = this.GetUIStatuses(),
                ContactName = this.GetUIContactName(),
                EndDate = txtendDate.Text,
                GroupName = this.GetUIGroupName(),
                IncludeExpiredGroups = false,
                StartDate = txtStartDate.Text,
                Skip = skip,
                Top = top,
                GroupTypeIDs = this.GetUIGroupTypes(),
                GroupMasterIDs = groupMasterIds?.Count > 1 ? groupMasterIds?.Distinct().ToList() : groupMasterIds,
                IsLandingPage = true
            };
            LoggingManager.WriteDebug($"GetUIGroups :: uc_GroupSearchView :: Get Groups for filter start date {txtStartDate.Text} end date {txtendDate.Text} groupmasterid {groupMasterIds} top {top} skip {skip}");
            var groupsData = clientManager.GetGroups(groupFilter);
            groups = groupsData.Select(x => new GroupModel
            {
                GroupMasterID = x.GroupMasterID,
                Status = x.Active.GetValueOrDefault().ToString(),
                ContactName = x.ContactName,
                EndDate = x.EndDate.GetValueOrDefault().ToString("d", CultureInfo.InvariantCulture),
                StartDate = x.StartDate.GetValueOrDefault().ToString("d", CultureInfo.InvariantCulture),
                GroupName = x.GroupName,
                GroupTypeName = x.GroupTypeName,
                Active = (x.IsGroupAdded.HasValue) ? x.IsGroupAdded.Value : false,
            }).ToList();
            return groups;
        }        

        private List<int> GetUIGroupTypes()
        {            
            var vm = (MultiSelectSearchFiltersVM)this.DataContext;
            List<int> groupTypeIds = vm.GroupTypeViewModel.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0).Select(y => Convert.ToInt32(y.ItemId)).ToList();  
            if(groupTypeIds.Count > 0)
            {
                return groupTypeIds;
            }
            else
            {
                groupTypeIds = vm.GroupTypeViewModel.DropDownItems.Where(x => x.ItemId > 0).Select(y => Convert.ToInt32(y.ItemId)).ToList();
                return groupTypeIds;
            }
        }

        private bool? GetUIStatuses()
        {
            bool? status = null;
            switch (StatusCmbBox.SelectedIndex)
            {
                case 0:
                    {
                        status = null;
                    }
                    break;
                case 1:
                    {
                        status = true;
                    }
                    break;
                case 2:
                    {
                        status = false;
                    }
                    break;
            }
            return status;
        }

        private string GetUIGroupName()
        {
            return (txtGroupName.Text?.Trim().Equals(string.Empty) == true ? null : txtGroupName.Text?.Trim());
        }

        private string GetUIContactName()
        {
            return (txtContactName.Text?.Trim().Equals(string.Empty) == true ? null : txtContactName.Text?.Trim());
        }

        private DateTime? GetUIDate(DatePicker txtDate)
        {
            return (string.IsNullOrWhiteSpace(txtDate.Text)
                || !DateTime.TryParseExact(txtDate.Text, ATI.Loyalty.Models.Constants.DateTimeFormats.MM_dd_yyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime resolvedDate)) ?
                default(Nullable<DateTime>)
                : resolvedDate;
        }

        private void GroupDataGrid_PageIndexChanged(object sender, Infragistics.Controls.Grids.PageChangedEventArgs e)
        {
            int pageCount = 10;
            int pageSize = GroupDataGrid.PagerSettings.PageSize;
            int pageIndex = GroupDataGrid.PagerSettings.CurrentPageIndex;
            int topRecords;

            if (pageIndex % pageCount == 0)
            {
                topRecords = pageIndex * pageSize + 1;
            }
            else if ((pageIndex - pageIndex % pageCount) <= 0)
            {
                topRecords = pageCount * pageSize + 1;
            }
            else
            {
                topRecords = ((pageIndex - pageIndex % pageCount) + pageCount) * pageSize + 1;
            }

            BindUnassignedGroups(topRecords, 0, isPageChanged: true);
        }

        #endregion

        #region Private Methods

        private void BindPlayerAssociatedGroups(bool isResetErrorMessage = true)
        {
            try
            {
                if (isResetErrorMessage)
                {
                    NoGroups.Content = string.Empty;
                }
                PlayerGroupsSp.Visibility = Visibility.Visible;
                GroupsSp.Visibility = Visibility.Collapsed;
                DeletePlayerGroupBtn.IsEnabled = false;
                PlayerGroupDataGrid.ItemsSource = null;
                BindPlayerGroups(isForceLoad: true);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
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
                    Status = isActive ? "Active" : "Inactive",
                    Active = isActive                   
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
                PlayerGroupDataGrid.ItemsSource = PlayerGroups;
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private PlayerValid PlayerInactiveStatus()
        {
            long playerID = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId);
            PlayerValid validResult = clientManager.IsPlayerValid(playerID, string.Empty);
            if(validResult != null)
            {
                PlayerRestriction playerRestriction = clientManager.GetPlayerRestriction(ClientManager.PropertyID, ClientManager.objPlayerSearch.UniversalPlayerId, Restrictions.EnrollInGroup, ClientManager.HasDapOverridePermissionGranted);
                if (playerRestriction != null)
                {
                    validResult.Dap = playerRestriction.IsRestricted;
                    validResult.ErrorMessage = playerRestriction.ExclusionPlan != null && !string.IsNullOrEmpty(playerRestriction.ExclusionPlan.ExclusionPlanName) ? string.Format("Action restricted for patron. Exclusion Plan '{0}' assigned to patron.", playerRestriction.ExclusionPlan.ExclusionPlanName) : string.Empty;
                }

                if (string.IsNullOrEmpty(validResult.ErrorMessage) && (validResult.Deceased || validResult.Merged || validResult.Archived))
                {
                    validResult.ErrorMessage = "Function not allowed due to account status";
                }
            }   
            else
            {
                validResult.ErrorMessage = "Some error occured while fetching account status";
            }
            return validResult;
        }

        #endregion

        #region Confirmation box related

        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            string errorMessage;
            var selectedGroup = ((GroupModel)PlayerGroupDataGrid.ActiveItem);
            DateTime currentPropertyDateTime = clientManager.GetPropertyDateTime(ClientManager.PropertyID);
            bool result = clientManager.DeletePlayerFromGroup(Convert.ToInt32(((GroupModel)PlayerGroupDataGrid.ActiveItem).GroupMasterID), Convert.ToString(ClientManager.objPlayerSearch.UniversalPlayerId), out errorMessage);
            if (Convert.ToDateTime(selectedGroup.StartDate) != null && Convert.ToDateTime(selectedGroup.StartDate) <= currentPropertyDateTime.Date)
            {
                LoggingManager.WriteInfo("Starting process for for sending request for removing group benefits from player");
                GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
                benefitsAssignmentRequest.PropertyID = Convert.ToInt64(ClientManager.PropertyID);
                benefitsAssignmentRequest.CurrentDate = currentPropertyDateTime;
                benefitsAssignmentRequest.UserID = ClientManager.LoggedInUserId;
                benefitsAssignmentRequest.PlayerID = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId.ToString());
                benefitsAssignmentRequest.GroupMasterID = selectedGroup.GroupMasterID;
                benefitsAssignmentRequest.RemoveGroupBenefits = true;
                clientManager.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);                
                LoggingManager.WriteInfo("Finished process for for sending request for removing group benefits from player");
            }
            BindPlayerAssociatedGroups(isResetErrorMessage: false);
        }

        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (ConfirmBox.Visibility == Visibility.Visible)
                {
                    ConfirmBox.UpdateMessageTextBlock.Text = "Are you sure want to remove selected group?";
                    DialogPanel.IsEnabled = false;
                }
                else
                {

                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        #endregion

        private void lbAddPlayerToGroup_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                PlayerValid playerValidStatus = PlayerInactiveStatus();
                if (!string.IsNullOrEmpty(playerValidStatus.ErrorMessage))
                {
                    //TODO : show message
                }
                else
                {
                    DateTime currentPropertyDateTime = clientManager.GetPropertyDateTime(ClientManager.PropertyID);
                    var selectedGroup = ((GroupModel)(this.GroupDataGrid.ActiveItem));
                    var SelectedGroupMasterId = ((GroupModel)(this.GroupDataGrid.ActiveItem)).GroupMasterID;
                    string errorMessage;
                    var patron = new GroupsAndRewards.Patron()
                    {
                        GroupMasterID = SelectedGroupMasterId,
                        UniversalPlayerID = ClientManager.objPlayerSearch.UniversalPlayerId,
                        AddedDTO = currentPropertyDateTime,
                        IsDapOverrideGranted = ClientManager.HasDapOverridePermissionGranted
                    };
                    var patrons = new List<GroupsAndRewards.Patron>() { patron };
                    bool result = clientManager.AddPlayersToGroup(SelectedGroupMasterId, patrons, out errorMessage, GlobalConstants.OasisLoyaltyLiteApp);
                    if (Convert.ToDateTime(selectedGroup.StartDate) != DateTime.MinValue && Convert.ToDateTime(selectedGroup.StartDate) <= currentPropertyDateTime.Date)
                    {
                        LoggingManager.WriteInfo("Starting process for for sending request for assigning group benefits to player");
                        GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
                        benefitsAssignmentRequest.PlayerID = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId.ToString());
                        benefitsAssignmentRequest.PropertyID = Convert.ToInt64(ClientManager.PropertyID);
                        benefitsAssignmentRequest.CurrentDate = currentPropertyDateTime;
                        benefitsAssignmentRequest.UserID = ClientManager.LoggedInUserId;
                        benefitsAssignmentRequest.GroupMasterID = SelectedGroupMasterId;
                        benefitsAssignmentRequest.RemoveGroupBenefits = false;
                        clientManager.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);
                        LoggingManager.WriteInfo("Finished process for sending request for assigning group benefits to player");
                    }
                    ResetGroupsGrid();
                    BindUnassignedGroups();
                }                               
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers UserControl_Loaded -->" + ex.Message);
            }
        }

        private void lbCancelAddToPlayerGroup_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            GroupsSp.Visibility = Visibility.Collapsed;
            PlayerGroupsSp.Visibility = Visibility.Visible;
            BindPlayerAssociatedGroups();
        }        
    }
}
