using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Common.CardPrinter;
using ATI.Loyalty.PrinterTemplate;
using BatchEnrollCardPrint.Common;
using BatchEnrollCardPrint.DAL;
using BatchEnrollCardPrint.Entities;
using BatchEnrollCardPrint.Enum;
using Infragistics.Controls.Grids;
using Infragistics.Windows;

namespace BatchEnrollCardPrint.Controls
{
    /// <summary>
    /// Interaction logic for uctlHistoryDetailView.xaml
    /// </summary>
    public partial class uctlHistoryDetailView : UserControl
    {          
        private string _batchErrorMessage = null;
        private WaitHandle _interruptHandle = null;
        public uctlHistoryDetailView()
        {
            InitializeComponent();
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }
            else
            {
                BindDropDowns();
                BindDefaultDetails();
                BindDataByCardBatchRunId();
                BindHistoryDetailGrid();
                _EvaluatePermissions();
            }
        }

        private void BindDropDowns()
        {
            EnocoderTypeComboBox.ItemsSource = App.EncoderList;
            EnocoderTypeComboBox.SelectedValuePath = "EncoderTypeID";
            EnocoderTypeComboBox.DisplayMemberPath = "Name";
        }


        private void BindDefaultDetails()
        {
            PrinterNameTextBox.Text = App.PrinterInfo.PrinterName;
            PrintIntervalTextBox.Text = App.PrinterInfo.PrintInterval.ToString();
            EnocoderTypeComboBox.SelectedValue = App.PrinterInfo.EncoderTypeID;
        }
        private void BindDataByCardBatchRunId()
        {
            var searchBatch = new SearchBatch { BatchId = Convert.ToString(App.CardBatchRunId) };
            var lstCardBatch = new List<CardBatchRun>(CardBatchDAL.ListCardBatchesForRun(searchBatch));
            var values = lstCardBatch[0];
            TxtBatchName.Text = values.BatchName;
            TxtBatchId.Text = Convert.ToString(values.CardBatchRunId);
            TxtPropertyId.Text = values.PropertyName;
            TxtNoOfCard.Text = Convert.ToString(values.CardCount);
            TxtNameOnCard.Text = values.TempFirstName;
            TxtName1OnCard.Text = values.TempLastName;
            TxtAddress.Text = values.TempAddress;
            TxtCity.Text = values.TempCity;
            TxtState.Text = values.TempState;
            TxtZipCode.Text = values.TempZipCode;
            TxtDob.Text = Convert.ToDateTime(values.TempDOB).ToString("MM/dd/yyyy");
        }

        private void BindHistoryDetailGrid()
        {
            long batchId = App.CardBatchRunId;
            var lstCardPrint = new List<CardPrint>(CardBatchDAL.ListCardsPrintedForBatch(batchId));
            HistoryxamGrid.ItemsSource = lstCardPrint;
        }

        private void _EvaluatePermissions()
        {
            RePrintButton.Visibility = !App.Permissions.Contains("BATCHCARDREPRINTING") ? Visibility.Collapsed : Visibility.Visible;
        }

        private void Closebutton_OnClick(object sender, RoutedEventArgs e)
        {
            ControlRedirect.Redirect(this, Constants.UcHistory);
        }

        private void RePrintButton_Click(object sender, RoutedEventArgs e)
        {
            if (_interruptHandle == null)
            {
                _interruptHandle = new AutoResetEvent(false);
            }
            StartPrint();
        }

        #region Validate Data
        private string _invalidMessage = null;
        private bool _Validate()
        {
            //Fields all filled out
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

            if (Convert.ToInt16(PrintIntervalTextBox.Text) < 1)
            {
                _invalidMessage = "Print interval must be at least 1 second.";
                return false;
            }

            return true;
        }
        #endregion

        private void StartPrint()
        {
            //Validate Fields
            if (!_Validate())
            {
                ControlRedirect.ShowMessage(_invalidMessage);
                return;
            }

            App.PrintBatch.BatchStage = BatchStage.Idle;
            App.PrintBatch.BatchName = Convert.ToString(TxtBatchName.Text);
            //App.PrintBatch.NumberOfCards = Convert.ToInt16(TempCardsTextBox.Text);
            //App.PrintBatch.PropertyId = Convert.ToInt16(PropertyComboBox.SelectedValue);

            App.PrinterInfo.EncoderTypeID = Convert.ToInt16(EnocoderTypeComboBox.SelectedValue);
            App.PrinterInfo.PrintInterval = Convert.ToInt16(PrintIntervalTextBox.Text);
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
            PrintCardBatch();
        }

