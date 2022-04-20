using System;

namespace Entity
{
    [Serializable]
    public class Campaign
    {
        /// <summary>
        /// Gets or sets the campaign identifier.
        /// </summary>
        /// <value>The campaign identifier.</value>
        public long CampaignID { set; get; }
        /// <summary>
        /// Gets or sets the status identifier.
        /// </summary>
        /// <value>The status identifier.</value>
        public long StatusID { get; set; }
        /// <summary>
        /// Gets or sets the package identifier.
        /// </summary>
        /// <value>The package identifier.</value>
        public long PackageID { get; set; }
        /// <summary>
        /// Gets or sets the campaign code.
        /// </summary>
        /// <value>The campaign code.</value>
        public string CampaignCode { set; get; }
        /// <summary>
        /// Gets or sets the name of the campaign.
        /// </summary>
        /// <value>The name of the campaign.</value>
        public string CampaignName { set; get; }
        /// <summary>
        /// Gets or sets the type of the program.
        /// </summary>
        /// <value>The type of the program.</value>
        public string ProgramType { set; get; }
        /// <summary>
        /// Gets or sets the program.
        /// </summary>
        /// <value>The program.</value>
        public string Program { set; get; }
        /// <summary>
        /// Gets or sets the program identifier.
        /// </summary>
        /// <value>The program identifier.</value>
        public long ProgramId { set; get; }
        /// <summary>
        /// Gets or sets the name of the offer.
        /// </summary>
        /// <value>The name of the offer.</value>
        public string OfferName { set; get; }
        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>The start date.</value>
        public DateTime? StartDate { set; get; }
        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        /// <value>The start time.</value>
        public DateTime? StartTime { set; get; }
        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>The end date.</value>
        public DateTime? EndDate { set; get; }
        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        /// <value>The end time.</value>
        public DateTime? EndTime { set; get; }
        /// <summary>
        /// Gets or sets the reminder type identifier.
        /// </summary>
        /// <value>The reminder type identifier.</value>
        public long? ReminderTypeId { set; get; }
        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>The created by.</value>
        public string CreatedBy { set; get; }
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>The updated by.</value>
        public string UpdatedBy { set; get; }
        /// <summary>
        /// Gets or sets the properity list.
        /// </summary>
        /// <value>The properity list.</value>
        public string ProperityList { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is expired.
        /// </summary>
        /// <value><c>true</c> if this instance is expired; otherwise, <c>false</c>.</value>
        public bool IsExpired { set; get; }
        /// <summary>
        /// Gets or sets the visible before days.
        /// </summary>
        /// <value>The visible before days.</value>
        public long VisibleBeforeDays { get; set; }
        /// <summary>
        /// Gets or sets the ad groups.
        /// </summary>
        /// <value>The ad groups.</value>
        public string AdGroups { set; get; }


        /// <summary>
        /// Gets or sets the miscellaneous costs.
        /// </summary>
        /// <value>The miscellaneous costs.</value>
        public decimal? MiscellaneousCosts { get; set; }
        /// <summary>
        /// Gets or sets the print per piece.
        /// </summary>
        /// <value>The print per piece.</value>
        public decimal? PrintPerPiece { get; set; }
        /// <summary>
        /// Gets or sets the overhead per day.
        /// </summary>
        /// <value>The overhead per day.</value>
        public decimal? OverheadPerDay { get; set; }
        /// <summary>
        /// Gets or sets the budget allocated.
        /// </summary>
        /// <value>The budget allocated.</value>
        public decimal? BudgetAllocated { get; set; }
        /// <summary>
        /// Gets or sets the estimated revenue.
        /// </summary>
        /// <value>The estimated revenue.</value>
        public decimal? EstimatedRevenue { get; set; }
        /// <summary>
        /// Gets or sets the gaming tax rate.
        /// </summary>
        /// <value>The gaming tax rate.</value>
        public decimal? GamingTaxRate { get; set; }
        /// <summary>
        /// Gets or sets the postage per piece.
        /// </summary>
        /// <value>The postage per piece.</value>
        public decimal? PostagePerPiece { get; set; }
        /// <summary>
        /// Gets or sets the notes.
        /// </summary>
        /// <value>The notes.</value>
        public string Notes { get; set; }
        /// <summary>
        /// Gets or sets the distribution list.
        /// </summary>
        /// <value>The distribution list.</value>
        public string DistributionList { set; get; }
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>The status.</value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>The property identifier.</value>
        public long PropertyID { get; set; }
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>The property identifier.</value>
        public bool? IsPrivate { get; set; }
    }

