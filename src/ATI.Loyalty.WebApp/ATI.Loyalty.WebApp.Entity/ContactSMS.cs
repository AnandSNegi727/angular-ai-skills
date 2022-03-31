using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class ContactSMS
    {
        public long PlayerSMSID { get; set; }
        public long PlayerID { get; set; }
        public long SmsTypeID { get; set; }
        public string Type { get; set; }
        public string Number { get; set; }
        public string FormattedPhoneNumber
        {
            get
            {
                if (Number.Length == 10)
                {
                    if (Convert.ToInt64(Number) > 0)
                    return String.Format("{0:(###) ###-####}", Convert.ToInt64(Number));
                    else
                        return String.Format("{0:(###) ###-####}", Number);

                }
                else if (Number.Length > 3)
                    return string.Format("({0}) {1}", Number.Substring(0, 3), Number.Substring(3, Number.Length - 3));
                else if (Number.Length > 0)
                    return string.Format("({0}) {1}", Number.Substring(0, Number.Length), string.Empty);
                else
                    return string.Format("{0} {1}", string.Empty, string.Empty);
            }
        }
        public bool Status { get; set; }
        public bool? Preferred { get; set; }
        public bool? GlobalPreferences { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool BadSMS { get; set; }
        public bool Primary { get; set; }
        public bool OptIn { get; set; }
        public long? ContactStatusTypeID { get; set; }
        public string ContactStatusDesc { get; set; }
    }
}
