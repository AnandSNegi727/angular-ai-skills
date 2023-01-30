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

namespace ATI.Loyalty.Doorman.Client
{
    /// <summary>
    /// Interaction logic for CtrlProcessing.xaml
    /// </summary>
    public partial class CtrlProcessing : UserControl
    {
        public CtrlProcessing()
        {
            InitializeComponent();
        }

        public string Message
        {
            set
            {
                TxtMessage.Text = value;
            }
        }
    }
}
