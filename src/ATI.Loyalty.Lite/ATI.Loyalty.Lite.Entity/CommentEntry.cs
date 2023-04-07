using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class CommentEntry
    {

        [DataMember]
        public long ID { get; set; }
        [DataMember]
        public long CommentID { get; set; }
        [DataMember]
        public DateTime CommentEntryDate { get; set; }
        [DataMember]
        public string User { get; set; }
        [DataMember]
        public bool Edited { get; set; }
        [DataMember]
        public string Comment { get; set; }
        [DataMember]
        public bool Active { get; set; }
        [DataMember]
        public string CreatedBy { get; set; }
        [DataMember]
        public DateTime CreatedDate { get; set; }
        [DataMember]
        public string UpdatedBy { get; set; }
        [DataMember]
        public DateTime UpdatedDate { get; set; }
        [DataMember]
        public bool IsOriginalComment { get; set; }

        [DataMember]
        public long? CommentType { get; set; }
        [DataMember]
        public DateTime? TypeDueDate { get; set; }
        [DataMember]
        public string TypeOwner { get; set; }

        
        public string CommentPreview
        {
            get
            {
                if (Comment.Length > 20)
                {
                    return Comment.Substring(0, 20) + "..";
                }
                else
                {
                    return Comment;
                }
            }
        }

        public string HeaderComment
        {
            get
            {
                if (Edited)
                {
                    return string.Format("Edited by {0} on {1}", $"{User}-{UpdatedBy}", UpdatedDate);
                }
                else if (IsOriginalComment)
                {
                    return string.Format("Added by {0} on {1}", User, CreatedDate);
                }
                else
                {
                    return string.Format("Reply by {0} on {1}", $"{User}-{CreatedBy}", CreatedDate);
                }
            }
        }

        public string HeaderCommentEdit
        {
            get
            {
                StringBuilder sb = new StringBuilder();

                if (IsOriginalComment)
                {
                    sb.AppendFormat("Added by {0} on {1}{2}", User, CreatedDate, Environment.NewLine);
                }
                else
                {
                    sb.AppendFormat("Reply by {0} on {1}{2}", User, CreatedDate, Environment.NewLine);
                }

                if (Edited)
                {
                    sb.AppendFormat("Edited by {0} on {1}", UpdatedBy, UpdatedDate);
                }

                return sb.ToString();
            }
        }
    }
}
