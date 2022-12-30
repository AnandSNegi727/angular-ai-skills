using System.Windows;

namespace BulkCardPrintCardPrint
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            App.mainWindow = this;
            InitializeComponent();
            //this.Topmost = true;                
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //Load Data
            App.LoadData();
        }
    }
}
