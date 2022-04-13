using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HA.HALo.Lounge.Common.Entity
{
    public class LoungeListAccess
    {
        public bool ListBasedAccess { get; set; }
        public bool FreeEntryWithListAccess { get; set; }
        public bool Invited { get; set; }
        public bool BlackListed { get; set; }

    }
}
