using System;

namespace ATI.Loyalty.OfferImport.Entities
{
    public class OffersMaster
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the run identifier.
        /// </summary>
        /// <value>The run identifier.</value>
        public long? RunId { get; set; }

        /// <summary>
        /// Gets or sets the process status.
        /// </summary>
        /// <value>The process status.</value>
        public string ProcessStatus { get; set; }

        /// <summary>
        /// Gets or sets the process status date.
        /// </summary>
        /// <value>The process status date.</value>
        public DateTime? ProcessStatusDate { get; set; }

        /// <summary>
        /// Gets or sets the transaction identifier.
        /// </summary>
        /// <value>The transaction identifier.</value>
        public long? TransactionId { get; set; }

        /// <summary>
        /// Gets or sets the comments.
        /// </summary>
        /// <value>The comments.</value>
        public string Comments { get; set; }

        /// <summary>
        /// Gets or sets the offer master identifier.
        /// </summary>
        /// <value>The offer master identifier.</value>
        public long? OfferID { get; set; }

        /// <summary>
        /// Gets or sets the name of the offer.
        /// </summary>
        /// <value>The name of the offer.</value>
        public string OfferName { get; set; }

        /// <summary>
        /// Gets or sets the property.
        /// </summary>
        /// <value>The property.</value>
        public string Property { get; set; }

        /// <summary>
        /// Gets or sets the type of the offer.
        /// </summary>
        /// <value>The type of the offer.</value>
        public string OfferType { get; set; }

        /// <summary>
        /// Gets or sets the type of the offer sub.
        /// </summary>
        /// <value>The type of the offer sub.</value>
        public string OfferSubType { get; set; }

        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        /// <value>The amount.</value>
        public decimal? Amount { get; set; }

        /// <summary>
        /// Gets or sets the available start date.
        /// </summary>
        /// <value>The available start date.</value>
        public DateTime? AvailableStartDate { get; set; }

        /// <summary>
        /// Gets or sets the available start time.
        /// </summary>
        /// <value>The available start time.</value>
        public TimeSpan? AvailableStartTime { get; set; }

        /// <summary>
        /// Gets or sets the visible before days.
        /// </summary>
        /// <value>The visible before days.</value>
        public long? VisibleBeforeDays { get; set; }

        /// <summary>
        /// Gets or sets the available end date.
        /// </summary>
        /// <value>The available end date.</value>
        public DateTime? AvailableEndDate { get; set; }

        /// <summary>
        /// Gets or sets the available end time.
        /// </summary>
        /// <value>The available end time.</value>
        public TimeSpan? AvailableEndTime { get; set; }

        /// <summary>
        /// Gets or sets the valid days.
        /// </summary>
        /// <value>The valid days.</value>
        public string ValidDays { get; set; }

