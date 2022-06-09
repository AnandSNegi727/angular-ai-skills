using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System.IO;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerHostDetail.xaml
    /// </summary>
    public partial class uctlPlayerHostDetail : UserControl
    {
        #region private variables
        private ClientManager clientManager = null; 
        #endregion

        #region Constructor
        public uctlPlayerHostDetail()
        {
            InitializeComponent();
            clientManager = new ClientManager();

            DialogTitleLabel.Text = string.Format("Host for {0} {1} - {2}",
                ClientManager.objPlayerSearch.FirstName, ClientManager.objPlayerSearch.LastName, ClientManager.objPlayerSearch.UniversalPlayerId);

        } 
        #endregion

        #region Control and Form events

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
                UIHelper.RemoveComponent(this.Parent);
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerHostDetail CloseButton_Click");
            }
        }
        
        private void uctlPlayerHostDetail_Loaded(object sender, RoutedEventArgs e)
        {
            this.Dispatcher.Invoke(new System.Windows.Forms.MethodInvoker(delegate()
            {
                try
                {
                    PlayerHostDetail detail = clientManager.GetPlayerHostDetailById(App.HostId);
                    TxtFirstName.Text = detail.PlayerHost.HostFirstName;
                    TxtMiddleName.Text = detail.MiddleName;
                    TxtLastName.Text = detail.LastName;
                    TxtHostType.Text = detail.PlayerHost.HostType;
                    TxtDescription.Text = detail.Description;

                    TxtUrl.Text = detail.Url;
                    TxtMobileTelePhoneNumber.Text = detail.MobileNumber;
                    TxtOfficeTelePhoneNumber.Text = detail.OfficeTelephoneNumber;
                    TxtExtension.Text = detail.Extension;
                    TxtEmail.Text = detail.Email;

                    if (detail.Photo != null)
                    {
                        BitmapImage img = new BitmapImage();
                        img.BeginInit();
                        img.StreamSource = new MemoryStream(detail.Photo);
                        img.EndInit();

                        ImgHost.Source = img;

                        ImgHost.Visibility = Visibility.Visible;
                        DefaultImage.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        ImgHost.Source = null;
                        ImgHost.Visibility = Visibility.Collapsed;
                        DefaultImage.Visibility = Visibility.Visible;
                    }
                }
                catch
                {
                    ImgHost.Source = null;
                    ImgHost.Visibility = Visibility.Collapsed;
                    DefaultImage.Visibility = Visibility.Visible;

                    ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerHostDetail uctlPlayerHostDetail_Loaded");
                }
            }));

        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = System.Windows.Visibility.Hidden;
        } 

        #endregion
    }
}
