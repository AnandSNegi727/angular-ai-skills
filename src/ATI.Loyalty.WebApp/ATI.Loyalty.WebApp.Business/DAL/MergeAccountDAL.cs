using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.HALo.WebApp.Utitlity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IMergeAccountDAL" />
    public class MergeAccountDAL: IMergeAccountDAL
    {
        /// <summary>
        /// Gets the property to merge.
        /// </summary>
        /// <param name="l_VictimId">The l victim identifier.</param>
        /// <param name="l_SurvivorId">The l survivor identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyToMerge(long l_VictimId,long l_SurvivorId)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_PropertyMerge_Get");
            if (l_VictimId != 0)
            {
                db.AddInParameter(dbCommand, "@VictimPlayerID", DbType.Int64, l_VictimId);
            }
            if (l_SurvivorId != 0)
            {
                db.AddInParameter(dbCommand, "@SurvivorPlayerID", DbType.Int64, l_SurvivorId);
            }
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyToMerge", "MergeAccountDAL", ex.Message);
            }

            return dsProperty;

        }

        #region getmergeStatus
        /// <summary>
        /// Gets the merge status.
        /// </summary>
        /// <param name="_PropertyList">The property list.</param>
        /// <param name="_enquirySessionID">The enquiry session identifier.</param>
        /// <returns></returns>
        public DataSet GetMergeStatus(string _PropertyList, long _enquirySessionID)
        {
            DataSet dsMergeStatus = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("UC_PL_MergeAction_CheckStatusInquiryMergeRecords");


            db.AddInParameter(dbCommand, "@PropertyList", DbType.String, _PropertyList);
            db.AddInParameter(dbCommand, "@MergeEnquirySessionId", DbType.Int64, _enquirySessionID);
            //db.AddInParameter(dbCommand, "@Action", DbType.String, _action);

            try
            {
                dsMergeStatus = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMergeStatus", "MergeAccountDAL", ex.Message);
            }

            return dsMergeStatus;

        }
        #endregion

        #region InsertMergeRecords
        /// <summary>
        /// Inserts the merge action.
        /// </summary>
        /// <param name="_MergeEnquirySessionID">The merge enquiry session identifier.</param>
        /// <param name="_PropertyID">The property identifier.</param>
        /// <param name="_Action">The action.</param>
        /// <param name="_status">The status.</param>
        /// <param name="_VictimPlayerID">The victim player identifier.</param>
        /// <param name="_VictimStatus">The victim status.</param>
        /// <param name="_SurvivorPlayerID">The survivor player identifier.</param>
        /// <param name="_SurvivorStatus">The survivor status.</param>
        public void InsertMergeAction(long _MergeEnquirySessionID, long _PropertyID, char _Action, char _status, long _VictimPlayerID, char _VictimStatus, long _SurvivorPlayerID, char _SurvivorStatus)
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
            ////db.AddInParameter(dbCommand, "@VictimReasonComment", DbType.String, _VictimReasonComment);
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
                ErrorLoggerDAL.ErrorLog("InsertMergeInquiryAction", "MergeAccountDAL", ex.Message);
            }

            
        }

        #endregion

        /// <summary>
        /// Gets the universal property identifier.
        /// </summary>
        /// <returns></returns>
        public long GetUniversalPropertyId()
        {
            long retValue = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Host_GetFirst");
            db.AddInParameter(dbCommand, "@IsUniverse", DbType.Boolean, true);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        retValue = DataParser.GetSafeLong(dataReader, "PropertyId", 0);
                    }
                    else
                    {
                        retValue = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUniversalPropertyId", "MergeAccountDAL", ex.Message);
            }
            return retValue;

        }
    }
}
