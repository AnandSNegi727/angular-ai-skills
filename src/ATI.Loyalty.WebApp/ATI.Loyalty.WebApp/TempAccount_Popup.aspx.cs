using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class TempAccount_Popup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Edit_Click(object sender, EventArgs e)
        {
            // Add/Edit PlayerId ID Page needed
            Session["TempPlayer"] = true;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "RedirectParent", "RedirectParent();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
        }

        protected void btnIgnore_Click(object sender, EventArgs e)
        {

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
        }
    }
}