    /// <summary>
    /// Class Segment.
    /// </summary>
    [Serializable]
    public class Segment
    {
        /// <summary>
        /// Gets or sets the campaign identifier.
        /// </summary>
        /// <value>The campaign identifier.</value>
        public long CampaignID { set; get; }
        /// <summary>
        /// Gets or sets the segment identifier.
        /// </summary>
        /// <value>The segment identifier.</value>
        public long SegmentID { set; get; }
        /// <summary>
        /// Gets or sets the name of the segment.
        /// </summary>
        /// <value>The name of the segment.</value>
        public string SegmentName { set; get; }
        /// <summary>
        /// Gets or sets the campaign code.
        /// </summary>
        /// <value>The campaign code.</value>
        public string CampaignCode { set; get; }
        /// <summary>
        /// Gets or sets the name of the campaign.
        /// </summary>
        /// <value>The name of the campaign.</value>
        public string CampaignName { set; get; }
        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>The start date.</value>
        public DateTime? StartDate { set; get; }
        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>The end date.</value>
        public DateTime? EndDate { set; get; }
        /// <summary>
        /// Gets or sets the properity list.
        /// </summary>
        /// <value>The properity list.</value>
        public string ProperityList { set; get; }
        /// <summary>
        /// Gets or sets the is active.
        /// </summary>
        /// <value>The is active.</value>
        public string IsActive { set; get; }
        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>The created by.</value>
        public string CreatedBy { set; get; }
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>The updated by.</value>
        public string UpdatedBy { set; get; }
        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>The created date.</value>
        public DateTime? CreatedDate { set; get; }
        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>The updated date.</value>
        public DateTime? UpdatedDate { set; get; }
        /// <summary>
        /// Gets or sets the total offer.
        /// </summary>
        /// <value>The total offer.</value>
        public string TotalOffer { set; get; }
        /// <summary>
        /// Gets or sets the total player.
        /// </summary>
        /// <value>The total player.</value>
        public string TotalPlayer { set; get; }
        /// <summary>
        /// Gets or sets the segment redemptions.
        /// </summary>
        /// <value>The segment redemptions.</value>
        public string SegmentRedemptions { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is expired.
        /// </summary>
        /// <value><c>true</c> if this instance is expired; otherwise, <c>false</c>.</value>
        public bool IsExpired { set; get; }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyId { set; get; }
    }
    /// <summary>
    /// Class OfferMasterEx.
    /// </summary>
    public class OfferMasterEx
    {
        /// <summary>
        /// Gets or sets the offer master identifier.
        /// </summary>
        /// <value>The offer master identifier.</value>
        public long? OfferMasterID { get; set; }
        /// <summary>
        /// Gets or sets the event code.
        /// </summary>
        /// <value>The event code.</value>
        public string EventCode { get; set; }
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
        /// Gets or sets the program identifier.
        /// </summary>
        /// <value>The program identifier.</value>
        public long? ProgramID { get; set; }
        /// <summary>
        /// Gets or sets the name of the friendly.
        /// </summary>
        /// <value>The name of the friendly.</value>
        public string FriendlyName { get; set; }
        /// <summary>
        /// Gets or sets the friendly description.
        /// </summary>
        /// <value>The friendly description.</value>
        public string FriendlyDescription { get; set; }
        /// <summary>
        /// Gets or sets the friendly start date.
        /// </summary>
        /// <value>The friendly start date.</value>
        public string FriendlyStartDate { get; set; }
        /// <summary>
        /// Gets or sets the friendly disclaimer.
        /// </summary>
        /// <value>The friendly disclaimer.</value>
        public string FriendlyDisclaimer { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="OfferMasterEx"/> is pin.
        /// </summary>
        /// <value><c>null</c> if [pin] contains no value, <c>true</c> if [pin]; otherwise, <c>false</c>.</value>
        public bool? PIN { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [rated play].
        /// </summary>
        /// <value><c>null</c> if [rated play] contains no value, <c>true</c> if [rated play]; otherwise, <c>false</c>.</value>
        public bool? RatedPlay { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [req offer redemption].
        /// </summary>
        /// <value><c>null</c> if [req offer redemption] contains no value, <c>true</c> if [req offer redemption]; otherwise, <c>false</c>.</value>
        public bool? ReqOfferRedemption { get; set; }
        /// <summary>
        /// Gets or sets the nca earn rate.
        /// </summary>
        /// <value>The nca earn rate.</value>
        public decimal? NCAEarnRate { get; set; }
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
        /// Gets or sets a value indicating whether [display bco].
        /// </summary>
        /// <value><c>null</c> if [display bco] contains no value, <c>true</c> if [display bco]; otherwise, <c>false</c>.</value>
        public bool? DisplayBCO { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [print bco].
        /// </summary>
        /// <value><c>null</c> if [print bco] contains no value, <c>true</c> if [print bco]; otherwise, <c>false</c>.</value>
        public bool? PrintBCO { get; set; }
        /// <summary>
        /// Gets or sets the DND reason identifier.
        /// </summary>
        /// <value>The DND reason identifier.</value>
        public long? DNDReasonID { get; set; }
        /// <summary>
        /// Gets or sets the DNP reason identifier.
        /// </summary>
        /// <value>The DNP reason identifier.</value>
        public long? DNPReasonID { get; set; }
        /// <summary>
        /// Gets or sets the booking type identifier.
        /// </summary>
        /// <value>The booking type identifier.</value>
        public long? BookingTypeID { get; set; }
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
        /// Gets or sets a value indicating whether [online only].
        /// </summary>
        /// <value><c>null</c> if [online only] contains no value, <c>true</c> if [online only]; otherwise, <c>false</c>.</value>
        public bool? OnlineOnly { get; set; }
        /// <summary>
        /// Gets or sets the resnet code.
        /// </summary>
        /// <value>The resnet code.</value>
        public string ResnetCode { get; set; }
        /// <summary>
        /// Gets or sets the days to qualify.
        /// </summary>
        /// <value>The days to qualify.</value>
        public Int64? DaysToQualify { get; set; }
        /// <summary>
        /// Gets or sets the increment.
        /// </summary>
        /// <value>The increment.</value>
        public decimal? Increment { get; set; }
        /// <summary>
        /// Gets or sets the maximum guests.
        /// </summary>
        /// <value>The maximum guests.</value>
        public Int64? MaxGuests { get; set; }
        /// <summary>
        /// Gets or sets the play amount.
        /// </summary>
        /// <value>The play amount.</value>
        public decimal? PlayAmount { get; set; }
        /// <summary>
        /// Gets or sets the yield rank.
        /// </summary>
        /// <value>The yield rank.</value>
        public string YieldRank { get; set; }
        /// <summary>
        /// Gets or sets the billing department.
        /// </summary>
        /// <value>The billing department.</value>
        public string BillingDepartment { get; set; }
        /// <summary>
        /// Gets or sets the group code.
        /// </summary>
        /// <value>The group code.</value>
        public string GroupCode { get; set; }
        /// <summary>
        /// Gets or sets the multiplier.
        /// </summary>
        /// <value>The multiplier.</value>
        public Int64? Multiplier { get; set; }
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
        /// Gets or sets the entries.
        /// </summary>
        /// <value>The entries.</value>
        public Int64? Entries { get; set; }
        /// <summary>
        /// Gets or sets the earn points.
        /// </summary>
        /// <value>The earn points.</value>
        public Int64? EarnPoints { get; set; }
        /// <summary>
        /// Gets or sets the e bonus code.
        /// </summary>
        /// <value>The e bonus code.</value>
        public string EBonusCode { get; set; }
        /// <summary>
        /// Gets or sets the days to expire.
        /// </summary>
        /// <value>The days to expire.</value>
        public Int64? DaysToExpire { get; set; }
        /// <summary>
        /// Gets or sets the get amount.
        /// </summary>
        /// <value>The get amount.</value>
        public decimal? GetAmount { get; set; }
        /// <summary>
        /// Gets or sets the type of the credit.
        /// </summary>
        /// <value>The type of the credit.</value>
        public string CreditType { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [bar code].
        /// </summary>
        /// <value><c>null</c> if [bar code] contains no value, <c>true</c> if [bar code]; otherwise, <c>false</c>.</value>
        public bool? BarCode { get; set; }
    }
    /// <summary>
    /// Class OfferDetails.
    /// </summary>
    public class OfferDetails
    {
        /// <summary>
        /// Gets or sets the campaign identifier.
        /// </summary>
        /// <value>The campaign identifier.</value>
        public long CampaignID { set; get; }
        /// <summary>
        /// Gets or sets the segment identifier.
        /// </summary>
        /// <value>The segment identifier.</value>
        public long SegmentID { set; get; }
        /// <summary>
        /// Gets or sets the offer identifier.
        /// </summary>
        /// <value>The offer identifier.</value>
        public long OfferID { set; get; }
        /// <summary>
        /// Gets or sets the offer type identifier.
        /// </summary>
        /// <value>The offer type identifier.</value>
        public long? OfferTypeID { get; set; }
        /// <summary>
        /// Gets or sets the name of the offer.
        /// </summary>
        /// <value>The name of the offer.</value>
        public string OfferName { get; set; }
        /// <summary>
        /// Gets or sets the offer code.
        /// </summary>
        /// <value>The offer code.</value>
        public string OfferCode { get; set; }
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
        /// Gets or sets the property.
        /// </summary>
        /// <value>The property.</value>
        public string Property { get; set; }
        /// <summary>
        /// Gets or sets the property group i ds.
        /// </summary>
        /// <value>The property group i ds.</value>
        public string PropertyGroupIDs { get; set; }
        /// <summary>
        /// Gets or sets the offer description.
        /// </summary>
        /// <value>The offer description.</value>
        public string OfferDescription { get; set; }
        /// <summary>
        /// Gets or sets the alternate description.
        /// </summary>
        /// <value>The alternate description.</value>
        public string AlternateDescription { get; set; }
        /// <summary>
        /// Gets or sets the available start date time.
        /// </summary>
        /// <value>The available start date time.</value>
        public DateTime? AvailableStartDateTime { get; set; }
        /// <summary>
        /// Gets or sets the available end date time.
        /// </summary>
        /// <value>The available end date time.</value>
        public DateTime? AvailableEndDateTime { get; set; }
        /// <summary>
        /// Gets or sets the externally viewable start date time.
        /// </summary>
        /// <value>The externally viewable start date time.</value>
        public DateTime? ExternallyViewableStartDateTime { set; get; }
        /// <summary>
        /// Gets or sets the externally viewable start date end date time.
        /// </summary>
        /// <value>The externally viewable start date end date time.</value>
        public DateTime? ExternallyViewableStartDateEndDateTime { set; get; }
        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        /// <value>The amount.</value>
        public Decimal Amount { get; set; }
        /// <summary>
        /// Gets or sets the visible before days.
        /// </summary>
        /// <value>The visible before days.</value>
        public long? VisibleBeforeDays { get; set; }
        /// <summary>
        /// Gets or sets the rewards.
        /// </summary>
        /// <value>The rewards.</value>
        public string Rewards { get; set; }
        /// <summary>
        /// Gets or sets the disclaimer.
        /// </summary>
        /// <value>The disclaimer.</value>
        public string Disclaimer { get; set; }
        /// <summary>
        /// Gets or sets the no off redeemed.
        /// </summary>
        /// <value>The no off redeemed.</value>
        public long NoOffRedeemed { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="OfferDetails"/> is printable.
        /// </summary>
        /// <value><c>true</c> if printable; otherwise, <c>false</c>.</value>
        public bool? Printable { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [allow partial redemption].
        /// </summary>
        /// <value><c>true</c> if [allow partial redemption]; otherwise, <c>false</c>.</value>
        public bool? AllowPartialRedemption { set; get; }
        /// <summary>
        /// Gets or sets the properity list.
        /// </summary>
        /// <value>The properity list.</value>
        public string ProperityList { set; get; }
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>The status.</value>
        public string Status { get; set; }
        /// <summary>
        /// Gets or sets the is active.
        /// </summary>
        /// <value>The is active.</value>
        public string IsActive { set; get; }
        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>The created by.</value>
        public string CreatedBy { set; get; }
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>The updated by.</value>
        public string UpdatedBy { set; get; }
        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>The created date.</value>
        public DateTime? CreatedDate { set; get; }
        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>The updated date.</value>
        public DateTime? UpdatedDate { set; get; }
        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>The start date.</value>
        public DateTime? StartDate { set; get; }
        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>The end date.</value>
        public DateTime? EndDate { set; get; }
        /// <summary>
        /// Gets or sets the black out offer identifier.
        /// </summary>
        /// <value>The black out offer identifier.</value>
        public long BlackOutOfferID { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is expired.
        /// </summary>
        /// <value><c>true</c> if this instance is expired; otherwise, <c>false</c>.</value>
        public bool IsExpired { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="OfferDetails"/> is reservable.
        /// </summary>
        /// <value><c>true</c> if reservable; otherwise, <c>false</c>.</value>
        public bool? Reservable { get; set; }
        /// <summary>
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>The type of the schedule.</value>
        public long ScheduleType { set; get; }
        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        /// <value>The start time.</value>
        public DateTime? StartTime { set; get; }
        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        /// <value>The end time.</value>
        public DateTime? EndTime { set; get; }
        /// <summary>
        /// Gets or sets the monday start.
        /// </summary>
        /// <value>The monday start.</value>
        public DateTime? MondayStart { set; get; }
        /// <summary>
        /// Gets or sets the monday end.
        /// </summary>
        /// <value>The monday end.</value>
        public DateTime? MondayEnd { set; get; }
        /// <summary>
        /// Gets or sets the tuesday start.
        /// </summary>
        /// <value>The tuesday start.</value>
        public DateTime? TuesdayStart { set; get; }
        /// <summary>
        /// Gets or sets the tuesday end.
        /// </summary>
        /// <value>The tuesday end.</value>
        public DateTime? TuesdayEnd { set; get; }
        /// <summary>
        /// Gets or sets the wednesday start.
        /// </summary>
        /// <value>The wednesday start.</value>
        public DateTime? WednesdayStart { set; get; }
        /// <summary>
        /// Gets or sets the wednesday end.
        /// </summary>
        /// <value>The wednesday end.</value>
        public DateTime? WednesdayEnd { set; get; }
        /// <summary>
        /// Gets or sets the thursday start.
        /// </summary>
        /// <value>The thursday start.</value>
        public DateTime? ThursdayStart { set; get; }
        /// <summary>
        /// Gets or sets the thursday end.
        /// </summary>
        /// <value>The thursday end.</value>
        public DateTime? ThursdayEnd { set; get; }
        /// <summary>
        /// Gets or sets the friday start.
        /// </summary>
        /// <value>The friday start.</value>
        public DateTime? FridayStart { set; get; }
        /// <summary>
        /// Gets or sets the friday end.
        /// </summary>
        /// <value>The friday end.</value>
        public DateTime? FridayEnd { set; get; }
        /// <summary>
        /// Gets or sets the saturday start.
        /// </summary>
        /// <value>The saturday start.</value>
        public DateTime? SaturdayStart { set; get; }
        /// <summary>
        /// Gets or sets the saturday end.
        /// </summary>
        /// <value>The saturday end.</value>
        public DateTime? SaturdayEnd { set; get; }
        /// <summary>
        /// Gets or sets the sunday start.
        /// </summary>
        /// <value>The sunday start.</value>
        public DateTime? SundayStart { set; get; }
        /// <summary>
        /// Gets or sets the sunday end.
        /// </summary>
        /// <value>The sunday end.</value>
        public DateTime? SundayEnd { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [monday enabled].
        /// </summary>
        /// <value><c>null</c> if [monday enabled] contains no value, <c>true</c> if [monday enabled]; otherwise, <c>false</c>.</value>
        public bool? MondayEnabled { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [tuesday enabled].
        /// </summary>
        /// <value><c>null</c> if [tuesday enabled] contains no value, <c>true</c> if [tuesday enabled]; otherwise, <c>false</c>.</value>
        public bool? TuesdayEnabled { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [wednesday enabled].
        /// </summary>
        /// <value><c>null</c> if [wednesday enabled] contains no value, <c>true</c> if [wednesday enabled]; otherwise, <c>false</c>.</value>
        public bool? WednesdayEnabled { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [thursday enabled].
        /// </summary>
        /// <value><c>null</c> if [thursday enabled] contains no value, <c>true</c> if [thursday enabled]; otherwise, <c>false</c>.</value>
        public bool? ThursdayEnabled { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [friday enabled].
        /// </summary>
        /// <value><c>null</c> if [friday enabled] contains no value, <c>true</c> if [friday enabled]; otherwise, <c>false</c>.</value>
        public bool? FridayEnabled { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [saturday enabled].
        /// </summary>
        /// <value><c>null</c> if [saturday enabled] contains no value, <c>true</c> if [saturday enabled]; otherwise, <c>false</c>.</value>
        public bool? SaturdayEnabled { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [sunday enabled].
        /// </summary>
        /// <value><c>null</c> if [sunday enabled] contains no value, <c>true</c> if [sunday enabled]; otherwise, <c>false</c>.</value>
        public bool? SundayEnabled { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [monday allday].
        /// </summary>
        /// <value><c>null</c> if [monday allday] contains no value, <c>true</c> if [monday allday]; otherwise, <c>false</c>.</value>
        public bool? MondayAllday { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [tuesday all day].
        /// </summary>
        /// <value><c>null</c> if [tuesday all day] contains no value, <c>true</c> if [tuesday all day]; otherwise, <c>false</c>.</value>
        public bool? TuesdayAllDay { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [wednesday all day].
        /// </summary>
        /// <value><c>null</c> if [wednesday all day] contains no value, <c>true</c> if [wednesday all day]; otherwise, <c>false</c>.</value>
        public bool? WednesdayAllDay { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [thursday all day].
        /// </summary>
        /// <value><c>null</c> if [thursday all day] contains no value, <c>true</c> if [thursday all day]; otherwise, <c>false</c>.</value>
        public bool? ThursdayAllDay { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [friday all day].
        /// </summary>
        /// <value><c>null</c> if [friday all day] contains no value, <c>true</c> if [friday all day]; otherwise, <c>false</c>.</value>
        public bool? FridayAllDay { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [saturday all day].
        /// </summary>
        /// <value><c>null</c> if [saturday all day] contains no value, <c>true</c> if [saturday all day]; otherwise, <c>false</c>.</value>
        public bool? SaturdayAllDay { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether [sunday all day].
        /// </summary>
        /// <value><c>null</c> if [sunday all day] contains no value, <c>true</c> if [sunday all day]; otherwise, <c>false</c>.</value>
        public bool? SundayAllDay { set; get; }
        /// <summary>
        /// Gets or sets the name of the black out.
        /// </summary>
        /// <value>The name of the black out.</value>
        public string BlackOutName { set; get; }
        /// <summary>
        /// Gets or sets the distribution list.
        /// </summary>
        /// <value>The distribution list.</value>
        public string DistributionList { set; get; }
        /// <summary>
        /// Gets or sets the disclaimer identifier.
        /// </summary>
        /// <value>The disclaimer identifier.</value>
        public long? DisclaimerID { get; set; }
        /// <summary>
        /// Gets or sets the offer sub type identifier.
        /// </summary>
        /// <value>The offer sub type identifier.</value>
        public long? OfferSubTypeID { get; set; }
        /// <summary>
        /// Gets or sets the package identifier.
        /// </summary>
        /// <value>The package identifier.</value>
        public long? PackageID { get; set; }
        /// <summary>
        /// Gets or sets the program identifier.
        /// </summary>
        /// <value>The program identifier.</value>
        public long? ProgramID { get; set; }
        /// <summary>
        /// Gets or sets the name of the segment.
        /// </summary>
        /// <value>The name of the segment.</value>
        public string SegmentName { get; set; }
        /// <summary>
        /// Gets or sets the barcode.
        /// </summary>
        /// <value>The barcode.</value>
        public string Barcode { get; set; }
        /// <summary>
        /// Gets or sets the expiration date.
        /// </summary>
        /// <value>The expiration date.</value>
        public DateTime? ExpirationDate { get; set; }

        /// <summary>
        /// Gets or sets the expiration days.
        /// </summary>
        /// <value>
        /// The expiration days.
        /// </value>
        public Byte? ExpirationDays { get; set; }
        /// <summary>
        /// Gets or sets the expiration hours.
        /// </summary>
        /// <value>
        /// The expiration hours.
        /// </value>
        public Byte? ExpirationHours { get; set; }

        /// <summary>
        /// Gets or sets the offer master ex details.
        /// </summary>
        /// <value>The offer master ex details.</value>
        public OfferMasterEx OfferMasterExDetails { get; set; }
       
        public bool? IsPrivate { get; set; }
    }
    /// <summary>
    /// Class UpdatePlayerOfferStatus.
    /// </summary>
    public class UpdatePlayerOfferStatus
    {
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>The player identifier.</value>
        public string PlayerId { get; set; }
        /// <summary>
        /// Gets or sets the master offer identifier.
        /// </summary>
        /// <value>The master offer identifier.</value>
        public long MasterOfferId { get; set; }
        /// <summary>
        /// Gets or sets the tranction date.
        /// </summary>
        /// <value>The tranction date.</value>
        public DateTime TranctionDate { get; set; }
        /// <summary>
        /// Gets or sets the offer status.
        /// </summary>
        /// <value>The offer status.</value>
        public string OfferStatus { get; set; }
    }



    /// <summary>
    /// Class PlyersOffer.
    /// </summary>
    public class PlyersOffer
    {
        /// <summary>
        /// Gets or sets the player offer identifier.
        /// </summary>
        /// <value>The player offer identifier.</value>
        public long PlayerOfferID { get; set; }
        /// <summary>
        /// Gets or sets the segment identifier.
        /// </summary>
        /// <value>The segment identifier.</value>
        public long SegmentID { get; set; }
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>The player identifier.</value>
        public string PlayerId { get; set; }
        /// <summary>
        /// Gets or sets the player offer bar code value.
        /// </summary>
        /// <value>The player offer bar code value.</value>
        public string PlayerOfferBarCodeValue { get; set; }
        /// <summary>
        /// Gets or sets the is active.
        /// </summary>
        /// <value>The is active.</value>
        public string IsActive { get; set; }
    }

    /// <summary>
    /// Class OfferProperty.
    /// </summary>
    public class OfferProperty
    {
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>The property identifier.</value>
        public long PropertyID { get; set; }
        /// <summary>
        /// Gets or sets the property i ds.
        /// </summary>
        /// <value>The property i ds.</value>
        public string PropertyIDs { get; set; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is checked.
        /// </summary>
        /// <value><c>true</c> if this instance is checked; otherwise, <c>false</c>.</value>
        public bool IsChecked { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is group.
        /// </summary>
        /// <value><c>true</c> if this instance is group; otherwise, <c>false</c>.</value>
        public bool IsGroup { get; set; }
    }



    /// <summary>
    /// Enum PanelTypeEnum
    /// </summary>
    public enum PanelTypeEnum
    {
        /// <summary>
        /// The hotel
        /// </summary>
        HOTEL,
        /// <summary>
        /// The food
        /// </summary>
        FOOD,
        /// <summary>
        /// The gaming
        /// </summary>
        GAMING,
        /// <summary>
        /// The promotions
        /// </summary>
        PROMOTIONS,
        /// <summary>
        /// The event
        /// </summary>
        EVENT,
        /// <summary>
        /// The amenities
        /// </summary>
        AMENITIES,
        /// <summary>
        /// The slotdollar
        /// </summary>
        SLOTDOLLAR,
        /// <summary>
        /// The tournament
        /// </summary>
        TOURNAMENT,
        /// <summary>
        /// The misc
        /// </summary>
        MISC,
        /// <summary>
        /// The promo
        /// </summary>
        PROMO
    }


    /// <summary>
    /// Class CampaignDocuments.
    /// </summary>
    public class CampaignDocuments
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public long? ID { get; set; }
        /// <summary>
        /// Gets or sets the campaign identifier.
        /// </summary>
        /// <value>The campaign identifier.</value>
        public long? CampaignID { get; set; }
        /// <summary>
        /// Gets or sets the document type identifier.
        /// </summary>
        /// <value>The document type identifier.</value>
        public long? DocumentTypeID { get; set; }
        /// <summary>
        /// Gets or sets the document location.
        /// </summary>
        /// <value>The document location.</value>
        public string DocumentLocation { get; set; }
        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>The created by.</value>
        public string CreatedBy { get; set; }
        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>The created date.</value>
        public DateTime CreatedDate { get; set; }
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>The updated by.</value>
        public string UpdatedBy { get; set; }
        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>The updated date.</value>
        public DateTime UpdatedDate { get; set; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>The description.</value>
        public string Description { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="CampaignDocuments"/> is active.
        /// </summary>
        /// <value><c>null</c> if [active] contains no value, <c>true</c> if [active]; otherwise, <c>false</c>.</value>
        public bool? Active { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is primary image.
        /// </summary>
        /// <value><c>true</c> if this instance is primary image; otherwise, <c>false</c>.</value>
        public bool IsPrimaryImage { get; set; }
        /// <summary>
        /// Gets or sets the type of the MIME.
        /// </summary>
        /// <value>The type of the MIME.</value>
        public string MimeType { get; set; }
        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>The document.</value>
        public byte[] Document { get; set; }
    }
    /// <summary>
    /// Class CampaignDocumentType.
    /// </summary>
    public class CampaignDocumentType
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public long? ID { get; set; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>The description.</value>
        public string Description { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is image.
        /// </summary>
        /// <value><c>null</c> if [is image] contains no value, <c>true</c> if [is image]; otherwise, <c>false</c>.</value>
        public bool? IsImage { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="CampaignDocumentType"/> is active.
        /// </summary>
        /// <value><c>null</c> if [active] contains no value, <c>true</c> if [active]; otherwise, <c>false</c>.</value>
        public bool? Active { get; set; }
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
    }

    /// <summary>
    /// Class DisclaimerVariables.
    /// </summary>
    public class DisclaimerVariables
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public long? ID { get; set; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>The description.</value>
        public string Description { get; set; }
        /// <summary>
        /// Gets or sets the name of the variable.
        /// </summary>
        /// <value>The name of the variable.</value>
        public string VariableName { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="DisclaimerVariables"/> is active.
        /// </summary>
        /// <value><c>null</c> if [active] contains no value, <c>true</c> if [active]; otherwise, <c>false</c>.</value>
        public bool? Active { get; set; }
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
    }

    /// <summary>
    /// Class SubTypeElement.
    /// </summary>
    public class SubTypeElement
    {
        /// <summary>
        /// Gets or sets the name of the element.
        /// </summary>
        /// <value>The name of the element.</value>
        public OfferPanelElements ElementName { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [element visibility].
        /// </summary>
        /// <value><c>true</c> if [element visibility]; otherwise, <c>false</c>.</value>
        public bool ElementVisibility { get; set; }
    }

    /// <summary>
    /// Enum OfferPanelElements
    /// </summary>
    public enum OfferPanelElements
    {
        /// <summary>
        /// The yield rank
        /// </summary>
        YieldRank,
        /// <summary>
        /// The general offer
        /// </summary>
        GeneralOffer,
        /// <summary>
        /// The resource net code
        /// </summary>
        ResNetCode,
        /// <summary>
        /// The group code
        /// </summary>
        GroupCode,
        /// <summary>
        /// The multiplier
        /// </summary>
        Multiplier,
        /// <summary>
        /// The mystery prize
        /// </summary>
        MysteryPrize,
        /// <summary>
        /// The sweep stakes
        /// </summary>
        SweepStakes,
        /// <summary>
        /// The entries
        /// </summary>
        Entries,
        /// <summary>
        /// The event code
        /// </summary>
        EventCode,
        /// <summary>
        /// The maximum guests
        /// </summary>
        MaxGuests,
        /// <summary>
        /// The na
        /// </summary>
        NA,
        /// <summary>
        /// The require offer redemption
        /// </summary>
        RequireOfferRedemption,
        /// <summary>
        /// The earn points
        /// </summary>
        EarnPoints,
        /// <summary>
        /// The ebonus code
        /// </summary>
        EbonusCode,
        /// <summary>
        /// The days to expire
        /// </summary>
        DaysToExpire,
        /// <summary>
        /// The days to qualify
        /// </summary>
        DaysToQualify,
        /// <summary>
        /// The play amount
        /// </summary>
        PlayAmount,
        /// <summary>
        /// The get amount
        /// </summary>
        GetAmount,
        /// <summary>
        /// The credit type
        /// </summary>
        CreditType,
        /// <summary>
        /// The pin required
        /// </summary>
        PINRequired,
        /// <summary>
        /// The increment
        /// </summary>
        Increment
    }


    /// <summary>
    /// Enum OfferSubTypes
    /// </summary>
    public enum OfferSubTypes
    {
        /// <summary>
        /// The rateplan
        /// </summary>
        RATEPLAN,
        /// <summary>
        /// The dmcomp
        /// </summary>
        DMCOMP,
        /// <summary>
        /// The bogo
        /// </summary>
        BOGO,
        /// <summary>
        /// The folio
        /// </summary>
        FOLIO,
        /// <summary>
        /// The fit
        /// </summary>
        FIT,
        /// <summary>
        /// The casinorate
        /// </summary>
        CASINORATE,
        /// <summary>
        /// The compandrate
        /// </summary>
        COMPANDRATE,
        /// <summary>
        /// The compandfood
        /// </summary>
        COMPANDFOOD,
        /// <summary>
        /// The acquisition
        /// </summary>
        ACQUISITION,

        /// <summary>
        /// The discount
        /// </summary>
        DISCOUNT,
        /// <summary>
        /// The comp
        /// </summary>
        COMP,
        /// <summary>
        /// The paywithpoints
        /// </summary>
        PAYWITHPOINTS,
        /// <summary>
        /// The playandeat
        /// </summary>
        PLAYANDEAT,
        /// <summary>
        /// The leasednonleased
        /// </summary>
        LEASEDNONLEASED,
        /// <summary>
        /// The credit
        /// </summary>
        CREDIT,
        /// <summary>
        /// The buffetcomp
        /// </summary>
        BUFFETCOMP,
        /// <summary>
        /// The buffetbogo
        /// </summary>
        BUFFETBOGO,
        /// <summary>
        /// The buffetdiscount
        /// </summary>
        BUFFETDISCOUNT,
        /// <summary>
        /// The buyandget
        /// </summary>
        BUYANDGET,

        /// <summary>
        /// The tablebet
        /// </summary>
        TABLEBET,
        /// <summary>
        /// The race
        /// </summary>
        RACE,
        /// <summary>
        /// The sports
        /// </summary>
        SPORTS,
        /// <summary>
        /// The multiplier
        /// </summary>
        MULTIPLIER,
        /// <summary>
        /// The bonuspoints
        /// </summary>
        BONUSPOINTS,
        /// <summary>
        /// The tablematchplay
        /// </summary>
        TABLEMATCHPLAY,

        /// <summary>
        /// The sweepstakes
        /// </summary>
        SWEEPSTAKES,
        /// <summary>
        /// The giveawayfree
        /// </summary>
        GIVEAWAYFREE,
        /// <summary>
        /// The hotseat
        /// </summary>
        HOTSEAT,
        /// <summary>
        /// The giveawayearn
        /// </summary>
        GIVEAWAYEARN,
        /// <summary>
        /// The kioskgame
        /// </summary>
        KIOSKGAME,
        /// <summary>
        /// The cashgrab
        /// </summary>
        CASHGRAB,
        /// <summary>
        /// The freespin
        /// </summary>
        FREESPIN,

        /// <summary>
        /// The vip
        /// </summary>
        VIP,
        /// <summary>
        /// The show
        /// </summary>
        SHOW,
        /// <summary>
        /// The food
        /// </summary>
        FOOD,
        /// <summary>
        /// The sport
        /// </summary>
        SPORT,
        /// <summary>
        /// The holiday
        /// </summary>
        HOLIDAY,

        /// <summary>
        /// The bowlingcomp
        /// </summary>
        BOWLINGCOMP,
        /// <summary>
        /// The bowlingdiscount
        /// </summary>
        BOWLINGDISCOUNT,
        /// <summary>
        /// The bowlingpaywithpoints
        /// </summary>
        BOWLINGPAYWITHPOINTS,
        /// <summary>
        /// The moviecomp
        /// </summary>
        MOVIECOMP,
        /// <summary>
        /// The moviediscount
        /// </summary>
        MOVIEDISCOUNT,
        /// <summary>
        /// The moviepaywithpoints
        /// </summary>
        MOVIEPAYWITHPOINTS,
        /// <summary>
        /// The racetrackcomp
        /// </summary>
        RACETRACKCOMP,
        /// <summary>
        /// The racetrackdiscount
        /// </summary>
        RACETRACKDISCOUNT,
        /// <summary>
        /// The racetrackpaywithpoints
        /// </summary>
        RACETRACKPAYWITHPOINTS,
        /// <summary>
        /// The saloncomp
        /// </summary>
        SALONCOMP,
        /// <summary>
        /// The salondiscount
        /// </summary>
        SALONDISCOUNT,
        /// <summary>
        /// The salonpaywithpoints
        /// </summary>
        SALONPAYWITHPOINTS,
        /// <summary>
        /// The spacomp
        /// </summary>
        SPACOMP,
        /// <summary>
        /// The spadiscount
        /// </summary>
        SPADISCOUNT,
        /// <summary>
        /// The spapaywithpoints
        /// </summary>
        SPAPAYWITHPOINTS,
        /// <summary>
        /// The giftshopcomp
        /// </summary>
        GIFTSHOPCOMP,
        /// <summary>
        /// The giftshopdiscount
        /// </summary>
        GIFTSHOPDISCOUNT,
        /// <summary>
        /// The giftshoppaywithpoints
        /// </summary>
        GIFTSHOPPAYWITHPOINTS,

        /// <summary>
        /// The survey
        /// </summary>
        SURVEY,
        /// <summary>
        /// The bus
        /// </summary>
        BUS,
        /// <summary>
        /// The other
        /// </summary>
        OTHER,

        /// <summary>
        /// The directmarketing
        /// </summary>
        DIRECTMARKETING,
        /// <summary>
        /// The transportation
        /// </summary>
        TRANSPORTATION,
        /// <summary>
        /// The promotion
        /// </summary>
        PROMOTION,
        /// <summary>
        /// The servicerecovery
        /// </summary>
        SERVICERECOVERY,
        /// <summary>
        /// The generaloffer
        /// </summary>
        GENERALOFFER,
        /// <summary>
        /// The prize
        /// </summary>
        PRIZE,
        /// <summary>
        /// The host
        /// </summary>
        HOST,
        /// <summary>
        /// The earnandget
        /// </summary>
        EARNANDGET,

        /// <summary>
        /// The bingo
        /// </summary>
        BINGO,
        /// <summary>
        /// The keno
        /// </summary>
        KENO,
        /// <summary>
        /// The slot
        /// </summary>
        SLOT,
        /// <summary>
        /// The table
        /// </summary>
        TABLE,
        /// <summary>
        /// The poker
        /// </summary>
        POKER,
        /// <summary>
        /// The blackjack
        /// </summary>
        BLACKJACK,
        /// <summary>
        /// The baccarat
        /// </summary>
        BACCARAT,
        /// <summary>
        /// The palgow
        /// </summary>
        PALGOW,
        /// <summary>
        /// The craps
        /// </summary>
        CRAPS,
        /// <summary>
        /// The golf
        /// </summary>
        GOLF,
        /// <summary>
        /// The spinyourway
        /// </summary>
        SPINYOURWAY,
        /// <summary>
        /// The shoppingspree
        /// </summary>
        SHOPPINGSPREE,
        /// <summary>
        /// The misc
        /// </summary>
        MISC,

        /// <summary>
        /// The default
        /// </summary>
        DEFAULT
    }
}
