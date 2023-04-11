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
        public int GroupMasterId
        {
            get
            {
                if (Request.QueryString["grpid"] != null
                    && int.TryParse(Request.QueryString["grpid"].ToString(), out int groupMasterId))
                {
                    return groupMasterId;
                }
                return 0;
            }
        }

        private bool IsRewardGroup => (Request.QueryString["isreward"] != null && Request.QueryString["isreward"] == "true");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (GroupMasterId > 0)
            {
                LoadPlayers();
            }
        }

        protected void gvPlayers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (!IsRewardGroup)
            {
                e.Row.Cells[3].Visible = e.Row.Cells[4].Visible = false;
            }
        }

        protected void btnDownloadList_Click(object sender, EventArgs e)
        {
            try
            {
                var filename = IsRewardGroup ? "RewardGroupPatrons" : "GroupPatrons";
                ExportListFromTable(ConvertToDataSet(GetPatrons()), filename);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void LoadPlayers()
        {
            try
            {
                List<GroupPlayer> players = GetPatrons();
                gvPlayers.DataSource = players;
                gvPlayers.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadPlayers", "ManageGroupPatronDetails", ex.Message);
            }
        }

        private List<GroupPlayer> GetPatrons()
        {
            List<GroupPlayer> players = new List<GroupPlayer>();
            IEnumerable<Patron> result = ApiHelper.RestApiAccess.GetGroupPlayer(GroupMasterId);
            if (result != null
                && result.Count() > 0)
            {
                players = result.Select(s => new GroupPlayer()
                {
                    UniversalPlayerID = s.UniversalPlayerID,
                    PlayerName = $"{s.FirstName} {s.MiddleName} {s.LastName}",
                    Earner = s.IsEarner.GetValueOrDefault() ? "Y" : "N",
                    Redeemer = s.IsEarner.GetValueOrDefault() ? "Y" : "N"
                }).ToList();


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

                dataTable.Columns.Add("UniversalPlayerID");
                dataTable.Columns.Add("Player Name");

                if (IsRewardGroup)
                {
                    dataTable.Columns.Add("Earner");
                    dataTable.Columns.Add("Redeemer");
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
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return ds;
        }
    }
}