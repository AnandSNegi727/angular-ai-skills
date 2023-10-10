using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Doorman.Common.Entity
{
   public class AdjustmentRequests
    {
        public long PlayerId { get; set; }
        public int BucketId { get; set; }
        public int BucketViewId { get; set; }
        public decimal Balance { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public string Domain { get; set; }
        public long TripNumber { get; set; }
        public long TransactionId { get; set; }
        public int? GroupMasterID { get; set; }
    }
}
