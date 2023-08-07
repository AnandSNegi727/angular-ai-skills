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
    /// Interaction logic for InputOrange.xaml
    /// </summary>
    public partial class InputOrange : UserControl
    {
        public InputOrange()
        {
            InitializeComponent();
        }

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Text.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(InputOrange), new PropertyMetadata(null, new PropertyChangedCallback(OnTextChanged)));

        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((InputOrange)d).OnTextChanged(e);
        }

        protected virtual void OnTextChanged(DependencyPropertyChangedEventArgs e)
        {
            txtValue.Text = Text;
        }



        public Brush TextForeGround
        {
            get { return (Brush)GetValue(TextForeGroundProperty); }
            set { SetValue(TextForeGroundProperty, value); }
        }

        // Using a DependencyProperty as the backing store for TextForeGround.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TextForeGroundProperty =
            DependencyProperty.Register("TextForeGround", typeof(Brush), typeof(InputOrange), new PropertyMetadata(null, new PropertyChangedCallback(OnTextForegroundChanged)));

        private static void OnTextForegroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((InputOrange)d).OnTextForegroundChanged(e);
        }

        protected virtual void OnTextForegroundChanged(DependencyPropertyChangedEventArgs e)
        {
            txtValue.Foreground = TextForeGround;
        }


    }
}
