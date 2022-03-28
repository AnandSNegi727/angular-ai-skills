using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    [Serializable]
    public class AdjustBalanceBuckets
    {
        public long BucketViewID { get; set; }
        public string Name { get; set; }
        public bool IsSelected { get; set; }
    }
}
