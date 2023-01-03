using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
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
        /// The Active Card Count
        /// </summary>
        int ActiveCardCount = 0;

        /// <summary>
        /// Is Max Card Enabled
        /// </summary>
        bool IsMaxCardEnabled = false;

        /// <summary>
        /// The Max Card Count
        /// </summary>
        int MaxCardCount = 0;
      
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPrintPlayerCard PrintCancelButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the PrintButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(NumberofPrintTextBox.Text))
                {
                    ErrorMessageLabel.Text = $"Enter the number of cards to {(ReIssue == "R" ? "reissue" : "print")}";
                }
                else if ((IsMaxCardEnabled && ReIssue == "R" && (MessageBox.Show("Older cards will be deactivated after reissuing player card", "Confirmation", MessageBoxButton.OKCancel) == MessageBoxResult.OK)) 
                          || ReIssue == string.Empty || !IsMaxCardEnabled)
                {
                    PrintButton.Visibility = ReissueButton.Visibility = Visibility.Collapsed;
                    PrintPlayerCard(Convert.ToInt32(NumberofPrintTextBox.Text));
                }

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPrintPlayerCard PrintButton_Click -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the ReissueButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ReissueButton_Click(object sender, RoutedEventArgs e)
        {
            ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REISSUECARD");
            if(function == null)
            {
                ErrorMessageLabel.Text = "You don't have permission to reissue new card.";
            }
            else
            {
                PrintButtonVisibility(true);
            }
        }

        /// <summary>
        /// Prints the player card.
        /// </summary>
        /// <param name="count">The count.</param>
        private void PrintPlayerCard(int count)
        {
            //Generating OCR when MaxCardEnabled and printing 1st card or reissuing card
            if (IsMaxCardEnabled)
            {
                string playerOCR = string.Empty;
                if (ActiveCardCount == 0)
                {
                    var lstPlayerCardSeeds = _clientManager.PlayerCardSeedsGetAll(ClientManager.AccountDetails.PlayerId);
                    if (!lstPlayerCardSeeds.IsNullOrEmpty())
                    {
                        playerOCR = lstPlayerCardSeeds.Where(x => x.Active).FirstOrDefault()?.OCRNumber;
                    }
                }
                if (ReIssue == "R" || (ActiveCardCount == 0 && string.IsNullOrEmpty(playerOCR)))
                {
                    _clientManager.GenerateNewOCR(ClientManager.AccountDetails.PlayerId);
                    _clientManager.SyncPlayerAfterUpdate(ClientManager.AccountDetails.PlayerId, ClientManager.AccountDetails.UniversalId, "", App.UserName, 0, true, true, true, true, false, true, true);
                }
            }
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
                proc.StartInfo.Arguments = LoyaltyAssist + _clientManager.GetLoyaltyConnectionString() + "] [" + ClientManager.AccountDetails.UniversalId.Trim() + "] [" + ReIssue + "] [" + count + "] [" + ClientManager.LogedInUser + "]";
            else
                proc.StartInfo.Arguments = LoyaltyAssist + _clientManager.GetLoyaltyConnectionString() + "] [" + ClientManager.AccountDetails.UniversalId.Trim() + "] [" + ReIssue + "] [" + count + "] [" + ClientManager.LogedInUser + "] [" + ClientManager.PropertyID.ToString() + "]";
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
            PrintButtonVisibility(false);
        }


        /// <summary>
        /// Prints the button visibility.
        /// </summary>
        /// <param name="isReIssue"></param>
        private void PrintButtonVisibility(bool isReIssue)
        {
            try
            {
                if (_clientManager.ValidatePropertyConfig(ClientManager.PropertyID.ToString(),
                    ClientManager.AccountDetails.PlayerId, "PlayerCardPrinting"))
                {
                    BindPlayerTierImage();
                    if (isReIssue)
                    {
                        CurrentPlayerCardDialogTitleLabel.Text = "Reissue Card";
                        ReissueButton.Visibility = Visibility.Collapsed;
                        ReIssue = "R";
                    }
                    else
                    {
                        CurrentPlayerCardDialogTitleLabel.Text = "Print/Reissue Card";
                        ReissueButton.Visibility = Visibility.Visible;
                        ReIssue = string.Empty;
                    }
                    ChoosePrintTypePanel.Visibility = PrintStatusPropertyPanel.Visibility = Visibility.Collapsed;
                    DetailPanel.Visibility = PrintButton.Visibility = Visibility.Visible;
                    List<UC_PL_Card> cards = _clientManager.GetPlayerCardsByPlayerId(ClientManager.AccountDetails.PlayerId);
                    if (cards != null && cards.Count > 0)
                    {
                        ActiveCardCount = cards[0]?.PrintCount ?? 0;
                    }
                    ActiveCardsValueLabel.Text = Convert.ToString(ActiveCardCount);
                    //Checking MAXCARD Enable Status
                    List<LoyaltyConfiguration> configs = _clientManager.SearchConfiguration(new LoyaltyConfiguration() { Code = ConfigSectionNames.ENABLEMAXCARD });
                    var configEnableMaxCard = configs.Find(b => b.Code == ConfigSectionNames.ENABLEMAXCARD);
                    IsMaxCardEnabled = configEnableMaxCard != null && configEnableMaxCard.ConfigValue1.Equals(GlobalConstants.Yes, StringComparison.InvariantCultureIgnoreCase);

                    if (IsMaxCardEnabled)
                    {
                        ActiveCardsPanel.Visibility = Visibility.Visible; 
                        OtherCriteria otherCriteria = _clientManager.GetOtherCriteria();
                        App.OtherCriteria = otherCriteria;
                        MaxCardCount = App.OtherCriteria.MaxActiveCards;
                        MaximumNumberAllowedValueLabel.Text = (App.OtherCriteria.MaxActiveCards == 0) ? "No Limit" : Convert.ToString(App.OtherCriteria.MaxActiveCards);
                        NumberofPrintTextBox.Text = (isReIssue && App.OtherCriteria.DefaultCount > 0) ? App.OtherCriteria.DefaultCount.ToString() : string.Empty;
                        PrintButton.IsEnabled = isReIssue && App.OtherCriteria.DefaultCount > 0;
                    }
                    else
                    {
                        NumberofPrintTextBox.Text = string.Empty;
                        ActiveCardsPanel.Visibility = Visibility.Collapsed;
                        PrintButton.IsEnabled = false;
                        MaxCardCount = _clientManager.CheckPlayerDailyPrintLimit(ClientManager.AccountDetails.PlayerId, ClientManager.PropertyID, isReIssue);
                        MaximumNumberAllowedValueLabel.Text = Convert.ToString(MaxCardCount);
                        if (MaxCardCount == 0)
                        {
                            DetailPanel.Visibility = Visibility.Collapsed;
                            ChoosePrintTypePanel.Visibility = Visibility.Collapsed;
                            PrintButton.Visibility = ReissueButton.Visibility = Visibility.Collapsed;
                            PrintStatusLimitPanel.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            PrintStatusLimitPanel.Visibility = Visibility.Collapsed;
                        }
                    }
                    ErrorMessageLabel.Text = string.Empty;
                }
                else
                {
                    ChoosePrintTypePanel.Visibility = Visibility.Collapsed;
                    PrintStatusPropertyPanel.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in PrintButtonVisibility: " + ex.Message);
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
            PrintButtonVisibility(true);
        }

        private void BindPlayerTierImage()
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

        private void NumberofPrintTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (NumberofPrintTextBox.Text == "" || NumberofPrintTextBox.Text == "0")
            {
                ErrorMessageLabel.Text = $"Enter the number of cards to {(ReIssue == "R" ? "reissue" : "print")}";
                PrintButton.IsEnabled = false;
            }
            else if (MaxCardCount > 0 && Convert.ToInt32(NumberofPrintTextBox.Text) > MaxCardCount)
            {
                ErrorMessageLabel.Text = $"Number of cards to be print can't be greater than {MaxCardCount}";
                PrintButton.IsEnabled = false;
            }
            else if (ReIssue == string.Empty && MaxCardCount > 0 && Convert.ToInt32(NumberofPrintTextBox.Text) > (MaxCardCount - ActiveCardCount))
            {
                int remainingCount = MaxCardCount - ActiveCardCount;
                if (remainingCount == 0)
                {
                    ErrorMessageLabel.Text = $"Please use the reissue button as print limit reached";
                }
                else
                {
                    ErrorMessageLabel.Text = $"Please use the reissue button if you want to print cards more than {remainingCount}";
                }
                PrintButton.IsEnabled = false;
            }
            else
            {
                ErrorMessageLabel.Text = "";
                PrintButton.IsEnabled = true;
            }
        }

        private void NumberofPrintTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            string pattern = $"{@"^([-]?[\d]*[.]?[\d]{0," }{App.DecimalScalingLength}{@"})$"}";
            var matches = Regex.Matches((sender as TextBox).Text.Insert((sender as TextBox).SelectionStart, e.Text), pattern);
            e.Handled = !(matches != null && matches.Count == 1 && matches[0].Length > 0);
        }
    }
}
