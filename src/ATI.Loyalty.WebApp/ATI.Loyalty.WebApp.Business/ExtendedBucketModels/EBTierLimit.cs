using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.ExtendedBucketModels
{
    [Serializable]
    public class EBTierLimit : Ati.Buckets.Models.BO.BucketStore.BucketTier
    {
        public string TierName { get; set; }
    }
}
