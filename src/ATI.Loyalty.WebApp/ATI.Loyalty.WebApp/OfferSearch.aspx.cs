using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using Entity;
using Infragistics.Web.UI.GridControls;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class OfferSearch : System.Web.UI.Page
    {
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateOfferType();
                PopulateProperty();

            }
            CampaginCalendarViewmaster.Attributes.Add("style", "display:none");
            CampaginCalendarViewmaster1.Attributes.Add("style", "display:none");
            OfferCalendarViewmaster.Attributes.Add("style", "display:none");
            OfferCalendarViewmaster1.Attributes.Add("style", "display:none");
        }

        /// <summary>
        /// Handles the Click event of the btnOfferSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOfferSearch_Click(object sender, EventArgs e)
        {
            OfferSearchCriteria criteria = new OfferSearchCriteria();

            criteria.CampaignName = txtCampaignName.Text;
            if (!string.IsNullOrWhiteSpace(txtCampaignId.Text))
                criteria.CampaignCode = Convert.ToString(txtCampaignId.Text);
            criteria.OfferName = txtOfferName.Text;
            if (!string.IsNullOrWhiteSpace(txtOfferId.Text))
                criteria.OfferCode = Convert.ToString(txtOfferId.Text);
            criteria.OfferType = ddlOfferType.SelectedValue;
            criteria.OfferSubType = ddlOfferSubType.SelectedValue;
            criteria.property = Convert.ToInt32(ddlProperty.SelectedValue);

            DateTime tempStartDate;
            DateTime tempEndDate;
            DateTime tempOfferStartDate;
            DateTime tempOfferEndDate;

            criteria.StartDate = string.IsNullOrWhiteSpace(txtCampaginStartDate.Text) || !DateTime.TryParse(txtCampaginStartDate.Text.Trim(), out tempStartDate) ? DateTime.MinValue : tempStartDate;
            criteria.EndDate = string.IsNullOrWhiteSpace(txtCampaginEndDate.Text) || !DateTime.TryParse(txtCampaginEndDate.Text.Trim(), out tempEndDate) ? DateTime.MinValue : tempEndDate;
            criteria.OfferStartDate = string.IsNullOrWhiteSpace(txtOfferStartDate.Text) || !DateTime.TryParse(txtOfferStartDate.Text.Trim(), out tempOfferStartDate) ? DateTime.MinValue : tempOfferStartDate;
            criteria.OfferEndDate = string.IsNullOrWhiteSpace(txtOfferEndDate.Text) || !DateTime.TryParse(txtOfferEndDate.Text.Trim(), out tempOfferEndDate) ? DateTime.MinValue : tempOfferEndDate;

            EventManagementDal dal = new EventManagementDal();
            List<OfferSearchCriteria> offers = dal.GetOfferDetails(criteria);
            grdCampaign.DataSource = offers;
            grdCampaign.DataBind();

        }

        /// <summary>
        /// Handles the Click event of the btnOfferCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOfferCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Cancel", "Cancel();", true);
        }

        /// <summary>
        /// Populates the property.
        /// </summary>
        private void PopulateProperty()
        {

            var propertyIds = Session["AssignedProperties"];
            PlayerManager objPlayerManager = new PlayerManager();
            var dsProperties = objPlayerManager.GetSyncPropertyByPropertyIdList(Convert.ToString(propertyIds));

            if (dsProperties != null && dsProperties.Tables != null && dsProperties.Tables.Count > 0)
            {
                DataTable table = dsProperties.Tables[0];
                DataRow defaultRow = table.NewRow();
                defaultRow["PropertyName"] = "Select";
                defaultRow["PropertyID"] = -1;
                table.Rows.InsertAt(defaultRow, 0);
                ddlProperty.DataSource = dsProperties.Tables[0];
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataBind();
            }
        }
        /// <summary>
        /// Populates the type of the offer.
        /// </summary>
        private void PopulateOfferType()
        {
            List<MasterOffer> offers = new EventManagementDal().GetOfferType();
            if (offers != null && offers.Count > 0)
            {
                offers.Insert(0, new MasterOffer() { OfferTypeName = "Select", OfferTypeId = -1 });

                ddlOfferType.DataSource = offers;
                ddlOfferType.DataTextField = "OfferTypeName";
                ddlOfferType.DataValueField = "OfferTypeId";
                ddlOfferType.DataBind();
            }
        }

        /// <summary>
        /// Populates the type of the offer sub.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void PopulateOfferSubType(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            if (Convert.ToInt32(ddlOfferType.SelectedValue) != -1)
            {
                ds = new EventManagementDal().GetOfferSubType(Convert.ToInt32(ddlOfferType.SelectedValue));
                if (ds != null && ds.Tables[0] != null)
                {
                    DataTable table = ds.Tables[0];
                    DataRow defaultRow = table.NewRow();
                    defaultRow["OfferSubTypeName"] = "Select";
                    defaultRow["ID"] = -1;
                    table.Rows.InsertAt(defaultRow, 0);

                    ddlOfferSubType.DataSource = ds.Tables[0];
                    ddlOfferSubType.DataTextField = "OfferSubTypeName";
                    ddlOfferSubType.DataValueField = "ID";
                    ddlOfferSubType.DataBind();
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnOfferAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOfferAdd_Click(object sender, EventArgs e)
        {
            if (grdCampaign.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord objgrd = grdCampaign.Behaviors.Selection.SelectedRows[0];
                string Offer = objgrd.Items[1].Text;
                Session["OfferSearchID"] = objgrd.Items[3].Text;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Cancel", "Cancel();", true);
            }
        }
    }
}