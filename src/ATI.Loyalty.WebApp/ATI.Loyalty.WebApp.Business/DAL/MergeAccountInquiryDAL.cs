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
    /// <seealso cref="BUSINESS.Interfaces.IMergeAccountInquiryDAL" />
    public class MergeAccountInquiryDAL: IMergeAccountInquiryDAL
    {
        #region getInquiryStatus
        /// <summary>
        /// Gets the inquiry status.
        /// </summary>
        /// <param name="_PropertyList">The property list.</param>
        /// <param name="_enquirySessionID">The enquiry session identifier.</param>
        /// <param name="_action">The action.</param>
        /// <returns></returns>
        public DataSet GetInquiryStatus(string _PropertyList, long _enquirySessionID, string _action)
        {
            DataSet dsInquiryStatus = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("UC_PL_MergeAction_CheckStatusInquiryMergeRecords");
            db.AddInParameter(dbCommand, "@PropertyList", DbType.String, _PropertyList);
            db.AddInParameter(dbCommand, "@MergeEnquirySessionId", DbType.Int64, _enquirySessionID);
            db.AddInParameter(dbCommand, "@Action", DbType.String, _action);

            try
            {
                dsInquiryStatus = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetInquiryStatus", "MergeAccountInquiryDAL", ex.Message);
            }

            return dsInquiryStatus;

        }
        #endregion

        #region InsertInquiryRecords
        /// <summary>
        /// Inserts the merge inquiry action.
        /// </summary>
        /// <param name="_MergeEnquirySessionID">The merge enquiry session identifier.</param>
        /// <param name="_PropertyID">The property identifier.</param>
        /// <param name="_Action">The action.</param>
        /// <param name="_status">The status.</param>
        /// <param name="_VictimPlayerID">The victim player identifier.</param>
        /// <param name="_VictimStatus">The victim status.</param>
        /// <param name="_SurvivorPlayerID">The survivor player identifier.</param>
        /// <param name="_SurvivorStatus">The survivor status.</param>
        public void InsertMergeInquiryAction(long _MergeEnquirySessionID, long _PropertyID, char _Action, char _status, long _VictimPlayerID, char _VictimStatus, long _SurvivorPlayerID, char _SurvivorStatus)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.UC_PL_MergeAction_InsertInquiryMergeRecords");
            db.AddInParameter(dbCommand, "@MergeEnquirySessionID", DbType.Int64, _MergeEnquirySessionID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, _PropertyID);
            db.AddInParameter(dbCommand, "@Action", DbType.String, _Action);
            db.AddInParameter(dbCommand, "@Status", DbType.String, _status);
            db.AddInParameter(dbCommand, "@VictimPlayerID", DbType.Int64, _VictimPlayerID);
            db.AddInParameter(dbCommand, "@VictimStatus", DbType.String, _VictimStatus);
            //db.AddInParameter(dbCommand, "@VictimReasonComment", DbType.String, _VictimReasonComment);
            db.AddInParameter(dbCommand, "@SurvivorPlayerID", DbType.Int64, _SurvivorPlayerID);
            db.AddInParameter(dbCommand, "@SurvivorStatus", DbType.String, _SurvivorStatus);
            //db.AddInParameter(dbCommand, "@SurvivorReasonComment", DbType.String, _SurvivorReasonComment);
            //db.AddInParameter(dbCommand, "@TransactionType", DbType.AnsiString, _TransactionType);            
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertMergeInquiryAction", "MergeAccountInquiryDAL", ex.Message);
            }

            
        }

        #endregion

        #region EXECUTE UNIVERSAL MERGE
        /// <summary>
        /// Executes the merge universe.
        /// </summary>
        /// <param name="_MergeEnquirySessionID">The merge enquiry session identifier.</param>
        /// <param name="_VictimPlayerID">The victim player identifier.</param>
        /// <param name="_SurvivorPlayerID">The survivor player identifier.</param>
        public void executeMergeUniverse(long _MergeEnquirySessionID, long _VictimPlayerID, long _SurvivorPlayerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.UC_PL_MergeAction_MergeUniverse");
            db.AddInParameter(dbCommand, "@MergeEnquirySessionID", DbType.Int64, _MergeEnquirySessionID);
            db.AddInParameter(dbCommand, "@VictimPlayerID", DbType.Int64, _VictimPlayerID);
            db.AddInParameter(dbCommand, "@SurvivorPlayerID", DbType.Int64, _SurvivorPlayerID);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertMergeInquiryAction", "MergeAccountInquiryDAL", ex.Message);
            }
        }
        #endregion

        /// <summary>
        /// Determines whether [is player merge victim] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player merge victim] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerMergeVictim(long PlayerID)
        {
            bool isVictim = false;

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_Player_IsVictim");
            
            try
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);

                isVictim = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
                //bool.TryParse((string)db.ExecuteScalar(dbCommand), out isVictim);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("dbo.USP_UC_Player_IsVictim", "MergeAccountInquiryDAL", ex.Message);
                return false;
            }

            return isVictim;
        }
    }

    
}
