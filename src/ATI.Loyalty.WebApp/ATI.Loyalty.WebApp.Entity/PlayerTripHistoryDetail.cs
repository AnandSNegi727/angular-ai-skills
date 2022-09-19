using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class PlayerTripHistoryDetail
    {
        public long TripNumber { get; set; }

        public string PropertyCode { get; set; }

        public string PropertyName { get; set; }

        public string TripStartDTO { get; set; }

        public string TripEndDTO { get; set; }

        public string RatingTypeName { get; set; }

        public long? RatingTypeID { get; set; }

        public string NumberOfDays { get; set; }

        public string Theo { get; set; }

        public string ActualWinORLoss { get; set; }

        public string Spend { get; set; }

        public string AvgDailyTheo { get; set; }

        public string AvgDailyWin { get; set; }

        public string AvgDailySpend { get; set; }

        public string TimePlayed { get; set; }

        public string CoinIn { get; set; }

        public string BuyIn { get; set; }

        public string AverageBet { get; set; }

        public string Jackpot { get; set; }

        public string UniversalPromoAdjusted { get; set; }

        public string TierPointsAdjustment { get; set; }

        public string UniversalPromoRedeemed { get; set; }

        public string CompDollarsUsed { get; set; }

        public string DiscretionaryComps { get; set; }

        public string PointsRedeemed { get; set; }

        public string OfferRedeemed { get; set; }

        public string PointsRedeemedAtEGM { get; set; }

        public string CompsEarned { get; set; }

        public string Wager { get; set; }

        public string PointsBucketAwardRedeemed { get; set; }

        public string CompsBucketAwardRedeemed { get; set; }

        public string PointsPrizeRedeemed { get; set; }

        public string CompsPrizeRedeemed { get; set; }

        public IEnumerable<PlayerTripHistoryDetail> PlayerTripRatings { get; set; }

    }
}
