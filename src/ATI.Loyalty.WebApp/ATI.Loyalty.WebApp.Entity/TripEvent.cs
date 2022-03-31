using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class TripEvent
    {
        /// <summary>
        /// Gets or sets the rating identifier.
        /// </summary>
        /// <value>
        /// The rating identifier.
        /// </value>
        public long RatingId { get; set; }

        /// <summary>
        /// Gets or sets the type of the game.
        /// </summary>
        /// <value>
        /// The type of the game.
        /// </value>
        public string GameType { get; set; }

        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public long PlayerId { get; set; }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyId { get; set; }

        /// <summary>
        /// Gets or sets the days played.
        /// </summary>
        /// <value>
        /// The days played.
        /// </value>
        public int DaysPlayed { get; set; }

        /// <summary>
        /// Gets or sets the coin in.
        /// </summary>
        /// <value>
        /// The coin in.
        /// </value>
        public decimal CoinIn { get; set; }

        /// <summary>
        /// Gets or sets the coin out.
        /// </summary>
        /// <value>
        /// The coin out.
        /// </value>
        public decimal CoinOut { get; set; }

        /// <summary>
        /// Gets or sets the jack pots.
        /// </summary>
        /// <value>
        /// The jack pots.
        /// </value>
        public decimal JackPots { get; set; }

        /// <summary>
        /// Gets or sets the downloadable balance.
        /// </summary>
        /// <value>
        /// The downloadable balance.
        /// </value>
        public decimal DownloadableBalance { get; set; }

        /// <summary>
        /// Gets or sets the actual win.
        /// </summary>
        /// <value>
        /// The actual win.
        /// </value>
        public decimal ActualWin { get; set; }

        /// <summary>
        /// Gets or sets the theo win.
        /// </summary>
        /// <value>
        /// The theo win.
        /// </value>
        public decimal TheoWin { get; set; }

        /// <summary>
        /// Gets or sets the average bet.
        /// </summary>
        /// <value>
        /// The average bet.
        /// </value>
        public decimal AverageBet { get; set; }

        /// <summary>
        /// Gets or sets the time played.
        /// </summary>
        /// <value>
        /// The time played.
        /// </value>
        public int TimePlayed { get; set; }

        /// <summary>
        /// Gets or sets the buy in cash.
        /// </summary>
        /// <value>
        /// The buy in cash.
        /// </value>
        public decimal BuyInCash { get; set; }

        /// <summary>
        /// Gets or sets the buy in credit.
        /// </summary>
        /// <value>
        /// The buy in credit.
        /// </value>
        public decimal BuyInCredit { get; set; }

        /// <summary>
        /// Gets or sets the buy in total.
        /// </summary>
        /// <value>
        /// The buy in total.
        /// </value>
        public decimal BuyInTotal { get; set; }

        /// <summary>
        /// Gets or sets the comps earned.
        /// </summary>
        /// <value>
        /// The comps earned.
        /// </value>
        public decimal CompsEarned { get; set; }

        /// <summary>
        /// Gets or sets the comps redeemed.
        /// </summary>
        /// <value>
        /// The comps redeemed.
        /// </value>
        public decimal CompsRedeemed { get; set; }

        /// <summary>
        /// Gets or sets the tier points earned.
        /// </summary>
        /// <value>
        /// The tier points earned.
        /// </value>
        public decimal TierPointsEarned { get; set; }

        /// <summary>
        /// Gets or sets the tier points manually adjusted.
        /// </summary>
        /// <value>
        /// The tier points manually adjusted.
        /// </value>
        public decimal TierPointsManuallyAdjusted { get; set; }

        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy { get; set; }

        /// <summary>
        /// Gets or sets the trans date.
        /// </summary>
        /// <value>
        /// The trans date.
        /// </value>
        public DateTime TransDate { get; set; }

        /// <summary>
        /// Gets or sets the type of the event.
        /// </summary>
        /// <value>
        /// The type of the event.
        /// </value>
        public string EventType { get; set; }

        /// <summary>
        /// Gets or sets the game date.
        /// </summary>
        /// <value>
        /// The game date.
        /// </value>
        public DateTime GameDate { get; set; }

        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        /// <value>
        /// The amount.
        /// </value>
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the bucket type identifier.
        /// </summary>
        /// <value>
        /// The bucket type identifier.
        /// </value>
        public long BucketTypeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is point.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is point; otherwise, <c>false</c>.
        /// </value>
        public bool IsPoint { get; set; }

        /// <summary>
        /// Gets or sets the comp detail identifier.
        /// </summary>
        /// <value>
        /// The comp detail identifier.
        /// </value>
        public long CompDetailId { get; set; }

        /// <summary>
        /// Gets or sets the prize redemption identifier.
        /// </summary>
        /// <value>
        /// The prize redemption identifier.
        /// </value>
        public long PrizeRedemptionId { get; set; }

        /// <summary>
        /// Gets or sets the player offer identifier.
        /// </summary>
        /// <value>
        /// The player offer identifier.
        /// </value>
        public long PlayerOfferId { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }
    }
}
