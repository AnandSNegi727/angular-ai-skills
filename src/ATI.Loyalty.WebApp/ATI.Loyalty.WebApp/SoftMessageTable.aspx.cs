using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Business;



namespace ATI.Loyalty.WebApp
{
    public partial class SoftMessageTable : System.Web.UI.Page
    {
        #region PUBLIC DECLARATION    

        DataSet dsSystemMessage = new DataSet();
        GroupPermissionInfo objGroupPermission;

        #endregion
        /// <summary>
        /// Page OnInit event
        /// </summary>
        /// <param name="e"></param>
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            wdgSoftMessage.RowUpdating += new RowUpdatingHandler(wdgSoftMessage_RowUpdating);
        }
        /// <summary>
        /// Page load event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;
                }
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                setPermissions();
                BindSoftMessageDataGrid();
                BindMessageType();
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Soft Message table", ex.Message);
            }
        }
        
        /// <summary>
        /// Bind SoftMessage DataGrid
        /// </summary>
        private void BindSoftMessageDataGrid()
        {
            try
            {
                SystemMessageManager objSysMessageManager = new SystemMessageManager();
                dsSystemMessage = objSysMessageManager.GetSystemMessageDetails();
                // Set Primary key field
                dsSystemMessage.Tables[0].PrimaryKey = new DataColumn[] { dsSystemMessage.Tables[0].Columns["SystemMessageID"] };
                if (dsSystemMessage != null)
                {
                    if (dsSystemMessage.Tables[0].Rows.Count > 0)
                    {
                        wdgSoftMessage.DataSource = dsSystemMessage;
                        wdgSoftMessage.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindSoftMessageDataGrid", "Soft Message table", ex.Message);
            }
        }
        /// <summary>
        /// Bind Soft message type information to the dropdownlist
        /// </summary>
        public void BindMessageType()
        {
            try
            {
                DataSet dsMessageType = new DataSet();
                SystemMessageManager objMsgmanager = new SystemMessageManager();
                dsMessageType = objMsgmanager.GetMessageTypeInfo();
                if (dsMessageType.Tables[0].Rows.Count > 0)
                {
                    ddlMsgType.EditorControl.ClearSelection();
                    ddlMsgType.EditorControl.DataSource = dsMessageType.Tables[0];                    
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindMessagetype", "Soft Message table", ex.Message);

            }
        }
        /// <summary>
        ///SoftMessage DataGrid Row updating
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void wdgSoftMessage_RowUpdating(object sender, RowUpdatingEventArgs e)
        {
            WebDataGrid _WddatagridUpdate = (WebDataGrid)sender;

            try
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string _user = Convert.ToString(objSessionInfo.LoginName);

                GridRecord _grdrecord = _WddatagridUpdate.Rows[e.Row.Index];
                HiddenField _hdnmessagetypeID = _grdrecord.Items[5].FindControl("hdnMessageTypeID") as HiddenField;
                HiddenField _hdnmessageconfigID = _grdrecord.Items[5].FindControl("hdnMessageConfigID") as HiddenField;

                
                long _MessageConfigID = Convert.ToInt64(_hdnmessageconfigID.Value);
                long _MessageTypeID = Convert.ToInt64(_hdnmessagetypeID.Value);

                
                SystemMessageManager objSysMessageManager = new SystemMessageManager();
                objSysMessageManager.UpdateSystemMessage(Convert.ToInt64(e.Values["SystemMessageID"]), Convert.ToInt64(_hdnmessageconfigID.Value), e.Values["SystemMessage"].ToString(), Convert.ToInt16(e.Values["MessageDuration"]), _MessageTypeID, e.Values["MessageDescription"].ToString(), _user, true);
                
                BindSoftMessageDataGrid();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("wdgSoftMessage_RowUpdating", "Soft Message Table", ex.Message);
            }
        }
        

        /// <summary>
        ///  Soft Message datagrid Row Adding...functionality not required by user now
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void wdgSoftMessage_RowAdding(object sender, RowAddingEventArgs e)
        {
            //WebDataGrid _Wddatagrid = (WebDataGrid)sender;

            //try
            //{
            //    //Get user from sesion info
            //    SessionInfo objSessionInfo = new SessionInfo();
            //    objSessionInfo = (SessionInfo)Session["UserSessionData"];
            //    string _user = Convert.ToString(objSessionInfo.LoginName);

            //    GridRecord _grdrecord = _Wddatagrid.Rows[e.RowID.Index];
            //    HiddenField _hdnmessagetypeID = _grdrecord.Items[5].FindControl("hdnMessageTypeID") as HiddenField;
            //    HiddenField _hdnmessageconfigID = _grdrecord.Items[5].FindControl("hdnMessageConfigID") as HiddenField;

               
            //    long _MessageConfigID=Convert.ToInt64(_hdnmessageconfigID.Value);
            //    long _MessageTypeID = Convert.ToInt64(_hdnmessagetypeID.Value);

                

            //    SystemMessageManager objSysMessageManager = new SystemMessageManager();
            //    objSysMessageManager.InsertSystemMessageDetails(Convert.ToInt64(e.Values["SystemMessageID"]), Convert.ToInt64(_hdnmessageconfigID.Value), e.Values["SystemMessage"].ToString(), Convert.ToInt16(e.Values["MessageDuration"]), _MessageTypeID, e.Values["MessageDescription"].ToString(), _user, true);
            //    BindSoftMessageDataGrid();
            //}
            //catch (Exception ex)
            //{
            //    ErrorLoggerDAL.ErrorLog("wdgSoftMessage_RowAdding", "Soft Message Table", ex.Message);
            //}
        }

        #region SET PERMISSIONS

        private void setPermissions()
        {
            try
            {
                if (!objGroupPermission.EDITSOFTMESSAGES)
                {
                    wdgSoftMessage.Behaviors.EditingCore.Behaviors.CellEditing.Enabled = false;
                    //whgrdProperty.GridView.Behaviors.EditingCore.Behaviors.CellEditing.Enabled = false;
                    //whgrdProperty.Bands["PropertyID"].Behaviors.EditingCore.Behaviors.CellEditing.Enabled = false;

                    //whgrdProperty.GridView.Bands["PropertyID"].Behaviors.EditingCore.Behaviors.CellEditing.Enabled = false;

                }
                if (!objGroupPermission.ADDSOFTMESSAGES)
                {
                    //wdgSoftMessage.Behaviors.EditingCore.Behaviors.RowAdding.Enabled = false;
                    //whgrdProperty.GridView.Behaviors.EditingCore.Behaviors.RowAdding.Enabled = false;
                    //whgrdProperty.Bands["PropertyID"].Behaviors.EditingCore.Behaviors.RowAdding.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("setPermissions", "Soft Message table", ex.Message);
            }
        }

        #endregion
    }
}

    
