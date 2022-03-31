using HALo.BulkUpdateUtility.DAL;

namespace HALo.BulkUpdateUtility.Rollback
{
    public class GiftsRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackGifts(runId);
        }
    }
}
