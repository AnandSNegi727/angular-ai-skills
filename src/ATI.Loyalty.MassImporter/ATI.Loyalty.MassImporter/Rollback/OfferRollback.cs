using HALo.BulkUpdateUtility.DAL;

namespace HALo.BulkUpdateUtility.Rollback
{
    public class OfferRollback : BaseRollback
    {
        public override long RollBack(long runId)
        {
            return RollOutDAL.RollBackPlayerOffer(runId);
        }
    }
}
