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
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class PropertyPlay_Popup : System.Web.UI.Page
    {
        long PlayerId = 0;

        protected void Page_Load(object sender, EventArgs e)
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

    }
}
