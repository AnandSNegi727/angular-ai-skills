using ATI.Loyalty.BulkUpdateUtility.DAL;

namespace ATI.Loyalty.BulkUpdateUtility.Rollback
{
    public class TierPointRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackTierPoint(runId);
        }
    }
}
