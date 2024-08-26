using ATI.Loyalty.Common.Authentication;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using OasisLoyalty.UniMergeService.Business.TransactionFactory;
using ATI.Loyalty.Shared.Interfaces;
using OasisLoyalty.UniMergeService.DAL;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System.Data.Common;
using System.Transactions;

namespace OasisLoyalty.UniMergeService.Business.TransactionSource
{
    /// <summary>
    /// Merge Transaction Source class to get Merge Transactions from UC_PL_MergeAction.
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.ITransactionSource" />
    public class MergeTransactionSource : ITransactionSource
    {
        #region Private variables
        private IUniMergeServiceDAL _uniMergeServiceDAL = null;
        private ILogger _logger = null;
        private IGenericTransactionFactory<MergeTransactionDetail> _transactionFactory = null;
        #endregion

        #region Private Constants
        private const string ACTION = "Action";
        private const string LONG_STATUS = "LongStatus";
        private const string MERGE_ACTION_ID = "MergeActionID";
        private const string MERGE_INQUIRY_SESSION_ID = "MergeEnquirySessionID";
        private const string OUTBOUND_TRANSACTION_ID = "OutboundTransactionID";
        private const string PROPERTY_ID = "PropertyID";
        private const string REASON_COMMENT = "ReasonComment";
        private const string SURVIVOR_PLAYER_ID = "SurvivorPlayerID";
        private const string VICTIM_PLAYER_ID = "VictimPlayerID";
        private const string TRANSACTION_DATE_TIME = "TransactionDateTime";
        private const string STATUS = "Status";
        private const string FOREIGN_ENROLLMENT_VALIDATION = "FEV";
        private const string PROPERTY_MERGE_VALIDATION = "PMV";
        private const string MASS_MERGE_ID = "MassMergeId";
        private const string STOP_CODE_VALIDATION = "SCV";
        private const string CREATED_BY = "CreatedBy";
        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="MergeTransactionSource"/> class.
        /// </summary>
        public MergeTransactionSource()
        {
            _uniMergeServiceDAL = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
            _logger = UnityContainer.Unity.Resolve<ILogger>();
            _transactionFactory = UnityContainer.Unity.Resolve<IGenericTransactionFactory<MergeTransactionDetail>>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the active transactions.
        /// </summary>
        /// <param name="playerMod">The player mod.</param>
        /// <param name="top">The top.</param>
        /// <returns></returns>
        public IEnumerable<ITransaction> GetActiveTransactions(int playerMod, int top)
        {
            List<ITransaction> transactions = new List<ITransaction>();
            try
            {
                IDataReader dataReader = null;
               // _logger.Info("Calling Active transaction start");

                //using (dataReader = _uniMergeServiceDAL.GetAllActiveTransactions(top, null, null, null, null, "Pending"))
                //{
                //    _logger.Info("Calling Active transaction end");
                //    if (dataReader != null)
                //    {
                //        while (dataReader.Read())
                //        {
                //            MergeTransactionDetail transaction = new MergeTransactionDetail();
                //            transaction.Action = DataParser.GetSafeString(dataReader, ACTION, string.Empty);
                //            transaction.LongStatus = DataParser.GetSafeString(dataReader, LONG_STATUS, string.Empty);
                //            transaction.MergeActionId = DataParser.GetSafeLong(dataReader, MERGE_ACTION_ID, 0);
                //            transaction.MergeEnquirySessionId = DataParser.GetSafeLong(dataReader, MERGE_INQUIRY_SESSION_ID, 0);
                //            transaction.OutboundTransactionId = DataParser.GetSafeLong(dataReader, OUTBOUND_TRANSACTION_ID, 0);
                //            transaction.PropertyId = Convert.ToInt32(DataParser.GetSafeLong(dataReader, PROPERTY_ID, 0));
                //            transaction.ReasonComment = DataParser.GetSafeString(dataReader, REASON_COMMENT, string.Empty);
                //            transaction.SurvivorPlayerId = DataParser.GetSafeLong(dataReader, SURVIVOR_PLAYER_ID, 0);
                //            transaction.VictimPlayerId = DataParser.GetSafeLong(dataReader, VICTIM_PLAYER_ID, 0);
                //            transaction.TransactionDateTime = GetSafeDateTimeOffset(dataReader, TRANSACTION_DATE_TIME, DateTimeOffset.Now);
                //            transaction.Status = DataParser.GetSafeString(dataReader, STATUS, string.Empty);
                //            transaction.MassMergeId = DataParser.GetSafeInt(dataReader, MASS_MERGE_ID, 0);
                //            transaction.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);


                //            transactions.Add(_transactionFactory.Generate(transaction));
                //        }

                //        dataReader.Close();
                //    }
                //}
                
                transactions = GetAllActiveTransactions1(top, null, null, null, null, "Pending");

                //Get Completed Foreign Enrollment Transactions.
                using (dataReader = _uniMergeServiceDAL.GetAllCompletedForeignEnrollmentTransactions(top))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            MergeTransactionDetail transaction = new MergeTransactionDetail();
                            transaction.Action = FOREIGN_ENROLLMENT_VALIDATION;
                            transaction.MergeEnquirySessionId = DataParser.GetSafeLong(dataReader, MERGE_INQUIRY_SESSION_ID, 0);
                            transaction.PropertyId = Convert.ToInt32(DataParser.GetSafeLong(dataReader, PROPERTY_ID, 0));
                            transaction.SurvivorPlayerId = DataParser.GetSafeLong(dataReader, SURVIVOR_PLAYER_ID, 0);
                            transaction.VictimPlayerId = DataParser.GetSafeLong(dataReader, VICTIM_PLAYER_ID, 0);

                            transactions.Add(_transactionFactory.Generate(transaction));
                        }

                        dataReader.Close();
                    }
                }

