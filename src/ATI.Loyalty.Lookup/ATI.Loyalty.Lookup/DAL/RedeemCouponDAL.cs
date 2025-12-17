using System;
using System.Data;
using System.Data.Common;
using Lookup.Common;
using Lookup.Entity;
using Lookup.Logging;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace Lookup.DAL
{
    public static class RedeemCouponDAL
    {
        #region Variables, Properties & Objects

        static readonly Database Db = InitializeDB();
        #endregion

        private static Database InitializeDB()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            return factory.Create(Constants.LoyaltyDb);
        }

        /// <summary>
        /// Redeem Coupon
        /// </summary>
        /// <param name="objRedeemCoupon"></param>
        /// <returns></returns>
        public static RedeemCouponEntity GetOfferByBarCode(RedeemCouponEntity objRedeemCoupon)
        {
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("[OFR].[USP_UC_PL_Offer_GetByBarcode]");

                Db.AddInParameter(dbCommand, "@barcode", DbType.String, objRedeemCoupon.BarCode);
                Db.AddInParameter(dbCommand, "@requestorId", DbType.String, objRedeemCoupon.RequestorId);

                var ds = Db.ExecuteDataSet(dbCommand);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        objRedeemCoupon.ResponseMessage = Convert.ToString(ds.Tables[0].Rows[0]["ResponseMessage"]);
                        objRedeemCoupon.ResponseCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResponseId"]);
                    }
                }
                if (ds.Tables.Count > 1)
                {
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        objRedeemCoupon.OfferName = Convert.ToString(ds.Tables[1].Rows[0]["OfferName"]);
                        objRedeemCoupon.Amount = Convert.ToDecimal(ds.Tables[1].Rows[0]["Amount"]);
                        objRedeemCoupon.Status = Convert.ToInt32(ds.Tables[1].Rows[0]["Status"]);
                        objRedeemCoupon.ExpirationDate = Convert.ToDateTime(ds.Tables[1].Rows[0]["ExpirationDate"]);
                        objRedeemCoupon.PlayerName = Convert.ToString(ds.Tables[1].Rows[0]["FullName"]);
                        objRedeemCoupon.PlayerOfferId = Convert.ToInt64(ds.Tables[1].Rows[0]["PlayerOfferID"]);
                        objRedeemCoupon.BarCode = Convert.ToString(ds.Tables[1].Rows[0]["BarCode"]);
                        objRedeemCoupon.Quantity = Convert.ToInt32(ds.Tables[1].Rows[0]["Quantity"]);
                        objRedeemCoupon.OutletName = Convert.ToString(ds.Tables[1].Rows[0]["OutletName"]);
                        objRedeemCoupon.UniversalPlayerId = Convert.ToString(ds.Tables[1].Rows[0]["UniversalPlayerID"]);
                        objRedeemCoupon.PlayerId = Convert.ToInt64(ds.Tables[1].Rows[0]["PlayerID"]);
                        objRedeemCoupon.OfferDescription = Convert.ToString(ds.Tables[1].Rows[0]["OfferDescription"]);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex);
            }
            return objRedeemCoupon;
        }

        /// <summary>
        /// Get Outlet by player offerID
        /// </summary>
        /// <param name="PlayerOfferID"></param>
        public static string GetOutletByPlayerOfferID(long playerOfferID)
        {
            string location = string.Empty;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("OFR.usp_UC_PL_Offer_GetByPlayerOfferID");

                Db.AddInParameter(dbCommand, "@PlayerOfferID", DbType.Int64, playerOfferID);

                var ds = Db.ExecuteDataSet(dbCommand);

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        location= Convert.ToString(ds.Tables[0].Rows[0]["Location"]);
                    }
                }

            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex);
            }
            return location;
        }
    }
}