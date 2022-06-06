using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class TripViewsConfiguration : System.Web.UI.Page
    {
        #region Private Variables

        private GroupPermissionInfo groupPermission = null;

        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            //TODO 


            //if (Session["GROUPPERMISSIONS"] != null)
            //{
            //    groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            //}

            //if (groupPermission != null && groupPermission.MANAGETRIPDEFINITION)
            //{

            //}
            //else
            //{
            //    Response.Redirect("Error.aspx");
            //}
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
           
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
           
        }
    }
}