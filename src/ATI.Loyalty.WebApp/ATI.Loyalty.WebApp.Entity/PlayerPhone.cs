using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PlayerPhone
    {
        public long ID { get; set; }
        public long PlayerId { get; set; }
        public string PhoneNumber { get; set; }
        public long PhoneTypeID { get; set; }
        public bool Primary { get; set; }
        public string PhoneAreaCode { get; set; }
        public string PhoneCountry { get; set; }
        public string FormattedPhoneNumber
        {
            get
            {
                if (PhoneNumber.Length == 7 && PhoneAreaCode.Length == 3)
                    return string.Format("({0}){1}-{2}", PhoneAreaCode, PhoneNumber.Substring(0, 3), PhoneNumber.Substring(3));
                else
                    return PhoneNumber;
            }
        }
        public bool CallToPhone { get; set; }
        public bool ExcludePhone { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string Source { get; set; }
        public char State { get; set; }
        public bool? GlobalPrefrence { get; set; }
        public bool BadPhone { get; set; }
        public bool OptIn { get; set; }
        public string PhoneTypeDesc { get; set; }
        public bool? Preferred { get; set; }
        public long? ContactStatusTypeID { get; set; }
        public long PropertyId { get; set; }
        public long? sourcePropertyID { get; set; }
        public string userId { get; set; }
        public string authorizerID { get; set; }
        public string ContactStatusDesc { get; set; }
    }
}
