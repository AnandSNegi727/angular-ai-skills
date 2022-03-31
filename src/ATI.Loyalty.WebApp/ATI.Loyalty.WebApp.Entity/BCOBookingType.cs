using System;

namespace Entity
{
    public class BcoBookingTypeInfo
    {
        public long ID { get; set; }

        public long BcoBookingTypeId { get; set; }

        public string BcoBookingTypeName { get; set; }

        public string BcoBookingTypeDescription { get; set; }

        public bool? Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }
    }
}
