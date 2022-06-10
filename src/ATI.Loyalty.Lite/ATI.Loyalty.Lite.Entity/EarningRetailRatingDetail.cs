using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;

namespace ATI.Loyalty.Lite.Entity
{
    /// <summary>
    /// EarningRetailRatingDetail
    /// </summary>
    /// <seealso cref="ATI.Loyalty.Lite.Entity.IEarningRatingDetail" />
    public class EarningRetailRatingDetail : IEarningRatingDetail
    {
        /// <summary>
        /// Gets or sets the check number.
        /// </summary>
        /// <value>
        /// The check number.
        /// </value>
        public string CheckNumber { get; set; }

        /// <summary>
        /// Gets or sets the retail outlet identifier.
        /// </summary>
        /// <value>
        /// The retail outlet identifier.
        /// </value>
        public string RetailOutletID { get; set; }

        /// <summary>
        /// Gets or sets the issue employee.
        /// </summary>
        /// <value>
        /// The issue employee.
        /// </value>
        public string IssueEmployee { get; set; }

        /// <summary>
        /// Gets or sets the store description.
        /// </summary>
        /// <value>
        /// The store description.
        /// </value>
        public string StoreDescription { get; set; }

        /// <summary>
        /// Gets or sets the room amount.
        /// </summary>
        /// <value>
        /// The room amount.
        /// </value>
        public decimal RoomAmount { get; set; }

        /// <summary>
        /// Gets or sets the food amount.
        /// </summary>
        /// <value>
        /// The food amount.
        /// </value>
        public decimal FoodAmount { get; set; }

        /// <summary>
        /// Gets or sets the beverage amount.
        /// </summary>
        /// <value>
        /// The beverage amount.
        /// </value>
        public decimal BeverageAmount { get; set; }

        /// <summary>
        /// Gets or sets the transportation amount.
        /// </summary>
        /// <value>
        /// The transportation amount.
        /// </value>
        public decimal TransportationAmount { get; set; }

        /// <summary>
        /// Gets or sets the spa amount.
        /// </summary>
        /// <value>
        /// The spa amount.
        /// </value>
        public decimal SpaAmount { get; set; }

        /// <summary>
        /// Gets or sets the retail amount.
        /// </summary>
        /// <value>
        /// The retail amount.
        /// </value>
        public decimal RetailAmount { get; set; }

        /// <summary>
        /// Gets or sets the misc amount.
        /// </summary>
        /// <value>
        /// The misc amount.
        /// </value>
        public decimal MiscAmount { get; set; }

        /// <summary>
        /// Gets or sets the tax.
        /// </summary>
        /// <value>
        /// The tax.
        /// </value>
        public decimal Tax { get; set; }

        /// <summary>
        /// Gets or sets the tip.
        /// </summary>
        /// <value>
        /// The tip.
        /// </value>
        public decimal Tip { get; set; }

        /// <summary>
        /// Gets or sets the comments.
        /// </summary>
        /// <value>
        /// The comments.
        /// </value>
        public string Comments { get; set; }
        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public RatingType Type { get; set; }
    }
}
