using ATI.Loyalty.BulkUpdateUtility.DAL;

namespace ATI.Loyalty.BulkUpdateUtility.Rollback
{
    public class GiftsRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackGifts(runId);
        }
    }
}
