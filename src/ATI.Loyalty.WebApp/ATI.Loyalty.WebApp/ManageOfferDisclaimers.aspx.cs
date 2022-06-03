using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.ListControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageOfferDisclaimers : System.Web.UI.Page
    {
        #region Variables, Properties & Objects
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;

        private readonly OfferDisclaimersManager _objManager = new OfferDisclaimersManager();

        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }

        #endregion Variables, Properties & Objects

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            #region Permissions
            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];

            if (_objGroupPermission.VIEWOFFERDISCLAIMERS == false)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Offer Disclaimers", "PumaMessage('" + msg + "', 'Offer Disclaimers');", true);
                return;
            }
            #endregion

            if (!IsPostBack)
            {
                btnAddManageOfferDisclamer.Enabled = _objGroupPermission.MANAGEOFFERDISCLAIMERS;
                btnSave.Enabled = _objGroupPermission.MANAGEOFFERDISCLAIMERS;
                ddlStatus.SelectedValue = ActiveFilter.Active.ToString();
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                ApplyListBoxFilter();
                DisclaimerVariables objDisclaimerVariables = new DisclaimerVariables();
                objDisclaimerVariables.Active = true;
                List<DisclaimerVariables> objDisclaimerVariablesList = _objManager.GetDisclaimerVariables(objDisclaimerVariables);

                BindDropDown(ddlDisclaimer, objDisclaimerVariablesList, "ID", "VariableName", null);
            }
        }

        protected void ddlManageOfferType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt64(ddlManageOfferType.SelectedValue) > 0)
                {
                    BindDropDown(ddlManageOfferSubType, _objManager.GetOfferSubType(new OfferSubType { OfferTypeId = Convert.ToInt64(ddlManageOfferType.SelectedValue), Active = true }), "OfferSubTypeId", "OfferSubTypeName", null);
                    ddlManageOfferSubType.CurrentValue = string.Empty;
                }
                else
                {
                    BindDropDown(ddlManageOfferSubType, new List<OfferSubType>(), "OfferSubTypeId", "OfferSubTypeName", null);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstManageOfferDisclamer_SelectedIndexChanged", "ManageOfferDisclaimers", ex.Message);
            }
        }

        protected void lstManageOfferDisclamer_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt64(lstManageOfferDisclamer.SelectedValue) > 0)
                {
                    lblErrorMsg.Text = "";
                    EnableControls(_objGroupPermission.MANAGEOFFERDISCLAIMERS);
                    BindDropDowns(Convert.ToInt64(lstManageOfferDisclamer.SelectedValue));
                    BindData(Convert.ToInt64(lstManageOfferDisclamer.SelectedValue));
                }
                else
                {
                    EnableControls(false);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstManageOfferDisclamer_SelectedIndexChanged", "ManageOfferDisclaimers", ex.Message);
            }
        }
        #endregion

        #region Custom Methods
        private void ClearControls()
        {
            hdnManageOfferDisclamerID.Value = "0";
            lblErrorMsg.Text = string.Empty;
            lstManageOfferDisclamer.SelectedIndex = -1;
            txtManageOffer.Text = string.Empty;
            chkManageOfferDisclamer.Checked = false;
            txtManagerDisclaimer.Text = string.Empty;
            BindDropDowns(null);
        }

        private void EnableControls(bool isControlEnabled)
        {
            pnlManageOfferDisclamerDetail.Enabled = isControlEnabled;
            btnSave.Enabled = isControlEnabled && _objGroupPermission.MANAGEOFFERDISCLAIMERS;
            btnCancel.Enabled = isControlEnabled;
        }

        private void BindDropDown(object drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
        {
            try
            {
                if (typeof(DropDownList) == drpObject.GetType())
                {
                    var ddl = (DropDownList)drpObject;
                    ddl.DataSource = dataBinder;
                    ddl.DataTextField = text;
                    ddl.DataValueField = value;
                    ddl.DataBind();
                    if (customSelectText != null)
                    {
                        var li = new System.Web.UI.WebControls.ListItem { Text = customSelectText, Value = "-1" };
                        ddl.Items.Insert(0, li);
                    }
                }
                else if (typeof(WebDropDown) == drpObject.GetType())
                {
                    var ddl = (WebDropDown)drpObject;
                    ddl.DataSource = dataBinder;
                    ddl.ValueField = value;
                    ddl.TextField = text;
                    ddl.DataBind();
                    if (customSelectText != null)
                    {
                        var li = new DropDownItem { Text = customSelectText, Value = "-1" };
                        ddl.Items.Insert(0, li);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDropDown", "ManageOfferDisclaimers", ex.Message);
            }
        }

        private new string Validate()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                if (string.IsNullOrEmpty(txtManageOffer.Text))
                    sb.AppendLine("Offer Disclaimers name should not be empty.");
                if (Convert.ToInt64(ddlManageOfferType.SelectedValue) < 0)
                    sb.AppendLine("Offer Type should be selected.");
                if (ddlManageOfferSubType.SelectedItems.Count == 0)
                    sb.AppendLine("Offer Sub Type should be selected.");
                if (ddlManageOfferProperty.SelectedItems.Count == 0)
                    sb.AppendLine("Offer Property should be selected.");
                return sb.ToString().Replace(Environment.NewLine, "<br />");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validate", "ManageOfferDisclaimers", ex.Message);
                return string.Empty;
            }
        }
        #endregion

        #region Get / Display

        private void BindSideList(OfferDisclaimer objEntity)
        {
            lstManageOfferDisclamer.DataSource = _objManager.GetOfferDisclaimer(objEntity);
            lstManageOfferDisclamer.DataBind();
        }

        private void BindData(long id)
        {
            hdnManageOfferDisclamerID.Value = Convert.ToString(id);
            var result = _objManager.GetOfferDisclaimer(new OfferDisclaimer { OfferDisclaimerId = id }).SingleOrDefault();
            if (result != null)
            {
                txtManageOffer.Text = result.OfferDisclaimerName;
                txtManagerDisclaimer.Text = result.OfferDisclaimerText;
                ddlManageOfferType.SelectedValue = Convert.ToString(result.OfferTypeId);
                var selectedSubTypes = result.OfferSubType.Split(',');
                var subTypes = _objManager.GetOfferSubType(new OfferSubType { OfferTypeId = Convert.ToInt64(ddlManageOfferType.SelectedValue), Active = true });
                foreach (var subType in subTypes)
                {
                    ddlManageOfferSubType.Items.Add(new DropDownItem { Text = subType.OfferSubTypeName, Value = subType.OfferSubTypeId.ToString(), Selected = selectedSubTypes.Any(x => x.ToString() == subType.OfferSubTypeId.ToString()) });
                }
                chkManageOfferDisclamer.Checked = result.Active ?? false;
            }
        }

        private void BindDropDowns(long? disclaimerId)
        {
            ddlManageOfferType.Items.Clear();
            ddlManageOfferSubType.Items.Clear();
            ddlManageOfferProperty.Items.Clear();
            // Default Load
            if (disclaimerId == null)
            {
                BindDropDown(ddlManageOfferType, null, "OfferTypeId", "OfferTypeName");
                BindDropDown(ddlManageOfferSubType, new List<OfferSubType>(), "OfferSubTypeId", "OfferSubTypeName", null);
                BindDropDown(ddlManageOfferProperty, new List<OfferProperty>(), "PropertyIDs", "Name", null);
            }
            //IN Case of Add Click
            else if (disclaimerId == 0)
            {
                BindDropDown(ddlManageOfferType, _objManager.GetOfferType(new OfferType { Active = true }), "OfferTypeId", "OfferTypeName");
                BindDropDown(ddlManageOfferSubType, new List<OfferSubType>(), "OfferSubTypeId", "OfferSubTypeName", null);
                BindDropDown(ddlManageOfferProperty, _objManager.GetDisclaimersProperties(null), "PropertyIDs", "Name", null);
                ddlManageOfferProperty.CurrentValue = string.Empty;
            }
            // In Case of Edit 
            else if (disclaimerId > 0)
            {
                BindDropDown(ddlManageOfferType, _objManager.GetOfferType(new OfferType { Active = true }), "OfferTypeId", "OfferTypeName");
                var lst = _objManager.GetDisclaimersProperties(disclaimerId);
                foreach (var prop in lst)
                {
                    ddlManageOfferProperty.Items.Add(new DropDownItem { Value = prop.PropertyIDs, Text = prop.Name, Selected = prop.IsChecked });
                }
                ddlManageOfferProperty.CurrentValue = string.Empty;
            }

        }
        #endregion

        #region Save / Updated
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet dsActiveOfferDisclaimer = _objManager.GetActiveOfferDisclaimer(Convert.ToInt64(hdnManageOfferDisclamerID.Value));
                if (!chkManageOfferDisclamer.Checked && dsActiveOfferDisclaimer.Tables[0].Rows.Count > 0)
                    lblErrorMsg.Text = "Disclaimer attached to an Offer can not be inactivated.";
                else
                {
                    string error = Validate();
                    if (!string.IsNullOrEmpty(error))
                    {
                        lblErrorMsg.Text = error;
                        return;
                    }
                    var objEntity = new OfferDisclaimer
                    {
                        OfferDisclaimerId = Convert.ToInt64(hdnManageOfferDisclamerID.Value),
                        OfferDisclaimerName = txtManageOffer.Text,
                        OfferDisclaimerText = txtManagerDisclaimer.Text,
                        OfferTypeId = Convert.ToInt32(ddlManageOfferType.SelectedValue),
                        Active = chkManageOfferDisclamer.Checked,
                    };
                    for (int i = 0; i < ddlManageOfferProperty.SelectedItems.Count; i++)
                    {
                        if (Convert.ToString(ddlManageOfferProperty.SelectedItems[i].Value).Contains("PG_"))
                            objEntity.PropertyGroupIds += string.Concat(Convert.ToString(ddlManageOfferProperty.SelectedItems[i].Value).Replace("PG_", "").ToString(), ",");
                        else if (Convert.ToString(ddlManageOfferProperty.SelectedItems[i].Value).Contains("PP_"))
                            objEntity.PropertyIds += string.Concat(Convert.ToString(ddlManageOfferProperty.SelectedItems[i].Value).Replace("PP_", "").ToString(), ",");
                    }
                    objEntity.OfferSubType = string.Join(",", ddlManageOfferSubType.SelectedItems.Select(x => x.Value));
                    long _out = 0;
                    if (hdnManageOfferDisclamerID.Value == "0")
                    {
                        objEntity.CreatedBy = _objSessionInfo.LoginName;
                        objEntity.CreatedDate = DateTime.Now;
                        _out = _objManager.InsertOfferDisclaimer(objEntity);
                    }
                    else
                    {
                        objEntity.UpdatedBy = _objSessionInfo.LoginName;
                        objEntity.UpdatedDate = DateTime.Now;
                        _out = _objManager.UpdateOfferDisclaimer(objEntity);
                    }

                    if (_out > 0)
                    {
                        long hdn = Convert.ToInt64(hdnManageOfferDisclamerID.Value);
                        ClearControls();
                        EnableControls(false);
                        ApplyListBoxFilter();
                        lblErrorMsg.Text = string.Format("Record {0} successfully", (hdn == 0 ? "inserted" : "updated"));
                        lblErrorMsg.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageOfferDisclaimers", ex.Message);
            }
        }

        protected void btnAddManageOfferDisclamer_Click(object sender, EventArgs e)
        {
            try
            {
                ClearControls();
                BindDropDowns(0);
                EnableControls(true);
                chkManageOfferDisclamer.Checked = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddManageOfferDisclamer_Click", "ManageOfferDisclaimers", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                lstManageOfferDisclamer.SelectedIndex = -1;
                ClearControls();
                EnableControls(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCancel_Click", "ManageOfferDisclaimers", ex.Message);
            }
        }
        #endregion

        #region Filter Criteria
        
        protected void DdlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidActiveFilter.Value = string.Empty;
            if (ddlStatus.SelectedValue.Equals(ActiveFilter.Active.ToString()))
            {
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
            }
            else if (ddlStatus.SelectedValue.Equals(ActiveFilter.Inactive.ToString()))
            {
                hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            }
            else
            {
                hidActiveFilter.Value = ActiveFilter.All.ToString();
            }
            ApplyListBoxFilter();
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ApplyListBoxFilter();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "ManageOfferDisclaimers", ex.Message);
            }
        }

        private void ApplyListBoxFilter()
        {
            ClearControls();
            EnableControls(false);
            var objEntity = new OfferDisclaimer();
            if (hidActiveFilter.Value == ActiveFilter.Active.ToString())
            {
                objEntity.Active = true;
            }
            else if (hidActiveFilter.Value == ActiveFilter.Inactive.ToString())
            {
                objEntity.Active = false;
            }
            else if (hidActiveFilter.Value == ActiveFilter.All.ToString())
            {
                objEntity.Active = null;
            }

            objEntity.OfferDisclaimerName = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null;
            BindSideList(objEntity);
        }
        #endregion

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            if (ddlDisclaimer.SelectedValue != "")
            {
                txtManagerDisclaimer.Text = txtManagerDisclaimer.Text + "@" + ddlDisclaimer.SelectedItem.Text;
            }
        }
    }
}