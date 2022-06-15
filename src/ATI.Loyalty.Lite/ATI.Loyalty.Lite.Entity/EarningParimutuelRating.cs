using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;

namespace ATI.Loyalty.Lite.Entity
{
    /// <summary>
    /// EarningParimutuelRating
    /// </summary>
    public class EarningParimutuelRating : IEarningRatingDetail
    {
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public long PlayerId { get; set; }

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
        /// Gets or sets the parimutuel actual win.
        /// </summary>
        /// <value>
        /// The parimutuel actual win.
        /// </value>
        public decimal ParimutuelActualWin { get; set; }
        /// <summary>
        /// Gets or sets the parimutuel handle.
        /// </summary>
        /// <value>
        /// The parimutuel handle.
        /// </value>
        public decimal ParimutuelHandle { get; set; }
        /// <summary>
        /// Gets or sets the parimutuel theo win.
        /// </summary>
        /// <value>
        /// The parimutuel theo win.
        /// </value>
        public decimal ParimutuelTheoWin { get; set; }
        /// <summary>
        /// Gets or sets the parimutuel games.
        /// </summary>
        /// <value>
        /// The parimutuel games.
        /// </value>
        public int ParimutuelGames { get; set; }
        /// <summary>
        /// Gets or sets the r factor.
        /// </summary>
        /// <value>
        /// The r factor.
        /// </value>
        public decimal RFactor { get; set; }
        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public RatingType Type { get; set; }
    }
}
