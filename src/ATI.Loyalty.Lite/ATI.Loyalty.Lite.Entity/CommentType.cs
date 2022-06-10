using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    public class CommentType
    {
        [DataMember]
        public long ID { get; set; }
        [DataMember]
        public String Name { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public bool HasOwner { get; set; }
        [DataMember]
        public bool HasDueDate { get; set; }
        [DataMember]
        public bool Active { get; set; }
        [DataMember]
        public String CreatedBy { get; set; }
        [DataMember]
        public DateTime CreatedDate { get; set; }
        [DataMember]
        public String UpdatedBy { get; set; }
        [DataMember]
        public DateTime UpdatedDate { get; set; }
    }
}
