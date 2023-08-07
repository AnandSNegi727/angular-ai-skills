using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    [Serializable]
    public class SearchOffer
    {
        public long OfferMasterId { get; set; }
        public string OfferName { get; set; }
        public string OfferCode { get; set; }
        public string OfferTypeName { get; set; }
        public string OfferStartDate { get; set; }
        public string OfferEndDate { get; set; }
        public string PropertyNames { get; set; }
        public string CorpProps { get; set; }
        public string OfferAmount { get; set; }
        public string PrivateStatus { get; set; }
        public bool Active { get; set; }
    }
}
