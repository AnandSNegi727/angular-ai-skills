using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class RainmakerPropertyConfiguration : System.Web.UI.Page
    {
        GroupPermissionInfo _objGroupPermission;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserSessionData"] == null)
                {
                    Response.Redirect("Login.aspx", false);
                }
                if (Session["UserSessionData"] == null)
                {
                    Response.Redirect("Login.aspx", false);
                }

                
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }

                if (!_objGroupPermission.RAINMAKER_VIEWPROPERTY)
                {
                    lnkRainMakr.Visible = false;
                }

                if (!_objGroupPermission.RAINMAKER_VIEWPROPERTYGROUP)
                {
                    lnkPrprtyGrp.Visible = false;
                }

                if (!IsPostBack)
                {
                    if (_objGroupPermission.RAINMAKER_VIEWPROPERTY)
                    {
                        ifrContent.Attributes.Add("src", "RainmakerProperty.aspx");
                        hdnTabName.Value = "ctl00_ContentPlaceHolder1_dvRainmakerProperty";
                        hdnTabOrder.Value = "1";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "ChangeColor", "ChangeColor('" + hdnTabName.Value + "');", true);
                    }
                    else if (_objGroupPermission.RAINMAKER_VIEWPROPERTYGROUP)
                    {
                        ifrContent.Attributes.Add("src", "RainmakerPropertyGroup.aspx");
                        hdnTabName.Value = "ctl00_ContentPlaceHolder1_dvRainmakerPropertGroup";
                        hdnTabOrder.Value = "2";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "ChangeColor", "ChangeColor('" + hdnTabName.Value + "');", true);
                    }
                    else
                    {
                        string Msg = "User does not have permissions to use this function";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Rainmaker Property", "PumaMessage('" + Msg + "', 'Rainmaker Property');", true);
                        return;
                    }
                }

               ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "RainmakerPropertyConfiguration.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
        }

        protected void lnkTabPage_Click(object sender, EventArgs e)
        {
            try
            {
                lnkRainMakr.RemoveCssClass("active");
                lnkPrprtyGrp.RemoveCssClass("active");

                var linkId = ((LinkButton)sender).ID;
                switch (linkId)
                {
                    case "lnkRainMakr":
                        ifrContent.Attributes.Add("src", "RainmakerProperty.aspx");
                        lnkRainMakr.AddCssClass("active");
                        hdnTabName.Value = "ctl00_ContentPlaceHolder1_dvRainmakerProperty";
                        hdnTabOrder.Value = "1";
                        break;
                    case "lnkPrprtyGrp":
                        ifrContent.Attributes.Add("src", "RainmakerPropertyGroup.aspx");
                        lnkPrprtyGrp.AddCssClass("active");
                        hdnTabName.Value = "ctl00_ContentPlaceHolder1_dvRainmakerPropertGroup";
                        hdnTabOrder.Value = "2";
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkTabPage_Click", "RainmakerPropertyConfiguration.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
        }
    }
}