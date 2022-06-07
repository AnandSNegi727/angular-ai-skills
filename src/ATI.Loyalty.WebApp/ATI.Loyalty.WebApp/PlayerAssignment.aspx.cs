using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using System.IO;
using System.Data;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerAssignment : System.Web.UI.Page
    {
        #region Variable Declaration
        CorporateRewardManager manager;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                FailedPlayerIds.Visible = false;
                if (!IsPostBack)
                {
                    string FailedToUploadPlayerIds = string.Empty;
                    if (Session["Failed_Player_IDs"] != null)
                    {
                        FailedToUploadPlayerIds = Convert.ToString(Session["Failed_Player_IDs"]);
                        Session["Failed_Player_IDs"] = null;
                    }
                    //Loading the Active Results.
                    lnkActive_Click(null, null);

                    if (!string.IsNullOrEmpty(FailedToUploadPlayerIds))
                    {
                        var PlayerList = FailedToUploadPlayerIds.Split(',').ToArray();
                        var count = PlayerList.Count() > 0 ? PlayerList.Count() : 1;
                        FailedPlayerIds.InnerText = "Failed to upload " + count + " Player(s)";
                        FailedPlayerIds.Attributes.Add("Title", FailedToUploadPlayerIds);
                        FailedPlayerIds.Visible = true;
                    }
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "PlayerAssignment.aspx.cs", ex.Message);
            }

        }

        private void LoadPlayerAssignmentData()
        {
            try
            {
                lnkAll.CssClass = "LINKON";
                lnkActive.CssClass = lnkInactive.CssClass = "LINKOFF";
                PlayerAssignmentGrid.Behaviors.Paging.PageIndex = 0;
                ViewState["Filter"] = "lnkAll";

                CorporateRewardManager mgr = new CorporateRewardManager();
                CorporateRewardInfo corpReward = new CorporateRewardInfo();
                if (Session["CorporateRewardID"] != null)
                {
                    corpReward.CorporateRewardID = Convert.ToInt64(Session["CorporateRewardID"].ToString());
                    corpReward = mgr.GetPlayerCorporateRewardMapping(corpReward.CorporateRewardID, string.Empty);
                    if (corpReward != null)
                    {
                        List<PlayerAssignmentListValue> lstPlayerAssignment = GetPlayerAssignmentList(corpReward);

                        PlayerAssignmentGrid.DataSource = lstPlayerAssignment;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadPlayerAssignmentData", "PlayerAssignment.aspx.cs", ex.Message);
            }
        }


        protected void btnEditPlayerAssignment_Click(object sender, EventArgs e)
        {
            try
            {

                GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
                if (item != null)
                {

                    Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
                    if (gridRecord != null && gridRecord.Items != null && gridRecord.Items.Count > 0)
                    {
                        Session["Selected_Player_FullName"] = gridRecord.Items[0].Text.ToString();
                        Session["Selected_CorporateReward_Player"] = gridRecord.Items[1].Text.ToString();
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('VIEWPLAYER');", true);
                    }

                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEditPlayerAssignment_Click", "PlayerAssignment.aspx.cs", ex.Message);
            }
        }

        protected void btnUploadPlayerAssignmentList_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('BROWSE');", true);
        }



        protected void btnAddPlayerAssignment_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('ADD');", true);
        }

        protected void lnkActive_Click(object sender, EventArgs e)
        {
            try
            {
                lblInactve.Attributes.Remove("class");
                lblAll.Attributes.Remove("class");
                lblActve.Attributes.Remove("class");

                lblInactve.Attributes.Add("class", "btn bg-olive");
                lblAll.Attributes.Add("class", "btn bg-olive");
                lblActve.Attributes.Add("class", "btn bg-olive active");

                PlayerAssignmentGrid.Behaviors.Paging.PageIndex = 0;
                BindGrid(true, false);
                ViewState["Filter"] = "lnkActive";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkActive_Click", "PlayerAssignment.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
        }

        protected void lnkInactive_Click(object sender, EventArgs e)
        {
            try
            {
                lblInactve.Attributes.Remove("class");
                lblAll.Attributes.Remove("class");
                lblActve.Attributes.Remove("class");

                lblInactve.Attributes.Add("class", "btn bg-olive active");
                lblAll.Attributes.Add("class", "btn bg-olive");
                lblActve.Attributes.Add("class", "btn bg-olive");

                PlayerAssignmentGrid.Behaviors.Paging.PageIndex = 0;
                BindGrid(false, true);
                ViewState["Filter"] = "lnkInActive";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkInactive_Click", "PlayerAssignment.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
        }

        protected void lnkAll_Click(object sender, EventArgs e)
        {
            try
            {
                lblInactve.Attributes.Remove("class");
                lblAll.Attributes.Remove("class");
                lblActve.Attributes.Remove("class");

                lblInactve.Attributes.Add("class", "btn bg-olive");
                lblAll.Attributes.Add("class", "btn bg-olive active");
                lblActve.Attributes.Add("class", "btn bg-olive");

                PlayerAssignmentGrid.Behaviors.Paging.PageIndex = 0;
                BindGrid(false, false);
                ViewState["Filter"] = "lnkAll";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkAll_Click", "PlayerAssignment.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
        }

        private void BindGridAfterPagingAndFiltering()
        {
            long corporateRewardID = 0;
            corporateRewardID = Convert.ToInt64(Session["CorporateRewardID"].ToString());
            CorporateRewardManager mgr = new CorporateRewardManager();
            CorporateRewardInfo corpReward = mgr.GetPlayerCorporateRewardMapping(corporateRewardID, string.Empty);
            if (corpReward != null)
            {
                List<PlayerAssignmentListValue> lstPlayerAssignment = GetPlayerAssignmentList(corpReward);

                if (ViewState["Filter"].ToString() == "lnkActive")
                {
                    lstPlayerAssignment = lstPlayerAssignment.Where(x => x.Active == true).ToList();
                }
                else if (ViewState["Filter"].ToString() == "lnkInactive")
                {
                    lstPlayerAssignment = lstPlayerAssignment.Where(x => x.Active == false).ToList();
                }
                PlayerAssignmentGrid.DataSource = lstPlayerAssignment;
                PlayerAssignmentGrid.DataBind();
            }
        }

        protected void PlayerAssignmentGrid_DataFiltered(object sender, FilteredEventArgs e)
        {
            BindGridAfterPagingAndFiltering();
        }

        protected void PlayerAssignmentGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {
            BindGridAfterPagingAndFiltering();
        }

        protected void PlayerAssignmentGrid_ColumnSorted(object sender, SortingEventArgs e)
        {
            BindGridAfterPagingAndFiltering();
        }

        private void BindGrid(bool active, bool inactive)
        {
            try
            {
                manager = new CorporateRewardManager();
                CorporateRewardInfo corpReward = new CorporateRewardInfo();
                if (Session["CorporateRewardID"] != null)
                {
                    corpReward.CorporateRewardID = Convert.ToInt64(Session["CorporateRewardID"].ToString());
                    corpReward = manager.GetPlayerCorporateRewardMapping(corpReward.CorporateRewardID, string.Empty);
                    if (corpReward != null)
                    {
                        List<PlayerAssignmentListValue> lstPlayerAssignment = GetPlayerAssignmentList(corpReward);

                        if (active && lstPlayerAssignment.Count > 0)
                        {
                            lstPlayerAssignment = lstPlayerAssignment.Where(x => x.Active == true).ToList();
                        }
                        else if (inactive && lstPlayerAssignment.Count > 0)
                        {
                            lstPlayerAssignment = lstPlayerAssignment.Where(x => x.Active == false).ToList();
                        }

                        PlayerAssignmentGrid.ClearDataSource();
                        PlayerAssignmentGrid.DataSource = lstPlayerAssignment;
                        PlayerAssignmentGrid.DataBind();
                        lblError.Text = Convert.ToString(Session["isSomePlayerValid"]);
                        Session["isSomePlayerValid"] = null;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", "PlayerAssignment.aspx.cs", ex.Message);
            }
        }



        private List<PlayerAssignmentListValue> GetPlayerAssignmentList(CorporateRewardInfo corpReward)
        {
            List<PlayerAssignmentListValue> lstPlayerAssignment = new List<PlayerAssignmentListValue>();
            try
            {
                lstPlayerAssignment = corpReward.AssociatedPlayers.Select(x => new PlayerAssignmentListValue
                {
                    FIRSTNAME = x.FIRSTNAME,
                    UniversalPlayerId = x.UniversalPlayerId,
                    IsEarner = BoolHelper.ToStringExtended(x.IsEarner),
                    IsRedeemer = BoolHelper.ToStringExtended(x.IsRedeemer),
                    PropertyName = string.Empty,
                    Active = x.Active,
                }).ToList();

                var propList = corpReward.AssociatedProperties.Select(x => x.PropertyName).FirstOrDefault();

                lstPlayerAssignment.ForEach(x => x.PropertyName = propList);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerAssignmentList", "PlayerAssignment.aspx.cs", ex.Message);
            }
            return lstPlayerAssignment;
        }

        private class PlayerAssignmentListValue
        {
            public string FIRSTNAME { get; set; }
            public string UniversalPlayerId { get; set; }
            public string IsEarner { get; set; }
            public string IsRedeemer { get; set; }
            public string PropertyName { get; set; }
            public bool Active { get; set; }
        }




    }
    public static class BoolHelper
    {
        public static string ToStringExtended(this bool val)
        {
            if (val)
                return "Y";
            else
                return "N";
        }
    }
    public static class ListHelper
    {
        public static string ToStringExtended(this IList<String> list)
        {
            return string.Join(", ", list.ToArray());
        }
    }
}