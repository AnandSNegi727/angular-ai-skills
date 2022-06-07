using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data.Config
{
    public class ActivityServiceConfig
    {
        public string ActivityServiceURL { get; set; }
        public bool UseAuth { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
