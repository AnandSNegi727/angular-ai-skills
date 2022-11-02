using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ATI.Loyalty.BulkCardPrint.Properties;
using ATI.Loyalty.Common.CardPrinter;
using ATI.Loyalty.PrinterTemplate;
using BatchEnrollCardPrint.Common;
using BatchEnrollCardPrint.DAL;
using BatchEnrollCardPrint.Entities;
using BatchEnrollCardPrint.Enum;

namespace BatchEnrollCardPrint.Controls
{
    /// <summary>
    /// Interaction logic for uctlPrint.xaml
    /// </summary>
    public partial class uctlPrint : UserControl
    {
        private CardBatchRun _batchRun = null;
        private CardBatch _batch = null;
        Thread _printThread = null;
        decimal _printInterval = 0M;

        private bool IsPaused { get; set; }
        private WaitHandle _interruptHandle = null;
        private ManualResetEvent manualResetEvent = new ManualResetEvent(true);
        private string _batchErrorMessage = null;
        CardTemplate _CurrentPrintTemplate = null;
        public uctlPrint()
        {
            InitializeComponent();
            BindDropDowns();
            BindDefaultDetails();
            StkPanel.IsEnabled = true;
            InputMask.Visibility = System.Windows.Visibility.Collapsed;
        }

        private void BindDropDowns()
        {
            StateTextBox.ItemsSource = App.StatesList;
            StateTextBox.SelectedValuePath = "StateCodeId";
            StateTextBox.DisplayMemberPath = "StateCode";

            App.PropertyList = PropertyDAL.Get(App.AssociatedPropertyIDs);
            PropertyComboBox.ItemsSource = App.PropertyList;
            PropertyComboBox.SelectedValuePath = "PropertyId";
            PropertyComboBox.DisplayMemberPath = "Name";

            EnocoderTypeComboBox.ItemsSource = App.EncoderList;
            EnocoderTypeComboBox.SelectedValuePath = "EncoderTypeID";
            EnocoderTypeComboBox.DisplayMemberPath = "Name";
        }

        private void BindDefaultDetails()
        {
            FirstNameTextBox.Text = App.PrintBatch.ConfigInfo.FirstName;
            LastNameTextBox.Text = App.PrintBatch.ConfigInfo.LastName;
            TxtDob.Text = Convert.ToDateTime(App.PrintBatch.ConfigInfo.DOB).ToShortDateString();
            AddressTextBox.Text = App.PrintBatch.ConfigInfo.Address;
            CityTextBox.Text = App.PrintBatch.ConfigInfo.City;
            if (App.ConfigValues.State != string.Empty)
                StateTextBox.SelectedValue = App.PrintBatch.ConfigInfo.State;

            ZipCodeTextBox.Text = App.PrintBatch.ConfigInfo.ZipCode;
            TempCardsTextBox.Text = Convert.ToString(App.ConfigValues.DefaultNumberToPrint);

            PrinterNameTextBox.Text = Settings.Default.PrinterName;
            PrintIntervalTextBox.Text = Settings.Default.PrintInterval;
            EnocoderTypeComboBox.SelectedValue = Settings.Default.EncoderType;
        }
        private void StartPrint()
        {            
            //Validate Fields
            if (!_Validate())
            {
                ControlRedirect.ShowMessage(_invalidMessage);
                return;
            }

            App.PrintBatch.BatchStage = BatchStage.Idle;
            App.PrintBatch.BatchName = Convert.ToString(BatchNameTextBox.Text);
            App.PrintBatch.NumberOfCards = Convert.ToInt16(TempCardsTextBox.Text);
            App.PrintBatch.PropertyId = Convert.ToInt16(PropertyComboBox.SelectedValue);

            App.PrinterInfo.EncoderTypeID = Convert.ToInt16(EnocoderTypeComboBox.SelectedValue);
            App.PrinterInfo.PrintInterval = Convert.ToInt16(_printInterval);
            App.PrinterInfo.PrinterName = Convert.ToString(PrinterNameTextBox.Text);

            App.PrintBatch.NumberComplete = 0;
            //TODO: Uncomment  Below Section To Test Printer Funtionality
            //Check Printer
            if (!_CheckPrinterStatus())
            {
                ControlRedirect.ShowMessage(_printerStatusMessage);
                return;
            }

            //TODO: Handle reprint case
            App.PrintBatch.IsNewBatch = true;
            //Begin Print
            BeginPrint();
        }

