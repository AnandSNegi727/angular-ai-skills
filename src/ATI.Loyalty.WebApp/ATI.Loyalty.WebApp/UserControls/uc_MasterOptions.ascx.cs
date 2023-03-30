using ATI.Loyalty.Models.BO.Group;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_MasterOptions : BaseUserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            BindingDropDownOptions();
            BindListItems();
        }

        private void BindingDropDownOptions()
        {
            List<GroupMasterConfiguration> groupMasterConfigurations = new List<GroupMasterConfiguration>();
            groupMasterConfigurations.Add(new GroupMasterConfiguration { ConfigName = "Catering", MasterConfigID = 1 });
            groupMasterConfigurations.Add(new GroupMasterConfiguration { ConfigName = "Venue", MasterConfigID = 1 });
            ddlOption.DataSource = groupMasterConfigurations;
            ddlOption.DataTextField = "ConfigName";
            ddlOption.DataValueField = "MasterConfigID";
            ddlOption.DataBind();
        }

        private void BindListItems()
        {
            List<GroupMasterConfigurationDetail> details = new List<GroupMasterConfigurationDetail>();
            details.Add(new GroupMasterConfigurationDetail { MasterConfigID = 1, Active = true, MasterConfigDetailID = 1, OptionDescription = "test", OptionName = "test" });
            lstData.DataSource = details;
            lstData.DataTextField = "OptionName";
            lstData.DataValueField = "MasterConfigDetailID";
            lstData.DataBind();
        }
    }
}