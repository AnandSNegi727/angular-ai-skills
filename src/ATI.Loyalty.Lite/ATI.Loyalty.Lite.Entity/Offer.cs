using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [ExcludeFromCodeCoverage]
    [DataContract]
    public class Offer
    {
        /// <summary>
        /// Gets or sets the player offer identifier.
        /// </summary>
        /// <value>
        /// The player offer identifier.
        /// </value>
        [DataMember]
        public long? PlayerOfferID { get; set; }

        /// <summary>
        /// Gets or sets the offer master identifier.
        /// </summary>
        /// <value>
        /// The offer master identifier.
        /// </value>
        [DataMember]
        public long? OfferMasterId { get; set; }

        /// <summary>
        /// Gets or sets the name of the offer.
        /// </summary>
        /// <value>
        /// The name of the offer.
        /// </value>
        [DataMember]
        public string OfferName { get; set; }

        /// <summary>
        /// Gets or sets the gaming date.
        /// </summary>
        /// <value>
        /// The gaming date.
        /// </value>
        [DataMember]
        public DateTime? GamingDate { get; set; }

        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        /// <value>
        /// The transaction date.
        /// </value>
        [DataMember]
        public DateTime? TransactionDate { get; set; }

        /// <summary>
        /// Gets or sets the quantity.
        /// </summary>
        /// <value>
        /// The quantity.
        /// </value>
        [DataMember]
        public long? Quantity { get; set; }

        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        /// <value>
        /// The amount.
        /// </value>
        [DataMember]
        public decimal? Amount { get; set; }

        /// <summary>
        /// Gets or sets the expiration date.
        /// </summary>
        /// <value>
        /// The expiration date.
        /// </value>
        [DataMember]
        public DateTime? ExpirationDate { get; set; }

        [DataMember]
        public DateTimeOffset? ExpirationDateTimeOffSet { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        [DataMember]
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the status identifier.
        /// </summary>
        /// <value>
        /// The status identifier.
        /// </value>
        [DataMember]
        public long? StatusID { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        [DataMember]
        public string UserID { get; set; }

        /// <summary>
        /// Gets or sets the redeemed date.
        /// </summary>
        /// <value>
        /// The redeemed date.
        /// </value>
        [DataMember]
        public DateTime? RedeemedDate { get; set; }

        /// <summary>
        /// Gets or sets the voided date.
        /// </summary>
        /// <value>
        /// The voided date.
        /// </value>
        [DataMember]
        public DateTime? VoidedDate { get; set; }

        /// <summary>
        /// Gets or sets the player mod identifier.
        /// </summary>
        /// <value>
        /// The player mod identifier.
        /// </value>
        [DataMember]
        public long? PlayerModID { get; set; }

        /// <summary>
        /// Gets or sets the outlet identifier.
        /// </summary>
        /// <value>
        /// The outlet identifier.
        /// </value>
        [DataMember]
        public long? OutletID { get; set; }

        /// <summary>
        /// Gets or sets from date.
        /// </summary>
        /// <value>
        /// From date.
        /// </value>
        [DataMember]
        public DateTime? FromDate { get; set; }

        /// <summary>
        /// Gets or sets to date.
        /// </summary>
        /// <value>
        /// To date.
        /// </value>
        [DataMember]
        public DateTime? ToDate { get; set; }

        /// <summary>
        /// Gets or sets the offer code.
        /// </summary>
        /// <value>
        /// The offer code.
        /// </value>
        [DataMember]
        public string OfferCode { get; set; }

        /// <summary>
        /// Gets or sets the type of the offer.
        /// </summary>
        /// <value>
        /// The type of the offer.
        /// </value>
        [DataMember]
        public string OfferType { get; set; }

        /// <summary>
        /// Gets or sets the memo.
        /// </summary>
        /// <value>
        /// The memo.
        /// </value>
        [DataMember]
        public string Memo { get; set; }

        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        [DataMember]
        public string CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        [DataMember]
        public string UpdatedBy { get; set; }

        /// <summary>
        /// Gets or sets the validation number.
        /// </summary>
        /// <value>
        /// The validation number.
        /// </value>
        [DataMember]
        public string ValidationNumber { get; set; }

        /// <summary>
        /// Gets or sets the authorizer identifier.
        /// </summary>
        /// <value>
        /// The authorizer identifier.
        /// </value>
        [DataMember]
        public string AuthorizerID { get; set; }

        /// <summary>
        /// Gets or sets the restricted.
        /// </summary>
        /// <value>
        /// The restricted.
        /// </value>
        [DataMember]
        public string Restricted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is currently restricted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is currently restricted; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsCurrentlyRestricted { get; set; }

        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        [DataMember]
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Offer"/> is printable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if printable; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool Printable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [web application redeemable].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [web application redeemable]; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool WebAppRedeemable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Offer"/> is reservable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if reservable; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool Reservable { get; set; }

        /// <summary>
        /// Gets or sets the available amount.
        /// </summary>
        /// <value>
        /// The available amount.
        /// </value>
        [DataMember]
        public decimal? AvailableAmount { get; set; }

        /// <summary>
        /// Gets or sets the offer start date.
        /// </summary>
        /// <value>
        /// The offer start date.
        /// </value>
        [DataMember]
        public DateTime? OfferStartDate { get; set; }

        /// <summary>
        /// Gets or sets the redemption amount.
        /// </summary>
        /// <value>
        /// The redemption amount.
        /// </value>
        [DataMember]
        public decimal? RedemptionAmount { get; set; }

        /// <summary>
        /// Gets or sets the issued amount.
        /// </summary>
        /// <value>
        /// The issued amount.
        /// </value>
        [DataMember]
        public decimal? IssuedAmount { get; set; }

        /// <summary>
        /// Gets or sets the allow partial redemption.
        /// </summary>
        /// <value>
        /// The allow partial redemption.
        /// </value>
        [DataMember]
        public string AllowPartialRedemption { get; set; }

        /// <summary>
        /// Gets or sets the name of the campaign.
        /// </summary>
        /// <value>
        /// The name of the campaign.
        /// </value>
        [DataMember]
        public string CampaignName { get; set; }

        /// <summary>
        /// Gets or sets the name of the segment.
        /// </summary>
        /// <value>
        /// The name of the segment.
        /// </value>
        [DataMember]
        public string SegmentName { get; set; }

        /// <summary>
        /// Gets or sets the redeemed property.
        /// </summary>
        /// <value>
        /// The redeemed property.
        /// </value>
        [DataMember]
        public string RedeemedProperty { get; set; }

        /// <summary>
        /// Gets or sets the location.
        /// </summary>
        /// <value>
        /// The location.
        /// </value>
        [DataMember]
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the disclaimer.
        /// </summary>
        /// <value>
        /// The disclaimer.
        /// </value>
        [DataMember]
        public string Disclaimer { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is date time conversion required.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is date time conversion required; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsDateTimeConversionRequired { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is kiosk.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is kiosk; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public string Kiosk { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is kiosk.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is kiosk; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsKiosk { get; set; }

        /// <summary>
        /// Gets or sets the details.
        /// </summary>
        /// <value>
        /// The details.
        /// </value>
        [DataMember]
        public List<OfferRedeemDetails> Details { get; set; }

        [DataMember]
        public string AmountPresentation { get; set; }

        [DataMember]
        public string AvailableAmountPresentation { get; set; }

        [DataMember]
        public string RedemptionAmountPresentation { get; set; }

        [DataMember]
        public string IssuedAmountPresentation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this offer is private.
        /// </summary>
        [DataMember]
        public string PrivateOffer { get; set; }
    }
    [DataContract]
    public class OfferRedeemDetails
    {
        /// <summary>
        /// Gets or sets the player offer identifier.
        /// </summary>
        /// <value>
        /// The player offer identifier.
        /// </value>
        [DataMember]
        public long? PlayerOfferID { get; set; }

        /// <summary>
        /// Gets or sets the redemption date time.
        /// </summary>
        /// <value>
        /// The redemption date time.
        /// </value>
        [DataMember]
        public DateTime RedemptionDateTime { get; set; }

        /// <summary>
        /// Gets or sets the redemption amount.
        /// </summary>
        /// <value>
        /// The redemption amount.
        /// </value>
        [DataMember]
        public decimal? RedemptionAmount { get; set; }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        [DataMember]
        public string PropertyName { get; set; }
        /// <summary>
        /// Gets or sets the name of the outlet.
        /// </summary>
        /// <value>
        /// The name of the outlet.
        /// </value>
        [DataMember]
        public string OutletName { get; set; }

        /// <summary>
        /// Gets or sets the voided.
        /// </summary>
        /// <value>
        /// The voided.
        /// </value>
        [DataMember]
        public string Voided { get; set; }

        [DataMember]
        public string RedemptionAmountPresentation { get; set; }
    }
}
