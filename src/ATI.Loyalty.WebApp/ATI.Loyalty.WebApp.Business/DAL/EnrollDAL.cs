using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.BUSINESS
{
    public class EnrollDAL
    {
        #region GetCompDetails

        public static int SignatureToDatabase(long playerID, byte[] signature, string loginName)
        {

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.HALOCoreCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Signature_InsertOrUpdate");
            int result = 0;

            db.AddInParameter(dbCommand, "@Updatedby", DbType.String, loginName);
            db.AddInParameter(dbCommand, "@PlayerId", DbType.String, playerID);
            if (signature.Length > 0)
                db.AddInParameter(dbCommand, "@Signature", DbType.Binary, signature);            

            dbCommand.CommandTimeout = 120;
            try
            {
                result = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SignatureToDatabase", "EnrollDAL", ex.Message);
            }
            return result;

        }

        public static byte[] getSignaturefromDatabase(long playerID)
        {
            byte[] objArray = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.HALOCoreCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Signature_GetFirst");
            
            db.AddInParameter(dbCommand, "@PlayerId", DbType.String, playerID);

            try
            {

                using (IDataReader dbRead = db.ExecuteReader(dbCommand))
                {
                    if (dbRead.Read())
                    {
                        objArray = (byte[])dbRead["Signature"];
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getSignaturefromDatabase", "EnrollDAL", ex.Message);
            }
            return objArray;

        }

        public static byte[] getHeadShotfromDatabase(long playerID)
        {
            byte[] objArray = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.HALOCoreCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerImage_GetFirst");

            db.AddInParameter(dbCommand, "@PlayerId", DbType.String, playerID);

            try
            {

                using (IDataReader dbRead = db.ExecuteReader(dbCommand))
                {
                    if (dbRead.Read())
                    {
                        objArray = (byte[])dbRead["PlayerImage"];
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getHeadShotfromDatabase", "EnrollDAL", ex.Message);
            }
            return objArray;

        }
        
        #endregion 
    }
}