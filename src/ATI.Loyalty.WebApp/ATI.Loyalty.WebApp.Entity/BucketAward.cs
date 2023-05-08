using System;

namespace Entity
{
    /// <summary>
    /// Bucket award object
    /// </summary>
    [Serializable]
    public class BucketAward
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public decimal Amount { get; set; }
        public decimal Remaining { get; set; }
        public string Status { get; set; }
        public string PropertyName { get; set; }
        public string CorpProps { get; set; }
        public Int32 BlackOut { get; set; }
        public long BucketAwardTypeId { get; set; }
        public string BucketView { get; set; }
        public string IsKiosk { get; set; }
        public string UniversalPlayerID { get; set; }
        public string PlayerName { get; set; }
        public long SourceTransactionId { get; set; }
        public int BucketViewId { get; set; }
        public string IsPrivate { get; set; }
    }

 
    public class BucketAwardViewBalances
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long ID { get; set; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { set; get; }
        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { set; get; }
        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        /// <value>
        /// The amount.
        /// </value>
        public string Amount { get; set; }
        /// <summary>
        /// Gets or sets the remaining.
        /// </summary>
        /// <value>
        /// The remaining.
        /// </value>
        public string Remaining { get; set; }
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName { get; set; }
        /// <summary>
        /// Gets or sets the black out.
        /// </summary>
        /// <value>
        /// The black out.
        /// </value>
        public Int32 BlackOut { get; set; }
        /// <summary>
        /// Gets or sets the bucket award type identifier.
        /// </summary>
        /// <value>
        /// The bucket award type identifier.
        /// </value>
        public long BucketAwardTypeId { get; set; }
        /// <summary>
        /// Gets or sets the bucket view.
        /// </summary>
        /// <value>
        /// The bucket view.
        /// </value>
        public string BucketView { get; set; }
        /// <summary>
        /// Gets or sets the is kiosk.
        /// </summary>
        /// <value>
        /// The is kiosk.
        /// </value>
        public string IsKiosk { get; set; }
        /// <summary>
        /// Gets or sets the universal player identifier.
        /// </summary>
        /// <value>
        /// The universal player identifier.
        /// </value>
        public string UniversalPlayerID { get; set; }
        /// <summary>
        /// Gets or sets the name of the player.
        /// </summary>
        /// <value>
        /// The name of the player.
        /// </value>
        public string PlayerName { get; set; }
        public int BucketViewId { get; set; }
        public string IsPrivate { get; set; }
    }

    /// <summary>
    /// Bucket Search Award Object
    /// </summary>
    [Serializable]
    public class SearchAward
    {
        public long AwardId { get; set; }
        public string AwardName { get; set; }
        public string AwardStartDate { get; set; }
        public string AwardEndDate { get; set; }
        public string BucketName { get; set; }
        public string AwardAmount { get; set; }
        public string PropertyNames { get; set; }
        public string CorpProps { get; set; }
        public string PrivateStatus { get; set; }
        public bool Active { get; set; }

    }
}
