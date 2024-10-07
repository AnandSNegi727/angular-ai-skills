using System;
using System.Collections.Generic;
using System.Linq;
using BUSINESS.Manager;
using System.Data;
using System.Globalization;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.ListControls;
using ATI.Loyalty.WebApp.Utitlity;
using System.Web.UI;
using ListItem = System.Web.UI.WebControls.ListItem;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageMasterOffers : BasePage
    {
        #region Members
        CampaignManagementManager manager = new CampaignManagementManager();
        SessionInfo objSessionInfo = new SessionInfo();
        OfferDetails objOfferDetail = new OfferDetails();
        GroupPermissionInfo _objGroupPermission;
        long CampaignID = 0;
        long SegmentID = 0;
        long OfferID = 0;
        private bool IsPrivateSegment = false;


        private string _status
        {
            get { return (string)ViewState["status"]; }
            set { ViewState["status"] = value; }
        }

        #endregion

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (!_objGroupPermission.UPDATECAMPAIGN)
            {
                // btnSave.Enabled = false;
                //btnSave.CssClass = "btn btnBlack disableButton";
                lnkAdd.Enabled = false;
            }
            if (this.ValidatePageOnInitialization("VIEWCAMPAIGNSEGMENT", "Manage Segment", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
            {
                if (!_objGroupPermission.VIEWOFFEREXCLUDEDTIMEPERIOD && !_objGroupPermission.UPDATEOFFEREXCLUDEDTIMEPERIOD)
                {
                    btnViewOfferblackout.Enabled = false;
                }
                else if (!_objGroupPermission.VIEWOFFEREXCLUDEDTIMEPERIOD)
                {
                    btnViewOfferblackout.Enabled = false;
                }
                //lblMessage.Text = "";

                if (!Page.IsPostBack)
                {
                    if (Request.QueryString["cid"] != "" && Request.QueryString["cid"] != null)
                    {
                        CampaignID = Convert.ToInt64(Request.QueryString["cid"]);
                    }
                    if (Request.QueryString["sid"] != "" && Request.QueryString["sid"] != null)
                    {
                        SegmentID = Convert.ToInt64(Request.QueryString["sid"]);
                    }
                    DataSet ds = manager.GetCampaignDetails(CampaignID);
                    GetBreadCrumb(CampaignID, SegmentID);
                    BindStatus();
                    LoadOfferTypeData();
                    hdnCampaignID.Value = Convert.ToString(CampaignID);
                    hdnSegmentID.Value = Convert.ToString(SegmentID);
                    objOfferDetail.CampaignID = CampaignID;
                    objOfferDetail.SegmentID = SegmentID;

                    LoadOfferData(objOfferDetail);
                    if (Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Suspended") || Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Inactive") || Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Expired"))
                    {
                        lnkAdd.Enabled = false;
                    }
                    if (Request.QueryString["oid"] != "" && Request.QueryString["oid"] != null)
                    {
                        OfferID = Convert.ToInt64(Request.QueryString["oid"]);
                        //LoadSelectedMasterOfferData(OfferID);
                        //rblistMasterOffers.SelectedValue = OfferID.ToString();
                    }
                    ViewState["NotAssignedProperties"] = "";
                }
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void wdgMasterOfrList_PageIndexChanged(object sender, PagingEventArgs e)
        {
            OfferDetails objOfferDetails = new OfferDetails();
            objOfferDetails.CampaignID = Convert.ToInt64(Request.QueryString["cid"]);
            objOfferDetails.SegmentID = Convert.ToInt64(Request.QueryString["sid"]);

            var objOfferList = new List<OfferDetails>();
            objOfferDetails.Status = hdnStatus.Value.TrimEnd(',') == string.Empty ? null : hdnStatus.Value.TrimEnd(',');
            if (string.IsNullOrEmpty(objOfferDetails.IsActive))
            {
                objOfferList = manager.GetMasterOffersBySegment(objOfferDetails);
            }
            else if (objOfferDetails.IsActive == "2")
            {
                objOfferDetails.IsActive = null;
                objOfferList = manager.GetMasterOffersBySegment(objOfferDetails);
                objOfferList = objOfferList.Where(c => c.IsExpired).ToList();
            }
            else if (!objOfferDetails.IsActive.Equals("2"))
            {
                objOfferList = manager.GetMasterOffersBySegment(objOfferDetails);

                objOfferDetails.IsActive = null;
                var objCampaignAll = manager.GetMasterOffersBySegment(objOfferDetails);

                objOfferList = objCampaignAll.Where(c => c.IsExpired).ToList().Union(objOfferList).ToList();
            }

            wdgMasterOfrList.DataSource = objOfferList;
            wdgMasterOfrList.DataBind();
        }

        #endregion Page Load

        private void LoadOfferTypeData()
        {
            var li = new ListItem { Text = "All", Value = "0" };
            ddlOfferType.DataSource = manager.GetOfferType(null);
            ddlOfferType.DataValueField = "OfferTypeId";
            ddlOfferType.DataTextField = "OfferTypeName";
            ddlOfferType.DataBind();
            ddlOfferType.Items.Insert(0, li);
        }

        private void LoadOfferData(OfferDetails objOfferDetails, bool clearData = true)
        {
            var objOfferList = new List<OfferDetails>();
            if(Session["DefaultProp"] != null && !string.IsNullOrEmpty(Session["DefaultProp"].ToString()))
            {
                objOfferDetails.Property = Session["DefaultProp"].ToString();
            }
            if (string.IsNullOrEmpty(objOfferDetails.IsActive))
            {
                objOfferList = manager.GetMasterOffersBySegment(objOfferDetails);
            }
            else if (objOfferDetails.IsActive == "2")
            {
                objOfferDetails.IsActive = null;
                objOfferList = manager.GetMasterOffersBySegment(objOfferDetails);
                objOfferList = objOfferList.Where(c => c.IsExpired).ToList();
            }
            else if (!objOfferDetails.IsActive.Equals("2"))
            {
                objOfferList = manager.GetMasterOffersBySegment(objOfferDetails);

                objOfferDetails.IsActive = null;
                var objCampaignAll = manager.GetMasterOffersBySegment(objOfferDetails);

                objOfferList = objCampaignAll.Where(c => c.IsExpired).ToList().Union(objOfferList).ToList();
			}

			IsPrivateSegment = objOfferList.Any(x => x.IsPrivate.Value);
            if(IsPrivateSegment && !_objGroupPermission.MANAGEPRIVATEOFFER)
			{              
               objOfferList.Clear();          
			}
            
            if (clearData)
            {
                wdgMasterOfrList.ClearDataSource();
            }
            wdgMasterOfrList.DataSource = objOfferList;
            wdgMasterOfrList.DataBind();
        }

        private void BindStatus()
        {
            DataTable dtStatus = new DataTable();
            dtStatus.Columns.Add(new DataColumn("Name", typeof(System.String)));
            dtStatus.Columns.Add(new DataColumn("ID", typeof(System.String)));

            dtStatus.Rows.Add(new string[] { "Active", "1" });
            dtStatus.Rows.Add(new string[] { "Inactive", "0" });
            dtStatus.Rows.Add(new string[] { "Expired", "2" });

            wddStatus.DataSource = dtStatus;
            wddStatus.TextField = "Name";
            wddStatus.ValueField = "ID";
            wddStatus.DataBind();
            ClearStatus();
        }

        public void ClearStatus()
        {
            wddStatus.ClearSelection();
            wddStatus.SelectedItemIndex = 0;
            wddStatus.SelectedItems.Clear();
            wddStatus.CurrentValue = "Active";
        }
        public void ResetAllFilters()
        {
            //ddlOfferType.SelectedIndex = -1;
            txtDescriptionFilter.Text = string.Empty;
            txtAlternateDescriptionFilter.Text = string.Empty;
            ddlOfferType.SelectedValue = "0";

            ClearStatus();
        }

        public void GetBreadCrumb(long CampaignID, long SegmentID)
        {
            var campaignName = string.Empty;
            var segmentName = string.Empty;
            var campaignDetail = manager.GetCampaignDetails(CampaignID);

            Segment objSegment = new Segment();
            objSegment.SegmentID = SegmentID;
            if (Session["DefaultProp"] != null && !string.IsNullOrEmpty(Session["DefaultProp"].ToString()))
            {
                objSegment.PropertyId = Convert.ToInt64(Session["DefaultProp"]);
            }
            var segmentDetail = manager.GetSegmentBySegmentID(objSegment);

            if (campaignDetail != null && campaignDetail.Tables.Count > 0)
                campaignName = Convert.ToString(campaignDetail.Tables[0].Rows[0]["CampaignName"]);

            if (segmentDetail != null && segmentDetail.Tables.Count > 0)
                segmentName = Convert.ToString(segmentDetail.Tables[0].Rows[0]["SegmentName"]);

            dvBCOffer.InnerHtml = string.Format("<span><a class='breadcrumb' href='ManageCampaignEdit.aspx?Campid={0}&mode=View'>{1}</a></span>" +
                                                "<span>  >>  </span><span><a class='breadcrumb' href='ManageSegment.aspx?cid={0}&sid={2}'>{3}</a></span><span>  >>  Master Offers<span>"
                                                 , CampaignID.ToString(), campaignName, SegmentID.ToString(), segmentName);
        }

        #region Page Level Events

        protected void linkButtonFilters_Click(object sender, EventArgs e)
        {
            ResetAllFilters();
            if (Request.QueryString["sid"] != "" && Request.QueryString["sid"] != null)
            {
                SegmentID = Convert.ToInt64(Request.QueryString["sid"]);
                if (SegmentID > 0)
                {
                    objOfferDetail.SegmentID = SegmentID;
                    LoadOfferData(objOfferDetail);
                }
            }
        }

        protected void lnkAdd_OnClick(object sender, EventArgs e)
        {
            Response.Redirect("ManageMasterOfferEdit.aspx?cid=" + Request.QueryString["cid"] + "&sid=" + Request.QueryString["sid"] + "&mode=Add", false);
        }

        protected void btnCopy_OnClick(object sender, EventArgs e)
        {
            if (wdgMasterOfrList.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgMasterOfrList.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                long offerMasterID = Convert.ToInt64(onekey[0]);
                Response.Redirect("ManageMasterOfferEdit.aspx?oid=" + offerMasterID + "&cid=" + Request.QueryString["cid"] + "&sid=" + Request.QueryString["sid"] + "&mode=Copy", false);
            }
        }

        protected void btnView_OnClick(object sender, EventArgs e)
        {
            if (wdgMasterOfrList.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgMasterOfrList.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                long offerMasterID = Convert.ToInt64(onekey[0]);
                Response.Redirect("ManageMasterOfferEdit.aspx?oid=" + offerMasterID + "&cid=" +
                                  Request.QueryString["cid"] + "&sid=" + Request.QueryString["sid"] + "&mode=View", false);
            }
        }
        protected void btnViewOfferblackout_OnClick(object sender, EventArgs e)
        {
            if (wdgMasterOfrList.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgMasterOfrList.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                long offerMasterID = Convert.ToInt64(onekey[0]);
                Response.Redirect("ManageMasterOfferBlackouts.aspx?oid=" + offerMasterID, false);
            }
        }

        protected void linkbtnSearch_OnClick(object sender, EventArgs e)
        {
            try
            {
                OfferDetails objOfferDetails = new OfferDetails();
                objOfferDetails.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
                objOfferDetails.OfferDescription = txtDescriptionFilter.Text.Trim();
                objOfferDetails.AlternateDescription = txtAlternateDescriptionFilter.Text.Trim();
                objOfferDetails.OfferTypeID = ddlOfferType.SelectedValue == "0" ? (long?)null : Convert.ToInt64(ddlOfferType.SelectedValue);
                objOfferDetails.Status = hdnStatus.Value.TrimEnd(',') == string.Empty ? null : hdnStatus.Value.TrimEnd(',');
                var statuslist = string.Join(", ", wddStatus.Items.Cast<Infragistics.Web.UI.ListControls.DropDownItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());
                objOfferDetails.Status = statuslist == string.Empty ? null : statuslist;
                LoadOfferData(objOfferDetails);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("linkbtnSearch_Click", "ManageMasterOffer", ex.Message);
            }
        }

        protected void wddStatus_SelectionChanged(object sender, Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs e)
        {
            if (e.NewSelection is DropDownItem[])
            {
                var items = e.NewSelection as DropDownItem[];
                _status = string.Join(", ", items.Select(i => i.Value));

            }
        }

        #endregion Page Level Events

        protected void lnkRefresh_Click(object sender, EventArgs e)
        {
            OfferDetails objOfferDetail = new OfferDetails();
            objOfferDetail.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
            objOfferDetail.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
            LoadOfferData(objOfferDetail);
        }

        protected void wdgMasterOfrList_OnDataFiltering(object sender, FilteringEventArgs e)
        {
            OfferDetails objOfferDetail = new OfferDetails();
            objOfferDetail.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
            objOfferDetail.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
            LoadOfferData(objOfferDetail);
        }

        protected void wdgMasterOfrList_OnPageIndexChange(object sender, PagingEventArgs e)
        {
            OfferDetails offerDetail = new OfferDetails();
            offerDetail.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
            offerDetail.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
            offerDetail.OfferDescription = txtDescriptionFilter.Text.Trim();
            offerDetail.AlternateDescription = txtAlternateDescriptionFilter.Text.Trim();
            offerDetail.OfferTypeID = ddlOfferType.SelectedValue == "0" ? (long?)null : Convert.ToInt64(ddlOfferType.SelectedValue);
            offerDetail.Status = hdnStatus.Value.TrimEnd(',') == string.Empty ? null : hdnStatus.Value.TrimEnd(',');
            var statuslist = string.Join(", ", wddStatus.Items.Cast<Infragistics.Web.UI.ListControls.DropDownItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());
            offerDetail.Status = statuslist == string.Empty ? null : statuslist;

            LoadOfferData(offerDetail, false);
        }
    }
}