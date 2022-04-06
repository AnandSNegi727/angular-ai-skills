using System;
using System.Security.Permissions;

namespace ATI.BulkUpdateUtility.Entities
{
    public class PlayerAward
    {
        public long RunId { get; set; }
        public string UniversalPlayerId { get; set; }
        public string AwardType { get; set; }
        public string ProcessStatus { get; set; }
        public DateTime ProcessStatusDate { get; set; }
        public string Comments { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long PropertyID { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }

    }
}
