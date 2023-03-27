using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlUpdateContactInfoPhonePopup.xaml
    /// </summary>
    public partial class uctlUpdateContactInfoPhonePopup : UserControl
    {
        ClientManager clientManager = new ClientManager();
        static PlayerPhone _phone = new PlayerPhone();
        private static string Action;
        public uctlUpdateContactInfoPhonePopup()
        {
            InitializeComponent();
            bindPhoneType(ClientManager.PropertyID, null);
            bindStatus();
            if (Action == "Add")
            {
                DialogTitleLabel.Text = "UPDATE CONTACT INFORMATION-PHONE";
            }
            else
            {
                bindPhoneType(null, _phone.PhoneTypeID);
                PhoneTypeComboBox.SelectedValue = _phone.PhoneTypeID;
                txtPhoneNumber.Text = _phone.FormattedPhoneNumber;
                StatusComboBox.SelectedValue = Convert.ToString(Convert.ToInt16(_phone.ContactStatusTypeID));
                chkOptin.IsChecked = _phone.OptIn;
                chkPreferred.IsChecked = _phone.Preferred;
                chkGlobalPreference.IsChecked = _phone.GlobalPrefrence;                
                DialogTitleLabel.Text = "UPDATE CONTACT INFORMATION-PHONE";
            }
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUpdateContactInfoPhonePopup CloseButton_Click -->" + ex.Message);
            }
        }

        private void Cancelbutton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                uctlManagePlayerContactInformation.ManageSetAction("Phonetxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUpdateContactInfoPhonePopup Cancelbutton_Click -->" + ex.Message);
            }
        }

        private bool Validate()
        {
            bool retVal = true;
            if (PhoneTypeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Phone Type required");
                retVal = false;
            }
            else if (txtPhoneNumber.Text == String.Empty && !(StatusComboBox.SelectedValue.ToString() == "4"))
            {
                MessageBox.Show("Phone Number Required");
                retVal = false;
            }
            else if (txtPhoneNumber.Text.Length > 0 && txtPhoneNumber.Text.Length < 7)
            {
                MessageBox.Show("Phone number is too short");
                retVal = false;
            }
            else if (StatusComboBox.SelectedIndex == -1 || StatusComboBox.SelectedValue.ToString() == "0")
            {
                MessageBox.Show("Status required");
                retVal = false;
            }
            else if (txtPhoneNumber.Text.Length > 14)
            {
                MessageBox.Show("Phone number is too long");
                retVal = false;
            }
            Regex rx = new Regex(Constants.MatchPhonePattern);
            if ((!string.IsNullOrEmpty(txtPhoneNumber.Text) || StatusComboBox.SelectedValue.ToString() != "4") && !rx.IsMatch(txtPhoneNumber.Text))
            {
                MessageBox.Show("Phone Number is not in valid format e.g. (xxx)xxx-xxxx");
                retVal = false;
            }
            else if (StatusComboBox.SelectedIndex == -1 || StatusComboBox.SelectedValue.ToString() == "0")
            {
                MessageBox.Show("Status required");
                retVal = false;
            }

            if (IsPreferredRequired(_phone.ID)
                && Action.Equals("Add", StringComparison.InvariantCultureIgnoreCase)
                && !Convert.ToBoolean(chkPreferred.IsChecked))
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

            if (Convert.ToString(StatusComboBox.SelectedValue).IsIn("4", "5") && (chkPreferred.IsChecked.GetValueOrDefault(false) || chkOptin.IsChecked.GetValueOrDefault(false)))
            {
                var msg = string.Format(Client.Resources.Resource.BAD_NONE_PROVIDED_STATUS_CANNOT_BE_SELECTED, StatusComboBox.Text);
                MessageBox.Show(msg);
                retVal = false;
            }

            if (Convert.ToString(StatusComboBox.SelectedValue).IsIn("4") && !string.IsNullOrEmpty(txtPhoneNumber.Text))
            {
                var msg = $"{StatusComboBox.Text} status cannot have Telephone number.";
                MessageBox.Show(msg);
                retVal = false;
            }

            var lstPlayerPhone = clientManager.getPlayerPhone(ClientManager.AccountDetails.UniversalId);

            if ((Convert.ToString(StatusComboBox.SelectedValue).IsIn("2")
                                    && !chkPreferred.IsChecked.GetValueOrDefault(false)
                                    && IsPreferredRequired(_phone.ID))
                || (Action.Equals("Add", StringComparison.InvariantCultureIgnoreCase)
                                    && !Convert.ToString(StatusComboBox.SelectedValue).IsIn("2")
                                    && !lstPlayerPhone.Any(x => x.Preferred)))
            {
                MessageBox.Show("1 preferred phone is required.");
                retVal = false;
            }

            bool res = ValidateType(ClientManager.AccountDetails.PlayerId, _phone.ID, PhoneTypeComboBox.Text);
            if (!res)
            {
                MessageBox.Show("Phone Type cannot be duplicate.");
                retVal = false;
            }
            return retVal;
        }
        private void Savebutton_Click(object sender, RoutedEventArgs e)
        {
            string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
            string[] split = cookie.Split(new Char[] { ',' });
            int lenght = 0;
            string phoneNo;
            if (Action == "Add")
                _phone = new PlayerPhone();
            _phone.PlayerId = ClientManager.AccountDetails.PlayerId;
            _phone.PhoneTypeID = Convert.ToInt64(PhoneTypeComboBox.SelectedValue);
            _phone.ContactStatusTypeID = Convert.ToInt64(StatusComboBox.SelectedValue);
            _phone.OptIn = Convert.ToBoolean(chkOptin.IsChecked);
            _phone.BadPhone = StatusComboBox.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
            _phone.ExcludePhone = StatusComboBox.Text.Equals(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
            _phone.Preferred = Convert.ToBoolean(chkPreferred.IsChecked);
            _phone.GlobalPrefrence = Convert.ToBoolean(chkGlobalPreference.IsChecked);
            _phone.Active = true;
            if (Validate())
            {
                long ID = 0;
                //phoneNo = txtPhoneNumber.Text.Replace("(", "").Replace(")", "").Replace(" ", "").Replace("-", "");

                var v = txtPhoneNumber.Text;
                phoneNo = new string(v.Where(char.IsDigit).ToArray());
                if (phoneNo.Length == 11 && phoneNo.Substring(0, 1) == "1") phoneNo = phoneNo.Substring(1);
                lenght = phoneNo.Length;
                _phone.PhoneNumber = phoneNo;
                _phone.PhoneAreaCode = null;
                _phone.PropertyId = ClientManager.PropertyID;
                _phone.Source = ClientManager.Source;
                _phone.UserID = ClientManager.LogedInUser;
                _phone.AuthorizerId = null;
                _phone.TransactionDate = DateTime.Now;
                //if (lenght == 10)
                //{
                //    _phone.PhoneAreaCode = phoneNo.Substring(0, 3);
                //    _phone.PhoneNumber = phoneNo.Substring(3, 7);
                //}
                if (Action == "Add")
                {
                    //_phone.Primary = _phone.OptIn = true;
                    _phone.CreatedBy = split[0].ToString();
                    _phone.CreatedDate = Convert.ToDateTime(DateTime.Now);
                    ID = clientManager.InsertPlayerPhone(_phone);
                }
                else
                {
                    _phone.UpdatedBy = split[0].ToString();
                    _phone.UpdatedDate = Convert.ToDateTime(DateTime.Now);
                    ID = clientManager.UpdatePlayerPhone(_phone);
                }
                if (ID > 0)
                {
                    var properties = new List<propertyIdDet>();
                    properties.Add(new propertyIdDet { PropertyID = ClientManager.PropertyID });
                    clientManager.SyncPlayerAfterUpdate(ClientManager.AccountDetails.PlayerId, ClientManager.AccountDetails.UniversalId, "", App.UserName, 0, true, true, true, true, false, true, true);
                }
                uctlManagePlayerContactInformation.ManageSetAction("Phonetxt");
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ManagePlayerContactInformation);
            }
        }
        private void bindPhoneType(long? propertyId = null, long? phoneTypeId = null)
        {
            var ds = clientManager.GetPhoneTypeList(propertyId, phoneTypeId).OrderBy(x => x.PhoneTypeID).ToList();
            if (ds != null && ds.Count > 0)
            {
                PhoneTypeComboBox.ItemsSource = ds;
                PhoneTypeComboBox.DisplayMemberPath = "PhoneTypeDesc";
                PhoneTypeComboBox.SelectedValuePath = "PhoneTypeID";
                PhoneTypeComboBox.SelectedIndex = 0;
            }
            //PhoneTypeComboBox.SelectedIndex = -1;
            //PhoneTypeComboBox.SelectedItem = "--Select--";
        }
        private void bindStatus()
        {
            List<TelephoneStatus> lst = clientManager.GetContactTypeStatus().OrderBy(x => x.ID).ToList();
            if (lst.Count > 0)
            {
                lst.Insert(0, new TelephoneStatus { Description = "-- Select One --" });
                StatusComboBox.ItemsSource = lst;
                StatusComboBox.DisplayMemberPath = "Description";
                StatusComboBox.SelectedValuePath = "ID";
                if (Action == "Add")
                {
                    if (lst.Exists(X => X.Description == "None Provided"))
                        StatusComboBox.SelectedItem = lst.Where(X => X.Description == "None Provided").First();
                    else
                        StatusComboBox.SelectedIndex = 0;
                }
            }
        }
        public static void SetAction(string action, PlayerPhone phone = null)
        {
            Action = action;
            _phone = phone;
        }

        private bool ValidateType(long playerID, long playerPhoneID, string phoneType)
        {
            bool result = false;
            List<PlayerPhone> lstPlayerAddressCI = clientManager.getPlayerPhone(ClientManager.AccountDetails.UniversalId);
            if (playerPhoneID == 0)
            {
                result = lstPlayerAddressCI.Where(x => x.PhoneTypeDesc == phoneType).Count() < 1;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.ID == playerPhoneID && x.PhoneTypeDesc == phoneType).Count() > 0;
                if (IsSame)
                {
                    result = lstPlayerAddressCI.Where(x => x.PhoneTypeDesc == phoneType).Count() <= 1;

                }
                else
                {
                    result = lstPlayerAddressCI.Where(x => x.PhoneTypeDesc == phoneType).Count() < 1;
                }
            }
            return result;
        }

        private void NumericOnly(System.Object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = IsTextNumeric(e.Text);
        }

        private static bool IsTextNumeric(string str)
        {
            System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("[^0-9]");
            return reg.IsMatch(str);
        }

        private void StatusComboBox_DropDownClosed(object sender, EventArgs e)
        {
            if (StatusComboBox.SelectedItem != null)
            {
                if (Convert.ToInt16(StatusComboBox.SelectedValue) == 4)
                {
                    ResetAll();
                }
                if (Convert.ToInt16(StatusComboBox.SelectedValue) == 5)
                {
                    chkOptin.IsChecked = false;
                    chkPreferred.IsChecked = false;
                    chkGlobalPreference.IsChecked = false;
                }
                chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
            }
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }

        private void txtPhoneNumber_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPhoneNumber.Text))
            {
                Label lbl = new Label();
                if (!FormValidator.IsValidLong(txtPhoneNumber.Text, lbl, "Telephone Number"))
                {
                    switch (Convert.ToInt64(StatusComboBox.SelectedValue))
                    {
                        case 2:
                            {
                                StatusComboBox.SelectedValue = 2;                           
                            }
                            break;
                        case 4:
                            {
                                StatusComboBox.SelectedValue = 0;                              
                            }
                            break;
                        case 5:
                            {
                                StatusComboBox.SelectedValue = 5;
                            }
                            break;
                    }
                }
            }
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }


        /// <summary>
        /// Check whether preferred required
        /// </summary>
        /// <param name="playerPhoneId"></param>
        /// <returns></returns>
        private bool IsPreferredRequired(long playerPhoneId)
        {
            bool result = true; 
            List<PlayerPhone> lstPlayerPhone = clientManager.getPlayerPhone(ClientManager.AccountDetails.UniversalId).Where(x => x.Preferred).ToList();
            if (lstPlayerPhone != null && lstPlayerPhone.Count > 0 && lstPlayerPhone[0].ID != playerPhoneId)
            {
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Resets all.
        /// </summary>
        private void ResetAll()
        {
            chkOptin.IsChecked = false;
            chkPreferred.IsChecked = false;
            txtPhoneNumber.Text = string.Empty;
            chkGlobalPreference.IsChecked = false;
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }

        private void chkPreferred_Click(object sender, RoutedEventArgs e)
        {
            if(!chkOptin.IsChecked.GetValueOrDefault(false) && !chkPreferred.IsChecked.GetValueOrDefault(false))
            {
                StatusComboBox.SelectedValue = 0;
            }
            else if(chkOptin.IsChecked.GetValueOrDefault(false) || chkPreferred.IsChecked.GetValueOrDefault(false))
            {
                StatusComboBox.SelectedValue = 2;
            }
            chkGlobalPreference.IsEnabled = chkPreferred.IsChecked.GetValueOrDefault(false);
        }
    }
}
