using System;
using System.Collections.ObjectModel;
using BatchEnrollCardPrint.Common;
using BatchEnrollCardPrint.DAL;
using BatchEnrollCardPrint.Utility;
using BatchEnrollCardPrint.Entities;
using BatchEnrollCardPrint.Enum;
using BatchEnrollCardPrint.Printing;
using BatchEnrollCardPrint.Printing.Common;
using System.Threading;

namespace BatchEnrollCardPrint.ViewModel
{
    public class PrintViewModel : BindableBase
    {
        public PrintViewModel()
        {
            PrintBatch = new PrintBatch();
            EncoderList = new ObservableCollection<EncoderItem>
            {
                new EncoderItem(EncoderType.DataCard),
                new EncoderItem(EncoderType.Evolis)
            };

            PrinterInfo = new Entities.PrinterInfo
            {
                PrinterName = "CP Printer",
                PrintInterval = 10,
                EncoderTypeID = (int)EncoderType.DataCard
            };

            //Command Binding
            _startPrint = new RelayCommand(cmd => this._StartPrint(), cmd => true);
            _pausePrint = new RelayCommand(cmd => this._PausePrint(), cmd => true);
            _resumePrint = new RelayCommand(cmd => this._ResumePrint(), cmd => true);
            StartPrint = _startPrint;
        }

        #region Card Print Related Model and Bindings
        //Bindings
        public PrintBatch PrintBatch { get; private set; }
        public PrinterInfo PrinterInfo { get; private set; }

        System.Windows.Visibility _inputMaskVisibility = System.Windows.Visibility.Collapsed;
        public System.Windows.Visibility InputMaskVisibility { get { return _inputMaskVisibility; } set { SetProperty(ref _inputMaskVisibility, value, "InputMaskVisibility"); } }

        bool _inputEnabled = true;
        public bool InputEnabled { get { return _inputEnabled; } set { SetProperty(ref _inputEnabled, value, "InputEnabled"); } }

        string _startButtonText = "START";
        public string StartButtonText { get { return _startButtonText; } set { SetProperty(ref _startButtonText, value, "StartButtonText"); } }

        public ObservableCollection<Property> PropertyList { get { return App.PropertyList; } }

        public ObservableCollection<States> StateList
        {
            get
            {
                if (App.StatesList != null)
                {
                    var _out = new ObservableCollection<States>(App.StatesList);
                    return _out;
                }
                return null;
            }
        }

        public ObservableCollection<EncoderItem> EncoderList { get; private set; }

        //Commands
        RelayCommand _startPrint = null;
        RelayCommand _pausePrint = null;
        RelayCommand _resumePrint = null;
        CardBatchRun batchRun = null;
        CardBatch batch = null;

        RelayCommand _startPrintCommand = null;
        public RelayCommand StartPrint { get { return _startPrintCommand; } set { SetProperty(ref _startPrintCommand, value, "StartPrint"); } }

        //Stat Variables
        public bool IsPaused { get; set; }
        private WaitHandle _interruptHandle = null;
        private string _batchErrorMessage = null;

        private void _StartPrint()
        {
            //Validate Fields
            if (!_Validate())
            {
                ControlRedirect.ShowMessage(_invalidMessage);
                return;
            }

            //TODO: Uncomment  Below Section To Test Printer Funtionality
            //Check Printer
            if (!_CheckPrinterStatus())
            {
                ControlRedirect.ShowMessage(_printerStatusMessage);
                return;
            }

            //TODO: Handle reprint case
            PrintBatch.IsNewBatch = true;

            //Begin Print
            _BeginPrint();

            StartPrint = _pausePrint;
            StartButtonText = "Pause";
        }

