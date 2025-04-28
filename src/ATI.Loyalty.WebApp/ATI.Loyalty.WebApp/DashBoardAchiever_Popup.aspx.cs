using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data.Achiever;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardAchiever_Popup : System.Web.UI.Page
    {
        //private List<EarnedAchieverEvent> _avEvent;
        //AchieverDAL achieverDAL = new AchieverDAL();
        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    if (Session["str_UniversalPlayerID"] != null)
        //    {
        //        string str_UniversalPlayerID = Convert.ToString(Session["str_UniversalPlayerID"]);
        //        int PlayerId = Convert.ToInt32(Session["PlayerId"]);

        //        if (!IsPostBack)
        //        {
        //            _avEvent = achieverDAL.ListEarnedAchieverEvents(str_UniversalPlayerID, 10000, 1);
        //            Session["POPUPAchiever"] = _avEvent;
        //            hidEventIndex.Value = "0";
        //            DisplayEarned();
        //        }
        //        else
        //        {
        //            _avEvent = (List<EarnedAchieverEvent>)Session["POPUPAchiever"];
        //        }
        //    }
        //}

        //private void DisplayEarned()
        //{
        //    try
        //    {
        //        int index = Convert.ToInt32(hidEventIndex.Value);
        //        lblRedeem.Text = _avEvent[index].RedemptionType;
        //        lblEventName.Text = _avEvent[index].EventName;
        //        lstPrize.DataSource = achieverDAL.ListEarnedAchieverEventPrizes(_avEvent[index].AchieverEventID);
        //        lstPrize.DataTextField = "Name";
        //        lstPrize.DataBind();

        //        lblIndex.Text = string.Format("{0}/{1}", index + 1, _avEvent.Count());
        //        btnBack.Visible = (index > 0);
        //        btnNext.Visible = (index < _avEvent.Count() - 1);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog("DisplayEarned", "DashBoardAchiever_Popup", ex.Message);
        //    }
        //}

        //protected void btnNext_Click(object sender, ImageClickEventArgs e)
        //{
        //    hidEventIndex.Value = Convert.ToString(Convert.ToInt32(hidEventIndex.Value) + 1);
        //    DisplayEarned();
        //}

        //protected void btnBack_Click(object sender, ImageClickEventArgs e)
        //{
        //    hidEventIndex.Value = Convert.ToString(Convert.ToInt32(hidEventIndex.Value) - 1);
        //    DisplayEarned();
        //}

    }
}
