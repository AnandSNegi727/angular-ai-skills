using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Entity;
using HA.Flex.DAL;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Authentication;
using System.Linq;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IOfferTypeDAL" />
    public class OfferTypeDAL: IOfferTypeDAL
    {
        #region Member Variables

        /// <summary>
        /// The database
        /// </summary>
        public readonly Database _db;
        
        /// <summary>
        /// The logger
        /// </summary>
        public readonly LogDAL _logger;

        #endregion
        /// <summary>
        /// Gets the offer type list data.
        /// </summary>
        /// <param name="OfferTypeName">Name of the offer type.</param>
        /// <param name="Active">The active.</param>
        /// <returns></returns>
        public DataSet GetOfferTypeListData(string OfferTypeName, bool? Active)
        {
            DataSet dsOffer = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferType_GetAll");
            db.AddInParameter(dbCommand, "@Name", DbType.String, OfferTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);

            try
            {
                dsOffer = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferTypeListData", "OfferTypeDAL", ex.Message);
            }
            return dsOffer;
        }

        /// <summary>
        /// Inserts the type of the offer.
        /// </summary>
        /// <param name="offerType">Type of the offer.</param>
        /// <returns></returns>
        public long InsertOfferType(OfferType offerType)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferType_Insert");

            db.AddInParameter(dbCommand, "@Name", DbType.String, offerType.OfferTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, offerType.Active);
            db.AddInParameter(dbCommand, "@WebAppRedeemable", DbType.Boolean, offerType.WebAppRedeemable);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, offerType.CreatedBy);
            db.AddInParameter(dbCommand, "@OfferTypeCode", DbType.String, offerType.OfferTypeCode);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOfferType", "OfferTypeDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Updates the type of the offer.
        /// </summary>
        /// <param name="offerType">Type of the offer.</param>
        /// <returns></returns>
        public long UpdateOfferType(OfferType offerType)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferType_Insert");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, offerType.OfferTypeId);
            db.AddInParameter(dbCommand, "@Name", DbType.String, offerType.OfferTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, offerType.Active);
            db.AddInParameter(dbCommand, "@WebAppRedeemable", DbType.Boolean, offerType.WebAppRedeemable);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, offerType.UpdatedBy);
            db.AddInParameter(dbCommand, "@OfferTypeCode", DbType.String, offerType.OfferTypeCode);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOfferType", "UpdateOfferType", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Get Offer Program Type
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public List<OfferType> GetOfferType(OfferType objEntity)
        {
            var objReturn = new List<OfferType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferType_GetAll");

            if (objEntity.OfferTypeId > 0)
                db.AddInParameter(dbCommand, "@ID", DbType.AnsiString, objEntity.OfferTypeId);

            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.OfferTypeName);
            if (objEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new OfferType
                        {
                            OfferTypeId = DataParser.GetSafeLong(dataReader, "OfferTypeId", 0),
                            OfferTypeName = DataParser.GetSafeString(dataReader, "OfferTypeName", string.Empty),
                            OfferTypeCode = DataParser.GetSafeString(dataReader, "OfferTypeCode", string.Empty),
                            WebAppRedeemable = DataParser.GetSafeBool(dataReader, "WebAppRedeemable", false),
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
                ErrorLoggerDAL.ErrorLog("GetOfferType", "OfferTypeDAL", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Get Offer Program Sub Type
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public List<OfferSubType> GetOfferSubType(OfferSubType objEntity)
        {
            var objReturn = new List<OfferSubType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferSubType_GetAll");

            if (objEntity.OfferSubTypeId > 0)
                db.AddInParameter(dbCommand, "@ID", DbType.String, objEntity.OfferSubTypeId);

            db.AddInParameter(dbCommand, "@OfferTypeID", DbType.String, objEntity.OfferTypeId);
            db.AddInParameter(dbCommand, "@OfferSubTypeName", DbType.String, objEntity.OfferSubTypeName);
            db.AddInParameter(dbCommand, "@OfferSubTypeDescription", DbType.String, objEntity.OfferSubTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new OfferSubType
                        {
                            OfferSubTypeId = DataParser.GetSafeLong(dataReader, "ID", 0),
                            OfferTypeId = DataParser.GetSafeLong(dataReader, "OfferTypeId", 0),
                            OfferSubTypeCode = DataParser.GetSafeString(dataReader, "OfferSubTypeCode", string.Empty),
                            OfferSubTypeName = DataParser.GetSafeString(dataReader, "OfferSubTypeName", string.Empty),
                            OfferSubTypeDescription = DataParser.GetSafeString(dataReader, "OfferSubTypeDescription", string.Empty),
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
                ErrorLoggerDAL.ErrorLog("GetOfferSubType", "OfferTypeDAL", ex.Message);
            }
            objReturn = objReturn.OrderBy(x => x.OfferSubTypeName).ToList();
            return objReturn;
        }

        /// <summary>
        /// Insert Offer Program Sub Type
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long InsertOfferSubType(OfferSubType objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferSubType_Insert");
            db.AddInParameter(dbCommand, "@OfferTypeID", DbType.String, objEntity.OfferTypeId);
            db.AddInParameter(dbCommand, "@OfferSubTypeName", DbType.String, objEntity.OfferSubTypeName);
            db.AddInParameter(dbCommand, "@OfferSubTypeDescription", DbType.String, objEntity.OfferSubTypeName);
            db.AddInParameter(dbCommand, "@OfferSubTypeCode", DbType.String, objEntity.OfferSubTypeCode);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objEntity.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, objEntity.CreatedDate);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOfferSubType", "OfferTypeDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Update Offer Program Sub Type
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long UpdateOfferSubType(OfferSubType objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferSubType_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.String, objEntity.OfferSubTypeId);
            db.AddInParameter(dbCommand, "@OfferTypeID", DbType.String, objEntity.OfferTypeId);
            db.AddInParameter(dbCommand, "@OfferSubTypeName", DbType.String, objEntity.OfferSubTypeName);
            db.AddInParameter(dbCommand, "@OfferSubTypeDescription", DbType.String, objEntity.OfferSubTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objEntity.UpdatedBy);
            if (objEntity.UpdatedDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, objEntity.UpdatedDate);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOfferSubType", "OfferTypeDAL", ex.Message);
            }
            return saved;
        }
    }
}
