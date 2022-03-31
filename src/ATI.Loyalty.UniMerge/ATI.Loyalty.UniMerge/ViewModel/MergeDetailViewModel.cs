using OasisLoyalty.UniMergeService.Shared.Entities;
using OasisLoyalty.UniMergeService.Shared.Interfaces;
using QuickMerge.Common;
using QuickMerge.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace QuickMerge.ViewModel
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="QuickMerge.Common.ViewModelBase" />
    public class MergeDetailViewModel : ViewModelBase
    {
        #region Private Constants
        /// <summary>
        /// The penidng
        /// </summary>
        private const string PENIDNG = "Pending";
        /// <summary>
        /// The success
        /// </summary>
        private const string SUCCESS = "Success";
        /// <summary>
        /// The failed
        /// </summary>
        private const string FAILED = "Failed";
        #endregion

        #region Private Variables
        /// <summary>
        /// The detail
        /// </summary>
        private MergeTransactionDetail _detail;
        /// <summary>
        /// The service client
        /// </summary>
        private IUniMergeWebService _serviceClient = null;

        /// <summary>
        /// The logging manager wrapper
        /// </summary>
        private ILoggingManagerWrapper _loggingManagerWrapper;
        #endregion

        #region Public Events
        /// <summary>
        /// Occurs when [merge details changed].
        /// </summary>
        public event EventHandler MergeDetailsChanged;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeDetailViewModel" /> class.
        /// </summary>
        /// <param name="detail">The detail.</param>
        public MergeDetailViewModel(MergeTransactionDetail detail)
        {
            _loggingManagerWrapper = new LoggingManagerWrapper();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();

            _detail = detail;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MergeDetailViewModel" /> class.
        /// </summary>
        /// <param name="mergeTransactionDetail">The merge transaction detail.</param>
        /// <param name="serviceClient">The service client.</param>
        /// <param name="loggingManagerWrapper">The logging manager wrapper.</param>
        public MergeDetailViewModel(MergeTransactionDetail mergeTransactionDetail, IUniMergeWebService serviceClient, ILoggingManagerWrapper loggingManagerWrapper)
        {
            _detail = mergeTransactionDetail;
            _serviceClient = serviceClient;
            _loggingManagerWrapper = loggingManagerWrapper;
        }
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the merge action identifier.
        /// </summary>
        /// <value>
        /// The merge action identifier.
        /// </value>
        public long MergeActionId
        {
            get { return _detail.MergeActionId; }
            set
            {
                _detail.MergeActionId = value;
                NotifyPropertyChanged("MergeActionId");
            }
        }

        /// <summary>
        /// Gets or sets the merge enquiry session identifier.
        /// </summary>
        /// <value>
        /// The merge enquiry session identifier.
        /// </value>
        public long MergeEnquirySessionId
        {
            get
            {
                return _detail.MergeEnquirySessionId;
            }
            set
            {
                _detail.MergeEnquirySessionId = value;
                NotifyPropertyChanged("MergeEnquirySessionId");
            }
        }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public int PropertyId
        {
            get
            {
                return _detail.PropertyId;
            }

            set
            {
                _detail.PropertyId = value;
                NotifyPropertyChanged("PropertyId");
            }
        }

        /// <summary>
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public string Action
        {
            get
            {
                return _detail.Action;
            }
            set
            {
                _detail.Action = value;
                NotifyPropertyChanged("Action");
            }

        }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status
        {
            get
            {
                return _detail.Status;

            }
            set
            {
                _detail.Status = value;
                NotifyPropertyChanged("Status");
            }
        }

        /// <summary>
        /// Gets or sets the victim player identifier.
        /// </summary>
        /// <value>
        /// The victim player identifier.
        /// </value>
        public long VictimPlayerId
        {
            get
            {
                return _detail.VictimPlayerId;
            }
            set
            {
                _detail.VictimPlayerId = value;
                NotifyPropertyChanged("VictimPlayerId");
            }
        }

        /// <summary>
        /// Gets or sets the survivor player identifier.
        /// </summary>
        /// <value>
        /// The survivor player identifier.
        /// </value>
        public long SurvivorPlayerId
        {
            get
            {
                return _detail.SurvivorPlayerId;
            }
            set
            {
                _detail.SurvivorPlayerId = value;
                NotifyPropertyChanged("SurvivorPlayerId");
            }
        }


        /// <summary>
        /// Gets or sets the long status.
        /// </summary>
        /// <value>
        /// The long status.
        /// </value>
        public string LongStatus
        {
            get
            {
                return _detail.LongStatus;
            }
            set
            {
                _detail.LongStatus = value;
                NotifyPropertyChanged("LongStatus");
            }
        }

        /// <summary>
        /// Gets or sets the outbound transaction identifier.
        /// </summary>
        /// <value>
        /// The outbound transaction identifier.
        /// </value>
        public long OutboundTransactionId
        {
            get
            {
                return _detail.OutboundTransactionId;
            }
            set
            {
                _detail.OutboundTransactionId = value;
                NotifyPropertyChanged("OutboundTransactionId");
            }
        }

        /// <summary>
        /// Gets or sets the reason comment.
        /// </summary>
        /// <value>
        /// The reason comment.
        /// </value>
        public string ReasonComment
        {
            get
            {
                return _detail.ReasonComment;
            }
            set
            {
                _detail.ReasonComment = value;
                NotifyPropertyChanged("ReasonComment");
            }
        }

        /// <summary>
        /// Gets or sets the row status.
        /// </summary>
        /// <value>
        /// The row status.
        /// </value>
        public string RowStatus
        {
            get
            {
                return _detail.RowStatus;
            }
            set
            {
                _detail.RowStatus = value;
                NotifyPropertyChanged("RowStatus");
            }
        }

        /// <summary>
        /// Gets or sets the transaction date time.
        /// </summary>
        /// <value>
        /// The transaction date time.
        /// </value>
        public DateTimeOffset TransactionDateTime
        {
            get
            {
                return _detail.TransactionDateTime;
            }
            set
            {
                _detail.TransactionDateTime = value;
                NotifyPropertyChanged("TransactionDateTime");
            }
        }

        /// <summary>
        /// Gets or sets the last updated date time.
        /// </summary>
        /// <value>
        /// The last updated date time.
        /// </value>
        public DateTime LastUpdatedDateTime
        {
            get
            {
                return _detail.LastUpdatedDateTime;
            }
            set
            {
                _detail.LastUpdatedDateTime = value;
                NotifyPropertyChanged("LastUpdatedDateTime");
            }
        }
        /// <summary>
        /// Gets or sets the merge detail identifier.
        /// </summary>
        /// <value>
        /// The merge detail identifier.
        /// </value>
        public long MergeDetailID
        {
            get
            {
                return _detail.MergeDetailID;
            }
            set
            {
                _detail.MergeDetailID = value;
                NotifyPropertyChanged("MergeDetailID");
            }
        }
        /// <summary>
        /// Gets or sets the reference entity.
        /// </summary>
        /// <value>
        /// The reference entity.
        /// </value>
        public string ReferenceEntity
        {
            get
            {
                return _detail.ReferenceEntity;
            }
            set
            {
                _detail.ReferenceEntity = value;
                NotifyPropertyChanged("ReferenceEntity");
            }
        }
        /// <summary>
        /// Gets or sets the reference identifier.
        /// </summary>
        /// <value>
        /// The reference identifier.
        /// </value>
        public long ReferenceID
        {
            get
            {
                return _detail.ReferenceID;
            }
            set
            {
                _detail.ReferenceID = value;
                NotifyPropertyChanged("ReferenceID");
            }
        }
        /// <summary>
        /// Gets or sets the manual retry count.
        /// </summary>
        /// <value>
        /// The manual retry count.
        /// </value>
        public long ManualRetryCount
        {
            get
            {
                return _detail.ManualRetryCount;
            }
            set
            {
                _detail.ManualRetryCount = value;
                NotifyPropertyChanged("ManualRetryCount");
            }
        }
        /// <summary>
        /// Gets or sets a value indicating whether this instance can retry.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance can retry; otherwise, <c>false</c>.
        /// </value>
        public bool CanRetry
        {
            get
            {
                return _detail.CanRetry;
            }
            set
            {
                _detail.CanRetry = value;
                NotifyPropertyChanged("CanRetry");
            }
        }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName
        {
            get
            {
                return _detail.PropertyName;
            }

            set
            {
                _detail.PropertyName = value;
                NotifyPropertyChanged("PropertyName");
            }
        }
        /// <summary>
        /// Gets or sets the victim universal player identifier.
        /// </summary>
        /// <value>
        /// The victim universal player identifier.
        /// </value>
        public string VictimUniversalPlayerID
        {
            get
            {
                return _detail.VictimUniversalPlayerID;
            }
            set
            {
                _detail.VictimUniversalPlayerID = value;
                NotifyPropertyChanged("VictimUniversalPlayerID");
            }
        }
        /// <summary>
        /// Gets or sets the survivor universal player identifier.
        /// </summary>
        /// <value>
        /// The survivor universal player identifier.
        /// </value>
        public string SurvivorUniversalPlayerID
        {
            get
            {
                return _detail.SurvivorUniversalPlayerID;
            }
            set
            {
                _detail.SurvivorUniversalPlayerID = value;
                NotifyPropertyChanged("SurvivorUniversalPlayerID");
            }
        }
        /// <summary>
        /// Gets or sets the action description.
        /// </summary>
        /// <value>
        /// The action description.
        /// </value>
        public string ActionDescription
        {
            get
            {
                return _detail.ActionDescription;
            }
            set
            {
                _detail.ActionDescription = value;
                NotifyPropertyChanged("ActionDescription");
            }
        }

        /// <summary>
        /// Gets or sets the actual transaction date time.
        /// </summary>
        /// <value>
        /// The actual transaction date time.
        /// </value>
        public DateTime ActualTransactionDateTime
        {
            get { return TransactionDateTime.LocalDateTime; }
        }

        /// <summary>
        /// Gets the formatted actual transaction date time.
        /// </summary>
        /// <value>
        /// The formatted actual transaction date time.
        /// </value>
        public string FormattedActualTransactionDateTime
        {
            get
            {
                return string.Format("{0:g}", TransactionDateTime.LocalDateTime);
            }
        }

        /// <summary>
        /// The retry
        /// </summary>
        private RelayCommand _retryCommand;
        /// <summary>
        /// Gets or sets the retry.
        /// </summary>
        /// <value>
        /// The retry.
        /// </value>
        public RelayCommand RetryCommand
        {
            get
            {
                if (_retryCommand == null)
                {
                    _retryCommand = new RelayCommand(Retry, CanRetryCommand);
                }
                return _retryCommand;
            }
            set
            {
                if (_retryCommand == value)
                {
                    return;
                }
                _retryCommand = value;
            }
        }
        #endregion

        #region Relay Methods
        /// <summary>
        /// Validates the retry.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns></returns>
        private bool CanRetryCommand(object param)
        {
            return true;
        }
        /// <summary>
        /// Processes the retry.
        /// </summary>
        /// <param name="param">The parameter.</param>
        private void Retry(object param)
        {
            try
            {
                if (param != null)
                {
                    MergeTransactionDetail mrgTransactionDetail = new MergeTransactionDetail();
                    mrgTransactionDetail.MergeActionId = MergeActionId;
                    mrgTransactionDetail.Status = PENIDNG;
                    mrgTransactionDetail.ManualRetryCount = ManualRetryCount + 1;
                    mrgTransactionDetail.PropertyId = PropertyId;
                    mrgTransactionDetail.ReasonComment = string.Empty;

                    _serviceClient.InsertUpdateMergeAction(mrgTransactionDetail, mrgTransactionDetail.PropertyId);

                    while (true)
                    {
                        List<MergeTransactionDetail> lstMergeTransaction = _serviceClient.GetAllActiveTransactions(100, null, null, null, MergeActionId, null);
                        if (lstMergeTransaction != null && lstMergeTransaction.Any())
                        {
                            string status = lstMergeTransaction[0].Status;
                            if (status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase) || status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase))
                            {
                                ReasonComment = lstMergeTransaction[0].ReasonComment;
                                ManualRetryCount = lstMergeTransaction[0].ManualRetryCount;
                                Status = lstMergeTransaction[0].Status;
                                CanRetry = status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)|| status.Equals("In Progress", StringComparison.InvariantCultureIgnoreCase) || lstMergeTransaction[0].ManualRetryCount >= App.ConfigValues.MaximumManualRetryCount ? false : true;

                                MergeDetailsChanged?.Invoke(this, null);

                                return;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _loggingManagerWrapper.WriteError(ex.ToString());
                _serviceClient.ErrorLog("ProcessRetry", "MergeDetailViewModel", ex.ToString());
            }
        }
        #endregion
    }
}
