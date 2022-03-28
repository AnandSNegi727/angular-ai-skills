using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using HA.HALo.WebApp.Business;
using System.Text;
using HA.HALo.WebApp.Entity;
using BUSINESS.Manager;
using HA.HALo.WebApp.BUSINESS;
using Infragistics.Web.UI.GridControls;
using System.Configuration;
using System.EnterpriseServices;
using Entity;
using HA.Flex.DAL;
using ATI.Loyalty.Common.Utility.Utilities;
using Infragistics.Web.UI.LayoutControls;

namespace HA.HALo.WebApp
{
    public partial class AddTerminals_Popup : System.Web.UI.Page
    {
        #region Members and Variables
        DataSet dsProperty = new DataSet();
        int terminalID = 0;
        TerminalOfferManager objTerminalOfferManager = new TerminalOfferManager();
        GroupPermissionInfo _objGroupPermission;

        #endregion
        #region Page Load Events
        public void Page_Load(object sender, EventArgs e)
        {
            if ((Session["TerminalId"] != null) && (!String.IsNullOrWhiteSpace(Convert.ToString(Session["TerminalId"]))))
            {
                terminalID = Convert.ToInt32(Session["TerminalId"]);
                ddlPropertyName.Enabled = true;
            }
            if (!Page.IsPostBack)
            {
                wdwMessagePopUp.WindowState = DialogWindowState.Hidden;
                BindProperty();
                GetTerminalByid(terminalID);
            }
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                if (!_objGroupPermission.REVENUECENTEREDIT)
                    btnSave.Enabled = false;
            }
        }
        #endregion
        #region Page Events

        private bool ValidateRecord()
        {
            bool result = true;
            if (txtHaloID.Text.Trim() == "")
            {
                lblStatus.Text = "Revenue Center Name cannot be left blank.";
                return false;
            }            
            if (txtPOSTerminalID.Text.Trim() == "")
            {
                lblStatus.Text = "Revenue Center # cannot be left blank.";
                return false;
            }
            if (ddlPropertyName.SelectedValue == "0")
            {
                lblStatus.Text = "Select Property.";
                return false;
            }
            List<Terminal> objTerminals = objTerminalOfferManager.GetAllTerminals(Session["AssignedProperties"].ToString());
            if (terminalID == 0)
            {
                objTerminals = objTerminals.FindAll(x => x.HALoID.ToLower().Equals(txtHaloID.Text.ToLower()) && x.Active.Equals(true));
                if (objTerminals.Count > 0)
                {
                    lblStatus.Text = "Revenue Center Name is already exists!";
                    return false;
                }
                else
                {
                    objTerminals = objTerminals.FindAll(x => x.HALoID.ToLower().Equals(txtHaloID.Text.ToLower()) && x.Active.Equals(false) && x.PropertyID == Convert.ToInt64(ddlPropertyName.SelectedValue));
                    if (objTerminals.Count > 0)
                    {
                        lblStatus.Text = "Revenue Center Name is already exists!";
                        return false;
                    }
                }
            }
            else
            {
                objTerminals = objTerminals.Where(x => x.HALoID.ToLower() == txtHaloID.Text.ToLower() && x.Active.Equals(true) && x.HALoID != hdnHalo.Value).ToList();
                if (objTerminals.Count > 0)
                {
                    lblStatus.Text = "Revenue Center Name is already exists!";
                    return false;
                }
                else
                {
                    objTerminals = objTerminals.FindAll(x => x.HALoID.ToLower().Equals(txtHaloID.Text.ToLower()) && x.Active.Equals(false) && x.PropertyID == Convert.ToInt64(ddlPropertyName.SelectedValue) && x.HALoID != hdnHalo.Value).ToList();
                    if (objTerminals.Count > 0)
                    {
                        lblStatus.Text = "Revenue Center Name is already exists!";
                        return false;
                    }
                }
            }

            if (txtPOSTerminalID.Text != "")
            {
                if (terminalID == 0)
                {
                    if (!objTerminalOfferManager.IsExistsPOSTerminalId(txtPOSTerminalID.Text, Convert.ToInt64(ddlPropertyName.SelectedValue)))
                    {
                        lblStatus.Text = "Revenue Center # is already mapped with other Revenue Center Name.";
                        return false;
                    }
                }
                else
                {
                    if (hdnPOSTerminalId.Value != "")
                    {
                        if (txtPOSTerminalID.Text == hdnPOSTerminalId.Value)
                        {
                            return true;
                        }
                        if (!objTerminalOfferManager.IsExistsPOSTerminalId(txtPOSTerminalID.Text, Convert.ToInt64(ddlPropertyName.SelectedValue)))
                        {
                            lblStatus.Text = "Revenue Center # is already mapped with other Revenue Center Name.";
                            return false;
                        }
                    }
                    else
                    {
                        if (!objTerminalOfferManager.IsExistsPOSTerminalId(txtPOSTerminalID.Text, Convert.ToInt64(ddlPropertyName.SelectedValue)))
                        {
                            lblStatus.Text = "Revenue Center # is already mapped with other Revenue Center Name.";
                            return false;
                        }
                    }

                }
            }
            return result;
        }