        /// <summary>
        /// Gets or sets the revenue center group mapping.
        /// </summary>
        /// <value>The revenue center group mapping.</value>
        public string RevenueCenterGroupMapping { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [valid monday].
        /// </summary>
        /// <value><c>null</c> if [valid monday] contains no value, <c>true</c> if [valid monday]; otherwise, <c>false</c>.</value>
        public bool? ValidMonday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [valid tuesday].
        /// </summary>
        /// <value><c>null</c> if [valid tuesday] contains no value, <c>true</c> if [valid tuesday]; otherwise, <c>false</c>.</value>
        public bool? ValidTuesday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [valid wednesday].
        /// </summary>
        /// <value><c>null</c> if [valid wednesday] contains no value, <c>true</c> if [valid wednesday]; otherwise, <c>false</c>.</value>
        public bool? ValidWednesday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [valid thursday].
        /// </summary>
        /// <value><c>null</c> if [valid thursday] contains no value, <c>true</c> if [valid thursday]; otherwise, <c>false</c>.</value>
        public bool? ValidThursday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [valid friday].
        /// </summary>
        /// <value><c>null</c> if [valid friday] contains no value, <c>true</c> if [valid friday]; otherwise, <c>false</c>.</value>
        public bool? ValidFriday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [valid saturday].
        /// </summary>
        /// <value><c>null</c> if [valid saturday] contains no value, <c>true</c> if [valid saturday]; otherwise, <c>false</c>.</value>
        public bool? ValidSaturday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [valid sunday].
        /// </summary>
        /// <value><c>null</c> if [valid sunday] contains no value, <c>true</c> if [valid sunday]; otherwise, <c>false</c>.</value>
        public bool? ValidSunday { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="OffersMaster"/> is printable.
        /// </summary>
        /// <value><c>null</c> if [printable] contains no value, <c>true</c> if [printable]; otherwise, <c>false</c>.</value>
        public bool? Printable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="OffersMaster"/> is reservable.
        /// </summary>
        /// <value><c>null</c> if [reservable] contains no value, <c>true</c> if [reservable]; otherwise, <c>false</c>.</value>
        public bool? Reservable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [allow partial redemption].
        /// </summary>
        /// <value><c>null</c> if [allow partial redemption] contains no value, <c>true</c> if [allow partial redemption]; otherwise, <c>false</c>.</value>
        public bool? AllowPartialRedemption { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>The description.</value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the short description.
        /// </summary>
        /// <value>The short description.</value>
        public string ShortDescription { get; set; }

        /// <summary>
        /// Gets or sets the disclaimer.
        /// </summary>
        /// <value>The disclaimer.</value>
        public string Disclaimer { get; set; }

        /// <summary>
        /// Gets or sets the distribution channel.
        /// </summary>
        /// <value>The distribution channel.</value>
        public string DistributionChannel { get; set; }

        /// <summary>
        /// Gets or sets the billing department.
        /// </summary>
        /// <value>The billing department.</value>
        public string BillingDepartment { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [general offer].
        /// </summary>
        /// <value><c>null</c> if [general offer] contains no value, <c>true</c> if [general offer]; otherwise, <c>false</c>.</value>
        public bool? GeneralOffer { get; set; }

        /// <summary>
        /// Gets or sets the general offer barcode.
        /// </summary>
        /// <value>The general offer barcode.</value>
        public string GeneralOfferBarcode { get; set; }

        /// <summary>
        /// Gets or sets the event code.
        /// </summary>
        /// <value>The event code.</value>
        public string EventCode { get; set; }

        /// <summary>
        /// Gets or sets the maximum guests.
        /// </summary>
        /// <value>The maximum guests.</value>
        public int? MaxGuests { get; set; }

        /// <summary>
        /// Gets or sets the resnet code.
        /// </summary>
        /// <value>The resnet code.</value>
        public string ResnetCode { get; set; }

        /// <summary>
        /// Gets or sets the yield rank.
        /// </summary>
        /// <value>The yield rank.</value>
        public string YieldRank { get; set; }

        /// <summary>
        /// Gets or sets the entries.
        /// </summary>
        /// <value>The entries.</value>
        public int? Entries { get; set; }

        /// <summary>
        /// Gets or sets the mystery prize.
        /// </summary>
        /// <value>The mystery prize.</value>
        public string MysteryPrize { get; set; }

        /// <summary>
        /// Gets or sets the sweep takes.
        /// </summary>
        /// <value>The sweep takes.</value>
        public string SweepTakes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [req offer redemption].
        /// </summary>
        /// <value><c>null</c> if [req offer redemption] contains no value, <c>true</c> if [req offer redemption]; otherwise, <c>false</c>.</value>
        public bool? ReqOfferRedemption { get; set; }

        /// <summary>
        /// Gets or sets the days to expire.
        /// </summary>
        /// <value>The days to expire.</value>
        public int? DaysToExpire { get; set; }

        /// <summary>
        /// Gets or sets the days to qualify.
        /// </summary>
        /// <value>The days to qualify.</value>
        public int? DaysToQualify { get; set; }

        /// <summary>
        /// Gets or sets the play amount.
        /// </summary>
        /// <value>The play amount.</value>
        public decimal? PlayAmount { get; set; }

        /// <summary>
        /// Gets or sets the get amount.
        /// </summary>
        /// <value>The get amount.</value>
        public decimal? GetAmount { get; set; }

        /// <summary>
        /// Gets or sets the increment.
        /// </summary>
        /// <value>The increment.</value>
        public decimal? Increment { get; set; }

        /// <summary>
        /// Gets or sets the associate players.
        /// </summary>
        /// <value>The associate players.</value>
        public string AssociatePlayers { get; set; }

        /// <summary>
        /// Gets or sets the bco program.
        /// </summary>
        /// <value>The bco program.</value>
        public string BCOProgram { get; set; }

        /// <summary>
        /// Gets or sets the name of the friendly.
        /// </summary>
        /// <value>The name of the friendly.</value>
        public string FriendlyName { get; set; }

        /// <summary>
        /// Gets or sets the friendly date.
        /// </summary>
        /// <value>The friendly date.</value>
        public string FriendlyDate { get; set; }

        /// <summary>
        /// Gets or sets the friendly description.
        /// </summary>
        /// <value>The friendly description.</value>
        public string FriendlyDescription { get; set; }

        /// <summary>
        /// Gets or sets the posting date.
        /// </summary>
        /// <value>The posting date.</value>
        public DateTime? PostingDate { get; set; }

        /// <summary>
        /// Gets or sets the final date.
        /// </summary>
        /// <value>The final date.</value>
        public DateTime? FinalDate { get; set; }

        /// <summary>
        /// Gets or sets the bco disclaimer.
        /// </summary>
        /// <value>The bco disclaimer.</value>
        public string BCODisclaimer { get; set; }

        /// <summary>
        /// Gets or sets the type of the booking.
        /// </summary>
        /// <value>The type of the booking.</value>
        public string BookingType { get; set; }

        /// <summary>
        /// Gets or sets the booking phone number.
        /// </summary>
        /// <value>The booking phone number.</value>
        public string BookingPhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the booking phone ext.
        /// </summary>
        /// <value>The booking phone ext.</value>
        public string BookingPhoneExt { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [bar code].
        /// </summary>
        /// <value><c>null</c> if [bar code] contains no value, <c>true</c> if [bar code]; otherwise, <c>false</c>.</value>
        public bool? BarCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [print bco].
        /// </summary>
        /// <value><c>null</c> if [print bco] contains no value, <c>true</c> if [print bco]; otherwise, <c>false</c>.</value>
        public bool? PrintBCO { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [display bco].
        /// </summary>
        /// <value><c>null</c> if [display bco] contains no value, <c>true</c> if [display bco]; otherwise, <c>false</c>.</value>
        public bool? DisplayBCO { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [online only].
        /// </summary>
        /// <value><c>null</c> if [online only] contains no value, <c>true</c> if [online only]; otherwise, <c>false</c>.</value>
        public bool? OnlineOnly { get; set; }

        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>The created by.</value>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>The created date.</value>
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>The updated by.</value>
        public string UpdatedBy { get; set; }

        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>The updated date.</value>
        public DateTime? UpdatedDate { get; set; }

        /// <summary>
        /// Gets or sets the multiplier.
        /// </summary>
        /// <value>The multiplier.</value>
        public string Multiplier { get; set; }

        /// <summary>
        /// Gets or sets the group code.
        /// </summary>
        /// <value>The group code.</value>
        public string GroupCode { get; set; }

        /// <summary>
        /// Gets or sets the bco package.
        /// </summary>
        /// <value>The bco package.</value>
        public string BCOPackage { get; set; }

        /// <summary>
        /// Gets or sets the expiration date.
        /// </summary>
        /// <value>The expiration date.</value>
        public DateTime? ExpirationDate { get; set; }

        /// <summary>
        /// Gets or sets the expiration time.
        /// </summary>
        /// <value>The expiration time.</value>
        public TimeSpan? ExpirationTime { get; set; }

        /// <summary>
        /// Gets or sets the expiration days or hours.
        /// </summary>
        /// <value>
        /// The expiration days or hours.
        /// </value>
        public byte? ExpiryDays { get; set; }

        /// <summary>
        /// Gets or sets the expiration hours.
        /// </summary>
        /// <value>
        /// The expiration hours.
        /// </value>
        public byte? ExpiryHours { get; set; }

        /// <summary>
        /// Gets or sets the type of the expiration.
        /// </summary>
        /// <value>
        /// The type of the expiration.
        /// </value>
        public char? ExpirationType { get; set; }

        public int RowNo { get; set; }
        public bool IsPrivate { get; set; }
    }
}
