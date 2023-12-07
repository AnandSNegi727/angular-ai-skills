using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class BaseResponse
    {
        public bool Success { get; set; }

        public string ErrorDescription { get; set; }
    }
}
