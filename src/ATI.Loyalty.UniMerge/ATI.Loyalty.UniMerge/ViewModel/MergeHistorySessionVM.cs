using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Common;
using UniMerge.Entities;
using UniMerge.Logging;
using UniMerge.Wrappers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace UniMerge.ViewModel
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="UniMerge.Common.ViewModelBase" />
    public class MergeHistorySessionVM : ViewModelBase
    {
        #region Private constants
        /// <summary>
        /// The mergeenquirysession
        /// </summary>
        private const string MERGEENQUIRYSESSION = "MergeEnquirySession";
        /// <summary>
        /// The mergeenquirysessionreport
        /// </summary>
        private const string MERGEENQUIRYSESSIONREPORT = "MergeEnquirySessionReport";
        /// <summary>
        /// The export successful
        /// </summary>
        private const string EXPORT_SUCCESSFUL = "Export successful";
        /// <summary>
        /// The error while exporting the records
        /// </summary>
        private const string ERROR_WHILE_EXPORTING_THE_RECORDS = "Error while exporting the records.";
        /// <summary>
        /// The no records to export
        /// </summary>
        private const string NO_RECORDS_TO_EXPORT = "No records to export.";
        /// <summary>
        /// The start date is not valid
        /// </summary>
        private const string START_DATE_IS_NOT_VALID = "Start Date is not valid.";
        /// <summary>
        /// The start date can not be greater than end date
        /// </summary>
        private const string START_DATE_CAN_NOT_BE_GREATER_THAN_END_DATE = "Start Date can not be greater than End Date.";
        /// <summary>
        /// The end date is not valid
        /// </summary>
        private const string END_DATE_IS_NOT_VALID = "End Date is not valid.";
        /// <summary>
        /// The victimplayerid
        /// </summary>
        private const string VICTIMPLAYERID = "VictimPlayerId";
        /// <summary>
        /// The survivorplayerid
        /// </summary>
        private const string SURVIVORPLAYERID = "SurvivorPlayerId";
        /// <summary>
        /// The massmergeid
        /// </summary>
        private const string MASSMERGEID = "MassMergeId";
        /// <summary>
        /// The mergeenquirysessionid
        /// </summary>
        private const string MERGEENQUIRYSESSIONID = "MergeEnquirySessionId";
        /// <summary>
        /// The ismassmergerecord
        /// </summary>
        private const string ISMASSMERGERECORD = "IsMassMergeRecord";
        /// <summary>
        /// The survivorplayeruniversalid
        /// </summary>
        private const string SURVIVORPLAYERUNIVERSALID = "SurvivorPlayerUniversalId";
        /// <summary>
        /// The victimplayeruniversalid
        /// </summary>
        private const string VICTIMPLAYERUNIVERSALID = "VictimPlayerUniversalId";
        /// <summary>
        /// The transactiondatetime
        /// </summary>
        private const string TRANSACTIONDATETIME = "TransactionDateTime";
        /// <summary>
        /// The mass merge
        /// </summary>
        private const string MASS_MERGE = "Mass Merge";
        private const string FORMATTED_ACTUAL_TRANSACTION_DATETIME = "FormattedActualTransactionDateTime";
        private const string TRANSACTION_DATETIME = "TransactionDatetime";
        private const string ACTUAL_TRANSACTION_DATETIME = "ActualTransactionDateTime";
        #endregion

        #region Private Variables
        private bool _isDropDownOpen;
        private MergeStatus _mergeStatus;
        private MergeOperationType _operationType;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private ObservableCollection<CheckedListVM> _users;
        private ObservableCollection<MergeEnquiryHistory> _enquiryHistory;
        private IUniMergeWebService _serviceClient = null;
        private ILoggingManagerWrapper _loggingManagerWrapper = null;
        private ICSVWrapper _csvWrapper;
        private IMergeUtlityWrapper _mergeUtilityWrapper;
        private ObservableCollection<CheckedListVM> userDataSource;
        private long start = 0;
        private long _itemCount = 50;
        private ICommand firstCommand;
        private ICommand previousCommand;
        private ICommand nextCommand;
        private ICommand lastCommand;
        private RelayCommand _exportCommand;
        private long totalItems = 50;

        #region Search Criteria
        private DateTime? startDate = null;
        private DateTime? endDate = null;
        private int? mergeStatus = 3;
        private int mergeType = 0;
        private DateTimeOffset? startDateTimeOffset = null,
            endDateTimeOffset = null;
        List<CheckedListVM> userList = null;
        StringBuilder users = null;
        #endregion
        //private ICommand totalItemsChanged;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeHistorySessionVM" /> class.
        /// </summary>
        public MergeHistorySessionVM()
        {
            StartDateFilter = EndDateFilter = null;
            _loggingManagerWrapper = new LoggingManagerWrapper();
            _mergeUtilityWrapper = new MergeUtlityWrapper();
            _csvWrapper = new CSVWrapper();
            Users = new ObservableCollection<CheckedListVM>();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Constants.IUniMergeService);
            userDataSource = new ObservableCollection<CheckedListVM>();
            _serviceClient = factory.CreateChannel();
            PageItems = new ObservableCollection<long> { 50, 100, 150, 300, 500 };
            userList = new List<CheckedListVM>();
            mergeType = Convert.ToInt32(MergeOperationTypeFilter);

            if (App.IsFailedMerge == true)
                mergeStatus = Convert.ToInt32(MergeStatus.Failed);
            else
                mergeStatus = Convert.ToInt32(MergeStatusFilter);

            GetMergeEnquiryHistory();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeHistorySessionVM" /> class.
        /// </summary>
        /// <param name="unimergeWebService">The unimerge web service.</param>
        /// <param name="loggingManagerWrapper">The logging manager wrapper.</param>
        /// <param name="csvWrapper">The CSV wrapper.</param>
        /// <param name="mergeUtilityWrapper">The merge utility wrapper.</param>
        public MergeHistorySessionVM(IUniMergeWebService unimergeWebService, ILoggingManagerWrapper loggingManagerWrapper, ICSVWrapper csvWrapper, IMergeUtlityWrapper mergeUtilityWrapper)
        {
            _serviceClient = unimergeWebService;
            _loggingManagerWrapper = loggingManagerWrapper;
            _csvWrapper = csvWrapper;
            _mergeUtilityWrapper = mergeUtilityWrapper;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets a value indicating whether this instance is drop down open.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is drop down open; otherwise, <c>false</c>.
        /// </value>
        public bool IsDropDownOpen
        {
            get
            {
                return _isDropDownOpen;
            }
            set
            {
                _isDropDownOpen = value;
                NotifyPropertyChanged("IsDropDownOpen");

                if (!value)
                {
                    NotifyPropertyChanged("UserText");
                }
            }
        }

        /// <summary>
        /// Gets or sets the merge history records.
        /// </summary>
        /// <value>
        /// The merge history records.
        /// </value>
        public ObservableCollection<MergeEnquiryHistory> MergeHistoryRecords
        {
            get { return _enquiryHistory; }
            set
            {
                _enquiryHistory = value;
                NotifyPropertyChanged("MergeHistoryRecords");
            }
        }

        /// <summary>
        /// Gets or sets the merge status filter.
        /// </summary>
        /// <value>
        /// The merge status filter.
        /// </value>
        public MergeStatus MergeStatusFilter
        {
            get { return _mergeStatus; }
            set
            {
                _mergeStatus = value;
                NotifyPropertyChanged("MergeStatusFilter");
            }
        }

        /// <summary>
        /// Gets or sets the merge operation type filter.
        /// </summary>
        /// <value>
        /// The merge operation type filter.
        /// </value>
        public MergeOperationType MergeOperationTypeFilter
        {
            get { return _operationType; }
            set
            {
                _operationType = value;
                NotifyPropertyChanged("MergeOperationTypeFilter");
            }
        }

        /// <summary>
        /// Gets or sets the start date filter.
        /// </summary>
        /// <value>
        /// The start date filter.
        /// </value>
        public DateTime? StartDateFilter
        {
            get { return _startDate; }
            set
            {
                _startDate = value;
                NotifyPropertyChanged("StartDateFilter");
                NotifyPropertyChanged("SelectedStartDate");
            }
        }

        /// <summary>
        /// Gets the selected start date.
        /// </summary>
        /// <value>
        /// The selected start date.
        /// </value>
        public string SelectedStartDate
        {
            get
            {
                if (_startDate != null)
                    return string.Format("{0:d}", _startDate);

                return string.Empty;
            }
            set
            {
                if (value == null)
                {
                    _startDate = null;
                    return;
                }
                _startDate = DateTime.Parse(value);
            }
        }

        /// <summary>
        /// Gets or sets the end date filter.
        /// </summary>
        /// <value>
        /// The end date filter.
        /// </value>
        public DateTime? EndDateFilter
        {
            get { return _endDate; }
            set
            {
                _endDate = value;
                NotifyPropertyChanged("EndDateFilter");
                NotifyPropertyChanged("SelectedEndDate");
            }
        }

        /// <summary>
        /// Gets the selected end date.
        /// </summary>
        /// <value>
        /// The selected end date.
        /// </value>
        public string SelectedEndDate
        {
            get
            {
                if (_endDate != null)
                    return string.Format("{0:d}", _endDate);

                return string.Empty;
            }
            set
            {
                if (value == null)
                {
                    _endDate = null;
                    return;
                }
                _endDate = DateTime.Parse(value);
            }
        }

        /// <summary>
        /// Gets or sets the users.
        /// </summary>
        /// <value>
        /// The users.
        /// </value>
        public ObservableCollection<CheckedListVM> Users
        {
            get { return _users; }
            set
            {
                _users = value;
                NotifyPropertyChanged("Users");
                NotifyPropertyChanged("UserText");
            }
        }

        /// <summary>
        /// Gets the user text.
        /// </summary>
        /// <value>
        /// The user text.
        /// </value>
        public string UserText
        {
            get
            {
                if (userDataSource != null && userDataSource.Any())
                {
                    if (userDataSource.Where(u => u.IsChecked).ToList().Count == 0)
                        return "<None>";

                    if (userDataSource.Where(u => u.IsChecked).ToList().Count == 1)
                        return userDataSource.FirstOrDefault(u => u.IsChecked).ItemName;

                    return "<multiple>";
                }

                return "<none>";
            }
            set
            {
                _isDropDownOpen = true;
                NotifyPropertyChanged("IsDropDownOpen");
                Users = new ObservableCollection<CheckedListVM>(userDataSource.Where(u => u.ItemName.StartsWith(value.Trim())).ToList() as List<CheckedListVM>);
                NotifyPropertyChanged("UserText");
            }
        }

        /// <summary>
        /// The close command
        /// </summary>
        private RelayCommand _closeCommand;

        /// <summary>
        /// Gets the close command.
        /// </summary>
        /// <value>
        /// The close command.
        /// </value>
        public RelayCommand CloseCommand
        {
            get
            {
                if (_closeCommand == null)
                {
                    _closeCommand = new RelayCommand(Close, CanClose);
                }

                return _closeCommand;
            }
        }

        /// <summary>
        /// The search command
        /// </summary>
        private RelayCommand _searchCommand;
        /// <summary>
        /// Gets the search command.
        /// </summary>
        /// <value>
        /// The search command.
        /// </value>
        public RelayCommand SearchCommand
        {
            get
            {
                if (_searchCommand == null)
                {
                    _searchCommand = new RelayCommand(Search, CanSearch);
                }

                return _searchCommand;
            }
        }

        /// <summary>
        /// The row selection command
        /// </summary>
        private RelayCommand _rowSelectionCommand;

        /// <summary>
        /// Gets the row selection command.
        /// </summary>
        /// <value>
        /// The row selection command.
        /// </value>
        public RelayCommand RowSelectionCommand
        {
            get
            {
                if (_rowSelectionCommand == null)
                {
                    _rowSelectionCommand = new RelayCommand(OnRowSelection, CanSelectRow);
                }

                return _rowSelectionCommand;
            }
        }

        /// <summary>
        /// Gets the export command.
        /// </summary>
        /// <value>
        /// The export command.
        /// </value>
        public RelayCommand ExportCommand
        {
            get
            {
                if (_exportCommand == null)
                {
                    _exportCommand = new RelayCommand(Export, CanExport);
                }

                return _exportCommand;
            }
        }

        /// <summary>
        /// Gets the is user panel visible.
        /// </summary>
        /// <value>
        /// The is user panel visible.
        /// </value>
        public Visibility IsUserPanelVisible
        {
            get
            {
                if (App.CanMergeViewAllOperations)
                    return Visibility.Visible;
                else
                    return Visibility.Collapsed;
            }
        }
        public long PageItem
        {
            get
            { return _itemCount; }
            set
            {
                _itemCount = value;
                NotifyPropertyChanged("PageItem");
                start = 0;
                NotifyPropertyChanged("Start");
                ResetFilters();
                GetMergeEnquiryHistory((startDateTimeOffset == null) ? null : startDateTimeOffset, (endDateTimeOffset == null) ? null : endDateTimeOffset,
                    (mergeStatus == null) ? null : mergeStatus, mergeType, (users == null) ? null : users.ToString());
            }
        }
        public ObservableCollection<long> PageItems { get; set; }
        /// <summary>
        /// Gets the index of the first item in the products list.
        /// </summary>
        public long Start { get { return start; } }
        /// <summary>
        /// Gets the index of the last item in the products list.
        /// </summary>
        public long End { get { return start + _itemCount < totalItems ? start + _itemCount : totalItems; } }
        /// <summary>
        /// The number of total items in the data store.
        /// </summary>
        public long TotalItems { get { return totalItems; } }
        /// <summary>
        /// Gets the command for moving to the first page of products.
        /// </summary>
        public ICommand FirstCommand
        {
            get
            {
                if (firstCommand == null)
                {
                    firstCommand = new RelayCommand
                    (
                        param =>
                        {
                            start = 0;
                            ResetFilters();
                            GetMergeEnquiryHistory((startDateTimeOffset == null) ? null : startDateTimeOffset, (endDateTimeOffset == null) ? null : endDateTimeOffset,
                    (mergeStatus == null) ? null : mergeStatus, mergeType, (users == null) ? null : users.ToString());
                        },
                        param =>
                        {
                            return start - _itemCount >= 0 ? true : false;
                        }
                    );
                }
                return firstCommand;
            }
        }
        /// <summary>
        /// Gets the command for moving to the previous page of products.
        /// </summary>
        public ICommand PreviousCommand
        {
            get
            {
                if (previousCommand == null)
                {
                    previousCommand = new RelayCommand
                    (
                        param =>
                        {
                            start -= _itemCount;
                            ResetFilters();
                            GetMergeEnquiryHistory((startDateTimeOffset == null) ? null : startDateTimeOffset, (endDateTimeOffset == null) ? null : endDateTimeOffset,
(mergeStatus == null) ? null : mergeStatus, mergeType, (users == null) ? null : users.ToString());
                        },
                        param =>
                        {
                            return start - _itemCount >= 0 ? true : false;
                        }
                    );
                }
                return previousCommand;
            }
        }
        /// <summary>
        /// Gets the command for moving to the next page of products.
        /// </summary>
        public ICommand NextCommand
        {
            get
            {
                if (nextCommand == null)
                {
                    nextCommand = new RelayCommand
                    (
                        param =>
                        {
                            start += _itemCount;
                            ResetFilters();
                            GetMergeEnquiryHistory((startDateTimeOffset == null) ? null : startDateTimeOffset, (endDateTimeOffset == null) ? null : endDateTimeOffset,
(mergeStatus == null) ? null : mergeStatus, mergeType, (users == null) ? null : users.ToString());
                        },
                        param =>
                        {
                            return start + _itemCount < totalItems ? true : false;
                        }
                    );
                }
                return nextCommand;
            }
        }
        /// <summary>
        /// Gets the command for moving to the last page of products.
        /// </summary>
        public ICommand LastCommand
        {
            get
            {
                if (lastCommand == null)
                {
                    lastCommand = new RelayCommand
                    (
                        param =>
                        {
                            start = (totalItems / _itemCount - 1) * _itemCount;
                            start += totalItems % _itemCount == 0 ? 0 : _itemCount;
                            ResetFilters();
                            GetMergeEnquiryHistory((startDateTimeOffset == null) ? null : startDateTimeOffset, (endDateTimeOffset == null) ? null : endDateTimeOffset,
(mergeStatus == null) ? null : mergeStatus, mergeType, (users == null) ? null : users.ToString());
                        },
                        param =>
                        {
                            return start + _itemCount < totalItems ? true : false;
                        }
                    );
                }
                return lastCommand;
            }
        }

        public ICommand TotalItemsChanged
        {
            get
            {
                return new RelayCommand(
                    param =>
                    {
                        long count = PageItem;
                    },
                        param =>
                        {
                            return true;
                        }
                        );
            }
        }

        public string PageInformation { get; set; }
        #endregion

        #region Private Methods
        /// <summary>
        /// CheckBoxes the checked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void CheckBoxChecked(object sender, EventArgs args)
        {
            NotifyPropertyChanged("UserText");
        }

        /// <summary>
        /// Determines whether this instance can close the specified parameter.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns>
        ///   <c>true</c> if this instance can close the specified parameter; otherwise, <c>false</c>.
        /// </returns>
        private bool CanClose(object param)
        {
            return true;
        }

        /// <summary>
        /// Closes the specified parameter.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void Close(object param)
        {
            try
            {
                _mergeUtilityWrapper.Redirect(Constants.UcHome);
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("ProcessClose", "MergeHistorySessionVM", ex.ToString());
            }
        }

        /// <summary>
        /// Determines whether this instance can search the specified parameter.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns>
        ///   <c>true</c> if this instance can search the specified parameter; otherwise, <c>false</c>.
        /// </returns>
        private bool CanSearch(object param)
        {
            return true;
        }
        private void ResetFilters()
        {
            if (startDate != StartDateFilter)
                StartDateFilter = startDate;
            if (endDate != EndDateFilter)
                EndDateFilter = endDate;

            if (mergeStatus != null && mergeStatus != Convert.ToInt32(MergeStatusFilter))
                MergeStatusFilter = (MergeStatus)mergeStatus;

            if (mergeType != Convert.ToInt32(MergeOperationTypeFilter))
                MergeOperationTypeFilter = (MergeOperationType)mergeType;

            for (int i = 0; i < Users.Count; i++)
            {
                if (Users[i].IsChecked != userList[i].IsChecked)
                {
                    Users = new ObservableCollection<CheckedListVM>(userList);
                    userDataSource = Users;
                    NotifyPropertyChanged("UserText");
                    return;
                }
            }
        }
        /// <summary>
        /// Searches the specified parameter.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void Search(object param)
        {
            try
            {
                if (StartDateFilter.HasValue)
                {
                    startDate = StartDateFilter.Value;
                    if (startDate > DateTime.Now || startDate == DateTime.MinValue || startDate == DateTime.MaxValue)
                    {
                        MergeUtlity.ShowMessage(START_DATE_IS_NOT_VALID);
                        return;
                    }
                }
                else
                {
                    startDate = null;
                    startDateTimeOffset = null;
                }


                if (EndDateFilter.HasValue)
                {
                    endDate = EndDateFilter.Value;
                    if (endDate > DateTime.Now || endDate == DateTime.MinValue || endDate == DateTime.MaxValue)
                    {
                        MergeUtlity.ShowMessage(END_DATE_IS_NOT_VALID);
                        return;
                    }
                }
                else
                {
                    endDate = null;
                    endDateTimeOffset = null;
                }


                if (startDate != null && endDate != null)
                {
                    if (startDate > endDate)
                    {
                        MergeUtlity.ShowMessage(START_DATE_CAN_NOT_BE_GREATER_THAN_END_DATE);
                        return;
                    }
                }

                mergeStatus = Convert.ToInt32(MergeStatusFilter);
                mergeStatus = mergeStatus == 0 ? null : mergeStatus;

                mergeType = Convert.ToInt32(MergeOperationTypeFilter);

                userList = new List<CheckedListVM>();
                foreach (var user in Users)
                {
                    userList.Add(
                        new CheckedListVM(user.ItemName)
                        {
                            IsChecked = user.IsChecked
                        });
                }
                if (Users != null && Users.Any())
                {
                    if (Users.Where(u => u.IsChecked).ToList().Count > 0)
                    {
                        users = new StringBuilder();
                        foreach (var user in Users)
                        {
                            if (user.IsChecked)
                                users.Append(user.ItemName + ",");
                        }
                    }
                    else
                        users = null;
                }

                if (startDate != null)
                    startDateTimeOffset = new DateTimeOffset(TimeZoneInfo.ConvertTimeFromUtc(startDate.Value.ToUniversalTime(), TimeZoneInfo.Local));

                if (endDate != null)
                    endDateTimeOffset = new DateTimeOffset(TimeZoneInfo.ConvertTimeFromUtc(endDate.Value.AddDays(1).AddSeconds(-1).ToUniversalTime(), TimeZoneInfo.Local));
                GetMergeEnquiryHistory((startDateTimeOffset == null) ? null : startDateTimeOffset, (endDateTimeOffset == null) ? null : endDateTimeOffset,
                    (mergeStatus == null) ? null : mergeStatus, mergeType, (users == null) ? null : users.ToString());
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("ProcessSearchRecords", "MergeHistorySessionVM", ex.ToString());
            }
        }

        /// <summary>
        /// Determines whether this instance [can select row] the specified parameter.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns>
        ///   <c>true</c> if this instance [can select row] the specified parameter; otherwise, <c>false</c>.
        /// </returns>
        private bool CanSelectRow(object param)
        {
            return true;
        }

        /// <summary>
        /// Called when [row selection].
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void OnRowSelection(object param)
        {
            if (param != null)
            {
                try
                {
                    App.SingleMerge = new UniMerge.Entities.SingleMergeDetail();
                    MergeEnquiryHistory mergeEnquiryHistory = param as MergeEnquiryHistory;
                    App.SingleMerge.MergeEnquirySessionId = mergeEnquiryHistory.MergeEnquirySessionId;

                    _mergeUtilityWrapper.ShowPopUpControl(Constants.MergeActionDetail);
                }
                catch (Exception ex)
                {
                    _loggingManagerWrapper.WriteError(ex.ToString());
                    _serviceClient.ErrorLog("OnRowSelection", "MergeHistorySessionVM", ex.ToString());
                }
            }
        }

        /// <summary>
        /// Exports the specified parameter.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void Export(object param)
        {
            if (MergeHistoryRecords != null && MergeHistoryRecords.Any())
            {
                try
                {
                    //Opens save dialog
                    Microsoft.Win32.SaveFileDialog fileDialog = new Microsoft.Win32.SaveFileDialog();
                    fileDialog.DefaultExt = ".csv";
                    fileDialog.Filter = "CSV files (*.csv)|*.csv";
                    fileDialog.FileName = MERGEENQUIRYSESSION + DateTime.Now.ToString("_ddMMyyyy_hhmmtt");
                    Nullable<bool> result = fileDialog.ShowDialog();
                    string fileName = fileDialog.SafeFileName;
                    string directoryPath = fileDialog.FileName.Replace(fileName, ""); ;

                    IEnumerable<MergeEnquiryHistory> mergeSessionHistoryList = (IEnumerable<MergeEnquiryHistory>)MergeHistoryRecords;
                    var mergeEnquiryList = new List<MergeEnquiryHistory>(mergeSessionHistoryList);
                    DataTable mergeEnquirySessionDataTable = _csvWrapper.ConvertToDataTable<MergeEnquiryHistory>(mergeEnquiryList, MERGEENQUIRYSESSION);
                    if (mergeEnquirySessionDataTable != null && mergeEnquirySessionDataTable.Rows.Count > 0)
                    {
                        var lines = new List<string>();

                        //Removing undesirable columns and renaming as per the UI
                        mergeEnquirySessionDataTable.Columns.Remove(VICTIMPLAYERID);
                        mergeEnquirySessionDataTable.Columns.Remove(SURVIVORPLAYERID);
                        mergeEnquirySessionDataTable.Columns.Remove(MASSMERGEID);
                        mergeEnquirySessionDataTable.Columns[MERGEENQUIRYSESSIONID].ColumnName = "Merge Operation ID";
                        mergeEnquirySessionDataTable.Columns[ISMASSMERGERECORD].ColumnName = "Mass Merge";
                        mergeEnquirySessionDataTable.Columns[SURVIVORPLAYERUNIVERSALID].ColumnName = "Survivor Player ID";
                        mergeEnquirySessionDataTable.Columns[VICTIMPLAYERUNIVERSALID].ColumnName = "Victim Player ID";
                        mergeEnquirySessionDataTable.Columns[MASS_MERGE].SetOrdinal(1);
                        mergeEnquirySessionDataTable.Columns.Remove(TRANSACTION_DATETIME);
                        mergeEnquirySessionDataTable.Columns.Remove(ACTUAL_TRANSACTION_DATETIME);
                        mergeEnquirySessionDataTable.Columns[FORMATTED_ACTUAL_TRANSACTION_DATETIME].SetOrdinal(2);
                        mergeEnquirySessionDataTable.Columns[FORMATTED_ACTUAL_TRANSACTION_DATETIME].ColumnName = "Transaction Datetime";


                        string[] columnNames = mergeEnquirySessionDataTable.Columns.Cast<DataColumn>().
                                                          Select(column => column.ColumnName).
                                                          ToArray();

                        var header = string.Join(",", columnNames);
                        lines.Add(header);

                        var valueLines = mergeEnquirySessionDataTable.AsEnumerable()
                                           .Select(row => row.ItemArray.Select(y => DBNull.Value.Equals(y) ? y = "NULL" : y)
                                           .Select(x => x.ToString().Replace(",", "@@@")))
                                           .Select(x => string.Join(",", x));

                        lines.AddRange(valueLines);
                        if (valueLines.Any())
                        {

                            if (_csvWrapper.CreateCSV(lines, fileName, directoryPath))
                            {
                                _mergeUtilityWrapper.ShowMessage(EXPORT_SUCCESSFUL);
                            }
                            else
                            {
                                _mergeUtilityWrapper.ShowMessage(ERROR_WHILE_EXPORTING_THE_RECORDS);
                            }
                        }
                        else
                        {
                            _mergeUtilityWrapper.ShowMessage(NO_RECORDS_TO_EXPORT);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _loggingManagerWrapper.WriteError(ex.ToString());
                    _serviceClient.ErrorLog("Export", "MergeHistorySessionVM", ex.ToString());
                }
            }
            else
            {
                _mergeUtilityWrapper.ShowMessage(NO_RECORDS_TO_EXPORT);
            }
        }

        /// <summary>
        /// Determines whether this instance can export the specified parameter.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns>
        ///   <c>true</c> if this instance can export the specified parameter; otherwise, <c>false</c>.
        /// </returns>
        private bool CanExport(object param)
        {
            return true;
        }
        private void GetMergeEnquiryHistory(DateTimeOffset? startDate = null, DateTimeOffset? endDate = null, int? mergeStatus = null, int? mergeType = null, string users = null)
        {

            if (!mergeStatus.HasValue)
            {
                if (App.IsFailedMerge)
                {
                    MergeStatusFilter = MergeStatus.Failed;
                    mergeStatus = Convert.ToByte(MergeStatusFilter);
                }
                else
                    MergeStatusFilter = MergeStatus.All;
            }
            else
                MergeStatusFilter = (MergeStatus)mergeStatus;

            if (!mergeType.HasValue)
            {
                if (App.IsMassMerge)
                {
                    MergeOperationTypeFilter = MergeOperationType.MassMerge;
                }
                else
                {
                    MergeOperationTypeFilter = MergeOperationType.All;
                }
            }
            else
                MergeOperationTypeFilter = mergeType.Value == 0 ? MergeOperationType.All : (MergeOperationType)mergeType;

            DataTable dt = new DataTable { TableName = "MergeStatus" };
            if (MergeStatusFilter == MergeStatus.All)
            {

                dt.Columns.Add(new DataColumn("MergeStatusID", typeof(string)));
                dt.Rows.Add(Convert.ToByte(MergeStatus.Success));
                dt.Rows.Add(Convert.ToByte(MergeStatus.Pending));
                dt.Rows.Add(Convert.ToByte(MergeStatus.Failed));
                dt.Rows.Add(Convert.ToByte(MergeStatus.InProgress));
            }
            else
            {
                dt.Columns.Add(new DataColumn("MergeStatusID", typeof(string)));
                dt.Rows.Add(mergeStatus);
            }
            MergeHistoryRecords = new ObservableCollection<MergeEnquiryHistory>(_serviceClient.GetMergeSessionHistory(null, null, null, users, startDate,
                endDate, dt, Convert.ToInt32(MergeOperationTypeFilter), out totalItems, PageItem, Start));

            if (totalItems == 0 || start > totalItems)
                start = 0;

            if (Users == null || !Users.Any())
            {
                List<string> lstUsers = _serviceClient.GetUserList();

                if (lstUsers != null && lstUsers.Any())
                {
                    lstUsers.Sort();
                    foreach (string user in lstUsers)
                    {
                        Users.Add(new CheckedListVM(user));
                    }
                    if (userList.Count == 0)
                    {
                        foreach (var user in Users)
                        {
                            userList.Add(
                                new CheckedListVM(user.ItemName)
                                {
                                    IsChecked = user.IsChecked
                                });
                        }
                    }
                }
                userDataSource = Users;
                Users.ToList().ForEach(x => x.CheckBoxChecked += CheckBoxChecked);
            }
            var currentUser = Users.Where(u => u.ItemName.Equals(App.CurrentUserId, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

            if (!App.CanMergeViewAllOperations && currentUser != null)
            {
                _enquiryHistory = new ObservableCollection<MergeEnquiryHistory>(_enquiryHistory.Where(u => u.UserName == currentUser.ItemName));
            }
            else if (currentUser == null)
            {
                _enquiryHistory = new ObservableCollection<MergeEnquiryHistory>();
            }
            NotifyPropertyChanged("Start");
            NotifyPropertyChanged("End");
            NotifyPropertyChanged("TotalItems");
        }
        #endregion
    }
}
