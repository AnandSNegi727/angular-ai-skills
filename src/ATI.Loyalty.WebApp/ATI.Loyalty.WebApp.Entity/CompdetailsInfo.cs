using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
   public class CompdetailsInfo
    {
        /// <summary>
        /// Gets or sets the compdetail identifier.
        /// </summary>
        /// <value>
        /// The compdetail identifier.
        /// </value>
        public long CompdetailID
        {
           get;
           set;
        }
        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        /// <value>
        /// The transaction date.
        /// </value>
        public DateTime TransactionDate
       {
           get;
           set;
       }
        /// <summary>
        /// Gets or sets the trans date.
        /// </summary>
        /// <value>
        /// The trans date.
        /// </value>
        public DateTime TransDate
       {
           get;
           set;
       }
        /// <summary>
        /// Gets or sets the property desc.
        /// </summary>
        /// <value>
        /// The property desc.
        /// </value>
        public string PropertyDesc
       {
           get;
           set;
       }
        /// <summary>
        /// Gets or sets the outlet desc.
        /// </summary>
        /// <value>
        /// The outlet desc.
        /// </value>
        public string OutletDesc
       {
           get;
           set;
       }
        /// <summary>
        /// Gets or sets the comp desc.
        /// </summary>
        /// <value>
        /// The comp desc.
        /// </value>
        public string CompDesc
       {
           get;
           set;
       }
        /// <summary>
        /// Gets or sets the comp status.
        /// </summary>
        /// <value>
        /// The comp status.
        /// </value>
        public string CompStatus
       {
           get;
           set;
       }
        /// <summary>
        /// Gets or sets the comp amount.
        /// </summary>
        /// <value>
        /// The comp amount.
        /// </value>
        public decimal CompAmount
       {
           get;
           set;
       }
        /// <summary>
        /// Gets or sets the comp cost.
        /// </summary>
        /// <value>
        /// The comp cost.
        /// </value>
        public decimal CompCost
       {
           get;
           set;
       }
        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public string Type
       {
           get;
           set;
       }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="CompdetailsInfo"/> is voidable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if voidable; otherwise, <c>false</c>.
        /// </value>
        public bool Voidable
       {
           get;
           set;
       }
        /// <summary>
        /// Gets or sets the discretionary.
        /// </summary>
        /// <value>
        /// The discretionary.
        /// </value>
        public string Discretionary
       {
           get;
           set;
       }

        /// <summary>
        /// Gets or sets the comp reason code.
        /// </summary>
        /// <value>
        /// The comp reason code.
        /// </value>
        public string CompReasonCode { get; set; }

        /// <summary>
        /// Gets or sets the cost to player.
        /// </summary>
        /// <value>
        /// The cost to player.
        /// </value>
        public decimal CostToPlayer { get; set; }

        /// <summary>
        /// Gets or sets BucketTypeId.
        /// </summary>
        public long BucketTypeId { get; set; }
    }
}
