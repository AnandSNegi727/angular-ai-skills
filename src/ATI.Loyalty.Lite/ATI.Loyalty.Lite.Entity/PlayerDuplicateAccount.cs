using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class PlayerDuplicateAccount
    {
        public string AccountNumber { get; set; }

        public string Name { get; set; }

        public DateTime? DOB { get; set; }

        public string Gender { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Tier { get; set; }

        public string Matches { get; set; }

        public long PlayerID { get; set; }

        public bool IsDAP { get; set; }

        public bool IsMergedVictim { get; set; }                

        public bool IsDeceased { get; set; }

        public bool IsConfigurableExclusion { get; set; } 
        
        public bool IsSelfExclusion { get; set; }        

        public string Status { get; set; } = string.Empty;
        public bool HasDapPlan { get; set; }
        public string PlayerIdentificationNumber { get; set; }

    }
}
