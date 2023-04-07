using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class Comment
    {
        [DataMember]
        public long ID { get; set; }
        [DataMember]
        public long PriorityID { get; set; }
        [DataMember]
        public long DepartmentID { get; set; }
        [DataMember]
        public long PropertyID { get; set; }
        [DataMember]
        public long PlayerID { get; set; }
        [DataMember]
        public string User { get; set; }
        [DataMember]
        public string Comments { get; set; }
        [DataMember]
        public DateTime ExpireDate { get; set; }
        [DataMember]
        public String CreatedBy { get; set; }
        [DataMember]
        public DateTime CreatedDate { get; set; }
        [DataMember]
        public String UpdatedBy { get; set; }
        [DataMember]
        public DateTime UpdatedDate { get; set; }
        [DataMember]
        public bool Active { get; set; }
        [DataMember]
        public string Preview { get; set; }
        [DataMember]
        public int TopPriority { get; set; }
        [DataMember]
        public bool IsViewed { get; set; }
        [DataMember]
        public long? CommentType { get; set; }
        [DataMember]
        public DateTime? TypeDueDate { get; set; }
        [DataMember]
        public string TypeOwner { get; set; }
        [DataMember]
        public List<CommentEntry> CommentEntry { get; set; }

    }
}
