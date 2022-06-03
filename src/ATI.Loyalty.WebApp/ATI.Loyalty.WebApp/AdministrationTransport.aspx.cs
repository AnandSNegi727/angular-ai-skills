using System;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class AdministrationTransport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)

        {
            lnkTierdCmsn.AddCssClass("active");
            ifrContent.Attributes.Add("src", "BUSAdminTieredCommission.aspx");
        }
        protected void lnkTabPage_Click(object sender, EventArgs e)
        {
            lnkTierdCmsn.RemoveCssClass("active");
            lnkltrTmplts.RemoveCssClass("active");
            lnkTpe.RemoveCssClass("active");
            lnkLgo.RemoveCssClass("active");

            var linkId = ((LinkButton)sender).ID;
            switch (linkId)
            {
                case "lnkTierdCmsn":
                    // Tiered Commission
                    lnkTierdCmsn.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "BUSAdminTieredCommission.aspx");
                    break;
                case "lnkltrTmplts":
                    lnkltrTmplts.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "BUSAdminLetterTemplates.aspx");
                    break;
                case "lnkTpe":
                    // Commission Type
                    lnkTpe.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "BUSAdminType.aspx");
                    break;
                case "lnkLgo":
                    lnkLgo.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "BUSAdminLogo.aspx");
                    break;

            }
        }
    }
}