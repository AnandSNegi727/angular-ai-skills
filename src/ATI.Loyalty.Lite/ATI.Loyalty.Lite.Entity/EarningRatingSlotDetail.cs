using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;

namespace ATI.Loyalty.Lite.Entity
{
    /// <summary>
    /// EarningRatingSlotDetail Class
    /// </summary>
    /// <seealso cref="ATI.Loyalty.Lite.Entity.IEarningRatingDetail" />
    public class EarningRatingSlotDetail : IEarningRatingDetail
    {
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public Int64 PlayerId { get; set; }

        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets the type of the rating.
        /// </summary>
        /// <value>
        /// The type of the rating.
        /// </value>
        public string RatingType { get; set; }
        /// <summary>
        /// Gets or sets the game date.
        /// </summary>
        /// <value>
        /// The game date.
        /// </value>
        public DateTime GameDate { get; set; }

        /// <summary>
        /// Gets or sets the machine identifier.
        /// </summary>
        /// <value>
        /// The machine identifier.
        /// </value>
        public string AssetNumber { get; set; }

        /// <summary>
        /// Gets or sets the game identifier.
        /// </summary>
        /// <value>
        /// The game identifier.
        /// </value>
        public string GameID { get; set; }

        /// <summary>
        /// Gets or sets the denom identifier.
        /// </summary>
        /// <value>
        /// The denom identifier.
        /// </value>
        public decimal DenomId { get; set; }

        /// <summary>
        /// Gets or sets the time played.
        /// </summary>
        /// <value>
        /// The time played.
        /// </value>
        public Int32 TimePlayed { get; set; }

        /// <summary>
        /// Gets or sets the eft in.
        /// </summary>
        /// <value>
        /// The eft in.
        /// </value>
        public decimal EftIn { get; set; }

        /// <summary>
        /// Gets or sets the wat in.
        /// </summary>
        /// <value>
        /// The wat in.
        /// </value>
        public decimal WatIn { get; set; }

        /// <summary>
        /// Gets or sets the promo in.
        /// </summary>
        /// <value>
        /// The promo in.
        /// </value>
        public decimal PromoIn { get; set; }

        /// <summary>
        /// Gets or sets the total buy in.
        /// </summary>
        /// <value>
        /// The total buy in.
        /// </value>
        public decimal TotalBuyIn { get; set; }

        /// <summary>
        /// Gets or sets the jackpots won.
        /// </summary>
        /// <value>
        /// The jackpots won.
        /// </value>
        public decimal JackpotsWon { get; set; }

        /// <summary>
        /// Gets or sets the calculate theo PCT.
        /// </summary>
        /// <value>
        /// The calculate theo PCT.
        /// </value>
        public decimal CalcTheoPct { get; set; }

        /// <summary>
        /// Gets or sets the slot average bet.
        /// </summary>
        /// <value>
        /// The slot average bet.
        /// </value>
        public decimal SlotAvgBet { get; set; }

        /// <summary>
        /// Gets or sets the slot actualwin.
        /// </summary>
        /// <value>
        /// The slot actualwin.
        /// </value>
        public decimal SlotActualwin { get; set; }

        /// <summary>
        /// Gets or sets the slot theo win.
        /// </summary>
        /// <value>
        /// The slot theo win.
        /// </value>
        public decimal SlotTheoWin { get; set; }

        /// <summary>
        /// Gets or sets the theme identifier.
        /// </summary>
        /// <value>
        /// The theme identifier.
        /// </value>
        public string ThemeID { get; set; }

        /// <summary>
        /// Gets or sets the sub game number.
        /// </summary>
        /// <value>
        /// The sub game number.
        /// </value>
        public int SubGameNumber { get; set; }

        /// <summary>
        /// Gets or sets the sub game description.
        /// </summary>
        /// <value>
        /// The sub game description.
        /// </value>
        public string SubGameDescription { get; set; }

        /// <summary>
        /// Gets or sets the game par percentage.
        /// </summary>
        /// <value>
        /// The game par percentage.
        /// </value>
        public decimal GameParPercentage { get; set; }

        /// <summary>
        /// Gets or sets the played denom in money.
        /// </summary>
        /// <value>
        /// The played denom in money.
        /// </value>
        public string PlayedDenomInMoney { get; set; }

        /// <summary>
        /// Gets or sets the mg md enabled.
        /// </summary>
        /// <value>
        /// The mg md enabled.
        /// </value>
        public string MGMDEnabled { get; set; }

        public string SessionID { get; set; }

        public string GameSequence { get; set; }

        public string PayTableID { get; set; }

        public string AdditionalGameID { get; set; }

        public string MeterDenomination { get; set; }

        public string SlotSubGameThemeID { get; set; }

        public RatingType Type { get; set; }
    }
}
