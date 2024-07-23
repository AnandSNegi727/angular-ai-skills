using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using System.Diagnostics.CodeAnalysis;

namespace ATI.Loyalty.Lite.Entity
{
    [ExcludeFromCodeCoverage]
    [DataContract]
    public class AccountDetailsInfo
    {
        [DataMember]
        public long PlayerId { get; set; }
        [DataMember]
        public String PlayerName { get; set; }
        [DataMember]
        public string Title { get; set; }
        [DataMember]
        public string FirstName { get; set; }
        [DataMember]
        public string MiddleName { get; set; }
        [DataMember]
        public string LastName { get; set; }
        [DataMember]
        public byte[] Image { get; set; }
        [DataMember]
        public String UniversalId { get; set; }
        [DataMember]
        public String Status { get; set; }
        [DataMember]
        public string EnrollmentName { get; set; }
        [DataMember]
        public long EnrollmentTypeMasterID { get; set; }

        [DataMember]
        public Decimal momentumDollars { get; set; }
        [DataMember]
        public string momentumDollarsDisplay { get; set; }

        [DataMember]
        public Decimal StatusPoints { get; set; }
        [DataMember]
        public string StatusPointsDisplay { get; set; }

        [DataMember]
        public Decimal ChoiceCredits { get; set; }
        [DataMember]
        public string ChoiceCreditsDisplay { get; set; }

        [DataMember]
        public String CurrentTier { get; set; }
        [DataMember]
        public String NextTier { get; set; }
        [DataMember]
        public decimal PointsToNextTier { get; set; }
        [DataMember]
        public decimal PointsToNextAchiever { get; set; }
        [DataMember]
        public string AcceleratorFlag { get; set; }
        [DataMember]
        public string UntilDate { get; set; }
        [DataMember]
        public string UntilTime { get; set; }
        [DataMember]
        public String MissingInfo { get; set; }
        [DataMember]
        public string Flag { get; set; }
        [DataMember]
        public List<LinkPlayerinfo> Linkplayers { get; set; }
        [DataMember]
        public bool DiscreetPlayer { get; set; }

        [DataMember]
        public decimal CashbackPoints { get; set; }
        [DataMember]
        public string CashbackPointsDisplay { get; set; }

        [DataMember]
        public decimal GiftPoints { get; set; }
        [DataMember]
        public string GiftPointsDisplay { get; set; }
        [DataMember]
        public decimal Bucketbalance { get; set; }
        [DataMember]
        public string BucketbalanceDisplay { get; set; }

        [DataMember]
        public bool IsPlayerIntrested { get; set; }

        [DataMember]
        public decimal DiscretionaryComp { get; set; }
        [DataMember]
        public string DiscretionaryCompDisplay { get; set; }
        [DataMember]
        public DateTime ExpirationDate { get; set; }
        [DataMember]
        public bool IsCredit { get; set; }
        [DataMember]
        public bool IsLimited { get; set; }
        [DataMember]
        public decimal PointsToRetainTier { get; set; }
    }
    [DataContract]
    public class PlayerPoints
    {
        [DataMember]
        public decimal Bucketbalance { get; set; }
        [DataMember]
        public string BucketDisplaybalance { get; set; }
        [DataMember]
        public string BucketBalanceDesc { get; set; }
        [DataMember]
        public long BucketTypeID { get; set; }

    }
    [DataContract]
    public class TierInfoPlayer
    {
        [DataMember]
        public String CurrentTier { get; set; }
        [DataMember]
        public String NextTier { get; set; }
        [DataMember]
        public decimal PointsToNextTier { get; set; }
        [DataMember]
        public decimal PointsToNextAchiever { get; set; }
        [DataMember]
        public long PlayerId { get; set; }
        [DataMember]
        public Decimal StatusPoints { get; set; }
        [DataMember]
        public DateTime ExpirationDate { get; set; }
        [DataMember]
        public decimal PointsToRetainTier { get; set; }
    }
    [DataContract]
    public class propertyIdDet
    {
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        [DataMember]
        public long PropertyID { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [default flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [default flag]; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool DefaultFlag { get; set; }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        [DataMember]
        public string PropertyName { get; set; }
        /// <summary>
        /// Gets or sets the PBT promo method.
        /// </summary>
        /// <value>
        /// The PBT promo method.
        /// </value>
        [DataMember]
        public string PBTPromoMethod { get; set; }
    }

    [DataContract]
    public class balanceExceptionDet
    {
        [DataMember]
        public long BucketViewId { get; set; }
        [DataMember]
        public string BucketViewName { get; set; }
    }
    [DataContract]
    public class ADGroupFunctions
    {
        [DataMember]
        public long ADFunctionID { get; set; }
        [DataMember]
        public long ADGroupID { get; set; }
        [DataMember]
        public string ADGroupFunctionDesc { get; set; }
    }
    [DataContract]
    public class PlayerInf
    {
        [DataMember]
        public string PlayerName { get; set; }
        [DataMember]
        public string TierName { get; set; }
        [DataMember]
        public string Title { get; set; }
        [DataMember]
        public string FirstName { get; set; }
        [DataMember]
        public string MiddleName { get; set; }
        [DataMember]
        public string LastName { get; set; }
        [DataMember]
        public bool DiscreetPlayer { get; set; }
        [DataMember]
        public string EnrollmentName { get; set; }
        [DataMember]
        public long EnrollmentTypeMasterID { get; set; }
    }

    [DataContract]
    public class AppMessages
    {
        [DataMember]
        public string MsgCode { get; set; }
        [DataMember]
        public string MsgDesc { get; set; }
    }
    [DataContract]
    public class LinkPlayerinfo
    {
        [DataMember]
        public string PlayerId { get; set; }
        [DataMember]
        public string FullName { get; set; }
        [DataMember]
        public bool DiscreetPlayer { get; set; }
        //[DataMember]
        //public string UniversalPlayerID { get; set; }
    }

    [DataContract]
    public class DAPPlayerPlans
    {
        [DataMember]
        public string DAPPlan { get; set; }
        [DataMember]
        public DateTime EffectiveDate { get; set; }
        [DataMember]
        public DateTime ExpirationDate { get; set; }
        [DataMember]
        public long PumaRegID { get; set; }
        [DataMember]
        public string PlayerHexKey { get; set; }
        [DataMember]
        public string Properties { get; set; }
    }
    [DataContract]
    public class PropertyDAPPlayerPlans
    {
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        [DataMember]
        public string PropertyName { get; set; }
        /// <summary>
        /// Gets or sets the dap plan.
        /// </summary>
        /// <value>
        /// The dap plan.
        /// </value>
        [DataMember]
        public string DAPPlan { get; set; }
        /// <summary>
        /// Gets or sets the effective date.
        /// </summary>
        /// <value>
        /// The effective date.
        /// </value>
        [DataMember]
        public DateTime EffectiveDate { get; set; }
        /// <summary>
        /// Gets or sets the expiration date.
        /// </summary>
        /// <value>
        /// The expiration date.
        /// </value>
        [DataMember]
        public DateTime ExpirationDate { get; set; }
        /// <summary>
        /// Gets or sets the player status code identifier.
        /// </summary>
        /// <value>
        /// The player status code identifier.
        /// </value>
        [DataMember]
        public long PlayerStatusCodeId { get; set; }
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        [DataMember]
        public long PropertyID { get; set; }
    }
}
