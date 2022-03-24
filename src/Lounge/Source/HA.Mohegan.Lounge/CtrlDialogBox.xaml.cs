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

namespace HA.HALo.Lounge.Client
{
    public delegate void CloseDialogBox();

    /// <summary>
    /// Interaction logic for CtrlDialogBox.xaml
    /// </summary>
    public partial class CtrlDialogBox : UserControl
    {
        public event CloseDialogBox OnDialogClose;
        public event CloseDialogBox OnOverride;
        private System.Windows.Threading.DispatcherTimer tmr = null;

        public CtrlDialogBox()
        {
            tmr = new System.Windows.Threading.DispatcherTimer();
            tmr.Tick += new EventHandler(Tmr_Tick);
            tmr.Interval = new TimeSpan(0, 0, 15);

            InitializeComponent();
        }

        public Visibility IsOverRideVisible
        {
            set
            {
                StkOverride.Visibility = value;
            }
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
                tmr.Start();
                Close.Focus();
                TxtMessage.Text = value;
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
            IsOverRideVisible = System.Windows.Visibility.Collapsed;
            this.Visibility = System.Windows.Visibility.Collapsed;

            tmr.Stop();
            if (OnDialogClose != null)
            {
                OnDialogClose();
            }
        }

        private void Close_GotTouchCapture(object sender, TouchEventArgs e)
        {
            IsOverRideVisible = System.Windows.Visibility.Collapsed;
            this.Visibility = System.Windows.Visibility.Collapsed;

            tmr.Stop();
            if (OnDialogClose != null)
            {
                OnDialogClose();
            }
        }

        private void Override_Click(object sender, RoutedEventArgs e)
        {
            IsOverRideVisible = System.Windows.Visibility.Collapsed;
            this.Visibility = System.Windows.Visibility.Collapsed;

            tmr.Stop();
            if (OnOverride != null)
            {
                OnOverride();
            }
        }
    }
}
