using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Lite.Entity;


namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlContactVerification.xaml
    /// </summary>
    public partial class uctlContactVerification : UserControl
    {
        public uctlContactVerification()
        {
            InitializeComponent();
            DialogTitleLabel.Text = "CONTACT VERIFICATION";
            BindContactVerificationGrid();
        }

        private void BindContactVerificationGrid()
        {   
            //TODO -- These values are to be modified and fetched dynamically post Nuget update of Common Data
            StringBuilder currentAdd = new StringBuilder();
            currentAdd.Append("Address1 - 13a Narabang Way,").AppendLine();
            currentAdd.Append("Address2 - Street 2,").AppendLine();
            currentAdd.Append("City - Texas").AppendLine();

            StringBuilder suggestedAdd = new StringBuilder();
            suggestedAdd.Append("Address1 - 13A Narbang Way,").AppendLine();
            suggestedAdd.Append("Address2 - Street 2,").AppendLine();
            suggestedAdd.Append("City - Texas").AppendLine();

            StringBuilder currentAdd2 = new StringBuilder();
            currentAdd2.Append("Address1 - Green View Fields,").AppendLine();
            currentAdd2.Append("Address2 - Line 356,").AppendLine();
            currentAdd2.Append("City - Alaska").AppendLine();

            StringBuilder suggestedAdd2 = new StringBuilder();
            suggestedAdd2.Append("Address1 - Green View Fields,").AppendLine();
            suggestedAdd2.Append("Address2 - Street Line 36,").AppendLine();
            suggestedAdd2.Append("City - Alaska").AppendLine();

            List<PlayerAddress> verifiedPlayerAddresses = new List<PlayerAddress>()
            {
                new PlayerAddress()
                    {
                        AddressType = "Home",
                        Address1 = currentAdd.ToString(),
                        Address2 = suggestedAdd.ToString(),
                        CreatedBy = "Address1 Corrected.",
                        Active = false
                    },
                new PlayerAddress()
                {
                        AddressType = "Work",
                        Address1 = currentAdd2.ToString(),
                        Address2 = suggestedAdd2.ToString(),
                        CreatedBy = "Address2 Corrected.",
                        Active = false
                }
            };
            ContactVerificationDataGrid.ItemsSource = verifiedPlayerAddresses;
        }

        private void OKandEnrollbutton_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}
