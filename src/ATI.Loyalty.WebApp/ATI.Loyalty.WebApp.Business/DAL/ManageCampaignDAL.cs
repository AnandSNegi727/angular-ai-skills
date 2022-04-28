using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Business;
using System.Data;
using HA.HALo.WebApp.Utitlity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using System.Transactions;
using System.Reflection;

namespace BUSINESS.DAL
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IManageCampaignDAL" />
    public class ManageCampaignDAL: IManageCampaignDAL
    {
        #region Constants
        private const string OFFER_STATUS_UPDATE_PROC = "OFR.USP_UC_PL_Offer_UpdateStatus";
        private const string BARCODE_PARAM = "@barcode";
        private const string UPDATE_STATUS = "@UpdateStatus";
        private const string UPDATE_DATE = "@UpdateDate";
        private const string UPDATE_BY = "@UpdatedBy";
        private const string REDEEM_PROPERTY = "@RedeemPropertyID";
        private const string DAP_OVERRIDE = "@IsDapOverride";
        #endregion

        #region Campaign Rerion for get data

        /// <summary>
        /// Gets all user associated properties.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <returns></returns>
        public DataSet GetAllUserAssociatedProperties(string userName)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_GetActive");
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllUserAssociatedProperties", "ManageCampaignDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Gets the campaign codes.
        /// </summary>
        /// <param name="CampaignCode">The campaign code.</param>
        /// <param name="CampaignName">Name of the campaign.</param>
        /// <param name="StartDate">The start date.</param>
        /// <param name="EndDate">The end date.</param>
        /// <param name="PropertyList">The property list.</param>
        /// <returns></returns>
        public DataSet GetCampaignCodes(string CampaignCode, string CampaignName, DateTime? StartDate, DateTime? EndDate, List<long> PropertyList)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            string strpropertyList = string.Join(",", PropertyList);
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Campaign_Search");
                db.AddInParameter(dbCommand, "@CampaignCode", DbType.String, CampaignCode);
                db.AddInParameter(dbCommand, "@CampaignName", DbType.String, CampaignName);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, StartDate == DateTime.MinValue ? null : StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, EndDate == DateTime.MinValue ? null : EndDate);
                db.AddInParameter(dbCommand, "@Properties", DbType.String, strpropertyList);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCampaignCodes", "ManageCampaignDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Gets the segment by campaign.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <returns></returns>
        public DataSet GetSegmentByCampaign(List<long> CampaignID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            string strCampaignIDs = string.Join(",", CampaignID);
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_GetByCampaignIds");
                db.AddInParameter(dbCommand, "@CampaignIDs", DbType.String, strCampaignIDs);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSegmentByCampaign", "ManageCampaignDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Gets the master offers by segment.
        /// </summary>
        /// <param name="CampaignId">The campaign identifier.</param>
        /// <param name="SegmentIDs">The segment i ds.</param>
        /// <returns></returns>
        public DataSet GetMasterOffersBySegment(List<long> CampaignId, List<long> SegmentIDs)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            string strSegmentIDs = string.Join(",", SegmentIDs);
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMaster_GetBySegmentIds");
                db.AddInParameter(dbCommand, "@SegmentIDs", DbType.String, strSegmentIDs);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMasterOffersBySegment", "ManageCampaignDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Gets the campaigns data.
        /// </summary>
        /// <param name="CampaignId">The campaign identifier.</param>
        /// <param name="SegmentId">The segment identifier.</param>
        /// <param name="MasterOfferIDs">The master offer i ds.</param>
        /// <returns></returns>
        public DataSet GetCampaignsData(List<long> CampaignId, List<long> SegmentId, List<long> MasterOfferIDs)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            string strMasterOfferIDs = string.Join(",", MasterOfferIDs) == string.Empty ? null : string.Join(",", MasterOfferIDs);
            string strCampaignIDs = string.Join(",", CampaignId) == string.Empty ? null : string.Join(",", CampaignId);
            string strSegmentIDs = string.Join(",", SegmentId) == string.Empty ? null : string.Join(",", SegmentId);
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_CampaignData_GetByMasterOfferIds");
                db.AddInParameter(dbCommand, "@CampaignIDs", DbType.String, strCampaignIDs);
                db.AddInParameter(dbCommand, "@SegmentIDs", DbType.String, strSegmentIDs);
                db.AddInParameter(dbCommand, "@MasterOfferIDs", DbType.String, strMasterOfferIDs);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCampaigns", "ManageCampaignDAL", ex.Message);
            }
            return dsCampaign;
        }
        /// <summary>
        /// Gets the plyers by segment.
        /// </summary>
        /// <param name="SegmentID">The segment identifier.</param>
        /// <returns></returns>
        public DataSet GetPlyersBySegment(long SegmentID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DataSet ds = null;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_PL_Player_GetBySegmentId");
                db.AddInParameter(dbCommand, "@SegmentID", DbType.Int64, SegmentID);
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlyersBySegment", "ManageCampaignDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the plyer offers by master offer identifier.
        /// </summary>
        /// <param name="MasterId">The master identifier.</param>
        /// <returns></returns>
        public List<PlyersOfferByMasterOfferId> GetPlyerOffersByMasterOfferId(long MasterId)
        {
            List<PlyersOfferByMasterOfferId> plyersOfferByMasterOfferId = new List<PlyersOfferByMasterOfferId>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {

                DbCommand dbCommand = db.GetStoredProcCommand("");
                db.AddInParameter(dbCommand, "@masterId", DbType.String, MasterId);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            PlyersOfferByMasterOfferId _plyersOfferByMasterOfferId = new PlyersOfferByMasterOfferId();
                            _plyersOfferByMasterOfferId.PlayerId = DataParser.GetSafeString(dataReader, "PlayerId", string.Empty);
                            _plyersOfferByMasterOfferId.PlayerOfferBarCodeValue = DataParser.GetSafeString(dataReader, "PlayerOfferBarCodeValue", string.Empty);
                            _plyersOfferByMasterOfferId.OfferCode = DataParser.GetSafeString(dataReader, "OfferCode", string.Empty);
                            _plyersOfferByMasterOfferId.OfferType = DataParser.GetSafeString(dataReader, "OfferType", string.Empty);
                            _plyersOfferByMasterOfferId.OfferDescription = DataParser.GetSafeString(dataReader, "OfferDescription", string.Empty);
                            _plyersOfferByMasterOfferId.Rewards = DataParser.GetSafeString(dataReader, "Rewards", string.Empty);
                            _plyersOfferByMasterOfferId.StartDateTime = DataParser.GetSafeDateTime(dataReader, "StartDateTime", DateTime.MinValue);
                            _plyersOfferByMasterOfferId.EndDateTime = DataParser.GetSafeDateTime(dataReader, "EndDateTime", DateTime.MinValue);
                            _plyersOfferByMasterOfferId.ExternallyViewableStartDateTime = DataParser.GetSafeDateTime(dataReader, "ExternallyViewableStartDateTime", DateTime.MinValue);
                            _plyersOfferByMasterOfferId.ExternallyViewableStartDateEndDateTime = DataParser.GetSafeDateTime(dataReader, "ExternallyViewableStartDateEndDateTime", DateTime.MinValue);
                            _plyersOfferByMasterOfferId.Amount = DataParser.GetSafeDecimal(dataReader, "Amount", 0);
                            _plyersOfferByMasterOfferId.Status = DataParser.GetSafeString(dataReader, "Status", string.Empty);
                            plyersOfferByMasterOfferId.Add(_plyersOfferByMasterOfferId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlyerOffersByMasterOfferId", "ManageCampaignDAL", ex.Message);
            }
            return plyersOfferByMasterOfferId;
        }

        /// <summary>
        /// Offers the master get expired by a week.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        public DataSet OfferMasterGetExpiredByAWeek(long propertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMaster_GetExpiredByAWeek");
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("OfferMasterGetExpiredByAWeek", "ManageCampaignDAL", ex.Message);
            }
            return dsCampaign;
        }



        /// <summary>
        /// Gets the redemptions details.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="SegmentID">The segment identifier.</param>
        /// <param name="OfferMasterID">The offer master identifier.</param>
        /// <returns></returns>
        public DataSet GetRedemptionsDetails(long? CampaignID, long? SegmentID, long? OfferMasterID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_PL_Offer_GetRedeemedOffer]");
                db.AddInParameter(dbCommand, "@CampaignID", DbType.Int64, CampaignID);
                db.AddInParameter(dbCommand, "@SegmentID", DbType.Int64, SegmentID);
                db.AddInParameter(dbCommand, "@OfferMasterID", DbType.Int64, OfferMasterID);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRedemptionsDetails", "ManageCampaignDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Gets the redemptions details.
        /// </summary>
        /// <param name="offerType">Type of the offer.</param>
        /// <returns></returns>
        public long GetRedemptionsDetails(string offerType)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_X_OfferType_GetAll]");
                db.AddInParameter(dbCommand, "@Name", DbType.Int64, offerType);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRedemptionsDetails", "ManageCampaignDAL", ex.Message);
            }
            if (dsCampaign.Tables[0].Rows.Count == 0)
                return 0;
            else
                return Convert.ToInt64(dsCampaign.Tables[0].Rows[0]["OfferTypeID"]);
        }

        #endregion

        #region Campaign Rerion for Insert/Update/Delete Data
        /// <summary>
        /// Updates the player offer status.
        /// </summary>
        /// <param name="barCode">The bar code.</param>
        /// <param name="transactionDate">The transaction date.</param>
        /// <param name="offerStatus">The offer status.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="redeemPropertyId">The redeem property identifier.</param>
        /// <returns></returns>
        public DataSet UpdatePlayerOfferStatus(string barCode, DateTime transactionDate, long offerStatus, string updatedBy, long? redeemPropertyId, bool dapOverride)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsPlayerOfferOldData = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand(OFFER_STATUS_UPDATE_PROC);
                db.AddInParameter(dbCommand, BARCODE_PARAM, DbType.String, barCode);
                db.AddInParameter(dbCommand, UPDATE_STATUS, DbType.Int64, offerStatus);
                db.AddInParameter(dbCommand, UPDATE_DATE, DbType.DateTime, transactionDate);
                db.AddInParameter(dbCommand, UPDATE_BY, DbType.String, updatedBy);
                db.AddInParameter(dbCommand, REDEEM_PROPERTY, DbType.Int64, redeemPropertyId);
                db.AddInParameter(dbCommand, DAP_OVERRIDE, DbType.Boolean, dapOverride);
                dsPlayerOfferOldData = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return dsPlayerOfferOldData;
        }

        /// <summary>
        /// Undoes the player offer status.
        /// </summary>
        /// <param name="OldAmount">The old amount.</param>
        /// <param name="OldRedeemedDate">The old redeemed date.</param>
        /// <param name="OldUserId">The old user identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="UpdatedDate">The updated date.</param>
        /// <param name="OldStatus">The old status.</param>
        /// <param name="RedeemOfferId">The redeem offer identifier.</param>
        /// <param name="OldVoidedDate">The old voided date.</param>
        /// <param name="PlayerOfferId">The player offer identifier.</param>
        /// <param name="NewStatus">The new status.</param>
        /// <returns></returns>
        public long UndoPlayerOfferStatus(Decimal OldAmount, string OldRedeemedDate, string OldUserId, string UpdatedBy, string UpdatedDate, long OldStatus, string RedeemOfferId, string OldVoidedDate, long PlayerOfferId, long NewStatus)
        {
            long ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_PL_Offer_UndoStatus");
                db.AddInParameter(dbCommand, "@OldAmount", DbType.String, OldAmount);
                if (!string.IsNullOrEmpty(OldRedeemedDate))
                    db.AddInParameter(dbCommand, "@OldRedeemedDate", DbType.DateTime, OldRedeemedDate);
                db.AddInParameter(dbCommand, "@OldUserId", DbType.String, OldUserId);
                if (!string.IsNullOrEmpty(UpdatedDate))
                    db.AddInParameter(dbCommand, "@OldUpdatedDate", DbType.DateTime, UpdatedDate);
                db.AddInParameter(dbCommand, "@OldUpdatedBy", DbType.String, UpdatedBy);
                db.AddInParameter(dbCommand, "@OldStatus", DbType.Int64, OldStatus);
                if (!string.IsNullOrEmpty(RedeemOfferId))
                    db.AddInParameter(dbCommand, "@RedeemOfferID", DbType.Int64, Convert.ToInt64(RedeemOfferId));
                if (!string.IsNullOrEmpty(OldVoidedDate))
                    db.AddInParameter(dbCommand, "@OldVoidedDate", DbType.DateTime, OldVoidedDate);
                db.AddInParameter(dbCommand, "@PlayerOfferID", DbType.Int64, PlayerOfferId);
                db.AddInParameter(dbCommand, "@Status", DbType.Int64, NewStatus);
                ret = db.ExecuteNonQuery(dbCommand);
                ret = 1;
            }
            catch (Exception ex)
            {
                ret = 0;
                ErrorLoggerDAL.ErrorLog("UpdatePlayerOfferStatus", "ManageCampaignDAL", ex.Message);
            }
            return ret;
        }

        /// <summary>
        /// Inserts the campaign.
        /// </summary>
        /// <param name="CampaignCode">The campaign code.</param>
        /// <param name="CampaignName">Name of the campaign.</param>
        /// <param name="visibleAfterDate">The visible after date.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        public long InsertCampaign(string CampaignCode, string CampaignName, DateTime? visibleAfterDate, string CreatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Campaign_Ins");
            try
            {

                db.AddInParameter(dbCommand, "@CampaignCode", DbType.String, CampaignCode);
                db.AddInParameter(dbCommand, "@CampaignName", DbType.String, CampaignName);
                db.AddInParameter(dbCommand, "@VisibleAfterDate", DbType.DateTime, visibleAfterDate == DateTime.MinValue ? null : visibleAfterDate);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, CreatedBy);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertCampaign", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Inserts the master offer.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="SegmentId">The segment identifier.</param>
        /// <param name="OfferCode">The offer code.</param>
        /// <param name="OfferName">Name of the offer.</param>
        /// <param name="Description">The description.</param>
        /// <param name="OfferType">Type of the offer.</param>
        /// <param name="Amount">The amount.</param>
        /// <param name="AvailableStartDate">The available start date.</param>
        /// <param name="AvailableEndDate">The available end date.</param>
        /// <param name="Printable">if set to <c>true</c> [printable].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        public long InsertMasterOffer(long CampaignID, long SegmentId, string OfferCode, string OfferName, string Description, string OfferType, decimal Amount, DateTime? AvailableStartDate, DateTime? AvailableEndDate, bool Printable, string CreatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferMaster_Insert");
            try
            {
                db.AddInParameter(dbCommand, "@CampaignID", DbType.Int64, CampaignID);
                db.AddInParameter(dbCommand, "@SegmentId", DbType.Int64, SegmentId);
                db.AddInParameter(dbCommand, "@OfferCode", DbType.String, OfferCode);
                db.AddInParameter(dbCommand, "@OfferName", DbType.String, OfferName);
                db.AddInParameter(dbCommand, "@Description", DbType.String, Description);
                db.AddInParameter(dbCommand, "@OfferType", DbType.String, OfferType);
                db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, Amount);
                db.AddInParameter(dbCommand, "@AvailableStartDate", DbType.DateTime, AvailableStartDate == DateTime.MinValue ? null : AvailableStartDate);
                db.AddInParameter(dbCommand, "@AvailableEndDate", DbType.DateTime, AvailableEndDate == DateTime.MinValue ? null : AvailableEndDate);
                db.AddInParameter(dbCommand, "@Printable", DbType.Boolean, Printable);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, CreatedBy);
                int iret = 0;
                using (TransactionScope scope = new TransactionScope())
                {
                    iret = db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
                
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertMasterOffer", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the master offer.
        /// </summary>
        /// <param name="MasterOfferId">The master offer identifier.</param>
        /// <param name="OfferType">Type of the offer.</param>
        /// <param name="Name">The name.</param>
        /// <param name="Description">The description.</param>
        /// <param name="AutoRedeem">The automatic redeem.</param>
        /// <param name="Amount">The amount.</param>
        /// <param name="AllowPartialRedemption">The allow partial redemption.</param>
        /// <param name="Active">if set to <c>true</c> [active].</param>
        /// <param name="printable">if set to <c>true</c> [printable].</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="AvailableStartDate">The available start date.</param>
        /// <param name="AvailableEndDate">The available end date.</param>
        /// <returns></returns>
        public bool UpdateMasterOffer(long MasterOfferId, string OfferType, string Name, string Description, bool? AutoRedeem, decimal Amount, bool? AllowPartialRedemption, bool Active, bool printable, string UpdatedBy, DateTime? AvailableStartDate, DateTime? AvailableEndDate)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferMaster_Update");
            try
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, MasterOfferId);
                db.AddInParameter(dbCommand, "@OfferType", DbType.String, OfferType);
                db.AddInParameter(dbCommand, "@Name", DbType.String, Name);
                db.AddInParameter(dbCommand, "@Description", DbType.String, Description);
                db.AddInParameter(dbCommand, "@AutoRedeem", DbType.Boolean, AutoRedeem);
                db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, Amount);
                db.AddInParameter(dbCommand, "@AllowPartialRedemption", DbType.Boolean, AllowPartialRedemption);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);
                db.AddInParameter(dbCommand, "@Printable", DbType.Boolean, printable);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
                db.AddInParameter(dbCommand, "@AvailableStartDate", DbType.DateTime, AvailableStartDate == DateTime.MinValue ? null : AvailableStartDate);
                db.AddInParameter(dbCommand, "@AvailableEndDate", DbType.DateTime, AvailableEndDate == DateTime.MinValue ? null : AvailableEndDate);

                using (TransactionScope scope = new TransactionScope())
                {
                    db.ExecuteScalar(dbCommand);
                    scope.Complete();
                }
                
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertMasterOffer", "ManageCampaignDAL", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Inserts the segment.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="SegmentName">Name of the segment.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        public long InsertSegment(long CampaignID, string SegmentName, string CreatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_Ins");
            try
            {
                db.AddInParameter(dbCommand, "@CampaignID", DbType.Int64, CampaignID);
                db.AddInParameter(dbCommand, "@SegmentName", DbType.String, SegmentName);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, CreatedBy);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertSegment", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the campaign.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="CampaignCode">The campaign code.</param>
        /// <param name="CampaignName">Name of the campaign.</param>
        /// <param name="visibleAfterDate">The visible after date.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        public bool UpdateCampaign(long CampaignID, string CampaignCode, string CampaignName, DateTime? visibleAfterDate, string CreatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Campaign_Upd");
            try
            {

                db.AddInParameter(dbCommand, "@CampaignID", DbType.Int64, CampaignID);
                db.AddInParameter(dbCommand, "@CampaignCode", DbType.String, CampaignCode);
                db.AddInParameter(dbCommand, "@CampaignName", DbType.String, CampaignName);
                db.AddInParameter(dbCommand, "@VisibleAfterDate", DbType.DateTime, visibleAfterDate == DateTime.MinValue ? null : visibleAfterDate);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, CreatedBy);
                db.ExecuteScalar(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateCampaign", "ManageCampaignDAL", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Updates the segment.
        /// </summary>
        /// <param name="SegmentIdID">The segment identifier identifier.</param>
        /// <param name="SegmentName">Name of the segment.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="active">The active.</param>
        /// <returns></returns>
        public bool UpdateSegment(long SegmentIdID, string SegmentName, string CreatedBy, bool? active = null)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_Upd");
            try
            {
                db.AddInParameter(dbCommand, "@SegmentID", DbType.Int64, SegmentIdID);
                db.AddInParameter(dbCommand, "@SegmentName", DbType.String, SegmentName);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, CreatedBy);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
                db.ExecuteScalar(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateSegment", "ManageCampaignDAL", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Clears the players from segment.
        /// </summary>
        /// <param name="SegmentIdID">The segment identifier identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public bool ClearPlayersFromSegment(long SegmentIdID, string UpdatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_ClearByID");
            try
            {
                db.AddInParameter(dbCommand, "@SegmentID", DbType.Int64, SegmentIdID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
                db.ExecuteScalar(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ClearSegment", "ManageCampaignDAL", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Inserts the offer master black out date.
        /// </summary>
        /// <param name="offerMasterId">The offer master identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        public bool InsertOfferMasterBlackOutDate(long offerMasterId, DateTime startDate, DateTime endDate, string CreatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterBlackOutDate_Ins");
            try
            {
                db.AddInParameter(dbCommand, "@OfferMasterId", DbType.Int64, offerMasterId);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, startDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, endDate);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, CreatedBy);
                db.ExecuteNonQuery(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOfferMasterBlackOutDate", "ManageCampaignDAL", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Updates the offer master black out date.
        /// </summary>
        /// <param name="blackoutDateId">The blackout date identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        public bool UpdateOfferMasterBlackOutDate(long blackoutDateId, DateTime startDate, DateTime endDate, string updatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterBlackOutDate_Upd");
            try
            {
                db.AddInParameter(dbCommand, "@BlackoutDateId", DbType.Int64, blackoutDateId);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, startDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, endDate);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
                db.ExecuteNonQuery(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOfferMasterBlackOutDate", "ManageCampaignDAL", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Inserts the update offer master property.
        /// </summary>
        /// <param name="offerMasterId">The offer master identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="status">if set to <c>true</c> [status].</param>
        /// <param name="user">The user.</param>
        /// <returns></returns>
        public bool InsertUpdateOfferMasterProperty(long offerMasterId, long propertyId, bool status, string user)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterProperty_IndsUpd");
            try
            {
                db.AddInParameter(dbCommand, "@OfferMasterId", DbType.Int64, offerMasterId);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "@Status", DbType.Boolean, status);
                db.AddInParameter(dbCommand, "@User", DbType.String, user);
                db.ExecuteNonQuery(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertUpdateOfferMasterProperty", "ManageCampaignDAL", ex.Message);
                return false;
            }
        }
        /// <summary>
        /// Deletes the campaign.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public bool DeleteCampaign(long CampaignID, string UpdatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Campaign_Del");
            try
            {
                db.AddInParameter(dbCommand, "@CampaignID", DbType.Int64, CampaignID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
                db.ExecuteNonQuery(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteCampaign", "ManageCampaignDAL", ex.Message);
                return false ;
            }
        }

        /// <summary>
        /// Deletes the segment.
        /// </summary>
        /// <param name="SegmentID">The segment identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public bool DeleteSegment(long SegmentID, string UpdatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_Del");
            try
            {
                db.AddInParameter(dbCommand, "@SegmentID", DbType.Int64, SegmentID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
                db.ExecuteNonQuery(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteSegment", "ManageCampaignDAL", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Deletes the master offer.
        /// </summary>
        /// <param name="OfferMasterID">The offer master identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public bool DeleteMasterOffer(long OfferMasterID, string UpdatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMaster_Del");
            try
            {
                db.AddInParameter(dbCommand, "@OfferMasterID", DbType.Int64, OfferMasterID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
                db.ExecuteNonQuery(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteMasterOffer", "ManageCampaignDAL", ex.Message);
                return false;
            }
        }
        

        #endregion
    }
}
