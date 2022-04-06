using HALo.BulkUpdateUtility.DAL;
using HALo.BulkUpdateUtility.Rollback;

namespace Ati.BulkUpdateUtility.Rollback
{
    class BucketAdjustmentRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackBucketAdjustment(runId);
        }
    }
}
