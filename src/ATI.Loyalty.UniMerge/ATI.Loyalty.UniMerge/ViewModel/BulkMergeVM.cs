using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Business;
using UniMerge.Common;
using UniMerge.Logging;
using UniMerge.Wrappers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace UniMerge.ViewModel
{
    public class BulkMergeVM : ViewModelBase
    {
        #region Constants
        /// <summary>
        /// The survivor header
        /// </summary>
        private const string SURVIVOR_HEADER = "Survivor";
        /// <summary>
        /// The victim header
        /// </summary>
        private const string VICTIM_HEADER = "Victim";
        /// <summary>
        /// The error message header
        /// </summary>
        private const string ERROR_MESSAGE_HEADER = "Error Message";
        /// <summary>
        /// The mergefailreport
        /// </summary>
        private const string MERGEFAILREPORT = "MergeFailReport";
        #endregion

        #region Private Variables
        private IUniMergeWebService _serviceClient = null;
        private ILoggingManagerWrapper _loggingManagerWrapper = null;
        private IMergeUtlityWrapper _mergeUtilityWrapper = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="BulkMergeVM"/> class.
        /// </summary>
        public BulkMergeVM()
        {
            _loggingManagerWrapper = new Logging.LoggingManagerWrapper();
            _mergeUtilityWrapper = new MergeUtlityWrapper();

            UploadLabel = ATI.Loyalty.UniMerge.Resources.Resources.BROWSE_PLACEHOLDER;
            List<string> recordsHeader = new List<string>() { SURVIVOR_HEADER, VICTIM_HEADER };
            List<string> failedRecordsHeader = new List<string>() { SURVIVOR_HEADER, VICTIM_HEADER, ERROR_MESSAGE_HEADER };

            RecordsToProcess = ToDataTable(new List<List<string>>() { recordsHeader });
            FailedRecords = ToDataTable(new List<List<string>>() { failedRecordsHeader });

            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BulkMergeVM" /> class.
        /// </summary>
        /// <param name="serviceClient">The service client.</param>
        /// <param name="loggingManagerWrapper">The logging manager wrapper.</param>
        /// <param name="mergeUtilityWrapper">The merge utility wrapper.</param>
        public BulkMergeVM(IUniMergeWebService serviceClient, ILoggingManagerWrapper loggingManagerWrapper, IMergeUtlityWrapper mergeUtilityWrapper)
        {
            _serviceClient = serviceClient;
            _loggingManagerWrapper = loggingManagerWrapper;
            _mergeUtilityWrapper = mergeUtilityWrapper;
        }
        #endregion

        #region Property Declaration

        /// <summary>
        /// The failed records
        /// </summary>
        private DataTable _failedRecords;

        /// <summary>
        /// Gets or sets the failed records.
        /// </summary>
        /// <value>
        /// The failed records.
        /// </value>
        public DataTable FailedRecords
        {
            get
            {
                return _failedRecords;
            }
            set
            {
                if (value != _failedRecords)
                {
                    _failedRecords = value;
                    this.NotifyPropertyChanged("FailedRecords");
                }
            }
        }

        /// <summary>
        /// The records to process
        /// </summary>
        private DataTable _recordsToProcess;


        /// <summary>
        /// Gets or sets the records to process.
        /// </summary>
        /// <value>
        /// The records to process.
        /// </value>
        public DataTable RecordsToProcess
        {
            get
            {
                return _recordsToProcess;
            }
            set
            {
                if (value != _recordsToProcess)
                {
                    _recordsToProcess = value;
                    this.NotifyPropertyChanged("RecordsToProcess");
                }
            }
        }


        /// <summary>
        /// The error message
        /// </summary>
        private string _errorMessage;

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorMessage
        {
            get
            {
                return _errorMessage;
            }
            set
            {
                if (value != _errorMessage)
                {
                    _errorMessage = value;
                    this.NotifyPropertyChanged("ErrorMessage");
                }
            }
        }

        private string _uploadLabel;
        public string UploadLabel
        {
            get
            {
                return _uploadLabel;
            }
            set
            {
                if (value != _uploadLabel)
                {
                    _uploadLabel = value;
                    this.NotifyPropertyChanged("UploadLabel");
                }
            }
        }

        /// <summary>
        /// The file name
        /// </summary>
        private string _fileName;
        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName
        {
            get
            {
                return _fileName;
            }
            set
            {
                if (value != _fileName)
                {
                    _fileName = value;
                    this.NotifyPropertyChanged("FileName");
                }
            }
        }

        /// <summary>
        /// The CSV wrapper
        /// </summary>
        private ICSVWrapper _csvWrapper;
        /// <summary>
        /// Gets or sets the CSV wrapper.
        /// </summary>
        /// <value>
        /// The CSV wrapper.
        /// </value>
        public ICSVWrapper CSVWrapper
        {
            get
            {
                if (_csvWrapper == null)
                    _csvWrapper = new CSVWrapper();

                return _csvWrapper;
            }
            set
            {
                _csvWrapper = value;
            }
        }

        private Visibility _canInitiateMerge = Visibility.Visible;
        /// <summary>
        /// Gets or sets the can initiate merge.
        /// </summary>
        /// <value>
        /// The can initiate merge.
        /// </value>
        public Visibility CanInitiateMerge
        {
            get
            {
                return _canInitiateMerge;
            }
            set
            {
                _canInitiateMerge = value;
                NotifyPropertyChanged(nameof(CanInitiateMerge));
            }
        }
        #endregion

        #region Relay Commands
        /// <summary>
        /// The browse command
        /// </summary>
        private RelayCommand _browseCommand;
        /// <summary>
        /// Gets or sets the browse command.
        /// </summary>
        /// <value>
        /// The browse command.
        /// </value>
        public RelayCommand BrowseCommand
        {
            get
            {
                if (_browseCommand == null)
                {
                    _browseCommand = new RelayCommand(BrowseExcel, ValidateBrowse);
                }
                return _browseCommand;
            }
            set
            {
                if (_browseCommand == value)
                {
                    return;
                }
                _browseCommand = value;
            }
        }

        /// <summary>
        /// The download report
        /// </summary>
        private RelayCommand _downloadReport;

        /// <summary>
        /// Gets or sets the download report.
        /// </summary>
        /// <value>
        /// The download report.
        /// </value>
        public RelayCommand DownloadReport
        {
            get
            {
                if (_downloadReport == null)
                {
                    _downloadReport = new RelayCommand(DownloadFailedReport, ValidateDownloadReport);
                }
                return _downloadReport;
            }
            set
            {
                if (_downloadReport == value)
                {
                    return;
                }
                _downloadReport = value;
            }
        }


        /// <summary>
        /// The cancel upload
        /// </summary>
        private RelayCommand _cancelUpload;

        /// <summary>
        /// Gets or sets the cancel upload.
        /// </summary>
        /// <value>
        /// The cancel upload.
        /// </value>
        public RelayCommand CancelUpload
        {
            get
            {
                if (_cancelUpload == null)
                {
                    _cancelUpload = new RelayCommand(ProcessCancelUpload, ValidateCancelUpload);
                }
                return _cancelUpload;
            }
            set
            {
                if (_cancelUpload == value)
                {
                    return;
                }
                _cancelUpload = value;
            }
        }

        /// <summary>
        /// The view post merges
        /// </summary>
        private RelayCommand _viewPastMerges;

        /// <summary>
        /// Gets or sets the view post merges.
        /// </summary>
        /// <value>
        /// The view post merges.
        /// </value>
        public RelayCommand ViewPastMerges
        {
            get
            {
                if (_viewPastMerges == null)
                {
                    _viewPastMerges = new RelayCommand(ProcessViewPastMerges, ValidateViewPastMerges);
                }
                return _viewPastMerges;
            }
            set
            {
                if (_viewPastMerges == value)
                {
                    return;
                }
                _viewPastMerges = value;
            }
        }


        /// <summary>
        /// The initiate merge
        /// </summary>
        private RelayCommand _initiateMerge;

        /// <summary>
        /// Gets or sets the initiate merge.
        /// </summary>
        /// <value>
        /// The initiate merge.
        /// </value>
        public RelayCommand InitiateMerge
        {
            get
            {
                if (_initiateMerge == null)
                {
                    _initiateMerge = new RelayCommand(ProcessInitiateMerge, ValidateInitiateMerge);
                }
                return _initiateMerge;
            }
            set
            {
                if (_initiateMerge == value)
                {
                    return;
                }
                _initiateMerge = value;
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Validates the CSV.
        /// </summary>
        /// <returns></returns>
        private void ValidateCsv()
        {
            RecordsToProcess.Clear();
            FailedRecords.Clear();
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                List<string> failedRecordsHeader = new List<string>() { SURVIVOR_HEADER, VICTIM_HEADER, ERROR_MESSAGE_HEADER };
                List<string> recordsHeader = new List<string>() { SURVIVOR_HEADER, VICTIM_HEADER };

                Task.Factory.StartNew(() =>
                {
                    RecordsToProcess = ToDataTable(new List<List<string>>() { recordsHeader });
                    FailedRecords = ToDataTable(new List<List<string>>() { failedRecordsHeader });

                    ErrorMessage = string.Empty;

                    List<List<string>> data = CSVWrapper.ReadCsv(FileName);
                    bool validate = false;

                    if(data != null && data.Any())
                    {
                        validate = ValidateCsvDataForDuplicateRecords(data);
                    }

                    if (validate)
                    {
                        List<List<string>> failedRecords = ProcessFailedRecords(data);
                        if (failedRecords != null && failedRecords.Count > 0)
                        {
                            failedRecords.Insert(0, failedRecordsHeader);
                            FailedRecords = ToDataTable(failedRecords);

                            failedRecords.ForEach(failed =>
                            {
                                data.RemoveAll(d => d[0].Equals(failed[0], StringComparison.InvariantCultureIgnoreCase) && d[1].Equals(failed[1], StringComparison.InvariantCultureIgnoreCase));
                            });
                        }

                        if (data != null && data.Count > 0 && data.First() != null && data.First().Count > 0 && data.First().First() != SURVIVOR_HEADER)
                        {
                            data.Insert(0, recordsHeader);
                        }
                        if (data != null && data.Count > 0 && data.First() != null && data.First().Count > 0 && data.First().First() == SURVIVOR_HEADER && data.First().Last() == VICTIM_HEADER && data.First().Count == 2)
                        {
                            RecordsToProcess = ToDataTable(data);
                        }
                    }

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                    });
                });

                Task.WaitAll();
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError($"Error at ValidateCsv {ex.ToString()}");
                _serviceClient.ErrorLog("ValidateCsv", "BulkMergeVM", ex.ToString());
            }
        }

        /// <summary>
        /// Validates the browse.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns></returns>
        private bool ValidateBrowse(object param)
        {
            return true;
        }

        /// <summary>
        /// Browses the excel.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void BrowseExcel(object param)
        {
            try
            {
                Microsoft.Win32.OpenFileDialog fileDialog = new Microsoft.Win32.OpenFileDialog();

                // Set filter for file extension and default file extension 
                fileDialog.DefaultExt = ".csv";
                fileDialog.Filter = "CSV files (*.csv)|*.csv";

                // Display OpenFileDialog by calling ShowDialog method 
                Nullable<bool> result = fileDialog.ShowDialog();

                // Get the selected file name and display in a TextBox 
                if (result == true)
                {
                    FileName = fileDialog.FileName;
                    ValidateCsv();
                    CanInitiateMerge = Visibility.Visible;
                }
                else
                {
                    ErrorMessage = ATI.Loyalty.UniMerge.Resources.Resources.INVALID_CSV_UPLOADED;
                }
            }
            catch(Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("BrowseExcel", "BulkMergeVM", ex.ToString());
            }
        }

        /// <summary>
        /// To the data table.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <returns></returns>
        private DataTable ToDataTable(List<List<string>> list)
        {
            DataTable dataTable = new DataTable();
            try
            {
                dataTable.TableName = "Records";
                list.First().ForEach(colname => dataTable.Columns.Add(colname));

                foreach (List<string> row in list.Skip(1))
                {
                    dataTable.Rows.Add(row.ToArray());
                }
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("ToDataTable", "BulkMergeVM", ex.ToString());
            }
            return dataTable;
        }

        /// <summary>
        /// Downloads the failed report.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void DownloadFailedReport(object param)
        {
            try
            {
                DataTable dataTable = FailedRecords;
                var lines = new List<string>();

                string[] columnNames = dataTable.Columns.Cast<DataColumn>().
                                                  Select(column => column.ColumnName).
                                                  ToArray();

                var header = string.Join(",", columnNames);
                lines.Add(header);

                var valueLines = dataTable.AsEnumerable()
                                   .Select(row => row.ItemArray.Select(y => DBNull.Value.Equals(y) ? y = "NULL" : y)
                                   .Select(x => x.ToString().Replace(",", "@@@")))
                                   .Select(x => string.Join(",", x));

                lines.AddRange(valueLines);

                if (valueLines.Any())
                {
                    //Opens save dialog
                    Microsoft.Win32.SaveFileDialog fileDialog = new Microsoft.Win32.SaveFileDialog();
                    fileDialog.DefaultExt = ".csv";
                    fileDialog.Filter = "CSV files (*.csv)|*.csv";
                    fileDialog.FileName = $"{MERGEFAILREPORT}{DateTime.Now.ToString("_ddMMyyyy_hhmmtt")}";
                    Nullable<bool> result = fileDialog.ShowDialog();
                    string fileName = fileDialog.SafeFileName;
                    string directoryPath = fileDialog.FileName.Replace(fileName, ""); ;

                    if (CSVWrapper.CreateCSV(lines, fileName, directoryPath))
                    {
                        ErrorMessage = ATI.Loyalty.UniMerge.Resources.Resources.IMPORT_SUCCESS_MESSAGE;
                    }
                    else
                    {
                        ErrorMessage = ATI.Loyalty.UniMerge.Resources.Resources.IMPORT_ERROR_MESSAGE;
                    }
                }
                else
                {
                    ErrorMessage = ATI.Loyalty.UniMerge.Resources.Resources.EMPTY_IMPORT_MESSAGE;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ATI.Loyalty.UniMerge.Resources.Resources.IMPORT_ERROR_MESSAGE + Environment.NewLine + ex.Message;
                _serviceClient.ErrorLog("DownloadFailedReport", "BulkMergeVM", ex.ToString());
            }
        }

        /// <summary>
        /// Validates the download report.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns></returns>
        private bool ValidateDownloadReport(object param)
        {
            return true;
        }

        /// <summary>
        /// Validates the cancel upload.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns></returns>
        private bool ValidateCancelUpload(object param)
        {
            return true;
        }

        /// <summary>
        /// Validates the view post merges.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns></returns>
        private bool ValidateViewPastMerges(object param)
        {
            return true;
        }

        /// <summary>
        /// Processes the cancel upload.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void ProcessCancelUpload(object param)
        {
            MergeUtlity.Redirect(Constants.UcHome);
        }

        /// <summary>
        /// Processes the view post merges.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void ProcessViewPastMerges(object param)
        {
            App.IsBack = false;
            App.IsMassMerge = true;
            App.IsFailedMerge = false;
            MergeUtlity.Redirect(Constants.MergeHistorySession);
        }

        /// <summary>
        /// Validates the initiate merge.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private bool ValidateInitiateMerge(object param)
        {
            if (RecordsToProcess != null && RecordsToProcess.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Initiates the merge.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void ProcessInitiateMerge(object param)
        {
            CanInitiateMerge = Visibility.Hidden;

            UniMerge.Entities.SingleMergeDetail mergeDetail;
            try
            {
                     _mergeUtilityWrapper.ShowMessage(ATI.Loyalty.UniMerge.Resources.Resources.MERGE_INITIATED_FOR_VALID_PLAYERS);
                      if (RecordsToProcess != null && RecordsToProcess.Rows.Count > 0)
                    {
                        long massMergeID = _serviceClient.GetMassMergeID(0);
                        foreach (DataRow record in RecordsToProcess.Rows)
                        {
                            mergeDetail = new UniMerge.Entities.SingleMergeDetail();
                            mergeDetail.SurvivorPlayer.PlayerId = _serviceClient.GetMergePlayerInfo(record[0].ToString());
                            mergeDetail.VictimPlayer.PlayerId = _serviceClient.GetMergePlayerInfo(record[1].ToString());

                            mergeDetail.MergeEnquirySessionId = _serviceClient.InsertMergeSessionValues("In Progress", mergeDetail.VictimPlayer.PlayerId, mergeDetail.SurvivorPlayer.PlayerId, App.CurrentUserId, App.UserDefaultPropId, DateTimeOffset.Now, massMergeID, (Int64)CoreCommonEnums.ApplicationType.UniMerge, null);
                            if (mergeDetail.MergeEnquirySessionId > 0)
                            {
                                MergeTransactionDetail mrgTransactionDetail = new MergeTransactionDetail();
                                mrgTransactionDetail.MergeEnquirySessionId = mergeDetail.MergeEnquirySessionId;
                                mrgTransactionDetail.Action = "I";
                                mrgTransactionDetail.Status = "Pending";
                                mrgTransactionDetail.TransactionDateTime = DateTimeOffset.Now;

                                InsertMergeAction(mrgTransactionDetail, App.UserDefaultPropId);
                            }
                        }
                    }
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("InitiateMerge_Click", "BulkMerge", ex.ToString());
            }
        }

        /// <summary>
        /// Faileds the records CSV.
        /// </summary>
        /// <param name="mergeDetails">The data.</param>
        /// <returns></returns>
        private List<List<string>> ProcessFailedRecords(List<List<string>> mergeDetails)
        {
            bool result;
            string errorMessage;
            UniMerge.Entities.SingleMergeDetail mergeDetail;
            ValidationHelper helper = new ValidationHelper();
            List<List<string>> failedData = new List<List<string>>();

            //Remove the CSV header.
            mergeDetails.RemoveAt(0);
            try
            {
                if (mergeDetails != null && mergeDetails.Any())
                {
                    foreach (List<string> mergeRecord in mergeDetails)
                    {
                        mergeDetail = new UniMerge.Entities.SingleMergeDetail();
                        result = true;
                        errorMessage = string.Empty;

                        mergeDetail.SurvivorPlayer.PlayerId = _serviceClient.GetMergePlayerInfo(mergeRecord[0]);
                        mergeDetail.VictimPlayer.PlayerId = _serviceClient.GetMergePlayerInfo(mergeRecord[1]);
                        mergeDetail.SurvivorPlayer.UniversalPlayerId = mergeRecord[0];
                        mergeDetail.VictimPlayer.UniversalPlayerId = mergeRecord[1];

                        if (mergeDetail != null && mergeDetail.VictimPlayer != null && mergeDetail.SurvivorPlayer != null)
                        {
                            #region Player Exists
                            if (mergeDetail.SurvivorPlayer.PlayerId == 0)
                            {
                                result = false;
                                errorMessage = (string.IsNullOrEmpty(mergeDetail.SurvivorPlayer.UniversalPlayerId) ? "Survivor Player" : mergeDetail.SurvivorPlayer.UniversalPlayerId) + " does not exist.";
                            }

                            else if (mergeDetail.VictimPlayer.PlayerId == 0)
                            {
                                result = false;
                                errorMessage = (string.IsNullOrEmpty(mergeDetail.VictimPlayer.UniversalPlayerId) ? "Victim Player" : mergeDetail.VictimPlayer.UniversalPlayerId) + " does not exist.";
                            }
                            #endregion

                            #region Same Player
                            else if (helper.IsSamePlayer(mergeDetail, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Victim Player
                            else if (helper.IsVictimPlayer(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Player Frozen
                            else if (helper.IsPlayerAccountFrozen(mergeDetail, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Player Group Frozen
                            else if (helper.IsPlayerHasFrozenGroup(mergeDetail, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Merge Status
                            else if (helper.IsPlayerMerged(mergeDetail, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Credit or Limited Type
                            // Check is SurvivorPlayer Credit or Limited type                
                            else if (helper.IsPlayerCreditOrLimited(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Player Deceased
                            else if (helper.IsPlayerDeceased(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion
                            
                            #region Player Tier Expired
                            else if (helper.IsPlayerTierExpired(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Exclusion Plan based Player Restrictions
                            else if (helper.IsRestrictedAction(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, Restrictions.MergeAccount, out errorMessage, verifyVictimToo: true))
                            {
                                MergeUtlity.ShowMessage(errorMessage);
                                result = false;
                            }
                            #endregion

                            #region Merge Vlaidate
                            else if (!helper.IsMergeValidate(mergeDetail, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Player Has Wallet Account
                            else if (helper.PlayerWalletAccountExists(mergeDetail.VictimPlayer.PlayerId, mergeDetail.SurvivorPlayer.PlayerId, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Victim and Survivor Players Are Linked Together
                            else if (helper.IsVictimPlayerLinkedToSurvivor(mergeDetail.VictimPlayer.PlayerId, mergeDetail.SurvivorPlayer.PlayerId, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Player Has An Active PBT Cash Account
                            else if (helper.HasActivePbtCashAccount(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion

                            #region Player Has A Frozen Oasis Account
                            else if (helper.HasFrozenOasisAccount(mergeDetail.VictimPlayer, mergeDetail.SurvivorPlayer, out errorMessage))
                            {
                                result = false;
                            }
                            #endregion
                        }
                        else
                        {
                            result = false;
                        }

                        if (!result)
                        {
                            string[] failRecords = new string[3];
                            failRecords[0] = mergeRecord[0];
                            failRecords[1] = mergeRecord[1];
                            failRecords[2] = errorMessage;
                            failedData.Add(failRecords.Select(x => x.Replace("@@@", ",")).ToList());
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("ProcessFailedRecords", "InsertMergeAction", ex.ToString());
            }
            return failedData;
        }

        /// <summary>
        /// Validates the CSV data for chain records.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns></returns>
        private bool ValidateCsvDataForDuplicateRecords(List<List<string>> data)
        {
            bool result = true;
            try
            {
                if (data != null && data[0][0].ToString().Equals("Survivor") && data[0][1].ToString().Equals("Victim"))
                {
                    if(data.Count > 1001)
                    {
                        ErrorMessage = ATI.Loyalty.UniMerge.Resources.Resources.MAXIMUM_RECORDS_EXCEEDED;
                        return false;
                    }
                    //No victim should be duplicated in victim columns
                    List<string> duplicateVictimPlayers = data.GroupBy(x => x[1])
                      .Where(g => g.Count() > 1)
                      .Select(y => y.Key)
                      .ToList();

                    if (duplicateVictimPlayers!= null && duplicateVictimPlayers.Any())
                    {
                        StringBuilder builder = new StringBuilder();
                        duplicateVictimPlayers.ForEach(item => builder.Append(item + ","));
                        ErrorMessage = "Duplicate data found for Players with UniversalID : " + builder.ToString().TrimEnd(',');
                        return false;
                    }

                    List<string> lstSurvivorPlayers = data.GroupBy(x => x[0])
                       .Select(y => y.Key)
                       .ToList();

                    List<string> lstVictimPlayers = data.GroupBy(x => x[1])
                       .Select(y => y.Key)
                       .ToList();

                    //Survivor should not be present in victim column
                    List<string> lstErroredSurvivorPlayers = data.GroupBy(x => x[0])
                       .Select(y => y.Key)
                       .ToList().FindAll(x => lstVictimPlayers.Any(y => x.Equals(y) && lstVictimPlayers.IndexOf(x) != lstSurvivorPlayers.IndexOf(y)));

                    if (lstErroredSurvivorPlayers != null && lstErroredSurvivorPlayers.Any())
                    {
                        StringBuilder builder = new StringBuilder();
                        lstErroredSurvivorPlayers.ForEach(item => builder.Append(item + ","));
                        ErrorMessage = ATI.Loyalty.UniMerge.Resources.Resources.DUPLICATE_RECORDS_FOUND + builder.ToString().TrimEnd(',');
                        return false;
                    }

                    //Victim should not be present in survivor column
                    List<string> lstErroredVictimPlayers = lstVictimPlayers.FindAll(x => lstSurvivorPlayers.Any(y => x.Equals(y) && lstVictimPlayers.IndexOf(x) != lstSurvivorPlayers.IndexOf(y)));
                    if (lstErroredVictimPlayers != null && lstErroredVictimPlayers.Any())
                    {
                        StringBuilder builder = new StringBuilder();
                        lstErroredVictimPlayers.ForEach(item => builder.Append(item + ","));
                        ErrorMessage = ATI.Loyalty.UniMerge.Resources.Resources.DUPLICATE_RECORDS_FOUND + builder.ToString().TrimEnd(',');
                        return false;
                    }
                }
                else
                {
                    ErrorMessage = ATI.Loyalty.UniMerge.Resources.Resources.INVALID_CSV_UPLOADED;
                    return false;
                }
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("InsertMergeAction", "BulkMergeVM", ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Inserts the merge action.
        /// </summary>
        /// <param name="mrgTransactionDetail">The MRG transaction detail.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        private void InsertMergeAction(MergeTransactionDetail mrgTransactionDetail, long propertyID)
        {
            long result = 0;
            try
            {
                result = _serviceClient.InsertUpdateMergeAction(mrgTransactionDetail, propertyID);

                if (result > 0)
                {
                    _loggingManagerWrapper.WriteInfo(String.Format("MergeAction ID: {0} for MergeEnqurySessionID: {1} created successfully", result, mrgTransactionDetail.MergeEnquirySessionId));
                }
                else
                {
                    _loggingManagerWrapper.WriteInfo(String.Format("MergeAction ID: {0} for MergeEnqurySessionID: {1} creation failed", result, mrgTransactionDetail.MergeEnquirySessionId));
                }
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("InsertMergeAction", "BulkMergeVM", ex.ToString());
            }
        }
        #endregion
    }
}
