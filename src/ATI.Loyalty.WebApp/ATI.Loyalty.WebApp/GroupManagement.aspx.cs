using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupManagement : BasePage
    {        
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        
        protected void groupsTab_OnClick(object sender, EventArgs e)
        {

        }

        protected void masterOptionTab_OnClick(object sender, EventArgs e)
        {

        }

        
        protected void btnAddGroup_Click(object sender, EventArgs e)
        {

        }
    }

    public class GroupDefinition
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public string GroupType { get; set; }        
        public string ContactName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Status { get; set; }
    }
}