        #region Validate Data
        private string _invalidMessage = null;
        private bool _Validate()
        {
            //Fields all filled out
            if (String.IsNullOrWhiteSpace(BatchNameTextBox.Text))
            {
                _invalidMessage = "Batch must have a name.";
                return false;
            }

            if (Convert.ToInt16(TempCardsTextBox.Text) <= 0)
            {
                _invalidMessage = "Batch must have at least one card.";
                return false;
            }

            if (PropertyComboBox.SelectedValue == null)
            {
                _invalidMessage = "Batch must be associated with property.";
                return false;
            }

            //Temp cards does not exceed maximum for batch.
            if (Convert.ToInt16(TempCardsTextBox.Text) > App.ConfigValues.MaxCards)
            {
                _invalidMessage = String.Format("Batch size must not exceeed {0}.", App.ConfigValues.MaxCards);
                return false;
            }

            //Print Info Checks
            if (String.IsNullOrWhiteSpace(PrinterNameTextBox.Text))
            {
                _invalidMessage = "Must specify Card Printer Name.";
                return false;
            }

            if (EnocoderTypeComboBox.SelectedValue == null)
            {
                _invalidMessage = "Encoder Type must be Selected.";
                return false;
            }

            if (!decimal.TryParse(PrintIntervalTextBox.Text, out _printInterval))
            {
                _invalidMessage = "Invalid Print Interval.";
                return false;
            }
            if (Convert.ToInt16(_printInterval) < 1)
            {
                _invalidMessage = "Print interval must be at least 1 second.";
                return false;
            }

            return true;
        }
        #endregion

        private string _printerStatusMessage = null;
        private bool _CheckPrinterStatus()
        {
            //Check template available.
            switch ((EncoderType)App.PrinterInfo.EncoderTypeID)
            {
                case EncoderType.DataCard:
                    if (!App.PrintTemplates.ContainsKey("Datacard"))
                    {
                        _printerStatusMessage = "Print Template for 'Datacard' Missing.";
                        return false;
                    }
                    else
                    {
                        App.PrintBatch.PrintTemplate = App.PrintTemplates["Datacard"];
                    }
                    break;
                case EncoderType.Evolis:
                    if (!App.PrintTemplates.ContainsKey("EvolisCard"))
                    {
                        _printerStatusMessage = "Print Template for 'EvolisCard' Missing.";
                        return false;
                    }
                    else
                    {
                        App.PrintBatch.PrintTemplate = App.PrintTemplates["EvolisCard"];
                    }
                    break;
                case EncoderType.XPSCard:
                    if (!App.PrintTemplates.ContainsKey("XPSCard"))
                    {
                        _printerStatusMessage = "Print Template for 'XPSCard' Missing.";
                        return false;
                    }
                    else
                    {
                        App.PrintBatch.PrintTemplate = App.PrintTemplates["XPSCard"];
                    }
                    break;
            }

            return true;

            //var status = PrinterManager.CheckPrinterStatus(App.PrinterInfo.PrinterName, (EncoderType)App.PrinterInfo.EncoderTypeID);
            //switch (status)
            //{
            //    case PrinterStatus.Ready:
            //        return true;
            //    case PrinterStatus.NotFound:
            //    case PrinterStatus.Offline:
            //        _printerStatusMessage = "Printer appears not found or is offline.";
            //        break;
            //    case PrinterStatus.DeviceMismatch:
            //        _printerStatusMessage = "Printer does not match selected encoder type.";
            //        break;
            //}
            //return false;
        }

        private void BeginPrint()
        {
            //Turn button to "Pause"

            //Lock Out Editing of Values
            StkPanel.IsEnabled = false;
            InputMask.Visibility = System.Windows.Visibility.Visible;

            if (_interruptHandle == null)
            {
                _interruptHandle = new AutoResetEvent(false);
            }
            StartButton.Content = "Pause";
            _printThread = new Thread(PrintCardBatch);
            _printThread.Start();
        }

        private void PausePrint()
        {
            App.PrintBatch.BatchStage = BatchStage.Paused;
            IsPaused = true;
            StartButton.Content = "Resume";
            Dispatcher.Invoke(new UpdateBatchStageStatusCallback(UpdateBatchStageStatus), (App.PrintBatch.BatchStage.ToString()));
            manualResetEvent.Reset();
            //((AutoResetEvent)_interruptHandle).Set();
        }

