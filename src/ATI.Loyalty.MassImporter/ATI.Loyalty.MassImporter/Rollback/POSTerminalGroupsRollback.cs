using HALo.BulkUpdateUtility.DAL;

namespace HALo.BulkUpdateUtility.Rollback
{
    public class POSTerminalGroupsRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackPOSTerminalGroups(runId);
        }
    }
}
