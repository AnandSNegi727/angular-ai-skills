using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using System.Data.SqlTypes;
using System.Drawing;
using Infragistics.UltraChart.Design;
using System.Text.RegularExpressions;
using Infragistics.Web.UI.ListControls;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class AddCarrier : BasePage
    {

        #region Private constants
        /// <summary>
        /// The expired
        /// </summary>
        private const string EXPIRED = "Expired";
        /// <summary>
        /// The asterisk
        /// </summary>
        private const string ASTERISK = "*";
        /// <summary>
        /// The cancel
        /// </summary>
        private const string CANCEL = "Cancel";
        #endregion

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo _objSessionInfo;
        /// <summary>
        /// The group permission information
        /// </summary>
        private GroupPermissionInfo _groupPermissionInfo;
        /// <summary>
        /// The carrier dal
        /// </summary>
        private CarrierDal _carrierDal = null;
        /// <summary>
        /// The carrier
        /// </summary>
        private Carrier _carrier = null;
        /// <summary>
        /// The carrier identifier
        /// </summary>
        long carrierId = -1;

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            string viewCarrierId = Session["CarrierId_View"].ToString();
            long.TryParse(viewCarrierId, out carrierId);

          
            if (this.ValidatePageOnInitialization("TM_MANAGECARRIER", "MANAGE CARRIER", ref _objSessionInfo, ref _groupPermissionInfo, CommonPopup))
            {
                if (chkAddress.Checked)
                {
                    txtInvoiceAddress.Text = txtMainAddress1.Text;
                    txtInvoiceAddress2.Text = txtMainAddress2.Text;
                    txtInvoiceCity.Text = txtMainCity.Text;
                    txtInvoiceState.Text = txtMainState.Text;
                    txtInvoiceZip.Text = txtMainZip.Text;
                    ddlInvoiceCountry.SelectedValue = ddlMainCountry.SelectedValue;
                }

                txtInvoiceAddress.Enabled = !chkAddress.Checked;
                txtInvoiceAddress2.Enabled = !chkAddress.Checked;
                txtInvoiceCity.Enabled = !chkAddress.Checked;
                txtInvoiceState.Enabled = !chkAddress.Checked;
                txtInvoiceZip.Enabled = !chkAddress.Checked;
                ddlInvoiceCountry.Enabled = !chkAddress.Checked;
                _carrierDal = new CarrierDal();
                if (!lblError.Text.Equals("Expired", StringComparison.InvariantCultureIgnoreCase))
                {
                    lblError.Text = string.Empty;
                }
                if (!IsPostBack)
                {
                    PopulateProperty();
                    PopulateCountry();
                    LoadCarrierDetails();
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }


        /// <summary>
        /// Loads the carrier details.
        /// </summary>
        private void LoadCarrierDetails()
        {

            if (carrierId == -1)
            {
                _carrier = new Carrier();
                chkActive.Checked = true;
            }
            else
            {
                _carrier = _carrierDal.GetCarrierDetails(carrierId);
                PopulateCarrierControls(_carrier);
            }
        }


        /// <summary>
        /// Handles the ServerValidate event of the CustomValidator1 control.
        /// </summary>
        /// <param name="source">The source of the event.</param>
        /// <param name="args">The <see cref="ServerValidateEventArgs"/> instance containing the event data.</param>
        protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
        {
            ValidatePhoneNumber(args);
        }
        /// <summary>
        /// Handles the ServerValidate event of the CustomValidator2 control.
        /// </summary>
        /// <param name="source">The source of the event.</param>
        /// <param name="args">The <see cref="ServerValidateEventArgs"/> instance containing the event data.</param>
        protected void CustomValidator2_ServerValidate(object source, ServerValidateEventArgs args)
        {
            ValidatePhoneNumber(args);
        }
        /// <summary>
        /// Handles the ServerValidate event of the CustomValidator3 control.
        /// </summary>
        /// <param name="source">The source of the event.</param>
        /// <param name="args">The <see cref="ServerValidateEventArgs"/> instance containing the event data.</param>
        protected void CustomValidator3_ServerValidate(object source, ServerValidateEventArgs args)
        {
            ValidatePhoneNumber(args);
        }
        /// <summary>
        /// Handles the ServerValidate event of the CustomValidator4 control.
        /// </summary>
        /// <param name="source">The source of the event.</param>
        /// <param name="args">The <see cref="ServerValidateEventArgs"/> instance containing the event data.</param>
        protected void CustomValidator4_ServerValidate(object source, ServerValidateEventArgs args)
        {
            ValidatePhoneNumber(args);
        }

        /// <summary>
        /// Validates the phone number.
        /// </summary>
        /// <param name="args">The <see cref="ServerValidateEventArgs"/> instance containing the event data.</param>
        private void ValidatePhoneNumber(ServerValidateEventArgs args)
        {
            string unmaskedPhone = UnmaskedPhoneString(args.Value);
            if (!string.IsNullOrWhiteSpace(unmaskedPhone))
            {
                //Test whether the length of the value is not of 10 chars
                if (unmaskedPhone.Length != 10)
                {
                    args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
        }

        /// <summary>
        /// Unmaskeds the phone string.
        /// </summary>
        /// <param name="phoneNumber">The phone number.</param>
        /// <returns></returns>
        private string UnmaskedPhoneString(string phoneNumber)
        {
            return phoneNumber.Replace("(", string.Empty).Replace("-", string.Empty).Replace(")", string.Empty).Replace(" ", string.Empty);
        }

        /// <summary>
        /// Populates the carrier controls.
        /// </summary>
        /// <param name="_carrier">The carrier.</param>
        private void PopulateCarrierControls(Carrier _carrier)
        {
            txtCarrierName.Text = _carrier.Name;
            chkActive.Checked = _carrier.Active;
            List<string> propertyIDs = _carrier.PropertyID.Split(',').ToList();
            foreach (var item in wddProperty.Items)
            {
                if (propertyIDs.Any(x => x == ((DropDownItem)item).Value))
                    ((DropDownItem)item).Selected = true;
            }
            txtMainAddress1.Text = _carrier.MainAddress1;
            txtMainAddress2.Text = _carrier.MainAddress2;
            txtMainCity.Text = _carrier.MainCity;
            txtMainState.Text = _carrier.MainState;
            ddlMainCountry.SelectedValue = _carrier.MainCountryID.ToString();
            txtMainZip.Text = _carrier.ZipCode;

            txtInvoiceAddress.Text = _carrier.InvoiceAddress1;
            txtInvoiceAddress2.Text = _carrier.InvoiceAddress2;
            txtInvoiceCity.Text = _carrier.InvoiceCity;
            txtInvoiceState.Text = _carrier.InvoiceState;
            ddlInvoiceCountry.SelectedValue = _carrier.InvoiceCountryID.ToString();
            txtMainAddressID.Text = _carrier.MainAddressID.ToString();
            txtInvoiceAddressID.Text = _carrier.InvoiceAddressID.ToString();
            txtInvoiceZip.Text = _carrier.InvoiceZip;
            chkAddress.Checked = _carrier.InvoiceAddressSameAsMain;

            if (chkAddress.Checked)
            {
                txtInvoiceAddress.Enabled = false;
                txtInvoiceAddress2.Enabled = false;
                txtInvoiceCity.Enabled = false;
                txtInvoiceState.Enabled = false;
                txtInvoiceZip.Enabled = false;
                ddlInvoiceCountry.Enabled = false;
            }

            txtContact1.Text = _carrier.ContactName1;
            txtContact2.Text = _carrier.ContactName2;
            txtInvoiceTo.Text = _carrier.InvoiceTo;
            txtEmail.Text = _carrier.EmailAddress;
            if (!string.IsNullOrWhiteSpace(_carrier.PrimaryPhone))
            {
                _carrier.PrimaryPhone = Regex.Replace(_carrier.PrimaryPhone, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
            }
            if (!string.IsNullOrWhiteSpace(_carrier.AltPhone))
            {
                _carrier.AltPhone = Regex.Replace(_carrier.AltPhone, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
            }
            if (!string.IsNullOrWhiteSpace(_carrier.EmergencyPhone))
            {
                _carrier.EmergencyPhone = Regex.Replace(_carrier.EmergencyPhone, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
            }
            if (!string.IsNullOrWhiteSpace(_carrier.Fax))
            {
                _carrier.Fax = Regex.Replace(_carrier.Fax, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
            }
            txtPrimaryPhone.Text = _carrier.PrimaryPhone;
            txtAlternatePhones.Text = _carrier.AltPhone;
            txtEmergencyPhone.Text = _carrier.EmergencyPhone;
            txtFax.Text = _carrier.Fax;
            txtLicense.Text = _carrier.LicenseNumber;
            txtInsurance.Text = _carrier.InsuranceNumber;
            if (_carrier.InsuranceExpiration != null)
            {
                txtExpiration.Text = _carrier.InsuranceExpiration.Value.ToShortDateString();
                if (_carrier.InsuranceExpiration.Value <= DateTime.Now.AddDays(-1).Date && !_carrier.InsuranceExpiration.Value.Equals(DateTime.MinValue))
                {
                    lblError.Text = "Expired";
                }
            }

            txtComments.InnerText = _carrier.Comments;
        }

        /// <summary>
        /// Populates the country.
        /// </summary>
        private void PopulateCountry()
        {
            GetCountryCode(Convert.ToInt64(Session["DefaultProp"]), null);
        }

        /// <summary>
        /// Binds the drop down.
        /// </summary>
        /// <param name="drpObject">The DRP object.</param>
        /// <param name="dataBinder">The data binder.</param>
        /// <param name="value">The value.</param>
        /// <param name="text">The text.</param>
        /// <param name="customSelectText">The custom select text.</param>
        private void BindDropDown(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
        {
            try
            {
                drpObject.DataSource = dataBinder;
                drpObject.DataTextField = text;
                drpObject.DataValueField = value;
                drpObject.DataBind();
                var li = new System.Web.UI.WebControls.ListItem { Text = customSelectText, Value = "0" };
                drpObject.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDropDown", "Add Carrier Page", ex.Message);
            }
        }

        /// <summary>
        /// Gets the country code.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="countryCodeId">The country code identifier.</param>
        private void GetCountryCode(long? propertyId = null, long? countryCodeId = null)
        {
            try
            {

                DataSet ds = UpdateContactInformationDAL.GetCountryCodeList(propertyId, countryCodeId);
                if (ds != null && ds.Tables[0] != null)
                {
                    BindDropDown(ddlMainCountry, ds.Tables[0], "CountryCodeID", "CountryName");
                    BindDropDown(ddlInvoiceCountry, ds.Tables[0], "CountryCodeID", "CountryName");

                    var results = from row in ds.Tables[0].AsEnumerable()
                                  where row.Field<int>("DefaultCountry").Equals(1)
                                  select row.Field<Int64>("CountryCodeID");
                    ddlMainCountry.SelectedValue = results.ToList()[0].ToString();
                    var results1 = from row in ds.Tables[0].AsEnumerable()
                                   where row.Field<int>("DefaultCountry").Equals(1)
                                   select row.Field<Int64>("CountryCodeID");
                    ddlInvoiceCountry.SelectedValue = results1.ToList()[0].ToString();
                    ViewState["CountryCodeID"] = results.ToList()[0].ToString();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCountryCode", "Add Carrier Page", ex.Message);
            }
        }

        /// <summary>
        /// Populates the property.
        /// </summary>
        private void PopulateProperty()
        {

            var propertyIds = Session["AssignedProperties"];
            PlayerManager objPlayerManager = new PlayerManager();
            var dsProperties = objPlayerManager.GetSyncPropertyByPropertyIdList(Convert.ToString(propertyIds));

            //DataSet dsProperties = PropertyDAL.GetAllListProperty();
            if (dsProperties != null && dsProperties.Tables != null && dsProperties.Tables.Count > 0)
            {
                DataTable table = dsProperties.Tables[0];
                DataRow defaultRow = table.NewRow();
                defaultRow["PropertyName"] = "Select One";
                defaultRow["PropertyID"] = "-1";
                table.Rows.InsertAt(defaultRow, 0);

                wddProperty.DataSource = table;
                wddProperty.TextField = "PropertyName";
                wddProperty.ValueField = "PropertyID";
                wddProperty.DataBind();
                wddProperty.Items[0].Enabled = false;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            if (!Page.IsValid)
            {
                return;
            }
            DateTime expirationDate = DateTime.Today;
            DateTime.TryParse(txtExpiration.Text, out expirationDate);
            if ((expirationDate <= DateTime.Now.AddDays(-1).Date || expirationDate.Equals(DateTime.MinValue)) && !_groupPermissionInfo.TM_OVERRIDEEXPIREDINSURANCE)
            {
                txtExpiration.BorderColor = System.Drawing.Color.Red;
                lblError.Text = EXPIRED;
                return;
            }
            PopulateCarrierObject();
            if (!String.IsNullOrWhiteSpace(txtInsurance.Text))
            {
                if (String.IsNullOrWhiteSpace(txtExpiration.Text))
                {
                    txtExpiration.BorderColor = System.Drawing.Color.Red;
                    lblError.Text = ASTERISK;
                    return;
                }                
            }

            if (carrierId == -1)
            {
                //insert case
                _carrierDal.InsertCarrierDetails(_carrier);
            }
            else
            {
                //update case
                _carrier.ID = carrierId;
                _carrierDal.UpdateCarrierDetails(_carrier);
            }
            RefreshGridView();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Cancel", "Cancel();", true);
        }

        /// <summary>
        /// Populates the carrier object.
        /// </summary>
        private void PopulateCarrierObject()
        {
            _carrier = new Carrier();
            _carrier.Name = txtCarrierName.Text;
            _carrier.Active = chkActive.Checked;
            List<string> selectedProperties = new List<string>();
            if (wddProperty.Items.Cast<DropDownItem>().Where(li => li.Selected).Count() > 0)
            {
                foreach (var item in wddProperty.Items.Cast<DropDownItem>().Where(li => li.Selected))
                {
                    selectedProperties.Add(item.Value);
                }
            }

            _carrier.PropertyID = selectedProperties.Count == 0 ? string.Empty : string.Join(",", selectedProperties);
            _carrier.MainAddress1 = txtMainAddress1.Text;
            _carrier.MainAddress2 = txtMainAddress2.Text;
            _carrier.MainCity = txtMainCity.Text;
            _carrier.MainState = txtMainState.Text;
            if (ddlMainCountry.SelectedValue != "0" && !String.IsNullOrWhiteSpace(ddlMainCountry.SelectedValue))
                _carrier.MainCountryID = Convert.ToInt64(ddlMainCountry.SelectedValue);
            _carrier.ZipCode = txtMainZip.Text;
            long temp = 0;
            _carrier.MainAddressID = long.TryParse(txtMainAddressID.Text, out temp) ? temp : 0;
            _carrier.InvoiceAddressID = long.TryParse(txtInvoiceAddressID.Text, out temp) ? temp : 0;

            _carrier.InvoiceAddress1 = txtInvoiceAddress.Text;
            _carrier.InvoiceAddress2 = txtInvoiceAddress2.Text;
            _carrier.InvoiceCity = txtInvoiceCity.Text;
            _carrier.InvoiceState = txtInvoiceState.Text;
            if (ddlInvoiceCountry.SelectedValue != "0" && !String.IsNullOrWhiteSpace(ddlInvoiceCountry.SelectedValue))
                _carrier.InvoiceCountryID = Convert.ToInt64(ddlInvoiceCountry.SelectedValue);
            _carrier.InvoiceZip = txtInvoiceZip.Text;

            _carrier.InvoiceAddressSameAsMain = chkAddress.Checked;
            if (chkAddress.Checked)
            {
                _carrier.InvoiceAddressID = _carrier.MainAddressID;
            }
            else
            {
                _carrier.InvoiceAddressID = _carrier.InvoiceAddressID == _carrier.MainAddressID || _carrier.InvoiceAddressID == 0 ? -1 : _carrier.InvoiceAddressID;
            }

            _carrier.ContactName1 = txtContact1.Text;
            _carrier.ContactName2 = txtContact2.Text;
            _carrier.InvoiceTo = txtInvoiceTo.Text;
            _carrier.EmailAddress = txtEmail.Text;
            _carrier.PrimaryPhone = UnmaskedPhoneString(txtPrimaryPhone.Text);
            _carrier.AltPhone = UnmaskedPhoneString(txtAlternatePhones.Text);
            _carrier.EmergencyPhone = UnmaskedPhoneString(txtEmergencyPhone.Text);
            _carrier.Fax = UnmaskedPhoneString(txtFax.Text);
            _carrier.LicenseNumber = txtLicense.Text;
            _carrier.InsuranceNumber = txtInsurance.Text;

            DateTime expirationDate = DateTime.Today;
            if (!String.IsNullOrWhiteSpace(txtExpiration.Text) && DateTime.TryParse(txtExpiration.Text, out expirationDate))
            {
                _carrier.InsuranceExpiration = expirationDate;
            }
            else
            {
                txtExpiration.Text = string.Empty;
            }

            _carrier.Comments = txtComments.InnerText;
            _carrier.CreatedBy = _objSessionInfo.LoginName;
            _carrier.UpdatedBy = _objSessionInfo.LoginName;
        }

        /// <summary>
        /// Refreshes the grid view.
        /// </summary>
        private void RefreshGridView()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "RefreshGrid", "RefreshGrid();", true);
        }
    }
}