        private void ResumePrint()
        {
            App.PrintBatch.BatchStage = BatchStage.Printing;
            App.PrintBatch.IsNewBatch = false;
            manualResetEvent.Set();
            IsPaused = false;
            StartButton.Content = "Pause";
            Dispatcher.Invoke(new UpdateBatchStageStatusCallback(UpdateBatchStageStatus), (App.PrintBatch.BatchStage.ToString()));
        }
        /// <summary>
        /// Prints the card batch.
        /// </summary>
        private void PrintCardBatch()
        {
            if (App.PrintBatch.IsNewBatch && App.PrintBatch.BatchStage != BatchStage.Resume)
            {
                App.PrintBatch.BatchStage = BatchStage.Initializing;
                Dispatcher.Invoke(new UpdateBatchStageStatusCallback(UpdateBatchStageStatus), (App.PrintBatch.BatchStage.ToString()));
                //Create Batch Run
                _batchRun = new CardBatchRun()
                {
                    BatchName = App.PrintBatch.BatchName,
                    CardCount = App.PrintBatch.NumberOfCards,
                    CardsPrinted = 0,

                    Status = "I",
                    UpdatedBy = App.CurrentUserId,

                    PropertyId = App.PropertiesById[App.PrintBatch.PropertyId].PropertyId,
                    PropertyName = App.PropertiesById[App.PrintBatch.PropertyId].Name,

                    TempFirstName = App.PrintBatch.ConfigInfo.FirstName,
                    TempLastName = App.PrintBatch.ConfigInfo.LastName,
                    TempDOB = App.PrintBatch.ConfigInfo.DOB,
                    TempAddress = App.PrintBatch.ConfigInfo.Address,
                    TempCity = App.PrintBatch.ConfigInfo.City,
                    TempState = App.PrintBatch.ConfigInfo.State,
                    TempZipCode = App.PrintBatch.ConfigInfo.ZipCode
                };

                bool batchRunCreateResult = CardBatchDAL.CreateCardBatchRun(_batchRun);
                if (!batchRunCreateResult)
                {
                    _batchErrorMessage = "Error Creating Batch Run.";
                    App.PrintBatch.BatchStage = BatchStage.Error;

                    ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", "Error Creating Card Batch Run");
                }
                else
                {
                    //Create Batch
                    _batch = new CardBatch()
                    {
                        CardBatchRunID = _batchRun.CardBatchRunId,
                        CardCount = App.PrintBatch.NumberOfCards,
                        CardsPrinted = 0,
                        PrinterName = App.PrinterInfo.PrinterName,
                        Status = "I",
                        Reprint = false
                    };

                    bool batchCreateResult = CardBatchDAL.CreateCardBatch(_batch);
                    if (!batchCreateResult)
                    {
                        _batchErrorMessage = "Error Creating Batch.";
                        App.PrintBatch.BatchStage = BatchStage.Error;

                        ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", "Error Creating Card Batch Run");
                    }
                }

                if (App.PrintBatch.BatchStage != BatchStage.Error)
                {
                    App.PrintBatch.BatchStage = BatchStage.Printing;
                }
            }
            else
            {
                App.PrintBatch.BatchStage = BatchStage.Printing;
            }

            if (_batchRun != null)
            {
                App.PrintBatch.BatchId = _batchRun.CardBatchRunId;

                //Main Print Loop
                while (App.PrintBatch.NumberComplete < App.PrintBatch.NumberOfCards && App.PrintBatch.BatchStage != BatchStage.Error)
                {
                    manualResetEvent.WaitOne();
                    App.PrintBatch.TimeRemaining = new TimeSpan(0, 0, App.PrinterInfo.PrintInterval * (App.PrintBatch.NumberOfCards - App.PrintBatch.NumberComplete));
                    Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() => UpdateStatus(App.PrintBatch.TimeRemaining.ToString(), App.PrintBatch.Progress)));
                    Dispatcher.Invoke(new UpdateBatchStageStatusCallback(UpdateBatchStageStatus), (App.PrintBatch.BatchStage.ToString()));
                    if (App.PrintBatch.BatchStage == BatchStage.Paused)
                    {
                        //Break Loop
                        break;
                    }

                    //Request Player Account

                    var result = CardBatchDAL.RequestCustomerEnroll(App.PrintBatch);
                    if (result == null)
                    {
                        _batchErrorMessage = App.IsSpyderOn ? "Error retrieving account from Spyder." : "Error retrieving account from system.";
                        App.PrintBatch.BatchStage = BatchStage.Error;
                        break;
                    }

                    //TODO: Uncomment  Below Section To Test Printer Funtionality
                    #region Populate Template
                    CardTemplate printTemplate = null;
                    try
                    {
                        if ((EncoderType)App.PrinterInfo.EncoderTypeID != EncoderType.OpenCard)
                        {
                            printTemplate = PrinterTemplate.ConvertXML2CardTemplate(App.PrintBatch.PrintTemplate);
                        }
                        App.UniversalPlayerID = result.UniversalPlayerId;
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", ex.Message);

                        _batchErrorMessage = "Error Populating Print Template";
                        App.PrintBatch.BatchStage = BatchStage.Error;
                        break;
                    }
                    _CurrentPrintTemplate = printTemplate;
                    #endregion

                    #region Print Card
                    //TODO: Uncomment  Below Section To Test Printer Funtionality
                    bool printResult = true; //make it false when testing printer functionality
                    PlayerInfo _playerInfo = CardBatchDAL.getPlayerInfo(App.UniversalPlayerID)[0];

                    try
                    {
                        switch ((EncoderType)App.PrinterInfo.EncoderTypeID)
                        {
                            case EncoderType.DataCard:
                                CPCardPrinterProcessor cpPrinter = new CPCardPrinterProcessor(result.Track1Number, result.Track2Number, App.PrinterInfo.PrinterName);
                                cpPrinter.Settings.PortraitFront = false;
                                cpPrinter.OnPrintCardFront += PrintFront;
                                cpPrinter.Print();
                                printResult = cpPrinter.IsPrinterOK();
                                CardBatchDAL.CardPrintAcitvityLog(Convert.ToString(_playerInfo.PlayerProfileId), _playerInfo.EnrollmentPropertyId.ToString(), App.CurrentUserId, false); //  logged the card print activity
                                break;
                            case EncoderType.XPSCard:
                                XPSCardPrinterProcessor xpsPrinter = new XPSCardPrinterProcessor(result.Track1Number, result.Track2Number, App.PrinterInfo.PrinterName);
                                xpsPrinter.Settings.PortraitFront = false;
                                xpsPrinter.OnPrintCardFront += PrintFront;
                                xpsPrinter.Print();
                                printResult = true;
                                CardBatchDAL.CardPrintAcitvityLog(Convert.ToString(_playerInfo.PlayerProfileId), _playerInfo.EnrollmentPropertyId.ToString(), App.CurrentUserId, false); //  logged the card print activity
                                break;
                            case EncoderType.OpenCard:
                                string OCPPrinterIP = ConfigurationManager.AppSettings["OCPPrinterIP"];
                                string OCPPrinterPort = ConfigurationManager.AppSettings["OCPPrinterPort"];
                                string OCP_STX = ConfigurationManager.AppSettings["STX"];
                                string OCP_ETX = ConfigurationManager.AppSettings["ETX"];
                                string OCP_DELIMITER = ConfigurationManager.AppSettings["DELIMITER"];
                                var canprint = CardBatchDAL.CanPrintExpireDate(_playerInfo.PlayerProfileId);
                                var standardTierExpiration = CommonMethod.GetTierExpirationDate_OCP(canprint, _playerInfo.ExpirationDate.ToString());
                                OpenCardPrinterProcessor openCardPrinter = new OpenCardPrinterProcessor(result.Track1Number, result.Track2Number, _playerInfo.MIDDLENAME, _playerInfo.IdentificationValue, standardTierExpiration, OCPPrinterIP, OCPPrinterPort, OCP_STX, OCP_ETX, OCP_DELIMITER);
                                openCardPrinter.Print();
                                printResult = true;
                                CardBatchDAL.CardPrintAcitvityLog(Convert.ToString(_playerInfo.PlayerProfileId), _playerInfo.EnrollmentPropertyId.ToString(), App.CurrentUserId, false); //  logged the card print activity
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        printResult = false;
                        ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", ex.Message);
                        _batchErrorMessage = ex.Message;
                        App.PrintBatch.BatchStage = BatchStage.Error;
                        continue;
                    }

                    if (!printResult)
                    {
                        _batchErrorMessage = "Error Printing Card";
                        ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", "Error Printing Card");
                        App.PrintBatch.BatchStage = BatchStage.Error;
                        continue;
                    }

                    #endregion
                    //Update Progress
                    App.PrintBatch.NumberComplete += 1;
                    Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() => UpdateStatus(App.PrintBatch.TimeRemaining.ToString(), App.PrintBatch.Progress)));
                    //Record Progress
                    CardBatchDAL.CardPrinted(_batch.CardBatchID, result.UniversalPlayerId, false, false, null, App.PrintBatch.PlayerId);
                    CardBatchDAL.UpdateCardBatch(_batch.CardBatchID, App.PrintBatch.NumberComplete, "P");
                    CardBatchDAL.UpdateCardBatchRunStatus(_batchRun.CardBatchRunId, "P");

