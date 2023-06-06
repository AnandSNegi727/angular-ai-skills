using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class PlayerEmail
    {
        public long ID { get; set; }
        public string Source { get; set; }
        public char State { get; set; }
        public long PlayerId { get; set; }
        public string EmailAddress { get; set; }
        public string EmailTypeDesc { get; set; }
        public long EmailTypeId { get; set; }
        public bool Primary { get; set; }
        public bool Active { get; set; }
        public bool ExcludeEmail { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool? GlobalPrefrence { get; set; }
        public bool BadEmail { get; set; }
        public bool OptIn { get; set; }
        public bool? Preferred { get; set; }
        public long? ContactStatusTypeID { get; set; }
        public long PropertyId { get; set; }
        public long? sourcePropertyID { get; set; }
        public string userId { get; set; }
        public string authorizerID { get; set; }
        public string ContactStatusDesc { get; set; }
        public string ReferenceNumber { get; set; }
        public byte ContactVerificationStatusId { get; set; }
    }
}
