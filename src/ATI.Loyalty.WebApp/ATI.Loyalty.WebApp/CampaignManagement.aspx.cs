using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity;
using BUSINESS.Manager;
using System.Data;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.LayoutControls;
using System.IO;
using System.Text;
using System.Reflection;
using ATI.Loyalty.WebApp.Business;
using System.Web.Services;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class CampaignManagement : BasePage
    {

        SessionInfo objSessionInfo = new SessionInfo();
        ManageCampaignManager bal = new ManageCampaignManager();
        static List<long> CampaignselectedValues;
        static List<long> SegmentselectedValues;
        static List<long> OffersselectedValues;
        long propertyID = 0;
        GroupPermissionInfo groupPermission = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.Page.Form.DefaultButton = btnDefault.UniqueID;
            bool isSegmented = false;
            if (Session["DefaultProp"] == null)
                Response.Redirect("~/Login.aspx");


            if (this.ValidatePageOnInitialization("VIEWCAMPAIGN", "Campaign Management", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                propertyID = Convert.ToInt64(Session["DefaultProp"]);
                if (!Page.IsPostBack)
                {
                    wdwRedemptionsPopup.WindowState = DialogWindowState.Hidden;
                    LoadPropertyData();
                    Session["OfferDataSource"] = null;

                    if (Session["CampaignselectedValues"] != null)
                    {
                        isSegmented = true;
                        txtCampaignCode.Text = Session["CampaignCode"].ToString();
                        txtCampaignName.Text = Session["CampaignName"].ToString();
                        txtStartDate.Text = Session["StartDate"].ToString();
                        txtEndDate.Text = Session["EndDate"].ToString();

                        List<long> sProperties = (List<long>)Session["SelectedProperties"];
                        foreach (var item in ddlProperty.Items)
                        {
                            if (sProperties.Contains(Convert.ToInt64(((ListItem)item).Value)))
                                ((ListItem)item).Selected = true;
                        }

                        btnRetrieve_Click(this, new EventArgs());

                        List<long> campaigns = (List<long>)Session["CampaignselectedValues"];
                        foreach (var item in chkCampaign.Items)
                        {
                            if (campaigns.Contains(Convert.ToInt64(((ListItem)item).Value)))
                                ((ListItem)item).Selected = true;
                        }
                        chkCampaign_SelectedIndexChanged(this, new EventArgs());
                        List<long> segments = (List<long>)Session["SegmentselectedValues"];
                        foreach (var item in chkSegment.Items)
                        {
                            if (segments.Contains(Convert.ToInt64(((ListItem)item).Value)))
                                ((ListItem)item).Selected = true;
                        }
                        chkSegment_SelectedIndexChanged(this, new EventArgs());

                        List<long> offers = (List<long>)Session["OffersselectedValues"];
                        foreach (var item in chkMasterOffer.Items)
                        {
                            if (offers.Contains(Convert.ToInt64(((ListItem)item).Value)))
                                ((ListItem)item).Selected = true;
                        }
                        Session["CampaignselectedValues"] = null;
                        Session["SegmentselectedValues"] = null;
                        Session["OffersselectedValues"] = null;
                        Session["CampaignCode"] = null;
                        Session["CampaignName"] = null;
                        Session["StartDate"] = null;
                        Session["EndDate"] = null;
                        Session["SelectedProperties"] = null;
                        BindGrid();
                    }
                }
                if (Session["OfferDataSource"] != null && !isSegmented)
                {
                    //whgCampaign.Rows.Clear();
                    whgCampaign.GridView.ClearDataSource();
                    whgCampaign.DataSource = Session["OfferDataSource"];
                    whgCampaign.DataBind();
                }
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }


        private void LoadPropertyData()
        {
            ddlProperty.DataSource = bal.GetAllUserAssociatedProperties(null);
            ddlProperty.DataValueField = "PropertyId";
            ddlProperty.DataTextField = "PropertyName";
            ddlProperty.SelectedValue = propertyID.ToString();
            ddlProperty.DataBind();
        }

        protected void btnRetrieve_Click(object sender, EventArgs e)
        {
            chkSegment.Items.Clear();
            chkSegment.Items.Clear();
            chkMasterOffer.Items.Clear();
            whgCampaign.GridView.ClearDataSource();
            whgCampaign.Rows.Clear();
            whgCampaign.DataSource = null;
            whgCampaign.DataBind();
            RetrieveCampaignCode();
        }

        private void RetrieveCampaignCode()
        {
            try
            {
                string CampaignCode = txtCampaignCode.Text == string.Empty ? null : txtCampaignCode.Text;
                string CampaignName = txtCampaignName.Text == string.Empty ? null : txtCampaignName.Text;

                DateTime? StartDate = txtStartDate.Text == string.Empty ? (DateTime?)null : Convert.ToDateTime(txtStartDate.Text);
                DateTime? EndDate = txtEndDate.Text == string.Empty ? (DateTime?)null : Convert.ToDateTime(txtEndDate.Text);
                List<long> propertyIds = new List<long>();
                foreach (ListItem x in ddlProperty.Items)
                {
                    if (x.Selected)
                        propertyIds.Add(Convert.ToInt64(x.Value));
                }
                DataSet ds = new DataSet();
                ds = bal.GetCampaignCodes(CampaignCode, CampaignName, StartDate, EndDate, propertyIds);
                chkCampaign.DataSource = ds;
                chkCampaign.DataTextField = "CampaignCode";
                chkCampaign.DataValueField = "CampaignID";
                chkCampaign.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("RetrieveCampaignCode", "CampaignManagement", ex.Message);
            }
        }

        protected void chkCampaign_SelectedIndexChanged(object sender, EventArgs e)
        {
            CampaignselectedValues = chkCampaign.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
            DataSet ds = new DataSet();
            ds = bal.GetSegmentByCampaign(CampaignselectedValues);
            chkSegment.DataSource = ds;
            chkSegment.DataTextField = "SegmentName";
            chkSegment.DataValueField = "SegmentID";
            chkSegment.DataBind();
        }

        protected void chkSegment_SelectedIndexChanged(object sender, EventArgs e)
        {
            SegmentselectedValues = chkSegment.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
            DataSet ds = new DataSet();
            ds = bal.GetMasterOffersBySegment(CampaignselectedValues, SegmentselectedValues);
            chkMasterOffer.DataSource = ds;
            chkMasterOffer.DataTextField = "Name";
            chkMasterOffer.DataValueField = "ID";
            chkMasterOffer.DataBind();
        }

        private void BindGrid()
        {
            try
            {
                CampaignselectedValues = chkCampaign.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                SegmentselectedValues = chkSegment.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                OffersselectedValues = chkMasterOffer.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();

                DataSet ds1 = new DataSet();
                ds1 = bal.GetCampaignsData(CampaignselectedValues, SegmentselectedValues, OffersselectedValues);

                DataRelation rel = new DataRelation("CampaignID", ds1.Tables[0].Columns["CampaignID"], ds1.Tables[1].Columns["CampaignID"]);
                ds1.Relations.Add(rel);
                ds1.Tables[0].PrimaryKey = new DataColumn[] { ds1.Tables[0].Columns["CampaignID"] };
                DataRelation rel2 = new DataRelation("SegmentID", ds1.Tables[1].Columns["SegmentID"], ds1.Tables[2].Columns["SegmentID"]);
                ds1.Relations.Add(rel2);
                ds1.Tables[1].PrimaryKey = new DataColumn[] { ds1.Tables[1].Columns["SegmentID"] };
                DataRelation rel3 = new DataRelation("OfferBlackout", ds1.Tables[2].Columns["OfferID"], ds1.Tables[3].Columns["OfferMasterID"]);
                ds1.Relations.Add(rel3);
                ds1.Tables[2].PrimaryKey = new DataColumn[] { ds1.Tables[2].Columns["OfferID"] };
                ds1.Tables[3].PrimaryKey = new DataColumn[] { ds1.Tables[3].Columns["BlackoutDateId"] };
                DataRelation rel4 = new DataRelation("OfferPropertyAssociation", ds1.Tables[2].Columns["OfferID"], ds1.Tables[4].Columns["OfferMasterID"]);
                ds1.Relations.Add(rel4);

                ds1.Tables[4].PrimaryKey = new DataColumn[] { ds1.Tables[4].Columns["OfferMasterPropertyID"] };
                //whgCampaign.GridView.Controls.Clear();
                ds1.EnforceConstraints = false;
                whgCampaign.GridView.ClearDataSource();
                whgCampaign.Rows.Clear();
                whgCampaign.DataSource = ds1;
                Session["OfferDataSource"] = ds1;
                whgCampaign.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", "CampaignManagement", ex.Message);
            }
        }

        protected void btnSearchCampaign_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void whgCampaign_RowAdding(object sender, Infragistics.Web.UI.GridControls.RowAddingEventArgs e)
        {
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            string strUserName = Convert.ToString(objSessionInfo.LoginName);
            string campaignCode = e.Values["CampaignCode"] == null ? string.Empty : e.Values["CampaignCode"].ToString();
            string campaignName = e.Values["CampaignName"] == null ? string.Empty : e.Values["CampaignName"].ToString();
            DateTime visibleAfter = Convert.ToDateTime(e.Values["VisibleAfterDate"]);
            if (campaignCode.Trim() != string.Empty && campaignName.Trim() != string.Empty)
            {
                bal.InsertCampaign(campaignCode, campaignName, visibleAfter, strUserName);
                btnRetrieve_Click(this, new EventArgs());
                ListItem listItem = this.chkCampaign.Items.FindByText(campaignCode);
                if (listItem != null) listItem.Selected = true;

            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('Invalid input to create Campaign.', 'Warning!');", true);
            }
            BindGrid();

        }

        protected void whgCampaign_RowUpdating(object sender, Infragistics.Web.UI.GridControls.RowUpdatingEventArgs e)
        {
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            string strUserName = Convert.ToString(objSessionInfo.LoginName);
            long campaignId = Convert.ToInt64(e.Row.DataKey.GetValue(0));
            string campaignCode = e.Values["CampaignCode"] == null ? string.Empty : e.Values["CampaignCode"].ToString();
            string campaignName = e.Values["CampaignName"] == null ? string.Empty : e.Values["CampaignName"].ToString();
            DateTime visibleAfter = Convert.ToDateTime(e.Values["VisibleAfterDate"]);
            if (campaignCode.Trim() != string.Empty && campaignName.Trim() != string.Empty)
            {
                bal.UpdateCampaign(campaignId, campaignCode, campaignName, visibleAfter, strUserName);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('Invalid input to update Campaign.', 'Warning!');", true);
            }
            BindGrid();
            e.Cancel = true;
        }

        protected void Segment_RowAdding(object sender, Infragistics.Web.UI.GridControls.RowAddingEventArgs e)
        {
            try
            {
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                var container = (ContainerGrid)sender;
                long campaignId = 0;
                campaignId = Convert.ToInt64(container.ParentRow.Items[0].Value);
                //long campaignId = Convert.ToInt64(e.Values["CampaignID"]);
                string segmentName = e.Values["SegmentName"] == null ? string.Empty : e.Values["SegmentName"].ToString();
                if (segmentName.Trim() != string.Empty && campaignId != 0)
                {
                    bal.InsertSegment(campaignId, segmentName, strUserName);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('Invalid input to create Segment.', 'Warning!');", true);
                }
                Session["CampaignselectedValues"] = chkCampaign.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                Session["SegmentselectedValues"] = chkSegment.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                Session["OffersselectedValues"] = chkMasterOffer.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                Session["CampaignCode"] = txtCampaignCode.Text;
                Session["CampaignName"] = txtCampaignName.Text;
                Session["StartDate"] = txtStartDate.Text;
                Session["EndDate"] = txtEndDate.Text;
                Session["SelectedProperties"] = ddlProperty.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                //BindGrid();
                Response.Redirect("~/CampaignManagement.aspx", false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Segment_RowAdding", "CampaignManagement", ex.Message);
            }
        }

        protected void Segment_RowUpdating(object sender, Infragistics.Web.UI.GridControls.RowUpdatingEventArgs e)
        {
            try
            {
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                //long segmentId = Convert.ToInt64(e.Row.DataKey.GetValue(0));
                long segmentId = Convert.ToInt64(e.Values["SegmentID"].ToString());
                string segmentName = e.Values["SegmentName"] == null ? string.Empty : e.Values["SegmentName"].ToString();
                if (segmentName.Trim() != string.Empty && segmentId != 0)
                {
                    bal.UpdateSegment(segmentId, segmentName, strUserName);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('Invalid input to update Segment.', 'Warning!');", true);
                }
                Session["CampaignselectedValues"] = chkCampaign.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                Session["SegmentselectedValues"] = chkSegment.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                Session["OffersselectedValues"] = chkMasterOffer.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                Session["CampaignCode"] = txtCampaignCode.Text;
                Session["CampaignName"] = txtCampaignName.Text;
                Session["StartDate"] = txtStartDate.Text;
                Session["EndDate"] = txtEndDate.Text;
                Session["SelectedProperties"] = ddlProperty.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                //BindGrid();
                Response.Redirect("~/CampaignManagement.aspx", false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Segment_RowUpdating", "CampaignManagement", ex.Message);
            }
        }

        protected void OfferMaster_RowAdding(object sender, Infragistics.Web.UI.GridControls.RowAddingEventArgs e)
        {
            try
            {
                long CampaignID = 0;
                long SegmentID = 0;
                string name, description = string.Empty;
                var container = (ContainerGrid)sender;
                CampaignID = Convert.ToInt64(container.ParentRow.Items[0].Value);
                SegmentID = Convert.ToInt64(container.ParentRow.Items[1].Value);
                string OfferType = e.Values["OfferType"] == null ? string.Empty : e.Values["OfferType"].ToString();
                bool IsValidDates = true;
                if (e.Values["OfferMasterStartDate"] == null || e.Values["OfferMasterEndDate"] == null)
                    IsValidDates = false;
                DateTime StartDate = Convert.ToDateTime(e.Values["OfferMasterStartDate"]);
                DateTime EndDate = Convert.ToDateTime(e.Values["OfferMasterEndDate"]);
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string UpdatedBy = Convert.ToString(objSessionInfo.LoginName);
                decimal amount = 0;
                if (e.Values["Amount"].ToString().Trim() == "")
                    e.Values["Amount"] = "0";
                amount = Convert.ToDecimal(e.Values["Amount"]);
                name = Convert.ToString(e.Values["OfferName"].ToString());
                string offerCode = Convert.ToString(e.Values["OfferCode"].ToString());
                description = Convert.ToString(e.Values["Description"].ToString());
                bool printable = Convert.ToBoolean(e.Values["Printable"].ToString());
                if (offerCode.Trim() != string.Empty && CampaignID != 0 && SegmentID != 0 && name.Trim() != string.Empty && IsValidDates)
                {
                    if (ValidDate(StartDate, EndDate))
                    {
                        bal.InsertMasterOffer(CampaignID, SegmentID, offerCode, name, description, OfferType, amount, StartDate, EndDate, printable, UpdatedBy);
                        Session["CampaignselectedValues"] = chkCampaign.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                        Session["SegmentselectedValues"] = chkSegment.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                        Session["OffersselectedValues"] = chkMasterOffer.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                        Session["CampaignCode"] = txtCampaignCode.Text;
                        Session["CampaignName"] = txtCampaignName.Text;
                        Session["StartDate"] = txtStartDate.Text;
                        Session["EndDate"] = txtEndDate.Text;
                        Session["SelectedProperties"] = ddlProperty.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                        Response.Redirect("~/CampaignManagement.aspx", false);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('Invalid input to create Offer master.', 'Warning!');", true);
                }
                //BindGrid();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("OfferMaster_RowAdding", "CampaignManagement", ex.Message);
            }
        }

        protected void OfferMaster_RowUpdating(object sender, Infragistics.Web.UI.GridControls.RowUpdatingEventArgs e)
        {
            try
            {
                bool Active = false;
                string name, description = string.Empty;
                string OfferType = e.Values["OfferType"] == null ? string.Empty : e.Values["OfferType"].ToString();
                bool IsValidDates = true;
                if (e.Values["OfferMasterStartDate"] == null || e.Values["OfferMasterEndDate"] == null)
                    IsValidDates = false;
                DateTime StartDate = Convert.ToDateTime(e.Values["OfferMasterStartDate"]);
                DateTime EndDate = Convert.ToDateTime(e.Values["OfferMasterEndDate"]);
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string UpdatedBy = Convert.ToString(objSessionInfo.LoginName);
                decimal amount = 0;
                if (e.Values["Amount"].ToString().Trim() == "")
                    e.Values["Amount"] = "0";
                amount = Convert.ToDecimal(e.Values["Amount"]);
                name = Convert.ToString(e.Values["OfferName"].ToString());
                description = Convert.ToString(e.Values["Description"].ToString());
                long MasterOfferId = Convert.ToInt64(e.Values["OfferID"]);
                Active = Convert.ToBoolean(e.Values["OfferMasterStatus"].ToString());
                bool printable = Convert.ToBoolean(e.Values["Printable"].ToString());
                if (OfferType.Trim() != string.Empty && MasterOfferId != 0 && name.Trim() != string.Empty && IsValidDates)
                {
                    if (ValidDate(StartDate, EndDate))
                    {
                        bal.UpdateMasterOffer(MasterOfferId, OfferType, name, description, null, amount, null, Active, printable, UpdatedBy, StartDate, EndDate);
                        //BindGrid();
                        Session["CampaignselectedValues"] = chkCampaign.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                        Session["SegmentselectedValues"] = chkSegment.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                        Session["OffersselectedValues"] = chkMasterOffer.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                        Session["CampaignCode"] = txtCampaignCode.Text;
                        Session["CampaignName"] = txtCampaignName.Text;
                        Session["StartDate"] = txtStartDate.Text;
                        Session["EndDate"] = txtEndDate.Text;
                        Session["SelectedProperties"] = ddlProperty.Items.Cast<ListItem>().Where(li => li.Selected).Select(li => Convert.ToInt64(li.Value)).ToList();
                        Response.Redirect("~/CampaignManagement.aspx", false);
                    }

                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('Invalid input to update Offer.', 'Warning!');", true);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("OfferMaster_RowUpdating", "CampaignManagement", ex.Message);
            }
        }

        protected void Blackout_RowAdding(object sender, Infragistics.Web.UI.GridControls.RowAddingEventArgs e)
        {
            try
            {
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                var container = (ContainerGrid)sender;
                long offerMasterId = Convert.ToInt64(container.ParentRow.Items[0].Value);
                DateTime campaignStartDate = Convert.ToDateTime(container.ParentRow.Items[5].Value);
                DateTime campaignEndDate = Convert.ToDateTime(container.ParentRow.Items[6].Value);
                bool IsValidDates = true;
                if (e.Values["StartDate"] == null || e.Values["EndDate"] == null)
                    IsValidDates = false;
                DateTime startDate = Convert.ToDateTime(e.Values["StartDate"]);
                DateTime endDate = Convert.ToDateTime(e.Values["EndDate"]);

                if (IsValidDates)
                {
                    if (startDate < campaignStartDate || endDate > campaignEndDate)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('The dates cannot fall within the range of the offer.', 'Warning!');", true);

                    }
                    else
                    {
                        if (ValidDate(startDate, endDate))
                        {
                            bal.InsertOfferMasterBlackOutDate(offerMasterId, startDate, endDate, objSessionInfo.LoginName);
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('Dates are required.', 'Warning!');", true);
                }

                BindGrid();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Blackout_RowAdding", "CampaignManagement", ex.Message);
            }
        }

        protected void Blackout_RowUpdating(object sender, Infragistics.Web.UI.GridControls.RowUpdatingEventArgs e)
        {
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            var container = (ContainerGrid)sender;
            long blackoutDateId = Convert.ToInt64(e.Values["BlackoutDateId"]);
            bool IsValidDates = true;
            if (e.Values["StartDate"] == null || e.Values["EndDate"] == null)
                IsValidDates = false;
            DateTime startDate = Convert.ToDateTime(e.Values["StartDate"]);
            DateTime endDate = Convert.ToDateTime(e.Values["EndDate"]);
            DateTime campaignStartDate = Convert.ToDateTime(container.ParentRow.Items[5].Value);
            DateTime campaignEndDate = Convert.ToDateTime(container.ParentRow.Items[6].Value);
            if (IsValidDates)
            {
                if (startDate < campaignStartDate || endDate > campaignEndDate)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('The dates cannot fall within the range of the offer.', 'Warning!');", true);

                }
                else
                {
                    if (ValidDate(startDate, endDate))
                    {
                        bal.UpdateOfferMasterBlackOutDate(blackoutDateId, startDate, endDate, objSessionInfo.LoginName);
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('Dates are required.', 'Warning!');", true);
            }
            BindGrid();
        }

        protected void OfferMasterProperty_RowUpdating(object sender, Infragistics.Web.UI.GridControls.RowUpdatingEventArgs e)
        {
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            long offerMasterId = Convert.ToInt64(e.Values["OfferMasterID"]);
            long propertyId = Convert.ToInt64(e.Values["PropertyID"]);
            bool status = Convert.ToBoolean(e.Values["Status"]);
            if (offerMasterId != 0 && propertyId != 0)
            {
                bal.InsertUpdateOfferMasterProperty(offerMasterId, propertyId, status, objSessionInfo.LoginName);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('Invalid input to update Property.', 'Warning!');", true);
            }

            BindGrid();
        }
        protected void btnDeleteCampagin_Click(object sender, EventArgs e)
        {
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            long Campagin = Convert.ToInt64(((System.Web.UI.WebControls.LinkButton)(sender)).CommandArgument);
            bal.DeleteCampaign(Campagin, objSessionInfo.LoginName);
            BindGrid();
        }
        protected void btnDeleteSegment_Click(object sender, EventArgs e)
        {
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            long segmentId = Convert.ToInt64(((System.Web.UI.WebControls.LinkButton)(sender)).CommandArgument);
            bal.DeleteSegment(segmentId, objSessionInfo.LoginName);
            BindGrid();
        }
        protected void btnDeleteMasterOffer_Click(object sender, EventArgs e)
        {
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            long OfferMasterID = Convert.ToInt64(((System.Web.UI.WebControls.LinkButton)(sender)).CommandArgument);
            bal.DeleteMasterOffer(OfferMasterID, objSessionInfo.LoginName);
            BindGrid();
        }
        protected void btnClearSegment_Click(object sender, EventArgs e)
        {
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            long segmentId = Convert.ToInt64(((System.Web.UI.WebControls.LinkButton)(sender)).CommandArgument);
            bal.ClearPlayersFromSegment(segmentId, objSessionInfo.LoginName);
            BindGrid();
        }

        protected void btnlinkRedemptionsCampaign_Click(object sender, EventArgs e)
        {
            long CampaignID = 0;
            Button btnEdit = sender as Button;
            CampaignID = Convert.ToInt64(((System.Web.UI.WebControls.LinkButton)(sender)).CommandArgument);
            wdgRedemptions.DataSource = bal.GetRedemptionsDetails(CampaignID, null, null);
            wdgRedemptions.DataBind();
            wdwRedemptionsPopup.WindowState = DialogWindowState.Normal;
        }

        private void LoadPlayerDiv(long SegmentId)
        {
            DataSet ds = new DataSet();
            gridPlyaerByOffer.DataSource = bal.GetPlyersBySegment(SegmentId);
            gridPlyaerByOffer.DataBind();
            wdwOfferPlayerPopup.Visible = true;
            wdwOfferPlayerPopup.WindowState = DialogWindowState.Normal;
        }
        protected void linkPlayerCount_Click(object sender, EventArgs e)
        {
            long SegmentId = Convert.ToInt64(((LinkButton)sender).CommandArgument);
            ViewState["SegmentID"] = SegmentId;
            LoadPlayerDiv(SegmentId);
        }

        protected void btnlinkRedemptionsSegment_Click(object sender, EventArgs e)
        {
            long SegmentID = 0;
            Button btnEdit = sender as Button;
            SegmentID = Convert.ToInt64(((System.Web.UI.WebControls.LinkButton)(sender)).CommandArgument);
            wdgRedemptions.DataSource = bal.GetRedemptionsDetails(null, SegmentID, null);
            wdgRedemptions.DataBind();
            wdwRedemptionsPopup.WindowState = DialogWindowState.Normal;
        }
        protected void btnlinkRedemptionsOffers_Click(object sender, EventArgs e)
        {
            long OfferID = 0;
            Button btnEdit = sender as Button;
            OfferID = Convert.ToInt64(((System.Web.UI.WebControls.LinkButton)(sender)).CommandArgument);
            wdgRedemptions.DataSource = bal.GetRedemptionsDetails(null, null, OfferID);
            wdgRedemptions.DataBind();
            wdwRedemptionsPopup.WindowState = DialogWindowState.Normal;
        }

        protected void btnSaveCSV_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=Players.csv");
            Response.Charset = "";
            Response.ContentType = "application/csv";
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            DataSet ds = new DataSet();
            ds = bal.GetPlyersBySegment(Convert.ToInt64(ViewState["SegmentID"]));
            string data = DataTableToCSV(ds.Tables[0]);
            Response.Output.Write(data);
            Response.Flush();
            Response.End();
        }

        public string DataTableToCSV(DataTable dt)
        {
            StringBuilder sb = new StringBuilder();
            if (dt == null)
                return "";
            try
            {
                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                {
                    sb.Append("\"" + dt.Columns[i].ColumnName + "\"");
                    sb.Append(i == dt.Columns.Count - 1 ? "\n" : ",");
                }
                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i <= dt.Columns.Count - 1; i++)
                    {
                        sb.Append(object.ReferenceEquals(dt.Columns[i].DataType, typeof(string)) || object.ReferenceEquals(dt.Columns[i].DataType, typeof(char)) ? "\"" + row[i] + "\"" : row[i]);
                        sb.Append(i == dt.Columns.Count - 1 ? "\n" : ",");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DataTableToCSV", "CampaignManagement", ex.Message);
            }
            return sb.ToString();
        }

        public static DataTable GetStatus()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Status");
            dt.Rows.Add("true");
            dt.Rows.Add("false");

            return dt;
        }

        public bool ValidDate(DateTime StartDate, DateTime EndDate)
        {
            bool result = true;
            if (StartDate > EndDate)
            {
                result = false;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage", "PumaMessage('Start Date should be less than End Date ', 'Warning!');", true);
            }
            return result;
        }
    }
}