using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class ExchangeRateOffer
    {
        public long ExchangeRateOfferID { get; set; }
        public string ExchangeName { get; set; }
        public string PropertyName { get; set; }
        public long PropertyID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string BlackOut { get; set; }
        public string BucketFromTo { get; set; }
        public string Ratio { get; set; }
        public string Description { get; set; }
        public decimal FromAmount { get; set; }
        public decimal ToAmount { get; set; }
        public bool IsEditable { get; set; }
        public long FromBucket { get; set; }
        public long ToBucket { get; set; }
        public bool Active { get; set; }

    }
}
