using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.DAL;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using System.Text.RegularExpressions;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class AddOperator : BasePage
    {
        #region Variable Declaration
        private OperatorsDal _operatorDal = null;
        private Operator _operator = null;
        long operatorId = -1;

        SessionInfo objSessionInfo;
        GroupPermissionInfo groupPermission = null;
        #endregion

        #region Private Constant
        private const string TYPE_NAME = "Name";
        private const string TYPE_ID = "ID";
        #endregion

        #region Protected Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            string selectedOperatorId = Session["OperatorId_View"].ToString();
            long.TryParse(selectedOperatorId, out operatorId);
            _operatorDal = new OperatorsDal();

            if (this.ValidatePageOnInitialization("TM_MANAGEOPERATOR", "MANAGE OPERATOR", ref objSessionInfo, ref groupPermission, CommonPopup))



            {
                if (!IsPostBack)
                {
                    ClearFields();
                    PopulateProperty();
                    PopulateType();
                    PopulateCountry();
                    LoadOperatorDetails();

                    EnableDisableState();

                }
            }

        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                PopulateOperatorObject();
                if (operatorId == -1)
                {
                    //insert case
                    _operatorDal.InsertOperatorDetails(_operator);
                }
                else
                {
                    //update case
                    _operator.ID = operatorId;
                    _operatorDal.UpdateOperatorDetails(_operator);
                }
                //Update the Grid.
                RefreshGridView();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Cancel", "Cancel();", true);
            }
        }

        protected void ddlMainCountry_SelectionChanged(object sender, EventArgs e)
        {
            EnableDisableState();
        }

        protected void ddlInvoiceCountry_SelectionChanged(object sender, EventArgs e)
        {
            EnableDisableState();
        }

        protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
        {
            ValidatePhoneNumber(args);
        }
        protected void CustomValidator2_ServerValidate(object source, ServerValidateEventArgs args)
        {
            ValidatePhoneNumber(args);
        }
        protected void CustomValidator3_ServerValidate(object source, ServerValidateEventArgs args)
        {
            ValidatePhoneNumber(args);
        }
        protected void CustomValidator4_ServerValidate(object source, ServerValidateEventArgs args)
        {
            ValidatePhoneNumber(args);
        }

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
        #endregion

        #region Private Method Declaration

        /// <summary>
        /// Populates the country.
        /// </summary>
        private void PopulateCountry()
        {
            GetCountryCode(Convert.ToInt64(Session["DefaultProp"]), null);

        }
        private void BindDropDown(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
        {
            try
            {
                drpObject.DataSource = dataBinder;
                drpObject.DataTextField = text;
                drpObject.DataValueField = value;
                drpObject.DataBind();
                var li = new ListItem { Text = customSelectText, Value = "0" };
                drpObject.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDropDown", "Add Operator Page", ex.Message);
            }
        }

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
                ErrorLoggerDAL.ErrorLog("GetCountryCode", "Add Operator Page", ex.Message);
            }
        }

        private string UnmaskedPhoneString(string phoneNumber)
        {
            return phoneNumber.Replace("(", string.Empty).Replace("-", string.Empty).Replace(")", string.Empty).Replace(" ", string.Empty);
        }


        /// <summary>
        /// Loads the operator details.
        /// </summary>
        private void LoadOperatorDetails()
        {
            if (operatorId == -1)
            {
                _operator = new Operator();
                chkActive.Checked = true;
            }
            else
            {
                _operator = _operatorDal.GetOperatorDetails(operatorId);
                PopulateOperatorControls(_operator);
            }
        }

        /// <summary>
        /// Populates the operator controls.
        /// </summary>
        /// <param name="_operator">The _operator.</param>
        private void PopulateOperatorControls(Operator _operator)
        {
            txtInvoiceAddressID.Text = _operator.InvoiceAddressID.ToString();
            txtMainAddressID.Text = _operator.MainAddressID.ToString();
            txtOperatorName.Text = _operator.Name;
            chkActive.Checked = _operator.Active;
            txtVendor.Text = _operator.VendorNumber;
            ddlType.SelectedValue = _operator.OperatorTypeID.ToString();
            List<string> propertyIDs = _operator.PropertyID.Split(',').ToList();
            foreach (var item in wddProperty.Items)
            {
                if (propertyIDs.Any(x => x == ((Infragistics.Web.UI.ListControls.DropDownItem)item).Value))
                    ((Infragistics.Web.UI.ListControls.DropDownItem)item).Selected = true;
            }
            txtMainAddress1.Text = _operator.MainAddress1;
            txtMainAddress2.Text = _operator.MainAddress2;
            txtMainCity.Text = _operator.MainCity;
            txtMainState.Text = _operator.MainState;
            txtMainZip.Text = _operator.MainZip;
            ddlMainCountry.SelectedValue = _operator.MainCountryID.ToString();
            ddlInvoiceCountry.SelectedValue = _operator.InvoiceCountryID.ToString();
            txtInvoiceAddress.Text = _operator.InvoiceAddress1;
            txtInvoiceAddress2.Text = _operator.InvoiceAddress2;
            txtInvoiceCity.Text = _operator.InvoiceCity;
            txtInvoiceState.Text = _operator.InvoiceState;
            txtInvoiceZip.Text = _operator.InvoiceZip;
            chkAddress.Checked = _operator.InvoiceAddressSameAsMain;
            txtContact1.Text = _operator.ContactName1;
            txtContact2.Text = _operator.ContactName2;
            txtInvoiceTo.Text = _operator.InvoiceTo;
            txtEmail.Text = _operator.EmailAddress;
            if (!string.IsNullOrWhiteSpace(_operator.PrimaryPhone))
            {
                _operator.PrimaryPhone = Regex.Replace(_operator.PrimaryPhone, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
            }
            if (!string.IsNullOrWhiteSpace(_operator.AltPhone))
            {
                _operator.AltPhone = Regex.Replace(_operator.AltPhone, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
            }
            if (!string.IsNullOrWhiteSpace(_operator.EmergencyPhone))
            {
                _operator.EmergencyPhone = Regex.Replace(_operator.EmergencyPhone, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
            }
            if (!string.IsNullOrWhiteSpace(_operator.Fax))
            {
                _operator.Fax = Regex.Replace(_operator.Fax, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
            }
            txtPrimaryPhone.Text = _operator.PrimaryPhone;
            txtAlternatePhone.Text = _operator.AltPhone;
            txtEmergencyPhone.Text = _operator.EmergencyPhone;
            txtFax.Text = _operator.Fax;
            txtComments.InnerText = _operator.Comments;
            txtTax.Text = string.Format("{0:0.00}", _operator.Tax);

        }

        /// <summary>
        /// Populates the type.
        /// </summary>
        private void PopulateType()
        {
            List<OperatorType> operatorType = _operatorDal.GetAllOperatorTypes();
            if (operatorType != null)
            {
                operatorType = operatorType.FindAll(x => x.Active == true);
            }
            ddlType.DataSource = operatorType;
            ddlType.DataTextField = TYPE_NAME;
            ddlType.DataValueField = TYPE_ID;
            ddlType.DataBind();
            ddlType.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select One", "-1"));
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
        /// Populates the operator object.
        /// </summary>
        private void PopulateOperatorObject()
        {
            _operator = new Operator();
            List<string> selectedProperties = new List<string>();
            if (!String.IsNullOrWhiteSpace(txtMainAddressID.Text))
            {
                _operator.MainAddressID = Convert.ToInt64(txtMainAddressID.Text);
            }
            if (!String.IsNullOrWhiteSpace(txtInvoiceAddressID.Text))
            {
                _operator.InvoiceAddressID = Convert.ToInt64(txtInvoiceAddressID.Text);
            }
            _operator.Name = txtOperatorName.Text;
            _operator.Active = chkActive.Checked;
            _operator.VendorNumber = txtVendor.Text;
            if (ddlType.SelectedValue != "-1" && !String.IsNullOrWhiteSpace(ddlType.SelectedValue))
            {
                _operator.OperatorTypeID = Convert.ToInt64(ddlType.SelectedValue);
            }

            if (wddProperty.Items.Cast<Infragistics.Web.UI.ListControls.DropDownItem>().Where(li => li.Selected).Count() > 0)
            {
                foreach (var item in wddProperty.Items.Cast<Infragistics.Web.UI.ListControls.DropDownItem>().Where(li => li.Selected))
                {
                    selectedProperties.Add(item.Value);
                }
            }
            _operator.PropertyID = selectedProperties.Count == 0 ? string.Empty : string.Join(",", selectedProperties);
            _operator.MainAddress1 = txtMainAddress1.Text;
            _operator.MainAddress2 = txtMainAddress2.Text;
            _operator.MainCity = txtMainCity.Text;
            _operator.MainState = txtMainState.Text;
            if (ddlMainCountry.SelectedValue != "0" && !String.IsNullOrWhiteSpace(ddlMainCountry.SelectedValue))
            {
                _operator.MainCountryID = Convert.ToInt64(ddlMainCountry.SelectedValue);
            }
            _operator.MainZip = txtMainZip.Text;
            if (ddlInvoiceCountry.SelectedValue != "0" && !String.IsNullOrWhiteSpace(ddlInvoiceCountry.SelectedValue))
            {
                _operator.InvoiceCountryID = Convert.ToInt64(ddlInvoiceCountry.SelectedValue);
            }
            _operator.InvoiceAddress1 = txtInvoiceAddress.Text;
            _operator.InvoiceAddress2 = txtInvoiceAddress2.Text;
            _operator.InvoiceCity = txtInvoiceCity.Text;
            _operator.InvoiceState = txtInvoiceState.Text;
            _operator.InvoiceZip = txtInvoiceZip.Text;
            _operator.InvoiceAddressSameAsMain = chkAddress.Checked;
            _operator.ContactName1 = txtContact1.Text;
            _operator.ContactName2 = txtContact2.Text;
            _operator.InvoiceTo = txtInvoiceTo.Text;
            _operator.EmailAddress = txtEmail.Text;
            _operator.PrimaryPhone = UnmaskedPhoneString(txtPrimaryPhone.Text);
            _operator.AltPhone = UnmaskedPhoneString(txtAlternatePhone.Text);
            _operator.EmergencyPhone = UnmaskedPhoneString(txtEmergencyPhone.Text);
            _operator.Fax = UnmaskedPhoneString(txtFax.Text);
            _operator.Comments = txtComments.InnerText;
            decimal tax = 0;
            _operator.Tax = decimal.TryParse(txtTax.Text, out tax) ? tax : 0;
            if (chkAddress.Checked)
            {
                _operator.InvoiceAddressID = _operator.MainAddressID;
            }
            else
            {
                _operator.InvoiceAddressID = _operator.InvoiceAddressID == _operator.MainAddressID || _operator.InvoiceAddressID == 0 ? -1 : _operator.InvoiceAddressID;
            }

        }

        /// <summary>
        /// Clears the fields.
        /// </summary>
        private void ClearFields()
        {
            txtInvoiceAddressID.Text = "";
            txtMainAddressID.Text = "";
            txtOperatorName.Text = "";
            chkActive.Checked = false;
            txtVendor.Text = "";
            txtMainAddress1.Text = "";
            txtMainAddress2.Text = "";
            txtMainCity.Text = "";
            txtMainState.Text = "";
            //txtMainZip.Text = _operator.Mainz
            txtInvoiceAddress.Text = "";
            txtInvoiceAddress2.Text = "";
            txtInvoiceCity.Text = "";
            txtInvoiceState.Text = "";
            //txtInvoiceZip.Text = _operator.Mainz
            chkAddress.Checked = false;
            txtContact1.Text = "";
            txtContact2.Text = "";
            txtInvoiceTo.Text = "";
            txtEmail.Text = "";
            txtPrimaryPhone.Text = "";
            txtAlternatePhone.Text = "";
            txtEmergencyPhone.Text = "";
            txtFax.Text = "";
            txtComments.InnerText = "";
            txtTax.Text = string.Empty;
        }

        private void RefreshGridView()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "RefreshGrid", "RefreshGrid();", true);
        }
        #endregion

        public void EnableDisableState()
        {
            if (ddlMainCountry.SelectedItem.Text.Equals("United States") == true)
            {
                RequiredFieldValidator3.Enabled = true;
            }
            else
            {
                RequiredFieldValidator3.Enabled = false;
            }

            if (ddlInvoiceCountry.SelectedItem.Text.Equals("United States") == true)
            {
                RequiredFieldValidator6.Enabled = true;
            }
            else
            {
                RequiredFieldValidator6.Enabled = false;
            }
        }
    }
}