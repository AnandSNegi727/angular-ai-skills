using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.BulkUpdateUtility.Entities
{
    public class PlayerTier
    {
        public long RunID { get; set; }
        public string UniversalPlayerID { get; set; }
        public long TierID { get; set; }
        public DateTime ExpireDate { get; set; }
        public string ProcessStatus { get; set; }
        public DateTime ProcessStatusDate { get; set; }
        public string Comments { get; set; }
    }
}
