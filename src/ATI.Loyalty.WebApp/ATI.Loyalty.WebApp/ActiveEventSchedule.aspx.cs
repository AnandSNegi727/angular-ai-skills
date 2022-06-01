using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
    public partial class ActiveEventSchedule : System.Web.UI.Page
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            whdgActiveEventScheduleGrid.Bands[0].RowUpdating += new RowUpdatingHandler(whdgActiveEventScheduleGrid_RowUpdating);
            whdgActiveEventScheduleGrid.Bands[0].RowAdding += new RowAddingHandler(whdgActiveEventScheduleGrid_RowAdding);
            whdgActiveEventScheduleGrid.Bands[0].RowsDeleting += new RowDeletingHandler(whdgActiveEventScheduleGrid_RowDeleting);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            wdwActiveEventSchedule.Attributes.Add("style", "width:56% ! important");

            BindDataGrid();
            if (!IsPostBack)
            {

               

                grdPatronGrid.DataSource = new DataTable();
                grdPatronGrid.DataBind();
            }
        }

        #region BindDataGrid


        private DataSet GetData()
        {
            DataSet ds = new DataSet();


            DataTable MasterEventTable = new DataTable();
            MasterEventTable.Columns.Add("MasterEventId", typeof(long));
            MasterEventTable.Columns.Add("EventName", typeof(string));
            MasterEventTable.Columns.Add("StartDateTime", typeof(DateTime));
            MasterEventTable.Columns.Add("EndDateTime", typeof(DateTime));
            MasterEventTable.Columns.Add("EventType", typeof(string));
            MasterEventTable.Columns.Add("Property", typeof(string));
            MasterEventTable.Columns.Add("Code", typeof(string));
            MasterEventTable.Columns.Add("Status", typeof(string));
            MasterEventTable.Columns.Add("BlockID", typeof(long));
            // Here we add five DataRows.
            MasterEventTable.Rows.Add(1, "Event Name 1", DateTime.Now, DateTime.Now, "Type 1", "Property 1", "Code 1", "Status 1", 1);
            MasterEventTable.Rows.Add(2, "Event Name 2", DateTime.Now, DateTime.Now, "Type 2", "Property 2", "Code 2", "Status 2", 2);


            DataTable BlockTable = new DataTable();
            BlockTable.Columns.Add("BlockID", typeof(long));
            BlockTable.Columns.Add("BlockName", typeof(string));
            BlockTable.Columns.Add("BlockCount", typeof(string));
            BlockTable.Columns.Add("Available", typeof(string));
            BlockTable.Columns.Add("RSVP", typeof(string));
            BlockTable.Columns.Add("PickedUp", typeof(string));
            BlockTable.Columns.Add("NoShow", typeof(string));
            BlockTable.Columns.Add("Cancelled", typeof(string));
            BlockTable.Columns.Add("WaitList", typeof(string));

            BlockTable.Rows.Add(1, "Block 1", "Block Count 1", "Available 1", "RSVP 1", "Picked Up 1", "No SHow1", "Cancelled 1", "Wait List 1");
            BlockTable.Rows.Add(1, "Block 2", "Block Count 2", "Available 2", "RSVP 2", "Picked Up 2", "No SHow2", "Cancelled 2", "Wait List 2");
            BlockTable.Rows.Add(2, "Block 3", "Block Count 3", "Available 3", "RSVP 3", "Picked Up 3", "No SHow3", "Cancelled 3", "Wait List 3");

            MasterEventTable.TableName = "MasterEventTable";
            BlockTable.TableName = "BlockTable";

            ds.Tables.Add(MasterEventTable);
            ds.Tables.Add(BlockTable);
            return ds;
        }



        private void BindDataGrid()
        {
            DataSet ds = GetData();
            try
            {
                DataRelation dRelation = new DataRelation("ParentChild", ds.Tables[0].Columns["BlockID"], ds.Tables[1].Columns["BlockID"]);
                ds.Relations.Add(dRelation);
                ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["BlockID"] };
                if (ds.Tables[0].Rows.Count > 0)
                {
                    whdgActiveEventScheduleGrid.DataSource = ds;
                    whdgActiveEventScheduleGrid.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "MasterEvent", ex.Message);
            }
            finally
            {
                ds = null;
            }
        }
        #endregion

        #region Events

        protected void whdgActiveEventScheduleGrid_RowUpdating(object sender, RowUpdatingEventArgs e)
        {
            try
            {
                string strUserName = Session["Parent"].ToString();

                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {
                    //  Call Convert.ToInt64(e.Values["BucketID"]
                    BindDataGrid();

                }
                if (cgContainer.Level == 1)
                {
                    BindDataGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whdgActiveEventScheduleGrid_RowUpdating", "ActiveEventSchedule", ex.Message);
            }
        }

        protected void whdgActiveEventScheduleGrid_RowAdding(object sender, RowAddingEventArgs e)
        {
            try
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);

                var container = (ContainerGrid)sender;

                switch (container.Level)
                {
                    case 1: e.Values["TopID"] = container.ParentRow.DataKey[0];
                        break;
                    case 2:
                        e.Values["MiddleID"] = container.ParentRow.DataKey[0];
                        break;

                }
                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {
                    BindDataGrid();

                }
                if (cgContainer.Level == 1)
                {

                    BindDataGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whdgActiveEventScheduleGrid_RowAdding", "ActiveEventSchedule", ex.Message);
            }
        }

        protected void whdgActiveEventScheduleGrid_RowDeleting(object sender, RowDeletingEventArgs e)
        {
            try
            {

                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {


                }
                if (cgContainer.Level == 1)
                {
                    ContainerGridRecord pcgRow = cgContainer.Rows[e.Row.Index];
                    HiddenField hdnDummyChild = pcgRow.Items[5].FindControl("hdnChild") as HiddenField;
                    //call Delete Method from DB
                    BindDataGrid();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whdgActiveEventScheduleGrid_RowDeleting", "ActiveEventSchedule", ex.Message);
            }
        }

        #endregion




        protected void MyRow_InitializeRow(object sender, Infragistics.Web.UI.GridControls.RowEventArgs e)
        {

        }

        protected void whdgActiveEventScheduleGrid_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            if (((ContainerGrid)sender).Level == 0)
            {
                //Parent Row
               // wdwActiveEventSchedule.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "MyFun1", "ShowwdwActiveEventSchedule();", true);
            }
        }


        protected void btnAddImport_Click(object sender, EventArgs e)
        {
            wdwAddPatrons.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            wdwUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void btnWaitingList_Click(object sender, EventArgs e)
        {
            wdwWaitingList.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }
        protected void btnWaitingListCancel_Click(object sender, EventArgs e)
        {
            wdwWaitingList.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void btnCancelPatron_Click(object sender, EventArgs e)
        {
            wdwAddPatrons.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }
        protected void BtnUpdateStatusCancel_Click(object sender, EventArgs e)
        {
            wdwUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }


    }
}