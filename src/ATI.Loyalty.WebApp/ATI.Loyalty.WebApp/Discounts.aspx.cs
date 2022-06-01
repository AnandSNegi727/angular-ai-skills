using System;
using ATI.Loyalty.WebApp.Business;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class Discount : System.Web.UI.Page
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

                //Applying Permissions.
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }

                if (!_objGroupPermission.REVENUECENTERGROUPDISCMAPVIEW)
                {
                    btnRevenueCntr.Visible = false;
                }

                if(!_objGroupPermission.VIEWDISCOUNTS)
                {
                    btnDiscount.Visible = false;
                }
                if (!IsPostBack)
                {
                    if (_objGroupPermission.VIEWDISCOUNTS)
                    {
                        ifrContent.Attributes.Add("src", "DiscountDetails.aspx");
                        btnDiscount.AddCssClass("active");
                    }
                    else if(_objGroupPermission.REVENUECENTERGROUPDISCMAPVIEW)
                    {
                        ifrContent.Attributes.Add("src", "DiscountsRevenueCenterGroupMapping_Popup.aspx");
                        btnRevenueCntr.AddCssClass("active");
                    }
                }

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Discounts.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);

            }
        }

        protected void lnkTabPage_Click(object sender, EventArgs e)
        {
            try
            {
                btnDiscount.RemoveCssClass("active");
                btnRevenueCntr.RemoveCssClass("active");

                var linkId = ((LinkButton)sender).ID;

                switch (linkId)
                {
                    case "btnDiscount":
                        //CorporateRewards
                        btnDiscount.AddCssClass("active");
                        ifrContent.Attributes.Add("src", "DiscountDetails.aspx");
                        break;
                    case "btnRevenueCntr":
                        //PlayerAssignment
                        btnRevenueCntr.AddCssClass("active");
                        ifrContent.Attributes.Add("src", "DiscountsRevenueCenterGroupMapping_Popup.aspx");
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkTabPage_Click", "Discount.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
        }
    }
}