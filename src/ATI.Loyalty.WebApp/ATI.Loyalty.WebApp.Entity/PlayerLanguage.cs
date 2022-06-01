using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PlayerLanguage
    {
        public long ID { get; set; }
        public string Source { get; set; }
        public char Status { get; set; }
        public long PlayerId { get; set; }
        public long LanguageId { get; set; }
        public string MultipleLanguageId { get; set; }
        public string Language { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool primary { get; set; }
    }
}
