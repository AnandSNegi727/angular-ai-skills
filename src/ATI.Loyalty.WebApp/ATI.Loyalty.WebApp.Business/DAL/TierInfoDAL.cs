using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using System.Data;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{

    public class TierInfoDAL : ITierInfoDal
    {

        #region GET TIER PROGRESS INFO

        public DataSet GetTierProgressInfo(long playerID, int? tierBucketID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TierProgress_get");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            db.AddInParameter(dbCommand, "@BucketID", DbType.Int32, tierBucketID);
            db.AddInParameter(dbCommand, "@IgnoreRestriction", DbType.Boolean, true);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
            }
            return ds;
        }

        #endregion

        public TierImageInfo GetTierImageInfoByTierID(long TierID)
        {
            TierImageInfo objTierImageInfo = null;
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("MOB.USP_UC_X_CardTierImage_GetByKey");

            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, TierID);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        objTierImageInfo = new TierImageInfo()
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            TierID = DataParser.GetSafeLong(reader, "TierID", 0),
                            BigImage = DataParser.GetSafeBytes(reader, "BigImage", null),
                            SmallImage = DataParser.GetSafeBytes(reader, "SmallImage", null),
                            DefaultImagePath = DataParser.GetSafeString(reader, "DefaultImagePath", null)
                        };
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }
            return objTierImageInfo;
        }

        public DataSet GetActiveTier()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("MOB.UC_X_CardTierImage_GetAllActive");

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
            }
            return ds;
        }

        public long InsertTierImageInfo(TierImageInfo objTierImageInfo)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("MOB.USP_UC_X_CardTierImage_Insert");
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, objTierImageInfo.TierID);
            db.AddInParameter(dbCommand, "@BigImage", DbType.Binary, objTierImageInfo.BigImage);
            db.AddInParameter(dbCommand, "@SmallImage", DbType.Binary, objTierImageInfo.SmallImage);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objTierImageInfo.CreatedBy);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objTierImageInfo.UpdatedBy);
            try
            {
                var obj = db.ExecuteNonQuery(dbCommand);
                saved = (long)obj;
            }
            catch (Exception)
            {
                saved = 0;
            }
            return saved;
        }
    }
}
