using System;
using System.Collections.Generic;

namespace Entity
{
    [Serializable]
    public class PrizeRedemption
    {
        public long ID { get; set; }
        public long PlayerID { get; set; }
        public string UniversalPlayerID { get; set; }
        public long EventDefinitionID { get; set; }
        public DateTime RedemptionDate { get; set; }
        public string RedeemedLocation { get; set; }
        public string RedeemedBy { get; set; }
        public long PropertyID { get; set; }
        public string EventName { get; set; }
        public string EventPrizeName { get; set; }
        public string Status { get; set; }
        public string User { get; set; }
        public List<PrizeRedemptionDetail> RedemptionDetails { get; set; }
    }
}
