using System;
using System.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{

    /// <summary>
    /// TierCommissionTypeDAL
    /// </summary>
    public class TierCommissionTypeDAL
    {
        #region TierCommissionType
        /// <summary>
        /// Gets the specified TierCommissionType.
        /// </summary>
        /// <returns>
        /// TierCommissionType
        /// </returns>
        public TierCommissionType GetTierCommissionTypeByID(long ID)
        {
            TierCommissionType tierCommissionType = default(TierCommissionType);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetTierCommissionType]");
                db.AddInParameter(dbCommand, "@TierCommissionTypeID", DbType.Int64, ID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        tierCommissionType = new TierCommissionType();
                        tierCommissionType.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                        tierCommissionType.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                        tierCommissionType.Description = DataParser.GetSafeString(dataReader, "Description", string.Empty);
                        tierCommissionType.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        tierCommissionType.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                        tierCommissionType.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                        tierCommissionType.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                        tierCommissionType.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierCommissionTypeByID", "TierCommissionTypeDAL", ex.Message);
            }
            return tierCommissionType;
        }

        public List<TierCommissionType> GetTierCommissionType(TierCommissionType objEntity)
        {
            var objReturn = new List<TierCommissionType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetTierCommissionType]");

            if (objEntity.ID > 0)
                db.AddInParameter(dbCommand, "@TierCommissionTypeID", DbType.AnsiString, objEntity.ID);

            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);

            if (objEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new TierCommissionType
                        {
                            ID = DataParser.GetSafeLong(dataReader, "ID", 0),
                            Name = DataParser.GetSafeString(dataReader, "Name", string.Empty),
                            Description = DataParser.GetSafeString(dataReader, "Description", string.Empty),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now),
                            CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.Now),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierCommissionType", "TierCommissionTypeDAL", ex.Message);
            }
            return objReturn;
        }


        /// <summary>
        /// Inserts the specified TierCommissionType.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long InsertTierCommissionType(TierCommissionType tierCommissionType)
        {
            long tierCommissionTypeID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertTierCommissionType]");
                db.AddInParameter(dbCommand, "@Name", DbType.String, tierCommissionType.Name);
                db.AddInParameter(dbCommand, "@Description", DbType.String, tierCommissionType.Description);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tierCommissionType.Active);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tierCommissionType.CreatedBy);
                var _result = db.ExecuteScalar(dbCommand);
                tierCommissionTypeID = Convert.ToInt64(_result);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertTierCommissionType", "TierCommissionTypeDAL", ex.Message);
            }
            return tierCommissionTypeID;
        }

        /// <summary>
        /// Updates the specified TierCommissionType.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateTierCommissionType(TierCommissionType tierCommissionType)
        {
            long tierCommissionTypeID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateTierCommissionType]");
                db.AddInParameter(dbCommand, "@TierCommissionTypeID", DbType.Int64, tierCommissionType.ID);
                db.AddInParameter(dbCommand, "@Name", DbType.String, tierCommissionType.Name);
                db.AddInParameter(dbCommand, "@Description", DbType.String, tierCommissionType.Description);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tierCommissionType.Active);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, tierCommissionType.UpdatedBy);
                tierCommissionTypeID = (long)db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateTierCommissionType", "TierCommissionTypeDAL", ex.Message);
            }
            return tierCommissionTypeID;
        }

        private void PopulateCommandParams(TierCommissionType tierCommissionType, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, tierCommissionType.ID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, tierCommissionType.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, tierCommissionType.Description);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tierCommissionType.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tierCommissionType.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, tierCommissionType.CreatedDate);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, tierCommissionType.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, tierCommissionType.UpdatedDate);
        }

        /// <summary>
        /// Gets the type of all tiered commission.
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="active">The active.</param>
        /// <returns></returns>
        public DataSet GetAllTieredCommissionType(long? Id, bool? active)
        {
            DataSet getTierCommissionType = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetTierCommissionType]");
            db.AddInParameter(dbCommand, "@TierCommissionTypeID", DbType.Int64, Id);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
            try
            {
                getTierCommissionType = db.ExecuteDataSet(dbCommand);
                return getTierCommissionType;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllTieredCommissionType", "TieredCommissionTypeDAL", ex.Message);
                return null;
            }
        }
        #endregion

        #region TieredCommisionTypeDetail
        /// <summary>
        /// Gets the specified TierCommissionTypeDetail.
        /// </summary>
        /// <returns>
        /// TierCommissionTypeDetail
        /// </returns>
        public TierCommissionTypeDetail GetTierCommissionTypeDetailByID(long ID)
        {
            TierCommissionTypeDetail tierCommissionTypeDetail = default(TierCommissionTypeDetail);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetTierCommissionTypeDetail]");
                db.AddInParameter(dbCommand, "@TierCommissionTypeDetailID", DbType.Int64, ID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        tierCommissionTypeDetail = new TierCommissionTypeDetail();
                        tierCommissionTypeDetail.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                        tierCommissionTypeDetail.TierCommissionTypeID = DataParser.GetSafeLong(dataReader, "TierCommissionTypeID", 0);
                        tierCommissionTypeDetail.MinAverageRange = DataParser.GetSafeDecimal(dataReader, "MinAverageRange", 0);
                        tierCommissionTypeDetail.MaxAverageRange = DataParser.GetSafeDecimal(dataReader, "MaxAverageRange", 0);
                        tierCommissionTypeDetail.CommissionPerCustomer = DataParser.GetSafeDecimal(dataReader, "CommissionPerCustomer", 0);
                        tierCommissionTypeDetail.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        tierCommissionTypeDetail.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                        tierCommissionTypeDetail.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                        tierCommissionTypeDetail.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                        tierCommissionTypeDetail.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierCommissionTypeDetailByID", "TierCommissionTypeDetailDAL", ex.Message);
            }
            return tierCommissionTypeDetail;
        }
        public List<TierCommissionTypeDetail> GetTierCommissionTypeDetail(TierCommissionTypeDetail objEntity)
        {
            var objReturn = new List<TierCommissionTypeDetail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetTierCommissionTypeDetail]");

            if (objEntity.ID > 0)
                db.AddInParameter(dbCommand, "@TierCommissionTypeDetailID", DbType.AnsiString, objEntity.ID);
            if (objEntity.TierCommissionTypeID > 0)
                db.AddInParameter(dbCommand, "@TierCommissionTypeID", DbType.AnsiString, objEntity.TierCommissionTypeID);
            if (objEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new TierCommissionTypeDetail
                        {
                            ID = DataParser.GetSafeLong(dataReader, "ID", 0),
                            TierCommissionTypeID = DataParser.GetSafeLong(dataReader, "TierCommissionTypeID", 0),
                            MinAverageRange = DataParser.GetSafeDecimal(dataReader, "MinAverageRange", 0),
                            MaxAverageRange = DataParser.GetSafeDecimal(dataReader, "MaxAverageRange", 0),
                            CommissionPerCustomer = DataParser.GetSafeDecimal(dataReader, "CommissionPerCustomer", 0),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now),
                            CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.Now),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierCommissionTypeDetail", "TierCommissionTypeDetailDAL", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Inserts the specified TierCommissionTypeDetail.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long InsertTierCommissionTypeDetail(TierCommissionTypeDetail tierCommissionTypeDetail)
        {
            long tierCommissionTypeDetailID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertTierCommissionTypeDetail]");
                //db.AddInParameter(dbCommand, "@ID", DbType.Int64, tierCommissionTypeDetail.ID);
                db.AddInParameter(dbCommand, "@TierCommissionTypeID", DbType.Int64, tierCommissionTypeDetail.TierCommissionTypeID);
                db.AddInParameter(dbCommand, "@MinAverageRange", DbType.Decimal, tierCommissionTypeDetail.MinAverageRange);
                db.AddInParameter(dbCommand, "@MaxAverageRange", DbType.Decimal, tierCommissionTypeDetail.MaxAverageRange);
                db.AddInParameter(dbCommand, "@CommissionPerCustomer", DbType.Decimal, tierCommissionTypeDetail.CommissionPerCustomer);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tierCommissionTypeDetail.Active);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tierCommissionTypeDetail.CreatedBy);
                //db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, tierCommissionTypeDetail.CreatedDate);
                //db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, tierCommissionTypeDetail.UpdatedBy);
                //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, tierCommissionTypeDetail.UpdatedDate);
                tierCommissionTypeDetailID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertTierCommissionTypeDetail", "TierCommissionTypeDetailDAL", ex.Message);
            }
            return tierCommissionTypeDetailID;
        }

        /// <summary>
        /// Updates the specified TierCommissionTypeDetail.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateTierCommissionTypeDetail(TierCommissionTypeDetail tierCommissionTypeDetail)
        {
            long tierCommissionTypeDetailID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateTierCommissionTypeDetail]");
                db.AddInParameter(dbCommand, "@TierCommissionTypeDetailID", DbType.Int64, tierCommissionTypeDetail.ID);
                db.AddInParameter(dbCommand, "@TierCommissionTypeID", DbType.Int64, tierCommissionTypeDetail.TierCommissionTypeID);
                db.AddInParameter(dbCommand, "@MinAverageRange", DbType.Decimal, tierCommissionTypeDetail.MinAverageRange);
                db.AddInParameter(dbCommand, "@MaxAverageRange", DbType.Decimal, tierCommissionTypeDetail.MaxAverageRange);
                db.AddInParameter(dbCommand, "@CommissionPerCustomer", DbType.Decimal, tierCommissionTypeDetail.CommissionPerCustomer);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tierCommissionTypeDetail.Active);
                //db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tierCommissionTypeDetail.CreatedBy);
                //db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, tierCommissionTypeDetail.CreatedDate);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, tierCommissionTypeDetail.UpdatedBy);
                //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, tierCommissionTypeDetail.UpdatedDate);
                tierCommissionTypeDetailID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateTierCommissionTypeDetail", "TierCommissionTypeDetailDAL", ex.Message);
            }
            return tierCommissionTypeDetailID;
        }

        private void PopulateCommandParams(TierCommissionTypeDetail tierCommissionTypeDetail, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, tierCommissionTypeDetail.ID);
            db.AddInParameter(dbCommand, "@TierCommissionTypeID", DbType.Int64, tierCommissionTypeDetail.TierCommissionTypeID);
            db.AddInParameter(dbCommand, "@MinAverageRange", DbType.Decimal, tierCommissionTypeDetail.MinAverageRange);
            db.AddInParameter(dbCommand, "@MaxAverageRange", DbType.Decimal, tierCommissionTypeDetail.MaxAverageRange);
            db.AddInParameter(dbCommand, "@CommissionPerCustomer", DbType.Decimal, tierCommissionTypeDetail.CommissionPerCustomer);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tierCommissionTypeDetail.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tierCommissionTypeDetail.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, tierCommissionTypeDetail.CreatedDate);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, tierCommissionTypeDetail.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, tierCommissionTypeDetail.UpdatedDate);
        }

        #endregion

        #region TieredCommissionTypeProperty
        /// <summary>
        /// Gets the specified TieredCommissionTypeProperty.
        /// </summary>
        /// <returns>
        /// TieredCommissionTypeProperty
        /// </returns>
        public List<TieredCommissionTypeProperty> GetTieredCommissionTypeProperty(long TieredCommissionTypeID, long? PropertyID)
        {
            List<TieredCommissionTypeProperty> tieredCommissionTypeProperty = new List<TieredCommissionTypeProperty>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetTieredCommissionTypeProperty]");
                db.AddInParameter(dbCommand, "@TieredCommissionTypeID", DbType.Int64, TieredCommissionTypeID);
                if (PropertyID != null) db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        tieredCommissionTypeProperty.Add(new TieredCommissionTypeProperty()
                        {
                            TieredCommissionTypeID = DataParser.GetSafeLong(dataReader, "TieredCommissionTypeID", 0),
                            PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue),
                            UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTieredCommissionTypeProperty", "TieredCommissionTypePropertyDAL", ex.Message);
            }
            return tieredCommissionTypeProperty;
        }

        /// <summary>
        /// Inserts the tiered commission type property.
        /// </summary>
        /// <param name="tieredCommissionTypeProperty">The tiered commission type property.</param>
        /// <returns></returns>
        public long InsertTieredCommissionTypeProperty(TieredCommissionTypeProperty tieredCommissionTypeProperty)
        {
            long tieredCommissionTypePropertyID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertTieredCommissionTypeProperty]");
                PopulateCommandParams(tieredCommissionTypeProperty, db, dbCommand);
                tieredCommissionTypePropertyID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertTieredCommissionTypeProperty", "TieredCommissionTypePropertyDAL", ex.Message);
            }
            return tieredCommissionTypePropertyID;
        }

        /// <summary>
        /// Deletes the tiered commission type property.
        /// </summary>
        /// <param name="tieredCommissionTypeProperty">The tiered commission type property.</param>
        public void DeleteTieredCommissionTypeProperty(long tieredCommissionId)
        {
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_DeleteTieredCommissionTypeProperty]");
                db.AddInParameter(dbCommand, "@TieredCommissionTypeID", DbType.Int64, tieredCommissionId);
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteTieredCommissionTypeProperty", "TieredCommissionTypePropertyDAL", ex.Message);
            }
        }

        /// <summary>
        /// Updates the specified TieredCommissionTypeProperty.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateTieredCommissionTypeProperty(TieredCommissionTypeProperty tieredCommissionTypeProperty)
        {
            long tieredCommissionTypePropertyID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateTieredCommissionTypeProperty]");
                db.AddInParameter(dbCommand, "@TieredCommissionTypeID", DbType.Int64, tieredCommissionTypeProperty.TieredCommissionTypeID);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, tieredCommissionTypeProperty.PropertyID);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tieredCommissionTypeProperty.Active);
                //db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tieredCommissionTypeProperty.CreatedBy);
                //db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, tieredCommissionTypeProperty.CreatedDate);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, tieredCommissionTypeProperty.UpdatedBy);
                //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, tieredCommissionTypeProperty.UpdatedDate);
                tieredCommissionTypePropertyID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateTieredCommissionTypeProperty", "TieredCommissionTypePropertyDAL", ex.Message);
            }
            return tieredCommissionTypePropertyID;
        }

        private void PopulateCommandParams(TieredCommissionTypeProperty tieredCommissionTypeProperty, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@TieredCommissionTypeID", DbType.Int64, tieredCommissionTypeProperty.TieredCommissionTypeID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, tieredCommissionTypeProperty.PropertyID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, tieredCommissionTypeProperty.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tieredCommissionTypeProperty.CreatedBy);
        }
        #endregion
    }
}
