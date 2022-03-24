using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class PlayerFrozenBucket
    {
        public int BucketViewId { get; set; }
        public string BucketViewName { get; set; }
        public DateTimeOffset FrozenDTO { get; set; }
        public DateTime FrozenDateTime { get; set; }
        public long? FrozenPropertyId { get; set; }
        public string Property { get; set; }
    }
}
