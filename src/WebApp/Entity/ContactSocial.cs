using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class ContactSocial
    {
        public long SocialTypeID { get; set; }
        public long PlayerSocialID { get; set; }
        public long PlayerID { get; set; }
        public string Type { get; set; }
        public string AccountIdentifier { get; set; }
        public bool Status { get; set; }
        public bool? Preferred { get; set; }
        public bool Primary { get; set; }
        public bool? GlobalPreferences { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool BadSocial { get; set; }
        public bool OptIn { get; set; }
        public long? ContactStatusTypeID { get; set; }
        public string ContactStatusDesc { get; set; }
    }
}
