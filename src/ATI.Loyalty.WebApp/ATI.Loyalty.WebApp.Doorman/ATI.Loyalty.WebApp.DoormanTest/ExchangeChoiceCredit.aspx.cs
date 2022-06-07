using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Sql;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Configuration;
using System.Web.UI;

namespace DoormanTest
{
    public partial class ExchangeChoiceCredit : System.Web.UI.Page
    {
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;

        SqlDbConnectFactory conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            string LoyaltyConnString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
            conn = new SqlDbConnectFactory(LoyaltyConnString);
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
            }
            else
            {
                objSessionInfo = new SessionInfo();
                objSessionInfo.LoginName = "TEST";
            }
            if (!Page.IsPostBack)
            {


                btnSlotPlay_Click(null, null);
            }
        }

        #region Main Tab
        protected void btnSlotPlay_Click(object sender, ImageClickEventArgs e)
        {
            ucExchangeFreeTableBet1.Visible = false;
            ucExchangeComp1.Visible = false;
            ucExchangeDefinition1.Visible = false;
            ucExchangeSlotPlay1.Visible = true;
            ucExchangeSlotPlay1.Reset();

            btnSlotPlay.ImageUrl = "Images/Exchange/buttonSlotPlay_ON.png";
            btnComp.ImageUrl = "Images/Exchange/buttonComp.png";
            btnFreeTableBet.ImageUrl = "Images/Exchange/buttonFreeTableBet.png";
            btnMatchPlay.ImageUrl = "Images/Exchange/buttonMatchPlay.png";
            btnDefinition.ImageUrl = "Images/Exchange/buttonDefinition.png";
        }

        protected void btnComp_Click(object sender, ImageClickEventArgs e)
        {
            ucExchangeSlotPlay1.Visible = false;
            ucExchangeFreeTableBet1.Visible = false;
            ucExchangeDefinition1.Visible = false;
            ucExchangeComp1.Visible = true;
            ucExchangeComp1.Reset();

            btnSlotPlay.ImageUrl = "Images/Exchange/buttonSlotPlay_ON.png";
            btnComp.ImageUrl = "Images/Exchange/buttonComp.png";
            btnFreeTableBet.ImageUrl = "Images/Exchange/buttonFreeTableBet.png";
            btnMatchPlay.ImageUrl = "Images/Exchange/buttonMatchPlay.png";
            btnDefinition.ImageUrl = "Images/Exchange/buttonDefinition.png";
        }

        protected void btnFreeTableBet_Click(object sender, ImageClickEventArgs e)
        {
            ucExchangeSlotPlay1.Visible = false;
            ucExchangeComp1.Visible = false;
            ucExchangeDefinition1.Visible = false;
            ucExchangeFreeTableBet1.Visible = true;
            ucExchangeFreeTableBet1.Reset();

            btnSlotPlay.ImageUrl = "Images/Exchange/buttonSlotPlay_ON.png";
            btnComp.ImageUrl = "Images/Exchange/buttonComp.png";
            btnFreeTableBet.ImageUrl = "Images/Exchange/buttonFreeTableBet.png";
            btnMatchPlay.ImageUrl = "Images/Exchange/buttonMatchPlay.png";
            btnDefinition.ImageUrl = "Images/Exchange/buttonDefinition.png";
        }

        protected void btnDefinition_Click(object sender, ImageClickEventArgs e)
        {
            ucExchangeSlotPlay1.Visible = false;
            ucExchangeComp1.Visible = false;
            ucExchangeFreeTableBet1.Visible = false;
            ucExchangeDefinition1.Visible = true;
            ucExchangeDefinition1.Reset();

            btnSlotPlay.ImageUrl = "Images/Exchange/buttonSlotPlay.png";
            btnComp.ImageUrl = "Images/Exchange/buttonComp.png";
            btnFreeTableBet.ImageUrl = "Images/Exchange/buttonFreeTableBet.png";
            btnMatchPlay.ImageUrl = "Images/Exchange/buttonMatchPlay.png";
            btnDefinition.ImageUrl = "Images/Exchange/buttonDefinition_ON.png";
        }
        #endregion

        protected void btnMatchPlay_Click(object sender, ImageClickEventArgs e)
        {
            ucExchangeSlotPlay1.Visible = false;
            ucExchangeComp1.Visible = false;
            ucExchangeDefinition1.Visible = false;
            ucExchangeFreeTableBet1.Visible = false;

            btnSlotPlay.ImageUrl = "Images/Exchange/buttonSlotPlay.png";
            btnComp.ImageUrl = "Images/Exchange/buttonComp.png";
            btnFreeTableBet.ImageUrl = "Images/Exchange/buttonFreeTableBet.png";
            btnMatchPlay.ImageUrl = "Images/Exchange/buttonMatchPlay_ON.png";
            btnDefinition.ImageUrl = "Images/Exchange/buttonDefinition.png";

        }

     }
}