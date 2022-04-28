using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.Data;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Common.Shared;

namespace HA.Flex.DAL
{
    public class DisCompDAL
    {
        Database db;
        LogDAL logger = null;

        public const string BUCKET_TYPE_ID = "BucketTypeID";
        public const string BUCKET_TYPE_NAME = "BucketTypeName";
        public DisCompDAL()
        {
            logger = new LogDAL();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
        }
        #region ADTLevel
        public List<ADTLevel> GetADTLevelList(long? ID)
        {
            List<ADTLevel> list = new List<ADTLevel>();

            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ADTLevel_Get");
            db.AddInParameter(dbCommand, "@ADTLevelID", DbType.Int64, ID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new ADTLevel();
                        data.ID = Utilities.SafeDataUtil.SafeLong(reader["ADTLevelID"]);
                        data.Name = Utilities.SafeDataUtil.SafeString(reader["ADTLevelName"]);
                        data.MinValue = Utilities.SafeDataUtil.SafeDecimal(reader["ADTMin"]);
                        data.MaxValue = Utilities.SafeDataUtil.SafeDecimal(reader["ADTMax"]);
                        data.Desc = Utilities.SafeDataUtil.SafeString(reader["ADTLevelDesc"]);
                        data.Active = Utilities.SafeDataUtil.SafeBool(reader["Active"]);
                        list.Add(data);
                    }

                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("DisCompDAL", "GetADTLevelList", ex);
            }

            return list;
        }
        private ADTLevel insertADTLevel(ADTLevel one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ADTLevel_Insert");
            db.AddInParameter(dbCommand, "@ADTLevelName", DbType.String, one.Name);
            db.AddInParameter(dbCommand, "@ADTLevelDesc", DbType.String, one.Desc);
            db.AddInParameter(dbCommand, "@ADTMin", DbType.Decimal, one.MinValue);
            db.AddInParameter(dbCommand, "@ADTMax", DbType.Decimal, one.MaxValue);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.ID = Utilities.SafeDataUtil.SafeLong(reader["ADTLevelID"]);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ADTLevelDAL", "insertADTLevel", ex);
            }

