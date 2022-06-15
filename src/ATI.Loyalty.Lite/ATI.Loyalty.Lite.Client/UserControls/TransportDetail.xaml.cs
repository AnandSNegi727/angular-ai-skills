using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ATI.Loyalty.Lite.Entity;


namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for TransportDetail.xaml
    /// </summary>
    public partial class TransportDetail : UserControl
    {
        public TransportDetail()
        {
            InitializeComponent();
        }

        public void BindGuest(Tour objlist)
        {
            lblScheduleName.Content = objlist.ScheduleName;
            lblArrivalDate.Content = objlist.StartDate.ToString();
            lblDepartureDate.Content = objlist.EndDate.ToString();
            lblConfirmationNumber.Content = objlist.ConfirmationNumber.ToString();
            lblOperator.Content = objlist.OperatorName;
            lblCarrier.Content = objlist.CarrierName;
            lblOffer.Content = objlist.FirstOfferName;
        }

    }
}
