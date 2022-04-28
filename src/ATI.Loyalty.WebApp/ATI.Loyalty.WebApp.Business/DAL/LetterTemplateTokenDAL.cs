using System;
using System.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    /// <summary>
    /// LetterTemplateTokenDAL
    /// </summary>
    public class LetterTemplateTokenDAL
    {
        /// <summary>
        /// Gets the specified LetterTemplateToken.
        /// </summary>
        /// <returns>
        /// LetterTemplateToken
        /// </returns>
        public LetterTemplateToken GetLetterTemplateTokenByID(long ID)
        {
            LetterTemplateToken letterTemplateToken = default(LetterTemplateToken);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetLetterTemplateToken]");
                db.AddInParameter(dbCommand, "@LetterTemplateTokenID", DbType.Int64, ID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        letterTemplateToken = new LetterTemplateToken();
                        letterTemplateToken.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                        letterTemplateToken.Token = DataParser.GetSafeString(dataReader, "Token", string.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLetterTemplateTokenByID", "LetterTemplateTokenDAL", ex.Message);
            }
            return letterTemplateToken;
        }

        /// <summary>
        /// Inserts the specified LetterTemplateToken.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long InsertLetterTemplateToken(LetterTemplateToken letterTemplateToken)
        {
            long letterTemplateTokenID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertLetterTemplateToken]");
                PopulateCommandParams(letterTemplateToken, db, dbCommand);
                letterTemplateTokenID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertLetterTemplateToken", "LetterTemplateTokenDAL", ex.Message);
            }
            return letterTemplateTokenID;
        }

        /// <summary>
        /// Updates the specified LetterTemplateToken.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateLetterTemplateToken(LetterTemplateToken letterTemplateToken)
        {
            long letterTemplateTokenID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateLetterTemplateToken]");
                PopulateCommandParams(letterTemplateToken, db, dbCommand);
                letterTemplateTokenID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateLetterTemplateToken", "LetterTemplateTokenDAL", ex.Message);
            }
            return letterTemplateTokenID;
        }

        private void PopulateCommandParams(LetterTemplateToken letterTemplateToken, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, letterTemplateToken.ID);
            db.AddInParameter(dbCommand, "@Token", DbType.String, letterTemplateToken.Token);
        }
    }
}
