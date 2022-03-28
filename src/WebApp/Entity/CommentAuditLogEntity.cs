using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace HA.HALo.WebApp.Entity
{
    [Serializable]
    public class CommentAuditLogEntity
    {
        public long ID { get; set; }
        public long CommentID { get; set; }
        public DateTime AuditDate { get; set; }
        public string User { get; set; }
        public string Location { get; set; }
        public long ViewActionID { get; set; }
    }
}
