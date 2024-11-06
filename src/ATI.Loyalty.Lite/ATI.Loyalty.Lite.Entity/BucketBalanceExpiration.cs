using System;

namespace ATI.Loyalty.Lite.Entity
{
    public class BucketBalanceExpiration
    {
        public DateTime ExpirationDateTime { get; set; }
        public string BucketViewName { get; set; }
        public string ExpiredAmount { get; set; }        
    }
}
