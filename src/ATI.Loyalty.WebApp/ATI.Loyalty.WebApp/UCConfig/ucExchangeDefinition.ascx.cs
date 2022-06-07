using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data.ChoiceCredit;
using ATI.Loyalty.Doorman.Common;

namespace ATI.Loyalty.WebApp
{
    public partial class ucExchangeDefinition : System.Web.UI.UserControl
    {
        ChoiceCreditDAL dal = new ChoiceCreditDAL();

        #region initilize UI, Data
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Reset();
            }
            lblMessage.Text = " ";
        }
        public void Reset()
        {
            BindList();
            lstObject_SelectedIndexChanged(null, null);
        }
        private void BindList()
        {
            lstObject.DataSource = dal.ExDefinitionGet(null);
            lstObject.DataTextField = "Name";
            lstObject.DataValueField = "TierID";
            lstObject.DataBind();
        }
        private void BindLookUpAvailableTier()
        {
            ddlTier.DataSource = dal.LookUpAvailableTierGet();
            ddlTier.DataTextField = "Name";
            ddlTier.DataValueField = "ID";
            ddlTier.DataBind();
        }
        #endregion

        #region UI Display and Event
        private void Display(ExDefinition one)
        {
            hidID.Value = one.TierID.ToString();
            txtMaxPeriodExchange.Text = one.MaxPeriodExchange.ToString();
            if (one.TierID == 0)
            {
                BindLookUpAvailableTier();
                ddlTier.Enabled = true;
            }
            else
            {
                ddlTier.Items.Clear();
                ddlTier.Items.Add(new ListItem(one.Name, one.TierID.ToString()));
                ddlTier.Enabled = false;
            }
        }
        protected void lstObject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstObject.SelectedIndex != -1)
            {
                ExDefinition one = dal.ExDefinitionGet(Convert.ToInt64(lstObject.SelectedValue))[0];
                Display(one);
                pnlObjectDetail.Enabled = true;
            }
            else
            {
                btnAddObject_Click(null, null);
                pnlObjectDetail.Enabled = false;
            }
        }
        protected void btnAddObject_Click(object sender, ImageClickEventArgs e)
        {
            ExDefinition one = new ExDefinition();
            Display(one);
            pnlObjectDetail.Enabled = true;
        }
        #endregion

        #region Add/Edit/Save/Delete
        private bool ValidConfig()
        {
            if (ATI.Loyalty.Doorman.Common.Utility.IsSelected(ddlTier, "Tier", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtMaxPeriodExchange, "Maximum Monthly Exchange Value", lblMessage)) return false;
            return true;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidConfig())
            {
                ExDefinition one = new ExDefinition();
                one.TierID = Convert.ToInt64(ddlTier.SelectedValue);
                one.MaxPeriodExchange = Convert.ToInt64(txtMaxPeriodExchange.Text);
                one.Active = true;
                one.UpdatedBy = Session["LoginName"].ToString();
                if (Convert.ToInt64(hidID.Value) > 0)
                {
                    one = dal.ExDefinitionInsert(one);
                    lblMessage.Text = "Definition Saved";
                }
                else
                {
                    one = dal.ExDefinitionInsert(one);
                    BindList();
                    lstObject_SelectedIndexChanged(null, null);
                    lblMessage.Text = "Definition Added";
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Reset();
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ExDefinition one = new ExDefinition();
            if (Convert.ToInt64(hidID.Value) > 0)
            {
                one.TierID = Convert.ToInt64(hidID.Value);
                dal.ExDefinitionDelete(one);
                lblMessage.Text = "Definition Deleted";
                BindList();
                lstObject_SelectedIndexChanged(null, null);
            }
            else
            {
                lblMessage.Text = "You cannot delete an unsaved confiugration";
            }
        }
        #endregion

    }

}