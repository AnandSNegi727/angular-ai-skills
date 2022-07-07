using ATI.Loyalty.BulkUpdateUtility.DAL;

namespace ATI.Loyalty.BulkUpdateUtility.Rollback
{
    public class OfferRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackPlayerOffer(runId);
        }
    }
}
