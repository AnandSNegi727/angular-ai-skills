using System;
using ATI.Loyalty.WebApp.Business;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class Discount : BasePage
    {
        GroupPermissionInfo _objGroupPermission;
        SessionInfo objSessionInfo;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                
                if (this.ValidatePageOnInitialization("VIEWDISCOUNTS", "View Discounts ", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
                {
                                   
                    if (!_objGroupPermission.REVENUECENTERGROUPDISCMAPVIEW)
                    {
                        btnRevenueCntr.Visible = false;
                    }

                    if (!_objGroupPermission.VIEWDISCOUNTS)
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
                        else if (_objGroupPermission.REVENUECENTERGROUPDISCMAPVIEW)
                        {
                            ifrContent.Attributes.Add("src", "DiscountsRevenueCenterGroupMapping_Popup.aspx");
                            btnRevenueCntr.AddCssClass("active");
                        }
                    }

                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Discounts.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);

            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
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