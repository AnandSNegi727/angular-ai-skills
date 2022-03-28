using System;

namespace HA.HALo.WebApp.Entity
{
    [Serializable]
    public class OverflowEarning
    {
        public string LoginName { get; set; }
        public string Action { get; set; }
        public string BucketName { get; set; }
        public string Earning { get; set; }
        public bool Active { get; set; }
        public long EarningOverflowId { get; set; }
        public long BucketConversionId { get; set; }
    }
}
