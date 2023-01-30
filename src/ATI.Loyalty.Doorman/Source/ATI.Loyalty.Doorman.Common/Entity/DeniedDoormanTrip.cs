using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class DeniedDoormanTrip
    {
        public long DoormanId { get; set; }

        public long PropertyId { get; set; }

        public string PropertyName { get; set; }

        public long PlayerId { get; set; }

        public string UniversalPlayerId { get; set; }

        public long TierId { get; set; }

        public string TierName { get; set; }

        public string PlayerName { get; set; }

        public string Reason { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
