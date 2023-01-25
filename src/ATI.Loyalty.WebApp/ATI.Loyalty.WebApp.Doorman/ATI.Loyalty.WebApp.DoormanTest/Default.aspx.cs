using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Sql;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Doorman.DAL;
using ATI.Loyalty.Doorman.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.UI;

namespace DoormanTest
{
    public partial class _Default : System.Web.UI.Page
    {       

        GroupPermissionInfo objGroupPermission;


        SqlDbConnectFactory conn;
        htmlMonth month = new htmlMonth();
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Session["ADGroupList"] = "UC_Admin";
                objGroupPermission = new GroupPermissionInfo();
                objGroupPermission.SetEDITDOORMANOVERRIDE(false);
                objGroupPermission.EDITDOORMANSCHEDULE = true;
                objGroupPermission.EDITDOORMANS = true;


                string doormancnn = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
                //"data source=UNIV-MHG-DB1;initial catalog=HaloCoreDB;user id=haadmin;password=House.adv10;";
                conn = new SqlDbConnectFactory(doormancnn);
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
                    ddlDoorman_SelectedIndexChanged(null, null);

                    BindMonth();
                    btnNormal_Click(null, null);

                    BindLocation2();
                    ddlLocation2_SelectedIndexChanged(null, null);

                }
                lblMessage.Text = "";
                lblMessage2.Text = "";
                txtFilter.Text = "";
                txtFilterDoorman.Text = "";
            }
            catch (Exception)
            {
                //ErrorLoggerDAL.ErrorLog("Page_Load", "Manage Doorman Calendar", ex.Message);
            }
        }

        #region Tab Menu Event
        protected void btnOverride_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Doorman Calendar Control - Override Cost";
            pnlManageCost.Visible = true;
            pnlManageDoorman.Visible = false;
            btnNormal.ImageUrl = "Images/buttonManageDoormanAccessCost.png";
            btnManageDoorman.ImageUrl = "Images/buttonManageDoormans.png";
            btnOverride.ImageUrl = "Images/buttonManageOverrideCost_ON.png";
            if (hidDoormanScheduleID.Value != "")
            {
                pnlOverride.Visible = true;
                pnlNormal.Visible = false;
                setPermissions();
            }
        }
        protected void btnNormal_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Doorman Calendar Control - Manage Peak and Non-Peak Cost";
            pnlManageCost.Visible = true;
            pnlManageDoorman.Visible = false;
            btnNormal.ImageUrl = "Images/buttonManageDoormanAccessCost_ON.png";
            btnManageDoorman.ImageUrl = "Images/buttonManageDoormans.png";
            btnOverride.ImageUrl = "Images/buttonManageOverrideCost.png";
            if (hidDoormanScheduleID.Value != "")
            {
                pnlOverride.Visible = false;
                pnlNormal.Visible = true;
                setPermissions();
            }
        }
        protected void btnManageDoorman_Click(object sender, EventArgs e)
        {
            lblSubHeader.Text = "Doorman Calendar Control - Manage Doorman";
            pnlManageDoorman.Visible = true;
            pnlManageCost.Visible = false;
            btnNormal.ImageUrl = "Images/buttonManageDoormanAccessCost.png";
            btnManageDoorman.ImageUrl = "Images/buttonManageDoormans_ON.png";
            btnOverride.ImageUrl = "Images/buttonManageOverrideCost.png";
        }

        #endregion


        private void displaymonth()
        {
            month.month = Convert.ToDateTime(hidCurrentMonth.Value);
            DoormanDAL dal = new DoormanDAL(conn);
            List<ScheduleObject> ones = dal.GetDoormanSchedule(Convert.ToInt64(hidDoormanScheduleID.Value), null);
            ScheduleObject one = ones[0];
            month.SetSchedule(one);
            List<OverrideScheduleObject> twos = dal.GetDoormanOverrideSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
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
            DoormanDAL dal = new DoormanDAL(conn);
            string adsgroup = Session["ADGroupList"] as string;
            List<LocationObject> list = dal.GetLocationList(adsgroup);
            ddlLocation.DataSource = list;
            ddlLocation.DataTextField = "PropertyName";
            ddlLocation.DataValueField = "PropertyID";
            ddlLocation.DataBind();
        }


        private void BindDoorman(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> list = dal.GetDoormanList(null, PropertyID);
            ddlDoorman.DataSource = list;
            ddlDoorman.DataTextField = "Name";
            ddlDoorman.DataValueField = "ID";
            ddlDoorman.DataBind();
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
            hidDoormanScheduleID.Value = one.ScheduleID.ToString();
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
            hidDoormanOverrideScheduleID.Value = "";
            txtEventName.Text = "";
            txtFrom.Text = "";
            txtTo.Text = "";
            txtCost.Text = "";
            btnDeleteEvent.Visible = false;
        }

        private void ResetDoorman()
        {
            hidDoormanID.Value = "";
            txtDoormanName.Text = "";
            txtDoormanDescription.Text = "";
            txtNonGamingCompPrice.Text = "";
            txtRevenueCenter.Text = "";
            lblMessage2.Text = "";
            btnDeleteDoorman.Visible = false;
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
            BindDoorman(Convert.ToInt64(ddlLocation.SelectedValue));
            ddlDoorman_SelectedIndexChanged(null, null);
            if (hidDoormanScheduleID.Value != "")
            {
                BindMonth();
                btnNormal_Click(null, null);
            }
        }
        protected void ddlDoorman_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (hidDoormanScheduleID.Value != "")
            //{
            DoormanDAL dal = new DoormanDAL(conn);
            List<ScheduleObject> ones = dal.GetDoormanSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
            ScheduleObject one;
            if (ones == null || ones.Count==0 )
            {
                one = new ScheduleObject();
                one.ScheduleID = 0;
                one.DoormanID = Convert.ToInt64(ddlDoorman.SelectedValue);
                one.Name = ddlDoorman.SelectedItem.Text;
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
                one.UpdatedBy = "Doorman";
                one = dal.InsUpdDoormanSchedule(one);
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

            List<OverrideScheduleObject> twos = dal.GetDoormanOverrideSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
            BindOverrideSchedule(twos);
            pnlRight.Visible = true;
            //}
            //else
            //{
            //    hidDoormanScheduleID.Value = "";
            //    pnlNormal.Visible = false;
            //    pnlOverride.Visible = false;
            //    pnlRight.Visible = false;
            //}
        }
        protected void lstOverrideEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidDoormanOverrideScheduleID.Value = lstOverrideEvent.SelectedValue;
            DoormanDAL dal = new DoormanDAL(conn);
            List<OverrideScheduleObject> ones = dal.GetDoormanOverrideSchedule(Convert.ToInt64(hidDoormanOverrideScheduleID.Value), null);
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
            DoormanDAL dal = new DoormanDAL(conn);
            OverrideScheduleObject one = new OverrideScheduleObject();
            one.OverrideScheduleID = Convert.ToInt64(hidDoormanOverrideScheduleID.Value);
            one.UpdatedBy = "Doorman";
            if (dal.DelDoormanOverrideSchedule(one))
            {
                List<OverrideScheduleObject> twos = dal.GetDoormanOverrideSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
                BindOverrideSchedule(twos);
                displaymonth();
                lblMessage.Text = "Override Event Deleted";
            }

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            if (pnlOverride.Visible)
            {

                // Save Override Events
                if (ValidOverrideSchedule())
                {
                    OverrideScheduleObject one = new OverrideScheduleObject();
                    if (hidDoormanOverrideScheduleID.Value == "")
                    {
                        one.OverrideScheduleID = 0;
                    }
                    else
                    {
                        one.OverrideScheduleID = Convert.ToInt64(hidDoormanOverrideScheduleID.Value);
                    }
                    one.Name = txtEventName.Text;
                    one.Description = txtEventName.Text;
                    one.DoormanID = Convert.ToInt64(ddlDoorman.SelectedValue);
                    one.StartTime = Convert.ToDateTime(txtFrom.Text);
                    one.EndTime = Convert.ToDateTime(txtTo.Text);
                    one.Price = Convert.ToDecimal(txtCost.Text);
                    one.Active = true;
                    one.UpdatedBy = "Doorman";
                    dal.InsUpdDoormanOverrideSchedule(one);
                    List<OverrideScheduleObject> twos = dal.GetDoormanOverrideSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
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
                    one.ScheduleID = Convert.ToInt64(hidDoormanScheduleID.Value);
                    one.DoormanID = Convert.ToInt64(ddlDoorman.SelectedValue);
                    one.Name = ddlDoorman.SelectedItem.Text;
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
                    one.UpdatedBy = "Doorman";
                    one = dal.InsUpdDoormanSchedule(one);
                    displaymonth();
                    lblMessage.Text = "Peak and Non-Peak Cost Saved!";
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ddlDoorman_SelectedIndexChanged(null, null);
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

            DoormanDAL dal = new DoormanDAL(conn);
            List<OverrideScheduleObject> twos = dal.GetDoormanOverrideSchedule(null, Convert.ToInt64(ddlDoorman.SelectedValue));
            foreach (OverrideScheduleObject two in twos)
            {
                if (tmpStart > tmpEnd)
                {
                    lblMessage.Text = "From Time cannot be after To Time";
                    return false;
                }
                if ((hidDoormanOverrideScheduleID.Value == "") || (two.OverrideScheduleID != Convert.ToInt64(hidDoormanOverrideScheduleID.Value)))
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
            btnManageDoorman.Visible = objGroupPermission.EDITDOORMANS;
            if (!pnlOverride.Visible)
            {
                if (!objGroupPermission.EDITDOORMANSCHEDULE)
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
                if (!objGroupPermission.GetEDITDOORMANOVERRIDE())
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
            DoormanDAL dal = new DoormanDAL(conn);
            string adsgroup = Session["ADGroupList"] as string;
            List<LocationObject> list = dal.GetLocationList(adsgroup);
            ddlLocation2.DataSource = list;
            ddlLocation2.DataTextField = "PropertyName";
            ddlLocation2.DataValueField = "PropertyID";
            ddlLocation2.DataBind();
        }


        #region Action for Manage Doormans
        protected void ddlLocation2_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindManageDoorman(Convert.ToInt64(ddlLocation2.SelectedValue));
            ResetDoorman();
        }
        private void BindManageDoorman(long PropertyID)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> list = dal.GetDoormanList(null, PropertyID);
            lstDoorman.DataSource = list;
            lstDoorman.DataTextField = "Name";
            lstDoorman.DataValueField = "ID";
            lstDoorman.DataBind();
        }
        protected void lstDoorman_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidDoormanID.Value = lstDoorman.SelectedValue;
            DoormanDAL dal = new DoormanDAL(conn);
            List<DoormanObject> ones = dal.GetDoormanList(Convert.ToInt64(hidDoormanID.Value), null);
            txtDoormanName.Text = ones[0].Name;
            txtNonGamingCompPrice.Text = string.Format("{0}", ones[0].NonGamingCompPrice);
            txtRevenueCenter.Text = ones[0].RevenueCenter;
            txtDoormanDescription.Text = ones[0].Description;
            btnDeleteDoorman.Visible = true;

        }
        protected void btnDeleteDoorman_Click(object sender, ImageClickEventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);

            DoormanObject one = new DoormanObject();
            one.ID = Convert.ToInt64(hidDoormanID.Value);
            one.Active = false;
                //one.Name = txtDoormanName.Text;
                //one.Description = txtDoormanDescription.Text;
                //one.NonGamingCompPrice = Convert.ToDecimal(txtNonGamingCompPrice.Text);
                //one.RevenueCenter = txtRevenueCenter.Text;
                //one.PropertyID = Convert.ToInt64(ddlLocation2.SelectedValue);
            one.UpdatedBy = "Doorman";
            dal.InsUpdDelDoorman(one);
            BindManageDoorman(Convert.ToInt64(ddlLocation2.SelectedValue));
            lblMessage2.Text = "Doorman Deleted!";
            ResetDoorman();

        }
        protected void btnSaveDoorman_Click(object sender, EventArgs e)
        {
            DoormanDAL dal = new DoormanDAL(conn);
            if (ValidDoorman())
            {
                DoormanObject one = new DoormanObject();
                if (hidDoormanID.Value == "")
                {
                    one.ID = 0;
                }
                else
                {
                    one.ID = Convert.ToInt64(hidDoormanID.Value);
                }
                one.Name = txtDoormanName.Text;
                one.Description = txtDoormanDescription.Text;
                one.NonGamingCompPrice = Convert.ToDecimal(txtNonGamingCompPrice.Text);
                one.RevenueCenter = txtRevenueCenter.Text;
                one.Active = true;
                one.PropertyID = Convert.ToInt64(ddlLocation2.SelectedValue);
                one.UpdatedBy = "Doorman";
                dal.InsUpdDelDoorman(one);
                BindManageDoorman(Convert.ToInt64(ddlLocation2.SelectedValue));
                lblMessage2.Text = "Doorman Saved!";
                ResetDoorman();

            }
        }
        protected void btnAddDoorman_Click(object sender, ImageClickEventArgs e)
        {
            lstDoorman.SelectedIndex = -1;
            ResetDoorman();

        }
        private bool ValidDoorman()
        {
            if (txtDoormanName.Text == "")
            {
                lblMessage2.Text = "Doorman Name is required";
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

        protected void btnCancelDoorman_Click(object sender, ImageClickEventArgs e)
        {
            ddlLocation2_SelectedIndexChanged(null, null);
        }
        #endregion

    }
}
