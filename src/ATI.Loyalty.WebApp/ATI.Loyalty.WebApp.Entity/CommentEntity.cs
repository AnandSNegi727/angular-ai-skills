using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class CommentEntity
    {
        public long ID { get; set; }
        public long PriorityID { get; set; }
        public long DepartmentID { get; set; }
        public long PropertyID { get; set; }
        public long PlayerID { get; set; }
        public DateTime ExpireDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool Active { get; set; }
        public long CommentTypeID { get; set; }
        public DateTime? TypeDueDate { get; set; }
        public string TypeOwner { get; set; }
    }

    [Serializable]
    public class CurrentCommentDetails
    {
        public long CommentID { get; set; }
        public long CommentEntryID { get; set; }
        public long PriorityID { get; set; }
        public long DepartmentID { get; set; }
        public long PropertyID { get; set; }
        public long PlayerID { get; set; }
        public DateTime ExpireDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool Active { get; set; }
        public DateTime CommentEntryDate { get; set; }
        public string User { get; set; }
        public bool Edited { get; set; }
        public string Comment { get; set; }
        public bool IsOriginalComment { get; set; }
        public long CommentTypeID { get; set; }
        public DateTime? TypeDueDate { get; set; }
        public string TypeOwner { get; set; }

    }
}
