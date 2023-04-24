using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageGroupPatronDetails : BasePage
    {
        private const string XLS_FORMAT = ".XLS";
        private const string REWARD_GROUP_PATRONS = "RewardGroupPatrons";
        private const string GROUP_PATRONS = "GroupPatrons";
        private const string UNIVERSAL_PLAYER_ID = "Universal ID";
        private const string PLAYER_NAME = "Player Name";
        private const string EARNER = "Earner";
        private const string REDEEMER = "Redeemer";
        private const string YES = "Y";
        private const string NO = "N";
        private const string GROUP_LIST = "GroupList";
        private GroupPermissionInfo _objGroupPermission = null;

        public int GroupMasterId
        {
            get
            {
                if (Request.QueryString["groupId"] != null
                    && int.TryParse(Request.QueryString["groupId"].ToString(), out int groupMasterId))
                {
                    return groupMasterId;
                }
                return 0;
            }
        }

        private bool IsRewardGroup => (Request.QueryString["isreward"] != null && Request.QueryString["isreward"] == "true");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
            }

            if (!IsPostBack)
            {
                if (GroupMasterId > 0)
                {
                    lblErrorMessage.Text = string.Empty;
                    Session[GROUP_LIST] = null;
                    LoadPlayers();
                }
            }
        }        

        /// <summary>
        /// Download button click event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnDownloadList_Click(object sender, EventArgs e)
        {
            try
            {
                var filename = IsRewardGroup ? REWARD_GROUP_PATRONS : GROUP_PATRONS;
                filename = filename + XLS_FORMAT.ToLower();
                ExportListFromTable(ConvertToDataSet(GetPatrons()), filename);
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = Localize("ERROR_IN_EXPORT");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Loads and binds player in group to view list gridview.
        /// </summary>
        private void LoadPlayers()
        {
            try
            {
                List<GroupPlayer> players = GetPatrons();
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
                
                gvPlayers.DataSource = players;
                gvPlayers.DataBind();
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");                
                ErrorLoggerDAL.ErrorLog("LoadPlayers", "ManageGroupPatronDetails", ex.Message);
            }
        }

        private void BindGridForPagination()
        {
            try
            {
                List<GroupPlayer> players = new List<GroupPlayer>();
                if (Session[GROUP_LIST] != null)
                {
                    var sessiongrouplist = (List<GroupPlayer>)Session[GROUP_LIST];
                    if(sessiongrouplist != null)
                    {
                        gvPlayers.DataSource = sessiongrouplist;                        
                    }
                    else
                    {
                        gvPlayers.DataSource = new List<GroupPlayer>();
                    }
                    gvPlayers.DataBind();
                }
                else
                {
                    LoadPlayers();
                }                
            }
            catch(Exception ex)
            {
                lblErrorMessage.Text = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");
                ErrorLoggerDAL.ErrorLog("LoadPlayers", "ManageGroupPatronDetails", ex.Message);
            }
        }

        private List<GroupPlayer> GetPatrons()
        {
            List<GroupPlayer> players = new List<GroupPlayer>();
            IEnumerable<Patron> result = ApiHelper.RestApiAccess.GetGroupPlayer(GroupMasterId,String.Empty);
            if (result != null
                && result.Count() > 0)
            {
                players = result.Select(s => new GroupPlayer()
                {                    
                    Id = s.PlayerID.GetValueOrDefault(),
                    UniversalPlayerID = s.UniversalPlayerID,
                    PlayerName = $"{s.FirstName} {s.MiddleName} {s.LastName}",
                    Earner = s.IsEarner.GetValueOrDefault() ?  YES : NO,
                    Redeemer = s.IsRedeemer.GetValueOrDefault() ? YES : NO
                }).ToList();
                Session[GROUP_LIST] = players;
            }
            return players;
        }        

        /// <summary>
        /// Exports the list from table.
        /// </summary>
        private void ExportListFromTable(DataSet data, string fileName)
        {
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", fileName));
            Response.Clear();

            MemoryStream result = null;
            try
            {
                ExcelHandler exclhndlr = new ExcelHandler();
                result = exclhndlr.ExportDataToExcel(data);
                Response.BinaryWrite(result.GetBuffer());
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = Localize("ERROR_IN_EXPORT");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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

                dataTable.Columns.Add(UNIVERSAL_PLAYER_ID);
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
                        values[2] = item.Earner;
                        values[3] = item.Redeemer;
                    }
                    dataTable.Rows.Add(values);
                }
                ds.Tables.Add(dataTable);
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = Localize("ERROR_SEE_LOG_FOR_MORE_DETAILS");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return ds;
        }

        protected void gvPlayers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPlayers.PageIndex = e.NewPageIndex;
            BindGridForPagination();
        }
    }

}