                //Get Completed Property Merge Transactions.
                using (dataReader = _uniMergeServiceDAL.GetAllCompletedPropertyMergeTransactions(top))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            MergeTransactionDetail transaction = new MergeTransactionDetail();
                            transaction.Action = PROPERTY_MERGE_VALIDATION;
                            transaction.MergeEnquirySessionId = DataParser.GetSafeLong(dataReader, MERGE_INQUIRY_SESSION_ID, 0);
                            transaction.SurvivorPlayerId = DataParser.GetSafeLong(dataReader, SURVIVOR_PLAYER_ID, 0);
                            transaction.VictimPlayerId = DataParser.GetSafeLong(dataReader, VICTIM_PLAYER_ID, 0);

                            transactions.Add(_transactionFactory.Generate(transaction));
                        }

                        dataReader.Close();
                    }
                }

                //Get Completed Send Stop Code Transactions.
                using (dataReader = _uniMergeServiceDAL.GetAllCompletedStopCodeTransactions(top))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            MergeTransactionDetail transaction = new MergeTransactionDetail();
                            transaction.Action = STOP_CODE_VALIDATION;
                            transaction.MergeEnquirySessionId = DataParser.GetSafeLong(dataReader, MERGE_INQUIRY_SESSION_ID, 0);
                            transaction.SurvivorPlayerId = DataParser.GetSafeLong(dataReader, SURVIVOR_PLAYER_ID, 0);
                            transaction.VictimPlayerId = DataParser.GetSafeLong(dataReader, VICTIM_PLAYER_ID, 0);
                            transaction.CreatedBy = DataParser.GetSafeString(dataReader, CREATED_BY, string.Empty);
                            transaction.MergeActionId = DataParser.GetSafeLong(dataReader, MERGE_ACTION_ID, 0);
                            transactions.Add(_transactionFactory.Generate(transaction));
                        }

                        dataReader.Close();
                    }
                }

                //Get Completed Property Unmerge Transaction
                using (dataReader = _uniMergeServiceDAL.GetAllCompletedPropertyUnMergeTransactions(top))//Property Unmerge Procedure
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            MergeTransactionDetail transaction = new MergeTransactionDetail();
                            transaction.Action = "PUV";
                            transaction.MergeEnquirySessionId = DataParser.GetSafeLong(dataReader, MERGE_INQUIRY_SESSION_ID, 0);
                            transaction.SurvivorPlayerId = DataParser.GetSafeLong(dataReader, SURVIVOR_PLAYER_ID, 0);
                            transaction.VictimPlayerId = DataParser.GetSafeLong(dataReader, VICTIM_PLAYER_ID, 0);
                            transactions.Add(_transactionFactory.Generate(transaction));
                        }

                        dataReader.Close();
                    }
                }
                //Update the status of completed Merge Enquiry Session
                _uniMergeServiceDAL.UpdateMergeEnquirySessionStatus();
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            return transactions;
        }

        public List<ITransaction> GetAllActiveTransactions1(int count, long? propertyID, char? action, long? mergeEnquirySessionID, long? mergeActionID, string status = null)
        {
            _logger.Info("Calling Active transaction start");
            IDataReader dataReader = null;
            var db = new SqlDatabase(ATI.Loyalty.Common.Container.Unity.Resolve<IRepositoryHelper>().DbConnectionString);
            List<ITransaction> transactions = new List<ITransaction>();
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_MergeAction_Get_test"))
                    {
                        if (mergeActionID != null)
                        {
                            db.AddInParameter(dbCommand, "@MergeActionID", DbType.Int64, mergeActionID);
                        }
                        db.AddInParameter(dbCommand, "@Top", DbType.Int64, count);
                        db.AddInParameter(dbCommand, "@Status", DbType.String, status);
                        db.AddInParameter(dbCommand, "@Action", DbType.AnsiStringFixedLength, action);
                        db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);

                        if (mergeEnquirySessionID != null)
                        {
                            db.AddInParameter(dbCommand, "@MergeEnquirySessionID", DbType.Int64, mergeEnquirySessionID);
                        }
                        dataReader = db.ExecuteReader(dbCommand);

                        if (dataReader != null)
                        {
                            while (dataReader.Read())
                            {
                                MergeTransactionDetail transaction = new MergeTransactionDetail();
                                transaction.Action = DataParser.GetSafeString(dataReader, ACTION, string.Empty);
                                transaction.LongStatus = DataParser.GetSafeString(dataReader, LONG_STATUS, string.Empty);
                                transaction.MergeActionId = DataParser.GetSafeLong(dataReader, MERGE_ACTION_ID, 0);
                                transaction.MergeEnquirySessionId = DataParser.GetSafeLong(dataReader, MERGE_INQUIRY_SESSION_ID, 0);
                                transaction.OutboundTransactionId = DataParser.GetSafeLong(dataReader, OUTBOUND_TRANSACTION_ID, 0);
                                transaction.PropertyId = Convert.ToInt32(DataParser.GetSafeLong(dataReader, PROPERTY_ID, 0));
                                transaction.ReasonComment = DataParser.GetSafeString(dataReader, REASON_COMMENT, string.Empty);
                                transaction.SurvivorPlayerId = DataParser.GetSafeLong(dataReader, SURVIVOR_PLAYER_ID, 0);
                                transaction.VictimPlayerId = DataParser.GetSafeLong(dataReader, VICTIM_PLAYER_ID, 0);
                                transaction.TransactionDateTime = GetSafeDateTimeOffset(dataReader, "TransactionDateTime", DateTimeOffset.Now);
                                transaction.Status = DataParser.GetSafeString(dataReader, STATUS, string.Empty);
                                transaction.MassMergeId = DataParser.GetSafeInt(dataReader, MASS_MERGE_ID, 0);
                                transaction.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                                transactions.Add(UnityContainer.Unity.Resolve<IGenericTransactionFactory<MergeTransactionDetail>>().Generate(transaction));
                            }

                            dataReader.Close();
                        }
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                //ErrorLog(GET_PLAYER_ADDRESS, UNIMERGE_MERGE_DAL, ex.ToString());
            }
            _logger.Info("Calling Active transaction end");
            return transactions;
        }

        /// <summary>
        /// Gets the safe date time offset.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="strField">The string field.</param>
        /// <param name="dtmDefaultValue">The DTM default value.</param>
        /// <returns></returns>
        private DateTimeOffset GetSafeDateTimeOffset(IDataReader reader, string strField, DateTimeOffset dtmDefaultValue)
        {
            if (((reader == null) || (strField == null)) || (strField.Length == 0))
            {
                return dtmDefaultValue;
            }
            try
            {
                DateTimeOffset.TryParse(Convert.ToString(reader[TRANSACTION_DATE_TIME]), out dtmDefaultValue);
            }
            catch (Exception ex)
            {
                _logger.Log(ex.ToString());
                return dtmDefaultValue;
            }

            return dtmDefaultValue;
        }
        #endregion
    }
}