        private void PrintCardBatch()
        {
            #region Populate Template

            try
            {
                foreach (Row item in HistoryxamGrid.Rows)
                {
                    CardPrint x = item.Data as CardPrint;

                    CheckBox cb = Utilities.GetDescendantFromName(item.Control, "chkIsSelected") as CheckBox;

                    if (cb.IsChecked.Value)
                    {

                        var track1Data = string.Empty;
                        var track2Data = string.Empty;
                        var dsCardTrackData = new DataSet();

                        App.UniversalPlayerID = x.IssuedUniversalPlayerId;
                        PlayerInfo _playerInfo = CardBatchDAL.getPlayerInfo(x.IssuedUniversalPlayerId)[0];
                        dsCardTrackData = CardBatchDAL.GetCardTrackData(x.PropertyId, x.PlayerId, true);

                        if (dsCardTrackData != null && dsCardTrackData.Tables[0].Rows.Count > 0)
                        {
                            track1Data = dsCardTrackData.Tables[0].Rows[0]["Track1"].ToString();
                            track2Data = dsCardTrackData.Tables[0].Rows[0]["Track2"].ToString(); ;
                        }

                        #region Print Card
                        //TODO: Uncomment  Below Section To Test Printer Funtionality
                        bool printResult = true; //make it false when testing printer functionality
                        try
                        {
                            switch ((EncoderType)App.PrinterInfo.EncoderTypeID)
                            {
                                case EncoderType.DataCard:
                                    CPCardPrinterProcessor cpPrinter = new CPCardPrinterProcessor(track1Data, track2Data, App.PrinterInfo.PrinterName);
                                    cpPrinter.Settings.PortraitFront = false;
                                    cpPrinter.OnPrintCardFront += PrintFront;
                                    cpPrinter.Print();
                                    printResult = cpPrinter.IsPrinterOK();
                                    CardBatchDAL.CardPrintAcitvityLog(Convert.ToString(_playerInfo.PlayerProfileId), _playerInfo.EnrollmentPropertyId.ToString(), App.CurrentUserId, false); //  logged the card print activity
                                    break;
                                case EncoderType.XPSCard:
                                    XPSCardPrinterProcessor xpsPrinter = new XPSCardPrinterProcessor(track1Data, track2Data, App.PrinterInfo.PrinterName);
                                    xpsPrinter.Settings.PortraitFront = false;
                                    xpsPrinter.OnPrintCardFront += PrintFront;
                                    xpsPrinter.Print();
                                    printResult = true;
                                    CardBatchDAL.CardPrintAcitvityLog(Convert.ToString(_playerInfo.PlayerProfileId), _playerInfo.EnrollmentPropertyId.ToString(), App.CurrentUserId, false); //  logged the card print activity
                                    break;
                                //case EncoderType.Evolis:
                                //    printResult = _PrintCard_Evolis(printTemplate, App.PrinterInfo.PrinterName, result.CustomerEnrolled.Track1Number, result.CustomerEnrolled.Track2Number, "");
                                //    break;
                                case EncoderType.OpenCard:
                                    string OCPPrinterIP = ConfigurationManager.AppSettings["OCPPrinterIP"];
                                    string OCPPrinterPort = ConfigurationManager.AppSettings["OCPPrinterPort"];
                                    string OCP_STX = ConfigurationManager.AppSettings["STX"];
                                    string OCP_ETX = ConfigurationManager.AppSettings["ETX"];
                                    string OCP_DELIMITER = ConfigurationManager.AppSettings["DELIMITER"];
                                    var canprint = CardBatchDAL.CanPrintExpireDate(_playerInfo.PlayerProfileId);
                                    var standardTierExpiration = CommonMethod.GetTierExpirationDate_OCP(canprint, _playerInfo.ExpirationDate.ToString());
                                    OpenCardPrinterProcessor openCardPrinter = new OpenCardPrinterProcessor(track1Data, track2Data, _playerInfo.MIDDLENAME, _playerInfo.IdentificationValue, standardTierExpiration, OCPPrinterIP, OCPPrinterPort, OCP_STX, OCP_ETX, OCP_DELIMITER);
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

                        }

                        if (!printResult)
                        {
                            _batchErrorMessage = "Error Printing Card";
                            ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", "Error Printing Card");
                            App.PrintBatch.BatchStage = BatchStage.Error;

                        }

                        #endregion
                    }
                    _interruptHandle.WaitOne(App.PrinterInfo.PrintInterval * 1000); //Will exit sleep early if interrupted
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.History", ex.Message);

                _batchErrorMessage = "Error Populating Print Template";
                App.PrintBatch.BatchStage = BatchStage.Error;
            }

            #endregion
        }

        private void PrintFront(object sender, PrintPageEventArgs args)
        {
            CardTemplate printTemplate = PrinterTemplate.ConvertXML2CardTemplate(App.PrintBatch.PrintTemplate);
            CardTemplate _CurrentPrintTemplate = printTemplate;
            if (_CurrentPrintTemplate.frontTemplate != null)
            {
                PrintTemplate(args, _CurrentPrintTemplate.frontTemplate);
            }
        }
        private void PrintBack(object sender, PrintPageEventArgs args)
        {
            CardTemplate printTemplate = PrinterTemplate.ConvertXML2CardTemplate(App.PrintBatch.PrintTemplate);
            CardTemplate _CurrentPrintTemplate = printTemplate;

            if (_CurrentPrintTemplate.backTemplate != null)
            {
                PrintTemplate(args, _CurrentPrintTemplate.backTemplate);
            }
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
                            one.Text = "Exp " + (_playerInfo.ExpirationDate == DateTime.MinValue ? "" : one.Text == "" ? _playerInfo.ExpirationDate.ToString() : _playerInfo.ExpirationDate.ToString(one.Text));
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
    }
}
