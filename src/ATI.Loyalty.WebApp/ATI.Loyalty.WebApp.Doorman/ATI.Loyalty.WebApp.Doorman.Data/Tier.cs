using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Data
{
    public class TierObject
    {
        public long TierID { set; get; }
        public string TierName { set; get; }
        public decimal TierThreshold { set; get; }
        public bool AutoPromote { set; get; }
        public bool AutoDemote { set; get; }
        public bool InvitationOnly { set; get; }
        public bool Visible { set; get; }
        public string Description { set; get; }
        public long AccountID { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public bool Active { set; get; }
    }

    public class DoormanTier
    {
        public long ID { set; get; }
        public long PropertyID { get; set; }
        public long DoormanID { get; set; }
        public long TierID { set; get; }
        public bool FreeEntry { set; get; }
        public int EntriesPerDay { set; get; }
        public string UpdatedBy { set; get; }
        public int CompanionsPerDay { get; set; }
    }
}
