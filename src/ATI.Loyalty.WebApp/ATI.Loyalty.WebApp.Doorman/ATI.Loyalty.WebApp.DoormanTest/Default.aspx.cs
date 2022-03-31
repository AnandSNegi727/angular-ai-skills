using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HA.Lounge.Common.Sql;
using HA.Lounge.DAL;
using HA.Lounge.Data;
using System.Configuration;
using HA.HALo.WebApp.Entity;
using ATI.Loyalty.Common.Shared;

namespace LoungeTest
{
    public partial class _Default : System.Web.UI.Page
    {
        //const string loungecnn = "server=.\\HADVLOCAL;Database=HALOCoreDB1;User ID=lawsservice;Password=Penn.adv11;pooling=true;Max Pool Size=100";
        //const string loungecnn = "data source=UNIV-MHG-DB1;initial catalog=HaloCoreDB;user id=haadmin;password=House.adv10;";
        //SqlDbConnectFactory conn = new SqlDbConnectFactory(loungecnn);
        //htmlMonth month = new htmlMonth();

        GroupPermissionInfo objGroupPermission;


        SqlDbConnectFactory conn;
        htmlMonth month = new htmlMonth();
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Session["ADGroupList"] = "UC_Admin";
                objGroupPermission = new GroupPermissionInfo();
                objGroupPermission.EDITLOUNGEOVERRIDE = false;
                objGroupPermission.EDITLOUNGESCHEDULE = true;
                objGroupPermission.EDITLOUNGES = true;


