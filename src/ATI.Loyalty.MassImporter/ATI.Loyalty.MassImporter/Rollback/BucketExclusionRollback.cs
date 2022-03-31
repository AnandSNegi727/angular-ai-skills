using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HALo.BulkUpdateUtility.DAL;


namespace HALo.BulkUpdateUtility.Rollback
{
    public class BucketExclusionRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackBucketAwardExclusion(runId);
        }
    }
}
