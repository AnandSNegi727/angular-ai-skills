using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Transactions;
using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.Entities;
using ATI.Loyalty.Common.Business.Utilities;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace GiftPointsRedemptionClient.DAL
{
    /// <summary>
    /// Award Info Data Access Layer
    /// </summary>
    public class PrizeDal
    {
        #region Variables, Properties & Objects
        /// <summary>
        /// The database
        /// </summary>
        static readonly DatabaseProviderFactory factory = new DatabaseProviderFactory();
        static readonly Database Db = factory.Create(GlobalConstants.OasisLoyaltyDB);
        #endregion

        /// <summary>
        /// Find Prize by Barcode Number and PlayerID
        /// </summary>
        /// <param name="itemNumber">The item number.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public static PrizeInfo FindPrize(string itemNumber, string universalPlayerId, long propertyId, bool hasDapOverridePermission = false)
        {
            var info = new PrizeInfo { IsPrizeLoaded = false, IsBarCodeExists = false };
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("[AWA].[usp_UC_PL_GetPlayerEventPrizes]");
                Db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, universalPlayerId);
                Db.AddInParameter(dbCommand, "@ExternalItemID", DbType.AnsiString, itemNumber);
                Db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                Db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, hasDapOverridePermission);
                var ds = Db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    info.EventDefinitionId = Convert.ToInt64(ds.Tables[0].Rows[0]["EventID"]);
                    info.EventDefinitionPrizeId = Convert.ToInt64(ds.Tables[0].Rows[0]["EventDefinitionPrizeID"]);
                    info.PrizeCost = Convert.ToDecimal(ds.Tables[0].Rows[0]["RequiredCost"]);
                    info.PrizeName = Convert.ToString(ds.Tables[0].Rows[0]["PrizeName"]);
                    info.PrizeId = Convert.ToInt64(ds.Tables[0].Rows[0]["PrizeInventoryID"]);
                    info.MaxRedeemPerEvent = Convert.ToInt64(ds.Tables[0].Rows[0]["MaxRedeemPerEvent"]) < 0 ? 0 : Convert.ToInt64(ds.Tables[0].Rows[0]["MaxRedeemPerEvent"]);                    
                    info.BucketViewId = Convert.ToInt16(ds.Tables[0].Rows[0]["BucketViewID"]);
                    info.IsPrizeLoaded = true;
                    info.Quantity = info.MaxRedeemPerEvent == 0 ? "0" : string.Empty;
                    info.FullFillmentType = Convert.ToInt64(ds.Tables[0].Rows[0]["FulfillmentType"]);
                    info.IsBarCodeExists = true;
                    if (ds.Tables[0].Rows[0]["GroupMasterID"] != DBNull.Value)
                        info.GroupMasterId = Convert.ToInt32(ds.Tables[0].Rows[0]["GroupMasterID"]);
                }                
            }
            catch (Exception ex)
            {
                info.IsPrizeLoaded = false;
                ErrorLoggerDal.ErrorLog("FindPrize", "GiftPointsRedemptionClient.PrizeDal", ex.Message);
            }
            return info;
        }

        /// <summary>
        /// Get Prize Inventory Detail to check inventory failure at final checkout
        /// </summary>
        /// <param name="prizeIds">The prize ids.</param>
        /// <returns></returns>
        public static List<PrizeInfo> GetPrizeInventory(string prizeIds)
        {
            var info = new List<PrizeInfo>();
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("awa.USP_UC_PL_PrizeInventory_GetAll");
                Db.AddInParameter(dbCommand, "@PrizeIds", DbType.AnsiString, prizeIds);

                var reader = Db.ExecuteReader(dbCommand);
                while (reader.Read())
                {
                    var item = new PrizeInfo();
                    item.PrizeId = reader.GetInt64(reader.GetOrdinal("ID"));
                    item.OnHandNoLimit = reader.GetBoolean(reader.GetOrdinal("OnHandNoLimit"));
                    item.OnHandCount = reader.GetInt64(reader.GetOrdinal("OnHandCount"));
                    item.DropShipNoLimit = reader.GetBoolean(reader.GetOrdinal("DropShipNoLimit"));
                    item.DropShipCount = reader.GetInt64(reader.GetOrdinal("DropShipCount"));
                    item.MaxRedeemPerEvent = reader.GetInt64(reader.GetOrdinal("MaxRedeemPerEvent"));
                    item.EventDefinitionPrizeId = reader.GetInt64(reader.GetOrdinal("EventDefinitionPrizeId"));
                    info.Add(item);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("GetPrizeInventory", "GiftPointsRedemptionClient.PrizeDal", ex.Message);
            }
            return info;
        }
     
        /// <summary>
        /// Get Xml for Print shoping cart
        /// </summary>
        /// <returns></returns>
        public static string GetForms()
        {
            string xmlString = string.Empty;
            DataSet dsFormTemplate = null;
            DataRow[] foundRows = null;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("usp_UC_X_Form_Get");
                dsFormTemplate = Db.ExecuteDataSet(dbCommand);
                if(dsFormTemplate != null)
                {
                    foundRows = dsFormTemplate.Tables[0].Select("FormName = 'AWARDREDEEMSLIP'");
                    xmlString = foundRows[0]["FormXML"].ToString();
                }              
               
                if (foundRows != null)
                {
                    return xmlString;
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("GetForms", "GiftPointsRedemptionClient.PrizeDal", ex.Message);
            }
            return xmlString;
        }

        public static long InsertPrizeRedemptions(PlayerInfo playerInfo, List<PrizeInfo> prizeRedemptionDetail, long eventId, ref Int64 _errorcode, ref string _errormessage, int? groupMasterId)
        {
            long saved;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = Db.GetStoredProcCommand("AWA.usp_UCPLPrizeRedemption_mrg"))
                    {
                        PopulatePrizeRedemptionCommand(playerInfo,prizeRedemptionDetail, eventId, dbCommand, DateTime.Now, DateTimeOffset.Now, groupMasterId);
                        Db.ExecuteNonQuery(dbCommand);
                        string output = Db.GetParameterValue(dbCommand, "@PrizeRedemptionID").ToString();
                        scope.Complete();
                        Int64.TryParse(output, out saved);
                        return saved;
                    }
                }
            }
            catch (Exception ex)
            {
                _errormessage = ex.Message;
                saved = 0;
                // To do loging
                //ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "AwardPrizeDetailDAL", ex.ToString());
            }
            return saved;
        }

        private static void PopulatePrizeRedemptionCommand(PlayerInfo playerInfo, List<PrizeInfo> prizeRedemptionDetail, long eventId, System.Data.Common.DbCommand dbCommand, DateTime gameDate, DateTimeOffset propertyDto, int? groupMasterId)
        {
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(Db.ConnectionString);
            database.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerInfo.PlayerId);
            database.AddInParameter(dbCommand, "@EventDefinitionID", DbType.Int64, eventId);
            database.AddInParameter(dbCommand, "@RedemptionDate", DbType.DateTime, DateTime.Now);
            database.AddInParameter(dbCommand, "@RedeemedLocation", DbType.AnsiString, string.Empty);
            database.AddInParameter(dbCommand, "@RedeemedBy", DbType.AnsiString, App.InventoryCashCheckout);
            database.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, playerInfo.PropertyID);
            database.AddInParameter(dbCommand, "@GamingDate", DbType.DateTime, gameDate);
            database.AddInParameter(dbCommand, "@PropCurrentDto", DbType.DateTimeOffset, propertyDto);
            database.AddOutParameter(dbCommand, "@PrizeRedemptionID", DbType.Int64, 0);
            database.AddInParameter(dbCommand, "@PrizeRedeemptionDetail", SqlDbType.Structured, CreateTVP(prizeRedemptionDetail));
            if (groupMasterId.HasValue)
                database.AddInParameter(dbCommand, "@GroupMasterID", DbType.Int32, groupMasterId.Value);
        }

        private static DataTable CreateTVP(List<PrizeInfo> prizeRedemption)
        {
            DataTable dt = new DataTable();
            if (prizeRedemption.Any())
            {
                dt.Columns.Add("PrizeID", typeof(Int64));
                dt.Columns.Add("EventDefinitionPrizeID", typeof(Int64));
                dt.Columns.Add("RedemptionAmount", typeof(decimal));
                dt.Columns.Add("BucketViewID", typeof(Int16));
                dt.Columns.Add("PrizeSplit", typeof(bool));
                dt.Columns.Add("PrizeSplitAmount", typeof(string));
                dt.Columns.Add("Address1", typeof(string));
                dt.Columns.Add("Address2", typeof(string));
                dt.Columns.Add("Address3", typeof(string));
                dt.Columns.Add("City", typeof(string));
                dt.Columns.Add("State", typeof(string));
                dt.Columns.Add("PostalCode", typeof(string));
                dt.Columns.Add("Country", typeof(string));
                dt.Columns.Add("PhoneNumber", typeof(string));
                dt.Columns.Add("Email", typeof(string));
                dt.Columns.Add("IsChargable", typeof(bool));
                dt.Columns.Add("IsDropshipable", typeof(bool));

                foreach (var redemptionDetail in prizeRedemption)
                {
                    int prizeQuatity = Convert.ToInt32(redemptionDetail.Quantity);
                    for (int i = 0; i < prizeQuatity; i++)
                    {
                        DataRow dr = dt.NewRow();
                        dr["PrizeID"] = redemptionDetail.PrizeId;
                        dr["EventDefinitionPrizeID"] = redemptionDetail.EventDefinitionPrizeId;
                        dr["RedemptionAmount"] = redemptionDetail.PrizeCost;
                        dr["BucketViewID"] = redemptionDetail.BucketViewId;
                        dr["PrizeSplit"] = false;
                        dr["PrizeSplitAmount"] =string.Empty;
                        dr["Address1"] = redemptionDetail.PrizeShippingAddress.Address1;
                        dr["Address2"] = redemptionDetail.PrizeShippingAddress.Address2;
                        dr["Address3"] = redemptionDetail.PrizeShippingAddress.Address3;
                        dr["City"] = redemptionDetail.PrizeShippingAddress.City;
                        dr["State"] = redemptionDetail.PrizeShippingAddress.State;
                        dr["PostalCode"] = redemptionDetail.PrizeShippingAddress.PostalCode;
                        dr["Country"] = redemptionDetail.PrizeShippingAddress.Country;
                        dr["PhoneNumber"] = redemptionDetail.PrizeShippingAddress.PhoneNumber;
                        dr["Email"] = redemptionDetail.PrizeShippingAddress.Email;
                        dr["IsChargable"] = true;
                        dr["IsDropshipable"] = redemptionDetail.DropShipNoLimit;
                        dt.Rows.Add(dr);
                    }
                }

            }
            return dt;
        }

        public static DataSet ValidatePrizeRedemptions(long playerid, long prizeid, int quantity, bool dropship, long eventid, long propertyId, bool hasDapOverridePermission = false)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("awa.usp_UC_AWA_ValidateRedemption");
                Db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerid);
                Db.AddInParameter(dbCommand, "@PrizeID", DbType.Int64, prizeid);
                Db.AddInParameter(dbCommand, "@Quantity", DbType.Int32, quantity);
                Db.AddInParameter(dbCommand, "@DropShip", DbType.Boolean, dropship);
                Db.AddInParameter(dbCommand, "@EventID", DbType.Int64, eventid);
                Db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                Db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, hasDapOverridePermission);
                ds = Db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ValidatePrizeRedemptions", "GiftPointsRedemptionClient.PrizeDal", ex.ToString());                
            }
            return ds;
        }

        public DateTime ConvertedPropertyDateTimeByPropertyId(DateTime dateTime, long propertyId)
        {
            DateTime dtLcUniv = dateTime.ToUniversalTime();
            TimeZoneInfo nzTimeZone = TimeZoneInfo.FindSystemTimeZoneById(TimeZoneHelper.Instance.GetTimeZoneByPropertyId(propertyId));
            DateTime result = TimeZoneInfo.ConvertTimeFromUtc(dtLcUniv, nzTimeZone);
            return result;
        }
    }
}