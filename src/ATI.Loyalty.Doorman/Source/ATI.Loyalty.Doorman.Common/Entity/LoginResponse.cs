using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class LoginResponse : BaseResponse
    {
        public bool IsOverridePermission { get; set; }

        public long EntryPrice { get; set; }

        public string ACSCID { get; set; }
        
        public int EmployeeNumber { get; set; }

        public bool HasOverridePermission { get; set; }

        public bool HasVoidNonPlayTripPermission { get; set; }

        public long failreason { get; set; }
    }
}
