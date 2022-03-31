using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace Oasis.LoyaltyLite.Entity
{
    [DataContract]
    public class PopupManagerInfo
    {
        [DataMember]
        public long Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public decimal Value { get; set; }
        [DataMember]
        public decimal DisplayValue { get; set; }
        [DataMember]
        public string TotalPromoAvailable { get; set; }
        [DataMember]
        public string PromoAvailableUniversally { get; set; }
        [DataMember]
        public string PromoAvailableLocalOnly { get; set; }
        [DataMember]
        public decimal Base { get; set; }
        [DataMember]
        public decimal Bonus { get; set; }
        [DataMember]
        public decimal Promo { get; set; }

    }
}
