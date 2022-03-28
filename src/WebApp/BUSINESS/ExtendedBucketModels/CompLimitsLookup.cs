using Ati.Buckets.Models.BO.Comp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.ExtendedBucketModels
{
    [Serializable]
    public class CompLimitsLookup : CompLimits
    {
        public string BucketViewName { get; set; }
        public string DisplayAuthorizedOutlets { get; set; }
        public bool isNegativeAllowed { get; set; }
    }
}
