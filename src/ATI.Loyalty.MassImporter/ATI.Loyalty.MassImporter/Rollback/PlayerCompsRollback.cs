using ATI.Loyalty.BulkUpdateUtility.DAL;

namespace ATI.Loyalty.BulkUpdateUtility.Rollback
{
    public class PlayerCompsRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackPlayerComps(runId);
        }
    }
}
