using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PlayerStatusFlags
    {
        public long FlagTypeID { get; set; }
        public long PlayerId { get; set; }
        public string FlagTypeName { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public long? sourcePropertyID { get; set; }
        public string userId { get; set; }
        public string authorizerID { get; set; }
    }
}
