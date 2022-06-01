using ATI.Loyalty.WebApp.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class EditCorporateReward_Popup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    string CorporateRewardName = Convert.ToString(Session["CorporateRewardName"]);

                    Headertag.InnerHtml = string.Format("<span><a class='breadcrumb' href='CorporateRewards.aspx?cid={0}'>Corporate Rewards</a></span>" +
                                                   "<span>  >>  </span><span><a class='breadcrumb'>{1}</a></span>", CorporateRewardName, CorporateRewardName);
                    
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "doTimerSync", "doTimerSync();", true);
                    ifrContent.Attributes.Add("src", "AddCorporateRewards.aspx");
                    hdnTabName.Value = "ctl00_ContentPlaceHolder1_dvCompanyInfo";
                    hdnTabOrder.Value = "1";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "ChangeColor", "ChangeColor('" + hdnTabName.Value + "');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "EditCorporateReward_Popup.aspx.cs", ex.Message);
                
            }
        }

        protected void lnkTabPage_Click(object sender, EventArgs e)
        {
            try
            {
                lnkCompanyInfo.RemoveCssClass("active");
                lnkPlayerAssignment.RemoveCssClass("active");
                lnkBalanceRundown.RemoveCssClass("active");
                lnkRewardMatrix.RemoveCssClass("active");

                var linkId = ((LinkButton)sender).ID;

                switch (linkId)
                {
                    case "lnkCompanyInfo":
                        //CorporateRewards
                        lnkCompanyInfo.AddCssClass("active");
                        ifrContent.Attributes.Add("src", "AddCorporateRewards.aspx");
                        break;
                    case "lnkPlayerAssignment":
                        //PlayerAssignment
                        lnkPlayerAssignment.AddCssClass("active");
                        ifrContent.Attributes.Add("src", "PlayerAssignment.aspx");
                        break;
                    case "lnkBalanceRundown":
                        //BalanceRunDown 
                        lnkBalanceRundown.AddCssClass("active");
                        ifrContent.Attributes.Add("src", "CorporateRewardsBalanceRundownScreen.aspx");
                        break;
                    case "lnkRewardMatrix":
                        //CorporateRewardMatrix
                        lnkRewardMatrix.AddCssClass("active");
                        ifrContent.Attributes.Add("src", "CorporateRewardMatrix.aspx");
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkTabPage_Click", "EditCorporateReward_Popup.aspx.cs", ex.Message);
            }
        }
      
    }
}