using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class Transaction
    {
    }

    public class InboundTransaction
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public int Priority { get; set; }

    }

    public class OutboundTransaction
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public int TimeToLive { get; set; }
        public bool Active { get; set; }
    }
}
