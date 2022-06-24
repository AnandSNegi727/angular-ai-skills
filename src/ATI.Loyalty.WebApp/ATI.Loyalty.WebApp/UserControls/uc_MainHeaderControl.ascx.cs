using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Data;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class MainHeaderControl : System.Web.UI.UserControl
    {
        private const string USER_SESSION_DATA = "UserSessionData";


        protected void Page_Load(object sender, EventArgs e)
        {
            LoggingManager.WriteInfo("MainHeaderControl load start");
            SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];

            PropertyDetailDAL propDetailDal = new PropertyDetailDAL();
            DataSet dsrows = propDetailDal.GetPropertyByPropID(Convert.ToInt32(Session["DefaultProp"].ToString())); ;
            ImgBadge.ToolTip = dsrows.Tables[0].Rows[0]["PropertyName"].ToString();
            Session["DefaultPropName"] = dsrows.Tables[0].Rows[0]["PropertyName"].ToString();

            if (Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]))
                ImgBadge.ImageUrl = "~/Images/redbadge.png";
            else
                ImgBadge.ImageUrl = "~/Images/greenbadge.png";

            loggedInUserName.InnerHtml = objSessionInfo?.LoginName;
            LoggingManager.WriteInfo("MainHeaderControl load end");
        }
    }
}