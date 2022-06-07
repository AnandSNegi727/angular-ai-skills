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
using BUSINESS.DAL;
using BUSINESS.Manager;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
    public partial class ViewPropertyDisassosciatedPersons_Popup : Page
    {
        #region Variable Declaration

        private readonly PropertyDAPPlanDAL _objPropDapdal = new PropertyDAPPlanDAL();

        public long PlayerId
        {
            get { return ViewState["PlayerID"] == null ? 0 : (long)ViewState["PlayerID"]; }
            set { ViewState["PlayerID"] = value; }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            if (Session["PlayerId"] == null) return;

            PlayerId = Convert.ToInt64(Session["PlayerId"]);
            BindDAPdetails(PlayerId);
        }

        /// <summary>
        /// Bind Prod86 Details
        /// </summary>
        /// <param name="playerId"></param>
        private void BindDAPdetails(long playerId)
        {
            try
            {
                DataSet dsProp86 = _objPropDapdal.GetPropertyDAPbyPlayerID(playerId);

                if (dsProp86 != null)
                {
                    if (dsProp86.Tables[0].Rows.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "PageCancel", "Cancel('No DAP');", true);
                    }
                    else
                    {
                        dsProp86.Tables[0].DefaultView.Sort = "PropertyName ASC";
                        wdgDAP.DataSource = dsProp86.Tables[0].DefaultView;
                        wdgDAP.DataBind();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDAPdetails", "ViewDisassosciatedPersons_Popup", ex.Message);
            }
        }

        protected void wdgDAP_PageIndexChanged(object sender, PagingEventArgs e)
        {
            BindDAPdetails(PlayerId);
        }
    }
}
