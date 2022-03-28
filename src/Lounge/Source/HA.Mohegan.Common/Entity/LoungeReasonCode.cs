using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HA.HALo.Lounge.Common.Entity
{
    public class LoungeReasonCode
    {
        public long? ID { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public bool Active { get; set; }

        public long AccountID { get; set; }

        public string AccountNumber { get; set; }

        public string AccountName { get; set; }
    }
}