        private string _invalidMessage = null;
        private bool _Validate()
        {
            //Fields all filled out
            if (String.IsNullOrWhiteSpace(PrintBatch.BatchName))
            {
                _invalidMessage = "Batch must have a name.";
                return false;
            }

            if (PrintBatch.NumberOfCards <= 0)
            {
                _invalidMessage = "Batch must have at least one card.";
                return false;
            }

            if (PrintBatch.PropertyID <= 0)
            {
                _invalidMessage = "Batch must be associated with property.";
                return false;
            }

            //Temp cards does not exceed maximum for batch.
            if (PrintBatch.NumberOfCards > App.ConfigValues.MaxCards)
            {
                _invalidMessage = String.Format("Batch size must not exceeed {0}.", App.ConfigValues.MaxCards);
                return false;
            }

            //Print Info Checks
            if (String.IsNullOrWhiteSpace(PrinterInfo.PrinterName))
            {
                _invalidMessage = "Must specify Card Printer Name.";
                return false;
            }

            try
            {
                var tmp = (EncoderType)PrinterInfo.EncoderTypeID;
            }
            catch
            {
                _invalidMessage = "Encoder Type must be Selected.";
                return false;
            }

            if (PrinterInfo.PrintInterval < 1)
            {
                _invalidMessage = "Print interval must be at least 1 second.";
                return false;
            }

            //Temporary Card Info
            if (String.IsNullOrWhiteSpace(PrintBatch.ConfigInfo.FirstName) || String.IsNullOrWhiteSpace(PrintBatch.ConfigInfo.LastName))
            {
                _invalidMessage = "Temporary cards require First and Last Name Information.";
                return false;
            }

            return true;
        }

        private string _printerStatusMessage = null;
        private bool _CheckPrinterStatus()
        {
            //Check template available.
            switch ((EncoderType)PrinterInfo.EncoderTypeID)
            {
                case EncoderType.DataCard:
                    if (!App.PrintTemplates.ContainsKey("Datacard"))
                    {
                        _printerStatusMessage = "Print Template for 'Datacard' Missing.";
                        return false;
                    }
                    else
                    {
                        PrintBatch.PrintTemplate = App.PrintTemplates["Datacard"];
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
                        PrintBatch.PrintTemplate = App.PrintTemplates["EvolisCard"];
                    }
                    break;
            }

            var status = PrinterManager.CheckPrinterStatus(PrinterInfo.PrinterName, (EncoderType)PrinterInfo.EncoderTypeID);
            switch (status)
            {
                case PrinterStatus.Ready:
                    return true;
                case PrinterStatus.NotFound:
                case PrinterStatus.Offline:
                    _printerStatusMessage = "Printer appears not found or is offline.";
                    break;
                case PrinterStatus.DeviceMismatch:
                    _printerStatusMessage = "Printer does not match selected encoder type.";
                    break;
            }
            return false;
        }

        Thread printThread = null;
        private void _BeginPrint()
        {
            //Turn button to "Pause"

            //Lock Out Editing of Values
            this.InputEnabled = false;
            this.InputMaskVisibility = System.Windows.Visibility.Visible;

            if (_interruptHandle == null)
            {
                _interruptHandle = new AutoResetEvent(false);
            }

            printThread = new Thread(_PrintBatch);
            printThread.Start();
        }

        private void _PausePrint()
        {
            PrintBatch.BatchStage = BatchStage.Paused;
            IsPaused = true;
            StartButtonText = "Resume";
            ((AutoResetEvent)_interruptHandle).Set();
        }

        private void _ResumePrint()
        {
            PrintBatch.BatchStage = BatchStage.Printing;
            PrintBatch.IsNewBatch = false;
            printThread = new Thread(_PrintBatch);
            printThread.Start();
            IsPaused = false;

            StartButtonText = "Pause";
            StartPrint = _pausePrint;
        }

