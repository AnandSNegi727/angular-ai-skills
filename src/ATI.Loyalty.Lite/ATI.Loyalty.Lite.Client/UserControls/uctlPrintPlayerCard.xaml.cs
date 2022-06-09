using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for PrintPlayerCard.xaml
    /// </summary>
    public partial class uctlPrintPlayerCard : UserControl
    {
        /// <summary>
        /// The close
        /// </summary>
        private const string CLOSE = "Close";
        /// <summary>
        /// The ATI.Loyalty.Assist
        /// </summary>
        private const string LoyaltyAssist = "ATI.Loyalty.Assist:PRN[";        
        /// <summary>
        /// The loyalty assist no installed
        /// </summary>
        private const string LOYALTY_ASSIST_NO_INSTALLED = "Loyalty Assist not installed.";
        /// <summary>
        /// The re issue
        /// </summary>
        string ReIssue = "R";
        /// <summary>
        /// The client manager
        /// </summary>
        ClientManager _clientManager = new ClientManager();
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlPrintPlayerCard"/> class.
        /// </summary>
        public uctlPrintPlayerCard()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REPRINTCARD");
            btnPrint.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;
            function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REISSUECARD");
            btnPrintWithNewSuffix.Visibility = function != null ? Visibility.Visible : System.Windows.Visibility.Collapsed;

           
        }

        /// <summary>
        /// Handles the Unloaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlUploadPlayerDocument.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUploadPlayerDocument UserControl_Unloaded -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the PrintCancelButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void PrintCancelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlUploadPlayerDocument UploadCancelButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the BtnOne_OnMouseLeftButtonUp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void BtnOne_OnMouseLeftButtonUp_Click(object sender, MouseButtonEventArgs e)
        {
            PrintPlayerCard(1);
        }

        /// <summary>
        /// Handles the Click event of the BtnTwo_OnMouseLeftButtonUp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void BtnTwo_OnMouseLeftButtonUp_Click(object sender, MouseButtonEventArgs e)
        {
            PrintPlayerCard(2);
        }

        /// <summary>
        /// Handles the Click event of the BtnThree_OnMouseLeftButtonUp_ control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void BtnThree_OnMouseLeftButtonUp__Click(object sender, MouseButtonEventArgs e)
        {
            PrintPlayerCard(3);
        }

        /// <summary>
        /// Handles the Click event of the BtnFour_OnMouseLeftButtonUp_ control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void BtnFour_OnMouseLeftButtonUp__Click(object sender, MouseButtonEventArgs e)
        {
            PrintPlayerCard(4);
        }

        /// <summary>
        /// Prints the player card.
        /// </summary>
        /// <param name="count">The count.</param>
        private void PrintPlayerCard(int count = 1)
        {
            Application.Current.Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() =>
                    {
                        PrintStatusPanel.Visibility = Visibility.Visible;
                        DetailPanel.Visibility = Visibility.Collapsed;
                        CurrentPlayerCardPrintCancelButton.Content = CLOSE;
                    }));

            System.Diagnostics.Process proc = new System.Diagnostics.Process();
            proc.EnableRaisingEvents = false;
            proc.StartInfo.CreateNoWindow = true;
            proc.StartInfo.UseShellExecute = false;
            if (ReIssue == string.Empty)
                proc.StartInfo.Arguments = LoyaltyAssist + _clientManager.GetLoyaltyConnectionString() + "] [" + ClientManager.AccountDetails.UniversalId.Trim() + "] [" + ReIssue + "] [" + count + "]";
            else
                proc.StartInfo.Arguments = LoyaltyAssist + _clientManager.GetLoyaltyConnectionString() + "] [" + ClientManager.AccountDetails.UniversalId.Trim() + "] [" + ReIssue + "] [" + count + "] [" + ClientManager.PropertyID.ToString() + "]";
            proc.StartInfo.FileName = ConfigurationManager.AppSettings[GlobalConstants.OasisLoyaltyAssistExecutablePath32BitKey] ?? string.Empty;
            if (!File.Exists(proc.StartInfo.FileName))
            {
                proc.StartInfo.FileName = ConfigurationManager.AppSettings[GlobalConstants.OasisLoyaltyAssistExecutablePath64BitKey] ?? string.Empty;
                if (!File.Exists(proc.StartInfo.FileName))
                {
                    MessageBox.Show(LOYALTY_ASSIST_NO_INSTALLED);
                    return;
                }
            }
            proc.Start();
        }

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the btnPrint control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void btnPrint_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (_clientManager.ValidatePropertyConfig(ClientManager.PropertyID.ToString(),
                    ClientManager.AccountDetails.PlayerId, "PlayerCardPrinting"))
                {

                    List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();
                    lstPlayerTierInfo = _clientManager.GetPlayerTierInfo(ClientManager.AccountDetails.UniversalId.Trim());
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
                    imgCard.Source = image;

                    ReIssue = string.Empty;
                    ChoosePrintTypePanel.Visibility = Visibility.Collapsed;
                    DetailPanel.Visibility = Visibility.Visible;
                    PrintButtonVisibility();
                }
                else
                {
                    PrintStatusPropertyPanel.Visibility = Visibility.Visible;
                }

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in btnPrint_MouseLeftButtonUp UctlPrintPlayerCard: " + ex.Message);
            }
        }

        /// <summary>
        /// Prints the button visibility.
        /// </summary>
        private void PrintButtonVisibility()
        {
            bool IsReIssue = (ReIssue == string.Empty) ? false : true;
            PrintStatusPropertyPanel.Visibility = Visibility.Collapsed;
            int AvailableNoOfCards = _clientManager.CheckPlayerDailyPrintLimit(ClientManager.AccountDetails.PlayerId, ClientManager.PropertyID, IsReIssue);
            if (AvailableNoOfCards > 0)
            {
                if (AvailableNoOfCards < 4)
                {
                    switch (AvailableNoOfCards)
                    {
                        case 1:
                            BtnFour.Visibility = Visibility.Collapsed;
                            BtnThree.Visibility = Visibility.Collapsed;
                            BtnTwo.Visibility = Visibility.Collapsed;
                            break;
                        case 2:
                            BtnFour.Visibility = Visibility.Collapsed;
                            BtnThree.Visibility = Visibility.Collapsed;
                            break;
                        case 3:
                            BtnFour.Visibility = Visibility.Collapsed;
                            break;
                    }
                }
                PrintStatusLimitPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                DetailPanel.Visibility = Visibility.Collapsed;
                PrintStatusLimitPanel.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Gets the resource names.
        /// </summary>
        /// <returns>System.String[].</returns>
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

        /// <summary>
        /// Handles the MouseLeftButtonUp event of the btnPrintWithSuffix control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void btnPrintWithSuffix_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (_clientManager.ValidatePropertyConfig(ClientManager.PropertyID.ToString(),
                    ClientManager.AccountDetails.PlayerId, "PlayerCardPrinting"))
                {
                    List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();
                    lstPlayerTierInfo = _clientManager.GetPlayerTierInfo(ClientManager.AccountDetails.UniversalId.Trim());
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
                    imgCard.Source = image;

                    ReIssue = "R";
                    ChoosePrintTypePanel.Visibility = Visibility.Collapsed;
                    DetailPanel.Visibility = Visibility.Visible;
                    PrintButtonVisibility();
                }
                else
                {
                    ChoosePrintTypePanel.Visibility = Visibility.Collapsed;
                    PrintStatusPropertyPanel.Visibility = Visibility.Visible;
                }

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in btnPrintWithSuffix_MouseLeftButtonUp UctlPrintPlayerCard: " + ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the ReprintCloseButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ReprintCloseButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusHistory CloseButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the ReIssueCloseButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ReIssueCloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlStatusHistory CloseButton_Click -->" + ex.Message);
            }
        }
    }
}