        private void SaveRecord()
        {
            long ID;
            try
            {
                string userName = string.Empty;
                SessionInfo objgetSessionInfo = new SessionInfo();
                objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
                userName = objgetSessionInfo.LoginName;
                Session["TerminalId"] = null;
                Terminal objTerminal = new Terminal();
                objTerminal.TerminalID = terminalID;
                objTerminal.HALoID = Convert.ToString(txtHaloID.Text.Trim());
                objTerminal.POSTerminalID = Convert.ToString(txtPOSTerminalID.Text.Trim());
                objTerminal.PropertyID = Convert.ToInt64(ddlPropertyName.SelectedValue);
                objTerminal.Active = Convert.ToBoolean(chkIsActive.Checked);
                objTerminal.UpdatedBy = userName;
                objTerminal.CreatedBy = userName;

                if (terminalID == 0)
                    ID = objTerminalOfferManager.InsertTerminal(objTerminal);
                else
                    ID = objTerminalOfferManager.UpdateTerminal(objTerminal);

                if (ID > 0)
                {
                    lblMessage.Text = "The changes have been successfully saved.";
                    wdwMessagePopUp.WindowState = DialogWindowState.Normal;
                    ScriptManager.RegisterStartupScript(this, GetType(), "AutoClose", "AutoClose();", true);
                }
                else
                {
                    lblMessage.Text = "An error has occured and the changes could not be saved.";
                    wdwMessagePopUp.WindowState = DialogWindowState.Normal;
                    ScriptManager.RegisterStartupScript(this, GetType(), "AutoClose", "AutoClose();", true);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AddTerminal", "AddTerminal", ex.Message);
            }
        }

        protected void btnSave_OnClick(object sender, EventArgs e)
        {
            if (ValidateRecord())
                SaveRecord();
            else
                lblMessage.Visible = true;
        }

        protected void btnOk_OnClick(object sender, EventArgs e)
        {
            wdwMessagePopUp.WindowState = DialogWindowState.Hidden;
        }
        #endregion

        #region Methods

        private void BindProperty()
        {
            string line = Session["LoginProperties"].ToString();
            var userProps = line.Split(',').ToList();
            List<LookupInfo> stList = objTerminalOfferManager.GetPropertyList(Session["AssignedProperties"].ToString());
            var result = stList.Where(x => userProps.Contains(x.ID.ToString())).ToList();

            result.Insert(0, new LookupInfo() { ID = 0, Name = "Select One" });
            ddlPropertyName.DataSource = result;
            ddlPropertyName.DataTextField = "Name";
            ddlPropertyName.DataValueField = "ID";
            ddlPropertyName.DataBind();
        }

        private void GetTerminalByid(long terminalID)
        {
            Terminal terminal = new Terminal();
            var ds = objTerminalOfferManager.GetTerminalbyID(terminalID);
            try
            {
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    txtHaloID.Text = ds.Tables[0].Rows[0]["HALoID"].ToString();
                    txtPOSTerminalID.Text = ds.Tables[0].Rows[0]["POSTerminalID"].ToString();
                    ddlPropertyName.SelectedValue = ds.Tables[0].Rows[0]["PropertyID"].ToString();
                    chkIsActive.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["Active"].ToString());
                    hdnHalo.Value = ds.Tables[0].Rows[0]["HALoID"].ToString();
                    hdnPOSTerminalId.Value = ds.Tables[0].Rows[0]["POSTerminalID"].ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferDetails", "RedeemOffer", ex.Message);
            }
        }

        #endregion

    }
}