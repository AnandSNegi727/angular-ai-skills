using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class VoidPlayerRating
    {
        /// <summary>
        /// Gets or sets the universal player identifier.
        /// </summary>
        /// <value>
        /// The universal player identifier.
        /// </value>
        public string UniversalPlayerID { get; set; }
        /// <summary>
        /// Gets or sets the gaming date.
        /// </summary>
        /// <value>
        /// The gaming date.
        /// </value>
        public DateTime GamingDate { get; set; }
        /// <summary>
        /// Gets or sets the transaction date time.
        /// </summary>
        /// <value>
        /// The transaction date time.
        /// </value>
        public DateTime TransactionDateTime { get; set; }
        /// <summary>
        /// Gets or sets the type of the rating.
        /// </summary>
        /// <value>
        /// The type of the rating.
        /// </value>
        public string RatingType { get; set; }
        /// <summary>
        /// Gets or sets the rating source identifier.
        /// </summary>
        /// <value>
        /// The rating source identifier.
        /// </value>
        public string RatingSourceId { get; set; }
        /// <summary>
        /// Gets or sets the rating identifier.
        /// </summary>
        /// <value>
        /// The rating identifier.
        /// </value>
        public long RatingId { get; set; }
    }
}
