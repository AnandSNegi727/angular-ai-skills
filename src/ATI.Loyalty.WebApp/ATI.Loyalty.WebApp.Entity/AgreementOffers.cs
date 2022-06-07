using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class AgreementOffers
    {
        /// <summary>
        /// Gets or sets the agreement schedule identifier.
        /// </summary>
        /// <value>
        /// The agreement schedule identifier.
        /// </value>
        public long? AgreementScheduleID { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [offer type comp].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [offer type comp]; otherwise, <c>false</c>.
        /// </value>
        public Boolean OfferTypeComp { get; set; }

        /// <summary>
        /// Gets or sets the offer type comp identifier.
        /// </summary>
        /// <value>
        /// The offer type comp identifier.
        /// </value>
        public long OfferTypeCompId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [offer type bucket].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [offer type bucket]; otherwise, <c>false</c>.
        /// </value>
        public Boolean OfferTypeBucket { get; set; }

        /// <summary>
        /// Gets or sets the offer type bucket identifier.
        /// </summary>
        /// <value>
        /// The offer type bucket identifier.
        /// </value>
        public long OfferTypeBucketId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [offer type offer].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [offer type offer]; otherwise, <c>false</c>.
        /// </value>
        public Boolean OfferTypeOffer { get; set; }

        /// <summary>
        /// Gets or sets the offer type offer ids.
        /// </summary>
        /// <value>
        /// The offer type offer ids.
        /// </value>
        public List<long> OfferTypeOfferIds { get; set; }

        /// <summary>
        /// Gets or sets the tour identifier.
        /// </summary>
        /// <value>
        /// The tour identifier.
        /// </value>
        public long? TourID { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [offer type promo].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [offer type promo]; otherwise, <c>false</c>.
        /// </value>
        public bool OfferTypePromo { get; set; }

        /// <summary>
        /// Gets or sets the promo amount.
        /// </summary>
        /// <value>
        /// The promo amount.
        /// </value>
        public decimal PromoAmount { get; set; }

        /// <summary>
        /// Gets or sets the promo expiry days.
        /// </summary>
        /// <value>
        /// The promo expiry days.
        /// </value>
        public int? PromoExpiryDays { get; set; }

        /// <summary>
        /// Gets or sets the promo expiry hours.
        /// </summary>
        /// <value>
        /// The promo expiry hours.
        /// </value>
        public int? PromoExpiryHours { get; set; }
    }
}
