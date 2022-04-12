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

namespace BalanceLookupWidget.UserConrols
{
    public delegate void OnScreenKeyboardEventHandler(object sender, RoutedEventArgs e);

    /// <summary>
    /// Interaction logic for KeyBoard.xaml
    /// </summary>
    public partial class KeyBoard : UserControl
    {
        public event OnScreenKeyboardEventHandler OnScreenKeyboardPressed;
        public event OnScreenKeyboardEventHandler OnScreenAlphaKeyboardPressed;
        public event OnScreenKeyboardEventHandler OnScreenKeyboardClearButtonPressed;
        string[] corp = new string[8];
        public KeyBoard()
        {
            InitializeComponent();
            //InitilizeButtons();
            //To add Dynamic buttons
            /*GenerateButton(1, "X", "X", SpanelDynamic);
            GenerateButton(1, "Y", "Y", SpanelDynamic);
            GenerateButton(1, "Z", "Z", SpanelDynamic);*/

        }

        public void GenerateButton(int tabindex,string tag,string content,StackPanel parent)
        {            
            Button btn = new Button();
            Style style = Application.Current.Resources["NumericButtons"] as Style;
            btn.Style = style;

            btn.Tag = tag;
            btn.TabIndex = tabindex;           

            btn.Content = content;
            parent.Children.Add(btn);

            btn.Click += new RoutedEventHandler(btnNumber_Click);
        }
       
        /// <summary>
        /// Handle Numeric buttons event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnNumber_Click(object sender, RoutedEventArgs e)
        {
            OnScreenKeyboardPressed(sender, e);
        }

        /// <summary>
        /// Handle Alphabatic buttons event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAlpha_Click(object sender, RoutedEventArgs e)
        {
            OnScreenAlphaKeyboardPressed(sender, e);
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            OnScreenKeyboardClearButtonPressed(sender, e);
        }

        /// <summary>
        /// Initialize button text and tag
        /// </summary>
        //private void InitilizeButtons()
        //{
        //    for (int i = 0; i < 8; i++)
        //    {
        //        if (i < 8 - Properties.Settings.Default.CorpCode.Count)
        //            corp[i] = "";
        //        else
        //            corp[i] = Properties.Settings.Default.CorpCode[i + Properties.Settings.Default.CorpCode.Count - 8];
        //    }
        //    btnA.Visibility = corp[7] == "" ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
        //    btnB.Visibility = corp[6] == "" ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
        //    btnC.Visibility = corp[5] == "" ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
        //    btnD.Visibility = corp[4] == "" ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
        //    btnE.Visibility = corp[3] == "" ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
        //    btnF.Visibility = corp[2] == "" ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
        //    btnG.Visibility = corp[1] == "" ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
        //    btnH.Visibility = corp[0] == "" ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;

        //    btnA.Content = corp[7];
        //    btnA.Tag = corp[7];
        //    btnB.Content = corp[6];
        //    btnB.Tag = corp[6];
        //    btnC.Content = corp[5];
        //    btnC.Tag = corp[5];
        //    btnD.Content = corp[4];
        //    btnD.Tag = corp[4];
        //    btnE.Content = corp[3];
        //    btnE.Tag = corp[3];
        //    btnF.Content = corp[2];
        //    btnF.Tag = corp[2];
        //    btnG.Content = corp[1];
        //    btnG.Tag = corp[1];
        //    btnH.Content = corp[0];
        //    btnH.Tag = corp[0];
        //}

    }
}
