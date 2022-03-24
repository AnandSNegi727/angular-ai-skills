using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.Shared.Entities
{
    public class MergePromoDetail
    {
        #region Public Properties
        /// <summary>
        /// Gets or sets the source transaction identifier.
        /// </summary>
        /// <value>
        /// The source transaction identifier.
        /// </value>
        public long SourceTransactionId { get; set; }

        /// <summary>
        /// Gets or sets the victim player identifier.
        /// </summary>
        /// <value>
        /// The victim player identifier.
        /// </value>
        public long VictimPlayerId { get; set; }

        /// <summary>
        /// Gets or sets the bucket identifier.
        /// </summary>
        /// <value>
        /// The bucket identifier.
        /// </value>
        public long BucketId { get; set; }

        /// <summary>
        /// Gets or sets the balance.
        /// </summary>
        /// <value>
        /// The balance.
        /// </value>
        public decimal Balance { get; set; }

        /// <summary>
        /// Gets or sets the victim bucket balance.
        /// </summary>
        /// <value>
        /// The victim bucket balance.
        /// </value>
        public decimal VictimBucketBalance { get; set; }

        /// <summary>
        /// Gets or sets the bucket balance identifier.
        /// </summary>
        /// <value>
        /// The bucket balance identifier.
        /// </value>
        public long BucketBalanceId { get; set; }

        /// <summary>
        /// Gets or sets the property group identifier.
        /// </summary>
        /// <value>
        /// The property group identifier.
        /// </value>
        public long PropertyGroupId { get; set; }

        /// <summary>
        /// Gets or sets the victim souron.
        /// </summary>
        /// <value>
        /// The victim souron.
        /// </value>
        public byte[] VictimSouron { get; set; }

        /// <summary>
        /// Gets or sets the new victim souron.
        /// </summary>
        /// <value>
        /// The new victim souron.
        /// </value>
        public byte[] NewVictimSouron { get; set; }

        /// <summary>
        /// Gets or sets the victim salt.
        /// </summary>
        /// <value>
        /// The victim salt.
        /// </value>
        public long VictimSalt { get; set; }

        /// <summary>
        /// Gets or sets the last transaction date time.
        /// </summary>
        /// <value>
        /// The last transaction date time.
        /// </value>
        public DateTime LastTransactionDateTime { get; set; }

        /// <summary>
        /// Gets or sets the type of the transaction.
        /// </summary>
        /// <value>
        /// The type of the transaction.
        /// </value>
        public long TransactionType { get; set; }

        /// <summary>
        /// Gets or sets the gaming date.
        /// </summary>
        /// <value>
        /// The gaming date.
        /// </value>
        public DateTime GamingDate { get; set; }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyId { get; set; }

        /// <summary>
        /// Gets or sets the trans employee.
        /// </summary>
        /// <value>
        /// The trans employee.
        /// </value>
        public string TransEmployee { get; set; }

        /// <summary>
        /// Gets or sets the machine identifier.
        /// </summary>
        /// <value>
        /// The machine identifier.
        /// </value>
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the machine number.
        /// </summary>
        /// <value>
        /// The machine number.
        /// </value>
        public string MachineNumber { get; set; }

        /// <summary>
        /// Gets or sets the location.
        /// </summary>
        /// <value>
        /// The location.
        /// </value>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the expiration UTC date time.
        /// </summary>
        /// <value>
        /// The expiration UTC date time.
        /// </value>
        public Nullable<DateTime> ExpirationUTCDateTime { get; set; }

        /// <summary>
        /// Gets or sets the offer identifier.
        /// </summary>
        /// <value>
        /// The offer identifier.
        /// </value>
        public long OfferId { get; set; }

        /// <summary>
        /// Gets or sets the award identifier.
        /// </summary>
        /// <value>
        /// The award identifier.
        /// </value>
        public long AwardId { get; set; }

        /// <summary>
        /// Gets or sets the tour identifier.
        /// </summary>
        /// <value>
        /// The tour identifier.
        /// </value>
        public long TourId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [set expiration date].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [set expiration date]; otherwise, <c>false</c>.
        /// </value>
        public bool SetExpirationDate { get; set; }

        /// <summary>
        /// Gets or sets the no of hours to expire.
        /// </summary>
        /// <value>
        /// The no of hours to expire.
        /// </value>
        public long NoOfHoursToExpire { get; set; }

        /// <summary>
        /// Gets or sets the survivor player identifier.
        /// </summary>
        /// <value>
        /// The survivor player identifier.
        /// </value>
        public long SurvivorPlayerId { get; set; }

        /// <summary>
        /// Gets or sets the survivor souron.
        /// </summary>
        /// <value>
        /// The survivor souron.
        /// </value>
        public byte[] SurvivorSauron { get; set; }

        /// <summary>
        /// Gets or sets the new survivor sauron.
        /// </summary>
        /// <value>
        /// The new survivor sauron.
        /// </value>
        public byte[] NewSurvivorSauron { get; set; }

        /// <summary>
        /// Gets or sets the survivor salt.
        /// </summary>
        /// <value>
        /// The survivor salt.
        /// </value>
        public long SurvivorSalt { get; set; }

        /// <summary>
        /// Gets or sets the survivor bucket balance.
        /// </summary>
        /// <value>
        /// The survivor bucket balance.
        /// </value>
        public decimal SurvivorBucketBalance { get; set; }

        /// <summary>
        /// Gets or sets the survivor running balance.
        /// </summary>
        /// <value>
        /// The survivor running balance.
        /// </value>
        public decimal SurvivorRunningBalance { get; set; }

        /// <summary>
        /// Gets or sets the survivor new sauron.
        /// </summary>
        /// <value>
        /// The survivor new sauron.
        /// </value>
        public byte[] SurvivorNewSauron { get; set; }

        /// <summary>
        /// Gets the trans station.
        /// </summary>
        /// <value>
        /// The trans station.
        /// </value>
        public string TransStation { get; internal set; }
        #endregion
    }
}
