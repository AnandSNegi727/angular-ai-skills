using System;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;

namespace ATI.Loyalty.Lite.Entity
{
    /// <summary>
    /// EarningHotelRating
    /// </summary>
    public class EarningHotelRating : IEarningRatingDetail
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
        /// Gets or sets the game date.
        /// </summary>
        /// <value>
        /// The game date.
        /// </value>
        public DateTime GameDate { get; set; }
        /// <summary>
        /// Gets or sets the reservation identifier.
        /// </summary>
        /// <value>
        /// The reservation identifier.
        /// </value>
        public string ReservationID { get; set; }
        /// <summary>
        /// Gets or sets the entertainment amount.
        /// </summary>
        /// <value>
        /// The entertainment amount.
        /// </value>
        public decimal EntertainmentAmount { get; set; }
        /// <summary>
        /// Converts to talamount.
        /// </summary>
        /// <value>
        /// The total amount.
        /// </value>
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// Gets or sets the beverage amount.
        /// </summary>
        /// <value>
        /// The beverage amount.
        /// </value>
        public decimal BeverageAmount { get; set; }
        /// <summary>
        /// Gets or sets the food amount.
        /// </summary>
        /// <value>
        /// The food amount.
        /// </value>
        public decimal FoodAmount { get; set; }
        /// <summary>
        /// Gets or sets the misc amount.
        /// </summary>
        /// <value>
        /// The misc amount.
        /// </value>
        public decimal MiscAmount { get; set; }
        /// <summary>
        /// Gets or sets the retail amount.
        /// </summary>
        /// <value>
        /// The retail amount.
        /// </value>
        public decimal RetailAmount { get; set; }
        /// <summary>
        /// Gets or sets the room amount.
        /// </summary>
        /// <value>
        /// The room amount.
        /// </value>
        public decimal RoomAmount { get; set; }
        /// <summary>
        /// Gets or sets the transportation amount.
        /// </summary>
        /// <value>
        /// The transportation amount.
        /// </value>
        public Decimal TransportationAmount { get; set; }
        /// <summary>
        /// Gets or sets the spa amount.
        /// </summary>
        /// <value>
        /// The spa amount.
        /// </value>
        public decimal SpaAmount { get; set; }
        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public RatingType Type { get; set; }
    }
}
