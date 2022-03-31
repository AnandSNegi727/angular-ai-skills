using OasisLoyalty.UniMergeService.Shared.Entities;
using OasisLoyalty.UniMergeService.Shared.Interfaces;
using QuickMerge.Common;
using QuickMerge.Entities;
using QuickMerge.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace QuickMerge.ViewModel
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="QuickMerge.Common.ViewModelBase" />
    public class MergeActionDetailVM : ViewModelBase
    {
        #region Private Constants
        /// <summary>
        /// The success
        /// </summary>
        private const string SUCCESS = "Success";
        /// <summary>
        /// The pending
        /// </summary>
        private const string PENDING = "Pending";
        /// <summary>
        /// The inprogress
        /// </summary>
        private const string INPROGRESS = "In Progress";
        /// <summary>
        /// The failed
        /// </summary>
        private const string FAILED = "Failed";

        private const string UnMerge = "D";
        private const string PropertyUnMerge = "P";
        private const string UniverseUnMerge = "!";
        #endregion

        #region Private Variables
        /// <summary>
        /// The service client
        /// </summary>
        private IUniMergeWebService _serviceClient = null;
        /// <summary>
        /// The logging manager wrapper
        /// </summary>
        private ILoggingManagerWrapper _loggingManagerWrapper = null;
        /// <summary>
        /// The merge utility wrapper
        /// </summary>
        private IMergeUtlityWrapper _mergeUtilityWrapper;
        #endregion

        #region Property Declaration
        /// <summary>
        /// The records
        /// </summary>
        private ObservableCollection<MergeDetailViewModel> _records;

        /// <summary>
        /// Gets or sets the records.
        /// </summary>
        /// <value>
        /// The records.
        /// </value>
        public ObservableCollection<MergeDetailViewModel> Records
        {
            get
            {
                return _records;
            }
            set
            {
                if (value != _records)
                {
                    _records = value;
                    this.NotifyPropertyChanged("Records");
                    this.NotifyPropertyChanged("IsRetryAllVisible");
                }
            }
        }

        /// <summary>
        /// The merge enquiry session identifier
        /// </summary>
        private long _mergeEnquirySessionID;

        /// <summary>
        /// Gets or sets the merge enquiry session identifier.
        /// </summary>
        /// <value>
        /// The merge enquiry session identifier.
        /// </value>
        public long MergeEnquirySessionID
        {
            get
            {
                return _mergeEnquirySessionID;
            }
            set
            {
                if (value != _mergeEnquirySessionID)
                {
                    _mergeEnquirySessionID = value;
                    this.NotifyPropertyChanged("MergeEnquirySessionID");
                }
            }
        }

        /// <summary>
        /// The is retry all visible
        /// </summary>
        private Visibility _isRetryAllVisible;
        /// <summary>
        /// Gets or sets the is retry all visible.
        /// </summary>
        /// <value>
        /// The is retry all visible.
        /// </value>
        public Visibility IsRetryAllVisible
        {
            get
            {
                return _isRetryAllVisible;
            }
            set
            {
                _isRetryAllVisible = value;
                NotifyPropertyChanged("IsRetryAllVisible");
            }
        }

        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeActionDetailVM" /> class.
        /// </summary>
        public MergeActionDetailVM()
        {
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
            _loggingManagerWrapper = new LoggingManagerWrapper();
            _mergeUtilityWrapper = new MergeUtlityWrapper();
            try
            {
                MergeEnquirySessionID = App.SingleMerge.MergeEnquirySessionId;
                if (MergeEnquirySessionID > 0)
                {
                    List<MergeTransactionDetail> lstMergeTransaction = _serviceClient.GetAllActiveTransactions(100, null, null, MergeEnquirySessionID, null, null);
                    List<MergeDetailViewModel> lstMergeTransactionViewModel = new List<MergeDetailViewModel>();

                    foreach (MergeTransactionDetail mergeTransaction in lstMergeTransaction)
                    {
                        if (mergeTransaction.ManualRetryCount < App.ConfigValues.MaximumManualRetryCount)
                            mergeTransaction.CanRetry = (mergeTransaction.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)) || mergeTransaction.Status.Equals("In Progress", StringComparison.InvariantCultureIgnoreCase) ? false : true;
                        MergeDetailViewModel detailViewModel = new MergeDetailViewModel(mergeTransaction);
                        detailViewModel.MergeDetailsChanged += HandleRecordChangedEvent;
                        lstMergeTransactionViewModel.Add(detailViewModel);
                    }
                    
                    if (App.IsUnmergeTransaction)
                    {
                        lstMergeTransactionViewModel = lstMergeTransactionViewModel.Where(x => x.Action.Equals(UnMerge, StringComparison.InvariantCultureIgnoreCase) || x.Action.Equals(PropertyUnMerge, StringComparison.InvariantCultureIgnoreCase) || x.Action.Equals(UniverseUnMerge, StringComparison.InvariantCultureIgnoreCase)).ToList();
                    }

                    Records = new ObservableCollection<MergeDetailViewModel>(lstMergeTransactionViewModel);
                }
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("MergeActionDetailVM", "MergeActionDetailVM", ex.ToString());
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MergeActionDetailVM" /> class.
        /// </summary>
        /// <param name="serviceClient">The service client.</param>
        /// <param name="loggingManagerWrapper">The logging manager wrapper.</param>
        /// <param name="mergeUtilityWrapper">The merge utility wrapper.</param>
        public MergeActionDetailVM(IUniMergeWebService serviceClient, ILoggingManagerWrapper loggingManagerWrapper, IMergeUtlityWrapper mergeUtilityWrapper)
        {
            _serviceClient = serviceClient;
            _loggingManagerWrapper = loggingManagerWrapper;
            _mergeUtilityWrapper = mergeUtilityWrapper;
        }
        #endregion

        #region Relay Commands
        /// <summary>
        /// The close
        /// </summary>
        private RelayCommand _closeCommand;
        /// <summary>
        /// The retry all
        /// </summary>
        private RelayCommand _retryAllCommand;
        /// <summary>
        /// Gets or sets the close.
        /// </summary>
        /// <value>
        /// The close.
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
            set
            {
                if (_closeCommand == value)
                {
                    return;
                }
                _closeCommand = value;
            }
        }
        /// <summary>
        /// Gets or sets the retry all.
        /// </summary>
        /// <value>
        /// The retry all.
        /// </value>
        public RelayCommand RetryAllCommand
        {
            get
            {
                if (_retryAllCommand == null)
                {
                    _retryAllCommand = new RelayCommand(RetryAll, CanRetryAll);
                }
                return _retryAllCommand;
            }
            set
            {
                if (_retryAllCommand == value)
                {
                    return;
                }
                _retryAllCommand = value;
            }
        }

        #endregion

        #region Command Methods
        /// <summary>
        /// Validates the close.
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
        /// Processes the close.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void Close(object param)
        {
            try
            {
                _mergeUtilityWrapper.HidePopUpControl();
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("ProcessClose", "MergeActionDetailVM", ex.ToString());
            }
        }
        /// <summary>
        /// Validates the retry all.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns>
        ///   <c>true</c> if this instance [can retry all] the specified parameter; otherwise, <c>false</c>.
        /// </returns>
        private bool CanRetryAll(object param)
        {
            bool canRetry = Records.Any(x => x.CanRetry);
            IsRetryAllVisible = canRetry ? Visibility.Visible : Visibility.Collapsed;

            return canRetry;
        }

        /// <summary>
        /// Handles the record changed event.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void HandleRecordChangedEvent(object sender, EventArgs args)
        {
            List<MergeTransactionDetail> lstMergeTransaction = _serviceClient.GetAllActiveTransactions(100, null, null, MergeEnquirySessionID, null, null);
            List<MergeDetailViewModel> lstMergeTransactionViewModel = new List<MergeDetailViewModel>();

            foreach (MergeTransactionDetail mergeTransaction in lstMergeTransaction)
            {
                if (mergeTransaction.ManualRetryCount < App.ConfigValues.MaximumManualRetryCount)
                    mergeTransaction.CanRetry = (mergeTransaction.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)) || mergeTransaction.Status.Equals("In Progress", StringComparison.InvariantCultureIgnoreCase) ? false : true;
                MergeDetailViewModel detailViewModel = new MergeDetailViewModel(mergeTransaction);
                detailViewModel.MergeDetailsChanged += HandleRecordChangedEvent;
                lstMergeTransactionViewModel.Add(detailViewModel);
            }
            if (App.IsUnmergeTransaction)
            {
                lstMergeTransactionViewModel = lstMergeTransactionViewModel.Where(x => x.Action.Equals(UnMerge, StringComparison.InvariantCultureIgnoreCase) || x.Action.Equals(PropertyUnMerge, StringComparison.InvariantCultureIgnoreCase) || x.Action.Equals(UniverseUnMerge, StringComparison.InvariantCultureIgnoreCase)).ToList();
            }
            Records.ToList().ForEach(x => x.MergeDetailsChanged -= HandleRecordChangedEvent);
            Records = new ObservableCollection<MergeDetailViewModel>(lstMergeTransactionViewModel as List<MergeDetailViewModel>);
        }

        /// <summary>
        /// Processes the retry all.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void RetryAll(object param)
        {
            bool retry = false;

            try
            {
                List<MergeTransactionDetail> lstMergeTransaction = _serviceClient.GetAllActiveTransactions(100, null, null, MergeEnquirySessionID, null, null);
                if (lstMergeTransaction != null && lstMergeTransaction.Any())
                {
                    lstMergeTransaction = lstMergeTransaction.Where(x => x.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase)).ToList();

                    foreach (MergeTransactionDetail mergeTransaction in lstMergeTransaction)
                    {
                        if (mergeTransaction.ManualRetryCount < App.ConfigValues.MaximumManualRetryCount)
                        {
                            retry = true;
                            mergeTransaction.Status = PENDING;
                            mergeTransaction.ManualRetryCount = mergeTransaction.ManualRetryCount + 1;
                            _serviceClient.InsertUpdateMergeAction(mergeTransaction, mergeTransaction.PropertyId);
                        }
                    }
                }

                while (retry)
                {
                    List<MergeTransactionDetail> updatedList = _serviceClient.GetAllActiveTransactions(100, null, null, MergeEnquirySessionID, null, null);
                    List<MergeDetailViewModel> updatedViewModelList = new List<MergeDetailViewModel>();
                    if (updatedList != null && updatedList.Any())
                    {
                        if (!updatedList.Where(x => x.Status.Equals(INPROGRESS, StringComparison.InvariantCultureIgnoreCase)).ToList().Any() && !updatedList.Where(x => x.Status.Equals(PENDING, StringComparison.InvariantCultureIgnoreCase)).ToList().Any())
                        {
                            foreach (MergeTransactionDetail mergeTransaction in updatedList)
                            {
                                if (mergeTransaction.ManualRetryCount < App.ConfigValues.MaximumManualRetryCount)
                                    mergeTransaction.CanRetry = (mergeTransaction.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)) ? false : true;
                                MergeDetailViewModel detailViewModel = new MergeDetailViewModel(mergeTransaction);
                                updatedViewModelList.Add(detailViewModel);
                            }
                            if (App.IsUnmergeTransaction)
                            {
                                updatedViewModelList = updatedViewModelList.Where(x => x.Action.Equals(UnMerge, StringComparison.InvariantCultureIgnoreCase) || x.Action.Equals(PropertyUnMerge, StringComparison.InvariantCultureIgnoreCase) || x.Action.Equals(UniverseUnMerge, StringComparison.InvariantCultureIgnoreCase)).ToList();
                            }
                            Records = new ObservableCollection<MergeDetailViewModel>(updatedViewModelList as List<MergeDetailViewModel>);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("ProcessRetryAll", "MergeActionDetailVM", ex.ToString());
            }
        }
        #endregion
    }
}
