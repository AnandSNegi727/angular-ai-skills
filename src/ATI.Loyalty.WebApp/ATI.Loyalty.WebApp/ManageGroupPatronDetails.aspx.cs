using Ati.Buckets.Models.Messages;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonShared = ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageGroupPatronDetails : BasePage
    {
        #region Constant and variable declaration

        private const string XLS_FORMAT = ".XLS";
        private const string REWARD_GROUP_PATRONS = "RewardGroupPatrons";
        private const string GROUP_PATRONS = "GroupPatrons";
        private const string PLAYER_ID = "Player ID";
        private const string PLAYER_NAME = "Player Name";
        private const string EARNER = "Earner";
        private const string REDEEMER = "Redeemer";
        private const string GROUP_LIST = "GroupList";
        private const string YES = "Y";
        private const string NO = "N";
        private const string GROUP_LIST_PAGE_INDEX = "GroupListPageIndex";
        private GroupPermissionInfo _objGroupPermission = null;
        private const string GroupBenefits = "tx.groupbenefits";
        private readonly GroupManager _objManager = new GroupManager();
        enum RowIndex { ID = 0, UniversalPlayerID = 1, PlayerName = 2, Earner = 3, Redeemer = 4, Action = 5 }

        private int PageIndex
        {
            get => (ViewState[GROUP_LIST_PAGE_INDEX] != null) ? (int)ViewState[GROUP_LIST_PAGE_INDEX] : 0;
            set => ViewState[GROUP_LIST_PAGE_INDEX] = value;
        }

        private List<GroupPlayer> GroupPatrons
        {
            get => (ViewState[GROUP_LIST] != null) ? (List<GroupPlayer>)ViewState[GROUP_LIST] : new List<GroupPlayer>();
            set => ViewState[GROUP_LIST] = value;
        }

        private int GroupMasterId
        {
            get
            {
                int groupMasterId = 0;
                var group = (Group)Session["GroupInfo"];
                if (group != null)
                {
                    groupMasterId = group.GroupMasterID;
                }
                return groupMasterId;
            }
        }

        private bool IsRewardGroup
        {
            get
            {
                IEnumerable<GroupBenefit> selectedBenfits = ApiHelper.RestApiAccess.GetGroupOptionBenefits(GroupMasterId);
                IEnumerable<GroupMasterBenefits> masterbenefits = ApiHelper.RestApiAccess.GetMasterBenefits()?.FindAll(x => x.Active);
                foreach (var selectedBenefit in selectedBenfits)
                {
                    var benefit = masterbenefits.FirstOrDefault(B => B.BenefitID == selectedBenefit.BenefitID);
                    if (benefit != null)
                    {
                        if (benefit.BenefitName.IsIn(FixedBenefits.Rewards.GetDisplayName()))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
        }
        private bool lnkDownloadEnabled { get; set; }

        #endregion

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
            }

            if (!IsPostBack)
            {
                if (Request != null && Request.UrlReferrer != null)
                {
                    ViewState["RefUrl"] = Request.UrlReferrer.ToString();
                }
                if (GroupMasterId > 0)
                {
                    ResetControls();
                    GroupPatrons = new List<GroupPlayer>();
                    LoadPlayers();
                    if (!_objGroupPermission.GROUPMANAGEMENT || !IsRewardGroup || (Session["GroupInfo"] != null && (((Group)Session["GroupInfo"]).GroupExpired == true)))
                    {
                        SaveBtn.Enabled = false;
                    }
                }
            }
        }

        #endregion

        #region Download list

        /// <summary>
        /// Download button click event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            var filename = IsRewardGroup ? REWARD_GROUP_PATRONS : GROUP_PATRONS;
            filename = filename + XLS_FORMAT.ToLower();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", filename));
            Response.Clear();

            MemoryStream result = null;
            try
            {
                ExcelHandler exclhndlr = new ExcelHandler();
                result = exclhndlr.ExportDataToExcel(ConvertToDataSet(GetPatronsFromServer(top: Int32.MaxValue)));
                Response.BinaryWrite(result.GetBuffer());
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = Localize("ERROR_IN_EXPORT");
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            finally
            {
                if (result != null)
                {
                    result.Dispose();
                }
            }
        }

        /// <summary>
        /// Convert list to data table
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        private DataSet ConvertToDataSet(List<GroupPlayer> items)
        {
            DataSet ds = new DataSet();
            try
            {
                DataTable dataTable = new DataTable(typeof(GroupPlayer).Name);

                dataTable.Columns.Add(PLAYER_ID);
                dataTable.Columns.Add(PLAYER_NAME);

                if (IsRewardGroup)
                {
                    dataTable.Columns.Add(EARNER);
                    dataTable.Columns.Add(REDEEMER);
                }

                foreach (var item in items)
                {
                    var values = new object[dataTable.Columns.Count];
                    values[0] = item.UniversalPlayerID;
                    values[1] = item.PlayerName;

                    if (IsRewardGroup)
                    {
                        values[2] = item.IsEarner ? YES : NO;
                        values[3] = item.IsRedeemer ? YES : NO;
                    }
                    dataTable.Rows.Add(values);
                }
                ds.Tables.Add(dataTable);
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return ds;
        }

        #endregion

        /// <summary>
        /// Loads and binds player in group to view list gridview.
        /// </summary>
        private void LoadPlayers(int top = 50, int skip = 0)
        {
            try
            {
                List<GroupPlayer> players = GetPatrons(skip: skip);
                if (!IsRewardGroup)
                {
                    gvPlayers.Columns[3].Visible = false;
                    gvPlayers.Columns[4].Visible = false;
                }
                else
                {
                    gvPlayers.Columns[3].Visible = true;
                    gvPlayers.Columns[4].Visible = true;
                }

                lnkDownloadEnabled = players != null && players.Count > 0;
                gvPlayers.DataSource = players;
                gvPlayers.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                ErrorLoggerDAL.ErrorLog("LoadPlayers", "ManageGroupPatronDetails", ex.Message);
            }
        }

        private void BindGridForPagination()
        {
            try
            {
                lnkDownloadEnabled = GroupPatrons != null && GroupPatrons.Count > 0;
                gvPlayers.DataSource = null;
                gvPlayers.DataSource = GroupPatrons;
                gvPlayers.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                ErrorLoggerDAL.ErrorLog("LoadPlayers", "ManageGroupPatronDetails", ex.Message);
            }
        }

        private List<GroupPlayer> GetPatrons(string PlayerIds = "", int top = 50, int skip = 0)
        {
            List<GroupPlayer> players = GetPatronsFromServer(PlayerIds, top: top, skip: skip);
            if (GroupPatrons?.Any() == true)
            {
                GroupPatrons.AddRange(players);
            }
            else
            {
                GroupPatrons = players;
            }
            GroupPatrons = GroupPatrons.DistinctBy(x => x.Id).ToList();
            return players;
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            object refUrl = ViewState["RefUrl"];
            if (refUrl != null)
            {
                Response.Redirect((string)refUrl);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                lblErrorMessage.Text = string.Empty;
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnRowIndex = (HiddenField)data.FindControl("hdnRowIndex");
                int.TryParse(hdnRowIndex.Value, out int rowIndex);
                DateTime currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[CommonShared.GlobalConstants.DEFAULTPROP]));
                if (GroupPatrons?.Any() == true)
                {
                    var deletedGroupContact = GroupPatrons[rowIndex - 1];
                    string errorMessage = string.Empty;
                    var result = ApiHelper.RestApiAccess.DeletePlayerFromGroup(GroupMasterId, deletedGroupContact.UniversalPlayerID, out errorMessage);
                    GroupBenefitsAssignRemove(currentPropertyDateTime, deletedGroupContact.UniversalPlayerID);
                    //Put the data                
                    if (result)
                    {
                        GroupPatrons.RemoveAt(rowIndex - 1);
                        gvPlayers.SelectedIndex = -1;
                        lblErrorMessage.Text = Localize("PLAYER_DELETED_SUCCESSFULLY");
                        lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        if (!errorMessage.IsNullOrEmpty())
                        {
                            ShowMessage(false, errorMessage);
                        }
                        else
                        {
                            ShowMessage(false, Localize("MSG_ERROR_REMOVE_PLAYER"));
                        }
                    }
                }
                BindGridForPagination();
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                LoggingManager.WriteError(ex.Message);
                BindGridForPagination();
            }
        }

        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateControl())
                {
                    var patron = GetPatronInstance();
                    if (GroupPatrons?.Any() == true)
                    {
                        string errorMessage = string.Empty;
                        var result = ApiHelper.RestApiAccess.SetAllAsEarnerRedeemer(GroupMasterId, new List<Patron>() { patron }, out errorMessage, true);
                        if (result)
                        {
                            var groupPatronToUpdate = GroupPatrons.Where(x => x.UniversalPlayerID == patron.UniversalPlayerID).FirstOrDefault();
                            groupPatronToUpdate.IsEarner = patron.IsEarner.GetValueOrDefault();
                            groupPatronToUpdate.IsRedeemer = patron.IsRedeemer.GetValueOrDefault();
                            ShowSaveSuccessMessage(groupPatronToUpdate);
                        }
                        else
                        {
                            if (!errorMessage.IsNullOrEmpty())
                            {
                                ShowMessage(false, errorMessage);
                            }
                            else
                            {
                                ShowMessage(false, Localize("MSG_ERROR_UPDATING_PLAYER"));
                            }
                        }
                    }
                }
                BindGridForPagination();
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                LoggingManager.WriteError(ex.Message);
            }
            HighlightSelectedRow();
        }

        private void ShowSaveSuccessMessage(GroupPlayer groupPlayer)
        {
            if (groupPlayer.IsEarner && groupPlayer.IsRedeemer)
            {
                ShowMessage(true, Localize("PLAYER_SET_AS_EARNER_REDEEMER_BOTH"));
            }
            else if (groupPlayer.IsEarner)
            {
                ShowMessage(true, Localize("PLAYER_SET_AS_EARNER"));
            }
            else if (groupPlayer.IsRedeemer)
            {
                ShowMessage(true, Localize("PLAYER_SET_AS_REDEEMER"));
            }
            else
            {
                ShowMessage(true, Localize("PLAYER_NOT_EARNER_NOT_REDEEMER"));
            }
        }

        private void HighlightSelectedRow()
        {
            if (gvPlayers.SelectedRow != null)
            {
                gvPlayers.SelectedRow.BackColor = ColorTranslator.FromHtml("#17a2b8");
                gvPlayers.SelectedRow.ToolTip = string.Empty;
            }
        }

        private Patron GetPatronInstance()
        {
            Patron patron = new Patron();

            var row = gvPlayers.SelectedRow;
            patron.GroupMasterID = GroupMasterId;
            patron.UniversalPlayerID = row.Cells[(int)RowIndex.UniversalPlayerID].Text;
            patron.Active = true;
            CheckBox chkEarner = (CheckBox)row.FindControl("chkEarner");
            patron.IsEarner = Convert.ToBoolean(chkEarner.Checked);

            CheckBox chkRedeemer = (CheckBox)row.FindControl("chkRedeemer");
            patron.IsRedeemer = Convert.ToBoolean(chkRedeemer.Checked);

            return patron;
        }

        private void ShowMessage(bool isSuccess, string msg)
        {
            lblErrorMessage.Text = string.Empty;
            lblErrorMessage.Text = msg;
            lblErrorMessage.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private bool ValidateControl()
        {
            bool result = true;
            lblErrorMessage.Text = string.Empty;
            if (gvPlayers.SelectedRow == null)
            {
                lblErrorMessage.Text = Localize("PLEASE_SELECT_A_PLAYER_TO_UPDATE");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (!IsGroupPatronDetailsUnChanged())
            {
                lblErrorMessage.Text = Localize("NO_CHANGES_TO_SAVE");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return result;
        }

        private bool IsGroupPatronDetailsUnChanged()
        {
            bool isChanged = false;
            try
            {
                var row = gvPlayers.SelectedRow;
                if (row != null)
                {
                    var UniversalPlayerID = row.Cells[(int)RowIndex.UniversalPlayerID].Text;
                    var playerExistInGroup = GroupPatrons.Where(x => x.UniversalPlayerID == UniversalPlayerID).FirstOrDefault();
                    if (playerExistInGroup != null)
                    {
                        CheckBox chkEarner = (CheckBox)row.FindControl("chkEarner");
                        var SelectedPlayerIsEarner = Convert.ToBoolean(chkEarner.Checked);

                        CheckBox chkRedeemer = (CheckBox)row.FindControl("chkRedeemer");
                        var SelectedPlayerIsRedeemer = Convert.ToBoolean(chkRedeemer.Checked);

                        if (playerExistInGroup.IsEarner != SelectedPlayerIsEarner)
                        {
                            isChanged = true;
                        }

                        if (playerExistInGroup.IsRedeemer != SelectedPlayerIsRedeemer)
                        {
                            isChanged = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.Message);
            }
            return isChanged;
        }

        private void ResetControls()
        {
            lblErrorMessage.Text = string.Empty;
            gvPlayers.SelectedIndex = -1;
        }

        protected void SearchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                ResetControls();
                if (ValidateSearchTextBox())
                {
                    List<GroupPlayer> players = GetPatronsFromServer(GetDistinctPlayerIdsToSearch());
                    GroupPatrons = players.DistinctBy(x => x.Id).ToList();
                    BindGridForPagination();
                }
                else
                {
                    ShowMessage(false, Localize("EnterValidCharacters"));
                }
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private bool ValidateSearchTextBox()
        {
            txtPlayerSearch.Text = txtPlayerSearch.Text.Trim();
            if (txtPlayerSearch.Text != string.Empty)
            {
                var match = System.Text.RegularExpressions.Regex.Match(txtPlayerSearch.Text, Localize("RegExAlphaNumeric"), System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (!match.Success)
                {
                    return false;
                }

                match = System.Text.RegularExpressions.Regex.Match(txtPlayerSearch.Text, Localize("RegExpOnlyAplaNumericAndComma"), System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (!match.Success)
                {
                    return false;
                }
            }
            return true;
        }

        private string GetDistinctPlayerIdsToSearch()
        {
            string PlayersToSearch = txtPlayerSearch.Text;
            if (!string.IsNullOrEmpty(PlayersToSearch))
            {
                var distictPatronIdsList = PlayersToSearch.Split(',').Select(s => s.Trim()).ToList().Distinct();
                PlayersToSearch = string.Join(",", distictPatronIdsList);
            }
            return PlayersToSearch;
        }

        private string GetSuffix(string suffix)
        {
            if (string.IsNullOrEmpty(suffix))
            {
                suffix = string.Empty;
            }
            string Suffix = suffix;
            if (suffix.Equals("N/A", StringComparison.OrdinalIgnoreCase) || suffix.Equals("None", StringComparison.OrdinalIgnoreCase))
            {
                Suffix = string.Empty;
            }
            return Suffix;
        }

        private List<GroupPlayer> GetPatronsFromServer(string PlayerIds = "", int top = 50, int skip = 0)
        {
            List<GroupPlayer> players = new List<GroupPlayer>();
            IEnumerable<Patron> result = ApiHelper.RestApiAccess.GetGroupPlayer(GroupMasterId, PlayerIds, top, skip);
            if (result != null && result.Count() > 0)
            {
                players = result.Select(s => new GroupPlayer()
                {
                    Id = s.PlayerID.GetValueOrDefault(),
                    UniversalPlayerID = s.UniversalPlayerID,
                    PlayerName = $"{s.FirstName} {s.MiddleName} {s.LastName} " + GetSuffix(s.Suffix),
                    IsEarner = s.IsEarner.GetValueOrDefault(),
                    IsRedeemer = s.IsRedeemer.GetValueOrDefault()
                }).ToList();
                players = players.OrderBy(p => p.PlayerName).ToList();
            }
            return players;
        }

        private void GroupBenefitsAssignRemove(DateTime currentDate, string universalPlayerId)
        {
            LoggingManager.WriteInfo("Starting process for for sending request for assigning group offers");
            GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
            benefitsAssignmentRequest.PropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
            benefitsAssignmentRequest.CurrentDate = currentDate;
            benefitsAssignmentRequest.UserID = (int)ApiHelper.SessionUserId;
            if (!string.IsNullOrEmpty(universalPlayerId))
            {
                benefitsAssignmentRequest.PlayerID = _objManager.GetPlayerId(universalPlayerId);
            }
            benefitsAssignmentRequest.GroupMasterID = GroupMasterId;
            benefitsAssignmentRequest.RemoveGroupBenefits = true;
            ApiHelper.RestApiAccess.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);
            LoggingManager.WriteInfo("Finished process for for sending request for assigning group offers");

        }

        #region Grid event methods

        protected void gvPlayers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (!_objGroupPermission.GROUPMANAGEMENT || (Session["GroupInfo"] != null && (((Group)Session["GroupInfo"]).GroupExpired == true)))
                {
                    e.Row.Cells[(int)RowIndex.Earner].Enabled = false;
                    e.Row.Cells[(int)RowIndex.Redeemer].Enabled = false;
                    e.Row.Cells[(int)RowIndex.Action].Enabled = false;
                }
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvPlayers, "Select$" + e.Row.RowIndex);

                if (e.Row.RowIndex == -1)
                {
                    return;
                }
            }
            else if (e.Row.RowType == DataControlRowType.Header)
            {
                LinkButton lnDownload = (LinkButton)e.Row.FindControl("lnkDownload");
                lnDownload.Visible = true;
                lnDownload.Enabled = lnkDownloadEnabled;
                if (lnDownload != null && lnDownload.Visible)
                    ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(lnDownload);
            }
        }

        protected void OnSelectedIndexChanged(object sender, EventArgs e)
        {
            lblErrorMessage.Text = string.Empty;
            HighlightSelectedRow();

            var rowIndex = gvPlayers.SelectedIndex;
            hdnRowIndex.Value = rowIndex.ToString();
        }

        protected override void Render(HtmlTextWriter writer)
        {
            foreach (GridViewRow row in gvPlayers.Rows)
            {
                this.Page.ClientScript.RegisterForEventValidation(gvPlayers.UniqueID.ToString(), "Select$" + row.RowIndex);
            }
            base.Render(writer);
        }

        protected void gvPlayers_PageIndexChanged(object sender, EventArgs e)
        {
            ResetControls();
            int skip = 0;
            int pageCount = 0;
            int mod = GroupPatrons.Count % 10;
            if (mod == 0)
            {
                pageCount = Convert.ToInt32(GroupPatrons.Count / 10);
            }
            else
            {
                pageCount = Convert.ToInt32(GroupPatrons.Count / 10) + 1;
            }
            if (PageIndex + 1 == pageCount)
            {
                skip = gvPlayers.PageSize * pageCount * ((PageIndex + 1) / pageCount);
            }
            if (skip == 0)
            {
                BindGridForPagination();
            }
            else
            {
                try
                {
                    GetPatrons(GetDistinctPlayerIdsToSearch(), skip: skip);
                }
                catch (Exception ex)
                {
                    ShowMessage(false, Globalize("GenericError"));
                    LoggingManager.WriteError(ex.Message);
                }
                BindGridForPagination();
            }
        }

        protected void gvPlayers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPlayers.PageIndex = e.NewPageIndex;
            PageIndex = e.NewPageIndex;
            BindGridForPagination();
        }

        protected void gvPlayers_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            if (gvPlayers.SelectedRow != null)
            {
                gvPlayers.SelectedRow.BackColor = Color.White;
            }
        }

        #endregion        
    }

}