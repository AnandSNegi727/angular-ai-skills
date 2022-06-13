using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;

namespace ATI.Loyalty.Lite.Entity
{
    /// <summary>
    /// EarningRatingTableDetail Class
    /// </summary>
    /// <seealso cref="ATI.Loyalty.Lite.Entity.IEarningRatingDetail" />
    public class EarningRatingTableDetail : IEarningRatingDetail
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
        /// Gets or sets the location identifier.
        /// </summary>
        /// <value>
        /// The location identifier.
        /// </value>
        public string LocationID { get; set; }

        /// <summary>
        /// Gets or sets the game identifier.
        /// </summary>
        /// <value>
        /// The game identifier.
        /// </value>
        public string GameID { get; set; }

        /// <summary>
        /// Gets or sets the dept identifier.
        /// </summary>
        /// <value>
        /// The dept identifier.
        /// </value>
        public string DeptID { get; set; }

        /// <summary>
        /// Gets or sets the area identifier.
        /// </summary>
        /// <value>
        /// The area identifier.
        /// </value>
        public string AreaID { get; set; }

        /// <summary>
        /// Gets or sets the time played.
        /// </summary>
        /// <value>
        /// The time played.
        /// </value>
        public long TimePlayed { get; set; }

        /// <summary>
        /// Gets or sets the marker buy in.
        /// </summary>
        /// <value>
        /// The marker buy in.
        /// </value>
        public decimal MarkerBuyIn { get; set; }

        /// <summary>
        /// Gets or sets the CPV buy in.
        /// </summary>
        /// <value>
        /// The CPV buy in.
        /// </value>
        public decimal CpvBuyIn { get; set; }
        /// <summary>
        /// Gets or sets the other buy in.
        /// </summary>
        /// <value>
        /// The other buy in.
        /// </value>
        public decimal OtherBuyIn { get; set; }
        /// <summary>
        /// Converts to talbuyin.
        /// </summary>
        /// <value>
        /// The total buy in.
        /// </value>
        public decimal TotalBuyIn { get; set; }
        /// <summary>
        /// Gets or sets the cash buy in.
        /// </summary>
        /// <value>
        /// The cash buy in.
        /// </value>
        public decimal CashBuyIn { get; set; }
        /// <summary>
        /// Gets or sets the money buy in.
        /// </summary>
        /// <value>
        /// The money buy in.
        /// </value>
        public decimal MoneyBuyIn { get; set; }
        /// <summary>
        /// Gets or sets the chip in.
        /// </summary>
        /// <value>
        /// The chip in.
        /// </value>
        public decimal ChipIn { get; set; }
        /// <summary>
        /// Gets or sets the chip out.
        /// </summary>
        /// <value>
        /// The chip out.
        /// </value>
        public decimal ChipOut { get; set; }

        /// <summary>
        /// Gets or sets the redeem cash.
        /// </summary>
        /// <value>
        /// The redeem cash.
        /// </value>
        public decimal RedeemCash { get; set; }
        /// <summary>
        /// Gets or sets the redeem chip.
        /// </summary>
        /// <value>
        /// The redeem chip.
        /// </value>
        public decimal RedeemChip { get; set; }
        /// <summary>
        /// Gets or sets the rated by.
        /// </summary>
        /// <value>
        /// The rated by.
        /// </value>
        public decimal RatedBy { get; set; }
        /// <summary>
        /// Gets or sets the calculate theo PCT.
        /// </summary>
        /// <value>
        /// The calculate theo PCT.
        /// </value>
        public decimal CalcTheoPct { get; set; }
        /// <summary>
        /// Gets or sets the table ave bet.
        /// </summary>
        /// <value>
        /// The table ave bet.
        /// </value>
        public decimal TableAveBet { get; set; }
        /// <summary>
        /// Gets or sets the table actualwin.
        /// </summary>
        /// <value>
        /// The table actualwin.
        /// </value>
        public decimal TableActualwin { get; set; }
        /// <summary>
        /// Gets or sets the table theo win.
        /// </summary>
        /// <value>
        /// The table theo win.
        /// </value>
        public decimal TableTheoWin { get; set; }
        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public RatingType Type { get; set; }
        public string UniversalPlayerID { get; set; }
        public string RatingSourceID { get; set; }
    }
}
