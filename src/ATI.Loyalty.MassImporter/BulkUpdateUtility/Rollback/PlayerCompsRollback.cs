using HALo.BulkUpdateUtility.DAL;

namespace HALo.BulkUpdateUtility.Rollback
{
    public class PlayerCompsRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackPlayerComps(runId);
        }
    }
}
