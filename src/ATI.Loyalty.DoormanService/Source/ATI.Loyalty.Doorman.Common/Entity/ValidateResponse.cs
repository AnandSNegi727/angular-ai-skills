using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class ValidateResponse
    {
        public bool IsAllowed { get; set; }

        public string Reason { get; set; }

        public string LossMessage { get; set; }

        public string EarnMessage { get; set; }

        public string NonPlayWarning { get; set; }
    }
}
