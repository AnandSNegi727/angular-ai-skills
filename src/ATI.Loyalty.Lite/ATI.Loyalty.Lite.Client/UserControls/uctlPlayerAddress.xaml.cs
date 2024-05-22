using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static ATI.Loyalty.Lite.Entity.Constants;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerAddress.xaml
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class uctlPlayerAddress : UserControl
    {
        private const string TO_DATE_MSG = "To date should be greater than from date";
        private const string FROM_DATE_MSG = "Start date should not be less than the current date";
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager clientManager = new ClientManager();
        /// <summary>
        /// The HDN address primary identifier
        /// </summary>
        private long hdnAddressPrimaryID = 0;
        /// <summary>
        /// The country master list
        /// </summary>
        private Dictionary<long, long> CountryMasterList = new Dictionary<long, long>();
        /// <summary>
        /// The is credit or limited
        /// </summary>
        private bool IsCreditOrLimited = false;
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlPlayerAddress"/> class.
        /// </summary>
        /// 

        private bool IsOldTempAddress = false;
        private const string YES = "Y";

        public byte VerificationStatusId { get; set; }
        public long HdnAddressPrimaryID { get => hdnAddressPrimaryID; }

        public uctlPlayerAddress()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the OnLoaded event of the UctlPlayerAddress control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UctlPlayerAddress_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT") == null && IsCreditOrLimited)
                {
                    stkpnl.IsEnabled = false;
                    SetRequiredMessageVisibility(Visibility.Collapsed);
                }
                else
                {
                    stkpnl.IsEnabled = true;
                }

            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAddress UctlPlayerAddress_OnLoaded");
            }
        }

        private void SetRequiredMessageVisibility(Visibility visibility)
        {
            lblTypeRequired.Visibility = lblAddress1Required.Visibility = lblAddress2Required.Visibility = lblCityRequired.Visibility = lblCountryRequired.Visibility = lblStateRequired.Visibility = lblZipRequired.Visibility = labelMessage.Visibility = visibility;
        }

        /// <summary>
        /// Handles the OnUnloaded event of the UctlPlayerAddress control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UctlPlayerAddress_OnUnloaded(object sender, RoutedEventArgs e)
        {

        }

        /// <summary>
        /// Binds the type of the address.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="addressTypeId">The address type identifier.</param>
        private void BindAddressType(long? propertyId = null, long? addressTypeId = null)
        {
            try
            {
                List<ATI.Loyalty.Lite.Entity.AddressType> lst = clientManager.GetAddressTypeList(propertyId, addressTypeId);
                App.AddressType = lst;
                if (lst.Count > 0)
                {
                    lst.Insert(0, new ATI.Loyalty.Lite.Entity.AddressType { AddressTypeName = "-- Select One --" });
                    TypeComboBox.ItemsSource = lst;
                    TypeComboBox.DisplayMemberPath = "AddressTypeName";
                    TypeComboBox.SelectedValuePath = "AddressTypeID";
                    TypeComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAddress BindAddressType -->" + ex.Message);
            }
        }

        /// <summary>
        /// Binds the country.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="countryCodeId">The country code identifier.</param>
        private void BindCountry(long? propertyId = null, long? countryCodeId = null)
        {
            try
            {
                List<CountryCode> lst = clientManager.GetCountryCodeList(propertyId, countryCodeId);
                if (lst.Count > 0)
                {
                    lst.Insert(0, new CountryCode { CountryName = "-- Select One --" });
                    CountryComboBox.ItemsSource = lst;
                    CountryComboBox.DisplayMemberPath = "CountryName";
                    CountryComboBox.SelectedValuePath = "CountryCodeID";

                    List<StateCodeList> lststate = new List<StateCodeList>();
                    lststate = clientManager.GetStateCodeList(Convert.ToInt64(CountryComboBox.SelectedValue));
                    if (lststate.Count > 0)
                    {
                        ComboState.ItemsSource = null;
                        lststate.Insert(0, new StateCodeList { StateCodeDesc = "-- Select One --" });
                        ComboState.ItemsSource = lststate;
                        ComboState.DisplayMemberPath = "StateCodeDesc";
                        ComboState.SelectedValuePath = "StateCodeId";
                        ComboState.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        /// <summary>
        /// Bind/Set Default Address Type.
        /// </summary>
        public void BindDefaultAddressType()
        {
            try
            {
                foreach (var enrollmentDefault in App.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.AddressType:
                            if (enrollmentDefault.Active)
                            {
                                var SelectedItem = App.AddressType.Where(x => x.AddressTypeMasterID == enrollmentDefault.EnrollmentDefaultValue).FirstOrDefault();
                                if (SelectedItem != null)
                                {
                                    TypeComboBox.SelectedValue = SelectedItem.AddressTypeID;
                                    TypeComboBox_OnSelectionChanged(null, null);
                                }
                            }
                            break;

                        case EnrollmentDefaultEnums.CountryType:
                            if (enrollmentDefault.Active && CountryComboBox.ItemsSource != null)
                            {
                                List<CountryCode> countryCodesList = (List<CountryCode>)CountryComboBox.ItemsSource;
                                if (!countryCodesList.IsNullOrEmpty())
                                {
                                    var SelectedItem = countryCodesList.Where(x => x.CountryCodeMasterID == enrollmentDefault.EnrollmentDefaultValue).FirstOrDefault();
                                    if (SelectedItem != null)
                                    {
                                        CountryComboBox.SelectedValue = SelectedItem.CountryCodeID;
                                        CountryComboBox_SelectionChanged(null, null);
                                    }
                                }
                            }
                            break;

                        default: break;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }


        /// <summary>
        /// Requireds the label and is opt in perferred visiblity.
        /// </summary>
        public void RequiredLabelAndIsOptInPerferredVisiblity()
        {
            try
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                bool isRequired = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Address").IsRequired;
                bool IsOptInPerferredVisible = App.OtherCriteria.EnableContactPreference;
                bool IsEnableTempAdd = App.OtherCriteria.EnableTempAddress;
                if (!isRequired)
                {
                    lblTypeRequired.Visibility = Visibility.Collapsed;
                    lblAddress1Required.Visibility = Visibility.Collapsed;
                    lblAddress2Required.Visibility = Visibility.Collapsed;
                    lblCityRequired.Visibility = Visibility.Collapsed;
                    lblStateRequired.Visibility = Visibility.Collapsed;
                    lblZipRequired.Visibility = Visibility.Collapsed;
                    lblCountryRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    lblTypeRequired.Visibility = Visibility.Visible;
                    lblAddress1Required.Visibility = Visibility.Visible;
                    lblAddress2Required.Visibility = Visibility.Collapsed;
                    lblCityRequired.Visibility = Visibility.Visible;
                    lblStateRequired.Visibility = Visibility.Visible;
                    lblZipRequired.Visibility = Visibility.Visible;
                    lblCountryRequired.Visibility = Visibility.Visible;
                }

                if (!IsOptInPerferredVisible)
                    stkOptPreferred.Visibility = Visibility.Collapsed;
                else
                    stkOptPreferred.Visibility = Visibility.Visible;
                if (!IsEnableTempAdd)
                {
                    chkTempAddress.Visibility = Visibility.Collapsed;
                    stkTempAdd.Visibility = Visibility.Collapsed;
                }
                else
                {
                    chkTempAddress.Visibility = Visibility.Visible;
                    stkTempAdd.Visibility = Visibility.Visible;
                }

                chkOptin.IsChecked = App.OtherCriteria.DefaultOptIn;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  RequiredLabelAndIsOptInPerferredVisiblity -->" + ex.Message);
            }
        }

        /// <summary>
        /// Validates this instance.
        /// </summary>
        /// <returns></returns>
        public string Validate()
        {
            var sb = new StringBuilder();
            var lbl = new Label();
            string poBox = string.Empty;
            if (Convert.ToString(lblhidnvalue.Content) != "delete")
            {
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                var enrollmentTypeField = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Address");
                bool isRequiredCheck = enrollmentTypeField != null && enrollmentTypeField.IsRequired;
                List<ATI.Loyalty.Lite.Entity.AddressType> address = App.AddressType;
                var addressMasterTypeId = address.FirstOrDefault(item => item.AddressTypeID == Convert.ToInt64(TypeComboBox.SelectedValue));
                string[] poBoxMasterId = App.OtherCriteria.POBox?.Split(',');
                if (addressMasterTypeId != null && poBoxMasterId != null)
                {
                    poBox = Array.Find(poBoxMasterId, x => x == Convert.ToString(addressMasterTypeId.AddressTypeMasterID));
                }

                if (isRequiredCheck)
                {
                    sb.Append(string.Format("{0}", FormValidator.IsDropdownSelected(TypeComboBox, lbl, "Address Type") ? ",Address Type" : string.Empty));
                    sb.Append(string.Format("{0}", FormValidator.IsRequired(txtAddressLine1, lbl, "Address Line1") ? ",Address Line 1" : string.Empty));
                    sb.Append(string.Format("{0}", FormValidator.IsRequired(txtCity, lbl, "City") ? ",Address City" : string.Empty));
                    if (lblStateRequired.Visibility == Visibility.Visible)
                    {
                        sb.Append(string.Format("{0}", FormValidator.IsDropdownSelected(ComboState, lbl, "State / Province") ? ",State / Province" : string.Empty));

                    }
                    sb.Append(string.Format("{0}", FormValidator.IsRequired(txtZip, lbl, "Zip / Postal Code") ? ",Zip / Postal Code" : string.Empty));
                    sb.Append(string.Format("{0}", FormValidator.IsDropdownSelected(CountryComboBox, lbl, "Country") ? ",Country" : string.Empty));
                }
                if (Convert.ToBoolean(chkTempAddress.IsChecked) && (!IsOldTempAddress))
                {
                    sb.Append(string.Format("{0}", FormValidator.IsRequiredDateTime(txtDOBDate.Text, lbl, "From Date") ? ",From Date" : (FormValidator.IsValidDateTime(txtDOBDate.Text, lbl, "From Date") ? ",From Date" : string.Empty)));
                    sb.Append(string.Format("{0}", FormValidator.IsRequiredDateTime(txtExpiryDate.Text, lbl, "To Date") ? ",To Date" : (FormValidator.IsValidDateTime(txtExpiryDate.Text, lbl, "To Date") ? ",To Date" : string.Empty)));
                    if (!FormValidator.IsValidDateTime(txtDOBDate.Text, lbl, "From Date") && !FormValidator.IsValidDateTime(txtExpiryDate.Text, lbl, "To Date"))
                    {
                        if (!FormValidator.ValidToFromDateValidate(txtExpiryDate.Text, txtDOBDate.Text, lbl, "From Date"))
                        {
                            sb.Append(string.Format(", {0}", TO_DATE_MSG));
                        }
                        if (Convert.ToDateTime(txtDOBDate.Text) < Convert.ToDateTime(DateTime.Now.ToShortDateString()))
                        {
                            sb.Append(string.Format(", {0}", FROM_DATE_MSG));
                        }
                    }

                }
                const string spattern = @"\bbox(?:\b$|([\s|\-]+)?[0-9]+)|(p[\-\.\s]*o[\-\.\s]*|(post office|post)\s)b(\.|ox|in)?\b|(^p[\.]?(o|b)[\.]?$)";

                if (!string.IsNullOrEmpty(poBox) && App.OtherCriteria.DisablePOBoxFor)
                {
                    if (!string.IsNullOrEmpty(txtAddressLine1.Text))
                    {
                        Match match = Regex.Match(txtAddressLine1.Text, spattern, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            sb.Append(",Address Line1 PO Box not allowed");
                        }
                    }
                    if (!string.IsNullOrEmpty(txtAddressLine2.Text))
                    {
                        Match match = Regex.Match(txtAddressLine2.Text, spattern, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            sb.Append(",Address Line2 PO Box not allowed");
                        }
                    }
                }
                if (chkBad.IsChecked.GetValueOrDefault(false) && (Preferred.IsChecked.GetValueOrDefault(false) || chkOptin.IsChecked.GetValueOrDefault(false)))
                {
                    sb.Append(string.Format("{0}", $",Cannot be selected as preferred/Opt-In for Bad status."));
                }
            }
            return sb.ToString();
        }

        #region Validate Address Controls Border Color
        /// <summary>
        /// Validates the controls to red.
        /// </summary>
        /// <returns></returns>
        public bool ValidateControlsToRed()
        {
            if (string.IsNullOrEmpty(txtAddressLine1.Text) && lblAddress1Required.Visibility == Visibility.Visible)
            {
                txtAddressLine1.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtAddressLine1.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (string.IsNullOrEmpty(txtCity.Text) && lblCityRequired.Visibility == Visibility.Visible)
            {
                txtCity.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtCity.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (string.IsNullOrEmpty(txtZip.Text) && lblZipRequired.Visibility == Visibility.Visible)
            {
                txtZip.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtZip.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (TypeComboBox.SelectedIndex == 0 && lblTypeRequired.Visibility == Visibility.Visible)
            {
                TypeComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                TypeComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (ComboState.SelectedIndex == 0 && lblStateRequired.Visibility == Visibility.Visible)
            {
                ComboState.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                ComboState.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (CountryComboBox.SelectedIndex == 0 && lblCountryRequired.Visibility == Visibility.Visible)
            {
                CountryComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                CountryComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (string.IsNullOrEmpty(txtDOBDate.Text) && chkTempAddress.IsChecked == true)
            {
                txtDOBDate.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtDOBDate.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (string.IsNullOrEmpty(txtExpiryDate.Text) && chkTempAddress.IsChecked == true)
            {
                txtExpiryDate.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtExpiryDate.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            return true;
        }

        #endregion

        /// <summary>
        /// Binds the data.
        /// </summary>
        public void BindData()
        {
            string exclusionPlanName;
            BindAddressType(ClientManager.PropertyID, null);
            BindCountry(ClientManager.PropertyID, null);
            if (!ClientManager.EnrollmentMode.Equals(GlobalConstants.EDIT, StringComparison.InvariantCultureIgnoreCase))
            {
                BindDefaultAddressType();
            }
            RequiredLabelAndIsOptInPerferredVisiblity();
            if (ClientManager.EnrollmentMode.Equals(GlobalConstants.EDIT, StringComparison.InvariantCultureIgnoreCase))
            {
                PlayerEnrollmentInfo objEnrollmentInfo = clientManager.GetPlayerInfo(ClientManager.AccountDetails.PlayerId);
                if ((objEnrollmentInfo.IsCredit) || (objEnrollmentInfo.IsLimited))
                {
                    IsCreditOrLimited = true;
                }

                chkTempAddress.IsEnabled = txtDOBDate.IsEnabled = txtExpiryDate.IsEnabled = !UIHelper.IsRestrictedAction(Restrictions.AddTemporaryAddress, out exclusionPlanName);
            }
        }
        /// <summary>
        /// Resets the control.
        /// </summary>
        public void ResetControl()
        {
            //chkOptin.IsChecked = false;
            Preferred.IsChecked = false;
            labelDelete.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Binds the address.
        /// </summary>
        /// <param name="objAddress">The object address.</param>
        public void BindAddress(PlayerAddress objAddress)
        {
            string exclusionPlanName;
            chkTempAddress.IsEnabled = txtDOBDate.IsEnabled = txtExpiryDate.IsEnabled = !UIHelper.IsRestrictedAction(Restrictions.AddTemporaryAddress, out exclusionPlanName);
            hdnAddressPrimaryID = objAddress.ID;
            labelDelete.Tag = objAddress.ID;
            BindAddressType(null, objAddress.AddressTypeID);
            TypeComboBox.SelectedValue = objAddress.AddressTypeID.ToString();
            txtAddressLine1.Text = objAddress.Address1;
            txtAddressLine2.Text = objAddress.Address2;
            txtCity.Text = objAddress.City;
            txtZip.Text = objAddress.ZipCode;
            txtZipPlusFour.Text = objAddress.ZipPlusFour;
            chkOptin.IsChecked = Convert.ToBoolean(objAddress.OptIn);
            Preferred.IsChecked = Convert.ToBoolean(objAddress.Preferred);
            CountryComboBox.SelectedValue = objAddress.CountryCodeID.ToString();
            BindCountry(null, objAddress.CountryCodeID);
            CountryComboBox.SelectedValue = objAddress.CountryCodeID;
            CountryComboBox_SelectionChanged(this, null);
            ComboState.SelectedValue = objAddress.StateCodeID;
            if (objAddress.TempAddressStartDateTime == System.DateTime.MinValue && objAddress.TempAddressEndDateTime == System.DateTime.MinValue)
            {
                txtDOBDate.Text = string.Empty;
                txtExpiryDate.Text = string.Empty;
                IsOldTempAddress = false;
            }
            else
            {
                txtDOBDate.Text = Convert.ToDateTime(objAddress.TempAddressStartDateTime).ToString("MM/dd/yyyy");
                txtExpiryDate.Text = Convert.ToDateTime(objAddress.TempAddressEndDateTime).ToString("MM/dd/yyyy");
                chkTempAddress.IsChecked = true;
                IsOldTempAddress = true;
                txtDOBDate.IsEnabled |= chkTempAddress.IsChecked.GetValueOrDefault();
                txtExpiryDate.IsEnabled |= chkTempAddress.IsChecked.GetValueOrDefault();
            }
            if (ClientManager.EnrollmentMode == "edit")
            {
                chkBad.Visibility = Visibility.Visible;
                chkBad.IsChecked = objAddress.BadAddress;
                var enableContactVerification = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.ToUpper().Equals(Constants.ContactVerificationConstant.ENABLECONTACTVERIFICATION));
                if (enableContactVerification != null && enableContactVerification.ConfigValue1.Equals(YES, StringComparison.InvariantCultureIgnoreCase))
                {
                    List<ContactVerificationStatus> contactVerificationStatus = clientManager.GetContactVerificationStatus();
                    var status = contactVerificationStatus.Where(x => x.ContactVerificationStatusID == objAddress.ContactVerificationStatusID)?.FirstOrDefault();

                    if (status != null)
                    {
                        if (status.ContactVerificationStatusID == (int)ContactVerificationStatusEnum.VERIFIED)
                        {
                            NotVerifiedImg.Visibility = Visibility.Hidden;
                            VerifiedImg.Visibility = Visibility.Visible;
                            VerifiedLbl.Visibility = Visibility.Visible;
                            VerifiedImg.ToolTip = VerifiedLbl.ToolTip = ContactVerificationConstant.VerifedToolTip;
                        }
                        else
                        {
                            VerifiedImg.Visibility = Visibility.Hidden;
                            NotVerifiedImg.Visibility = Visibility.Visible;
                            NotVerifiedLbl.Visibility = Visibility.Visible;
                            NotVerifiedImg.ToolTip = NotVerifiedLbl.ToolTip = ContactVerificationConstant.UnVerifiedToolTip;
                        }
                        VerificationStatusId = status.ContactVerificationStatusID;
                    }
                }
            }
        }

        public void BindVerifiedAddress(PlayerAddress objAddress)
        {
            VerificationStatusId = objAddress.ContactVerificationStatusID;
            if (VerificationStatusId == (byte)ContactVerificationStatusEnum.VERIFIED)
            {
                txtAddressLine1.Text = objAddress.Address1;
                if (!string.IsNullOrWhiteSpace(objAddress.Address2)) txtAddressLine2.Text = objAddress.Address2;
                if (!string.IsNullOrWhiteSpace(objAddress.City)) txtCity.Text = objAddress.City;
                if (objAddress.StateCodeID != 0) { ComboState.SelectedValue = objAddress.StateCodeID; }
                if (objAddress.CountryCodeID != 0) { CountryComboBox.SelectedValue = objAddress.CountryCodeID; }

                if (!string.IsNullOrWhiteSpace(objAddress.ZipCode))
                {
                    var zipcodes = objAddress.ZipCode.Split('-').ToList();
                    txtZip.Text = (zipcodes != null && zipcodes.Count > 0) ? zipcodes[0] : string.Empty;
                    txtZipPlusFour.Text = (zipcodes != null && zipcodes.Count > 1) ? zipcodes[1] : string.Empty;
                }
            }
        }


        /// <summary>
        /// Saves the specified player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public bool Save(long playerId, byte verificationStatusId = (byte)ContactVerificationStatusEnum.NOTVERIFIED)
        {
            bool result = false;
            verificationStatusId = verificationStatusId == 0 ? (byte)ContactVerificationStatusEnum.NOTVERIFIED : verificationStatusId;
            long EnrollmentaddressId = 0;
            try
            {
                if (Convert.ToString(lblhidnvalue.Content) != "delete")
                {
                    var playerAddress = new PlayerAddress
                    {
                        PlayerId = playerId,
                        AddressTypeID = Convert.ToInt32(TypeComboBox.SelectedValue),
                        Address1 = Convert.ToString(txtAddressLine1.Text),
                        Address2 = Convert.ToString(txtAddressLine2.Text),
                        City = Convert.ToString(txtCity.Text),
                        StateCodeID = Convert.ToInt64(ComboState.SelectedValue),
                        ZipCode = Convert.ToString(txtZip.Text),
                        ZipPlusFour = Convert.ToString(txtZipPlusFour.Text),
                        CountryCodeID = Convert.ToInt32(CountryComboBox.SelectedValue),
                        Active = true,
                        OptIn = Convert.ToBoolean(chkOptin.IsChecked),
                        Primary = true,
                        PropertyId = ClientManager.PropertyID,
                        Source = ClientManager.Source,
                        UserID = ClientManager.LogedInUser,
                        TransactionDate = DateTime.Now,
                        AuthorizerID = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null,
                        ContactVerificationStatusID = verificationStatusId
                    };

                    //Primary
                    //GlobalPrefrence
                    // BadAddress

                    if (stkOptPreferred.IsVisible)
                    {
                        playerAddress.Preferred = Convert.ToBoolean(Preferred.IsChecked);
                        playerAddress.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
                    }

                    if (Convert.ToBoolean(chkTempAddress.IsChecked) && !string.IsNullOrEmpty(txtDOBDate.Text) && !string.IsNullOrEmpty(txtExpiryDate.Text))
                    {
                        playerAddress.IsTempAddress = Convert.ToBoolean(chkTempAddress.IsChecked);
                        playerAddress.TempAddressStartDateTime = Convert.ToDateTime(txtDOBDate.Text);
                        playerAddress.TempAddressEndDateTime = Convert.ToDateTime(txtExpiryDate.Text);
                    }

                    if (hdnAddressPrimaryID > 0)
                    {
                        playerAddress.UpdatedBy = App.UserName;
                        playerAddress.UpdatedDate = DateTime.Now;
                        playerAddress.ID = hdnAddressPrimaryID;
                        playerAddress.BadAddress = Convert.ToBoolean(chkBad.IsChecked);
                        EnrollmentaddressId = clientManager.UpdateAddress(playerAddress);
                        if (EnrollmentaddressId > 0)
                        {
                            if (Convert.ToBoolean(Preferred.IsChecked)) { ClientManager.EnrollmentaddressId = EnrollmentaddressId; }
                            result = true;
                        }
                    }
                    else
                    {
                        if (Convert.ToInt64(TypeComboBox.SelectedIndex) > 0 && Convert.ToInt64(((ATI.Loyalty.Lite.Entity.AddressType)(TypeComboBox.Items[TypeComboBox.SelectedIndex])).AddressTypeID) > 0)
                        {
                            playerAddress.CreatedBy = App.UserName;
                            playerAddress.CreatedDate = DateTime.Now;
                            EnrollmentaddressId = clientManager.InsertAddress(playerAddress);
                            if (EnrollmentaddressId > 0)
                            {
                                if (Convert.ToBoolean(Preferred.IsChecked)) { ClientManager.EnrollmentaddressId = EnrollmentaddressId; }
                                result = true;
                            }
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in Save. -->" + ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Handles the SelectionChanged event of the CountryComboBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void CountryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            List<StateCodeList> lst = new List<StateCodeList>();
            lst = clientManager.GetStateCodeList(Convert.ToInt64(CountryComboBox.SelectedValue));
            if (lst.Count > 0)
            {
                lst.Insert(0, new StateCodeList { StateCodeDesc = "-- Select One --" });
                ComboState.ItemsSource = lst;
                ComboState.DisplayMemberPath = "StateCodeDesc";
                ComboState.SelectedValuePath = "StateCodeId";
                ComboState.SelectedIndex = 0;
                EnrollmentTypeCriteria enrollmentTypeCriteria = App.EnrollmentTypeCriteriaList;
                EnrollmentTypeField EnrollType = enrollmentTypeCriteria.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Address");
                bool isRequired = false;
                if (EnrollType != null)
                {
                    isRequired = EnrollType.IsRequired;
                }
                if (isRequired)
                {
                    lblStateRequired.Visibility = Visibility.Visible;
                }
            }
            else
            {
                ComboState.ItemsSource = null;
                lblStateRequired.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Alphas the numeric only.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Windows.Input.TextCompositionEventArgs"/> instance containing the event data.</param>
        private void AlphaNumericOnly(System.Object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = IsTextAlphaNumeric(e.Text);
        }

        /// <summary>
        /// Determines whether [is text alpha numeric] [the specified string].
        /// </summary>
        /// <param name="str">The string.</param>
        /// <returns>
        ///   <c>true</c> if [is text alpha numeric] [the specified string]; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsTextAlphaNumeric(string str)
        {
            System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("[^a-zA-Z0-9]");
            return reg.IsMatch(str);
        }


        /// <summary>
        /// Gets the address.
        /// </summary>
        /// <returns></returns>
        public PlayerAddress GetAddress(string contorlName = "")
        {
            PlayerAddress objPlayerAddress = new PlayerAddress();
            if (!string.IsNullOrEmpty(contorlName)) { objPlayerAddress.ControlName = contorlName; }

            objPlayerAddress.AddressTypeID = Convert.ToInt64(TypeComboBox.SelectedValue);
            objPlayerAddress.AddressType = objPlayerAddress.AddressTypeID != 0 ? ((Entity.AddressType)TypeComboBox.SelectedItem).AddressTypeName : String.Empty;
            objPlayerAddress.Address1 = txtAddressLine1.Text;
            objPlayerAddress.Address2 = txtAddressLine2.Text;
            objPlayerAddress.City = txtCity.Text;

            var state = (StateCodeList)ComboState.SelectedItem;
            objPlayerAddress.StateCodeID = state?.StateCodeId;
            objPlayerAddress.StateCode = state?.StateCodeDesc;
            objPlayerAddress.State = state?.StateCodeId != 0 ? state?.StateCodeDesc : string.Empty;

            objPlayerAddress.CountryCodeID = Convert.ToInt32(CountryComboBox.SelectedValue);
            objPlayerAddress.Country = objPlayerAddress.CountryCodeID != 0 ? ((CountryCode)CountryComboBox.SelectedItem).CountryName : String.Empty;

            objPlayerAddress.ZipCode = Convert.ToString(txtZip.Text);
            objPlayerAddress.ZipPlusFour = Convert.ToString(txtZipPlusFour.Text);

            objPlayerAddress.ContactVerificationStatusID = VerificationStatusId;
            objPlayerAddress.ID = hdnAddressPrimaryID;
            return objPlayerAddress;
        }


        public bool IsAddressChanged(long playerId)
        {
            bool isChanged = false;
            var address = clientManager.GetAddress(playerId, hdnAddressPrimaryID)?.FirstOrDefault();

            if (address != null
                && (address.Address1 != txtAddressLine1.Text
                || address.Address2 != txtAddressLine2.Text
                || address.City != txtCity.Text
                || address.StateCodeID != (ComboState.SelectedValue == null ? -1 : Convert.ToInt64(ComboState.SelectedValue))
                || address.CountryCodeID != Convert.ToInt64(CountryComboBox.SelectedValue)
                || address.ZipCode != txtZip.Text
                || address.ZipPlusFour != txtZipPlusFour.Text))
            {
                isChanged = true;
                VerificationStatusId = (byte)ContactVerificationStatusEnum.NOTVERIFIED;
            }
            return isChanged;
        }

        /// <summary>
        /// Handles the PreviewMouseDown event of the Preferred control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void Preferred_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            var radioButton = sender as RadioButton;
            if (radioButton.IsChecked.GetValueOrDefault())
            {
                rbEmpty.IsChecked = true;
                e.Handled = true;
            }
            else
            {
                radioButton.IsChecked = true;

            }
        }
        /// <summary>
        /// Resets all controls.
        /// </summary>
        public void ResetAllControls()
        {
            TypeComboBox.SelectedIndex = 0;
            txtAddressLine1.Text = string.Empty;
            txtAddressLine2.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtDOBDate.Text = string.Empty;
            txtExpiryDate.Text = string.Empty;
            CountryComboBox.SelectedIndex = 0;
            ComboState.SelectedIndex = 0;
            txtZip.Text = string.Empty;
        }

        /// <summary>
        /// Handles the MouseLeftButtonDown event of the labelDelete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void labelDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete.", "Confirmation", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {
                long count = ClientManager.DelAddressCount;
                string Tag = string.Empty;
                var tagvalue = ((Label)sender).Tag;
                if (tagvalue != null) { ClientManager.DelAddressTagvalue = Convert.ToInt64(tagvalue); }

                if (tagvalue != null)
                {
                    List<PlayerAddress> lstObjPlayerInfo = new List<PlayerAddress>();
                    lstObjPlayerInfo = clientManager.GetAddress(ClientManager.AccountDetails.PlayerId, null)?.Where(x => x.TempAddressStartDateTime == DateTime.MinValue && x.TempAddressEndDateTime == DateTime.MinValue && x.ID != Convert.ToInt64(tagvalue)).ToList();
                    Tag = tagvalue.ToString();
                    PlayerAddress ide = new PlayerAddress();
                    ide.ID = Convert.ToInt64(Tag);
                    ide.Active = false;
                    ide.PropertyId = ClientManager.PropertyID;
                    ide.Source = ClientManager.Source;
                    ide.UserID = ClientManager.LogedInUser;
                    ide.TransactionDate = DateTime.Now;
                    ide.AuthorizerID = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null;

                    var isPreferred = lstObjPlayerInfo.Any(x => x.ID == ide.ID && x.Preferred == true);

                    clientManager.DeleteAddress(ide);

                    if (isPreferred)
                    {
                        var newPreferredInfo = lstObjPlayerInfo.Where(p => p.ID != ide.ID)?.OrderByDescending(p => p.UpdatedDate)?.FirstOrDefault();
                        if (newPreferredInfo != null)
                        {
                            var parentObj = (uctlEnrollPlayer)UIHelper.GetDescendantFromName(App.Current.MainWindow, "uctlEnrollCtrl");
                            parentObj.updatePreferredAddress (newPreferredInfo.ID);
                            newPreferredInfo.Preferred = true;
                            newPreferredInfo.TransactionDate = DateTime.Now;
                            newPreferredInfo.UpdatedDate = DateTime.Now;
                            clientManager.UpdateAddress(newPreferredInfo);
                        }
                    }
                }
                if (ClientManager.EnrollmentMode == "edit")
                {
                    if (ClientManager.DelAddressCount <= 1)
                    {
                        ResetAllControls();
                    }
                    else
                    {
                        lblhidnvalue.Content = "delete";
                        this.Visibility = Visibility.Collapsed;
                    }
                    count = count - 1;
                    ClientManager.DelAddressCount = count;
                }
                else
                {
                    lblhidnvalue.Content = "delete";
                    this.Visibility = Visibility.Collapsed;
                }

            }

        }

        /// <summary>
        /// Handles the OnSelectionChanged event of the TypeComboBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void TypeComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            List<ATI.Loyalty.Lite.Entity.AddressType> address = App.AddressType;
            var AddressMasterTypeId = address.FirstOrDefault(item => item.AddressTypeID == Convert.ToInt64(TypeComboBox.SelectedValue));
            string AddressType = AddressMasterTypeId.AddressTypeName;
            //string[] PoBoxMasterId = App.OtherCriteria.POBox.Split(',');
            //string PoBox = Array.Find(PoBoxMasterId, x => x == Convert.ToString(AddressMasterTypeId.AddressTypeMasterID));
            string[] PoBoxMasterId = null;
            string PoBox = string.Empty;
            if (!string.IsNullOrWhiteSpace(App.OtherCriteria.POBox))
            {
                PoBoxMasterId = App.OtherCriteria.POBox.Split(',');
            }

            if (PoBoxMasterId != null && PoBoxMasterId.Any())
            {
                PoBox = Array.Find(PoBoxMasterId, x => x == Convert.ToString(AddressMasterTypeId.AddressTypeMasterID));
            }

            if (!string.IsNullOrEmpty(PoBox))
            {
                string msg = string.Format("The {0} address cannot be a PO Box", AddressType);
                labelMessage.Visibility = Visibility.Visible;
                labelMessage.Content = msg;
            }
            else
            {
                labelMessage.Visibility = Visibility.Collapsed;
            }
        }
        private void txtBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var home1 = (uctlEnrollPlayer)GetDescendantFromName(App.Current.MainWindow, "uctlEnrollCtrl");
            home1.txtBox_LostFocus(null, null);
        }

        public static FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            if (count < 1)
                return null;

            FrameworkElement fe;

            for (int i = 0; i < count; i++)
            {
                fe = VisualTreeHelper.GetChild(parent, i) as FrameworkElement;
                if (fe != null)
                {
                    if (fe.Name == name)
                        return fe;

                    fe = GetDescendantFromName(fe, name);
                    if (fe != null)
                        return fe;
                }
            }

            return null;
        }

        private void ComboState_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClientManager.IsRescanClicked)
            {
                return;
            }
            txtBox_LostFocus(null, null);
        }

        private void Preferred_Checked(object sender, RoutedEventArgs e)

        {
            if (ClientManager.IsRescanClicked)
            {
                return;
            }
            var home1 = (uctlEnrollPlayer)GetDescendantFromName(App.Current.MainWindow, "uctlEnrollCtrl");
            if (Preferred.IsChecked.HasValue && Preferred.IsChecked.Value == true)
            {
                if (ClientManager.DuplicateEnrollmentCriteria.IsCityRequired && txtCity != null && txtCity.Text == string.Empty
                    || ClientManager.DuplicateEnrollmentCriteria.IsStateRequired && ComboState != null && ComboState.SelectedIndex == 0
                    || (!ClientManager.DuplicateEnrollmentCriteria.IsCityRequired && !ClientManager.DuplicateEnrollmentCriteria.IsStateRequired)
                    || !App.OtherCriteria.EnableDuplicateCheck)
                {
                    return;
                }
                home1.txtBox_LostFocus(null, null);
            }
        }

        private void chkBad_Click(object sender, RoutedEventArgs e)
        {
            chkOptin.IsChecked = Preferred.IsChecked = !chkBad.IsChecked;
        }

        private void ValidateBadStatusCheck(object sender, RoutedEventArgs e)
        {
            chkBad.IsChecked = !(chkOptin.IsChecked.GetValueOrDefault(false) || Preferred.IsChecked.GetValueOrDefault(false));
        }

        public bool IsValidAddress()
        {
            return !Convert.ToString(TypeComboBox.SelectedValue).IsIn("-1", "0")
                || !string.IsNullOrEmpty(txtAddressLine1.Text)
                || !string.IsNullOrEmpty(txtAddressLine2.Text)
                || !string.IsNullOrEmpty(txtCity.Text)
                || !Convert.ToString(CountryComboBox.SelectedValue).IsIn("-1", "0")
                || !Convert.ToString(ComboState.SelectedValue).IsIn("-1", "0")
                || !string.IsNullOrEmpty(txtZip.Text)
                || !string.IsNullOrEmpty(txtZipPlusFour.Text)
                || !string.IsNullOrEmpty(txtDOBDate.Text)
                || !string.IsNullOrEmpty(txtExpiryDate.Text);
        }
    }
}
