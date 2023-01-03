using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using ATI.Loyalty.Common.Shared.BusinessObjects.NetworkSubnet;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class ManagePropertyNetworkRange : System.Web.UI.Page
    {
        #region Variables, Properties & Objects
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;
        private const string SOMETHING_WENT_WRONG = "Something went wrong";
        private const string RECORD_DELETED = "Record Deleted Successfully";
        private const string RECORD_INSERTED = "Range is successfully Inserted";
        private const string OVERLOAPPING_IP_ADDRESS = "IP Range is overlapping with saved IP Address Ranges";
        private const string FROM_IP_IS_GREATER = "From Network Address cannot be greater than To Network Address";
        private const string INVALID_TO_NETWORK = "To Network Address is not valid";
        private const string INVALID_FROM_NETWORK = "From Network Address is not valid";
        
        private readonly PropertyNetworkRangeManager _objPropertyNetworkRangeManager = new PropertyNetworkRangeManager();
        List<PropertyNetworkSubnetConfig> lstAllIPRanges = new List<PropertyNetworkSubnetConfig>();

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
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");

            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];

            if (!_objGroupPermission.VIEWNETWORKSUBNETCONFIG)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "ManagePropertyNetworkRange", "PumaMessage('" + msg + "', 'Manage Property NetworkRange');", true);
                return;
            }

            btnAddRange.Visible = _objGroupPermission.ADDNETWORKSUBNETCONFIG;
            btnSave.Visible = _objGroupPermission.ADDNETWORKSUBNETCONFIG;
            btnCancel.Visible = _objGroupPermission.ADDNETWORKSUBNETCONFIG;
            #endregion
            if (!IsPostBack)
            {
                BindSideList();
                lstPropertylst.SelectedIndex = 0;
                hdnPropertyId.Value = lstPropertylst.SelectedValue.ToString();
                EnableDisableControl(false);
                ResetControl();
            }
            if (lstPropertylst.Items.Count > 0)
            {
                PopulateGridData(Convert.ToInt64(lstPropertylst.SelectedValue), _objGroupPermission.DELETENETWORKSUBNETCONFIG);
            }
            else
            {
                btnAddRange.Enabled = false;
                EnableDisableControl(false);
                const string msg = "No Property is assigned to AD Group";
                ScriptManager.RegisterStartupScript(Page, GetType(), "ManagePropertyNetworkRange", "PumaMessage('" + msg + "', 'Manage Property NetworkRange');", true);
            }
        }
        #endregion

        #region Methods
        public void EnableDisableControl(bool bFlag)
        {
            txtfromOctet1.Enabled = bFlag;
            txtfromOctet2.Enabled = bFlag;
            txtfromOctet3.Enabled = bFlag;

            txtToOctet1.Enabled = bFlag;
            txtToOctet2.Enabled = bFlag;
            txtToOctet3.Enabled = bFlag;

            btnSave.Enabled = bFlag;
            btnCancel.Enabled = bFlag;

            btnSave.Visible = _objGroupPermission.ADDNETWORKSUBNETCONFIG;
            btnCancel.Visible = _objGroupPermission.ADDNETWORKSUBNETCONFIG;
        }

        public void ResetControl()
        {
            lblErrorMsg.Text = string.Empty;
            txtfromOctet1.Text = string.Empty;
            txtfromOctet2.Text = string.Empty;
            txtfromOctet3.Text = string.Empty;

            txtToOctet1.Text = string.Empty;
            txtToOctet2.Text = string.Empty;
            txtToOctet3.Text = string.Empty;
        }

        public void PopulateGridData(long PropertyID, bool Visibility = true)
        {
            try
            {
                List<PropertyNetworkSubnetConfig> lstIPRanges = new List<PropertyNetworkSubnetConfig>();
                lstAllIPRanges = _objPropertyNetworkRangeManager.PropertyNetworkSubnetConfig_GET(0, Visibility);
                lstIPRanges = lstAllIPRanges.FindAll(x => x.PropertyID == PropertyID).OrderByDescending(x => x.ID).ToList();
                whdgViewIPRangeGrid.Rows.Clear();
                whdgViewIPRangeGrid.DataSource = lstIPRanges;
                whdgViewIPRangeGrid.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PopulateGridData", "ManagePropertyNetworkRange", ex.Message);

            }
        }

        private void BindSideList()
        {
            try
            {
                string filter = string.Empty;
                if (string.IsNullOrEmpty(filter))
                    filter = txtFilter.Text.Trim();

                DataSet ds = _objPropertyNetworkRangeManager.GetAllProperty(filter, Convert.ToString(Session["AssignedProperties"]));
                if (ds != null && ds.Tables[0] != null)
                {
                    DataTable table = ds.Tables[0];
                    lstPropertylst.DataSource = table;
                    lstPropertylst.DataTextField = "PropertyName";
                    lstPropertylst.DataValueField = "PropertyId";
                    lstPropertylst.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindSideList", "ManagePropertyNetworkRange", ex.Message);
            }
        }


        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ResetControl();
                EnableDisableControl(false);
                BindSideList();
                lstPropertylst.SelectedIndex = 0;
                hdnPropertyId.Value = lstPropertylst.SelectedValue;
                PopulateGridData(Convert.ToInt64(lstPropertylst.SelectedValue), _objGroupPermission.DELETENETWORKSUBNETCONFIG);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "ManagePropertyNetworkRange", ex.Message);
            }
        }

        protected void lstPropertylst_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ResetControl();
                EnableDisableControl(false);
                hdnPropertyId.Value = lstPropertylst.SelectedValue.ToString();
                PopulateGridData(Convert.ToInt64(lstPropertylst.SelectedValue), _objGroupPermission.DELETENETWORKSUBNETCONFIG);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstPropertylst_SelectedIndexChanged", "ManagePropertyNetworkRange", ex.Message);
            }
        }

        protected void imgbtnDelete_Command(object sender, CommandEventArgs e)
        {
            try
            {
                ResetControl();
                EnableDisableControl(false);
                if (_objPropertyNetworkRangeManager.UpdateNetworkRange(Convert.ToInt64(e.CommandArgument), _objSessionInfo.LoginName) > 0)
                {
                    SetErrorMessage(true, RECORD_DELETED);                   
                }
                else
                {
                    SetErrorMessage(false, SOMETHING_WENT_WRONG);                   
                }
                long PropertyID = Convert.ToInt64(hdnPropertyId.Value);
                PopulateGridData(PropertyID, _objGroupPermission.DELETENETWORKSUBNETCONFIG);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imgbtnDelete_Command", "ManagePropertyNetworkRange", ex.Message);
            }
        }

        private uint IPAddressToLongBackwards(string IPAddr)
        {
            System.Net.IPAddress oIP = System.Net.IPAddress.Parse(IPAddr);
            byte[] byteIP = oIP.GetAddressBytes();


            uint ip = (uint)byteIP[0] << 24;
            ip += (uint)byteIP[1] << 16;
            ip += (uint)byteIP[2] << 8;
            ip += (uint)byteIP[3];

            return ip;
        }

        public bool ValidateRange()
        {
            try
            {
                string newFromIPAddress = txtfromOctet1.Text + "." + txtfromOctet2.Text + "." + txtfromOctet3.Text + "." + "0";
                string newToIPAddress = txtToOctet1.Text + "." + txtToOctet2.Text + "." + txtToOctet3.Text + "." + "255";

                if (!CheckIPValid(newFromIPAddress))
                {
                    SetErrorMessage(false, INVALID_FROM_NETWORK);                    
                    return false;
                }

                if (!CheckIPValid(newToIPAddress))
                {
                    SetErrorMessage(false, INVALID_TO_NETWORK);                   
                    return false;
                }
                uint newFromIP = IPAddressToLongBackwards(newFromIPAddress);
                uint newToIP = IPAddressToLongBackwards(newToIPAddress);

                if (newFromIP > newToIP)
                {
                    SetErrorMessage(false, FROM_IP_IS_GREATER);                    
                    return false;
                }

                foreach (PropertyNetworkSubnetConfig objIPRange in lstAllIPRanges)
                {
                    uint exstFromIP = IPAddressToLongBackwards(objIPRange.FromNetworkAddress.Replace("XXX", "0"));
                    uint exstToIP = IPAddressToLongBackwards(objIPRange.ToNetworkAddress.Replace("XXX", "255"));


                    if ((exstFromIP >= newFromIP && exstFromIP <= newToIP)
                        || (exstToIP >= newFromIP && exstToIP <= newToIP)
                        || (newFromIP >= exstFromIP && newFromIP <= exstToIP)
                        || (newToIP >= exstFromIP && newToIP <= exstToIP))
                    {
                        SetErrorMessage(false, OVERLOAPPING_IP_ADDRESS);                        
                        return false;
                    }
                    
                }
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validate", "ManagePropertyNetworkRange", ex.Message);
                SetErrorMessage(false, SOMETHING_WENT_WRONG);                
                return false;
            }
        }

        /// <summary>
        /// Check IP Address, will accept 0.0.0.0 as a valid IP
        /// </summary>
        /// <param name="strIP"></param>
        /// <returns></returns>
        public bool CheckIPValid(string strIP)
        {
            try
            {
                IPAddress ip;
                return IPAddress.TryParse(strIP, out ip);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckIPValid", "ManagePropertyNetworkRange", ex.Message);
                return false;
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                lblErrorMsg.Text = string.Empty;
                long PropertyID = Convert.ToInt64(hdnPropertyId.Value);
                if (ValidateRange())
                {
                    string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                    string fromOctet1 = EncryptionUtil.Encrypt(txtfromOctet1.Text, encryptionKey);
                    string fromOctet2 = EncryptionUtil.Encrypt(txtfromOctet2.Text, encryptionKey);
                    string fromOctet3 = EncryptionUtil.Encrypt(txtfromOctet3.Text, encryptionKey);

                    string toOctet1 = EncryptionUtil.Encrypt(txtToOctet1.Text, encryptionKey);
                    string toOctet2 = EncryptionUtil.Encrypt(txtToOctet2.Text, encryptionKey);
                    string toOctet3 = EncryptionUtil.Encrypt(txtToOctet3.Text, encryptionKey);

                    long retVal = _objPropertyNetworkRangeManager.InsertReturnPrize(PropertyID, fromOctet1, fromOctet2, fromOctet3, toOctet1, toOctet2, toOctet3, _objSessionInfo.LoginName);
                    if (retVal == 0)
                    {
                        SetErrorMessage(false, "Duplicate Range cannot be inserted");                        
                    }
                    else if (retVal < 0)
                    {
                        SetErrorMessage(false, SOMETHING_WENT_WRONG);                        
                    }
                    else
                    {
                        ResetControl();
                        SetErrorMessage(true, RECORD_INSERTED);                        
                        EnableDisableControl(false);
                    }
                }
                PopulateGridData(PropertyID, _objGroupPermission.DELETENETWORKSUBNETCONFIG);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManagePropertyNetworkRange", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            EnableDisableControl(false);
        }

        protected void btnAddRange_Click(object sender, EventArgs e)
        {
            ResetControl();
            EnableDisableControl(true);
        }
        private void SetErrorMessage(bool isSuccess, string msg)
		{
            lblErrorMsg.Text = msg;
            lblErrorMsg.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }
    }
    #endregion
}