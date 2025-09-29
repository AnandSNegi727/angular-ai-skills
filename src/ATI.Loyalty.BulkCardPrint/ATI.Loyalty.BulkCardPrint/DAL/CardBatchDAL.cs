using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Transactions;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Enrollment;
using BulkCardPrint.Common;
using BulkCardPrint.Entities;
using Microsoft.Practices.EnterpriseLibrary.Data;
using static BulkCardPrint.Entities.PlayerInfo;

namespace BulkCardPrint.DAL
{
    class CardBatchDAL
    {
        private const string BULK_CARD_PRINT = "BulkCardPrint";
        private const string USP_UC_PL_CARD_PRINT_ACTIVITY = "dbo.usp_UC_PL_Card_Print_Activity"; 
        private const string USP_UC_PL_CARDPRINTINFO_GETTRACKINFO = "dbo.usp_UC_PL_CardPrintInfo_GetTrackInfo"; 
        private const string CARD_PRINT_ACITVITY_LOG = "CardPrintAcitvityLog";
        private const string CARD_BATCH_DAL = "CardBatchDAL";
        public static string GetLocalIPAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return ip.ToString().Length > 10 ? ip.ToString().Substring(ip.ToString().Length - 10) : ip.ToString();
                    }
                }
            }
            catch { }
            return string.Empty;
        }

        /// <summary>
        /// Requests the customer enroll.
        /// </summary>
        /// <param name="printBatch">The print batch.</param>
        /// <returns></returns>
        /// <exception cref="System.Exception">Temporary enrollment type not available</exception>
        public static BulkCardPrintResponse RequestCustomerEnroll(PrintBatch printBatch)
        {
            BulkCardPrintResponse response = new BulkCardPrintResponse();

            string connectionString = ConfigurationManager.ConnectionStrings["LoyaltyDB"].ConnectionString;

            //Get Account Degit Conversion config detail
            bool isAccountDigitConversionEnabled = false;
            string accountDigitConversionConfigValue = ConfigDAL.GetConfigValue("ACCOUNT_DIGIT_CONVERSION");
            if (!string.IsNullOrEmpty(accountDigitConversionConfigValue))
                isAccountDigitConversionEnabled = accountDigitConversionConfigValue == "Y" ? true : false;
            

            IPlayerEnrollment playerEnroll = new EnrollFactory().CreateInstance(false, string.Empty, connectionString);
            EnrollRequest request = new EnrollRequest();
            request.CreatedBy = App.CurrentUserId.Length > 10 ? App.CurrentUserId.Substring(App.CurrentUserId.Length - 10) : App.CurrentUserId;
            request.DOB = (DateTime)printBatch.ConfigInfo.DOB;
            request.EnrollmentTypeId = getEnrollmentType().ToString();
            request.FirstName = printBatch.ConfigInfo.FirstName;
            request.Gender = "M";
            request.LastName = printBatch.ConfigInfo.LastName;
            request.PropertyId = printBatch.PropertyId;
            request.IsAccountDigitConversionEnabled = isAccountDigitConversionEnabled;
            request.SourcePropertyID = printBatch.PropertyId;

            try
            {
                if (string.IsNullOrEmpty(request.EnrollmentTypeId) || request.EnrollmentTypeId == "0")
                    throw new Exception("Temporary enrollment type not available");

                EnrollResponse resp = playerEnroll.EnrollPlayer(request);
                if (resp.ResultCode == ResultCode.Success)
                {
                    printBatch.PlayerId = resp.PlayerId;

                    response.PlayerId = resp.PlayerId;
                    response.UniversalPlayerId = resp.UniversalPlayerID;

                    if (response.UniversalPlayerId != null && response.UniversalPlayerId.Length < 9)
                    {
                        response.UniversalPlayerId = response.UniversalPlayerId.PadLeft(9, '0');
                    }
                    if (App.IsMaxCardEnabled)
                    {
                        var playerBLL = new PlayerBLL();
                        playerBLL.GenerateNewOCR(resp.PlayerId);
                    }
                    string HexValue = ATI.Loyalty.Common.Shared.Utilities.EncryptionUtil.Encrypt(response.UniversalPlayerId, App.ConfigValues.EncryptionKey);
                    UpdatePlayerHex(response.PlayerId, HexValue);
                    InsertAddress(printBatch, resp.PlayerId);
                }
                var dsCardTrackData = GetCardTrackData(printBatch.PropertyId, printBatch.PlayerId);
                if (dsCardTrackData != null && dsCardTrackData.Tables[0].Rows.Count > 0)
                {
                    response.Track1Number = Convert.ToString(dsCardTrackData.Tables[0].Rows[0]["Track1"]);
                    response.Track2Number = Convert.ToString(dsCardTrackData.Tables[0].Rows[0]["Track2"]);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.Message);
                response = null;
            }
            return response;
        }

        public static long FetchEnrollmentPropertyID(long EnrollmentPropertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(Constants.LoyaltyDb);
            var dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CheckAltSpyEnrollment_Get");
            long borrowProperty = EnrollmentPropertyId;
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, EnrollmentPropertyId);
            db.AddOutParameter(dbCommand, "@Result", DbType.Int64, 4);
            try
            {
                borrowProperty = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.Message);
            }
            return borrowProperty;
        }

        /// <summary>
        /// Updates the player hexadecimal.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="hexValue">The hexadecimal value.</param>
        public static void UpdatePlayerHex(long playerId, string hexValue)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Player_Update_Hex");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@HexValue", DbType.String, hexValue);
            }

            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.UpdatePlayerHex", ex.Message);
            }
        }

         /// <summary>
        /// Updates the player enrollment property identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="EnrollmentPropertyId">The enrollment property identifier.</param>
        public static void UpdatePlayerEnrollmentPropertyId(long playerId, long EnrollmentPropertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_EnrollmentPropertyID_Update");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@EnrollmentPropertyID", DbType.Int64, EnrollmentPropertyId);
                db.AddOutParameter(dbCommand, "@ModifiedPlayerId", DbType.Int64, 0);
            }
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.ToString());
            }
        }

        public static Dictionary<string, string> GetCardPrintTemplates()
        {
            Dictionary<string, string> result = new Dictionary<string, string>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_CardPrintFormats_Get");

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    string formatName = null, format = null;

                    while (dataReader.Read())
                    {
                        formatName = DataParser.GetSafeString(dataReader, "FormatName", "");
                        format = DataParser.GetSafeString(dataReader, "CardFormat", "");
                        result.Add(formatName, format);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.Message);
                return null;
            }

            return result;
        }

        public static bool CreateCardBatchRun(CardBatchRun cardBatchRun)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_CardBatchRuns_Insert");

            try
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.String, cardBatchRun.PropertyId);
                db.AddInParameter(dbCommand, "@CardCount", DbType.Int32, cardBatchRun.CardCount);
                db.AddInParameter(dbCommand, "@CardsPrinted", DbType.Int32, cardBatchRun.CardsPrinted);
                db.AddInParameter(dbCommand, "@LastCardIDPrinted", DbType.Int32, cardBatchRun.LastCardIdPrinted);
                db.AddInParameter(dbCommand, "@LastCardIDInRun", DbType.Int32, cardBatchRun.LastCardIdInRun);
                db.AddInParameter(dbCommand, "@Status", DbType.String, cardBatchRun.Status);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, App.CurrentUserId);
                db.AddInParameter(dbCommand, "@TierID", DbType.Int64, cardBatchRun.TierId);
                db.AddInParameter(dbCommand, "@EmbosserID", DbType.Int64, cardBatchRun.EmbosserId);
                db.AddInParameter(dbCommand, "@SpoolCount", DbType.Int32, cardBatchRun.SpoolCount);
                db.AddInParameter(dbCommand, "@BatchName", DbType.String, cardBatchRun.BatchName);
                db.AddInParameter(dbCommand, "@TempFirstName", DbType.String, cardBatchRun.TempFirstName);
                db.AddInParameter(dbCommand, "@TempLastName", DbType.String, cardBatchRun.TempLastName);
                db.AddInParameter(dbCommand, "@TempAddress", DbType.String, cardBatchRun.TempAddress);
                db.AddInParameter(dbCommand, "@TempCity", DbType.String, cardBatchRun.TempCity);
                db.AddInParameter(dbCommand, "@TempState", DbType.Int64, cardBatchRun.TempState);
                db.AddInParameter(dbCommand, "@TempZipCode", DbType.String, cardBatchRun.TempZipCode);
                db.AddInParameter(dbCommand, "@TempDOB", DbType.Date, cardBatchRun.TempDOB);

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        cardBatchRun.CardBatchRunId = DataParser.GetSafeLong(dataReader, "Result", 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.Message);
                return false;
            }

            return true;
        }

        public static bool UpdateCardBatchRunStatus(long runID, string status)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_CardBatchRuns_Update");

            try
            {
                db.AddInParameter(dbCommand, "@CardBatchRunID", DbType.Int64, runID);
                db.AddInParameter(dbCommand, "@Status", DbType.String, status);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, App.CurrentUserId);

                if (db.ExecuteNonQuery(dbCommand) == 0) //Rows Modified
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.Message);
                return false;
            }

            return false;
        }

        public static CardBatchRun GetCardBatchRun(long? cardBatchRunID)
        {
            return null;
        }

        public static bool CreateCardBatch(CardBatch cardBatch)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_CardBatch_Insert");

            try
            {
                db.AddInParameter(dbCommand, "@RunID", DbType.Int64, cardBatch.CardBatchRunID);
                db.AddInParameter(dbCommand, "@CardCount", DbType.Int32, cardBatch.CardCount);
                db.AddInParameter(dbCommand, "@CardsPrinted", DbType.Int32, cardBatch.CardsPrinted);
                db.AddInParameter(dbCommand, "@PrinterName", DbType.String, cardBatch.PrinterName);
                db.AddInParameter(dbCommand, "@Status", DbType.String, cardBatch.Status);
                db.AddInParameter(dbCommand, "@Reprint", DbType.Boolean, cardBatch.Reprint);
                db.AddInParameter(dbCommand, "@ReprintOfBatch", DbType.Int64, 0);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, App.CurrentUserId);

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        cardBatch.CardBatchID = DataParser.GetSafeLong(dataReader, "Result", 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.Message);
                return false;
            }

            return true;
        }

        public static bool UpdateCardBatch(long cardBatchId, long cardsPrinted, string status)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_CardBatch_Update");

            try
            {
                db.AddInParameter(dbCommand, "@CardBatchID", DbType.Int64, cardBatchId);
                db.AddInParameter(dbCommand, "@CardsPrinted", DbType.Int32, cardsPrinted);
                db.AddInParameter(dbCommand, "@Status", DbType.String, status);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, App.CurrentUserId);

                if (db.ExecuteNonQuery(dbCommand) == 0) //Rows Modified
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.Message);
                return false;
            }

            return false;
        }

        public static CardBatch GetMostRecentCardBatchForRun(long cardBatchRunId)
        {
            return null;
        }

        /// <summary>
        /// Populate History Tab & Search 
        /// </summary>
        /// <param name="cardBatchRun"></param>
        /// <returns></returns>
        public static List<CardBatchRun> ListCardBatchesForRun(SearchBatch cardBatchRun)
        {
            var objReturnList = new List<CardBatchRun>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_CardBatchRuns_Get");

            try
            {
                if (cardBatchRun.BatchId != string.Empty)
                    db.AddInParameter(dbCommand, "@RunID", DbType.String, cardBatchRun.BatchId);

                if (cardBatchRun.PropertyId > 0)
                    db.AddInParameter(dbCommand, "@PropertyID", DbType.String, cardBatchRun.PropertyId);

                if (cardBatchRun.IssuedBy != string.Empty)
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, cardBatchRun.IssuedBy);

                if (cardBatchRun.BatchName != string.Empty)
                    db.AddInParameter(dbCommand, "@BatchName", DbType.String, cardBatchRun.BatchName);

                if (cardBatchRun.DateFrom != null)
                    db.AddInParameter(dbCommand, "@DateFrom", DbType.DateTime, cardBatchRun.DateFrom);

                if (cardBatchRun.DateTo != null)
                    db.AddInParameter(dbCommand, "@DateTo", DbType.DateTime, cardBatchRun.DateTo);

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var objListItem = new CardBatchRun
                        {
                            CardBatchRunId = DataParser.GetSafeLong(dataReader, "RunID", 0),
                            PropertyId = DataParser.GetSafeLong(dataReader, "PropertyID", 0),
                            PropertyName = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty),
                            CardCount = DataParser.GetSafeInt(dataReader, "CardCount", 0),
                            CardsPrinted = DataParser.GetSafeInt(dataReader, "CardsPrinted", 0),
                            LastCardIdPrinted = DataParser.GetSafeInt(dataReader, "LastCardIDPrinted", 0),
                            LastCardIdInRun = DataParser.GetSafeInt(dataReader, "LastCardIDInRun", 0),
                            Status = DataParser.GetSafeString(dataReader, "Status", string.Empty),
                            UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now),
                            CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.Now),
                            TierId = DataParser.GetSafeLong(dataReader, "TierID", 0),
                            EmbosserId = DataParser.GetSafeLong(dataReader, "EmbosserID", 0),
                            SpoolCount = DataParser.GetSafeInt(dataReader, "SpoolCount", 0),
                            BatchName = DataParser.GetSafeString(dataReader, "BatchName", string.Empty),
                            TempFirstName = DataParser.GetSafeString(dataReader, "TempFirstName", string.Empty),
                            TempLastName = DataParser.GetSafeString(dataReader, "TempLastName", string.Empty),
                            TempCity = DataParser.GetSafeString(dataReader, "TempCity", string.Empty),
                            TempState = DataParser.GetSafeString(dataReader, "TempState", string.Empty),
                            TempZipCode = DataParser.GetSafeString(dataReader, "TempZipCode", string.Empty),
                            TempDOB = DataParser.GetSafeDateTime(dataReader, "TempDOB", DateTime.Now).Date,
                            TempAddress = DataParser.GetSafeString(dataReader, "TempAddress", string.Empty)
                        };
                        objReturnList.Add(objListItem);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.Message);
            }
            return objReturnList;
        }

        public static bool CardPrinted(long batchId, string universalPlayerId, bool isReprint, bool isReissue, long? originalCardPrintId, long playerId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_CardPrint_Insert");

            try
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerId);
                db.AddInParameter(dbCommand, "@CreateBatchID", DbType.Int64, batchId);
                db.AddInParameter(dbCommand, "@LastPrintBatchID", DbType.Int64, batchId);
                db.AddInParameter(dbCommand, "@IsReprint", DbType.Boolean, isReprint);
                db.AddInParameter(dbCommand, "@isReissue", DbType.Boolean, isReissue);
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@OriginalCardPrintID", DbType.Int64, originalCardPrintId);

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        DataParser.GetSafeLong(dataReader, "Result", 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.Message);
                return false;
            }

            return true;
        }

        public static List<CardPrint> ListCardsPrintedForBatch(long cardBatchRunId)
        {
            var objReturnList = new List<CardPrint>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_CardPrint_Get");

            try
            {
                if (cardBatchRunId > 0)
                    db.AddInParameter(dbCommand, "@cardBatchRunId", DbType.Int64, cardBatchRunId);

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var objListItem = new CardPrint
                        {
                            CardBatchRunId = DataParser.GetSafeLong(dataReader, "RunId", 0),
                            CardPrintId = DataParser.GetSafeLong(dataReader, "CardPrintID", 0),
                            PlayerId = DataParser.GetSafeLong(dataReader, "PlayerID", 0),
                            PropertyId = DataParser.GetSafeLong(dataReader, "PropertyID", 0),
                            PropertyName = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.Now),
                            PrintQty = DataParser.GetSafeInt(dataReader, "PrintQty", 0),
                            CardBatchId = DataParser.GetSafeLong(dataReader, "CardBatchId", 0),
                            BatchName = DataParser.GetSafeString(dataReader, "BatchName", string.Empty),
                            LastPrintDate = DataParser.GetSafeDateTime(dataReader, "LastPrintDate", DateTime.Now),
                            LastPrintBatchId = DataParser.GetSafeLong(dataReader, "LastPrintBatchId", 0),
                            IsReprint = DataParser.GetSafeBool(dataReader, "IsReprint", false),
                            IsReissue = DataParser.GetSafeBool(dataReader, "IsReissue", false),
                            OriginalCardPrintId = DataParser.GetSafeLong(dataReader, "OriginalCardPrintId", 0),
                            IssuedUniversalPlayerId =
                                DataParser.GetSafeString(dataReader, "IssuedUniversalPlayerId", string.Empty),
                            CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty)
                        };
                        objReturnList.Add(objListItem);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.CardBatchDAL", ex.Message);
            }
            return objReturnList;
        }

        public static DataSet GetCardTrackData(long propertyId, long playerId, bool isReissue = false)
        {
            DataSet dsResult = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_CARDPRINTINFO_GETTRACKINFO);
            try
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@IsReissue", DbType.Boolean, isReissue);
                db.AddInParameter(dbCommand, "@IsEnableMaxCard", DbType.Boolean, App.IsMaxCardEnabled);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, App.CurrentUserId);
                dsResult = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, BULK_CARD_PRINT, ex.ToString());
            }
            return dsResult;
        }

        public static List<PlayerInfo> getPlayerInfo(string str_UniversalPlayerID)
        {
            List<PlayerInfo> lstObjPlayerInfo = new List<PlayerInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Player_Get");
            if (str_UniversalPlayerID != "")
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint", ex.Message);
            }

            return lstObjPlayerInfo;
        }
        private static List<PlayerInfo> ReadPlayerInfo(IDataReader dataReader)
        {
            List<PlayerInfo> lstPlayerInfo = new List<PlayerInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        PlayerInfo objPlayerInfo = new PlayerInfo();
                        objPlayerInfo.PlayerProfileId = DataParser.GetSafeLong(dataReader, "PlayerID", 0);
                        objPlayerInfo.IdentificationValue = DataParser.GetSafeString(dataReader, "UniversalPlayerID", string.Empty);
                        objPlayerInfo.FIRSTNAME = DataParser.GetSafeString(dataReader, "FirstName", string.Empty);
                        objPlayerInfo.MIDDLENAME = DataParser.GetSafeString(dataReader, "FullName", string.Empty);
                        objPlayerInfo.LASTNAME = DataParser.GetSafeString(dataReader, "LastName", string.Empty);
                        objPlayerInfo.DisplayName = DataParser.GetSafeString(dataReader, "LastName", string.Empty);
                        objPlayerInfo.JoinDate = DataParser.GetSafeDateTime(dataReader, "MemberSince", DateTime.MinValue);
                        objPlayerInfo.IsPlayerMerged = DataParser.GetSafeBool(dataReader, "IsMergedPayer", false);
                        objPlayerInfo.SurvivorPlayerId = DataParser.GetSafeString(dataReader, "SurvivorPlayerId", string.Empty);
                        objPlayerInfo.IsDiscreet = DataParser.GetSafeBool(dataReader, "IsDiscreet", false);
                        objPlayerInfo.HasCredit = DataParser.GetSafeBool(dataReader, "Credit", false);
                        objPlayerInfo.TierName = DataParser.GetSafeString(dataReader, "TierName", string.Empty);
                        objPlayerInfo.ExpirationDate = DataParser.GetSafeDateTime(dataReader, "ExpirationDate", DateTime.MinValue);
                        objPlayerInfo.EnrollmentPropertyId = DataParser.GetSafeLong(dataReader, "EnrollmentPropertyID", 0);
                        lstPlayerInfo.Add(objPlayerInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerInfo", "BulkCardPrint", ex.Message);
            }
            return lstPlayerInfo;
        }

        public static long getEnrollmentType()
        {
            long enrollmentTypeId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_EnrollmentType_GetTemporary");
            
            try
            {
                enrollmentTypeId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint", ex.Message);
            }

            return enrollmentTypeId;
        }

        public static long InsertAddress(PrintBatch printBatch, long playerId)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, GetAddressType(printBatch.PropertyId));
            db.AddInParameter(dbCommand, "@Address1", DbType.String, printBatch.ConfigInfo.Address);
            db.AddInParameter(dbCommand, "@City", DbType.String, printBatch.ConfigInfo.City);
            db.AddInParameter(dbCommand, "@StateCodeID", DbType.String, printBatch.ConfigInfo.State);
            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, printBatch.ConfigInfo.ZipCode);
            //db.AddInParameter(dbCommand, "@CountryCodeID", DbType.String, address.CountryCodeID);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, false);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, App.CurrentUserId);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@BadAddress", DbType.Boolean, false);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@IsTemporary", DbType.String, false);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, printBatch.PropertyId);
            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "EnrollmentDAL", ex.Message);
            }
            return addressId;
        }

        public static long? GetAddressType(long? propertyId = null)
        {
            long? addressTypeId = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            var dbCommand = db.GetStoredProcCommand("usp_UC_X_AddressType_GetAll_ByPropertyID");

            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                    addressTypeId = Convert.ToInt64(ds.Tables[0].Rows[0]["AddressTypeId"]);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "EnrollmentDAL", ex.Message);
            }
            return addressTypeId;
        }
        /// <summary>
        /// Gets the player address.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        public static List<PlayerAddress> getPlayerAddress(string str_UniversalPlayerID)
        {
            List<PlayerAddress> lstObjPlayerAddressInfo = new List<PlayerAddress>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(Constants.LoyaltyDb);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("USP_UC_PL_Address_Get");
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        PlayerAddress objPlayerAddressInfo = new PlayerAddress();
                        objPlayerAddressInfo.ID = DataParser.GetSafeLong(reader, "PlayerAddrID", 0);
                        objPlayerAddressInfo.Address1 = DataParser.GetSafeString(reader, "Address1", string.Empty);
                        objPlayerAddressInfo.Address2 = DataParser.GetSafeString(reader, "Address2", string.Empty);
                        objPlayerAddressInfo.Address3 = DataParser.GetSafeString(reader, "Address3", string.Empty);
                        objPlayerAddressInfo.City = DataParser.GetSafeString(reader, "City", string.Empty);
                        objPlayerAddressInfo.ZipCode = DataParser.GetSafeString(reader, "ZipCode", string.Empty);
                        objPlayerAddressInfo.ZipPlusFour = DataParser.GetSafeString(reader, "ZipPlusFour", string.Empty);
                        objPlayerAddressInfo.CountryCode = DataParser.GetSafeString(reader, "CountryCodeID",
                            string.Empty);
                        objPlayerAddressInfo.CountryCodeID = DataParser.GetSafeLong(reader, "CountryCodeID1", 0);
                        objPlayerAddressInfo.StateCode = DataParser.GetSafeString(reader, "StateCode", string.Empty);
                        objPlayerAddressInfo.StateCodeID = DataParser.GetSafeLong(reader, "StateCodeID", 0);
                        objPlayerAddressInfo.AddressTypeID = DataParser.GetSafeLong(reader, "AddressTypeID", 0);
                        objPlayerAddressInfo.AddressType = DataParser.GetSafeString(reader, "AddressType", string.Empty);
                        objPlayerAddressInfo.Primary = DataParser.GetSafeBool(reader, "Primary", false);
                        objPlayerAddressInfo.Preferred = DataParser.GetSafeBool(reader, "Preferred", false);
                        objPlayerAddressInfo.Active = DataParser.GetSafeBool(reader, "Active", false);
                        objPlayerAddressInfo.GlobalPrefrence = DataParser.GetSafeBool(reader, "GlobalPrefrence", false);
                        objPlayerAddressInfo.OptIn = DataParser.GetSafeBool(reader, "OptIn", false);
                        objPlayerAddressInfo.Bad = DataParser.GetSafeBool(reader, "BadAddress", false);
                        objPlayerAddressInfo.StateCodeID = DataParser.GetSafeLong(reader, "stateCodeID", 0);
                        objPlayerAddressInfo.PropertyId = DataParser.GetSafeLong(reader, "PropertyId", 0);
                        objPlayerAddressInfo.TempAddressStartDateTime = DataParser.GetSafeDateTime(reader,
                            "ValidFrom", DateTime.MinValue);
                        objPlayerAddressInfo.TempAddressEndDateTime = DataParser.GetSafeDateTime(reader,
                            "ValidTo", DateTime.MinValue);
                        objPlayerAddressInfo.IsTempAddress = (DataParser.GetSafeDateTime(reader,
                            "ValidFrom", DateTime.MinValue) != DateTime.MinValue);
                        if (objPlayerAddressInfo.Active)
                            lstObjPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }

                    reader.Close();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "CardBatchDAL", ex.Message);
            }

            return lstObjPlayerAddressInfo;
        }

        /// <summary>
        /// Determines whether this instance [can print expire date] the specified ln player identifier.
        /// </summary>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <returns>
        ///   <c>true</c> if this instance [can print expire date] the specified ln player identifier; otherwise, <c>false</c>.
        /// </returns>
        public static bool CanPrintExpireDate(long lnPlayerID, out string tierName)
        {
            bool canPrintExpireDate = false;
            tierName = string.Empty;
            try
            {
                long tierId = 0;
                DataSet ds = new DataSet();
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(Constants.LoyaltyDb);
                DbCommand Dbcmd = db.GetStoredProcCommand("usp_UC_PL_Tier_GetFirst");
                db.AddInParameter(Dbcmd, "PlayerID", DbType.Int64, lnPlayerID);

                try
                {
                    ds = db.ExecuteDataSet(Dbcmd);
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            if (ds.Tables[0].Rows[0]["TierID"] == DBNull.Value)
                                tierId = 0;
                            else
                                tierId = Convert.ToInt64(ds.Tables[0].Rows[0]["TierID"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "CardBatchDAL", ex.Message);
                }
                ds = GetTier(tierId);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    canPrintExpireDate = Convert.ToBoolean(ds.Tables[0].Rows[0]["PrintExpirationDate"]);
                    tierName = ds.Tables[0].Rows[0]["TierName"] is DBNull ? string.Empty : ds.Tables[0].Rows[0]["TierName"].ToString();
                }
            }
            catch (Exception)
            {
                canPrintExpireDate = false;
            }

            return canPrintExpireDate;
        }

        /// <summary>
        /// Gets the tier.
        /// </summary>
        /// <param name="tierId">The tier identifier.</param>
        /// <returns></returns>
        private static DataSet GetTier(long tierId)
        {
            DataSet ds = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand Dbcmd = db.GetStoredProcCommand("usp_UC_X_Tier_GetAllByFilter");
            db.AddInParameter(Dbcmd, "TierID", DbType.Int64, tierId);
            try
            {
                ds = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "CardBatchDAL", ex.Message);
            }
            return ds;
        }

        public static bool CheckIfPropertyHasSypderMode(long propertyId)
        {
            bool isSpyderMode = true;
            DataSet dsEnrollmentConfigDetail = GetPropertyEnrollmentConfigDetail(propertyId);
            if (dsEnrollmentConfigDetail != null && dsEnrollmentConfigDetail.Tables[0].Rows.Count > 0)
            {
                isSpyderMode = Convert.ToBoolean(dsEnrollmentConfigDetail.Tables[0].Rows[0]["EnrollmentMode"]) ? true : false;
            }

            return isSpyderMode;
        }
        public static DataSet GetPropertyEnrollmentConfigDetail(long propertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentConfig_GetByPropertyID");
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "CardBatchDAL", ex.Message);
            }

            return ds;
        }
        /// <summary>
        /// Cards the print acitvity log.
        /// </summary>
        /// <param name="CardPrinterType">Type of the card printer.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="UserName">Name of the user.</param>
        public static void CardPrintAcitvityLog(string playerId, string propertyId, string userName, bool isReIssue)
        {         
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_CARD_PRINT_ACTIVITY);
                using (TransactionScope scope = new TransactionScope())
                {
                    db.AddInParameter(dbCommand, "@PlayerId", DbType.String, playerId);
                    db.AddInParameter(dbCommand, "@PropertyId", DbType.String, propertyId);
                    db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.String, propertyId);
                    db.AddInParameter(dbCommand, "@UserId", DbType.String, userName);
                    db.AddInParameter(dbCommand, "@authorizerID", DbType.String, userName);
                    db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
                    db.AddInParameter(dbCommand, "@source", DbType.String, BULK_CARD_PRINT);
                    db.AddInParameter(dbCommand, "@PrintCount", DbType.Int32, 1);
                    db.AddInParameter(dbCommand, "@IsReIssue", DbType.Boolean, isReIssue);
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, BULK_CARD_PRINT);
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(CARD_PRINT_ACITVITY_LOG, CARD_BATCH_DAL, ex.Message);
            }
        }
    }
}