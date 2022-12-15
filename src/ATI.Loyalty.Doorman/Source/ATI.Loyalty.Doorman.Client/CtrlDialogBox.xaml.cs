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
using ATI.Loyalty.Doorman.Client.ViewModel;
using ATI.Loyalty.Doorman.Common.Enums;

namespace ATI.Loyalty.Doorman.Client
{
    public delegate void CloseDialogBox();

    /// <summary>
    /// Interaction logic for CtrlDialogBox.xaml
    /// </summary>
    public partial class CtrlDialogBox : UserControl
    {
        public event CloseDialogBox OnDialogClose;        
        private System.Windows.Threading.DispatcherTimer tmr = null;        
        public CtrlDialogBox()
        {
            tmr = new System.Windows.Threading.DispatcherTimer();
            tmr.Tick += new EventHandler(Tmr_Tick);
            tmr.Interval = new TimeSpan(0, 0, 2);

            InitializeComponent();
        }

        ~CtrlDialogBox()
        {
            tmr.Tick -= new EventHandler(Tmr_Tick);
        }

        public string Message
        {
            set
            {
                // Start automatic timer
                tripInfoOverRideScreen.Visibility = Visibility.Hidden;
                BdrDenialMessage.Visibility = Visibility.Collapsed;
                gridPlayerInfo.Visibility = Visibility.Hidden;
                tmr.Start();
                Close.Focus();
                TxtMessage.Text = (value ?? string.Empty).ToUpper();
            }
        }

        public void ShowTripInfo(DoormanAccess doormanData, string MessageText)
        {
            TxtMessage.Text = MessageText.ToUpper();
            lblDenialMessage.Text = string.Empty;
            BdrDenialMessage.Visibility = Visibility.Collapsed;
            Close.Focus();
            if (doormanData.DenialReasonCode == DenialReasonCode.DNQ)
            {
                tripInfoOverRideScreen.Visibility = Visibility.Visible;
                gridPlayerInfo.Visibility = Visibility.Visible;
                tripInfoOverRideScreen.Show(doormanData);
                gridPlayerInfo.DataContext = doormanData;
                if (!string.IsNullOrEmpty(doormanData.DenialReason))
                {
                    BdrDenialMessage.Visibility = Visibility.Visible;
                    lblDenialMessage.Text = doormanData.DenialReason;
                }
            }
            else
            {
                tmr.Start();
                tripInfoOverRideScreen.Visibility = Visibility.Hidden;
                gridPlayerInfo.Visibility = Visibility.Hidden;
            }
        }

        private void Tmr_Tick(object sender, EventArgs e)
        {
            tmr.Stop();
            if (this.Visibility == Visibility.Visible)
            {
                Close_GotTouchCapture(sender, null);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = System.Windows.Visibility.Collapsed;

            tmr.Stop();
            if (OnDialogClose != null)
            {
                OnDialogClose();
            }
        }

        private void Close_GotTouchCapture(object sender, TouchEventArgs e)
        {   
            this.Visibility = System.Windows.Visibility.Collapsed;

            tmr.Stop();
            if (OnDialogClose != null)
            {
                OnDialogClose();
            }
        }
    }
}
