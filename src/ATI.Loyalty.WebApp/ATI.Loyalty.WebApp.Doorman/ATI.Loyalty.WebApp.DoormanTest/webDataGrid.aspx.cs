using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.Data.Achiever;
using ATI.Loyalty.Rewards.DAL;

namespace DoormanTest
{
    public partial class webDataGrid : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["EventID"] = 10;
                Session["BlackList"] = true;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Session["EventID"] = 58;
            Session["BlackList"] = false;
        }
    }


    //public class CustomerLogic
    //{
    //    private AchieverDAL dal = new AchieverDAL();
    //    public List<PlayerAchieverEventInvitation> GetSubsetOfEmployees(int startRows, int maxRows, long EventID, Boolean Blacklist)
    //    {
    //        return dal.ListInvitedPlayers(EventID, Blacklist, maxRows, startRows / maxRows + 1);
    //    }
    //    public int GetEmployeeCount(long EventID, Boolean Blacklist)
    //    {
    //        return 5019;
    //    }
    //}
}