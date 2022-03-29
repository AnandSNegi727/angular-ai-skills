using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BatchEnrollCardPrint.Entities
{
    public class BatchEnrollResponse
    {
        public long PlayerId { get; set; }

        public string UniversalPlayerId { get; set; }

        public string Track1Number { get; set; }

        public string Track2Number { get; set; }
    }
}
