using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Entity
{
    public class DuplicateEnrollmentCriteria
    {
        public bool IsFirstNameRequired { get; set; }
        public bool IsLastNameRequired { get; set; }
        public bool IsDOBRequired { get; set; }
        public bool IsGenderRequired { get; set; }
        public bool IsCityRequired { get; set; }
        public bool IsStateRequired { get; set; }
        public bool IsAddreddRequired { get; set; }
        public bool IsDupeCheckDone { get; set; }
        public bool IsIdentificationRequired { get; set; }
    }
}