                    //Sleep to next iteration.
                    _interruptHandle.WaitOne(App.PrinterInfo.PrintInterval * 1000); //Will exit sleep early if interrupted
                }

                //Update Remaining Time if Loop exited early.
                App.PrintBatch.TimeRemaining = new TimeSpan(0, 0, App.PrinterInfo.PrintInterval * (App.PrintBatch.NumberOfCards - App.PrintBatch.NumberComplete));
                Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() => UpdateStatus(App.PrintBatch.TimeRemaining.ToString(), App.PrintBatch.Progress)));
                if (App.PrintBatch.NumberComplete == App.PrintBatch.NumberOfCards && !IsPaused && App.PrintBatch.BatchStage != BatchStage.Error)
                {
                    //Record Completion
                    CardBatchDAL.UpdateCardBatch(_batch.CardBatchID, App.PrintBatch.NumberComplete, "C");
                    CardBatchDAL.UpdateCardBatchRunStatus(_batchRun.CardBatchRunId, "C");

                    //Indicate Completion to User
                    App.PrintBatch.BatchStage = BatchStage.Complete;
                }

                if (App.PrintBatch.BatchStage == BatchStage.Error)
                {
                    CardBatchDAL.UpdateCardBatch(_batch.CardBatchID, App.PrintBatch.NumberComplete, "E");
                    CardBatchDAL.UpdateCardBatchRunStatus(_batchRun.CardBatchRunId, "E");
                }
            }

            App.dispatcher.Invoke(new Action(this.EndPrint), null);
        }

        private void PrintFront(object sender, PrintPageEventArgs args)
        {
            PrintTemplate(args, _CurrentPrintTemplate.frontTemplate);
        }
        private void PrintBack(object sender, PrintPageEventArgs args)
        {
            PrintTemplate(args, _CurrentPrintTemplate.backTemplate);
        }

        #region New Template
        private static void PrintTemplate(PrintPageEventArgs args, PrintTemplate template)
        {
            PlayerInfo _playerInfo = CardBatchDAL.getPlayerInfo(App.UniversalPlayerID)[0];
            foreach (Photo one in template.PhotoList)
            {
                PrintPhoto(args, one, _playerInfo.PlayerProfileId);
            }

            foreach (Data one in template.DataList)
            {
                if (one.Type == "Database")
                {
                    switch (one.DataItem)
                    {
                        case "Account":
                            //if (GetBoolConfig("PrintCorpProp"))
                            one.Text = App.UniversalPlayerID;
                            //else
                            //    one.Text = universalplayerid.Substring(2);
                            break;
                        case "Name":
                            one.Text = App.PrintBatch.ConfigInfo.FirstName + " " + App.PrintBatch.ConfigInfo.LastName;
                            break;
                        case "MemberSince":
                            one.Text = DateTime.Now.ToShortDateString();
                            break;
                        case "ExpirationDate":
                            var canprint = CardBatchDAL.CanPrintExpireDate(_playerInfo.PlayerProfileId);
                            if (canprint)
                                one.Text = "Exp " + (_playerInfo.ExpirationDate == DateTime.MinValue ? "" : one.Text == "" ? _playerInfo.ExpirationDate.ToString() : _playerInfo.ExpirationDate.ToString(one.Text));
                            else
                                one.Text = "";
                            break;
                        case "TierName":
                            one.Text = _playerInfo.TierName;
                            break;
                    }
                }
                PrintText(args, one);
            }

        }

        private static void PrintImage(PrintPageEventArgs args, byte[] playerImage, int x, int y, int width, int height)
        {
            if (playerImage != null)
            {
                MemoryStream stream = new MemoryStream(playerImage);
                Bitmap colorBitmap = new Bitmap(stream);
                args.Graphics.DrawImage(colorBitmap, x, y, width, height);
            }
        }
        private static void PrintText(PrintPageEventArgs args, string txt, int x, int y)
        {
            using (SolidBrush brush = new SolidBrush(Color.Black))
            using (Font font = new Font("Arial", 12))
            {
                args.Graphics.DrawString(txt, font, brush, x, y);
            }
        }
        private static void PrintText(PrintPageEventArgs args, Data one)
        {
            using (SolidBrush brush = new SolidBrush((one.ColorName + " ").Substring(0, 1) == "#" ? System.Drawing.ColorTranslator.FromHtml(one.ColorName) : one.ColorName == "Red" ? Color.Red : one.ColorName == "Blue" ? Color.Blue : Color.Black))
            {
                using (Font font = new Font(one.Font, one.Size))
                {
                    args.Graphics.DrawString(one.Text, font, brush, one.X, one.Y);
                }
            }
        }
        private static void PrintPhoto(PrintPageEventArgs args, Photo one, long playerid)
        {
            // Not Support Yet
            //byte[] playerImage = null;
            //switch (one.Type)
            //{
            //    case "PlayerImage":
            //        playerImage = GetPlayerImage(playerid, "P");
            //        break;
            //    case "Signature":
            //        playerImage = getSignaturefromDatabase(playerid);
            //        break;
            //    default:
            //        Bitmap colorBitmap = (Bitmap)Image.FromFile(one.Type, true);
            //        args.Graphics.DrawImage(colorBitmap, one.X, one.Y, one.Width, one.Height);
            //        break;
            //}
            //if (playerImage != null)
            //{
            //    MemoryStream stream = new MemoryStream(playerImage);
            //    Bitmap colorBitmap = new Bitmap(stream);
            //    args.Graphics.DrawImage(colorBitmap, one.X, one.Y, one.Width, one.Height);
            //}
        }
        #endregion

        private void EndPrint()
        {
            //If Error Report
            if (App.PrintBatch.BatchStage == BatchStage.Error)
            {
                ControlRedirect.ShowMessage(_batchErrorMessage);
            }

            //If Complete Report
            if (App.PrintBatch.BatchStage == BatchStage.Complete)
            {
                _batchRun = null;
                _batch = null;
                BatchNameTextBox.Text = string.Empty;
                App.PrintBatch.TimeRemaining = new TimeSpan(0, 0, App.PrinterInfo.PrintInterval * (App.PrintBatch.NumberOfCards - App.PrintBatch.NumberComplete));
                Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() => UpdateStatus(App.PrintBatch.TimeRemaining.ToString(), App.PrintBatch.Progress)));
                StkPanel.IsEnabled = true;
                InputMask.Visibility = System.Windows.Visibility.Collapsed;
                ControlRedirect.ShowMessage("Batch Complete");
            }

            //Re-enable controls.
            if (App.PrintBatch.BatchStage != BatchStage.Paused && App.PrintBatch.BatchStage != BatchStage.Resume)
            {
                StkPanel.IsEnabled = true;
                InputMask.Visibility = System.Windows.Visibility.Collapsed;
                App.PrintBatch = new PrintBatch { ConfigInfo = App.ConfigValues };
                StartButton.Content = "Start";
            }
            else
            {
                StartButton.Content = "Resume";
            }
        }

        private void StartButton_OnClick(object sender, RoutedEventArgs e)
        {
            //Save Config Value
            Settings.Default.PrinterName = PrinterNameTextBox.Text;
            Settings.Default.PrintInterval = PrintIntervalTextBox.Text;
            Settings.Default.EncoderType = EnocoderTypeComboBox.SelectedValue.ToString();
            Settings.Default.Save();

            if (App.PrintBatch.BatchStage == BatchStage.Idle)
            { StartPrint(); }
            else if (App.PrintBatch.BatchStage == BatchStage.Paused)
            { ResumePrint(); }
            else if (App.PrintBatch.BatchStage == BatchStage.Printing)
            { PausePrint(); }
        }

        private void UpdateStatus(string timeRemained, double progressCompleted)
        {
            txtTimeRemained.Text = timeRemained;
            try
            {
                if (!Double.IsNaN(progressCompleted))
                {
                    PbProgressBar.Value = progressCompleted;
                }
                else
                {
                    PbProgressBar.Value = 0;
                }
            }
            catch (Exception)
            {
            }
        }

        public delegate void UpdateBatchStageStatusCallback(string batchStage);
        private void UpdateBatchStageStatus(string batchStage)
        {
            TxtCurrentBatchStage.Text = batchStage;
        }

        private void EnocoderTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PropertyComboBox.SelectedIndex != -1)
            {
                App.PrintBatch.PropertyId = Convert.ToInt16(PropertyComboBox.SelectedValue);
            }
        }
    }
}
