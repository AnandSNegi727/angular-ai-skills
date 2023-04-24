using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    [Serializable]
    public class MasterOffer
    {
        /// <summary>
        /// Gets or sets the offer master identifier.
        /// </summary>
        /// <value>
        /// The offer master identifier.
        /// </value>
        public long OfferMasterId { get; set; }
        /// <summary>
        /// Gets or sets the offer type identifier.
        /// </summary>
        /// <value>
        /// The offer type identifier.
        /// </value>
        public long OfferTypeId { get; set; }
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
        /// Gets or sets the name of the offer type.
        /// </summary>
        /// <value>
        /// The name of the offer type.
        /// </value>
        public string OfferTypeName { get; set; }
        /// <summary>
        /// Gets or sets the available start date.
        /// </summary>
        /// <value>
        /// The available start date.
        /// </value>
        public DateTime AvailableStartDate { get; set; }
        /// <summary>
        /// Gets or sets the available end date.
        /// </summary>
        /// <value>
        /// The available end date.
        /// </value>
        public DateTime AvailableEndDate { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [black out].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [black out]; otherwise, <c>false</c>.
        /// </value>
        public int BlackOut { get; set; }
        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        /// <value>
        /// The amount.
        /// </value>
        public decimal Amount { get; set; }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets the distribution channels.
        /// </summary>
        /// <value>
        /// The distribution channels.
        /// </value>
        public string DistributionChannels { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is kiosk.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is kiosk; otherwise, <c>false</c>.
        /// </value>
        public bool IsKiosk { get; set; }

        public string AmountStr { get; set; }
        public bool IsPrivate { get; set; }
        public string PropertyNames { get; set; }
        public string CorpProps { get; set; }
    }
}
