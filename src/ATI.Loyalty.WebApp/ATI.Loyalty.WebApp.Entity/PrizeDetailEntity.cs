using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    [Serializable]
    public class PrizeDetailEntity
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long PrizeType { get; set; }
        public long FulfillmentType { get; set; }
        public long MaxRedeemPerEvent { get; set; }
        public decimal Value { get; set; }
        public string ExternalItemID { get; set; }
        public decimal RequiredCost { get; set; }
        
        public short RequiredBucketViewId { get; set; }
        public long RequiredBucketTypeID { get; set; }
        public decimal ActualCost { get; set; }
        public long ActualBucketTypeID { get; set; }
        public short ActualBucketViewId { get; set; }
        public bool OnHandNoLimit { get; set; }
        public long OnHandCount { get; set; }
        public bool DropShipNoLimit { get; set; }
        public long DropShipCount { get; set; }
        public long SplitCount { get; set; }
        public bool CanSplit { get; set; }
        public bool CanReturn { get; set; }
        public bool PinValidate { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }

        //For View Mode
        public long EventDefinitionID { get; set; }
        public long EventPrizeID { get; set; }
        public string ActCostBucketType { get; set; }
        public string ReqCostBucketType { get; set; }
        public string FulfillmentTypeName { get; set; }
        public string PrizeTypeName { get; set; }
        public string ReqCostBucketViewName { get; set; }
        public string ActCostBucketViewName { get; set; }
    }
}
