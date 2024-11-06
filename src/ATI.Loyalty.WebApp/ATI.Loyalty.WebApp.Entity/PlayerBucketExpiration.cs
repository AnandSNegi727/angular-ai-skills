using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{

    [Serializable]
    public class PlayerBucketExpiration
    {
        public DateTimeOffset? ExpirationDateTime { get; set; }
        public string BucketViewName { get; set; }
        public string ExpiredAmount { get; set; }
    }

}
