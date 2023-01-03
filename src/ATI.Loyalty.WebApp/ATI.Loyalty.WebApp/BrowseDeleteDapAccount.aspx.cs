using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class BrowseDeleteDapAccount : System.Web.UI.Page
    {
        private static long DeleteRuniD;
        private static string spName;
        GroupPermissionInfo _objGroupPermission;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");
            if (!IsPostBack)
            {
                if (Session["PlayerId"] != null)
                    Session["PlayerId"] = null;

                //Load tables

                try
                {
                    DisassosciatedPersonsManager obj = new DisassosciatedPersonsManager();
                    List<DAPMappingTables> lsDAPTables = new List<DAPMappingTables>();
                    lsDAPTables = obj.SelectDAPMappingTables();
                    if (lsDAPTables.Count > 0)
                    {
                        ddlArchive.DataSource = lsDAPTables;
                        ddlArchive.DataTextField = "Description";
                        ddlArchive.DataValueField = "EntityName";
                        ddlArchive.DataBind();

                    }
                    ddlArchive.Items.Insert(0, "Select Archived Table");
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("Page Load", "BrowseDeleteDapAccount", ex.Message);
                }

            }
            if (spName != null)
            {
                DataSet dsTable = new DataSet();
                dsTable = ShowTableDetails(spName, DeleteRuniD);
                if (dsTable.Tables.Count > 0)
                {
                    //if (dsTable.Tables[0].Rows.Count > 0)
                    //{
                    wdgTable.DataSource = dsTable;
                    wdgTable.DataBind();
                    //}
                }
            }

        }







        protected void ImgSearch_Click(object sender, ImageClickEventArgs e)
        {
            string playerid = string.Empty;
            DAPDeletedTableInfo objDAPDeletedTableInfo = new DAPDeletedTableInfo();
            wdgTable.Columns.Clear();
            ClearLabels();
            try
            {
                ddlArchive.SelectedIndex = -1;
                string externalPlayerID = string.Empty;
                playerid = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtPlayerID.Text.ToString(),out externalPlayerID);
                objDAPDeletedTableInfo = SearchDeletedDAPAccountDetails(playerid);
                if (objDAPDeletedTableInfo != null)
                {
                    lblPlayerName.Text = objDAPDeletedTableInfo.PlayerName.ToString();
                    lblPlayerID.Text = objDAPDeletedTableInfo.UniversalplayerID;
                    lblDeletedByName.Text = objDAPDeletedTableInfo.DeletedName.ToString();
                    if (objDAPDeletedTableInfo.DeletedID != 0)
                        lblDleletedByID.Text = objDAPDeletedTableInfo.DeletedID.ToString();
                    if (objDAPDeletedTableInfo.DeleteDate != DateTime.MinValue)
                        lbldeletedDate.Text = objDAPDeletedTableInfo.DeleteDate.ToString();
                    lblDeleteType.Text = objDAPDeletedTableInfo.DeletedType.ToString();
                    txtComments.Text = objDAPDeletedTableInfo.comments.ToString();
                    if (objDAPDeletedTableInfo.playerID != 0)
                    {
                        ddlArchive.Visible = true;
                    }
                    else
                    {
                        ddlArchive.Visible = false;
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ImgSearch_Click", "BrowseDeleteDapAccount", ex.Message);
            }

        }

        private void ClearLabels()
        {
            lblPlayerName.Text = "";
            lblPlayerID.Text = "";
            lblDeletedByName.Text = "";
            lblDleletedByID.Text = "";
            lbldeletedDate.Text = "";
            lblDeleteType.Text = "";
            txtComments.Text = "";
        }
        public DAPDeletedTableInfo SearchDeletedDAPAccountDetails(string playerID)
        {
            DAPDeletedTableInfo objDAPTableInfo = new DAPDeletedTableInfo();


            try
            {
                DisassosciatedPersonsManager objDisassosciatedPersonsManager = new DisassosciatedPersonsManager();
                objDAPTableInfo = objDisassosciatedPersonsManager.SearchDeletedDAPAccountDetails(playerID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchDeletedDAPAccountDetails", "BrowseDeleteDapAccount", ex.Message);
            }
            return objDAPTableInfo;


        }


        protected void ddlArchive_SelectedIndexChanged(object sender, EventArgs e)
        {


            wdgTable.Columns.Clear();
            DataSet dsTable = new DataSet();
            string tableName = string.Empty;

            try
            {

                wdgTable.DataSource = null;
                if (!string.IsNullOrEmpty(lblDleletedByID.Text))
                {
                    DeleteRuniD = Convert.ToInt64(lblDleletedByID.Text);
                }
                spName = "USP_" + ddlArchive.SelectedValue.ToString() + "_GetByRunid";
                dsTable = ShowTableDetails(spName, DeleteRuniD);
                if (dsTable.Tables.Count > 0)
                {

                    //if (dsTable.Tables[0].Rows.Count > 0)
                    //{
                    wdgTable.DataSource = dsTable;
                    wdgTable.DataBind();
                    dsTable.Tables.Clear();
                    //}
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlArchive_SelectedIndexChanged", "BrowseDeleteDapAccount", ex.Message);
            }

        }
        public DataSet ShowTableDetails(string spName, long DeleteRuniD)
        {
            DataSet dsTableDetails = new DataSet();
            DisassosciatedPersonsManager objDisassosciatedPersonsManager = new DisassosciatedPersonsManager();
            try
            {
                dsTableDetails = objDisassosciatedPersonsManager.ShowTableDetails(spName, DeleteRuniD);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ShowTableDetails", "BrowseDeleteDapAccount", ex.Message);
            }
            return dsTableDetails;
        }

        protected void WebDataGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {

            DataSet dsTable = new DataSet();

            if (!string.IsNullOrEmpty(lblDleletedByID.Text))
            {
                DeleteRuniD = Convert.ToInt64(lblDleletedByID.Text);
            }
            spName = "USP_" + ddlArchive.SelectedValue.ToString() + "_GetByRunid";
            dsTable = ShowTableDetails(spName, DeleteRuniD);
            if (dsTable.Tables.Count > 0)
            {
                //if (dsTable.Tables[0].Rows.Count > 0)
                //{
                wdgTable.DataSource = dsTable;
                wdgTable.DataBind();
                dsTable.Tables.Clear();
                //}
            }

        }
    }
}
