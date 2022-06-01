using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class CommentEntryEntity
    {
        public long ID { get; set; }
        public long CommentID { get; set; }
        public DateTime CommentEntryDate { get; set; }
        public string User { get; set; }
        public bool Edited { get; set; }
        public string Comment { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsOriginalComment { get; set; }
    }
}
