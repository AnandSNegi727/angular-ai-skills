using ATI.Loyalty.Lite.Client.Manager;
using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Common.CardReader.Interface;
using ATI.Loyalty.Common.CardReader;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Common.CardReader.Factory;
using ATI.Loyalty.Common.CardReader.Serial;
using ATI.Loyalty.Common.CardReader.Parser;
using ATI.Loyalty.Lite.Client.Utilities;
using System.Windows.Media;
using System.Data;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlLinkEncoreAccount_Popup.xaml
    /// </summary>
    public partial class uctlLinkEncoreAccount_Popup : UserControl
    {
        private ICardReader icrReader;
        private delegate void HandleCardSwipeDelegate(CardTrackParsedEventArgs cardId);
        private HandleCardSwipeDelegate _handleCardSwipe;
        ClientManager clientmgr = new ClientManager();

        public uctlLinkEncoreAccount_Popup()
        {
            InitializeComponent();
            _handleCardSwipe = new HandleCardSwipeDelegate(HandleCardSwipe);
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            txtCardSwipeInput.Focus();
            CardReaderFactory crFactory = new CardReaderFactory();

            if (CardSwipeConfig.SwipeMode == 0)
            {
                SerialConnectionProperties serialConnectionProp = new SerialConnectionProperties();
                serialConnectionProp.ComPort = CardSwipeConfig.ComPort;
                icrReader = crFactory.Create(serialConnectionProp);
            }
            else if (CardSwipeConfig.SwipeMode == 1)
            {
                txtCardSwipeInput.IsEnabled = true;
                icrReader = crFactory.Create(txtCardSwipeInput);
            }

            icrReader.CardSwiped += new CardSwipedHandler(this.CardSwipedDelegate);

            try
            {
                if (icrReader != null)
                {
                    icrReader.Connect();
                    icrReader.Enabled = true;
                }
            }
            catch
            {
                icrReader = null;
                SwipeCardMessage.Text = "Unable to initialize card reader";
            }
            txtCardSwipeInput.CaretBrush = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
        }

        private void CardSwipedDelegate(object sender, CardTrackParsedEventArgs e)
        {
            this.Dispatcher.Invoke(_handleCardSwipe, e);
        }

        private void HandleCardSwipe(CardTrackParsedEventArgs e)
        {
            if (CardSwipeConfig.TrackNumber == 2)
            {
                if (e.CardTrack == CardTrack.TrackTwo)
                {
                    ClientManager.CardID = txtCardSwipeInput.Text;
                    ClientManager.IsConfirmEncoreID = false;
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkEncoreAccount_Popup CloseButton_Click");
            }
        }

  
        public void InsertEncoreCard()
        {
            long retCardTrack = clientmgr.InsertCardTrackData(ClientManager.CardID, ClientManager.AccountDetails.PlayerId, ClientManager.LogedInUser);

            var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
            home.DashBoardLoading(ClientManager.objPlayerSearch);
            ClientManager.IsConfirmEncoreID = false;
            this.Visibility = Visibility.Hidden;
            SwipeCardMessage.Text = string.Empty;
            ClientManager.CardID = string.Empty;
            ClientManager.EncoreID = string.Empty;
        }
        public static FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            if (count < 1)
                return null;

            FrameworkElement fe;

            for (int i = 0; i < count; i++)
            {
                fe = VisualTreeHelper.GetChild(parent, i) as FrameworkElement;
                if (fe != null)
                {
                    if (fe.Name == name)
                        return fe;

                    fe = GetDescendantFromName(fe, name);
                    if (fe != null)
                        return fe;
                }
            }

            return null;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;


            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlLinkEncoreAccount_Popup CloseButton_Click");
            }
        }

        private void UserControl_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            txtCardSwipeInput.Focusable = true;
            txtCardSwipeInput.Focus();
        }
    }
}
