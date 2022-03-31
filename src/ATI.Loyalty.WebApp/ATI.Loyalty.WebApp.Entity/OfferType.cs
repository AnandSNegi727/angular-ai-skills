using System;

namespace Entity
{
    public class OfferType
    {
        public long OfferTypeId { get; set; }

        public string OfferTypeName { get; set; }

        public string OfferTypeCode { get; set; }

        public bool? Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        public bool WebAppRedeemable { get; set; }

    }


    public class OfferSubType
    {
        public long OfferTypeId { get; set; }

        public long OfferSubTypeId { get; set; }

        public string OfferSubTypeName { get; set; }

        public string OfferSubTypeDescription { get; set; }

        public string OfferSubTypeCode { get; set; }

        public bool? Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

    }
}
