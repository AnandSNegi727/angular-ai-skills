using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class OverrideReasons
    {
        public long Id { get; set; }

        public string OverrideReason { get; set; }

        public string Description 
        {
            get
            {
                return OverrideReason;
            }
        }

        public bool Active { get; set; }

        public int SortOrder { get; set; }
    }
}
