using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Infragistics.Web.UI.GridControls;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Resources;

namespace ATI.Loyalty.WebApp
{
    public partial class CorporateRewards : System.Web.UI.Page
    {
        #region Private Constants
        private const string CORPORATE_REWARD_NAME = "CorporateRewardName";
        private const string CORPORATE_REWARD_ID = "CorporateRewardID";
        private const string NAME = "Name";
        private const string CALL_POP_UP = "CallPopUp";
        private const string CORPORATE_REWARD = "Corporate Reward";
        private const string PROGRESS_HIDE = "dvProgressHide";
        #endregion

        #region Variable Declaration
        CorporateRewardManager manager;
        private GroupPermissionInfo groupPermission = null;
        List<CorporateRewardInfo> corporateRewards;
        #endregion

        #region Protected Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserSessionData"] == null)
                {
                    Response.Redirect("Login.aspx", false);
                }

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }

                // if (groupPermission != null && groupPermission.VIEWCORPREWARD)
                // {
                if (!IsPostBack)
                {
                    Session["CorporateRewardID"] = null;
                    Session["CorporateRewardName"] = null;
                    lnkActive_Click(null, null);
                    ViewState["Filter"] = "lnkActive";
                }
                //}
                //else
                //{
                //    List<CorporateRewardInfo> lstCorp = new List<CorporateRewardInfo>();
                //    corporateRewardGrid.DataSource = lstCorp;
                //    string Msg = "User is not allowed to view Corporate Rewards.";
                //    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Corporate Reward", "PumaMessage('" + Msg + "', 'Corporate Reward');", true);
                //}
            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "CorporateRewards.aspx.cs", ex.Message);
            }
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

                corporateRewardGrid.Behaviors.Paging.PageIndex = 0;
                BindGrid(true, false);
                ViewState["Filter"] = "lnkActive";

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkActive_Click", "CorporateRewards.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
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

                corporateRewardGrid.Behaviors.Paging.PageIndex = 0;
                BindGrid(false, true);
                ViewState["Filter"] = "lnkInActive";

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkInactive_Click", "CorporateRewards.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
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

                corporateRewardGrid.Behaviors.Paging.PageIndex = 0;
                BindGrid(false, false);
                ViewState["Filter"] = "lnkAll";

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkAll_Click", "CorporateRewards.aspx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
        }

        protected void corporateRewardGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {
            BindGridAfterFilteringAndPaging();
        }

        protected void corporateRewardGrid_DataFiltered(object sender, FilteredEventArgs e)
        {
            BindGridAfterFilteringAndPaging();
        }

        protected void corporateRewardGrid_ColumnSorted(object sender, SortingEventArgs e)
        {
            BindGridAfterFilteringAndPaging();
        }

        protected void corporateRewardGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void corporateRewardGrid_Sorting(object sender, GridViewSortEventArgs e)
        {
            BindGridAfterFilteringAndPaging();
        }

        protected void btnAddCorporporateReward_Click(object sender, EventArgs e)
        {
            if (groupPermission != null && groupPermission.MANAGECORPREWARD)
            {
                Session["CorporateRewardID"] = null;
                Session["CorporateRewardName"] = null;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('ADDREWARD');", true);
            }
            else
            {
                string Msg = "User is not allowed to add, update and deactivate a Corporate Reward.";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Corporate Reward", "PumaMessage('" + Msg + "', 'Corporate Reward');", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnEditCorporateReward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnEditCorporateReward_Click(object sender, EventArgs e)
        {
            try
            {
                if (groupPermission != null && groupPermission.MANAGECORPREWARD)
                {
                    GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
                    if (item != null)
                    {
                        Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
                        if (gridRecord != null && gridRecord.DataKey != null && gridRecord.DataKey[0] != null)
                        {
                            Session[CORPORATE_REWARD_ID] = gridRecord.DataKey[0];
                            if (corporateRewardGrid.Rows.Count > 0)
                            {
                                Session[CORPORATE_REWARD_NAME] = corporateRewardGrid.Rows[gridRecord.Index].Items.FindItemByKey(NAME).Text;
                            }
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), CALL_POP_UP, "CallPopUp('EDITREWARD');", true);
                        }
                    }
                }
                else
                {
                    string Msg = Resource.CorporateReward_Add_Edit_Delete_Error;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), CORPORATE_REWARD, "PumaMessage('" + Msg + "', 'Corporate Reward');", true);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), PROGRESS_HIDE, "dvProgressHide();", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Resource.EDIT_CORPORATEREWARD_CLICK, CORPORATE_REWARD, ex.Message);
            }
        }
        #endregion

        #region Private Methods
        private void BindGrid(bool active, bool inactive)
        {
            try
            {
                if (groupPermission != null && groupPermission.VIEWCORPREWARD)
                {
                    manager = new CorporateRewardManager();
                    corporateRewards = manager.GetCorporateReward();
                    if (active && corporateRewards.Count > 0)
                    {
                        corporateRewards = corporateRewards.Where(x => x.Active == true).ToList();
                    }
                    else if (inactive && corporateRewards.Count > 0)
                    {
                        corporateRewards = corporateRewards.Where(x => x.Active == false).ToList();
                    }

                    corporateRewardGrid.ClearDataSource();
                    corporateRewardGrid.DataSource = corporateRewards;
                    corporateRewardGrid.DataBind();
                }
                else
                {
                    List<CorporateRewardInfo> lstCorp = new List<CorporateRewardInfo>();
                    corporateRewardGrid.DataSource = lstCorp;
                    string Msg = "User is not allowed to view Corporate Rewards.";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Corporate Reward", "PumaMessage('" + Msg + "', 'Corporate Reward');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", "CorporateRewards.aspx.cs", ex.Message);
            }
        }

        private void BindGridAfterFilteringAndPaging()
        {
            try
            {
                manager = new CorporateRewardManager();
                corporateRewards = manager.GetCorporateReward();

                if (ViewState["Filter"].ToString() == "lnkActive")
                    corporateRewards = corporateRewards.Where(x => x.Active == true).ToList();
                else if (ViewState["Filter"].ToString() == "lnkInActive")
                    corporateRewards = corporateRewards.Where(x => x.Active == false).ToList();

                corporateRewardGrid.DataSource = corporateRewards;
                corporateRewardGrid.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGridAfterFilteringAndPaging", "CorporateRewards.aspx.cs", ex.Message);
            }
        }
        #endregion
    }
}