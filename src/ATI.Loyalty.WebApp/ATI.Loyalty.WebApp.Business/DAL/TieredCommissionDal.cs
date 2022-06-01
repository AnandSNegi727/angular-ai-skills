using System;
using System.Collections.Generic;
using System.Linq;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Text;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using Entity;

namespace BUSINESS.DAL
{
    public class TieredCommissionDAL
    {
        #region Private Members

        private const string XcCnnString = "HALOCoreCnnString";

        #endregion

        #region Public Methods

        public void InsertTierDetails(TieredCommisionStrategy tieredobj)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(XcCnnString);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertTierCommissionDetails]");
            PopulateCommandParams(tieredobj, db, dbCommand);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tieredobj.CreatedBy);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertTierDetails", "TierCommissionDal", ex.Message);
            }

        }

        public DataTable GetTierCommissionDetail()
        {
            DataSet dstierDetail = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(XcCnnString);
            var dbCommand = db.GetStoredProcCommand("[BUS].[GetTierDetailsByTierType]");

            try
            {
                dstierDetail = db.ExecuteDataSet(dbCommand);
                if (dstierDetail != null && dstierDetail.Tables != null && dstierDetail.Tables.Count > 0)
                {
                    dt = dstierDetail.Tables[0];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierCommissionDetail", "TierCommissionDal", ex.Message);
            }
            return dt;
        }

        public DataTable GetAllCommissionTypes()
        {
            DataSet dstierTypeDetail = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(XcCnnString);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetAllCommissionType]");

            try
            {
                dstierTypeDetail = db.ExecuteDataSet(dbCommand);
                if (dstierTypeDetail != null && dstierTypeDetail.Tables != null && dstierTypeDetail.Tables.Count > 0)
                {
                    dt = dstierTypeDetail.Tables[0];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllCommissionType", "TieredCommissionDal", ex.Message);
            }
            return dt;
        }

        #endregion

        #region private methods
        private void PopulateCommandParams(TieredCommisionStrategy tieredobj, Database db, System.Data.Common.DbCommand dbCommand)
        {

            db.AddInParameter(dbCommand, "@Name", DbType.String, tieredobj.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.Boolean, tieredobj.Description);
            db.AddInParameter(dbCommand, "@Property", DbType.String, tieredobj.Property);
            db.AddInParameter(dbCommand, "@MinAverageValue", DbType.String, tieredobj.MinAverageRange);
            db.AddInParameter(dbCommand, "@maxAverageValue", DbType.String, tieredobj.MaxAverageRange);
            db.AddInParameter(dbCommand, "@CommissionValuePerCustomer", DbType.String, tieredobj.CommissionPerCustomer);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tieredobj.Active);
        }
        #endregion

    }
}
