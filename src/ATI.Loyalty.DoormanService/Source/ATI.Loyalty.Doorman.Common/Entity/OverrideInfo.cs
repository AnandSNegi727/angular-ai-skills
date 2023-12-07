using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
   public class OverrideInfo:BaseResponse
    {
       public bool RequireReasonCode { get; set; }
       public bool ShowReasonCode { get; set; }
       public bool ShowComment { get; set; }
       public bool RequireComment { get; set; }
       public bool ShowPassword { get; set; }
       public bool RequirePassword { get; set; }
    }
}
