using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerIdentification.xaml
    /// </summary>
    public partial class uctlPlayerIdentification : UserControl
    {
        private ClientManager clientManager = new ClientManager();
        private long hdnPlayerIdentificationPrimaryID = 0;
        private Dictionary<long, long> IdentificationList = new Dictionary<long, long>();
        private bool IsCreditOrLimited = false;
        private const string USA = "USA";
        private const string CAN = "CAN";
        /// <summary>
        /// Is this id primary
        /// </summary>
        public bool IsPrimary { get { return Convert.ToBoolean(ChkPrimary.IsChecked); } }

        public uctlPlayerIdentification()
        {
            InitializeComponent();
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerIdentification.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification UserControl_Unloaded -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnLoaded event of the UserControl_Loaded control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT") == null && IsCreditOrLimited)
                {
                    SetRequiredLabelVisibility(Visibility.Collapsed);
                }
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAddress UctlPlayerAddress_OnLoaded");
            }
        }

        private void SetRequiredLabelVisibility(Visibility visibility)
        {
            lblTypeRequired.Visibility = visibility;
            lblIDRequired.Visibility = visibility;
            lblDOBRequired.Visibility = visibility;
            lblExpiryRequired.Visibility = visibility;
            lblCountryRequired.Visibility = visibility;
            lblStateRequired.Visibility = visibility;
            lblNationalityRequired.Visibility = visibility;
            lblGenderRequired.Visibility = visibility;
        }

        public void BindData()
        {
            PlayerEnrollmentInfo objEnrollmentInfo = clientManager.GetPlayerInfo(ClientManager.AccountDetails.PlayerId);
            if (objEnrollmentInfo.IsCredit || objEnrollmentInfo.IsLimited)
            {
                IsCreditOrLimited = true;
            }

            BindIdentificationType(ClientManager.PropertyID);
            BindCountry(ClientManager.PropertyID, null);
            BindGender();
            GetNationalityList();
            if (!ClientManager.EnrollmentMode.Equals(GlobalConstants.EDIT, StringComparison.InvariantCultureIgnoreCase))
            {
                SetDefaultIntificationType();
            }
            if (ClientManager.EnrollmentMode.Equals(GlobalConstants.EDIT, StringComparison.InvariantCultureIgnoreCase))
            {
                if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_EDITCREDITACCOUNT") == null && IsCreditOrLimited)
                {
                    stkpnl.IsEnabled = false;
                    txtIDNumber.IsEnabled = false;
                    txtDOBDate.IsEnabled = false;
                    GenderComboBox.IsEnabled = false;
                }
                else
                {
                    stkpnl.IsEnabled = true;
                    txtIDNumber.IsEnabled = true;
                    txtDOBDate.IsEnabled = true;
                    GenderComboBox.IsEnabled = true;
                }
            }
        }

        private void BindIdentificationType(long? propertyId = null)
        {
            try
            {
                List<IdentificationType> ds = clientManager.GetIdentificationTypeList(propertyId);
                var list = new List<IdentificationType>(ds);
                long identificationTypeid = 0;
                long identificationTypeMasterId = 0;
                if (ds != null && ds.Count > 0)
                {
                    foreach (var row in list)
                    {
                        identificationTypeid = Convert.ToInt64(row.IdentificationTypeID);
                        identificationTypeMasterId = Convert.ToInt64(row.IdentificationTypeMasterId);
                        if (!IdentificationList.ContainsKey(identificationTypeid))
                        {
                            IdentificationList.Add(identificationTypeid, identificationTypeMasterId);
                        }
                        //if (Convert.ToBoolean(row.IsSSN = DBNull.Value ? false : row.IsSSN))
                        if (Convert.ToBoolean(row.IsSSN))
                            ds.Remove(row);
                    }
                    ds.Insert(0, new IdentificationType { IdentificationTypeData = "-- Select One --" });
                    TypeComboBox.ItemsSource = ds;
                    TypeComboBox.DisplayMemberPath = "IdentificationTypeData";
                    TypeComboBox.SelectedValuePath = "IdentificationTypeID";
                    TypeComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification BindIdentificationType -->" + ex.Message);
            }
        }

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
                    CountryComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification BindIdentificationType -->" + ex.Message);
            }
        }

        private void BindGender()
        {
            try
            {
                List<TypeInfo> lst = clientManager.GetGenderList();
                if (lst.Count > 0)
                {
                    lst.Insert(0, new TypeInfo { TypeName = "-- Select One --" });
                    GenderComboBox.ItemsSource = lst;
                    GenderComboBox.DisplayMemberPath = "TypeName";
                    GenderComboBox.SelectedValuePath = "TypeDesc";
                    GenderComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification BindIdentificationType -->" + ex.Message);
            }
        }

        private void GetNationalityList()
        {
            try
            {
                List<Nationality> lst = clientManager.GetNationalityList();
                if (lst.Count > 0)
                {
                    lst.Insert(0, new Nationality { Name = "-- Select One --" });
                    ComboNationality.ItemsSource = lst;
                    ComboNationality.DisplayMemberPath = "Name";
                    ComboNationality.SelectedValuePath = "NationalityID";
                    ComboNationality.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification BindIdentificationType -->" + ex.Message);
            }
        }

        public void SetDefaultIntificationType()
        {
            try
            {
                foreach (var enrollmentDefault in App.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.IdentificationType:
                            if (enrollmentDefault.Active && TypeComboBox.ItemsSource != null)
                            {
                                List<IdentificationType> identificationTypesList = (List<IdentificationType>)TypeComboBox.ItemsSource;
                                if (!identificationTypesList.IsNullOrEmpty())
                                {
                                    var SelectedItem = identificationTypesList.Where(x => x.IdentificationTypeMasterId == enrollmentDefault.EnrollmentDefaultValue).FirstOrDefault();
                                    if (SelectedItem != null)
                                    {
                                        TypeComboBox.SelectedValue = SelectedItem.IdentificationTypeID;
                                        TypeComboBox_OnSelectionChanged(null, null);
                                    }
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


        public int GetDifferenceInYears(DateTime startDate, DateTime endDate)
        {
            //Excel documentation says "COMPLETE calendar years in between dates"
            int years = endDate.Year - startDate.Year;

            if (startDate.Month == endDate.Month &&// if the start month and the end month are the same
                endDate.Day < startDate.Day)// BUT the end day is less than the start day
            {
                years--;
            }
            else if (endDate.Month < startDate.Month)// if the end month is less than the start month
            {
                years--;
            }

            return years;
        }

        public string Validate()
        {
            var sb = new StringBuilder();
            var lbl = new Label();
            if (Convert.ToString(lblhidnvalue.Content) != "delete")
            {
                // Validation Permission
                long IdentificationTypeMasterID = 0;
                if (IdentificationList.ContainsKey(Convert.ToInt64(TypeComboBox.SelectedValue)))
                {
                    IdentificationTypeMasterID = IdentificationList[Convert.ToInt64(TypeComboBox.SelectedValue)];
                }
                GetIdentificationRequiredField(IdentificationTypeMasterID);
                IdentificationCriteria criteria = App.IdentificationCriteria;
                bool IDNumberIsRequired = criteria.IDNumberRequired;
                bool DOBIsRequired = criteria.DOBRequired;
                bool ExpiredateIsRequired = criteria.ExpirationDateRequired;
                var selectedCountry = (CountryCode)CountryComboBox.SelectedItem;
                bool CountryIsRequired = criteria.CountryRequired;
                
                bool StateIsRequired = criteria.StateRequired || (selectedCountry != null && selectedCountry.CountryCodeName == USA) || (selectedCountry != null && selectedCountry.CountryCodeName == CAN);
                bool NationalityIsRequired = criteria.NationalityRequired;
                bool GenderIsRequired = criteria.GenderRequired;
                bool IdentificationType = App.EnrollmentTypeCriteriaList.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Identification").IsRequired;
                int MinimumAge;
                if (App.OtherCriteria.ExceptionCount > 0)
                {
                    if (App.OtherCriteria.enrollmentException != null && App.OtherCriteria.enrollmentException.Any(x => x.PropertyID == Convert.ToInt64(ClientManager.PropertyID)))
                    {
                        MinimumAge = App.OtherCriteria.enrollmentException.FirstOrDefault(x => x.PropertyID == Convert.ToInt64(ClientManager.PropertyID)).Age;
                    }
                    else
                        MinimumAge = App.OtherCriteria.MinEnrollmentAge;
                }
                else
                    MinimumAge = App.OtherCriteria.MinEnrollmentAge;
                int age = 0;
                if (!FormValidator.IsValidDateTime(txtDOBDate.Text, lbl, "Identification DOB"))
                    age = GetDifferenceInYears(Convert.ToDateTime(txtDOBDate.Text), DateTime.Now);
                //age = DateTime.Now.Year - Convert.ToDateTime(txtDOBDate.Text).Year - (DateTime.Now.DayOfYear < Convert.ToDateTime(txtDOBDate.Text).DayOfYear ? 1 : 0);

                if (IdentificationType)
                    sb.Append(string.Format("{0}", FormValidator.IsDropdownSelected(TypeComboBox, lbl, "Identification Type") ? ",Identification Type" : string.Empty));

                sb.Append(string.Format("{0}",
                    IDNumberIsRequired == true
                        ? (FormValidator.IsRequired(txtIDNumber, lbl, "Identification ID")
                            ? ",Identification ID"
                            : string.Empty)
                        : string.Empty));

                if (DOBIsRequired)
                    if (FormValidator.IsRequiredDateTime(txtDOBDate.Text, lbl, "Identification DOB"))
                        sb.Append(string.Format("{0}", ",Identification DOB"));
                    else if (FormValidator.IsValidDateTime(txtDOBDate.Text, lbl, "Identification DOB"))
                        sb.Append(string.Format("{0}", ",Identification DOB"));
                    else if (MinimumAge > age)
                        sb.Append(string.Format("{0}", ",Identification DOB is Under Age"));
                    else
                        sb.Append(string.Format("{0}", string.Empty));
                else
                    if (FormValidator.IsRequiredDateTime(txtDOBDate.Text, lbl, "Identification DOB"))
                    sb.Append(string.Format("{0}", string.Empty));
                else if (FormValidator.IsValidDateTime(txtDOBDate.Text, lbl, "Identification DOB"))
                    sb.Append(string.Format("{0}", ",Identification DOB"));
                else if (MinimumAge > age)
                    sb.Append(string.Format("{0}", ",Identification DOB is Under Age"));
                else
                    sb.Append(string.Format("{0}", string.Empty));

                if ((ExpiredateIsRequired) || (!ExpiredateIsRequired))
                    if (!FormValidator.IsValidDateTime(txtExpiryDate.Text, lbl, "Identification Expire Date"))
                        if (Convert.ToDateTime(txtExpiryDate.Text) < DateTime.Today)
                            sb.Append(string.Format("{0}", ",ID Expired"));

                sb.Append(string.Format("{0}",
                    ExpiredateIsRequired == true
                        ? (FormValidator.IsRequiredDateTime(txtExpiryDate.Text, lbl, "Identification Expire Date")
                            ? ",Identification Expire Date"
                            : FormValidator.IsValidDateTime(txtExpiryDate.Text, lbl, "Identification Expire Date")
                                ? ",Identification Expire Date"
                                : string.Empty)
                        : (FormValidator.IsRequiredDateTime(txtExpiryDate.Text, lbl, "Identification Expire Date")
                            ? string.Empty
                            : FormValidator.IsValidDateTime(txtExpiryDate.Text, lbl, "Identification Expire Date")
                                ? ",Identification Expire Date"
                                : string.Empty)));
                //sb.Append(string.Format("{0}", DOBIsRequired == true ? (FormValidator.IsRequired(txtDOB, lbl, "Identification DOB") ? ",Identification DOB" : FormValidator.IsValidDateTime(txtDOB.Text, lbl, "Identification DOB") ? ",Identification DOB" : string.Empty) : string.Empty));
                // sb.Append(string.Format("{0}", ExpiredateIsRequired == true ? (FormValidator.IsRequired(txtExpireDate, lbl, "Identification Expire Date") ? ",Identification Expire Date" : FormValidator.IsValidDateTime(txtExpireDate.Text, lbl, "Identification Expire Date") ? ",Identification Expire Date" : string.Empty) : string.Empty));         
                sb.Append(string.Format("{0}",
                    CountryIsRequired == true
                        ? (FormValidator.IsDropdownSelected(CountryComboBox, lbl, "Identification Country")
                            ? ",Identification Country"
                            : string.Empty)
                        : string.Empty));
                sb.Append(string.Format("{0}",
                    StateIsRequired == true && lblStateRequired.Visibility == Visibility.Visible
                        ? (FormValidator.IsDropdownSelected(ComboState, lbl, "Identification State")
                            ? ",Identification State"
                            : string.Empty)
                        : string.Empty));
                sb.Append(string.Format("{0}",
                    NationalityIsRequired == true
                        ? (FormValidator.IsDropdownSelected(ComboNationality, lbl, "Identification Nationality")
                            ? ",Identification Nationality"
                            : string.Empty)
                        : string.Empty));
                sb.Append(string.Format("{0}",
                    GenderIsRequired == true
                        ? (FormValidator.IsDropdownSelected(GenderComboBox, lbl, "Identification Gender")
                            ? ",Identification Gender"
                            : string.Empty)
                        : string.Empty));
            }

            var _out = sb.ToString();
            return _out;

        }

        public string ValidateForExpiredDate()
        {
            var sb = new StringBuilder();
            var lbl = new Label();
            if (Convert.ToString(lblhidnvalue.Content) != "delete")
            {
                // Validation Permission
                long IdentificationTypeMasterID = 0;
                if (IdentificationList.ContainsKey(Convert.ToInt64(TypeComboBox.SelectedValue)))
                {
                    IdentificationTypeMasterID = IdentificationList[Convert.ToInt64(TypeComboBox.SelectedValue)];
                }
                GetIdentificationRequiredField(IdentificationTypeMasterID);
                IdentificationCriteria criteria = App.IdentificationCriteria;
                bool ExpiredateIsRequired = criteria.ExpirationDateRequired;

                if (!criteria.ExpirationDateVisible)
                {
                    if (!string.IsNullOrEmpty(txtExpiryDate.Text) && Convert.ToDateTime(txtExpiryDate.Text) < DateTime.Today)
                        sb.Append(string.Format("{0}", ",ID Expired"));
                }
            }

            var _out = sb.ToString();
            return _out;
        }

        #region Validate Identification Control Border Color
        public void ValidateControlsToRed()
        {
            if (string.IsNullOrEmpty(txtIDNumber.Text) && lblIDRequired.Visibility == Visibility.Visible)
            {
                txtIDNumber.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtIDNumber.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (string.IsNullOrEmpty(txtDOBDate.Text) && lblDOBRequired.Visibility == Visibility.Visible)
            {
                txtDOBDate.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtDOBDate.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (TypeComboBox.SelectedIndex == 0 && lblTypeRequired.Visibility == Visibility.Visible)
            {
                TypeComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                TypeComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (CountryComboBox.SelectedIndex == 0 && lblCountryRequired.Visibility == Visibility.Visible)
            {
                CountryComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                CountryComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (ComboState.SelectedIndex == 0 && lblStateRequired.Visibility == Visibility.Visible)
            {
                ComboState.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                ComboState.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (ComboNationality.SelectedIndex == 0 && lblNationalityRequired.Visibility == Visibility.Visible)
            {
                ComboNationality.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                ComboNationality.BorderBrush = System.Windows.Media.Brushes.Gray;
            }
            if (GenderComboBox.SelectedIndex == 0 && lblGenderRequired.Visibility == Visibility.Visible)
            {
                GenderComboBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                GenderComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            }

            if (string.IsNullOrEmpty(txtExpiryDate.Text) && lblExpiryRequired.Visibility == Visibility.Visible)
            {
                txtExpiryDate.BorderBrush = System.Windows.Media.Brushes.Red;
            }
            else
            {
                txtExpiryDate.BorderBrush = System.Windows.Media.Brushes.Gray;
            }

            if (!string.IsNullOrEmpty(txtExpiryDate.Text))
            {
                if (Convert.ToDateTime(txtExpiryDate.Text) < DateTime.Today)
                {
                    lblExpiryRequired.Visibility = Visibility.Visible;
                    lblExpiryRequired.Content = "ID Expired";
                    txtExpiryDate.BorderBrush = System.Windows.Media.Brushes.Red;
                }
            }
            else
            {
                lblExpiryRequired.Content = string.Empty;
                txtExpiryDate.BorderBrush = System.Windows.Media.Brushes.Gray;
            }

        }

        public void ResetControlsToGray()
        {
            txtIDNumber.BorderBrush = System.Windows.Media.Brushes.Gray;
            txtDOBDate.BorderBrush = System.Windows.Media.Brushes.Gray;
            TypeComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            CountryComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            ComboState.BorderBrush = System.Windows.Media.Brushes.Gray;
            ComboNationality.BorderBrush = System.Windows.Media.Brushes.Gray;
            GenderComboBox.BorderBrush = System.Windows.Media.Brushes.Gray;
            txtExpiryDate.BorderBrush = System.Windows.Media.Brushes.Gray;

        }
        #endregion

        public void RequiredLabelAndIsOptInPerferredVisiblity()
        {
            try
            {
                IdentificationCriteria criteria = App.IdentificationCriteria;
                bool IDNumberIsRequired = criteria.IDNumberRequired;
                bool DOBIsRequired = criteria.DOBRequired;
                bool ExpiredateIsRequired = criteria.ExpirationDateRequired;
                bool CountryIsRequired = criteria.CountryRequired;
                bool StateIsRequired = criteria.StateRequired;
                bool NationalityIsRequired = criteria.NationalityRequired;
                bool GenderIsRequired = criteria.GenderRequired;

                bool IDNumberIsVisibleNot = criteria.IDNumberVisible;
                bool DOBIsNotVisibleNot = criteria.DOBVisible;
                bool ExpiredateIsVisibleNot = criteria.ExpirationDateVisible;
                bool CountryIsVisibleNot = criteria.CountryVisible;
                bool StateIsVisibleNot = criteria.StateVisible;
                bool NationalityIsVisibleNot = criteria.NationalityVisible;
                bool GenderIsVisibleNot = criteria.GenderVisible;

                bool IsIdentificationRequired = App.EnrollmentTypeCriteriaList.EnrollmentTypeFieldList.FirstOrDefault(a => a.FieldName == "Identification").IsRequired;

                if (IDNumberIsVisibleNot)
                {
                    labelIDNumber.Visibility = Visibility.Collapsed;
                    txtIDNumber.Visibility = Visibility.Collapsed;
                    lblIDRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelIDNumber.Visibility = Visibility.Visible;
                    txtIDNumber.Visibility = Visibility.Visible;
                    lblIDRequired.Visibility = Visibility.Visible;
                }
                if (DOBIsNotVisibleNot)
                {
                    labelDOB.Visibility = Visibility.Collapsed;
                    txtDOBDate.Visibility = Visibility.Collapsed;
                    lblDOBRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelDOB.Visibility = Visibility.Visible;
                    txtDOBDate.Visibility = Visibility.Visible;
                    lblDOBRequired.Visibility = Visibility.Visible;
                }
                if (ExpiredateIsVisibleNot)
                {
                    labelExpiryDate.Visibility = Visibility.Collapsed;
                    txtExpiryDate.Visibility = Visibility.Collapsed;
                    lblExpiryRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelExpiryDate.Visibility = Visibility.Visible;
                    txtExpiryDate.Visibility = Visibility.Visible;
                    lblExpiryRequired.Visibility = Visibility.Visible;
                }
                if (CountryIsVisibleNot)
                {
                    labelCountry.Visibility = Visibility.Collapsed;
                    CountryComboBox.Visibility = Visibility.Collapsed;
                    lblCountryRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelCountry.Visibility = Visibility.Visible;
                    CountryComboBox.Visibility = Visibility.Visible;
                    lblCountryRequired.Visibility = Visibility.Visible;
                }
                if (StateIsVisibleNot)
                {
                    labelState.Visibility = Visibility.Collapsed;
                    ComboState.Visibility = Visibility.Collapsed;
                    lblStateRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelState.Visibility = Visibility.Visible;
                    ComboState.Visibility = Visibility.Visible;
                    lblStateRequired.Visibility = Visibility.Visible;
                }
                if (NationalityIsVisibleNot)
                {
                    labelNationality.Visibility = Visibility.Collapsed;
                    ComboNationality.Visibility = Visibility.Collapsed;
                    lblNationalityRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    labelNationality.Visibility = Visibility.Visible;
                    ComboNationality.Visibility = Visibility.Visible;
                    lblNationalityRequired.Visibility = Visibility.Visible;
                }

                if (GenderIsVisibleNot)
                {
                    GenderComboBox.Visibility = Visibility.Collapsed;
                    labelGender.Visibility = Visibility.Collapsed;
                    lblGenderRequired.Visibility = Visibility.Collapsed;
                }
                else
                {
                    GenderComboBox.Visibility = Visibility.Visible;
                    labelGender.Visibility = Visibility.Visible;
                    lblGenderRequired.Visibility = Visibility.Visible;
                }
                if (!IDNumberIsRequired)
                    lblIDRequired.Visibility = Visibility.Collapsed;
                else
                    lblIDRequired.Visibility = Visibility.Visible;
                if (!DOBIsRequired)
                    lblDOBRequired.Visibility = Visibility.Collapsed;
                else
                    lblDOBRequired.Visibility = Visibility.Visible;
                if (!ExpiredateIsRequired)
                    lblExpiryRequired.Visibility = Visibility.Collapsed;
                else
                    lblExpiryRequired.Visibility = Visibility.Visible;
                if (!CountryIsRequired)
                    lblCountryRequired.Visibility = Visibility.Collapsed;
                else
                    lblCountryRequired.Visibility = Visibility.Visible;
                if (!StateIsRequired)
                    lblStateRequired.Visibility = Visibility.Collapsed;
                else
                    lblStateRequired.Visibility = Visibility.Visible;
                if (!NationalityIsRequired)
                    lblNationalityRequired.Visibility = Visibility.Collapsed;
                else
                    lblNationalityRequired.Visibility = Visibility.Visible;
                if (!GenderIsRequired)
                    lblGenderRequired.Visibility = Visibility.Collapsed;
                else
                    lblGenderRequired.Visibility = Visibility.Visible;
                if (!IsIdentificationRequired)
                    lblTypeRequired.Visibility = Visibility.Collapsed;
                else
                    lblTypeRequired.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in RequiredLabelAndIsOptInPerferredVisiblity. -->" + ex.Message);
            }

        }

        public void BindIdentification(PlayerIdentification objIdentification)
        {
            try
            {

                string decryptionKey = ClientManager.EncryptionKey;
                string Originalvalue = EncryptionUtil.Decrypt(objIdentification.IDNumber, decryptionKey);
                BindIdentificationType(objIdentification.PropertyId);
                hdnPlayerIdentificationPrimaryID = objIdentification.ID;
                labelDelete.Tag = objIdentification.ID;
                TypeComboBox.SelectedValue = objIdentification.IdentificationTypeId.ToString();
                if (Convert.ToInt64(TypeComboBox.SelectedValue) != 0)
                {
                    long IdentificationTypeMasterID = 0;
                    if (IdentificationList.ContainsKey(Convert.ToInt64(TypeComboBox.SelectedValue)))
                    {
                        IdentificationTypeMasterID = IdentificationList[Convert.ToInt64(TypeComboBox.SelectedValue)];
                    }
                    GetIdentificationRequiredField(IdentificationTypeMasterID);
                    RequiredLabelAndIsOptInPerferredVisiblity();
                }
                txtIDNumber.Text = !string.IsNullOrEmpty(Originalvalue) ? Originalvalue.Trim().ToUpper() : Originalvalue;
                if (objIdentification.BirthDay != DateTime.MinValue)
                    txtDOBDate.Text = Convert.ToString(objIdentification.BirthDay);

                if (objIdentification.ExpireDate != DateTime.MinValue)
                    txtExpiryDate.Text = objIdentification.ExpireDate.ToString();
                BindCountry(null, objIdentification.CountryCodeId);
                CountryComboBox.SelectedValue = objIdentification.CountryCodeId.ToString();
                List<StateCodeList> lst = new List<StateCodeList>();
                lst = clientManager.GetStateCodeList(Convert.ToInt64(CountryComboBox.SelectedValue));
                if (lst.Count > 0)
                {
                    lst.Insert(0, new StateCodeList { StateCodeDesc = "-- Select One --" });
                    ComboState.ItemsSource = lst;
                    ComboState.DisplayMemberPath = "StateCodeDesc";
                    ComboState.SelectedValuePath = "StateCodeId";
                    IdentificationCriteria criteria = App.IdentificationCriteria;
                    bool StateIsRequired = criteria.StateRequired;
                    if (StateIsRequired)
                    {
                        lblStateRequired.Visibility = Visibility.Visible;
                    }
                }
                else
                {
                    ComboState.ItemsSource = null;
                    lblStateRequired.Visibility = Visibility.Collapsed;
                }
                ComboState.SelectedValue = objIdentification.StateCodeId.ToString();
                ComboNationality.SelectedValue = objIdentification.NationalityId.ToString();

                GenderComboBox.SelectedValue = objIdentification.Gender;
                ChkPrimary.IsChecked = objIdentification.Primary;

                if (ClientManager.EnrollmentMode == "edit")
                {
                    chkBad.Visibility = Visibility.Visible;
                    chkBad.IsChecked = objIdentification.Bad;
                }
                if (ClientManager.IDExpired == Convert.ToString(hdnPlayerIdentificationPrimaryID))
                {
                    txtExpiryDate.Focus();
                    ClientManager.IDExpired = "";
                    txtExpiryDate.BorderBrush = System.Windows.Media.Brushes.Red;
                }
                else
                {
                    txtExpiryDate.BorderBrush = System.Windows.Media.Brushes.Gray;
                }
                // txtSocialSecurity.Text = objIdentification.Status;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification Save -->" + ex.Message);
            }
        }

        public bool Save(long playerId)
        {
            bool result = false;
            long EnrollmentidentificationId = 0;
            try
            {
                if (Convert.ToString(lblhidnvalue.Content) != "delete")
                {
                    string encryptionKey = ClientManager.EncryptionKey;
                    string hexvalue = EncryptionUtil.Encrypt(!string.IsNullOrEmpty(txtIDNumber.Text) ? txtIDNumber.Text.Trim().ToUpper() : txtIDNumber.Text, encryptionKey);

                    PlayerIdentification playerIdentification = new PlayerIdentification();

                    playerIdentification.PlayerId = playerId;
                    playerIdentification.IdentificationTypeId = Convert.ToInt32(TypeComboBox.SelectedValue);
                    playerIdentification.IDNumber = hexvalue; // Convert.ToInt32(txtStreet.Text);
                    playerIdentification.BirthDay = txtDOBDate.Text == String.Empty ? DateTime.MinValue : Convert.ToDateTime(txtDOBDate.Text);
                    playerIdentification.ExpireDate = txtExpiryDate.Text == String.Empty ? DateTime.MinValue : Convert.ToDateTime(txtExpiryDate.Text);
                    playerIdentification.CountryCodeId = Convert.ToInt64(CountryComboBox.SelectedValue);


                    playerIdentification.StateCodeId = Convert.ToInt64(ComboState.SelectedValue);
                    playerIdentification.NationalityId = Convert.ToInt64(ComboNationality.SelectedValue);
                    playerIdentification.Gender = Convert.ToString(GenderComboBox.SelectedValue);
                    playerIdentification.Primary = Convert.ToBoolean(ChkPrimary.IsChecked);

                    //  playerIdentification.SSN = true;
                    playerIdentification.CreatedBy = App.UserName;
                    playerIdentification.CreatedDate = DateTime.Now;
                    playerIdentification.PropertyId = ClientManager.PropertyID;
                    playerIdentification.Source = ClientManager.Source;
                    playerIdentification.UserID = ClientManager.LogedInUser;
                    playerIdentification.AuthorizerID = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null;
                    playerIdentification.TransactionDate = DateTime.Now;

                    if (hdnPlayerIdentificationPrimaryID > 0)
                    {
                        playerIdentification.ID = hdnPlayerIdentificationPrimaryID;
                        playerIdentification.UpdatedBy = App.UserName;
                        playerIdentification.UpdatedDate = DateTime.Now;
                        playerIdentification.Bad = Convert.ToBoolean(chkBad.IsChecked);
                        EnrollmentidentificationId = clientManager.UpdateIdentification(playerIdentification);
                        if (EnrollmentidentificationId > 0)
                        {
                            ClientManager.EnrollmentidentificationId = EnrollmentidentificationId;
                            result = true;
                        }
                    }
                    else
                    {
                        if (Convert.ToInt64(TypeComboBox.SelectedIndex) > 0 && Convert.ToInt64(((IdentificationType)(TypeComboBox.Items[TypeComboBox.SelectedIndex])).IdentificationTypeID) > 0)
                        {
                            EnrollmentidentificationId = clientManager.InsertIdentification(playerIdentification);
                            if (EnrollmentidentificationId > 0)
                            {
                                ClientManager.EnrollmentidentificationId = EnrollmentidentificationId;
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification Save -->" + ex.Message);
            }
            return result;
        }

        private void CountryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCountry = (CountryCode)CountryComboBox.SelectedItem;
            
            List<StateCodeList> lst = new List<StateCodeList>();
            lst = clientManager.GetStateCodeList(Convert.ToInt64(CountryComboBox.SelectedValue));
            if (lst.Count > 0)
            {
                lst.Insert(0, new StateCodeList { StateCodeDesc = "-- Select One --" });
                ComboState.ItemsSource = lst;
                ComboState.DisplayMemberPath = "StateCodeDesc";
                ComboState.SelectedValuePath = "StateCodeId";
                ComboState.SelectedIndex = 0;
                IdentificationCriteria criteria = App.IdentificationCriteria;
                bool StateIsRequired = criteria.StateRequired || (selectedCountry != null && selectedCountry.CountryCodeName == USA) || (selectedCountry != null && selectedCountry.CountryCodeName == CAN);
                if (StateIsRequired)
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

        private void TypeComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            long IdentificationTypeMasterID = 0;
            if (IdentificationList.ContainsKey(Convert.ToInt64(TypeComboBox.SelectedValue)))
            {
                IdentificationTypeMasterID = IdentificationList[Convert.ToInt64(TypeComboBox.SelectedValue)];
            }

            GetIdentificationRequiredField(IdentificationTypeMasterID);
            RequiredLabelAndIsOptInPerferredVisiblity();
            txtExpiryDate.BorderBrush = System.Windows.Media.Brushes.DarkGray;
            ResetControlsToGray();
            lblExpiryRequired.Content = "Required";
            lblDOBRequired.Content = "Required";
            if (TypeComboBox.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(txtIDNumber.Text.Trim()))
            {
                txtIDNumber_LostFocus(null, null);
            }
        }

        public void GetIdentificationRequiredField(long SelectedValues)
        {
            try
            {
                IdentificationCriteria criteria = new IdentificationCriteria();
                if (SelectedValues > 0)
                {
                    List<IdentificationTypeField> lstIdentificationTypeField =
                        clientManager.GetIdentificationFields(SelectedValues);
                    foreach (var FieldItems in lstIdentificationTypeField)
                    {
                        if (FieldItems.FieldName == "ID Number")
                        {
                            criteria.IDNumberRequired = FieldItems.IsRequired;
                            criteria.IDNumberVisible = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "Date of Birth")
                        {
                            criteria.DOBRequired = FieldItems.IsRequired;
                            criteria.DOBVisible = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "Expiration Date")
                        {
                            criteria.ExpirationDateRequired = FieldItems.IsRequired;
                            criteria.ExpirationDateVisible = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "Country")
                        {
                            criteria.CountryRequired = FieldItems.IsRequired;
                            criteria.CountryVisible = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "State")
                        {
                            criteria.StateRequired = FieldItems.IsRequired;
                            criteria.StateVisible = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "Nationality")
                        {
                            criteria.NationalityRequired = FieldItems.IsRequired;
                            criteria.NationalityVisible = FieldItems.IsNotVisible;
                        }
                        else if (FieldItems.FieldName == "Gender")
                        {
                            criteria.GenderRequired = FieldItems.IsRequired;
                            criteria.GenderVisible = FieldItems.IsNotVisible;
                        }
                    }
                }
                App.IdentificationCriteria = criteria;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerIdentification TypeComboBox_OnSelectionChanged -->" + ex.Message);
            }
        }

        public void ResetControl()
        { labelDelete.Visibility = Visibility.Visible; }

        public void ResetAllControls()
        {
            TypeComboBox.SelectedIndex = 0;
            txtIDNumber.Text = string.Empty;
            txtDOBDate.Text = string.Empty;
            txtExpiryDate.Text = string.Empty;
            CountryComboBox.SelectedIndex = 0;
            ComboState.SelectedIndex = 0;
            ComboNationality.SelectedIndex = 0;
            GenderComboBox.SelectedIndex = 0;
        }
        private void labelDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete.", "Confirmation", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {
                long count = ClientManager.DelIdentityCount;
                string Tag = string.Empty;
                var tagvalue = ((Label)sender).Tag;
                if (tagvalue != null)
                {
                    Tag = tagvalue.ToString();
                    PlayerIdentification ide = new PlayerIdentification();
                    ide.ID = Convert.ToInt64(Tag);
                    ide.PropertyId = ClientManager.PropertyID;
                    ide.Source = ClientManager.Source;
                    ide.UserID = ClientManager.LogedInUser;
                    ide.AuthorizerID = (ClientManager.objPlayerSearch.HasDAPPlan) ? (string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser) : null;
                    ide.TransactionDate = DateTime.Now;
                    clientManager.DeleteIdentification(ide);
                }
                if (ClientManager.EnrollmentMode == "edit")
                {
                    if (ClientManager.DelIdentityCount <= 1)
                    {
                        ResetAllControls();
                    }
                    else
                    {
                        lblhidnvalue.Content = "delete";
                        this.Visibility = Visibility.Collapsed;
                    }
                    count = count - 1;
                    ClientManager.DelIdentityCount = count;
                }
                else
                {
                    lblhidnvalue.Content = "delete";
                    this.Visibility = Visibility.Collapsed;
                }
            }
            //var UserControlName=((uctlEnrollPlayer)(sender.ToString())
            //((uctlEnrollPlayer)((Grid)this.Parent).Parent).DeleteControls(Tag, 0, 0);
        }

        private void TxtDOBDate_OnCalendarClosed(object sender, RoutedEventArgs e)
        {
            TxtBirthDateEditorFocus();
        }
        private void TxtBirthDateEditorFocus()
        {
            IdentificationCriteria criteria = App.IdentificationCriteria;
            bool DOBIsRequired = criteria.DOBRequired;
            var lbl = new Label();
            int MinimumAge;
            if (App.OtherCriteria.ExceptionCount > 0)
            {
                if (App.OtherCriteria.enrollmentException != null && App.OtherCriteria.enrollmentException.Any(x => x.PropertyID == Convert.ToInt64(ClientManager.PropertyID)))
                {
                    MinimumAge = App.OtherCriteria.enrollmentException.FirstOrDefault(x => x.PropertyID == Convert.ToInt64(ClientManager.PropertyID)).Age;
                }
                else
                    MinimumAge = App.OtherCriteria.MinEnrollmentAge;
            }
            else
                MinimumAge = App.OtherCriteria.MinEnrollmentAge;
            int age = 0;
            if (!FormValidator.IsValidDateTime(txtDOBDate.Text, lbl, "Birth Date"))
            {
                age = GetDifferenceInYears(Convert.ToDateTime(txtDOBDate.Text), DateTime.Now);
                //age = DateTime.Now.Year - Convert.ToDateTime(txtDOBDate.Text).Year - (DateTime.Now.DayOfYear < Convert.ToDateTime(txtDOBDate.Text).DayOfYear ? 1 : 0);
                if (MinimumAge > age)
                {
                    lblDOBRequired.Visibility = Visibility.Visible;
                    lblDOBRequired.Content = "Under Age";
                }
                else
                {
                    if (DOBIsRequired)
                    {
                        lblDOBRequired.Visibility = Visibility.Visible;
                        lblDOBRequired.Content = "Required";
                    }
                    else
                        lblDOBRequired.Visibility = Visibility.Collapsed;
                }
            }

        }

        private void TxtExpiryDate_OnCalendarClosed(object sender, RoutedEventArgs e)
        {
            IdentificationCriteria criteria = App.IdentificationCriteria;
            bool ExpiredateIsRequired = criteria.ExpirationDateRequired;
            var lbl = new Label();
            if (!FormValidator.IsValidDateTime(txtExpiryDate.Text, lbl, "Expiry Date"))
            {
                if (Convert.ToDateTime(txtExpiryDate.Text) < DateTime.Today)
                {
                    lblExpiryRequired.Visibility = Visibility.Visible;
                    lblExpiryRequired.Content = "ID Expired";
                }
                else
                {
                    if (ExpiredateIsRequired)
                    {
                        lblExpiryRequired.Visibility = Visibility.Visible;
                        lblExpiryRequired.Content = "Required";
                    }
                    else
                        lblExpiryRequired.Visibility = Visibility.Collapsed;
                }
            }
        }

        public PlayerIdentification GetIdentification()
        {
            PlayerIdentification identification = new PlayerIdentification();

            if (TypeComboBox.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(txtIDNumber.Text.Trim()))
            {
                identification.IdentificationTypeId = Convert.ToInt32(TypeComboBox.SelectedValue); ;
                identification.IDNumber = !string.IsNullOrEmpty(txtIDNumber.Text) ? txtIDNumber.Text.Trim().ToUpper() : txtIDNumber.Text;
            }

            return identification;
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

        private void txtIDNumber_LostFocus(object sender, RoutedEventArgs e)
        {
            if (TypeComboBox.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(txtIDNumber.Text.Trim()))
            {
                var home1 = (uctlEnrollPlayer)GetDescendantFromName(App.Current.MainWindow, "uctlEnrollCtrl");
                home1.txtBox_LostFocus(null, null);
            }
        }
    }
}
