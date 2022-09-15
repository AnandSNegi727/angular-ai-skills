using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.IO;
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
using System.Windows.Threading;
using ATI.Loyalty.Lite.Client.Utilities;
using System.Configuration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlEnrollPlayer_PrintCard.xaml
    /// </summary>
    public partial class uctlEnrollPlayer_PrintCard : UserControl
    {
        ClientManager _clientManager = new ClientManager();
        public uctlEnrollPlayer_PrintCard()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (App.OtherCriteria.PromptDefault)
                {
                    txtCardPrint.Text = Convert.ToString(App.OtherCriteria.DefaultCount);
                }
                int maxActiveCards = App.OtherCriteria.MaxActiveCards;
                if (maxActiveCards == 0)
                    lblMaxNumberOfCard.Text = "No Limit.";
                else
                    lblMaxNumberOfCard.Text = String.Format("Maximum [{0}]", maxActiveCards);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in UserControl_Loaded uctlEnrollPlayer_PrintCard: " + ex.Message);
            }

        }
        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEnrollPlayer_PrintCard CloseButton_Click -->" + ex.Message);
            }
        }


        private void PrintPlayerCard(int count = 1)
        {
            try
            {
                Application.Current.Dispatcher.BeginInvoke(
                        DispatcherPriority.Background,
                        new Action(() =>
                        {
                            lblOK.Content = "Close";
                        }));

                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                proc.EnableRaisingEvents = false;
                proc.StartInfo.CreateNoWindow = true;
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.Arguments = "ATI.Loyalty.Assist:PRN[" + _clientManager.GetLoyaltyConnectionString() + "] [" + ClientManager.EnrollmentnewUniversalPlayerId.Trim() + "] [] [" + count + "] [" + App.UserName + "]";
                proc.StartInfo.FileName = ConfigurationManager.AppSettings[GlobalConstants.OasisLoyaltyAssistExecutablePath32BitKey] ?? string.Empty;
                if (!File.Exists(proc.StartInfo.FileName))
                {
                    proc.StartInfo.FileName = ConfigurationManager.AppSettings[GlobalConstants.OasisLoyaltyAssistExecutablePath64BitKey] ?? string.Empty;
                    if (!File.Exists(proc.StartInfo.FileName))
                    {
                        MessageBox.Show("Loyalty Assist not installed.");
                        return;
                    }
                }
                proc.Start();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  PrintPlayerCard -->" + ex.Message);
            }
        }

        private void lblOK_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                int maxActiveCards = App.OtherCriteria.MaxActiveCards;
                int currentVal = SafeDataUtil.SafeInt(txtCardPrint.Text);
                if (currentVal <= 0)
                {
                    MessageBox.Show("Please enter cardprint count greater than 0.");
                    return;
                }
                if (maxActiveCards  !=0 &&maxActiveCards < currentVal)
                {
                    MessageBox.Show(String.Format("Number of cards to be print can't be greater than {0}", maxActiveCards));
                    return;
                }

                if (_clientManager.ValidatePropertyConfig(ClientManager.PropertyID.ToString(), ClientManager.EnrollmentnewPlayerId, "PlayerEnrollPrinting"))
                {

                    List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();
                    lstPlayerTierInfo = _clientManager.GetPlayerTierInfo(ClientManager.EnrollmentnewUniversalPlayerId.Trim());
                    string fileName = "";
                    string filePath = "";
                    if (lstPlayerTierInfo.Count > 0)
                    {
                        fileName = lstPlayerTierInfo[0].TITLE + "_card.png";
                        string[] resources = GetResourceNames();
                        var iFound = resources.FirstOrDefault(i => i.ToUpper() == ("images/" + fileName).ToUpper());
                        if (iFound == null)
                        {
                            fileName = "defaultCard.png";
                        }
                        filePath = "pack://application:,,,/Images/" + fileName;
                    }
                    else
                    {
                        fileName = "defaultCard.png";
                        filePath = "pack://application:,,,/Images/" + fileName;
                    }

                    var image = new BitmapImage(new Uri(filePath));

                    PrintPlayerCard(Convert.ToInt16(txtCardPrint.Text));
                }

                this.Visibility = Visibility.Hidden;
                var info = new PlayerInfo();
                info.UniversalPlayerId = ClientManager.EnrollmentnewUniversalPlayerId.Trim();
                var searchPlayer = _clientManager.searchPlayer(info);
                ClientManager.objPlayerSearch = searchPlayer[0];
                if (searchPlayer != null && searchPlayer.Count > 0)
                {
                    ClientManager.EnrollmentPlayerSearch = "enroll";
                    var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                    home.DashBoardLoading(searchPlayer[0]);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in btnPrint_MouseLeftButtonUp UctlPrintPlayerCard: " + ex.Message);
            }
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

        public string[] GetResourceNames()
        {
            var asm = System.Reflection.Assembly.GetEntryAssembly();
            string resName = asm.GetName().Name + ".g.resources";
            using (var stream = asm.GetManifestResourceStream(resName))
            using (var reader = new System.Resources.ResourceReader(stream))
            {
                return reader.Cast<System.Collections.DictionaryEntry>().Select(entry => (string)entry.Key).ToArray();
            }
        }
        private void NumericOnly(System.Object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = IsTextNumeric(e.Text);
        }

        private static bool IsTextNumeric(string str)
        {
            System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("[^0-9]");
            return reg.IsMatch(str);
        }
    }
}
