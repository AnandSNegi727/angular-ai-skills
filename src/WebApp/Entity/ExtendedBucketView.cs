using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    [Serializable]
    public class ExtendedBucketView
    {
        /// <summary>
        /// Gets or sets the Bucket View Identifier.
        /// </summary>
        /// <value>
        /// The Bucket View Identifier.
        /// </value>
        public int BucketViewID { set; get; }
        /// <summary>
        /// Gets or sets the Bucket Type Identifier.
        /// </summary>
        /// <value>
        /// The Bucket Type Identifier.
        /// </value>
        public short BucketTypeID { set; get; }
        /// <summary>
        /// Gets or sets the Bucket List.
        /// </summary>
        /// <value>
        /// The Bucket List.
        /// </value>
        public string Buckets { set; get; }
        /// <summary>
        /// Gets or sets the Bucket View Name.
        /// </summary>
        /// <value>
        /// The Bucket View Name.
        /// </value>
        public string Name { set; get; }
        /// <summary>
        /// Gets or sets the Bucket View XML Name.
        /// </summary>
        /// <value>
        /// The Bucket View XML Name.
        /// </value>
        public string XMLName { set; get; }
        /// <summary>
        /// Gets or sets the Active Flag.
        /// </summary>
        /// <value>
        /// The Active Flag.
        /// </value>
        public bool Active { set; get; }
        /// <summary>
        /// Gets or sets the Visible Flag.
        /// </summary>
        /// <value>
        /// The Visible Flag.
        /// </value>
        public bool Visible { set; get; }
        /// <summary>
        /// Gets or sets the tiers.
        /// </summary>
        /// <value>
        /// The bucket view tier.
        /// </value>
        public List<ExtendedBucketViewTier> tier_list { set; get; }
        /// <summary>
        /// Gets or sets the Inserted By.
        /// </summary>
        /// <value>
        /// The Inserted By.
        /// </value>
        public string InsertedBy { set; get; }
        /// <summary>
        /// Gets or sets the Updated By.
        /// </summary>
        /// <value>
        /// The Updated By.
        /// </value>
        public string UpdatedBy { set; get; }
    }

    [Serializable]
    public class ExtendedBucketViewTier
    {
        public long ID { set; get; }
        public string TierName { set; get; }
        public long BucketViewID { set; get; }
        public long TierID { set; get; }
        public decimal Basis { set; get; }
        public decimal Factor { set; get; }
        public decimal MinRedemptionTransValue { set; get; }
        public decimal MaxRedemptionTransValue { set; get; }
        public decimal MaxDailyRedemptionValue { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public string UpdatedBy { set; get; }
    }
}
