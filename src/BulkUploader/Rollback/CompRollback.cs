using HALo.BulkUpdateUtility.DAL;

namespace HALo.BulkUpdateUtility.Rollback
{
    public class CompRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackComp(runId);
        }
    }
}
