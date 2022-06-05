using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using Infragistics.Web.UI.GridControls;
using Infragistics.Web.UI.LayoutControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManagePurgeException : System.Web.UI.Page
    {

        #region PUBLIC DECLARATIONS
        SessionInfo _objSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        readonly PurgeExceptionDAL _dal = new PurgeExceptionDAL();
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    SetPermissions();
                }
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;
                    
                }
                BindGrid();
                AuthorizeExt1.UserControlCloseButtonClicked += new
                    EventHandler(AuthorizeExt1_UserControlCloseButtonClicked);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "PurgeException", ex.Message);
            }
            lblError1.Text = string.Empty;
        }
        #endregion

        #region SET PERMISSIONS
        private void SetPermissions()
        {
            try
            {
                if (!_objGroupPermission.PURGEEXCEPTIONVIEW)
                    Response.Redirect("Home.aspx");

                btnAddPurgeException.Visible = _objGroupPermission.PURGEEXCEPTIONADD;
                btnDeletePurgeException.Visible = _objGroupPermission.PURGEEXCEPTIONDELETE;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("setPermissions", "Configuration TheoWinRange", ex.Message);
            }
        }
        #endregion

        private void BindGrid()
        {
            try
            {
                DataSet dsException = _dal.GetAllPurgeException();
                if (dsException != null && dsException.Tables[0].Rows.Count > 0)
                {
                    wdgPurgeException.DataSource = dsException;
                    wdgPurgeException.DataBind();
                }
                else
                {
                    lblError1.Text = "No Data Found";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", "PurgeException", ex.Message);
            }
        }

        protected void btnAdd_OnClick(object sender, EventArgs e)
        {
            wdwPopup.Header.CaptionText = "Purge Exception";            
            pnlAddPlayer.Visible = true;
            pnlAuthorize.Visible = false;
            AuthorizeExt1.Refresh();
            txtUniversalPlayerId.Text = String.Empty;
            BtnCancel.Text = "Cancel";
            btnSearchUniversalPlayerId.Visible = true;
            lblError2.Text = string.Empty;
            trAddUniversalPlayerInfo.Visible = true;
            wdwPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void btnDelete_OnClick(object sender, EventArgs e)
        {
            try
            {
                GridRecord gr = wdgPurgeException.Behaviors.Selection.SelectedRows[0];
                var onekey = gr.DataKey.GetValue(0);
                //Prepare Entity
                var objEntity = new PurgeException
                {
                    UniversalPlayerId = Convert.ToString(onekey.ToString()),
                    Active = false
                };

                AuthorizeExt1.Refresh();
                var overridedal = new OverrideDAL();
                UC_X_OverrideType overridetype = overridedal.GetUC_X_OverrideTypeList((long)OverRideType.PurgeException)[0];

                if (overridetype.RequireComment || overridetype.RequirePassword || overridetype.RequireReason ||
                    overridetype.ShowComment || overridetype.ShowPassword || overridetype.ShowReason)
                {
                    AuthorizeExt1.Process(objEntity, overridetype);
                    pnlAddPlayer.Visible = false;
                    pnlAuthorize.Visible = true;
                    wdwPopup.Header.CaptionText = "AUTHORIZATION";
                    wdwPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                else
                {
                    _dal.DeletePurgeException(objEntity);
                    BindGrid();
                }
            }            
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnDelete_OnClick", "PurgeException", ex.Message);
            }
        }

        protected void btnSearchUniversalPlayerId_OnClick(object sender, EventArgs e)
        {
            try
            {
                //Prepare Entity
                var objEntity = new PurgeException
                {
                    UniversalPlayerId = Convert.ToString(txtUniversalPlayerId.Text),
                    Active = true
                };

                var overridedal = new OverrideDAL();
                UC_X_OverrideType overridetype = overridedal.GetUC_X_OverrideTypeList((long)OverRideType.PurgeException)[0];

                if (overridetype.RequireComment || overridetype.RequirePassword || overridetype.RequireReason ||
                    overridetype.ShowComment || overridetype.ShowPassword || overridetype.ShowReason)
                {
                    wdwPopup.Header.CaptionText = "AUTHORIZATION";
                    AuthorizeExt1.Process(objEntity, overridetype);
                    pnlAddPlayer.Visible = false;
                    pnlAuthorize.Visible = true;
                }
                else
                {
                    DataSet result = _dal.InsertPurgeException(objEntity);
                    if (Convert.ToInt64(result.Tables[0].Rows[0]["result"]) > 0)
                    {
                        lblError2.Text =
                            string.Format(
                                objEntity.Active
                                    ? "{0} {1} has been added to the Purge Exception List"
                                    : "{0} {1} has been removed from the Purge Exception List",
                                result.Tables[0].Rows[0]["PlayerName"],
                                result.Tables[0].Rows[0]["UniversalPlayerId"]);
                        BtnCancel.Text = "Close";
                        btnSearchUniversalPlayerId.Visible = false;
                        trAddUniversalPlayerInfo.Visible = false;
                    }
                    else if (Convert.ToInt64(result.Tables[0].Rows[0]["result"]) == -1)
                    {
                        lblError2.Text = objEntity.Active
                            ? "Player already exist's in Purge Exception List"
                            : "An exception has occured please contact IT admin.";                      
                    }
                    else if (Convert.ToInt64(result.Tables[0].Rows[0]["result"]) == -2)
                    {
                        lblError2.Text = objEntity.Active
                            ? "Player Not Found!"
                            : "An exception has occured please contact IT admin.";                     
                    }                   
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSearchUniversalPlayerId_OnClick", "PurgeException", ex.Message);
            }          
        }

        private void AuthorizeExt1_UserControlCloseButtonClicked(object sender, EventArgs e)
        {
            Response.Redirect("PurgeException.aspx", true);
        }

        protected void BtnCancel_OnClick(object sender, EventArgs e)
        {
            AuthorizeExt1.Refresh();
            BindGrid();
            wdwPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }    
    }
}