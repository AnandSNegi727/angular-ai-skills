using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.Data.Achiever;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
    public partial class ucDashboardAchiever : System.Web.UI.UserControl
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
        //        if (_avEvent.Count > index)
        //        {
        //            pnlAchiever.Visible = true;
        //            lblRedeem.Text = _avEvent[index].RedemptionType;
        //            lblEventName.Text = _avEvent[index].EventName;
        //            lstPrize.DataSource = achieverDAL.ListEarnedAchieverEventPrizes(_avEvent[index].AchieverEventID);
        //            lstPrize.DataTextField = "Name";
        //            lstPrize.DataBind();

        //            lblIndex.Text = string.Format("{0}/{1}", index + 1, _avEvent.Count());
        //            btnBack1.Enabled = (index > 0);
        //            btnNext1.Enabled = (index < _avEvent.Count() - 1);
        //        }
        //        else
        //        {
        //            pnlAchiever.Visible = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog("DisplayEarned", "DashBoardAchiever_Popup", ex.Message);
        //    }
        //}


        //protected void btnBack1_Click(object sender, EventArgs e)
        //{
        //    hidEventIndex.Value = Convert.ToString(Convert.ToInt32(hidEventIndex.Value) - 1);
        //    DisplayEarned();
        //}

        //protected void btnNext1_Click(object sender, EventArgs e)
        //{
        //    hidEventIndex.Value = Convert.ToString(Convert.ToInt32(hidEventIndex.Value) + 1);
        //    DisplayEarned();
        //}

        //public int VoidAchiever(string UpdatedBy)
        //{
        //    int rt=-1;
        //    if (Session["str_UniversalPlayerID"] != null)
        //    {
        //        string str_UniversalPlayerID = Convert.ToString(Session["str_UniversalPlayerID"]);
        //        int index = Convert.ToInt32(hidEventIndex.Value);
        //        rt=achieverDAL.VoidAchiever(UpdatedBy, _avEvent[index].AchieverEventID);
        //        _avEvent = achieverDAL.ListEarnedAchieverEvents(str_UniversalPlayerID, 10000, 1);
        //        Session["POPUPAchiever"] = _avEvent;
        //        hidEventIndex.Value = "0";
        //        DisplayEarned();
        //    }
        //    return rt;
        //}
    }
}