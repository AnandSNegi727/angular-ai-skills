using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using System.Data;
using HA.HALo.WebApp.Utitlity;

namespace HA.HALo.WebApp.Business
{
    public class EarningRuleDAL
    {
        #region "Earning rule Rules"
        public DataTable GetEarningBasisInfo()
        {
            DataTable dt = new DataTable();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EarningBasis_Get");
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds.Tables.Count > 0)
                {
                    dt = ds.Tables[0];
                }
                else
                {
                    dt = null;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEarningBasisInfo", "EarningRuleDAL", ex.Message);
            }
            return dt;
        }

        public DataTable GetRatingTypeInfo(long ln_EarningRuleID)
        {
            DataTable dt=new DataTable();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[USP_UC_X_RatingType_Get]");
            db.AddInParameter(dbCommand, "@EarningRuleID", DbType.Int32, ln_EarningRuleID);

            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds.Tables.Count > 0)
                {
                    dt = ds.Tables[0];
                }
                else
                {
                    dt = null;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRatingTypeInfo", "EarningRuleDAL", ex.Message);
            }
            return dt;
        }

        public DataTable GetERuleRatingTypeInfo(long ln_EarningRuleID)
        {
            DataTable dt= new DataTable();
           
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_RL_RatingType_GetAll");
            db.AddInParameter(dbCommand, "@EarningRuleID", DbType.Int32, ln_EarningRuleID);
            try
            {
               DataSet ds = db.ExecuteDataSet(dbCommand);
                if(ds.Tables.Count>0)
                {
                     dt=ds.Tables[0];
                }
                else
                {
                    dt=null;
                }
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetERuleRatingTypeInfo", "EarningRuleDAL", ex.Message);
            }
            return dt;
        }

        public DataTable GetGameTypeInfo(long ln_EarningRuleID)
        {
            DataTable dt = new DataTable();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_GameType");
            db.AddInParameter(dbCommand, "@EarningRuleID", DbType.Int32, ln_EarningRuleID);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds.Tables.Count > 0)
                {
                    dt = ds.Tables[0];
                }
                else
                {
                    dt = null;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetGameTypeInfo", "EarningRuleDAL", ex.Message);
            }
            return dt;
        }

        public DataTable GetERuleGameTypeInfo(long ln_EarningRuleID)
        {
            DataTable dt = new DataTable();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_RL_GameType_GetAll");
            db.AddInParameter(dbCommand, "@EarningRuleID", DbType.Int32, ln_EarningRuleID);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds.Tables.Count > 0)
                {
                    dt = ds.Tables[0];
                }
                else
                {
                    dt = null;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetERuleGameTypeInfo", "EarningRuleDAL", ex.Message);
            }
            return dt;
        }

#endregion 

        public static DataSet GetEarningRuleByID()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EarningBasis");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEarningRuleByID", "EarningRuleDAL", ex.Message);
            }
            return ds;
        }

    }
}
