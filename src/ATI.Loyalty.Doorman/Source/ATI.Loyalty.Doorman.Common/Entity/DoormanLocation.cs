using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class DoormanLocation
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal NonGamingCompPrice { get; set; }

        public string RevenueCenter { get; set; }
    }
}
