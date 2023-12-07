using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class DoormanListAccess
    {
        public bool ListBasedAccess { get; set; }
        public bool FreeEntryWithListAccess { get; set; }
        public bool Invited { get; set; }
        public bool BlackListed { get; set; }
        public int? GroupMasterID { get; set; }

    }
}
