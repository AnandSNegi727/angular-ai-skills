using System;

namespace ATI.Loyalty.WebApp.Entity
{
    public class TierImageInfo
    {
        public long ID { get; set; }

        public long TierID { get; set; }

        public byte[] BigImage { get; set; }

        public byte[] SmallImage { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public string UpdatedBy { get; set; }

        public string DefaultImagePath { get; set; }

    }
}
