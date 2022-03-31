using System;
using System.Collections.Generic;
using System.Data;
using static BUSINESS.DAL.BulkBalanceExpirationDAL;

namespace BUSINESS.Interfaces
{
    public interface IBulkBalanceExpirationDAL
    {
        long GetRunId(string fileName, long uploadTypeId, string userId, long propId);
        int BulkInsertUniversalIds(DataTable dtUniverSalIds, DateTimeOffset dateTimeOffset, long runId);
        int UpdateBulkUIds(long runId, List<short> lstBucktets, int userId, long propertyId, short interFaceId, bool hasDapOverridePermission = false);
        DataSet GetErrorLogs(long? runId);
        List<BulkErrors> GetErrorCount(long? runId);
    }
}