            return one;
        }
        private ADTLevel updateADTLevel(ADTLevel one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ADTLevel_Update");
            db.AddInParameter(dbCommand, "@ADTLevelID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@ADTLevelName", DbType.String, one.Name);
            db.AddInParameter(dbCommand, "@ADTLevelDesc", DbType.String, one.Desc);
            db.AddInParameter(dbCommand, "@ADTMin", DbType.Decimal, one.MinValue);
            db.AddInParameter(dbCommand, "@ADTMax", DbType.Decimal, one.MaxValue);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.ID = Utilities.SafeDataUtil.SafeLong(reader["ADTLevelID"]);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ADTLevelDAL", "updateADTLevel", ex);
            }

            return one;
        }
        public ADTLevel SaveADTLevel(ADTLevel one)
        {
            ADTLevel twr = new ADTLevel();

            if (one.ID != -1)
            {
                twr = updateADTLevel(one);
            }
            else
            {
                twr = insertADTLevel(one);
            }

            return twr;
        }
        #endregion
        
        #region Lookup
        public List<LookupInfo> GetCompBasisList()
        {
            List<LookupInfo> list = new List<LookupInfo>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_CompBasis_Get");

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();

                        data.ID = Utilities.SafeDataUtil.SafeLong(reader["CompBasisID"]);
                        data.Name = Utilities.SafeDataUtil.SafeString(reader["CompBasisDesc"]);

                        list.Add(data);
                    }

                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("DisCompDAL", "GetCompBasisList", ex);
            }

            return list;
        }
        public List<LookupInfo> GetCompMethodList()
        {
            List<LookupInfo> list = new List<LookupInfo>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_CompMethod_Get");

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new LookupInfo();

                        data.ID = Utilities.SafeDataUtil.SafeLong(reader["CompMethodID"]);
                        data.Name = Utilities.SafeDataUtil.SafeString(reader["CompMethodDesc"]);

                        list.Add(data);
                    }

                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("DisCompDAL", "GetCompMethodList", ex);
            }

            return list;
        }
        #endregion

        #region CompParameter
        private List<CompParameter> GetCompParameterList(long? ID)
        {
            List<CompParameter> list = new List<CompParameter>();

            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompParameter_Get");
            db.AddInParameter(dbCommand, "@CompParamID", DbType.Int64, ID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new CompParameter();
                        data.ID = Utilities.SafeDataUtil.SafeLong(reader["CompParamID"]);
                        data.PropertyID = Utilities.SafeDataUtil.SafeLong(reader["PropertyID"]);
                        data.CompBasisID = Utilities.SafeDataUtil.SafeLong(reader["CompBasisID"]);
                        data.CompMethodID = Utilities.SafeDataUtil.SafeLong(reader["CompMethodID"]);
                        data.ConsiderQty = Utilities.SafeDataUtil.SafeInt(reader["ConsiderQty"]);
                        data.BasisQty = Utilities.SafeDataUtil.SafeInt(reader["BasisQty"]);
                        data.Active = Utilities.SafeDataUtil.SafeBool(reader["Active"]);
                        list.Add(data);
                    }

                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("DisCompDAL", "GetCompParameterList", ex);
            }

            return list;
        }
        private CompParameter insertCompParameter(CompParameter one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompParameter_Insert");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, one.PropertyID);
            db.AddInParameter(dbCommand, "@CompBasisID", DbType.Int64, one.CompBasisID);
            db.AddInParameter(dbCommand, "@CompMethodID", DbType.Int64, one.CompMethodID);
            db.AddInParameter(dbCommand, "@TimePeriodID", DbType.Int64, DBNull.Value);
            db.AddInParameter(dbCommand, "@ConsiderQty", DbType.Int32, one.ConsiderQty);
            db.AddInParameter(dbCommand, "@BasisQty", DbType.Int32, one.BasisQty);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.ID = Utilities.SafeDataUtil.SafeLong(reader["CompParamID"]);
                    }

                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("CompParameterDAL", "insertCompParameter", ex);
            }

            return one;
        }
        private CompParameter updateCompParameter(CompParameter one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompParameter_Update");
            db.AddInParameter(dbCommand, "@CompParamID", DbType.Int64, one.ID);
            //db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, one.PropertyID);
            db.AddInParameter(dbCommand, "@CompBasisID", DbType.Int64, one.CompBasisID);
            db.AddInParameter(dbCommand, "@CompMethodID", DbType.Int64, one.CompMethodID);
            db.AddInParameter(dbCommand, "@TimePeriodID", DbType.Int64, DBNull.Value);
            db.AddInParameter(dbCommand, "@ConsiderQty", DbType.Int32, one.ConsiderQty);
            db.AddInParameter(dbCommand, "@BasisQty", DbType.Int32, one.BasisQty);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.ID = Utilities.SafeDataUtil.SafeLong(reader["CompParamID"]);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("CompParameterDAL", "updateCompParameter", ex);
            }

            return one;
        }
        public CompParameter SaveCompParameter(CompParameter one)
        {
            CompParameter twr = new CompParameter();

            if (one.ID != -1)
            {
                twr = updateCompParameter(one);
            }
            else
            {
                twr = insertCompParameter(one);
            }

            return twr;
        }
        public CompParameter GetCompParameterForProperty(long PropertyID)
        {
            List<CompParameter> list = GetCompParameterList(null);
            if (list.Exists(x => x.PropertyID == PropertyID))
                return list.First(x => x.PropertyID == PropertyID);
            else
                return new CompParameter() { ID = -1, PropertyID = PropertyID, CompBasisID=1, CompMethodID=1 };
        }

        #endregion
        #region CompMatrix

        public List<CompMatrix> GetCompMatrixListByProperty(long PropertyID, long? TierID)
        {
            List<CompMatrix> list = new List<CompMatrix>();

            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompMatrix_GetByProperty");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
            if (TierID!=null) db.AddInParameter(dbCommand, "@TierID", DbType.Int64, TierID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new CompMatrix();
                        data.CompMatrixID = Utilities.SafeDataUtil.SafeLong(reader["CompMatrixID"]);
                        data.RegionID = Utilities.SafeDataUtil.SafeLong(reader["RegionID"]);
                        data.PropertyID = Utilities.SafeDataUtil.SafeLong(reader["PropertyID"]);
                        data.TierID = Utilities.SafeDataUtil.SafeLong(reader["TierID"]);
                        data.ADTLevelID = Utilities.SafeDataUtil.SafeLong(reader["ADTLevelID"]);
                        data.CompParameterID = Utilities.SafeDataUtil.SafeLong(reader["CompParameterID"]);
                        data.SlotTheoPCT = Utilities.SafeDataUtil.SafeDecimal(reader["SlotTheoPCT"]);
                        data.SlotActPCT = Utilities.SafeDataUtil.SafeDecimal(reader["SlotActPCT"]);
                        data.TableTheoPCT = Utilities.SafeDataUtil.SafeDecimal(reader["TableTheoPCT"]);
                        data.TableActPCT = Utilities.SafeDataUtil.SafeDecimal(reader["TableActPCT"]);
                        data.OtherTheoPCT = Utilities.SafeDataUtil.SafeDecimal(reader["OtherTheoPCT"]);
                        data.OtherActPCT = Utilities.SafeDataUtil.SafeDecimal(reader["OtherActPCT"]);
                        data.Active = Utilities.SafeDataUtil.SafeBool(reader["Active"]);
                        list.Add(data);
                    }

                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("DisCompDAL", "GetCompMatrixList", ex);
            }

            return list;
        }
        private List<CompMatrix> GetCompMatrixList(long? ID)
        {
            List<CompMatrix> list = new List<CompMatrix>();

            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompMatrix_Get");
            db.AddInParameter(dbCommand, "@CompMatrixID", DbType.Int64, ID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new CompMatrix();
                        data.CompMatrixID = Utilities.SafeDataUtil.SafeLong(reader["CompMatrixID"]);
                        data.RegionID = Utilities.SafeDataUtil.SafeLong(reader["RegionID"]);
                        data.PropertyID = Utilities.SafeDataUtil.SafeLong(reader["PropertyID"]);
                        data.TierID = Utilities.SafeDataUtil.SafeLong(reader["TierID"]);
                        data.ADTLevelID = Utilities.SafeDataUtil.SafeLong(reader["ADTLevelID"]);
                        data.CompParameterID = Utilities.SafeDataUtil.SafeLong(reader["CompParameterID"]);
                        data.SlotTheoPCT = Utilities.SafeDataUtil.SafeDecimal(reader["SlotTheoPCT"]);
                        data.SlotActPCT = Utilities.SafeDataUtil.SafeDecimal(reader["SlotActPCT"]);
                        data.TableTheoPCT = Utilities.SafeDataUtil.SafeDecimal(reader["TableTheoPCT"]);
                        data.TableActPCT = Utilities.SafeDataUtil.SafeDecimal(reader["TableActPCT"]);
                        data.OtherTheoPCT = Utilities.SafeDataUtil.SafeDecimal(reader["OtherTheoPCT"]);
                        data.OtherActPCT = Utilities.SafeDataUtil.SafeDecimal(reader["OtherActPCT"]);
                        data.Active = Utilities.SafeDataUtil.SafeBool(reader["Active"]);
                        list.Add(data);
                    }

                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("DisCompDAL", "GetCompMatrixList", ex);
            }

            return list;
        }
        private CompMatrix insertCompMatrix(CompMatrix one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompMatrix_Insert");
            if (one.RegionID!=0) 
                db.AddInParameter(dbCommand, "@RegionID", DbType.Int64, one.RegionID);
            else
                db.AddInParameter(dbCommand, "@RegionID", DbType.Int64, DBNull.Value);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, one.PropertyID);
            if (one.TierID != 0) 
                db.AddInParameter(dbCommand, "@TierID", DbType.Int64, one.TierID);
            else
                db.AddInParameter(dbCommand, "@TierID", DbType.Int64, DBNull.Value);
            db.AddInParameter(dbCommand, "@ADTLevelID", DbType.Int64, one.ADTLevelID);
            if (one.CompParameterID != 0)
                db.AddInParameter(dbCommand, "@CompParameterID", DbType.Int64, one.CompParameterID);
            else
                db.AddInParameter(dbCommand, "@CompParameterID", DbType.Int64, DBNull.Value);
            db.AddInParameter(dbCommand, "@SlotTheoPCT", DbType.Decimal, one.SlotTheoPCT);
            db.AddInParameter(dbCommand, "@SlotActPCT", DbType.Decimal, one.SlotActPCT);
            db.AddInParameter(dbCommand, "@TableTheoPCT", DbType.Decimal, one.TableTheoPCT);
            db.AddInParameter(dbCommand, "@TableActPCT", DbType.Decimal, one.TableActPCT);
            db.AddInParameter(dbCommand, "@OtherTheoPCT", DbType.Decimal, one.OtherTheoPCT);
            db.AddInParameter(dbCommand, "@OtherActPCT", DbType.Decimal, one.OtherActPCT);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.CompMatrixID = Utilities.SafeDataUtil.SafeLong(reader["CompMatrixID"]);
                    }

                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("CompMatrixDAL", "insertCompMatrix", ex);
            }

            return one;
        }
        private CompMatrix updateCompMatrix(CompMatrix one)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompMatrix_Update");
            db.AddInParameter(dbCommand, "@CompMatrixID", DbType.Int64, one.CompMatrixID);
            if (one.RegionID != 0)
                db.AddInParameter(dbCommand, "@RegionID", DbType.Int64, one.RegionID);
            else
                db.AddInParameter(dbCommand, "@RegionID", DbType.Int64, DBNull.Value);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, one.PropertyID);
            if (one.TierID != 0)
                db.AddInParameter(dbCommand, "@TierID", DbType.Int64, one.TierID);
            else
                db.AddInParameter(dbCommand, "@TierID", DbType.Int64, DBNull.Value);
            db.AddInParameter(dbCommand, "@ADTLevelID", DbType.Int64, one.ADTLevelID);
            if (one.CompParameterID != 0)
                db.AddInParameter(dbCommand, "@CompParameterID", DbType.Int64, one.CompParameterID);
            else
                db.AddInParameter(dbCommand, "@CompParameterID", DbType.Int64, DBNull.Value);
            db.AddInParameter(dbCommand, "@SlotTheoPCT", DbType.Decimal, one.SlotTheoPCT);
            db.AddInParameter(dbCommand, "@SlotActPCT", DbType.Decimal, one.SlotActPCT);
            db.AddInParameter(dbCommand, "@TableTheoPCT", DbType.Decimal, one.TableTheoPCT);
            db.AddInParameter(dbCommand, "@TableActPCT", DbType.Decimal, one.TableActPCT);
            db.AddInParameter(dbCommand, "@OtherTheoPCT", DbType.Decimal, one.OtherTheoPCT);
            db.AddInParameter(dbCommand, "@OtherActPCT", DbType.Decimal, one.OtherActPCT);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        one.CompMatrixID = Utilities.SafeDataUtil.SafeLong(reader["CompMatrixID"]);
                    }

                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("CompMatrixDAL", "updateCompMatrix", ex);
            }

            return one;
        }
        public CompMatrix SaveCompMatrix(CompMatrix one)
        {
            CompMatrix twr = new CompMatrix();

            if (one.CompMatrixID != -1)
            {
                twr = updateCompMatrix(one);
            }
            else
            {
                twr = insertCompMatrix(one);
            }

            return twr;
        }
        public bool SaveCompMatrixList(List<CompMatrix> list)
        {
            foreach (CompMatrix one in list)
            {

                if (one.CompMatrixID != -1)
                {
                    updateCompMatrix(one);
                }
                else
                {
                    insertCompMatrix(one);
                }

            }

            return true;
        }

        #endregion    
    
        public bool ValidateADTRange(long ADTLevelID, decimal MinValue, decimal MaxValue)
        {
            bool restult = false;

            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ADTLevel_IsValidRange");
            db.AddInParameter(dbCommand, "@ADTLevelID", DbType.Int64, ADTLevelID);            
            db.AddInParameter(dbCommand, "@ADTMin", DbType.Decimal, MinValue);
            db.AddInParameter(dbCommand, "@ADTMax", DbType.Decimal, MaxValue);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        restult = Utilities.SafeDataUtil.SafeBool(reader["RESULT"]);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ADTLevelDAL", "ValidateADTRange", ex);
            }

            return restult;
        }
    }
}
