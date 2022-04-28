using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data.SqlClient;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IMergeAccountEntryDAL" />
    public class MergeAccountEntryDAL: IMergeAccountEntryDAL
    {
        #region GET

        /// <summary>
        /// Function to return the PlayerIDinfo for existance
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        /// bool
        /// </returns>
        public long GetMergePlayerInfo(string PlayerID)
        {
            long _returnvalue = 0;
            DataSet dsMergeplayerInfo = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.[USP_UC_PL_Player_Exists]");
            
            db.AddInParameter(dbCommand, "@PlayerID", DbType.String, PlayerID);
            SqlParameter _playerexists = new SqlParameter("@PlayerExistance", 0);
            dbCommand.Parameters.Add(_playerexists);
            _playerexists.Direction = ParameterDirection.Output;
            
            try
            {
               db.ExecuteNonQuery(dbCommand);
               _returnvalue = Convert.ToInt32(dbCommand.Parameters["@PlayerExistance"].Value);
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMergePlayerInfo", "MergeAccountEntryDAL", ex.Message);
            }

            return _returnvalue;      

        }

        #endregion

        #region GET MERGE SESSION INFO
        /// <summary>
        /// Gets the merge session information.
        /// </summary>
        /// <param name="UserID">The user identifier.</param>
        /// <returns></returns>
        public DataSet GetMergeSessionInfo(string UserID)
        {
            DataSet dsMergeplayerInfo = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.[UC_PL_MergeEnquirySession_Active_Get]");

            db.AddInParameter(dbCommand, "@UserID", DbType.String, UserID);
            try
            {
               dsMergeplayerInfo= db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMergeSessionInfo", "MergeAccountEntryDAL", ex.Message);
            }

            return dsMergeplayerInfo;      
        }

        /// <summary>
        /// Gets the merge session information.
        /// </summary>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="VictimUID">The victim uid.</param>
        /// <param name="SurvivorUID">The survivor uid.</param>
        /// <returns></returns>
        public DataSet GetMergeSessionInfo(string UserID, string VictimUID, string SurvivorUID)
        {
            DataSet dsMergeplayerInfo = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.[UC_PL_MergeEnquirySession_Active_Get]");

            db.AddInParameter(dbCommand, "@UserID", DbType.String, UserID);
            db.AddInParameter(dbCommand, "@VictimUID", DbType.String, VictimUID);
            db.AddInParameter(dbCommand, "@SurvivorUID", DbType.String, SurvivorUID);
            try
            {
                dsMergeplayerInfo = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMergeSessionInfo", "MergeAccountEntryDAL", ex.Message);
            }

            return dsMergeplayerInfo;
        }

        /// <summary>
        /// Gets the playe univers identifier merge information.
        /// </summary>
        /// <param name="ln_PlayerId">The ln player identifier.</param>
        /// <returns></returns>
        public string GetPlayeUniversID_MergeInfo(long ln_PlayerId)
        {
            DataSet dsMergeplayerInfo = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.[usp_UC_PL_Player_GetByKey]");
            string str_universalPlayerId = "";
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, ln_PlayerId);
            try
            {
                dsMergeplayerInfo = db.ExecuteDataSet(dbCommand);
                if (dsMergeplayerInfo.Tables.Count > 0)
                {
                    if (dsMergeplayerInfo.Tables[0].Rows.Count > 0)
                    {
                        foreach(DataRow dr in dsMergeplayerInfo.Tables[0].Rows)
                        {
                            str_universalPlayerId = Convert.ToString(dr["UniversalPlayerID"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayeUniversID_MergeInfo", "MergeAccountEntryDAL", ex.Message);
            }

            return str_universalPlayerId;
        }
        #endregion

        /// <summary>
        /// Mergers the player prperty validate.
        /// </summary>
        /// <param name="victim">The victim.</param>
        /// <param name="survivor">The survivor.</param>
        /// <param name="PropertyList">The property list.</param>
        /// <returns></returns>
        public bool MergerPlayerPrpertyValidate(long victim, long survivor, string PropertyList)
        {            
            DataSet dsValidatePlayers = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_MERGEPLAYERPROPERTY_VALIDATE");

            db.AddInParameter(dbCommand, "@Victim", DbType.Int64, victim);
            db.AddInParameter(dbCommand, "@Survivor", DbType.Int64, survivor);
            db.AddInParameter(dbCommand, "@PropertyList", DbType.String, PropertyList);
            try
            {
                dsValidatePlayers = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMergeSessionInfo", "MergeAccountEntryDAL", ex.Message);
            }
           return Convert.ToBoolean(dsValidatePlayers.Tables[0].Rows[0][0]);
            //return flag;

        }

       
    }
}
