using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PropertyInfo
    {
        [DataMember]
        public long PropertyId { get; set; }
        [DataMember]
        public string  PropertyName { get; set; }
        [DataMember]
        public String  PropertyDesc { get; set; }
        [DataMember]
        public String  Active { get; set; }
        [DataMember]
        public int   RegionalId { get; set; }
        [DataMember]
        public String  Region { get; set; }
        [DataMember]
        public String  CorpProp { get; set; }
        [DataMember]
        public String  CorpPropMsg { get; set; }

        [DataMember]
        public bool  CalcTierPoints { get; set; }
        [DataMember]
        public bool CalcComps { get; set; }
        [DataMember]
        public bool CalcPoints { get; set; }
        [DataMember]
        public bool  IncludeFreePlay { get; set; }
        [DataMember]
        public String TimeZone { get; set; }
        [DataMember]
        public String PBTPromoMethod { get; set; }
        [DataMember]
        public bool DiscComp { get; set; }
       
    }

}