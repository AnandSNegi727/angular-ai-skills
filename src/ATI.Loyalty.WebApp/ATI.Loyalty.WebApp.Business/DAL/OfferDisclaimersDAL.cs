using System;
using System.Collections.Generic;
using System.Data.Common;
using Entity;
using ATI.Loyalty.Common.Authentication;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class OfferDisclaimersDal
    {
        /// <summary>
        /// Get Offer Disclaimer
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static List<OfferDisclaimer> GetOfferDisclaimer(OfferDisclaimer objEntity)
        {
            var objReturn = new List<OfferDisclaimer>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Disclaimer_GetAll");
            if (objEntity.OfferDisclaimerId > 0)
                db.AddInParameter(dbCommand, "@DisclaimerId", DbType.String, objEntity.OfferDisclaimerId);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.OfferDisclaimerName);
            db.AddInParameter(dbCommand, "@Disclaimer", DbType.String, objEntity.OfferDisclaimerText);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new OfferDisclaimer
                        {
                            OfferDisclaimerId = DataParser.GetSafeLong(dataReader, "ID", 0),
                            OfferTypeId = DataParser.GetSafeLong(dataReader, "DisclaimerOfferTypeID", 0),
                            OfferSubType = DataParser.GetSafeString(dataReader, "DisclaimerSubTypeID", string.Empty),
                            OfferDisclaimerName = DataParser.GetSafeString(dataReader, "NAME", string.Empty),
                            OfferDisclaimerText = DataParser.GetSafeString(dataReader, "Disclaimer", string.Empty),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferDisclaimer", "OfferDisclaimerDAL", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Insert Offer Disclaimer
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static long InsertOfferDisclaimer(OfferDisclaimer objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Disclaimer_Insert");
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.OfferDisclaimerName);
            db.AddInParameter(dbCommand, "@Disclaimer", DbType.String, objEntity.OfferDisclaimerText);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@OfferSubTypeID", DbType.String, objEntity.OfferSubType);
            db.AddInParameter(dbCommand, "@PropertyIds", DbType.String, objEntity.PropertyIds);
            db.AddInParameter(dbCommand, "@PropertyGroupIds", DbType.String, objEntity.PropertyGroupIds);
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
                ErrorLoggerDAL.ErrorLog("InsertOfferDisclaimer", "OfferDisclaimerDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Update Offer Disclaimer
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static long UpdateOfferDisclaimer(OfferDisclaimer objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Disclaimer_Update");
            db.AddInParameter(dbCommand, "@DisclaimerId", DbType.String, objEntity.OfferDisclaimerId);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.OfferDisclaimerName);
            db.AddInParameter(dbCommand, "@Disclaimer", DbType.String, objEntity.OfferDisclaimerText);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@OfferSubTypeID", DbType.String, objEntity.OfferSubType);
            db.AddInParameter(dbCommand, "@PropertyIds", DbType.String, objEntity.PropertyIds);
            db.AddInParameter(dbCommand, "@PropertyGroupIds", DbType.String, objEntity.PropertyGroupIds);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objEntity.UpdatedBy);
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
                ErrorLoggerDAL.ErrorLog("UpdateOfferDisclaimer", "OfferDisclaimerDAL", ex.Message);
            }
            return saved;
        }

        public static DataSet GetActiveOfferDisclaimer(long disclaimerId)
        {
            DataSet dsActiveOffer = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_ActiveOfferDisclaimer_Get");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, disclaimerId);

            try
            {
                dsActiveOffer = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetActiveOfferDisclaimer", "OfferDisclaimerDAL", ex.Message);
            }
            return dsActiveOffer;
        }
    }
}
