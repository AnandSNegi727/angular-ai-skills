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
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.BUSINESS
{
    public class ImageUploadDAL
    {
        #region GetCompDetails

        public static int ImageToDatabase(long playerID, byte[] playerImage, byte[] IDimage)
        {

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_UC_X_Patronimages_Insert");
            int result = 0;

            db.AddInParameter(dbCommand, "@Createdby", DbType.String, "System");
            db.AddInParameter(dbCommand, "@Updatedby", DbType.String, "System");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.String, playerID);

            if (playerImage.Length > 0)
                db.AddInParameter(dbCommand, "@PlayerImage", DbType.Binary, playerImage);            
           
            if(IDimage.Length > 0)
                db.AddInParameter(dbCommand, "@IDImage", DbType.Binary, IDimage);
            dbCommand.CommandTimeout = 120;
            try
            {
                result = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ImageToDatabase", "ImageUploadDAL", ex.Message);
            }
            return result;

        }
        public static byte[] getImagefromDatabase(long playerID,string imageType)
        {
            byte[] objArray = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_UC_X_Patronimages_Get");
            
            db.AddInParameter(dbCommand, "@PlayerId", DbType.String, playerID);
            db.AddInParameter(dbCommand, "@ImageType", DbType.String, imageType);

            try
            {

                using (IDataReader dbRead = db.ExecuteReader(dbCommand))
                {
                    if (dbRead.Read())
                    {
                        if (imageType == "P")
                            objArray = dbRead["PlayerImage"]!=System.DBNull.Value ? (byte[])dbRead["PlayerImage"] : null;
                        else
                            objArray = dbRead["IDImage"] != System.DBNull.Value ? (byte[])dbRead["IDImage"] : null;


                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getImagefromDatabase", "ImageUploadDAL", ex.Message);
            }
            return objArray;

        }

        #endregion
    }
}
