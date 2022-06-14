using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class EnrollmentSpyder
    {
        public string ErrorDescription { get; set; }
        public long PlayerId { get; set; }
        public string UniversalPlayerID { get; set; }
        public bool IsSpyderServiceEnabled { get; set; }
        public long EnrolledPropertyId { get; set; }
        public long BorrowedPropertyId { get; set; }
    }
}
