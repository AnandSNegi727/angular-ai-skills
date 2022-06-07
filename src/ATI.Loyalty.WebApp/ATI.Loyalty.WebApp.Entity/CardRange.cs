using System;

namespace ATI.Loyalty.WebApp.Entity
{
    public class CardRange
    {
        public long? ID { get; set; }

        public string AccountID { get; set; }

        public long CardRangeID { get; set; }

        public bool? Selected { get; set; }

        public long? PlayerID { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}
