using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlUpdateContactInfoAddressPopup.xaml
    /// </summary>
    public partial class uctlUpdateContactInfoAddressPopup : UserControl
    {
        private const string YES = "Y";

        ClientManager clientManager = new ClientManager();
        static PlayerAddress _address = new PlayerAddress();
        private static string Action;
        public uctlUpdateContactInfoAddressPopup()
        {
            string exclusionPlanName;
            InitializeComponent();
            bindAddressType(ClientManager.PropertyID, null);
            bindCountry(ClientManager.CountryCodeId, null);
            bindStatus();
            bindState(Convert.ToInt64(CountryComboBox.SelectedValue));
            chkTempAddress.IsEnabled = txtFromDate.IsEnabled = txtToDate.IsEnabled = !UIHelper.IsRestrictedAction(Restrictions.AddTemporaryAddress, out exclusionPlanName);
            if (Action == "Add")
            {
                DialogTitleLabel.Text = "UPDATE CONTACT INFORMATION-ADDRESS";
            }
            else
            {
                bindAddressType(null, _address.AddressTypeID);
                bindCountry(_address.PropertyId);
                bindState(_address.CountryCodeID);
                AddressTypeComboBox.SelectedValue = _address.AddressTypeID;
                ClientManager.PlayerAddressTypeID = _address.ID;
                txtAddress1.Text = _address.Address1;
                txtAddress2.Text = _address.Address2;
                txtCity.Text = _address.City;
                txtZipCode.Text = _address.ZipCode;
                txtZipCodePlus4.Text = _address.ZipPlusFour;
                CountryComboBox.SelectedValue = _address.CountryCodeID;
                CountryComboBox_SelectionChanged(null, null);
                StateComboBox.SelectedValue = _address.StateCodeID;
                StatusComboBox.SelectedValue = Convert.ToString(Convert.ToInt16(_address.Active));
                chkBad.IsChecked = _address.BadAddress;
                chkOptin.IsChecked = _address.OptIn;
                chkPreferred.IsChecked = _address.Preferred;
                chkGlobalPreference.IsChecked = _address.GlobalPrefrence;
                if (!string.IsNullOrEmpty(Convert.ToString(_address.TempAddressStartDateTime)) && !string.IsNullOrEmpty(Convert.ToString(_address.TempAddressEndDateTime)))
                {
                    if (_address.TempAddressStartDateTime != DateTime.MinValue)
                    {
                        txtFromDate.Text = Convert.ToDateTime(_address.TempAddressStartDateTime).ToShortDateString();
                        txtToDate.Text = Convert.ToDateTime(_address.TempAddressEndDateTime).ToShortDateString();
                        chkTempAddress.IsChecked = _address.IsTempAddress = true;
                        txtFromDate.IsEnabled |= _address.IsTempAddress;
                        txtToDate.IsEnabled |= _address.IsTempAddress;
                    }
                }

                DialogTitleLabel.Text = "UPDATE CONTACT INFORMATION-ADDRESS";
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUpdateContactInfoAddressPopup CloseButton_Click -->" + ex.Message);
            }
        }

        private void Savebutton_Click(object sender, RoutedEventArgs e)
        {
            string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
            string[] split = cookie.Split(new Char[] { ',' });
            if (Action == "Add") _address = new PlayerAddress();
            _address.PlayerId = ClientManager.AccountDetails.PlayerId;
            _address.AddressTypeID = Convert.ToInt64(AddressTypeComboBox.SelectedValue);
            _address.AddressType = ((Entity.AddressType)AddressTypeComboBox.SelectedItem).AddressTypeName;

            _address.Address1 = txtAddress1.Text;
            _address.Address2 = txtAddress2.Text;
            _address.City = txtCity.Text;
            var state = (StateDetails)StateComboBox.SelectedItem;
            _address.StateCodeID = state != null ? state.StateCodeId : 0;
            _address.StateCode = state != null && state.StateCodeId != 0 ? state.StateCode : String.Empty;
            _address.State = state != null && state.StateCodeId != 0 ? state.StateCodeDesc : String.Empty;

            _address.ZipCode = txtZipCode.Text;
            _address.ZipPlusFour = txtZipCodePlus4.Text;

            var country = (CountryCode)CountryComboBox.SelectedItem;
            _address.CountryCodeID = country != null ? country.CountryCodeID : 0; //  Convert.ToInt64(CountryComboBox.SelectedValue);
            _address.Country = country != null ? country.CountryName : String.Empty; //  Convert.ToInt64(CountryComboBox.SelectedValue);

            _address.Status = Convert.ToChar(StatusComboBox.SelectedValue);
            _address.GlobalPrefrence = Convert.ToBoolean(chkGlobalPreference.IsChecked);
            _address.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
            _address.BadAddress = Convert.ToBoolean(chkBad.IsChecked);
            _address.Preferred = Convert.ToBoolean(chkPreferred.IsChecked);
            _address.PropertyId = ClientManager.PropertyID;
            _address.Source = ClientManager.Source;
            _address.UserID = ClientManager.LogedInUser;
            _address.TransactionDate = DateTime.Now;
            _address.AuthorizerID = null;
            if (Convert.ToString(StatusComboBox.SelectedValue) == "1")
                _address.Active = true;
            else
                _address.Active = false;
            if (chkTempAddress.IsChecked == true && !string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                _address.IsTempAddress = Convert.ToBoolean(chkTempAddress.IsChecked);
                _address.TempAddressStartDateTime = Convert.ToDateTime(txtFromDate.Text);
                _address.TempAddressEndDateTime = Convert.ToDateTime(txtToDate.Text);
            }
            else
                _address.IsTempAddress = false;
            if (Validate())
            {
                if ((_address.ContactVerificationStatusID != (byte)ContactVerificationStatusEnum.VERIFIED || IsChangeDetected())
                    && IsContactVerificationEnabled()) return;

                if (Action == "Add")
                {
                    _address.ContactVerificationStatusID = (byte)ContactVerificationStatusEnum.NOTVERIFIED;
                    _address.CreatedBy = split[0].ToString();
                    _address.CreatedDate = DateTime.Now;
                    clientManager.InsertContactInformationAddress(_address);
                }
                else
                {
                    _address.UpdatedBy = split[0].ToString();
                    _address.UpdatedDate = Convert.ToDateTime(DateTime.Now);
                    clientManager.UpdateContactInformationAddress(_address);
                }
                if (_address.BadAddress)
                {
                    List<PlayerAddress> objPlayerAddress = clientManager.getPlayerAddress(ClientManager.AccountDetails.UniversalId).Where(p => !p.BadAddress).ToList();
                    ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(_address.ID, GlobalConstants.ADDRESS, objPlayerAddress, clientManager);
                }
                var properties = new List<propertyIdDet>();
                properties.Add(new propertyIdDet { PropertyID = ClientManager.PropertyID });
                clientManager.SyncPlayerAfterUpdate(ClientManager.AccountDetails.PlayerId, ClientManager.AccountDetails.UniversalId, "", App.UserName, 0, true, true, true, true, false, true, true);

                uctlManagePlayerContactInformation.ManageSetAction("PhysicalAddresstxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
            }

        }

        private void bindAddressType(long? propertyId = null, long? addressTypeId = null)
        {
            //var item = clientManager.GetAddressTypeList();
            //item.Add('')
            AddressTypeComboBox.ItemsSource = clientManager.GetAddressTypeList(propertyId, addressTypeId);
            AddressTypeComboBox.DisplayMemberPath = "AddressTypeName";
            AddressTypeComboBox.SelectedValuePath = "AddressTypeID";
        }
        private void bindState(long CountryCodeID)
        {
            try
            {
                List<StateDetails> lststate = new List<StateDetails>();
                lststate = clientManager.getStates(CountryCodeID);
                StateComboBox.ItemsSource = null;
                lststate.Insert(0, new StateDetails { StateCodeDesc = "-- Select --" });
                StateComboBox.ItemsSource = lststate;
                StateComboBox.DisplayMemberPath = "StateCodeDesc";
                StateComboBox.SelectedValuePath = "StateCodeId";
                StateComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAddress bindState -->" + ex.Message);
            }
        }
        private void bindCountry(long? propertyId = null, long? countryCodeId = null)
        {
            try
            {
                List<CountryCode> lst = clientManager.GetCountryCodeList(propertyId, countryCodeId);
                if (lst.Count > 0)
                {
                    lst.Insert(0, new CountryCode { CountryName = "-- Select --" });
                    CountryComboBox.ItemsSource = lst;
                    CountryComboBox.DisplayMemberPath = "CountryName";
                    CountryComboBox.SelectedValuePath = "CountryCodeID";

                    CountryCode value = lst.FirstOrDefault(item => item.DefaultCountry == 1);
                    if (value != null)
                    {
                        CountryComboBox.SelectedValue = value.CountryCodeID;
                        List<StateDetails> lststate = new List<StateDetails>();
                        lststate = clientManager.getStates(Convert.ToInt64(CountryComboBox.SelectedValue));
                        if (lststate.Count > 0)
                        {
                            StateComboBox.ItemsSource = null;
                            lststate.Insert(0, new StateDetails { StateCodeDesc = "-- Select --" });
                            StateComboBox.ItemsSource = lststate;
                            StateComboBox.DisplayMemberPath = "StateCodeDesc";
                            StateComboBox.SelectedValuePath = "StateCodeId";
                            StateComboBox.SelectedIndex = 0;
                        }
                    }
                    else
                        CountryComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAddress BindCountry -->" + ex.Message);
            }
        }
        private void bindStatus()
        {
            var list = new List<DisplayStatus>
                {
                     new DisplayStatus { StatusCode = "1", Status = "Active" },
                     new DisplayStatus { StatusCode = "0", Status = "Inactive" }
                };
            StatusComboBox.ItemsSource = list;
            StatusComboBox.DisplayMemberPath = "Status";
            StatusComboBox.SelectedValuePath = "StatusCode";
        }

        private void AlphaNumericOnly(System.Object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = IsTextAlphaNumeric(e.Text);
        }

        private static bool IsTextAlphaNumeric(string str)
        {
            System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("[^a-zA-Z0-9]");
            return reg.IsMatch(str);
        }
        private bool Validate()
        {
            var lbl = new Label();
            bool retVal = true;
            var lstObjPlayerInfo = clientManager.GetAddress(ClientManager.AccountDetails.PlayerId, null);
            if (AddressTypeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Address Type required");
                retVal = false;
            }
            else if (txtAddress1.Text == String.Empty)
            {
                MessageBox.Show("Address 1 required");
                retVal = false;
            }
            else if (txtCity.Text == String.Empty)
            {
                MessageBox.Show("City required");
                retVal = false;
            }
            else if (CountryComboBox.SelectedIndex == 0)
            {
                MessageBox.Show("Country required");
                retVal = false;
            }
            else if (StateComboBox.Items.Count > 1 && StateComboBox.SelectedIndex == 0)
            {
                MessageBox.Show("State required");
                retVal = false;
            }
            else if (txtZipCode.Text == String.Empty)
            {
                MessageBox.Show("Zip Code required");
                retVal = false;
            }
            else if (StatusComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Status required");
                retVal = false;
            }
            else if (chkTempAddress.IsChecked == true)
            {
                if (string.IsNullOrEmpty(txtFromDate.Text))
                {
                    MessageBox.Show("Start date is required.");
                    retVal = false;
                }
                else
                {
                    if (string.IsNullOrEmpty(txtToDate.Text))
                    {
                        MessageBox.Show("End date is required.");
                        retVal = false;
                    }
                    else
                    {
                        if (FormValidator.IsValidDateTime(txtToDate.Text, lbl, "From Date") || FormValidator.IsValidDateTime(txtFromDate.Text, lbl, "To Date"))
                        {
                            MessageBox.Show("Start or End date is Invalid.");
                            retVal = false;
                        }
                        else
                        {
                            if (!FormValidator.ValidToFromDateValidate(txtToDate.Text, txtFromDate.Text, lbl, " End Date"))
                            {
                                MessageBox.Show("End date should be Greater then Start Date ");
                                retVal = false;
                            }
                            else
                            {
                                long playerId = Convert.ToInt64(ClientManager.AccountDetails.PlayerId);
                                long playerAddrId = Convert.ToInt64(ClientManager.PlayerAddressTypeID);
                                if (clientManager.IsTimeFrameOverlap(playerId, playerAddrId,
                                    Convert.ToDateTime(txtFromDate.Text), Convert.ToDateTime(txtToDate.Text)))
                                {
                                    MessageBox.Show("Temporary address Time frame is ovelap with other temporary address.");
                                    retVal = false;
                                }
                            }
                        }
                    }
                }

            }

            if (chkBad.IsChecked.GetValueOrDefault(false) && (chkPreferred.IsChecked.GetValueOrDefault(false) || chkOptin.IsChecked.GetValueOrDefault(false) || chkGlobalPreference.IsChecked.GetValueOrDefault(false)))
            {
                var msg = Client.Resources.Resource.BAD_STATUS_CANNOT_BE_SELECTED;
                MessageBox.Show(msg);
                retVal = false;
            }

            if (!Convert.ToBoolean(chkPreferred.IsChecked)
                && (!Convert.ToBoolean(chkBad.IsChecked) || _address.ID == 0)
                && IsPreferredRequired(_address.ID))
            {
                MessageBox.Show(GlobalConstants.PlayerPreferredRequired);
                retVal = false;
            }

            if (Convert.ToBoolean(chkGlobalPreference.IsChecked))
            {
                if (!Convert.ToBoolean(chkPreferred.IsChecked))
                {
                    MessageBox.Show("Preferred is required, if globalpreference is selected.");
                    retVal = false;
                }
            }
            if (chkTempAddress.IsChecked == true)
            {
                lstObjPlayerInfo = lstObjPlayerInfo.Where(x => x.TempAddressStartDateTime == DateTime.MinValue && x.TempAddressEndDateTime == DateTime.MinValue).ToList();
                if ((lstObjPlayerInfo.Count == 0))//|| (lstObjPlayerInfo.Count == 1))
                {
                    MessageBox.Show("First address in contact preference should be permanent.");
                    retVal = false;
                }
            }
            bool res = validateType(ClientManager.AccountDetails.PlayerId, _address.ID, AddressTypeComboBox.Text);
            if (!res)
            {
                MessageBox.Show("Address Type cannot be duplicate.");
                retVal = false;
            }
            return retVal;
        }
        public static void SetAction(string action, PlayerAddress address = null)
        {
            Action = action;
            _address = address;
        }

        private void Cancelbutton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                uctlManagePlayerContactInformation.ManageSetAction("PhysicalAddresstxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUpdateContactInfoAddressPopup CancelButton_Click -->" + ex.Message);
            }
        }

        private void CountryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bindState(Convert.ToInt64(CountryComboBox.SelectedValue));
        }

        private void AddressTypeComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AddressTypeComboBox.SelectedValue != null && AddressTypeComboBox.SelectedIndex != -1)
            {
                List<ATI.Loyalty.Lite.Entity.AddressType> address = clientManager.GetAddressTypeList(ClientManager.PropertyID, null);
                string AddressType = string.Empty;
                var AddressMasterTypeId = address.FirstOrDefault(item => item.AddressTypeID == Convert.ToInt64(AddressTypeComboBox.SelectedValue));
                if (AddressMasterTypeId != null)
                {
                    AddressType = AddressMasterTypeId.AddressTypeName;
                    OtherCriteria otherCriteria = clientManager.GetOtherCriteria();
                    App.OtherCriteria = otherCriteria;
                    string[] PoBoxMasterId = App.OtherCriteria.POBox.Split(',');
                    string PoBox = Array.Find(PoBoxMasterId, x => x == Convert.ToString(AddressMasterTypeId.AddressTypeMasterID));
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
            }
        }

        private bool validateType(long playerID, long? playerAddressID, string addressType)
        {
            bool result = false;
            List<PlayerAddress> lstPlayerAddressCI = clientManager.getPlayerAddress(ClientManager.AccountDetails.UniversalId);
            if (chkTempAddress.IsChecked == true)
            {
                result = true;
            }
            else if (playerAddressID == 0 || playerAddressID == null)
            {
                result = lstPlayerAddressCI.Where(x => x.AddressType == addressType && x.IsTempAddress == false).Count() < 1;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.ID == playerAddressID && x.AddressType == addressType).Count() > 0;
                if (IsSame)
                {
                    var add = lstPlayerAddressCI.Where(x => x.ID == playerAddressID && x.AddressType == addressType).FirstOrDefault();
                    if (add != null && add.IsTempAddress)
                    {
                        result = lstPlayerAddressCI.Where(x => x.AddressType == addressType && x.IsTempAddress == false).Count() < 1;
                    }
                    else
                    {
                        result = lstPlayerAddressCI.Where(x => x.AddressType == addressType && x.IsTempAddress == false).Count() <= 1;
                    }
                }
                else
                {
                    result = lstPlayerAddressCI.Where(x => x.AddressType == addressType && x.IsTempAddress == false).Count() < 1;
                }
            }
            return result;
        }

        private void chkBad_Click(object sender, RoutedEventArgs e)
        {
            chkOptin.IsChecked = chkGlobalPreference.IsChecked = chkPreferred.IsChecked = !chkBad.IsChecked;
        }

        private void ValidateBadStatusCheck(object sender, RoutedEventArgs e)
        {
            chkBad.IsChecked = !(chkOptin.IsChecked.GetValueOrDefault(false) || chkPreferred.IsChecked.GetValueOrDefault(false) || chkGlobalPreference.IsChecked.GetValueOrDefault(false));
        }

        /// <summary>
        /// Check whether preferred required
        /// </summary>
        /// <param name="playerAddressId"></param>
        /// <returns></returns>
        private bool IsPreferredRequired(long playerAddressId)
        {
            bool result = true;
            List<PlayerAddress> lstPlayerAddress = clientManager.getPlayerAddress(ClientManager.AccountDetails.UniversalId).Where(x => x.Preferred).ToList();
            if (lstPlayerAddress != null && lstPlayerAddress.Count > 0 && lstPlayerAddress[0].ID != playerAddressId)
            {
                result = false;
            }
            return result;
        }

        private bool IsContactVerificationEnabled()
        {
            bool isEnabled = false;
            var enableContactVerification = ClientManager.AllConfigurations.FirstOrDefault(x => x.ConfigCode.ToUpper().Equals(Constants.ContactVerificationConstant.ENABLECONTACTVERIFICATION));
            if (enableContactVerification != null
                && enableContactVerification.ConfigValue1.Equals(YES, StringComparison.InvariantCultureIgnoreCase)
                && _address.AddressTypeID != 0
                && _address.Active
                && _address.ContactVerificationStatusID != (byte)ContactVerificationStatusEnum.VERIFIED)
            {
                ClientManager.PlayerAddresses = new List<PlayerAddress> { _address };
                ClientManager.PlayerEmails = new List<PlayerEmail>();

                ContactVerificationPopUp.Source = Constants.ContactVerificationConstant.ADDRESS;
                ContactVerificationPopUp.BindContactVerificationGrid();
                if (ContactVerificationPopUp.ContactVerificationDataGrid.Items.Count > 0)
                {
                    ContactVerificationPopUp.Visibility = Visibility.Visible;
                    isEnabled = true;
                    btnSave.IsEnabled = false;
                    btnCancel.IsEnabled = false;
                }                    
            }

            return isEnabled;
        }

        public void IgnoreAndSave(PlayerAddress suggestedAddresses = null, byte? contactVerificationStatusID = null)
        {
            string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
            string[] split = cookie.Split(new Char[] { ',' });
            if (Action == "Add") _address = new PlayerAddress();
            _address.PlayerId = ClientManager.AccountDetails.PlayerId;
            _address.AddressTypeID = Convert.ToInt64(AddressTypeComboBox.SelectedValue);
            SetVerifiedAddress(suggestedAddresses, contactVerificationStatusID);

            _address.Status = Convert.ToChar(StatusComboBox.SelectedValue);
            _address.GlobalPrefrence = Convert.ToBoolean(chkGlobalPreference.IsChecked);
            _address.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
            _address.BadAddress = Convert.ToBoolean(chkBad.IsChecked);
            _address.Preferred = Convert.ToBoolean(chkPreferred.IsChecked);
            _address.PropertyId = ClientManager.PropertyID;
            _address.Source = ClientManager.Source;
            _address.UserID = ClientManager.LogedInUser;
            _address.TransactionDate = DateTime.Now;
            _address.AuthorizerID = null;

            if (contactVerificationStatusID != null)
            {
                _address.ContactVerificationStatusID = contactVerificationStatusID.GetValueOrDefault();
            }

            if (Convert.ToString(StatusComboBox.SelectedValue) == "1")
                _address.Active = true;
            else
                _address.Active = false;
            if (chkTempAddress.IsChecked == true && !string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                _address.IsTempAddress = Convert.ToBoolean(chkTempAddress.IsChecked);
                _address.TempAddressStartDateTime = Convert.ToDateTime(txtFromDate.Text);
                _address.TempAddressEndDateTime = Convert.ToDateTime(txtToDate.Text);
            }
            else
                _address.IsTempAddress = false;
            if (Validate())
            {
                if (Action == "Add")
                {
                    _address.CreatedBy = split[0].ToString();
                    _address.CreatedDate = DateTime.Now;
                    clientManager.InsertContactInformationAddress(_address);
                }
                else
                {
                    _address.UpdatedBy = split[0].ToString();
                    _address.UpdatedDate = Convert.ToDateTime(DateTime.Now);
                    clientManager.UpdateContactInformationAddress(_address);
                }
                if (_address.BadAddress)
                {
                    List<PlayerAddress> objPlayerAddress = clientManager.getPlayerAddress(ClientManager.AccountDetails.UniversalId).Where(p => !p.BadAddress).ToList();
                    ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(_address.ID, GlobalConstants.ADDRESS, objPlayerAddress, clientManager);
                }
                var properties = new List<propertyIdDet>();
                properties.Add(new propertyIdDet { PropertyID = ClientManager.PropertyID });
                clientManager.SyncPlayerAfterUpdate(ClientManager.AccountDetails.PlayerId, ClientManager.AccountDetails.UniversalId, "", App.UserName, 0, true, true, true, true, false, true, true);

                uctlManagePlayerContactInformation.ManageSetAction("PhysicalAddresstxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
            }
        }

        private void SetVerifiedAddress(PlayerAddress suggestedAddress, byte? contactVerificationStatusID = null)
        {
            if (contactVerificationStatusID != null)
            {
                _address.ContactVerificationStatusID = contactVerificationStatusID.GetValueOrDefault();
            }
            if (contactVerificationStatusID != null
                && suggestedAddress != null)
            {
                _address.Address1 = suggestedAddress.Address1;
                _address.Address2 = suggestedAddress.Address2;
                _address.City = suggestedAddress.City;
                _address.StateCodeID = suggestedAddress.StateCodeID;
                var zipCodes = suggestedAddress.ZipCode.Split('-').ToList();
                _address.ZipCode = zipCodes.Count >= 1 ? zipCodes[0] : "";
                _address.ZipPlusFour = zipCodes.Count > 1 ? zipCodes[1] : "";
                _address.CountryCodeID = suggestedAddress.CountryCodeID;
            }
            else
            {
                _address.Address1 = txtAddress1.Text;
                _address.Address2 = txtAddress2.Text;
                _address.City = txtCity.Text;
                _address.StateCodeID = Convert.ToInt64(StateComboBox.SelectedValue);
                _address.ZipCode = txtZipCode.Text;
                _address.ZipPlusFour = txtZipCodePlus4.Text;
                _address.CountryCodeID = Convert.ToInt64(CountryComboBox.SelectedValue);
            }
        }

        private bool IsChangeDetected()
        {
            bool isChanged = false;
            if (Action == "ADD") 
            {
                isChanged = true;
            }
            else
            {
                var playerAddress = clientManager.GetAddress(ClientManager.AccountDetails.PlayerId, _address.ID);
                foreach (PlayerAddress addr in playerAddress)
                {
                    if (txtAddress1.Text != addr.Address1
                        || txtAddress2.Text != addr.Address2
                        || txtCity.Text != addr.City
                        || txtZipCode.Text != addr.ZipCode
                        || txtZipCodePlus4.Text != addr.ZipPlusFour
                        || Convert.ToInt64(CountryComboBox.SelectedValue) != addr.CountryCodeID
                        || Convert.ToInt64(StateComboBox.SelectedValue) != addr.StateCodeID)
                    {
                        isChanged = true;
                        _address.ContactVerificationStatusID = (byte)ContactVerificationStatusEnum.NOTVERIFIED;
                    }
                    else
                    {
                        isChanged = false;
                    }
                }
            }
            return isChanged;
        }
    }
}
