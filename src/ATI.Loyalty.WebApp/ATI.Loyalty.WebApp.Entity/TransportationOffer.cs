using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// 
    /// </summary>
    public class TransportationOffer
    {
        /// <summary>
        /// Gets or sets the type of the offer.
        /// </summary>
        /// <value>
        /// The type of the offer.
        /// </value>
        public string OfferType { get; set; }
        /// <summary>
        /// Gets or sets the offer identifier.
        /// </summary>
        /// <value>
        /// The offer identifier.
        /// </value>
        public long OfferID { get; set; }
        /// <summary>
        /// Gets or sets the name of the offer.
        /// </summary>
        /// <value>
        /// The name of the offer.
        /// </value>
        public string OfferName { get; set; }

        public long ID { get; set; }

        public string Name { get; set; }
        
        /// <summary>
        /// property defines wheather an award is private or not
        /// </summary>
        public bool IsPrivate { get; set; }
        public bool IsKiosk { get; set; }
    }
}
