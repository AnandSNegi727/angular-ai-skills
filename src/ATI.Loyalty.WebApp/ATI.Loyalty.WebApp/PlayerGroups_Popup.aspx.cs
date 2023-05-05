using ATI.Loyalty.Models.BO.GroupsAndRewards;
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
    public partial class PlayerGroups_Popup : BasePage
    {
        private List<PlayerGroupParticipationFlags> _playerGroupParticipationFlags = new List<PlayerGroupParticipationFlags>();
        public bool CanViewGroupMasterPage { get; set; }
        public void BindRepeater(List<PlayerGroupParticipationFlags> playerGroupParticipationFlags)
        {
            repeaterPlayerGroups.DataSource = playerGroupParticipationFlags;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            _playerGroupParticipationFlags = (List<PlayerGroupParticipationFlags>)Session["PlayerGroups"];
            BindRepeater(_playerGroupParticipationFlags);
        }

        protected void repeaterPlayerGroups_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {

        }

        protected void hdnGroupMasterID_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}