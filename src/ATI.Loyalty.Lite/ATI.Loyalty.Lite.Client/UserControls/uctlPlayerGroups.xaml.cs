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
using Ati.Buckets.Models.Enums;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerGroups.xaml
    /// </summary>
    public partial class uctlPlayerGroups : UserControl
    {
        #region Variables, Properties & Objects
        private const string GroupBenefits = "tx.groupbenefits";
        private const string VALIDATION = "Validation";
        private const string WARNING = "Warning!";
        private const string PLAYER_GROUPS = "PLAYER GROUPS";
        private const string NO_ACTIVE_GROUP_EXIST = "No Groups found.";
        private const string NO_PLAYER_GROUP_FOUND = "No Player Groups found.";
        private const int PageVisible = 5;
        private const int PageSize = 10;
        ClientManager clientManager = new ClientManager();
        private List<GroupModel> PlayerGroups = new List<GroupModel>();
        #endregion

        public uctlPlayerGroups()
        {
            InitializeComponent();

            #region Permissions

            var functionGroupManagement = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADDPLAYERTOGROUP");

            if (functionGroupManagement != null)
            {
                AddActiveGroupBtn.Visibility = Visibility.Visible;
            }
            else
            {
                AddActiveGroupBtn.Visibility = Visibility.Collapsed;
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

        #region Private Methods

        private PlayerValid PlayerInactiveStatus()
        {
            long playerID = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId);
            PlayerValid validResult = clientManager.IsPlayerValid(playerID, string.Empty);
            if (validResult != null)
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
                validResult = new PlayerValid
                {
                    ErrorMessage = "Some error occured while fetching account status"
                };
            }
            return validResult;
        }

        private void ShowMessage(bool isAdd = true, bool isSuccess = true, string msg = "")
        {
            if (isAdd)
            {
                lblAddErrorMessage.Content = msg;
            }
            else
            {
                lblRemoveErrorMessage.Content = msg;
            }
        }

        private void ShowActionMessage(bool isAdd = true, bool result = true, string message = "")
        {
            if (!string.IsNullOrEmpty(message))
            {
                ShowMessage(isAdd: isAdd, isSuccess: false, msg: message);
                return;
            }
            if (isAdd)
            {
                if (result)
                {
                    lblAddErrorMessage.Foreground = Brushes.Green;
                    ShowMessage(isAdd: true, isSuccess: true, msg: "Player added successfully in Group.");
                }
                else
                {
                    lblAddErrorMessage.Foreground = Brushes.Red;
                    ShowMessage(isAdd: true, isSuccess: false, msg: "An error occured while adding player in Group.");
                }
            }
            else
            {
                if (result)
                {
                    lblRemoveErrorMessage.Foreground = Brushes.Green;
                    ShowMessage(isAdd: false, isSuccess: true, msg: "Player removed successfully from Group.");
                }
                else
                {
                    lblRemoveErrorMessage.Foreground = Brushes.Red;
                    ShowMessage(isAdd: false, isSuccess: false, msg: "An error occured while removing player from Group.");
                }
            }
        }

        #endregion

        #region Player Groups

        private void BindPlayerAssociatedGroups(bool isResetErrorMessage = true)
        {
            try
            {
                var functionGroupManagement = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_DELETEPLAYERGROUP");
                if (isResetErrorMessage)
                {
                    lblRemoveErrorMessage.Content = string.Empty;
                }
                PlayerGroupsSp.Visibility = Visibility.Visible;
                GroupsSp.Visibility = Visibility.Collapsed;
                btnRemovePlayerGroup.IsEnabled = false;
                if (functionGroupManagement != null)
                {
                    btnRemovePlayerGroup.Visibility = Visibility.Visible;
                }
                else
                {
                    btnRemovePlayerGroup.Visibility = Visibility.Collapsed;
                }
                grid_PlayerGroupList.ItemsSource = null;
                BindPlayerGroups(isForceLoad: true);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private void grid_PlayerGroupList_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            lblRemoveErrorMessage.Content = string.Empty;
            GroupModel selectedGroup = (GroupModel)this.grid_PlayerGroupList.ActiveItem;
            var functionGroupManagement = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_DELETEPLAYERGROUP");
            if (functionGroupManagement != null && selectedGroup.Active)
            {
                btnRemovePlayerGroup.Visibility = Visibility.Visible;
                btnRemovePlayerGroup.IsEnabled = true;
            }
            else
            {
                btnRemovePlayerGroup.Visibility = Visibility.Collapsed;
            }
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
                grid_PlayerGroupList.ItemsSource = PlayerGroups;
                lblNoPlayerGroup.Content = PlayerGroups.IsNullOrEmpty() ? NO_PLAYER_GROUP_FOUND : string.Empty;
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
            lstPlayerGroups = clientManager.GetPlayerGroupParticipationFlags(PlayerID, System.Data.SqlTypes.SqlDateTime.MinValue.Value, active: isActive);

            if (lstPlayerGroups != null && lstPlayerGroups.Count > 0)
            {
                lstGroupModel = lstPlayerGroups.Select(x => new GroupModel
                {
                    GroupMasterID = x.GroupMasterID,
                    GroupName = x.GroupName,
                    GroupTypeName = x.GroupTypeName,
                    StartDate = x.StartDate.ToString("d", CultureInfo.InvariantCulture),
                    EndDate = x.EndDate.ToString("d", CultureInfo.InvariantCulture),
                    Status = isActive ? GlobalConstants.ACTIVE : GlobalConstants.INACTIVE,
                    Active = isActive
                }).ToList();
            }
            return lstGroupModel?.OrderBy(t => t.GroupName).ToList();
        }

        private void btnRemovePlayerGroup_Click(object sender, RoutedEventArgs e)
        {
            BindPlayerGroups(false);
            PlayerValid playerValidStatus = PlayerInactiveStatus();
            if (!string.IsNullOrEmpty(playerValidStatus.ErrorMessage))
            {
                ClientManager.Title = WARNING;
                ClientManager.Message = playerValidStatus.ErrorMessage;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else
            {
                ConfirmBox.DialogTitleLabel.Text = PLAYER_GROUPS;
                ConfirmBox.Visibility = Visibility.Visible;
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            string errorMessage;
            var selectedGroup = ((GroupModel)grid_PlayerGroupList.ActiveItem);
            DateTime currentPropertyDateTime = clientManager.GetPropertyDateTime(ClientManager.PropertyID);
            bool result = clientManager.DeletePlayerFromGroup(Convert.ToInt32(((GroupModel)grid_PlayerGroupList.ActiveItem).GroupMasterID), Convert.ToString(ClientManager.objPlayerSearch.UniversalPlayerId), out errorMessage, InterfacesEnum.LoyaltyLite.ToString());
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
            ShowActionMessage(isAdd: false, result: result, message: errorMessage);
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

        private void ActiveCheckBox_Click(object sender, RoutedEventArgs e)
        {
            BindPlayerAssociatedGroups();
        }

        #endregion       

        #region Groups        

        private void AddActiveGroupBtn_Click(object sender, RoutedEventArgs e)
        {
            PlayerValid playerValidStatus = PlayerInactiveStatus();
            if (!string.IsNullOrEmpty(playerValidStatus.ErrorMessage))
            {
                ClientManager.Title = WARNING;
                ClientManager.Message = playerValidStatus.ErrorMessage;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
            }
            else
            {
                GroupsSp.Visibility = Visibility.Visible;
                PlayerGroupsSp.Visibility = Visibility.Collapsed;
                ResetGroupsGrid();
                ResetGroupGridFilters();
                BindUnassignedGroups((PageVisible * PageSize) + 1, 0);
            }
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            ResetGroupsGrid();
            BindUnassignedGroups((PageVisible * PageSize) + 1, 0);
        }

        private void ResetGroupsGrid()
        {
            grid_GroupList.ItemsSource = null;
            grid_GroupList.PagerSettings.CurrentPageIndex = 1;
        }

        private void ResetGroupGridFilters()
        {
            txtGroupName.Text = string.Empty;
            txtContactName.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtendDate.Text = string.Empty;
            var vm = (MultiSelectSearchFiltersVM)this.DataContext;
            foreach (var item in vm.GroupTypeViewModel.DropDownItems)
            {
                item.IsSelected = true;
            }
        }

        private void BindUnassignedGroups(int top = 1000, int skip = 0, bool isPageChanged = false)
        {
            lbAddPlayerToGroup.IsEnabled = false;
            List<GroupModel> lstPlayersActiveGroups = GetUIPlayerGroups(isActive: true);

            var groupMasterIds = lstPlayersActiveGroups?.Select(x => x.GroupMasterID).ToList();

            if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtendDate.Text))
            {
                DateTime startDate = Convert.ToDateTime(txtStartDate.Text);
                DateTime endDate = Convert.ToDateTime(txtendDate.Text);
                if (startDate > endDate)
                {
                    grid_GroupList.ItemsSource = null;
                    lblAddErrorMessage.Foreground = Brushes.Red;
                    lblAddErrorMessage.Content = "No active group exist";
                    ClientManager.Message = GlobalConstants.INVALID_DATE_RANGE;
                    ClientManager.Title = VALIDATION;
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
            lblAddErrorMessage.Content = string.Empty;
            if (PlayerGroups.IsNullOrEmpty())
            {
                grid_GroupList.ItemsSource = PlayerGroups;
                lblNoActiveGroup.Content = NO_ACTIVE_GROUP_EXIST;
            }
            else
            {
                grid_GroupList.ItemsSource = null;
                grid_GroupList.ItemsSource = PlayerGroups;
                grid_GroupList.Visibility = Visibility.Visible;
                lblNoActiveGroup.Content = string.Empty;
            }
        }

        private List<GroupModel> GetUIGroups(int top = 1000, int skip = 0, List<int> groupMasterIds = null)
        {
            List<GroupModel> groups = new List<GroupModel>();
            if (groupMasterIds != null)
            {
                top = top + groupMasterIds.Count;
            }            
            GroupFilter groupFilter = new GroupFilter()
            {
                Active = this.GetUIStatuses(),
                ContactName = this.GetUIContactName(),
                EndDate = txtendDate.SelectedDate.HasValue ? txtendDate.SelectedDate.Value.ToString(ATI.Loyalty.Models.Constants.DateTimeFormats.MM_dd_yyyy, CultureInfo.InvariantCulture) : string.Empty,
                GroupName = this.GetUIGroupName(),
                IncludeExpiredGroups = false,
                StartDate = txtStartDate.SelectedDate.HasValue ? txtStartDate.SelectedDate.Value.ToString(ATI.Loyalty.Models.Constants.DateTimeFormats.MM_dd_yyyy, CultureInfo.InvariantCulture) : string.Empty,
                Skip = skip,
                Top = top,
                GroupTypeIDs = this.GetUIGroupTypes(),
                GroupMasterIDs = groupMasterIds?.Count > 1 ? groupMasterIds?.Distinct().ToList() : groupMasterIds,
                IsLandingPage = true
            };
            LoggingManager.WriteDebug($"GetUIGroups :: Get Groups for filter start date {txtStartDate.Text} end date {txtendDate.Text} groupmasterid {groupMasterIds} top {top} skip {skip}");
            var groupsData = clientManager.GetGroups(groupFilter).ToList<Group>();
            if (groupsData != null && groupMasterIds != null)
            {
                groupsData.RemoveAll((x) => groupMasterIds.Contains(x.GroupMasterID));
            }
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
            if (groupTypeIds.Count > 0)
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

        private void grid_GroupList_PageIndexChanged(object sender, Infragistics.Controls.Grids.PageChangedEventArgs e)
        {
            int pageCount = 10;
            int pageSize = grid_GroupList.PagerSettings.PageSize;
            int pageIndex = grid_GroupList.PagerSettings.CurrentPageIndex;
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

        private void grid_GroupList_CellClicked(object sender, Infragistics.Controls.Grids.CellClickedEventArgs e)
        {
            lblAddErrorMessage.Content = string.Empty;
            var functionGroupManagement = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADDPLAYERTOGROUP");
            if (functionGroupManagement != null)
            {
                lbAddPlayerToGroup.IsEnabled = true;
            }
            else
            {
                lbAddPlayerToGroup.IsEnabled = false;
            }
        }

        private void lbAddPlayerToGroup_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                PlayerValid playerValidStatus = PlayerInactiveStatus();
                if (!string.IsNullOrEmpty(playerValidStatus.ErrorMessage))
                {
                    ClientManager.Title = WARNING;
                    ClientManager.Message = playerValidStatus.ErrorMessage;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else
                {
                    DateTime currentPropertyDateTime = clientManager.GetPropertyDateTime(ClientManager.PropertyID);
                    var selectedGroup = ((GroupModel)(this.grid_GroupList.ActiveItem));
                    var SelectedGroupMasterId = ((GroupModel)(this.grid_GroupList.ActiveItem)).GroupMasterID;
                    string errorMessage;
                    var patron = new GroupsAndRewards.Patron()
                    {
                        GroupMasterID = SelectedGroupMasterId,
                        UniversalPlayerID = ClientManager.objPlayerSearch.UniversalPlayerId,
                        AddedDTO = currentPropertyDateTime,
                        IsDapOverrideGranted = ClientManager.HasDapOverridePermissionGranted
                    };
                    var patrons = new List<GroupsAndRewards.Patron>() { patron };
                    bool result = clientManager.AddPlayersToGroup(SelectedGroupMasterId, patrons, out errorMessage, InterfacesEnum.LoyaltyLite.ToString());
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
                    BindUnassignedGroups((PageVisible * PageSize) + 1, 0);
                    ShowActionMessage(isAdd: true, result: result, message: errorMessage);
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

        #endregion


    }
}
