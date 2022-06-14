using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class CommentAuditLog
    {
        [DataMember]
        public long CommentID { get; set; }
        [DataMember]
        public DateTime AuditDate { get; set; }
        [DataMember]
        public string User { get; set; }
        [DataMember]
        public string  Location { get; set; }
        [DataMember]
        public long ViewActionID { get; set; }
        
    }
}
