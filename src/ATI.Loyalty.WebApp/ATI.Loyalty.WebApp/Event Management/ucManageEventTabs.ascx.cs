using ATI.Loyalty.WebApp.Entity;
using System;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class UcManageEventTabs : System.Web.UI.UserControl
    {
        private GroupPermissionInfo _groupPermission = null;
        public LinkButton MasterEventButton { get { return btnMasterEvent; } }
        public LinkButton ScheduleButton { get { return btnSchedule; } }
        public LinkButton EventTypeButton { get { return btnEventType; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            HighlightTab();
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                if (_groupPermission != null)
                {
                    btnMasterEvent.Visible = _groupPermission.EBM_MASTEREVENTTABVIEW;
                    btnEventType.Visible = _groupPermission.EBM_EVENTTYPETABVIEW;
                    btnSchedule.Visible = _groupPermission.EBM_SCHEDULETABVIEW;
                }
            }
        }

        public void btnCommon_Click(object sender, EventArgs e)
        {
            var btn = (LinkButton)sender;
            if (btn.Visible)
            {
                switch (btn.ID)
                {
                    case "btnMasterEvent":
                        btnMasterEvent.CssClass += " active";
                        Response.Redirect("EVTManageEvents.aspx", false);
                        break;
                    case "btnSchedule":
                        btnSchedule.CssClass += " active";
                        Response.Redirect("EVTEventScheduleSummary.aspx", false);
                        break;
                    case "btnEventType":
                        btnEventType.CssClass += " active";
                        Response.Redirect("EVTEventType.aspx", false);
                        break;
                }
            }
        }

        private void HighlightTab()
        {
            if (Request.Url.AbsolutePath.Contains("EVTManageEvents"))
            {
                btnMasterEvent.CssClass += " active";
            }
            if (Request.Url.AbsolutePath.Contains("EVTEventScheduleSummary"))
            {
                btnSchedule.CssClass += " active";
            }
            if (Request.Url.AbsolutePath.Contains("EVTEventType"))
            {
                btnEventType.CssClass += " active";
            }
        }
    }
}