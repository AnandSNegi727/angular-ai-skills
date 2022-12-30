using BulkCardPrintCardPrint.Common;
using BulkCardPrintCardPrint.DAL;
using BulkCardPrintCardPrint.Entities;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Linq;

namespace BulkCardPrintCardPrint.Controls
{
    /// <summary>
    /// Interaction logic for uctlConfig.xaml
    /// </summary>
    public partial class uctlConfig : UserControl
    {
        ConfigInfo configInfo = new ConfigInfo();
        
        public uctlConfig()
        {

            InitializeComponent();
            SpPanel.Visibility = App.IsSpyderOn ? Visibility.Visible : Visibility.Hidden;

            BindState();
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }
            else
            {
                ResetAll();
            }
            _EvaluatePermissions();
        }

        private void _EvaluatePermissions()
        {
            if (!App.Permissions.Contains("CARDPRINTADMINUPDATE"))
            {
                stpnlActionBar.Visibility = Visibility.Collapsed;
            }
            else
            {
                stpnlActionBar.Visibility = Visibility.Visible;
            }
        }

        private void BindState()
        {
            StateComboBox.ItemsSource = StateDAL.Get();
            StateComboBox.SelectedValuePath = "StateCodeId";
            StateComboBox.DisplayMemberPath = "StateCode";
        }
        private void ResetAll()
        {
            App.ConfigValues = App.PrintBatch.ConfigInfo = ConfigDAL.Get("CARDBATCH_CONFIG");
            FirstNameTextBox.Text = App.ConfigValues.FirstName;
            LastNameTextBox.Text = App.ConfigValues.LastName;
            AddressTextBox.Text = App.ConfigValues.Address;
            CityTextBox.Text = App.ConfigValues.City;
            if (App.ConfigValues.State != string.Empty)
                StateComboBox.SelectedValue = App.ConfigValues.State;
            ZipCodeTextBox.Text = App.ConfigValues.ZipCode;
            TxtDob.Text = Convert.ToDateTime(App.ConfigValues.DOB).ToShortDateString();
            SpyderUrlTextBox.Text = App.ConfigValues.SpyderURL;
            DefaultToPrintTextBox.Text = Convert.ToString(App.ConfigValues.DefaultNumberToPrint);
            MaxToPrintTextBox.Text = Convert.ToString(App.ConfigValues.MaxCards);
        }
        private string _invalidMessage = null;
        private bool _Validate()
        {
            //Fields all filled out           

            if (String.IsNullOrWhiteSpace(AddressTextBox.Text))
            {
                _invalidMessage = "Address required";
                return false;
            }

            if (String.IsNullOrWhiteSpace(CityTextBox.Text))
            {
                _invalidMessage = "City required";
                return false;
            }

            if (String.IsNullOrWhiteSpace(StateComboBox.Text))
            {
                _invalidMessage = "State required";
                return false;
            }

            if (String.IsNullOrWhiteSpace(ZipCodeTextBox.Text))
            {
                _invalidMessage = "ZipCode required";
                return false;
            }

            if (App.IsSpyderOn && String.IsNullOrWhiteSpace(SpyderUrlTextBox.Text))
            {
                _invalidMessage = "Spyder URL required";
                return false;
            }

            if (Convert.ToInt32(DefaultToPrintTextBox.Text) == 0)
            {
                _invalidMessage = "Batch default number of card to print must have at least one card.";
                return false;
            }

            if (Convert.ToInt32(DefaultToPrintTextBox.Text) <= 0)
            {
                _invalidMessage = "Batch default number of card to print must have at least one card.";
                return false;
            }

            if (Convert.ToInt32(MaxToPrintTextBox.Text) == 0)
            {
                _invalidMessage = "Batch max number of card to print must have at least one card.";
                return false;
            }

            if (Convert.ToInt32(MaxToPrintTextBox.Text) <= 0)
            {
                _invalidMessage = "Batch max number of card to print must have at least one card.";
                return false;
            }

            //Temp cards does not exceed maximum for batch.
            if (Convert.ToInt32(DefaultToPrintTextBox.Text) > Convert.ToInt32(MaxToPrintTextBox.Text))
            {
                _invalidMessage = String.Format("Batch default print size must not exceeed {0}.", Convert.ToInt32(MaxToPrintTextBox.Text));
                return false;
            }
            return true;
        }


        public EnrollmentOtherCriteria GetOtherCriteria()
        {
            EnrollmentOtherCriteria otherCriteria = ConfigDAL.GetOtherCriteria();
            if (otherCriteria.ExceptionCount > 0)
                otherCriteria.enrollmentException = ConfigDAL.GetEnrollmentException();
            return otherCriteria;
        }

        private void Savebutton_Click(object sender, RoutedEventArgs e)
        {
            App.ConfigValues.Address = AddressTextBox.Text;
            App.ConfigValues.City = CityTextBox.Text;
            App.ConfigValues.State = Convert.ToString(StateComboBox.SelectedValue);
            App.ConfigValues.ZipCode = ZipCodeTextBox.Text;
            App.ConfigValues.SpyderURL = SpyderUrlTextBox.Text;
            App.ConfigValues.DefaultNumberToPrint = Convert.ToInt32(DefaultToPrintTextBox.Text);
            App.ConfigValues.MaxCards = Convert.ToInt32(MaxToPrintTextBox.Text);

            if (!_Validate())
            {
                ControlRedirect.ShowMessage(_invalidMessage);
                return;
            }
            if (!ConfigDAL.Save(App.ConfigValues))
            {
                ControlRedirect.ShowMessage("Error saving configuration");
            }
            else
            {
                App.ConfigValues = App.PrintBatch.ConfigInfo = ConfigDAL.Get("CARDBATCH_CONFIG");
                ControlRedirect.ShowMessage("Configuration saved successfully");
            }
        }

        private void Cancelbutton_Click(object sender, RoutedEventArgs e)
        {
            ResetAll();
        }
    }
}
