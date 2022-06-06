namespace ATI.Loyalty.Lite.Entity.Enum
{
   /// <summary>
        /// Enum OverRideType
        /// </summary>
        public enum OverRideType
        {
            /// <summary>
            /// The none
            /// </summary>
            None = 0,
            /// <summary>
            /// The adjust tier point
            /// </summary>
            AdjustTierPoint = 1,
            /// <summary>
            /// The adjustplayertier
            /// </summary>
            Adjustplayertier = 2,
            /// <summary>
            /// The adjust comp earning
            /// </summary>
            AdjustCompEarning = 3,
            /// <summary>
            /// The issue comp
            /// </summary>
            IssueComp = 4,
            /// <summary>
            /// The adjust choice credit
            /// </summary>
            AdjustChoiceCredit = 5,
            /// <summary>
            /// The linkplayer
            /// </summary>
            Linkplayer = 6,
            /// <summary>
            /// The unlinkplayer
            /// </summary>
            Unlinkplayer = 7,
            /// <summary>
            /// The redeem choice credit
            /// </summary>
            RedeemChoiceCredit = 8,
            /// <summary>
            /// The reset tier
            /// </summary>
            ResetTier = 9,
            /// <summary>
            /// The delete dap
            /// </summary>
            DeleteDAP = 10,
            /// <summary>
            /// The pin update
            /// </summary>
            PinUpdate = 11,
            /// <summary>
            /// The add player to promotion list
            /// </summary>
            AddPlayerToPromotionList = 12,
            /// <summary>
            /// The assign offer
            /// </summary>
            AssignOffer = 15,
            /// <summary>
            /// The delete offer
            /// </summary>
            DeleteOffer = 16,
            /// <summary>
            /// The adjust cashback points
            /// </summary>
            AdjustCashbackPoints = 17,
            /// <summary>
            /// The adjust awarded
            /// </summary>
            AdjustAwarded = 10015,
            /// <summary>
            /// The adjust activated
            /// </summary>
            AdjustActivated = 10016,
            /// <summary>
            /// The purge exception
            /// </summary>
            PurgeException = 20017,
            //RedeemOffer = 20018,
            /// <summary>
            /// The redeem offer
            /// </summary>
            RedeemOffer = 30018,   // HA1568, in current version of database on 10.0.1.43 and 10.0.1.44, 13 is VoidComp, 30018 is RedeemOffer
            /// <summary>
            /// The user login
            /// </summary>
            UserLogin = 20019,
            /// <summary>
            /// The adjust gift points
            /// </summary>
            AdjustGiftPoints = 20021,
            /// <summary>
            /// The adjust theo earning
            /// </summary>
            AdjustTheoEarning = 20022,
            /// <summary>
            /// The reserve offer
            /// </summary>
            ReserveOffer = 20023,
            /// <summary>
            /// The void point comp
            /// </summary>
            VoidPointComp = 40001,
            /// <summary>
            /// The adjust promo dollars
            /// </summary>
            AdjustPromoDollars = 80000,
            AddConfigExclusion = 60060,
            RemoveConfigExclusion = 60059,
            VoidBucketBalance = 61001,
    }
}