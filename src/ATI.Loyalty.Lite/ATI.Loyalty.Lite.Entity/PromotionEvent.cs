using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PromotionEvent
    {
        [DataMember]
        public long PEIDAchiever { get; set; }

        [DataMember]
        public int PEIDPickX { get; set; }

        [DataMember]
        public string EventName { get; set; }

        [DataMember]
        public int PromotionID { get; set; }

        [DataMember]
        public string EventType { get; set; }

        [DataMember]
        public DateTime FromDate { get; set; }

        [DataMember]
        public DateTime ToDate { get; set; }

        [DataMember]
        public string FromToDateString { get; set; }

        [DataMember]
        public long? PlayerID { get; set; }

        [DataMember]
        public string PrizeCode { get; set; }

        [DataMember]
        public long? HurdleType { get; set; }

        [DataMember]
        public decimal? HurdleValue { get; set; }

        [DataMember]
        public string BarcodeValue { get; set; }

        [DataMember]
        public bool? IsBlackListed { get; set; }

        [DataMember]
        public bool? IsWhiteListed { get; set; }

        [DataMember]
        public string PromotionType { get; set; }

        [DataMember]
        public bool IsNextEvent { get; set; }

        [DataMember]
        public string UniversalPlayerId { get; set; }
    }
}
