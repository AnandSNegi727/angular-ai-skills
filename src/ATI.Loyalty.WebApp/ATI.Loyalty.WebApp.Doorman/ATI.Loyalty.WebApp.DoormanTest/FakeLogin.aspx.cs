using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Authentication;

namespace DoormanTest
{
    public partial class FakeLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string adsgroup = "UC_Admin";
            UserSessionManager objUserSessionManager = new UserSessionManager();
            UserSessionInfo objUserSessionInfo = new UserSessionInfo();

            objUserSessionInfo.Userid = "DoormanTest";
            objUserSessionInfo.UpdatedDate = DateTime.Now;
            objUserSessionInfo.UpdatedBy = "DoormanTest";
            objUserSessionInfo.LoginDateTime = DateTime.Now;
            objUserSessionInfo.LastActivitydatetime = DateTime.Now;
            objUserSessionInfo.IPAddress = "127.0.0.1";
            objUserSessionInfo.UserGroups = adsgroup;

            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo.SessionId = "1";
            objSessionInfo.LoginName = "DoormanTest";
            objSessionInfo.ADGroupSites = "1,2,6";
            objSessionInfo.ADGroups = adsgroup;
            objSessionInfo.ADGroupName = "Demo";
            objSessionInfo.GlobalPrivilege = true;
            objSessionInfo.lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo.lstActiveDirGrpInfo.Add(new ActiveDirectoryGroupInfo() { GroupName = "Demo" });
            Session["UserSessionData"] = objSessionInfo;

            Session["ADGroupList"] = adsgroup;
            Session["DefaultProp"] = "1";

            GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
            GroupPermissionInfo ObjGroupPermission = objGroupPermissionManager.GetFilteredGroupPermissions(adsgroup, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
            Session["GROUPPERMISSIONS"] = ObjGroupPermission;

            Response.Redirect("ManageDoormanCalendar.aspx");
        }
    }
}