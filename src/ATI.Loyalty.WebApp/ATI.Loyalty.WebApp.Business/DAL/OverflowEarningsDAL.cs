using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using System.Transactions;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IOverflowEarningsDAL" />
    public class OverflowEarningsDAL: IOverflowEarningsDAL
    {
        /// <summary>
        /// Gets the bucket conversion by bucket property.
        /// </summary>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        public DataSet GetBucketConversionByBucketProperty(long bucketViewId,long propertyId)
        {
            DataSet dsOverflowEarnings = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_BucketConversion_GetByBucketProperty");
            db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int16, bucketViewId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            dsOverflowEarnings = db.ExecuteDataSet(dbCommand);
            return dsOverflowEarnings;
        }

        public void UpdateEarningStatus(long earningOverflowId, bool active, long? bucketConversionId,int userId, short interfaceId, long propertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UCPLEarningOverFlow_upd");
            db.AddInParameter(dbCommand, "@EarningOverFlowID", DbType.Int64, earningOverflowId);
            db.AddInParameter(dbCommand, "@BucketConversionID", DbType.Int64, bucketConversionId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
            db.AddInParameter(dbCommand, "@UserID", DbType.Int32, userId);
            db.AddInParameter(dbCommand, "@InterfaceID", DbType.Int16, interfaceId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            try
            {
                using(TransactionScope scope = new TransactionScope())
                {
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }                
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("OverflowEarningDAL", "UpdateEarningStatus", ex.ToString());
            }
            
        }
    }
}
