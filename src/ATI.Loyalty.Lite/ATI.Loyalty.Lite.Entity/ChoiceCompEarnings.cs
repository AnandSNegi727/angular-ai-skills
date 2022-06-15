using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class ChoiceCompEarnings
    {
        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [DataMember]
        public long RowId { get; set; }
        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        /// <value>
        /// The transaction date.
        /// </value>
        [DataMember]
        public string TransactionDate { get; set; }
        /// <summary>
        /// Gets or sets the earnings.
        /// </summary>
        /// <value>
        /// The earnings.
        /// </value>
        [DataMember]
        public decimal Earnings { get; set; }
        /// <summary>
        /// Gets or sets the earnings displayed.
        /// </summary>
        /// <value>
        /// The earnings displayed.
        /// </value>
        [DataMember]
        public string EarningsDisplayed { get; set; }
        /// <summary>
        /// Gets or sets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        [DataMember]
        public List<ChoiceCompEarningsDetails> Transactions { get; set; }
    }

    [DataContract]
    public class ChoiceCompEarningsDetails
    {
        /// <summary>
        /// Gets or sets the trans date.
        /// </summary>
        /// <value>
        /// The trans date.
        /// </value>
        [DataMember]
        public DateTime TransDate { get; set; }
        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        /// <value>
        /// The transaction date.
        /// </value>
        [DataMember]
        public string TransactionDate { get; set; }
        /// <summary>
        /// Gets or sets the name of the transaction type.
        /// </summary>
        /// <value>
        /// The name of the transaction type.
        /// </value>
        [DataMember]
        public string TransactionTypeName { get; set; }
        /// <summary>
        /// Gets or sets the earned.
        /// </summary>
        /// <value>
        /// The earned.
        /// </value>
        [DataMember]
        public decimal Earned { get; set; }
        /// <summary>
        /// Gets or sets the earned displayed.
        /// </summary>
        /// <value>
        /// The earned displayed.
        /// </value>
        [DataMember]
        public string EarnedDisplayed { get; set; }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        [DataMember]
        public string PropertyName { get; set; }
        /// <summary>
        /// Gets or sets the bucket type identifier.
        /// </summary>
        /// <value>
        /// The bucket type identifier.
        /// </value>
        [DataMember]
        public long BucketTypeID { get; set; }
        /// <summary>
        /// Gets or sets the detail identifier.
        /// </summary>
        /// <value>
        /// The detail identifier.
        /// </value>
        [DataMember]
        public long DetailID { get; set; }
        /// <summary>
        /// Gets or sets the name of the rewards rule.
        /// </summary>
        /// <value>
        /// The name of the rewards rule.
        /// </value>
        [DataMember]
        public string RewardsRuleName { get; set; }
    }
}
