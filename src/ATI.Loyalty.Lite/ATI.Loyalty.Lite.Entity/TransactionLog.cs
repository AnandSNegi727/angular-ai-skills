using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{    
    [DataContract]
    public class PlayerTransactionLogs : INotifyPropertyChanged
    {

        /// <summary>
        /// The user transaction log identifier
        /// </summary>
        [DataMember]
        private long _UserTransactionLogId;
        /// <summary>
        /// Gets or sets the user transaction log identifier.
        /// </summary>
        /// <value>
        /// The user transaction log identifier.
        /// </value>
        [DataMember]
        public long UserTransactionLogId
        {
            get { return _UserTransactionLogId; }
            set
            {
                _UserTransactionLogId = value;
                NotifyPropertyChanged("UserTransactionLogId");
            }
        }

        /// <summary>
        /// The transaction date
        /// </summary>
        [DataMember]
        private DateTime _TransactionDate;
        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        /// <value>
        /// The transaction date.
        /// </value>
        [DataMember]
        public DateTime TransactionDate
        {
            get { return _TransactionDate; }
            set
            {
                _TransactionDate = value;
                NotifyPropertyChanged("TransactionDate");
            }
        }

        /// <summary>
        /// The transaction
        /// </summary>
        [DataMember]
        private string _Transaction;
        /// <summary>
        /// Gets or sets the transaction.
        /// </summary>
        /// <value>
        /// The transaction.
        /// </value>
        [DataMember]
        public string Transaction
        {
            get { return _Transaction; }
            set
            {
                _Transaction = value;
                NotifyPropertyChanged("Transaction");
            }
        }


        /// <summary>
        /// The gaming date
        /// </summary>
        [DataMember]
        private DateTime _GamingDate;
        /// <summary>
        /// Gets or sets the gaming date.
        /// </summary>
        /// <value>
        /// The gaming date.
        /// </value>
        [DataMember]
        public DateTime GamingDate
        {
            get { return _GamingDate; }
            set
            {
                _GamingDate = value;
                NotifyPropertyChanged("GamingDate");
            }
        }

        /// <summary>
        /// The user identifier
        /// </summary>
        [DataMember]
        private string _UserId;
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        [DataMember]
        public string UserId
        {
            get { return _UserId; }
            set
            {
                _UserId = value;
                NotifyPropertyChanged("UserId");
            }
        }

        /// <summary>
        /// The player identifier
        /// </summary>
        [DataMember]
        private string _PlayerId;
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        [DataMember]
        public string PlayerId
        {
            get { return _PlayerId; }
            set
            {
                _PlayerId = value;
                NotifyPropertyChanged("PlayerId");
            }
        }

        /// <summary>
        /// The user transaction type identifier
        /// </summary>
        [DataMember]
        private long _UserTransactionTypeId;
        /// <summary>
        /// Gets or sets the user transaction type identifier.
        /// </summary>
        /// <value>
        /// The user transaction type identifier.
        /// </value>
        [DataMember]
        public long UserTransactionTypeId
        {
            get { return _UserTransactionTypeId; }
            set
            {
                _UserTransactionTypeId = value;
                NotifyPropertyChanged("UserTransactionTypeId");
            }
        }

        /// <summary>
        /// The property identifier
        /// </summary>
        [DataMember]
        private long _PropertyId;
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        [DataMember]
        public long PropertyId
        {
            get { return _PropertyId; }
            set
            {
                _PropertyId = value;
                NotifyPropertyChanged("PropertyId");
            }
        }

        /// <summary>
        /// The entity identifier
        /// </summary>
        [DataMember]
        private string _EntityId;
        /// <summary>
        /// Gets or sets the entity identifier.
        /// </summary>
        /// <value>
        /// The entity identifier.
        /// </value>
        [DataMember]
        public string EntityId
        {
            get { return _EntityId; }
            set
            {
                _EntityId = value;
                NotifyPropertyChanged("EntityId");
            }
        }

        /// <summary>
        /// The source
        /// </summary>
        [DataMember]
        private string _Source;
        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [DataMember]
        public string Source
        {
            get { return _Source; }
            set
            {
                _Source = value;
                NotifyPropertyChanged("Source");
            }
        }

        /// <summary>
        /// The authorizer identifier
        /// </summary>
        [DataMember]
        private string _AuthorizerId;
        /// <summary>
        /// Gets or sets the authorizer identifier.
        /// </summary>
        /// <value>
        /// The authorizer identifier.
        /// </value>
        [DataMember]
        public string AuthorizerId
        {
            get { return _AuthorizerId; }
            set
            {
                _AuthorizerId = value;
                NotifyPropertyChanged("AuthorizerId");
            }
        }

        /// <summary>
        /// The corp property code
        /// </summary>
        [DataMember]
        private string _CorpPropCode;
        /// <summary>
        /// Gets or sets the corp property code.
        /// </summary>
        /// <value>
        /// The corp property code.
        /// </value>
        [DataMember]
        public string CorpPropCode
        {
            get { return _CorpPropCode; }
            set
            {
                _CorpPropCode = value;
                NotifyPropertyChanged("CorpPropCode");
            }
        }

        /// <summary>
        /// The property name
        /// </summary>
        [DataMember]
        private string _PropertyName;
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        [DataMember]
        public string PropertyName
        {
            get { return _PropertyName; }
            set
            {
                _PropertyName = value;
                NotifyPropertyChanged("PropertyName");
            }
        }

        /// <summary>
        /// The has child
        /// </summary>
        [DataMember]
        private bool _HasChild = false;
        /// <summary>
        /// Gets or sets a value indicating whether this instance has child.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has child; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool HasChild
        {
            get { return _HasChild; }
            set
            {
                _HasChild = value;
                NotifyPropertyChanged("HasChild");
            }
        }

        /// <summary>
        /// The transactions
        /// </summary>
        [DataMember]
        private ObservableCollection<PlayerTransactionLogDetails> _Transactions;
        /// <summary>
        /// Gets or sets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        [DataMember]
        public ObservableCollection<PlayerTransactionLogDetails> Transactions
        {
            get { return _Transactions; }
            set
            {
                _Transactions = value;
                NotifyPropertyChanged("Transactions");
            }
        }

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// Notifies the property changed.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        private void NotifyPropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

    }
   
    [DataContract]
    public class PlayerTransactionLogDetails : INotifyPropertyChanged
    {

        /// <summary>
        /// The user transaction log details identifier
        /// </summary>
        [DataMember]
        private long _UserTransactionLogDetailsId;
        /// <summary>
        /// Gets or sets the user transaction log details identifier.
        /// </summary>
        /// <value>
        /// The user transaction log details identifier.
        /// </value>
        [DataMember]
        public long UserTransactionLogDetailsId
        {
            get { return _UserTransactionLogDetailsId; }
            set
            {
                _UserTransactionLogDetailsId = value;
                NotifyPropertyChanged("UserTransactionLogDetailsId");
            }
        }

        /// <summary>
        /// The user transaction log identifier
        /// </summary>
        [DataMember]
        private long _UserTransactionLogId;
        /// <summary>
        /// Gets or sets the user transaction log identifier.
        /// </summary>
        /// <value>
        /// The user transaction log identifier.
        /// </value>
        [DataMember]
        public long UserTransactionLogId
        {
            get { return _UserTransactionLogId; }
            set
            {
                _UserTransactionLogId = value;
                NotifyPropertyChanged("UserTransactionLogId");
            }
        }

        /// <summary>
        /// The field name
        /// </summary>
        [DataMember]
        private string _FieldName;
        /// <summary>
        /// Gets or sets the name of the field.
        /// </summary>
        /// <value>
        /// The name of the field.
        /// </value>
        [DataMember]
        public string FieldName
        {
            get { return _FieldName; }
            set
            {
                _FieldName = value;
                NotifyPropertyChanged("FieldName");
            }
        }

        /// <summary>
        /// From
        /// </summary>
        [DataMember]
        private string _From;
        /// <summary>
        /// Gets or sets from.
        /// </summary>
        /// <value>
        /// From.
        /// </value>
        [DataMember]
        public string From
        {
            get { return _From; }
            set
            {
                decimal fromValue;
                if (Decimal.TryParse(value, out fromValue))
                {
                    _From = Math.Round(fromValue, 2).ToString();
                }else
                {
                    _From = value;
                }
                NotifyPropertyChanged("From");
            }
        }

        /// <summary>
        /// To
        /// </summary>
        [DataMember]
        private string _To;
        /// <summary>
        /// Gets or sets to.
        /// </summary>
        /// <value>
        /// To.
        /// </value>
        [DataMember]
        public string To
        {
            get { return _To; }
            set
            {
                decimal toValue;
                if (Decimal.TryParse(value, out toValue))
                {
                    _To = Math.Round(toValue, 2).ToString();
                }
                else
                {
                    _To = value;
                }
                NotifyPropertyChanged("To");
            }
        }

        /// <summary>
        /// The approved by
        /// </summary>
        [DataMember]
        private string _ApprovedBy;
        /// <summary>
        /// Gets or sets the approved by.
        /// </summary>
        /// <value>
        /// The approved by.
        /// </value>
        [DataMember]
        public string ApprovedBy
        {
            get { return _ApprovedBy; }
            set
            {
                _ApprovedBy = value;
                NotifyPropertyChanged("ApprovedBy");
            }
        }

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// Notifies the property changed.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        private void NotifyPropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

    }
}
