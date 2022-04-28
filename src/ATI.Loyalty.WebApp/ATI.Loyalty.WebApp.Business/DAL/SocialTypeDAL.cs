using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Common;
using System.Data.SqlTypes;
using Entity;
using HA.Flex.DAL;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Authentication;
using System.Data;
using ATI.Loyalty.Common.Shared;
using System.Reflection;

namespace BUSINESS.DAL
{
   public class SocialTypeDAL
    {
        #region Member Variables
        
        public readonly Database _db;
        public readonly LogDAL _logger;

        #endregion
        public static List<SocialNetworkType> GetSocialTypeListData(string socialTypeName, bool? active)
        {
            List<SocialNetworkType> socialNetworks = new List<SocialNetworkType>();
            DataSet dsSocial = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_SocialType_GetAll");
            db.AddInParameter(dbCommand, "@SocialType", DbType.String, socialTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
            try
            {
                dsSocial = db.ExecuteDataSet(dbCommand);
                if (dsSocial != null && dsSocial.Tables.Count > 0 && dsSocial.Tables[0].Rows.Count > 0)
                {
                    
                    foreach (DataRow dr in dsSocial.Tables[0].Rows)
                    {
                        SocialNetworkType socialNetwork = new SocialNetworkType();
                        if (dr["SocialType"] != DBNull.Value)
                            socialNetwork.SocialType = Convert.ToString(dr["SocialType"]);
                        if (dr["SocialTypeID"] != DBNull.Value)
                            socialNetwork.SocialTypeID = Convert.ToInt64(dr["SocialTypeID"]);
                        if (dr["Active"] != DBNull.Value)
                            socialNetwork.Active = dr["Active"].ToString() == "1";

                        socialNetworks.Add(socialNetwork);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "SocialTypeDAL", ex.Message);
            }
            return socialNetworks;
        }


        public static long InsertSocialType(SocialNetworkType socialType)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_SocialType_InsUpd");
            db.AddInParameter(dbCommand, "@SocialType", DbType.String, socialType.SocialType);
            db.AddInParameter(dbCommand, "@SocialTypeDesc", DbType.String, socialType.SocialTypeDesc);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, socialType.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, socialType.CreatedBy);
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
                ErrorLoggerDAL.ErrorLog("InsertSocialType", "SocialTypeDAL", ex.Message);
            }
            return saved;
        }

        public static long UpdateOfferType(SocialNetworkType socialType)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_SocialType_InsUpd");
            db.AddInParameter(dbCommand, "@SocialTypeID", DbType.String, socialType.SocialTypeID);
            db.AddInParameter(dbCommand, "@SocialType", DbType.String, socialType.SocialType);
            db.AddInParameter(dbCommand, "@SocialTypeDesc", DbType.String, socialType.SocialTypeDesc);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, socialType.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, socialType.UpdatedBy);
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
                ErrorLoggerDAL.ErrorLog("UpdateSocialType", "UpdateSocialType", ex.Message);
            }
            return saved;
        }


    }
}
