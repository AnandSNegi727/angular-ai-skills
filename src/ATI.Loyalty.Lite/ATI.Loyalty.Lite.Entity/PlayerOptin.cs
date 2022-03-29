using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HALo.SideCar.Entity
{
    public class PlayerOptin
    {
        public long OptinId { get; set; }

        public int OptinTypeId { get; set; }

        public string OptinType { get; set; }

        public string OptinTypeDesc { get; set; }

        public bool Active { get; set; }
    }
}
