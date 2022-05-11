using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class OfferSearchCriteria
    {
        /// <summary>
        /// Gets or sets the name of the campaign.
        /// </summary>
        /// <value>
        /// The name of the campaign.
        /// </value>
        public string CampaignName { get; set; }
        /// <summary>
        /// Gets or sets the campaign code.
        /// </summary>
        /// <value>
        /// The campaign code.
        /// </value>
        public string CampaignCode { get; set; }
        /// <summary>
        /// Gets or sets the campaign identifier.
        /// </summary>
        /// <value>
        /// The campaign identifier.
        /// </value>
        public long CampaignID { get; set; }
        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }
        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { get; set; }
        /// <summary>
        /// Gets or sets the name of the offer.
        /// </summary>
        /// <value>
        /// The name of the offer.
        /// </value>
        public string OfferName { get; set; }
        /// <summary>
        /// Gets or sets the offer code.
        /// </summary>
        /// <value>
        /// The offer code.
        /// </value>
        public string OfferCode { get; set; }
        /// <summary>
        /// Gets or sets the offer identifier.
        /// </summary>
        /// <value>
        /// The offer identifier.
        /// </value>
        public long OfferID { get; set; }
        /// <summary>
        /// Gets or sets the offer start date.
        /// </summary>
        /// <value>
        /// The offer start date.
        /// </value>
        public DateTime OfferStartDate { get; set; }
        /// <summary>
        /// Gets or sets the offer end date.
        /// </summary>
        /// <value>
        /// The offer end date.
        /// </value>
        public DateTime OfferEndDate { get; set; }
        /// <summary>
        /// Gets or sets the type of the offer.
        /// </summary>
        /// <value>
        /// The type of the offer.
        /// </value>
        public string OfferType { get; set; }
        /// <summary>
        /// Gets or sets the type of the offer sub.
        /// </summary>
        /// <value>
        /// The type of the offer sub.
        /// </value>
        public string OfferSubType { get; set; }
        /// <summary>
        /// Gets or sets the property.
        /// </summary>
        /// <value>
        /// The property.
        /// </value>
        public long property { get; set; }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string propertyName { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is kiosk.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is kiosk; otherwise, <c>false</c>.
        /// </value>
        public bool IsKiosk { get; set; }
        /// <summary>
        ///  Gets or sets a value indicating whether this offer is private.
        /// </summary>
        public bool IsPrivate { get; set; }

    }
}
