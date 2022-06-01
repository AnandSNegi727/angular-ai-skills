using System;

namespace ATI.Loyalty.WebApp.Entity
{
    public class CommentType
    {
        public long? ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool? HasOwner { get; set; }

        public bool? HasDueDate { get; set; }

        public bool? Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}
