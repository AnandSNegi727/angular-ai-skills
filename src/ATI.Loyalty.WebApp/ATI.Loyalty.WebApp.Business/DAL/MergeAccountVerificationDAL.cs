using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data.SqlClient;
using BUSINESS.Interfaces;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IMergeAccountVerificationDAL" />
    public class MergeAccountVerificationDAL: IMergeAccountVerificationDAL
    {
        /// <summary>
        /// Gets the player details to merge.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetPlayerDetailsToMerge(long PlayerId)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_MergeDetails_Get");
            try
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerDetailsToMerge", "MergeAccountVerificationDAL", ex.Message);
            }
            return ds;
        }

        #region CheckStatusForMerge
        /// <summary>
        /// Checks the merge status.
        /// </summary>
        /// <param name="VictimId">The victim identifier.</param>
        /// <param name="SurvivorId">The survivor identifier.</param>
        /// <returns></returns>
        public long CheckMergeStatus(long VictimId, long SurvivorId)
        {

            long _returnvalue = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_CheckMergeStatus");

            db.AddInParameter(dbCommand, "@VictimPlayerID", DbType.Int64, VictimId);
            db.AddInParameter(dbCommand, "@PlayerSurvivorID", DbType.Int64, SurvivorId);
            SqlParameter _survivorId = new SqlParameter("@SurvivorPlayerID", 0);
            dbCommand.Parameters.Add(_survivorId);
            _survivorId.Direction = ParameterDirection.Output;

            try
            {
                db.ExecuteNonQuery(dbCommand);
                _returnvalue = Convert.ToInt64(dbCommand.Parameters["@SurvivorPlayerID"].Value);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckMergeStatus", "MergeAccountVerificationDAL", ex.Message);
            }

            return _returnvalue;
        }
        #endregion

        #region InsertMergeInquirySessionValues
        /// <summary>
        /// Inserts the merge session values.
        /// </summary>
        /// <param name="VictimId">The victim identifier.</param>
        /// <param name="SurvivorId">The survivor identifier.</param>
        /// <param name="strUserID">The string user identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public long InsertMergeSessionValues(long VictimId, long SurvivorId,string strUserID, long PropertyID)
        {
            long _returnvalue = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_MergeEnquiry_Insert");

            db.AddInParameter(dbCommand, "@VictimPlayerID", DbType.Int64, VictimId);
            db.AddInParameter(dbCommand, "@PlayerSurvivorID", DbType.Int64, SurvivorId);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, strUserID);
            db.AddInParameter(dbCommand, "@userDefaultPropertyID", DbType.Int64, PropertyID);
            //db.AddInParameter(dbCommand, "@Status", DbType.String, "O");
            //db.AddInParameter(dbCommand, "@Action", DbType.String, "I");
            SqlParameter _MergeEnquirySessionID = new SqlParameter("@MergeEnquirySessionID", 0);
            dbCommand.Parameters.Add(_MergeEnquirySessionID);
            _MergeEnquirySessionID.Direction = ParameterDirection.Output;

            try
            {
                db.ExecuteNonQuery(dbCommand);
                _returnvalue = Convert.ToInt64(dbCommand.Parameters["@MergeEnquirySessionID"].Value);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertMergeSessionValues", "MergeAccountVerificationDAL", ex.Message);
            }

            return _returnvalue;

        }
        #endregion
    }
}
