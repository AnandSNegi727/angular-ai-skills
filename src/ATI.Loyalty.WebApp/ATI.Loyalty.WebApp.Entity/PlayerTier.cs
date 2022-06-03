using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PlayerTier
    {
        public long ID { get; set; }
        public string Source { get; set; }
        public char Status { get; set; }
        public long PlayerId { get; set; }
        public long TierID { get; set; }
        public DateTime EarnedDate { get; set; }
        public DateTime ExpirationDate { get; set; }        
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