        private void _PrintBatch()
        {
            //NOTE: WPF Automatically Dispatches "PropertyChanged" events so no need to dispatch UI events manually.



            if (PrintBatch.IsNewBatch && PrintBatch.BatchStage != BatchStage.Resume)
            {
                PrintBatch.BatchStage = BatchStage.Initializing;

                //Create Batch Run
                batchRun = new CardBatchRun()
                {
                    BatchName = PrintBatch.BatchName,
                    CardCount = PrintBatch.NumberOfCards,
                    CardsPrinted = 0,

                    Status = "I",
                    UpdatedBy = App.CurrentUserId,

                    PropertyId = App.PropertiesByID[PrintBatch.PropertyID].PropertyId,
                    PropertyName = App.PropertiesByID[PrintBatch.PropertyID].Name,

                    TempFirstName = PrintBatch.ConfigInfo.FirstName,
                    TempLastName = PrintBatch.ConfigInfo.LastName,
                    TempDOB = PrintBatch.ConfigInfo.DOB,
                    TempAddress = PrintBatch.ConfigInfo.Address,
                    TempCity = PrintBatch.ConfigInfo.City,
                    TempState = PrintBatch.ConfigInfo.State,
                    TempZipCode = PrintBatch.ConfigInfo.ZipCode
                };

                bool batchRunCreateResult = CardBatchDAL.CreateCardBatchRun(batchRun);
                if (!batchRunCreateResult)
                {
                    _batchErrorMessage = "Error Creating Batch Run.";
                    PrintBatch.BatchStage = BatchStage.Error;

                    ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", "Error Creating Card Batch Run");
                }
                else
                {
                    //Create Batch
                    batch = new CardBatch()
                    {
                        CardBatchRunID = batchRun.CardBatchRunId,
                        CardCount = PrintBatch.NumberOfCards,
                        CardsPrinted = 0,
                        PrinterName = PrinterInfo.PrinterName,
                        Status = "I",
                        Reprint = false
                    };

                    bool batchCreateResult = CardBatchDAL.CreateCardBatch(batch);
                    if (!batchCreateResult)
                    {
                        _batchErrorMessage = "Error Creating Batch.";
                        PrintBatch.BatchStage = BatchStage.Error;

                        ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", "Error Creating Card Batch Run");
                    }
                }

                if (PrintBatch.BatchStage != BatchStage.Error)
                {
                    PrintBatch.BatchStage = BatchStage.Printing;
                }
            }
            else
            {
                PrintBatch.BatchStage = BatchStage.Printing;
            }

            if (batchRun != null)
            {
                PrintBatch.BatchID = batchRun.CardBatchRunId;

                //Main Print Loop
                while (PrintBatch.NumberComplete < PrintBatch.NumberOfCards && PrintBatch.BatchStage != BatchStage.Error)
                {
                    PrintBatch.TimeRemaining = new TimeSpan(0, 0, PrinterInfo.PrintInterval * (PrintBatch.NumberOfCards - PrintBatch.NumberComplete));

                    if (PrintBatch.BatchStage == BatchStage.Paused)
                    {
                        //Break Loop
                        break;
                    }

                    //Request Player Account
                    var result = CardBatchDAL.RequestCustomerEnroll(PrintBatch);
                    if (result == null)
                    {
                        _batchErrorMessage = "Error retrieving account from Spyder.";
                        PrintBatch.BatchStage = BatchStage.Error;
                        break;
                    }

                    //TODO: Uncomment  Below Section To Test Printer Funtionality
                    #region Populate Template
                    PrintTemplate printTemplate = null;
                    try
                    {
                        printTemplate = TemplateParser.Parse(PrintBatch.PrintTemplate);

                        foreach (PrintData pd in printTemplate.PrintData)
                        {
                            if (pd.ContentType == ContentType.Database)
                            {
                                if (string.Compare("Name", pd.DataItem, true) == 0)
                                {
                                    pd.Text = PrintBatch.ConfigInfo.FirstName + " " + PrintBatch.ConfigInfo.LastName;
                                }
                                else if (string.Compare("Account", pd.DataItem, true) == 0)
                                {
                                    pd.Text = result.CustomerEnrolled.BConnectedNumber.ToString();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", ex.Message);

                        _batchErrorMessage = "Error Populating Print Template";
                        PrintBatch.BatchStage = BatchStage.Error;
                        break;
                    }
                    #endregion

                    #region Print Card
                    //TODO: Uncomment  Below Section To Test Printer Funtionality
                    bool printResult = true; //make it false when testing printer functionality
                    try
                    {
                        switch ((EncoderType)PrinterInfo.EncoderTypeID)
                        {
                            case EncoderType.DataCard:
                                printResult = _PrintCard_DataCard(printTemplate, PrinterInfo.PrinterName, result.CustomerEnrolled.Track1Number, result.CustomerEnrolled.Track2Number, "");
                                break;
                            case EncoderType.Evolis:
                                printResult = _PrintCard_Evolis(printTemplate, PrinterInfo.PrinterName, result.CustomerEnrolled.Track1Number, result.CustomerEnrolled.Track2Number, "");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        printResult = false;
                        ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", ex.Message);
                    }

                    if (!printResult)
                    {
                        PrintBatch.BatchStage = BatchStage.Error;
                        _batchErrorMessage = "Error Printing Card";
                        ErrorLoggerDAL.ErrorLog("_PrintBatch", "BatchEnrollCardPrint.PrintViewModel", "Error Printing Card");
                        break;
                    }
                    #endregion
                    //Update Progress
                    PrintBatch.NumberComplete += 1;

                    //Record Progress
                    CardBatchDAL.CardPrinted(batch.CardBatchID, result.CustomerEnrolled.BConnectedNumber.ToString(), false, false, null, PrintBatch.PlayerId);
                    CardBatchDAL.UpdateCardBatch(batch.CardBatchID, PrintBatch.NumberComplete, "P");
                    CardBatchDAL.UpdateCardBatchRunStatus(batchRun.CardBatchRunId, "P");

                    //Sleep to next iteration.
                    _interruptHandle.WaitOne(PrinterInfo.PrintInterval * 1000); //Will exit sleep early if interrupted
                }

                //Update Remaining Time if Loop exited early.
                PrintBatch.TimeRemaining = new TimeSpan(0, 0, PrinterInfo.PrintInterval * (PrintBatch.NumberOfCards - PrintBatch.NumberComplete));

                if (PrintBatch.NumberComplete == PrintBatch.NumberOfCards && !IsPaused && PrintBatch.BatchStage != BatchStage.Error)
                {
                    //Record Completion
                    CardBatchDAL.UpdateCardBatch(batch.CardBatchID, PrintBatch.NumberComplete, "C");
                    CardBatchDAL.UpdateCardBatchRunStatus(batchRun.CardBatchRunId, "C");

                    //Indicate Completion to User
                    PrintBatch.BatchStage = BatchStage.Complete;
                }

                if (PrintBatch.BatchStage == BatchStage.Error)
                {
                    CardBatchDAL.UpdateCardBatch(batch.CardBatchID, PrintBatch.NumberComplete, "E");
                    CardBatchDAL.UpdateCardBatchRunStatus(batchRun.CardBatchRunId, "E");
                }
            }

            App.Dispatcher.Invoke(new Action(this._EndPrint), null);
        }

        private void _EndPrint()
        {
            //If Error Report
            if (PrintBatch.BatchStage == BatchStage.Error)
            {
                ControlRedirect.ShowMessage(_batchErrorMessage);
            }

            //If Complete Report
            if (PrintBatch.BatchStage == BatchStage.Complete)
            {
                batchRun = null;
                batch = null;
                ControlRedirect.ShowMessage("Batch Complete");
            }

            //Re-enable controls.
            if (PrintBatch.BatchStage != BatchStage.Paused && PrintBatch.BatchStage != BatchStage.Resume)
            {
                this.InputEnabled = true;
                this.InputMaskVisibility = System.Windows.Visibility.Collapsed;
                PrintBatch = new PrintBatch { ConfigInfo = App.ConfigValues };
                StartPrint = _startPrint;
                StartButtonText = "Start";
            }
            else
            {
                StartPrint = _resumePrint;
                StartButtonText = "Resume";
            }
        }

        private bool _PrintCard_DataCard(PrintTemplate template, string printerName, string track1, string track2, string track3)
        {
            return PrinterManager.PrintCard_DataCard(template, printerName, track1, track2, track3);
        }

        private bool _PrintCard_Evolis(PrintTemplate template, string printerName, string track1, string track2, string track3)
        {
            return false;
        }

        #endregion
    }
}
