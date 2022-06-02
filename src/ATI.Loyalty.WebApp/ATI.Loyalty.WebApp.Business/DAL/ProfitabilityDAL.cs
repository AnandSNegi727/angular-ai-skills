using System;
using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Transactions;
using ATI.Loyalty.Common.Shared.Entity;
using BUSINESS.DAL.Interface;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace BUSINESS.DAL
{
    public class ProfitabilityDAL : IProfitabilityDAL
    {
        #region Private Fields
        private readonly string _connectionString = string.Empty;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="ProfitabilityDAL"/> class.
        /// </summary>
        public ProfitabilityDAL()
        {
            _connectionString = GlobalConstants.LOYALTYCONNSTRING;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfitabilityDAL"/> class.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public ProfitabilityDAL(string connectionString)
        {
            _connectionString = connectionString;
        }
        #endregion

        /// <summary>
        /// Gets the profitability detail for tour.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <returns></returns>
        public ProfitabilityDetails GetProfitabilityDetailForTour(long tourID)
        {
            ProfitabilityDetails profitabilityDetail = this.GetProfitabilityMainDetailForTour(tourID);
            this.GetOffersAwardsAndCompsOfTour(tourID, profitabilityDetail);
            this.GetPromoAssociatedWithTour(tourID, profitabilityDetail);
            return profitabilityDetail;
        }

        /// <summary>
        /// Gets the profitability's main detail for tour.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <returns></returns>
        public ProfitabilityDetails GetProfitabilityMainDetailForTour(long tourID)
        {
            ProfitabilityDetails profitabilityDetail = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(_connectionString);
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_CommissionReport]");
            db.AddInParameter(dbCommand, "@ConfirmationNumber", DbType.Int64, tourID);
            try
            {
                using (DataSet result = db.ExecuteDataSet(dbCommand))
                {
                    if (result.HasData(0))
                    {
                        profitabilityDetail = new ProfitabilityDetails();
                        foreach (DataRow row in result.Tables[0].Rows)
                        {
                            profitabilityDetail.CurrencySymbol = DBUtil.Parse<string>(row["CurrencySymbol"], string.Empty);
                            profitabilityDetail.Precision = DBUtil.Parse<short>(row["Precision"]);
                            profitabilityDetail.ScheduleName = DBUtil.Parse<string>(row["ScheduleName"], string.Empty);
                            profitabilityDetail.Operator = DBUtil.Parse<string>(row["Operator Name"], string.Empty);
                            profitabilityDetail.Carrier = DBUtil.Parse<string>(row["Carrier Details"], string.Empty);
                            profitabilityDetail.StartDateArrivalTime = DBUtil.Parse<DateTime>(row["Arrival Date"], DateTime.MinValue).ToString();
                            profitabilityDetail.EndDateDepartTime = DBUtil.Parse<DateTime>(row["Depart Date"], DateTime.MinValue).ToString();
                            profitabilityDetail.SlotCoinIn = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(row["SlotCoinIn"]), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                            profitabilityDetail.SlotJackpots = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(row["SlotJackpots"]), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                            profitabilityDetail.SlotTheoWin = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(row["SlotTheoWin"]), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                            profitabilityDetail.SlotActualWin = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(row["SlotActualWin"]), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                            profitabilityDetail.TableBuyIn = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(row["TableBuyIn"]), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                            profitabilityDetail.TableTheoWin = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(row["PitTheoWin"]), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                            profitabilityDetail.TableActualWin = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(row["TableActualWin"]), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                            profitabilityDetail.NonGamingSpend = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(row["NonGameSpend"]), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                            profitabilityDetail.PropertyID = DBUtil.Parse<long>(row["PropertyID"]);
                            profitabilityDetail.GamingTax = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(row["GamingTax"]), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                            int numberofCustomersEnrolled = DBUtil.Parse<int>(row["Number of Enrolled Customer"]);
                            decimal passengerAmountPerCustomer = DBUtil.Parse<decimal>(row["Commission Amount PP"]);
                            decimal commissionAmount = numberofCustomersEnrolled * passengerAmountPerCustomer;
                            profitabilityDetail.CommissionPayableToOperator = FormatUtility.GetFormattedAmount(commissionAmount, profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return profitabilityDetail;
        }

        /// <summary>
        /// Gets the promo associated with tour.
        /// </summary>
        /// <param name="tourID"></param>
        /// <param name="profitabilityDetail"></param>
        public void GetPromoAssociatedWithTour(long tourID, ProfitabilityDetails profitabilityDetail)
        {
            var zeroFromattedAmount = FormatUtility.GetFormattedAmount(0, profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
            profitabilityDetail.PromoRedeemed = zeroFromattedAmount;
            profitabilityDetail.PromoExpired = zeroFromattedAmount;
            profitabilityDetail.PromoIssued = zeroFromattedAmount;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_PromoTourAmount_Get");
            db.AddInParameter(dbCommand, "@TourId", DbType.Int64, tourID);
            try
            {
                using (DataSet result = db.ExecuteDataSet(dbCommand))
                {
                    if (result.HasData(0))
                    {
                        foreach (DataRow row in result.Tables[0].Rows)
                        {
                            var promoType = DBUtil.Parse<string>(row["Promo"]);
                            string formattedAmount = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(row["Amount"]), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                            switch (promoType)
                            {
                                case GlobalConstants.REDEEMED_EXPENSE:
                                    {
                                        profitabilityDetail.PromoRedeemed = formattedAmount;
                                    }
                                    break;
                                case GlobalConstants.Expired:
                                    {
                                        profitabilityDetail.PromoExpired = formattedAmount;
                                    }
                                    break;
                                case GlobalConstants.Assigned:
                                    {
                                        profitabilityDetail.PromoIssued = formattedAmount;
                                    }
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Gets Offers, Awards and Comps Of Tour
        /// </summary>
        /// <param name="tourID"></param>
        /// <param name="profitabilityDetail"></param>
        public void GetOffersAwardsAndCompsOfTour(long tourID, ProfitabilityDetails profitabilityDetail)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("BUS.usp_NonPromoAwardOfferandCompsRedeemedAtTour_sel");
            db.AddInParameter(dbCommand, "@TourID", DbType.Int64, tourID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, profitabilityDetail.PropertyID);
            db.AddOutParameter(dbCommand, "@NonPromoOffers", DbType.Decimal, -1);
            db.AddOutParameter(dbCommand, "@NonPromoAwards", DbType.Decimal, -1);
            db.AddOutParameter(dbCommand, "@Comps", DbType.Decimal, -1);
            try
            {
                db.ExecuteScalar(dbCommand);
                profitabilityDetail.TotalValueOfOffersRedeemed = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(db.GetParameterValue(dbCommand, "@NonPromoOffers")), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                profitabilityDetail.TotalValueOfAwardsRedeemed = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(db.GetParameterValue(dbCommand, "@NonPromoAwards")), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
                profitabilityDetail.TotalValueOfCompsRedeemed = FormatUtility.GetFormattedAmount(DBUtil.Parse<decimal>(db.GetParameterValue(dbCommand, "@Comps")), profitabilityDetail.Precision, profitabilityDetail.CurrencySymbol);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        public bool UpdateProfitabilityConfiguration(ProfitabilityConfigurationData configurationData)
        {
            bool isSuccess = false;
            int timeout = 600;// 10 minutes timeout.
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(_connectionString);
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(timeout)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_ProfitabilityConfiguration_mrg"))
                    {
                        dbCommand.CommandTimeout = timeout;

                        // DataPoint status TVP
                        if (!configurationData.DataPoints.IsNullOrEmpty())
                        {
                            OasisLoyaltyTableValueParameter<ExpenseRevenue> dataPointStatusTvp = new OasisLoyaltyTableValueParameter<ExpenseRevenue>(ATI.Loyalty.Common.Shared.GlobalConstants.ProfitabilityDataPointStatus_TVP);
                            dataPointStatusTvp.AddRange(configurationData.DataPoints);
                            dbCommand.Parameters.Add(dataPointStatusTvp.PopulateInputParameter<ExpenseRevenue>("@ProfitabilityDataPointStatus", configurationData.DataPoints));
                        }

                        // DataPoint Buckets Mapping TVP
                        if (!configurationData.DataPointBucketViewMapping.IsNullOrEmpty())
                        {
                            OasisLoyaltyTableValueParameter<ProfitabilityDataPointBucketViewMap> dataPointBucketsTvp = new OasisLoyaltyTableValueParameter<ProfitabilityDataPointBucketViewMap>(ATI.Loyalty.Common.Shared.GlobalConstants.ProfitabilityDataPointBuckets_TVP);
                            dataPointBucketsTvp.AddRange(configurationData.DataPointBucketViewMapping);
                            dbCommand.Parameters.Add(dataPointBucketsTvp.PopulateInputParameter<ProfitabilityDataPointBucketViewMap>("@ProfitabilityDataPointBuckets", configurationData.DataPointBucketViewMapping));
                        }

                        if (!configurationData.CurrencyId.Equals(0))
                        {
                            db.AddInParameter(dbCommand, "@ProfitabilityCurrencyID", DbType.Int16, configurationData.CurrencyId);
                        }
                        if (!configurationData.Precision.Equals(0))
                        {
                            db.AddInParameter(dbCommand, "@ProfitabilityPrecision", DbType.Byte, configurationData.Precision);
                        }

                        db.AddInParameter(dbCommand, "@MenuID", DbType.Int64, configurationData.MenuId);
                        db.AddInParameter(dbCommand, "@UserId", DbType.Int32, configurationData.UserId);

                        db.ExecuteNonQuery(dbCommand);
                    }
                    scope.Complete();
                }

                isSuccess = true;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return isSuccess;
        }
    }
}