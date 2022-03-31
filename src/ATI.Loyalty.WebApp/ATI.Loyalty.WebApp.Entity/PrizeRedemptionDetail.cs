using System;
using System.Collections.Generic;

namespace Entity
{
    [Serializable]
    public class PrizeRedemptionDetail
    {
        public long ID { get; set; }
        public long EventDefinitionPrizeID { get; set; }
        public long PrizeRedemptionID { get; set; }
        public long PrizeID { get; set; }
        public string PrizeName { get; set; }
        public bool PrizeSplit { get; set; }
        public decimal RedemptionAmount { get; set; }
        public long BucketTypeID { get; set; }

        public short BucketViewID { get; set; }
        public int Quantity { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool? Returned { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public string ReturnedBy { get; set; }
        public string ReturnedLocation { get; set; }
        public bool IsChargable { get; set; }
        public bool IsDropshipable { get; set; }
        public bool IsPinValidationRequired { get; set; }
        public string FulFillmentCode { get; set; }
        public string SplitValues { get; set; }
        public long RedeemedTransactionID { get; set; }
        public long ReturnedTransactionID { get; set; }
        public List<PrizeRedemptionDetailSplit> Splits { get; set; }
    }

    [Serializable]
    public class PrizeRedemptionDetailSplit
    {   
        public long ID { get; set; }
        public long PrizeID { get; set; }
        public long PrizeRedemptionDetailID { get; set; }
        public decimal SplitAmount { get; set; }
    }
}