                string loungecnn = ConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ToString();
                //"data source=UNIV-MHG-DB1;initial catalog=HaloCoreDB;user id=haadmin;password=House.adv10;";
                conn = new SqlDbConnectFactory(loungecnn);
                if (hidCurrentMonth.Value == "")
                {
                    hidCurrentMonth.Value = DateTime.Now.Date.ToString();
                }
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (!Page.IsPostBack)
                {
                    BindLocation();
                    ddlLocation_SelectedIndexChanged(null, null);
                    ddlLounge_SelectedIndexChanged(null, null);

                    BindMonth();
                    btnNormal_Click(null, null);

                    BindLocation2();
                    ddlLocation2_SelectedIndexChanged(null, null);

                }
                lblMessage.Text = "";
                lblMessage2.Text = "";
                txtFilter.Text = "";
                txtFilterLounge.Text = "";
            }
            catch (Exception)
            {
                //ErrorLoggerDAL.ErrorLog("Page_Load", "Manage Lounge Calendar", ex.Message);
            }
        }

        #region Tab Menu Event
        protected void btnOverride_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Lounge Calendar Control - Override Cost";
            pnlManageCost.Visible = true;
            pnlManageLounge.Visible = false;
            btnNormal.ImageUrl = "Images/buttonManageLoungeAccessCost.png";
            btnManageLounge.ImageUrl = "Images/buttonManageLounges.png";
            btnOverride.ImageUrl = "Images/buttonManageOverrideCost_ON.png";
            if (hidLoungeScheduleID.Value != "")
            {
                pnlOverride.Visible = true;
                pnlNormal.Visible = false;
                setPermissions();
            }
        }
        protected void btnNormal_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Lounge Calendar Control - Manage Peak and Non-Peak Cost";
            pnlManageCost.Visible = true;
            pnlManageLounge.Visible = false;
            btnNormal.ImageUrl = "Images/buttonManageLoungeAccessCost_ON.png";
            btnManageLounge.ImageUrl = "Images/buttonManageLounges.png";
            btnOverride.ImageUrl = "Images/buttonManageOverrideCost.png";
            if (hidLoungeScheduleID.Value != "")
            {
                pnlOverride.Visible = false;
                pnlNormal.Visible = true;
                setPermissions();
            }
        }
        protected void btnManageLounge_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Lounge Calendar Control - Manage Lounge";
            pnlManageLounge.Visible = true;
            pnlManageCost.Visible = false;
            btnNormal.ImageUrl = "Images/buttonManageLoungeAccessCost.png";
            btnManageLounge.ImageUrl = "Images/buttonManageLounges_ON.png";
            btnOverride.ImageUrl = "Images/buttonManageOverrideCost.png";
        }

        #endregion


        private void displaymonth()
        {
            month.month = Convert.ToDateTime(hidCurrentMonth.Value);
            LoungeDAL dal = new LoungeDAL(conn);
            List<ScheduleObject> ones = dal.GetLoungeSchedule(Convert.ToInt64(hidLoungeScheduleID.Value), null);
            ScheduleObject one = ones[0];
            month.SetSchedule(one);
            List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
            month.overridelist = twos;
            Literal1.Text = month.innerHtml();
            lblMonth.Text = string.Format("{0:MMMM yyyy}", month.month).ToUpper();
        }

        #region Data for Cost and Override

        private void BindMonth()
        {
            displaymonth();
        }

        private void BindLocation()
        {
            LoungeDAL dal = new LoungeDAL(conn);
            string adsgroup = Session["ADGroupList"] as string;
            List<LocationObject> list = dal.GetLocationList(adsgroup);
            ddlLocation.DataSource = list;
            ddlLocation.DataTextField = "PropertyName";
            ddlLocation.DataValueField = "PropertyID";
            ddlLocation.DataBind();
        }


        private void BindLounge(long PropertyID)
        {
            LoungeDAL dal = new LoungeDAL(conn);
            List<LoungeObject> list = dal.GetLoungeList(null, PropertyID);
            ddlLounge.DataSource = list;
            ddlLounge.DataTextField = "Name";
            ddlLounge.DataValueField = "ID";
            ddlLounge.DataBind();
        }

        private void BindSchedule(ScheduleObject one)
        {
            txtPeak.Text = string.Format("{0}", one.PeakPrice);
            txtOffPeak.Text = string.Format("{0}", one.OffPeakPrice);
            chkDay1.Checked = one.Monday;
            chkDay2.Checked = one.Tuesday;
            chkDay3.Checked = one.Wednesday;
            chkDay4.Checked = one.Thursday;
            chkDay5.Checked = one.Friday;
            chkDay6.Checked = one.Saturday;
            chkDay7.Checked = one.Sunday;
            hidLoungeScheduleID.Value = one.ScheduleID.ToString();
            //month.SetSchedule(one);
            displaymonth();
        }

        private void BindOverrideSchedule(List<OverrideScheduleObject> ones)
        {
            lstOverrideEvent.DataSource = ones;
            lstOverrideEvent.DataTextField = "Name";
            lstOverrideEvent.DataValueField = "OverrideScheduleID";
            lstOverrideEvent.DataBind();
            ResetOverride();
        }

        private void ResetOverride()
        {
            hidLoungeOverrideScheduleID.Value = "";
            txtEventName.Text = "";
            txtFrom.Text = "";
            txtTo.Text = "";
            txtCost.Text = "";
            btnDeleteEvent.Visible = false;
        }

        private void ResetLounge()
        {
            hidLoungeID.Value = "";
            txtLoungeName.Text = "";
            txtLoungeDescription.Text = "";
            txtNonGamingCompPrice.Text = "";
            txtRevenueCenter.Text = "";
            lblMessage2.Text = "";
            btnDeleteLounge.Visible = false;
        }

        #endregion

        #region Action for Cost and Override
        protected void btnNext_Click(object sender, ImageClickEventArgs e)
        {
            //month.month = month.month.AddMonths(1);
            hidCurrentMonth.Value = Convert.ToDateTime(hidCurrentMonth.Value).AddMonths(1).ToString();
            displaymonth();
        }
        protected void btnPrevious_Click(object sender, ImageClickEventArgs e)
        {
            hidCurrentMonth.Value = Convert.ToDateTime(hidCurrentMonth.Value).AddMonths(-1).ToString();
            displaymonth();

        }

        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindLounge(Convert.ToInt64(ddlLocation.SelectedValue));
            ddlLounge_SelectedIndexChanged(null, null);
            if (hidLoungeScheduleID.Value != "")
            {
                BindMonth();
                btnNormal_Click(null, null);
            }
        }
        protected void ddlLounge_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (hidLoungeScheduleID.Value != "")
            //{
            LoungeDAL dal = new LoungeDAL(conn);
            List<ScheduleObject> ones = dal.GetLoungeSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
            ScheduleObject one;
            if (ones == null || ones.Count==0 )
            {
                one = new ScheduleObject();
                one.ScheduleID = 0;
                one.LoungeID = Convert.ToInt64(ddlLounge.SelectedValue);
                one.Name = ddlLounge.SelectedItem.Text;
                one.Description = "Default Schedule";
                one.Monday = false;
                one.Tuesday = false;
                one.Wednesday = false;
                one.Thursday = false;
                one.Friday = false;
                one.Saturday = true;
                one.Sunday = true;
                one.PeakPrice = 100;
                one.OffPeakPrice = 50;
                one.Active = true;
                one.UpdatedBy = "Lounge";
                one = dal.InsUpdLoungeSchedule(one);
                if (one == null)
                {
                    return;
                }
            }
            else
            {
                one = ones[0];
            }
            BindSchedule(one);

            List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
            BindOverrideSchedule(twos);
            pnlRight.Visible = true;
            //}
            //else
            //{
            //    hidLoungeScheduleID.Value = "";
            //    pnlNormal.Visible = false;
            //    pnlOverride.Visible = false;
            //    pnlRight.Visible = false;
            //}
        }
        protected void lstOverrideEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidLoungeOverrideScheduleID.Value = lstOverrideEvent.SelectedValue;
            LoungeDAL dal = new LoungeDAL(conn);
            List<OverrideScheduleObject> ones = dal.GetLoungeOverrideSchedule(Convert.ToInt64(hidLoungeOverrideScheduleID.Value), null);
            txtEventName.Text = ones[0].Name;
            txtFrom.Text = string.Format("{0:MM/dd/yyyy hh:mm tt}", ones[0].StartTime);
            txtTo.Text = string.Format("{0:MM/dd/yyyy hh:mm tt}", ones[0].EndTime);
            txtCost.Text = string.Format("{0:F0}", ones[0].Price);
            btnDeleteEvent.Visible = true;
        }

        protected void btnAddEvent_Click(object sender, ImageClickEventArgs e)
        {
            lstOverrideEvent.SelectedIndex = -1;
            ResetOverride();
        }
        protected void btnDeleteEvent_Click(object sender, ImageClickEventArgs e)
        {
            LoungeDAL dal = new LoungeDAL(conn);
            OverrideScheduleObject one = new OverrideScheduleObject();
            one.OverrideScheduleID = Convert.ToInt64(hidLoungeOverrideScheduleID.Value);
            one.UpdatedBy = "Lounge";
            if (dal.DelLoungeOverrideSchedule(one))
            {
                List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
                BindOverrideSchedule(twos);
                displaymonth();
                lblMessage.Text = "Override Event Deleted";
            }

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            LoungeDAL dal = new LoungeDAL(conn);
            if (pnlOverride.Visible)
            {

                // Save Override Events
                if (ValidOverrideSchedule())
                {
                    OverrideScheduleObject one = new OverrideScheduleObject();
                    if (hidLoungeOverrideScheduleID.Value == "")
                    {
                        one.OverrideScheduleID = 0;
                    }
                    else
                    {
                        one.OverrideScheduleID = Convert.ToInt64(hidLoungeOverrideScheduleID.Value);
                    }
                    one.Name = txtEventName.Text;
                    one.Description = txtEventName.Text;
                    one.LoungeID = Convert.ToInt64(ddlLounge.SelectedValue);
                    one.StartTime = Convert.ToDateTime(txtFrom.Text);
                    one.EndTime = Convert.ToDateTime(txtTo.Text);
                    one.Price = Convert.ToDecimal(txtCost.Text);
                    one.Active = true;
                    one.UpdatedBy = "Lounge";
                    dal.InsUpdLoungeOverrideSchedule(one);
                    List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
                    BindOverrideSchedule(twos);
                    displaymonth();
                    lblMessage.Text = "Override Event Saved!";
                }
            }
            else
            {
                if (ValidSchedule())
                {
                    // Save Peak/OffPeak Value
                    ScheduleObject one = new ScheduleObject();
                    one.ScheduleID = Convert.ToInt64(hidLoungeScheduleID.Value);
                    one.LoungeID = Convert.ToInt64(ddlLounge.SelectedValue);
                    one.Name = ddlLounge.SelectedItem.Text;
                    one.Description = one.Name;
                    one.Monday = chkDay1.Checked;
                    one.Tuesday = chkDay2.Checked;
                    one.Wednesday = chkDay3.Checked;
                    one.Thursday = chkDay4.Checked;
                    one.Friday = chkDay5.Checked;
                    one.Saturday = chkDay6.Checked;
                    one.Sunday = chkDay7.Checked;
                    one.PeakPrice = Convert.ToDecimal(txtPeak.Text);
                    one.OffPeakPrice = Convert.ToDecimal(txtOffPeak.Text);
                    one.Active = true;
                    one.UpdatedBy = "Lounge";
                    one = dal.InsUpdLoungeSchedule(one);
                    displaymonth();
                    lblMessage.Text = "Peak and Non-Peak Cost Saved!";
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ddlLounge_SelectedIndexChanged(null, null);
        }

        private bool ValidSchedule()
        {
            decimal tmp;
            if (!Decimal.TryParse(txtPeak.Text, out tmp))
            {
                lblMessage.Text = "Invalid Peak Price";
                return false;
            }
            if (!Decimal.TryParse(txtOffPeak.Text, out tmp))
            {
                lblMessage.Text = "Invalid Off Peak Price";
                return false;
            }
            return true;
        }
        private bool ValidOverrideSchedule()
        {
            if (txtEventName.Text == "")
            {
                lblMessage.Text = "Event Name is required";
                return false;
            }
            decimal tmp;
            if (!Decimal.TryParse(txtCost.Text, out tmp))
            {
                lblMessage.Text = "Invalid Override Cost";
                return false;
            }
            DateTime tmpStart;
            if (!DateTime.TryParse(txtFrom.Text, out tmpStart))
            {
                lblMessage.Text = "Invalid Start Date";
                return false;
            }
            DateTime tmpEnd;
            if (!DateTime.TryParse(txtTo.Text, out tmpEnd))
            {
                lblMessage.Text = "Invalid End Date";
                return false;
            }

            LoungeDAL dal = new LoungeDAL(conn);
            List<OverrideScheduleObject> twos = dal.GetLoungeOverrideSchedule(null, Convert.ToInt64(ddlLounge.SelectedValue));
            foreach (OverrideScheduleObject two in twos)
            {
                if (tmpStart > tmpEnd)
                {
                    lblMessage.Text = "From Time cannot be after To Time";
                    return false;
                }
                if ((hidLoungeOverrideScheduleID.Value == "") || (two.OverrideScheduleID != Convert.ToInt64(hidLoungeOverrideScheduleID.Value)))
                {
                    if (tmpStart.Date <= two.StartTime.Date && tmpEnd.Date >= two.StartTime.Date)
                    {
                        lblMessage.Text = string.Format("Override conflict with {0}", two.Name);
                        return false;
                    }
                    if (two.StartTime.Date <= tmpStart.Date && two.EndTime.Date >= tmpStart.Date)
                    {
                        lblMessage.Text = string.Format("Override conflict with {0}", two.Name);
                        return false;
                    }
                    //if (tmpEnd > two.EndTime && tmpStart <= two.EndTime)
                    //{
                    //    lblMessage.Text = string.Format("Override confict with {0}", two.Name);
                    //    return false;
                    //}
                    //if (tmpStart < two.StartTime && tmpEnd >= two.EndTime)
                    //{
                    //    lblMessage.Text = string.Format("Override confict with {0}", two.Name);
                    //    return false;
                    //}
                }
            }

            return true;
        }
        #endregion

        #region SET PERMISSIONS

        private void setPermissions()
        {
            btnManageLounge.Visible = objGroupPermission.EDITLOUNGES;
            if (!pnlOverride.Visible)
            {
                if (!objGroupPermission.EDITLOUNGESCHEDULE)
                {
                    pnlNormal.Enabled = false;
                    btnSave.Enabled = false;
                }
                else
                {
                    pnlNormal.Enabled = true;
                    btnSave.Enabled = true;
                }
            }
            else
            {
                if (!objGroupPermission.EDITLOUNGEOVERRIDE)
                {
                    btnSave.Enabled = false;
                    pnlOverride.Enabled = false;
                    btnAddEvent.Enabled = false;
                    btnDeleteEvent.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    pnlOverride.Enabled = true;
                    btnAddEvent.Enabled = true;
                    btnDeleteEvent.Enabled = true;
                }
            }
        }

        #endregion


        private void BindLocation2()
        {
            LoungeDAL dal = new LoungeDAL(conn);
            string adsgroup = Session["ADGroupList"] as string;
            List<LocationObject> list = dal.GetLocationList(adsgroup);
            ddlLocation2.DataSource = list;
            ddlLocation2.DataTextField = "PropertyName";
            ddlLocation2.DataValueField = "PropertyID";
            ddlLocation2.DataBind();
        }


        #region Action for Manage Lounges
        protected void ddlLocation2_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindManageLounge(Convert.ToInt64(ddlLocation2.SelectedValue));
            ResetLounge();
        }
        private void BindManageLounge(long PropertyID)
        {
            LoungeDAL dal = new LoungeDAL(conn);
            List<LoungeObject> list = dal.GetLoungeList(null, PropertyID);
            lstLounge.DataSource = list;
            lstLounge.DataTextField = "Name";
            lstLounge.DataValueField = "ID";
            lstLounge.DataBind();
        }
        protected void lstLounge_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidLoungeID.Value = lstLounge.SelectedValue;
            LoungeDAL dal = new LoungeDAL(conn);
            List<LoungeObject> ones = dal.GetLoungeList(Convert.ToInt64(hidLoungeID.Value), null);
            txtLoungeName.Text = ones[0].Name;
            txtNonGamingCompPrice.Text = string.Format("{0}", ones[0].NonGamingCompPrice);
            txtRevenueCenter.Text = ones[0].RevenueCenter;
            txtLoungeDescription.Text = ones[0].Description;
            btnDeleteLounge.Visible = true;

        }
        protected void btnDeleteLounge_Click(object sender, ImageClickEventArgs e)
        {
            LoungeDAL dal = new LoungeDAL(conn);

            LoungeObject one = new LoungeObject();
            one.ID = Convert.ToInt64(hidLoungeID.Value);
            one.Active = false;
                //one.Name = txtLoungeName.Text;
                //one.Description = txtLoungeDescription.Text;
                //one.NonGamingCompPrice = Convert.ToDecimal(txtNonGamingCompPrice.Text);
                //one.RevenueCenter = txtRevenueCenter.Text;
                //one.PropertyID = Convert.ToInt64(ddlLocation2.SelectedValue);
            one.UpdatedBy = "Lounge";
            dal.InsUpdDelLounge(one);
            BindManageLounge(Convert.ToInt64(ddlLocation2.SelectedValue));
            lblMessage2.Text = "Lounge Deleted!";
            ResetLounge();

        }
        protected void btnSaveLounge_Click(object sender, EventArgs e)
        {
            LoungeDAL dal = new LoungeDAL(conn);
            if (ValidLounge())
            {
                LoungeObject one = new LoungeObject();
                if (hidLoungeID.Value == "")
                {
                    one.ID = 0;
                }
                else
                {
                    one.ID = Convert.ToInt64(hidLoungeID.Value);
                }
                one.Name = txtLoungeName.Text;
                one.Description = txtLoungeDescription.Text;
                one.NonGamingCompPrice = Convert.ToDecimal(txtNonGamingCompPrice.Text);
                one.RevenueCenter = txtRevenueCenter.Text;
                one.Active = true;
                one.PropertyID = Convert.ToInt64(ddlLocation2.SelectedValue);
                one.UpdatedBy = "Lounge";
                dal.InsUpdDelLounge(one);
                BindManageLounge(Convert.ToInt64(ddlLocation2.SelectedValue));
                lblMessage2.Text = "Lounge Saved!";
                ResetLounge();

            }
        }
        protected void btnAddLounge_Click(object sender, ImageClickEventArgs e)
        {
            lstLounge.SelectedIndex = -1;
            ResetLounge();

        }
        private bool ValidLounge()
        {
            if (txtLoungeName.Text == "")
            {
                lblMessage2.Text = "Lounge Name is required";
                return false;
            }
            decimal tmp;
            if (!Decimal.TryParse(txtNonGamingCompPrice.Text, out tmp))
            {
                lblMessage2.Text = "Invalid Non Gaming Comp Price";
                return false;
            }
            return true;
        }

        protected void btnCancelLounge_Click(object sender, ImageClickEventArgs e)
        {
            ddlLocation2_SelectedIndexChanged(null, null);
        }
        #endregion

    }
}
