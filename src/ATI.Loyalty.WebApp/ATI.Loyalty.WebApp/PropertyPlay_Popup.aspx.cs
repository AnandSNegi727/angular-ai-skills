using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class PropertyPlay_Popup : BasePage
    {
        #region Variables
        long PlayerId = 0;
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo = null;
        #endregion Variables

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("VIEWPROPPLAY", "PROPERTY PLAY POPUP", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {

                if (Session["UserSessionData"] == null)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "LogoutToMain();", true);
                }
                else
                {
                    if (Session["PlayerId"] != null)
                        PlayerId = Convert.ToInt64(Session["PlayerId"].ToString());
                    BindGrid(PlayerId);
                }
            }
        }

        #region BindPropertyPlayGrid
        private void BindGrid(long PlayerId)
        {
            {
                try
                {
                    PropertyPlayManager _propertyPlayManager = new PropertyPlayManager();
                    DataSet dsPropertyPlay = _propertyPlayManager.GetPropertyPlay(PlayerId);

                    if (dsPropertyPlay != null)
                    {
                        if (dsPropertyPlay.Tables[0].Rows.Count > 0)
                        {
                            wdgPropertyPlay.DataSource = dsPropertyPlay;
                            wdgPropertyPlay.DataBind();
                        }
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("BindPropertyPlayGrid", "PropertyPlay_Popup", ex.Message);
                }
            }
        }
        #endregion

        protected void GrdPropertyPlay_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            //GrdPropertyPlay.PageIndex = e.NewPageIndex;
            //GrdPropertyPlay.DataBind();
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

    }
}
