using System;
using System.Windows;
using Lookup.Logging;

namespace Lookup
{
    /// <summary>
    /// Interaction logic for Notification.xaml
    /// </summary>
    public partial class Notification : Window
    {
        public delegate void DataChangedEventHandler(object sender, EventArgs e);

        public event DataChangedEventHandler DataChanged;

        public event DataChangedEventHandler DataNotChanged;

        public Notification()
        {
            InitializeComponent();
        }

        public void SetMessge(string ResponseCode, string message, string OfferName, string PlayerName, string PlayerId, DateTime StartDate, DateTime EndDate, String RedeemDateTime)
        {
            lblOfferName.Visibility = Visibility.Hidden;
            lblPlayerName.Visibility = Visibility.Hidden;
            lblPlayerID.Visibility = Visibility.Hidden;
            lblLocation.Visibility = Visibility.Hidden;
            lblRedeemDatetime.Visibility = Visibility.Hidden;
            lblRed.Visibility = Visibility.Hidden;
            lblLoc.Visibility = Visibility.Hidden;
            lblPlr.Visibility = Visibility.Hidden;
            lblfor.Visibility = Visibility.Hidden;
            lblStrDate.Visibility = Visibility.Hidden;
            lblStartDate.Visibility = Visibility.Hidden;
            lblEnDate.Visibility = Visibility.Hidden;
            lblEndDate.Visibility = Visibility.Hidden;

            lblLongText.Text = message;

            if (ResponseCode == "1" || ResponseCode == "2")
            {
                lblOfferName.Visibility = Visibility.Visible;
                lblPlayerName.Visibility = Visibility.Visible;
                lblPlayerID.Visibility = Visibility.Visible;
                lblLocation.Visibility = Visibility.Visible;
                lblRedeemDatetime.Visibility = Visibility.Visible;
                lblRed.Visibility = Visibility.Visible;
                lblLoc.Visibility = Visibility.Visible;
                lblPlr.Visibility = Visibility.Visible;
                lblfor.Visibility = Visibility.Visible;
                lblStrDate.Visibility = Visibility.Visible;
                lblStartDate.Visibility = Visibility.Visible;
                lblEnDate.Visibility = Visibility.Visible;
                lblEndDate.Visibility = Visibility.Visible;

                lblOfferLongText.Text = OfferName;
                lblPlayerLongText.Text = PlayerName;
                lblPlayerIDLong.Text = PlayerId;
                lblLocationLong.Text = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["RequestorID"]);
                lblRedeemDatetimeLong.Text = RedeemDateTime.ToString();
                lblStartLong.Text = StartDate.ToShortDateString();
                lblEndLong.Text = EndDate.ToShortDateString();
            }
        }

        public void ShowCancel()
        {
            btnCancel.Visibility = Visibility.Visible;
        }

        private void Btnok_OnClick(object sender, RoutedEventArgs e)
        {
            lblLongText.Text = string.Empty;
            DataChangedEventHandler handler = DataChanged;

            if (handler != null)
            {
                handler(this, new EventArgs());
            }
            this.Close();
        }

        private void Notification_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                this.DragMove();
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            lblLongText.Text = string.Empty;
            DataChangedEventHandler handler = DataNotChanged;

            if (handler != null)
            {
                handler(this, new EventArgs());
            }
            this.Close();
        }
    }
}
