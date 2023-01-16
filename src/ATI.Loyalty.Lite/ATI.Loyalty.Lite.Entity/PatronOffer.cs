using System;
using System.Collections.Generic;
using System.Data;

namespace ATI.Loyalty.Lite.Entity
{
    public class PatronOffer
    {
        /// <summary>
        /// Gets or sets the offer master identifier.
        /// </summary>
        /// <value>
        /// The offer master identifier.
        /// </value>
        public long? OfferMasterId { get; set; }
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public long PlayerId { get; set; }
        /// <summary>
        /// Gets or sets the player mode.
        /// </summary>
        /// <value>
        /// The player mode.
        /// </value>
        public int PlayerMode { get; set; }
        /// <summary>
        /// Gets or sets the outlet identifier.
        /// </summary>
        /// <value>
        /// The outlet identifier.
        /// </value>
        public long? OutletId { get; set; }
        /// <summary>
        /// Gets or sets the gaming date.
        /// </summary>
        /// <value>
        /// The gaming date.
        /// </value>
        public DateTime? GamingDate { get; set; }
        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        /// <value>
        /// The transaction date.
        /// </value>
        public DateTime TransactionDate { get; set; }
        /// <summary>
        /// Gets or sets the redeemed date.
        /// </summary>
        /// <value>
        /// The redeemed date.
        /// </value>
        public DateTime? RedeemedDate { get; set; }

        /// <summary>
        /// Gets or sets the voided date.
        /// </summary>
        /// <value>
        /// The voided date.
        /// </value>
        public DateTime? VoidedDate { get; set; }
        /// <summary>
        /// Gets or sets the quantity.
        /// </summary>
        /// <value>
        /// The quantity.
        /// </value>
        public long? Quantity { get; set; }
        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        /// <value>
        /// The amount.
        /// </value>
        public decimal? Amount { get; set; }
        /// <summary>
        /// Gets or sets the memo.
        /// </summary>
        /// <value>
        /// The memo.
        /// </value>
        public string Memo { get; set; }
        /// <summary>
        /// Gets or sets the expiration date.
        /// </summary>
        /// <value>
        /// The expiration date.
        /// </value>
        public DateTime? ExpirationDate { get; set; }
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public long Status { get; set; }
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public string UserId { get; set; }
        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }
        /// <summary>
        /// Gets or sets the source property identifier.
        /// </summary>
        /// <value>
        /// The source property identifier.
        /// </value>
        public long? SourcePropertyId { get; set; }
        /// <summary>
        /// Gets or sets the authorizer identifier.
        /// </summary>
        /// <value>
        /// The authorizer identifier.
        /// </value>
        public string AuthorizerId { get; set; }

        /// <summary>
        /// Gets or sets the restricted properties.
        /// </summary>
        /// <value>
        /// The restricted properties.
        /// </value>
        public List<long> RestrictedProperties { get; set; }

        /// <summary>
        /// Gets or sets the type of the offer.
        /// </summary>
        /// <value>
        /// The type of the offer.
        /// </value>
        public string OfferType { get; set; }

        /// <summary>
        /// Gets or sets the name of the offer.
        /// </summary>
        /// <value>
        /// The name of the offer.
        /// </value>
        public string OfferName { get; set; }
        /// <summary>
        /// Gets or sets the list of propertyIds 
        /// </summary>
        public DataTable PlayerIds { get; set; }
        /// <summary>
        /// signify from which interface an offer is assigned to player
        /// </summary>
        public string AssignmentSource { get; set; }

        public string IPAddress { get; set; }

        public string Comments { get; set; }
        public long OverrideTypeId { get; set; }
        public long? ReasonId { get; set; }
        public bool PasswordUsed { get; set; }
    }
}
