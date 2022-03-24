using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
   public class SocialNetworkType
    {
        public long SocialTypeID { get; set; }

        public string SocialType { get; set; }

        public string SocialTypeDesc { get; set; }

        public bool Active { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }
        
        public string UpdatedBy { get; set; }
        public long PropertyID { get; set; }
    }
}
