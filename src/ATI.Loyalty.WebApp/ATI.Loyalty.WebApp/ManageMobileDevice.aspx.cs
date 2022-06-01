using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using System.Drawing;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageMobileDevice : Page
    {
        #region Variables, Properties & Objects
        SessionInfo _objGetSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        readonly MobileDeviceDAL _dal = new MobileDeviceDAL();
        #endregion

        #region ViewState

        #endregion

        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objGetSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] != null)
                {
                    _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                }

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (!_objGroupPermission.MANAGEMOBILEDEVICES)
                {
                    string Msg = "User does not have permissions to use this function";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Manage Mobile Device", "PumaMessage('" + Msg + "', 'Manage Mobile Device');", true);
                    return;
                }
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    hidActiveFilter.Value = "A";
                    BindOwnership();
                    BindDeviceType();
                    BindStatus(true);
                    GetMobileDevice();
                    hidID.Value = "-1";
                    ToggleControl(false);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageMobileDevice", ex.Message);
            }

            lblMessage.Text = "";
        }

        #endregion Page Events

        #region Methods to display/bind Link Types

        private void BindOwnership()
        {
            ddlDeviceOwnership.DataSource = _dal.GetAllActive_UC_X_DeviceOwnership();
            ddlDeviceOwnership.DataTextField = "Name";
            ddlDeviceOwnership.DataValueField = "ID";
            ddlDeviceOwnership.DataBind();
        }
        private void BindDeviceType()
        {
            ddlDeviceType.DataSource = _dal.GetAllActive_UC_X_DeviceType();
            ddlDeviceType.DataTextField = "Name";
            ddlDeviceType.DataValueField = "ID";
            ddlDeviceType.DataBind();
        }
        private void BindStatus(bool includePending)
        {
            ListItemCollection list = new ListItemCollection();
            list.Add(new ListItem("Active", "A"));
            if (includePending) list.Add(new ListItem("Pending", "P"));
            list.Add(new ListItem("Inactive", "I"));
            ddlStatus.DataSource = list;
            ddlStatus.DataTextField = "Text";
            ddlStatus.DataValueField = "Value";
            ddlStatus.DataBind();
        }
        private void GetMobileDevice()
        {
            try
            {
                var objEntity = new MobileDeviceEntity();
                switch (hidActiveFilter.Value)
                {
                    case "A":
                        objEntity.Status = "A";
                        //grdMobileDevice.DataSource = _dal.GetMobileDevice(objEntity);
                        break;
                    case "P":
                        objEntity.Status = "P";
                        //grdMobileDevice.DataSource = _dal.GetMobileDevice(objEntity);
                        break;
                    case "I":
                        objEntity.Status = "I";
                        //grdMobileDevice.DataSource = _dal.GetMobileDevice(objEntity);
                        break;
                    case "ALL":
                        objEntity.Status = "ALL";
                        //grdMobileDevice.DataSource = _dal.GetMobileDevice(objEntity);
                        break;
                }
                //grdMobileDevice.DataBind();
                btnApplyFilter_Click(null, null);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMobileDevice", "ManageMobileDevice", ex.Message);
            }
        }

        private void SearchMobileDeviceByText(string searchValue)
        {
            try
            {
                var objEntity = new MobileDeviceEntity {Status = ddlStts.SelectedValue};
                if (!string.IsNullOrEmpty(searchValue.Trim()))
                    objEntity.SearchText = searchValue.Trim();

                var objResult = _dal.GetMobileDevice(objEntity);
                grdMobileDevice.DataSource = objResult;
                grdMobileDevice.DataBind();
                ResetControl();
                ToggleControl(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchMobileDeviceByText", "ManageMobileDevice", ex.Message);
            }
        }

        private void ClearSelectGridRow()
        {
            grdMobileDevice.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
            {
                if (x.RowType == DataControlRowType.DataRow)
                {
                    x.Cells[0].ForeColor = Color.Black;
                }
            });
        }

        private void SelectGridRow(long id)
        {
            grdMobileDevice.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
            {
                if (x.RowType == DataControlRowType.DataRow)
                {
                    var hdnId = x.FindControl("hdnID") as HiddenField;
                    if (hdnId != null && hdnId.Value == Convert.ToString(id))
                    {
                        x.Cells[0].ForeColor = Color.Crimson;
                    }
                    else
                    {
                        x.Cells[0].ForeColor = Color.Black;
                    }
                }
            });
        }

        private void LoadMobileDeviceDetails(long deviceId)
        {
            try
            {
                ToggleControl(true);

                var objResult = _dal.GetMobileDevice(new MobileDeviceEntity { DeviceID = deviceId }).FirstOrDefault();
                if (objResult != null)
                {
                    lblUDID.Text = Convert.ToString(objResult.UDID);
                    hidID.Value = Convert.ToString(deviceId);

                    txtDeviceName.Text = objResult.DeviceName == "(empty)" ? "" : objResult.DeviceName;
                    txtDescription.Text = objResult.DeviceDescription;

                    if (objResult.DeviceOwnershipID == 0)
                        ddlDeviceOwnership.SelectedIndex = -1;
                    else
                        ddlDeviceOwnership.SelectedValue = objResult.DeviceOwnershipID.ToString();

                    if (objResult.DeviceTypeID == 0)
                        ddlDeviceType.SelectedIndex = -1;
                    else
                        ddlDeviceType.SelectedValue = objResult.DeviceTypeID.ToString();

                    if (objResult.Status == "P")
                    {
                        BindStatus(true);
                        lblDateActivated.Text = string.Format("Date Added:{0:MM/dd/yyyy}", objResult.Added);
                    }
                    else
                    {
                        BindStatus(false);
                        lblDateActivated.Text = (objResult.Status == "A")? string.Format("Date Activated:{0:MM/dd/yyyy}", objResult.Added):string.Empty;

                    }
                    ddlStatus.SelectedValue = objResult.Status;

                    var dsDeviceActionLog = _dal.GetByDeviceID_UC_L_ActionLog(objResult.DeviceID);
                    wdgDeviceActionLogs.ClearDataSource();
                    wdgDeviceActionLogs.DataSource = dsDeviceActionLog;
                    wdgDeviceActionLogs.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadMobileDeviceDetails", "ManageMobileDevice", ex.Message);
            }
        }
        #endregion        

        #region filter
       
        protected void ddlStts_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ddlStts.SelectedValue;
            GetMobileDevice();
        }

        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            SearchMobileDeviceByText(txtFilter.Text.Trim());
        }

        protected void grdMobileDevice_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Select")
            {
                LoadMobileDeviceDetails(Convert.ToInt64(e.CommandArgument));
                SelectGridRow(Convert.ToInt64(e.CommandArgument));
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            foreach (GridViewRow row in grdMobileDevice.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                    row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                    row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdMobileDevice,
                        "Select$" + ((HiddenField)row.FindControl("hdnID")).Value, true);
                }
            }
            base.Render(writer);
        }

        protected void grdMobileDevice_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdMobileDevice.PageIndex = e.NewPageIndex;
            GetMobileDevice();
        }
        #endregion filter

        #region Save/Cancel Mobile Device

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDeviceName.Text == "")
                {
                    lblMessage.Text = "Device Name is required";
                    return;
                }
                if (hidID.Value == string.Empty)
                    hidID.Value = "-1";
                var mobileDevice = new MobileDeviceEntity
                {
                    DeviceID = Convert.ToInt64(hidID.Value),
                    Status = ddlStatus.SelectedValue,
                    UpdatedBy = _objGetSessionInfo.LoginName,
                    DeviceName = txtDeviceName.Text,
                    DeviceDescription = txtDescription.Text,
                    DeviceOwnershipID = Convert.ToInt64(ddlDeviceOwnership.SelectedValue),
                    DeviceTypeID = Convert.ToInt64(ddlDeviceType.SelectedValue),
                };

                _dal.UpdateMobileDevice(mobileDevice);
                GetMobileDevice();
                ResetControl();
                ToggleControl(false);
                lblMessage.Text = "Mobile Device Updated";
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "Manage Mobile Device", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(false);
            ClearSelectGridRow();
            GetMobileDevice();
        }
        #endregion

        #region Custom Function
        /// <summary>
        /// Clear Controls after save or pressing cancel button
        /// </summary>
        private void ResetControl()
        {
            lblUDID.Text = string.Empty;
            lblMessage.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtDeviceName.Text = string.Empty;
            ddlStatus.SelectedValue = "A";
            ddlDeviceOwnership.SelectedIndex = -1;
            ddlDeviceType.SelectedIndex = -1;
            lblDateActivated.Text = string.Empty;
            hidID.Value = "-1";
            wdgDeviceActionLogs.ClearDataSource();
        }

        /// <summary>
        /// Enable / Disable Controls
        /// </summary>
        /// <param name="value"></param>
        private void ToggleControl(bool value)
        {
            btnSave.Visible = value;
            btnCancel.Visible = value;
            txtDeviceName.Enabled = value;
            txtDescription.Enabled = value;
            ddlDeviceOwnership.Enabled = value;
            ddlDeviceType.Enabled = value;
            ddlStatus.Enabled = value;
        }
        #endregion

       
    }
}