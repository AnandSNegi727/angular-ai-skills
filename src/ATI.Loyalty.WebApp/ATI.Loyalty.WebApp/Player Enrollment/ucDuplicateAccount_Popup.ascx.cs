using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.Manager;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.UserControls;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    public partial class ucDuplicateAccount_Popup : BaseUserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {          
            this.btnIgnore.Enabled = true;
        }

        #region BindDuplicateAccountGrid
        public void BindDuplicateAccountGrid(DataSet dsDuplicateAccount)
        {
            try
            {                
                if (dsDuplicateAccount != null)
                {
                    if (dsDuplicateAccount.Tables.Count > 0 && dsDuplicateAccount.Tables[0].Rows.Count > 0)
                    {
                        if(Session["DuplicateAccountData"] == null)
                        {
                            wdgDuplicateAccount.Behaviors.Paging.PageIndex = 0;
                            wdgDuplicateAccount.DataSource = dsDuplicateAccount;
                            wdgDuplicateAccount.DataBind();
                            Session["DuplicateAccountData"] = dsDuplicateAccount;
                            wdgDuplicateAccount_PageIndexChanged(null, null);
                        }
                        else
                        {
                            wdgDuplicateAccount.DataSource = dsDuplicateAccount;
                            wdgDuplicateAccount.DataBind();
                            Session["DuplicateAccountData"] = dsDuplicateAccount;
                        }                       
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDuplicateAccountGrid", "ucDuplicateAccount_Popup", ex.Message);
            }
        }
        #endregion

        protected void btnIgnore_Click(object sender, EventArgs e)
        {
            try
            {
                this.btnIgnore.Enabled = false;                
                var enrollPlayer = (EnrollNewPlayer)this.Page;
               
                if (Session["IsEnroll"] != null && Session["IsEnroll"].ToString() == "True" && enrollPlayer.OpenContactVerificationPopup()) return;

                enrollPlayer.IgnoreAndSave();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnIgnore_Click", "ucDuplicateAccount_Popup", ex.Message);
            }
        }

        protected void btnOpen_Click(object sender, EventArgs e)
        {
            try
            {
                if (wdgDuplicateAccount.Behaviors.Selection != null && wdgDuplicateAccount.Behaviors.Selection.SelectedRows.Count > 0)
                {
                    GridRecord one = wdgDuplicateAccount.Behaviors.Selection.SelectedRows[0];
                    long playerId = Convert.ToInt64(one.DataKey[0]);
                    string universalPlayerId = Convert.ToString(one.DataKey[1].ToString());
                    var enrollPlayer = (EnrollNewPlayer)this.Page;
                    enrollPlayer.CancelAndOpenAccount(playerId, "PosibleDuplicate", universalPlayerId);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOpen_Click", "ucDuplicateAccount_Popup", ex.Message);
            }
        }

        protected void lnkUniversalId_Command(object sender, CommandEventArgs e)
        {
            try
            {
                var lnk = (LinkButton)sender;
                string CommandName;
                CommandName = e.CommandName;
                long playerId = Convert.ToInt64(e.CommandArgument);
                var enrollPlayer = (EnrollNewPlayer)this.Page;
                enrollPlayer.ViewPatronAccount(playerId, lnk.Text);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkUniversalId_Command", "ucDuplicateAccount_Popup", ex.Message);
            }
        }

        protected void wdgDuplicateAccount_InitializeRow(object sender, Infragistics.Web.UI.GridControls.RowEventArgs e)
        {
            if (Convert.ToBoolean(e.Row.Items[wdgDuplicateAccount.Columns.FromKey(GlobalConstants.HAS_DAP_PLAN).Index].Value))
            {
                e.Row.CssClass = "txtblink dapcolor";
            }

        }

        protected void wdgDuplicateAccount_PageIndexChanged(object sender, PagingEventArgs e)
        {
            if(Session["DuplicateAccountData"] != null)
            {
                BindDuplicateAccountGrid(Session["DuplicateAccountData"] as DataSet);
            }
            
        }
    }
}