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
using Entity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using System.Transactions;
using System.Reflection;

namespace BUSINESS.DAL
{
    public class CampaignManagementDAL : ICampaignManagementDAL
    {
        #region "Member Variables"

        private const string XCCnnString = "HALOCoreCnnString";
        private const string CAMPAIGN_ID = "@CampaignID";
        private const string OFFER_MASTER_INSERT = "OFR.usp_UC_X_OfferMaster_Insert";
        private const string GET_SEGMENT_BY_ID = "OFR.USP_UC_X_Segment_GetByID";
        private const string FILTER_OFFERS = "OFR.USP_UC_X_Offer_FilterSearch";
        private const string SEGMENTID = "@SegmentID";
        private const string OFFERCODE = "@OfferCode";
        private const string OFFERNAME = "@OfferName";
        private const string OFFER_DESC = "@OfferDesc";
        private const string ALTER_DESC = "@AlterDesc";
        private const string STATUS = "@Status";
        private const string OFFERTYPE_ID = "@OfferTypeID";
        private const string DEFAULT_PROPERTY_ID = "@DefaultPropertyId";
        private const string DESCRIPTION = "@Description";
        private const string ALTER_DESCRIPTION = "@AlterDescription";
        private const string AMOUNT = "@Amount";
        private const string AVAILABLESTARTDATE = "@AvailableStartDate";
        private const string AVAILABLEENDDATE = "@AvailableEndDate";
        private const string PRINTABLE = "@Printable";
        private const string ALLOW_PART_REDEMPTION = "@AllowPartialRedemption";
        private const string ACTIVE = "@Active";
        private const string CREATEDBY = "@CreatedBy";
        private const string PROPERTYIDS = "@PropertyIDs";
        private const string ISRESERVE = "@IsReserve";
        private const string VISIBLE_BEFORE_DAYS = "@VisibleBeforeDays";
        private const string DISTRIBUTIONIDS = "@DistributionIDs";
        private const string DISCLAIMERID = "@DisclaimerID";
        private const string OFFERSUBTYPEID = "@OfferSubTypeID";
        private const string VALIDMONDAY = "@ValidMonday";
        private const string VALIDTUESDAY = "@ValidTuesday";
        private const string VALIDWEDNESDAY = "@ValidWednesday";
        private const string VALIDTHURSDAY = "@ValidThursday";
        private const string VALIDFRIDAY = "@ValidFriday";
        private const string VALIDSATURDAY = "@ValidSaturday";
        private const string VALIDSUNDAY = "@ValidSunday";
        private const string PACKAGEID = "@PackageID";
        private const string PROPERTYGROUPIDS = "@PropertyGroupIDs";
        private const string BARCODE = "@Barcode";
        private const string EXPIRATION_DATE = "@ExpirationDate";
        private const string EXPIRATION_DAYS = "@ExpiryDays";
        private const string EXPIRATION_HOURS = "@ExpiryHours";
        private const string ASSIGN_OFFER_TO_PLAYER = "ofr.usp_UC_PL_Offer_Insert_BySegmentID";
        private const string PLAYER_ID = "@PlayerID";
        private const string OUTLET_ID = "@OutletID";
        private const string PLAYER_MOD = "@PlayerMod";
        private const string GAMING_DATE = "@GamingDate";
        private const string TRANSACTION_DATE = "@TransactionDate";
        private const string PROPERTY_ID = "@PropertyID";
        private const string ROW_COUNT_OUT_PARAM = "RowCount";
        private const string AUTHORIZER_ID = "@authorizerID";
        private const string SOURCE = "@source";
        private const string ISPRIVATE = "@IsPrivate";

        #endregion

        #region Manage Campaign
        /// <summary>
        /// Gets all user associated properties.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        public DataSet GetAllUserAssociatedProperties(string userName, string propertyIDs)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_GetActive");
                db.AddInParameter(dbCommand, PROPERTYIDS, DbType.String, propertyIDs);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllUserAssociatedProperties", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }
        /// <summary>
        /// Gets the property and property group.
        /// </summary>
        /// <param name="OfferMasterID">The offer master identifier.</param>
        /// <param name="DisclaimerId">The disclaimer identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        public List<OfferProperty> GetPropAndPropGroup(long? OfferMasterID, long? DisclaimerId, string propertyIDs = "")
        {
            List<OfferProperty> lstProperty = new List<OfferProperty>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            try
            {
                dbCommand = db.GetStoredProcCommand("ofr.usp_UC_X_PropertyGroupProperty_Get");
                db.AddInParameter(dbCommand, "@OfferId", DbType.String, OfferMasterID);
                db.AddInParameter(dbCommand, "@DisclaimerId", DbType.String, DisclaimerId);
                if (propertyIDs != "" || propertyIDs != string.Empty)
                {
                    db.AddInParameter(dbCommand, PROPERTYIDS, DbType.String, propertyIDs);
                }
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new OfferProperty();
                        data.PropertyID = DataParser.GetSafeLong(reader, "Id", 0);
                        data.Name = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        data.IsGroup = DataParser.GetSafeBool(reader, "IsPropertyGroup", false);
                        if (data.IsGroup)
                            data.PropertyIDs = "PG_" + data.PropertyID;
                        else
                            data.PropertyIDs = "PP_" + data.PropertyID;
                        data.IsChecked = DataParser.GetSafeBool(reader, "Checked", false);
                        lstProperty.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropAndPropGroup", "CampaignManagementDAL", ex.Message);
            }

            lstProperty = lstProperty.OrderBy(x => x.Name).ToList();

            return lstProperty;
        }


        /// <summary>
        /// Gets the campaigns data.
        /// </summary>
        /// <param name="objCampaign">The object campaign.</param>
        /// <returns></returns>
        public List<Campaign> GetCampaignsData(Campaign objCampaign)
        {
            var result = new List<Campaign>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            string strPropertyIds = string.Join(",", objCampaign.ProperityList) == string.Empty ? null : string.Join(",", objCampaign.ProperityList);
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Campaign_FilterSearch");
            db.AddInParameter(dbCommand, "@CampaignCode", DbType.String, objCampaign.CampaignCode == string.Empty ? null : objCampaign.CampaignCode);
            db.AddInParameter(dbCommand, "@CampaignName", DbType.String, objCampaign.CampaignName == string.Empty ? null : objCampaign.CampaignName);
            db.AddInParameter(dbCommand, OFFERNAME, DbType.String, objCampaign.OfferName == string.Empty ? null : objCampaign.OfferName);
            db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, objCampaign.StartDate);
            db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, objCampaign.EndDate);
            db.AddInParameter(dbCommand, "@Properties", DbType.String, strPropertyIds);
            db.AddInParameter(dbCommand, "@Status", DbType.String, Convert.ToString(objCampaign.Status) == string.Empty ? null : Convert.ToString(objCampaign.Status));
            db.AddInParameter(dbCommand, "@Adgroups", DbType.String, objCampaign.AdGroups);
            db.AddInParameter(dbCommand, ISPRIVATE, DbType.Boolean, objCampaign.IsPrivate);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new Campaign();
                        data.CampaignID = DataParser.GetSafeLong(reader, "CampaignID", 0);
                        data.CampaignName = DataParser.GetSafeString(reader, "CampaignName", string.Empty);
                        data.IsExpired = DataParser.GetSafeBool(reader, "IsExpired", false);
                        data.Program = DataParser.GetSafeString(reader, "Program", null);
                        data.StartDate = DataParser.GetSafeDateTime(reader, "CampaignStartDate", DateTime.Now);
                        data.EndDate = DataParser.GetSafeDateTime(reader, "CampaignEndDate", DateTime.Now);
                        data.CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty);
                        data.ProperityList = DataParser.GetSafeString(reader, "Property", null);
                        data.Status = DataParser.GetSafeString(reader, "Status", string.Empty);
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCampaigns", "ManageCampaignDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the offer master maximum end date minimum start date by campaign identifier.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferMasterMaxEndDateMinStartDateByCampaignID(long CampaignID)
        {
            DataSet dsOfferMasterDates = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterMaxMinDate_ByCampaignID");
            db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, CampaignID);
            try
            {
                dsOfferMasterDates = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferMasterMaxEndDateMinStartDateByCampaignID", "CampaignManagementDAL", ex.Message);
            }
            return dsOfferMasterDates;
        }

        /// <summary>
        /// Gets all campaign list.
        /// </summary>
        /// <returns></returns>
        public List<Campaign> GetAllCampaignList()
        {
            var result = new List<Campaign>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Campaign_GetListAll");
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new Campaign
                        {
                            CampaignID = DataParser.GetSafeLong(reader, "CampaignID", 0),
                            CampaignName = DataParser.GetSafeString(reader, "CampaignName", string.Empty),
                            CampaignCode = DataParser.GetSafeString(reader, "CampaignCode", string.Empty),

                        };
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllCampaignList", "ManageCampaignDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the campaign details.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <returns></returns>
        public DataSet GetCampaignDetails(long CampaignID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Campaign_GetByID");
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.String, CampaignID);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCampaignCodes", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Gets the campaign offers.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <returns></returns>
        public DataSet GetCampaignOffers(long CampaignID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMaster_GetByCampaignID");
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.String, CampaignID);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCampaignOffers", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Gets the campaign offers by campaign and player identifier.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetCampaignOffersByCampaignAndPlayerID(long CampaignID, long PlayerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMaster_GetByCampaignAndPlayerID");
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, CampaignID);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCampaignOffers", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Inserts the campaign.
        /// </summary>
        /// <param name="objCamapign">The object camapign.</param>
        /// <returns></returns>
        public long InsertCampaign(Campaign objCamapign)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Campaign_Ins");
            try
            {
                if (objCamapign.CampaignID != 0)
                {
                    db.AddInParameter(dbCommand, "@CopiedCampaignID", DbType.Int64, objCamapign.CampaignID);
                    db.AddInParameter(dbCommand, PROPERTYIDS, DbType.String, objCamapign.ProperityList);
                }
                db.AddInParameter(dbCommand, "@CampaignName", DbType.String, objCamapign.CampaignName);
                db.AddInParameter(dbCommand, "@CampaignCode", DbType.String, objCamapign.CampaignCode);
                db.AddInParameter(dbCommand, "@CampaignStartDate", DbType.DateTime, objCamapign.StartDate);
                db.AddInParameter(dbCommand, "@CampaignEndDate", DbType.DateTime, objCamapign.EndDate);
                db.AddInParameter(dbCommand, "@CampaignStatusID", DbType.Int64, objCamapign.StatusID);
                db.AddInParameter(dbCommand, CREATEDBY, DbType.String, objCamapign.CreatedBy);

                db.AddInParameter(dbCommand, VISIBLE_BEFORE_DAYS, DbType.Int64, objCamapign.VisibleBeforeDays);
                db.AddInParameter(dbCommand, DISTRIBUTIONIDS, DbType.String, objCamapign.DistributionList);

                if (objCamapign.MiscellaneousCosts != null)
                    db.AddInParameter(dbCommand, "@MiscellaneousCosts", DbType.Decimal, objCamapign.MiscellaneousCosts);

                if (objCamapign.PrintPerPiece != null)
                    db.AddInParameter(dbCommand, "@PrintPerPiece", DbType.Decimal, objCamapign.PrintPerPiece);

                if (objCamapign.OverheadPerDay != null)
                    db.AddInParameter(dbCommand, "@OverheadPerDay", DbType.Decimal, objCamapign.OverheadPerDay);

                if (objCamapign.BudgetAllocated != null)
                    db.AddInParameter(dbCommand, "@BudgetAllocated", DbType.Decimal, objCamapign.BudgetAllocated);

                if (objCamapign.BudgetAllocated != null)
                    db.AddInParameter(dbCommand, "@EstimatedRevenue", DbType.Decimal, objCamapign.EstimatedRevenue);

                if (objCamapign.GamingTaxRate != null)
                    db.AddInParameter(dbCommand, "@GamingTaxRate", DbType.Decimal, objCamapign.GamingTaxRate);

                if (objCamapign.PostagePerPiece != null)
                    db.AddInParameter(dbCommand, "@PostagePerPiece", DbType.Decimal, objCamapign.PostagePerPiece);
                db.AddInParameter(dbCommand, "@Notes", DbType.String, objCamapign.Notes);
                db.AddInParameter(dbCommand, "@ProgramID", DbType.Int64, objCamapign.ProgramId);
                db.AddInParameter(dbCommand, PACKAGEID, DbType.Int64, objCamapign.PackageID);

                if (objCamapign.ReminderTypeId != null)
                    db.AddInParameter(dbCommand, "@ReminderTypeID", DbType.Int64, objCamapign.ReminderTypeId);

                long iret = 0;
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertCampaign", "CampaignManagementDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the campaign.
        /// </summary>
        /// <param name="objCamapign">The object camapign.</param>
        /// <returns></returns>
        public long UpdateCampaign(Campaign objCamapign)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Campaign_Upd");
            try
            {

                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.String, objCamapign.CampaignID);
                db.AddInParameter(dbCommand, "@CampaignName", DbType.String, objCamapign.CampaignName);
                db.AddInParameter(dbCommand, "@CampaignCode", DbType.String, objCamapign.CampaignCode);
                db.AddInParameter(dbCommand, "@CampaignStartDate", DbType.DateTime, objCamapign.StartDate);
                db.AddInParameter(dbCommand, "@CampaignEndDate", DbType.DateTime, objCamapign.EndDate);
                db.AddInParameter(dbCommand, "@CampaignStatusID", DbType.Int64, objCamapign.StatusID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objCamapign.UpdatedBy);

                db.AddInParameter(dbCommand, VISIBLE_BEFORE_DAYS, DbType.Int64, objCamapign.VisibleBeforeDays);
                db.AddInParameter(dbCommand, DISTRIBUTIONIDS, DbType.String, objCamapign.DistributionList);

                if (objCamapign.MiscellaneousCosts != null)
                    db.AddInParameter(dbCommand, "@MiscellaneousCosts", DbType.Decimal, objCamapign.MiscellaneousCosts);

                if (objCamapign.PrintPerPiece != null)
                    db.AddInParameter(dbCommand, "@PrintPerPiece", DbType.Decimal, objCamapign.PrintPerPiece);

                if (objCamapign.OverheadPerDay != null)
                    db.AddInParameter(dbCommand, "@OverheadPerDay", DbType.Decimal, objCamapign.OverheadPerDay);

                if (objCamapign.BudgetAllocated != null)
                    db.AddInParameter(dbCommand, "@BudgetAllocated", DbType.Decimal, objCamapign.BudgetAllocated);

                if (objCamapign.EstimatedRevenue != null)
                    db.AddInParameter(dbCommand, "@EstimatedRevenue", DbType.Decimal, objCamapign.EstimatedRevenue);

                if (objCamapign.GamingTaxRate != null)
                    db.AddInParameter(dbCommand, "@GamingTaxRate", DbType.Decimal, objCamapign.GamingTaxRate);

                if (objCamapign.PostagePerPiece != null)
                    db.AddInParameter(dbCommand, "@PostagePerPiece", DbType.Decimal, objCamapign.PostagePerPiece);

                db.AddInParameter(dbCommand, "@Notes", DbType.String, objCamapign.Notes);
                db.AddInParameter(dbCommand, "@ProgramID", DbType.Int64, objCamapign.ProgramId);
                db.AddInParameter(dbCommand, PACKAGEID, DbType.Int64, objCamapign.PackageID);
                db.AddInParameter(dbCommand, "@ReminderTypeID", DbType.Int64, objCamapign.ReminderTypeId);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, objCamapign.PropertyID);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateCampaign", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Voids the by offer campaign identifier.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="loginName">Name of the login.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        public long VoidByOfferCampaignId(long CampaignID, long PlayerID, string loginName, long? sourcePropertyID, string userId, string authorizerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_PL_Offer_VoidByOfferCampaignId");
            try
            {
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, CampaignID);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, CREATEDBY, DbType.String, loginName);
                db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
                db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, sourcePropertyID);
                db.AddInParameter(dbCommand, "@userId", DbType.String, userId);
                db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
                db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("VoidByOfferCampaignId", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Voids the by offer all player campaign identifier.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="loginName">Name of the login.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        public long VoidByOfferAllPlayerCampaignId(long CampaignID, string loginName, long? sourcePropertyID, string userId, string authorizerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_PL_Offer_AllPlayer_VoidByOfferCampaignId");
            try
            {
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, CampaignID);
                db.AddInParameter(dbCommand, CREATEDBY, DbType.String, loginName);
                db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
                db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, sourcePropertyID);
                db.AddInParameter(dbCommand, "@userId", DbType.String, userId);
                db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
                db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("VoidByOfferCampaignId", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Inserts the update bco package.
        /// </summary>
        /// <param name="bcoPackages">The bco packages.</param>
        /// <param name="loginName">Name of the login.</param>
        /// <returns></returns>
        public bool InsertUpdateBCOPackage(List<CampaignBCOPackage> bcoPackages, string loginName)
        {
            bool result = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                using (DbConnection conn = db.CreateConnection())
                {
                    conn.Open();
                    DbTransaction trans = conn.BeginTransaction();
                    try
                    {
                        foreach (var package in bcoPackages)
                        {
                            DbCommand dbCommand = package.Mode == "Edit" ? db.GetStoredProcCommand("OFR.usp_UC_X_Package_Update") : db.GetStoredProcCommand("OFR.usp_UC_X_Package_Insert");
                            if (package.Mode == "Edit")
                            {
                                db.AddInParameter(dbCommand, "@ID", DbType.Int64, package.PackageId);
                                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, loginName);
                            }
                            else
                            {
                                db.AddInParameter(dbCommand, CREATEDBY, DbType.String, loginName);
                            }
                            db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, package.CampaignId);
                            db.AddInParameter(dbCommand, "@Name", DbType.String, package.Name);

                            db.AddInParameter(dbCommand, DESCRIPTION, DbType.String, package.Description);
                            db.AddInParameter(dbCommand, "@Disclaimer", DbType.String, package.Disclaimer);
                            db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, package.StartDate);
                            db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, package.EndDate);
                            db.AddInParameter(dbCommand, "@DisplayStartDate", DbType.DateTime, package.DisplayStartDate);
                            db.AddInParameter(dbCommand, "@DisplayEndDate", DbType.DateTime, package.DisplayEndDate);
                            db.AddInParameter(dbCommand, "@FriendlyDate", DbType.String, package.FriendlyDate);
                            db.AddInParameter(dbCommand, ACTIVE, DbType.Boolean, package.Active);
                            var id = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                            result = id > 0;
                        }
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        result = false;

                        ErrorLoggerDAL.ErrorLog("GetPackageType- Transaction", "ManageCampaignDAL", ex.Message);
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPackageType", "ManageCampaignDAL", ex.Message);
            }
            return result;
        }

        #endregion

        #region Manage Segment
        /// <summary>
        /// Gets the segment by campaign.
        /// </summary>
        /// <param name="objSegment">The object segment.</param>
        /// <returns></returns>
        public List<Segment> GetSegmentByCampaign(Segment objSegment)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new List<Segment>();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_FilterSearch");
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objSegment.CampaignID);
                db.AddInParameter(dbCommand, "@SegmentName", DbType.String, objSegment.SegmentName == string.Empty ? null : objSegment.SegmentName);
                db.AddInParameter(dbCommand, "@IsActive", DbType.String, objSegment.IsActive == string.Empty ? null : objSegment.IsActive);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new Segment
                        {
                            SegmentID = DataParser.GetSafeLong(reader, "SegmentID", 0),
                            SegmentName = DataParser.GetSafeString(reader, "SegmentName", string.Empty),
                            IsExpired = DataParser.GetSafeBool(reader, "IsExpired", false),

                        };
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSegmentByCampaign", "CampaignManagementDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the segments by campaign identifier all.
        /// </summary>
        /// <param name="CampaignId">The campaign identifier.</param>
        /// <returns></returns>
        public List<Segment> GetSegmentsByCampaignIdAll(long CampaignId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new List<Segment>();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_ListSegmentByCampaignAll");
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, CampaignId);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new Segment
                        {
                            SegmentID = DataParser.GetSafeLong(reader, "SegmentID", 0),
                            CampaignID = DataParser.GetSafeLong(reader, "CampaignID", 0),
                            SegmentName = DataParser.GetSafeString(reader, "SegmentName", string.Empty),

                        };
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSegmentsByCampaignIdAll", "CampaignManagementDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the segment by segment identifier.
        /// </summary>
        /// <param name="objSegment">The object segment.</param>
        /// <returns></returns>
        public DataSet GetSegmentBySegmentID(Segment objSegment)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsSegment = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand(GET_SEGMENT_BY_ID);
                db.AddInParameter(dbCommand, SEGMENTID, DbType.String, objSegment.SegmentID);
                db.AddInParameter(dbCommand, DEFAULT_PROPERTY_ID, DbType.Int64, objSegment.PropertyId);
                dsSegment = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return dsSegment;
        }

        /// <summary>
        /// Gets the segment by segment.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="SegmentId">The segment identifier.</param>
        /// <param name="status">The status.</param>
        /// <returns></returns>
        public DataSet GetSegmentBySegment(List<long> CampaignID, long SegmentId, string status)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            string strCampaignIDs = string.Join(",", CampaignID);
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_Get");
                db.AddInParameter(dbCommand, "@CampaignIDs", DbType.String, strCampaignIDs);
                db.AddInParameter(dbCommand, "@SegmentName", DbType.String, SegmentId);
                db.AddInParameter(dbCommand, "@IsActive", DbType.String, status);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSegmentByCampaign", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Clears the players from segment.
        /// </summary>
        /// <param name="SegmentIdID">The segment identifier identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public long ClearPlayersFromSegment(long SegmentIdID, string UpdatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_ClearByID");
            try
            {
                int iret = 0;
                db.AddInParameter(dbCommand, SEGMENTID, DbType.Int64, SegmentIdID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ClearSegment", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Inserts the segment.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="SegmentName">Name of the segment.</param>
        /// <param name="Active">The active.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        public long InsertSegment(long CampaignID, string SegmentName, string Active, string CreatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_Ins");
            try
            {
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, CampaignID);
                db.AddInParameter(dbCommand, "@SegmentName", DbType.String, SegmentName);
                db.AddInParameter(dbCommand, ACTIVE, DbType.String, Active);
                db.AddInParameter(dbCommand, CREATEDBY, DbType.String, CreatedBy);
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
        /// Updates the segment.
        /// </summary>
        /// <param name="SegmentIdID">The segment identifier identifier.</param>
        /// <param name="SegmentName">Name of the segment.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="active">The active.</param>
        /// <returns></returns>
        public long UpdateSegment(long SegmentIdID, string SegmentName, string UpdatedBy, string active)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Segment_Upd");
            try
            {
                db.AddInParameter(dbCommand, SEGMENTID, DbType.Int64, SegmentIdID);
                db.AddInParameter(dbCommand, "@SegmentName", DbType.String, SegmentName);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
                db.AddInParameter(dbCommand, ACTIVE, DbType.String, active);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateSegment", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        #endregion

        #region Manage Players
        /// <summary>
        /// Gets the plyers by segment.
        /// </summary>
        /// <param name="objPlyers">The object plyers.</param>
        /// <returns></returns>
        public DataSet GetPlyersBySegment(PlyersOffer objPlyers)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DataSet ds = null;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_PlayerOffer_FilterSearch");
                db.AddInParameter(dbCommand, SEGMENTID, DbType.Int64, objPlyers.SegmentID);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.String, objPlyers.PlayerId == string.Empty ? null : objPlyers.PlayerId);
                db.AddInParameter(dbCommand, "@IsActive", DbType.String, objPlyers.IsActive == string.Empty ? null : objPlyers.IsActive);
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlyersBySegment", "ManageCampaignDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the player offer by segment identifier.
        /// </summary>
        /// <param name="objPlyers">The object plyers.</param>
        /// <returns></returns>
        public DataSet GetPlayerOfferBySegmentID(PlyersOffer objPlyers)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DataSet ds = null;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_PL_PlayerOffer_BySegmentID");
                db.AddInParameter(dbCommand, SEGMENTID, DbType.Int64, objPlyers.SegmentID);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.String, objPlyers.PlayerId == string.Empty ? null : objPlyers.PlayerId);
                db.AddInParameter(dbCommand, "@IsActive", DbType.String, objPlyers.IsActive == string.Empty ? null : objPlyers.IsActive);
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerOfferBySegmentID", "ManageCampaignDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the player offer by campaign identifier.
        /// </summary>
        /// <param name="objPlyers">The object plyers.</param>
        /// <returns></returns>
        public DataSet GetPlayerOfferByCampaignID(PlyersOffer objPlyers)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DataSet ds = null;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_PL_PlayerOffer_ByCampaignID");
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objPlyers.SegmentID);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.String, objPlyers.PlayerId == string.Empty ? null : objPlyers.PlayerId);
                db.AddInParameter(dbCommand, "@IsActive", DbType.String, objPlyers.IsActive == string.Empty ? null : objPlyers.IsActive);
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerOfferBySegmentID", "ManageCampaignDAL", ex.Message);
            }
            return ds;
        }
        /// <summary>
        /// Gets the player offer by identifier.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <returns></returns>
        public DataSet GetPlayerOfferByID(long PlayerOfferID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_PlayerOffer_GetByID");
                db.AddInParameter(dbCommand, "@PlayerOfferID", DbType.Int64, PlayerOfferID);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerOfferByID", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Determines whether [is barcode exists] [the specified barcode].
        /// </summary>
        /// <param name="barcode">The barcode.</param>
        /// <param name="playerOfferID">The player offer identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is barcode exists] [the specified barcode]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsBarcodeExists(string barcode, long? playerOfferID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            bool isExists = false;
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_PL_Barcode_IsExist");
                db.AddInParameter(dbCommand, BARCODE, DbType.AnsiString, barcode);
                db.AddInParameter(dbCommand, "@PlayerOfferID", DbType.AnsiString, playerOfferID);
                return isExists = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsBarcodeExists", "CampaignManagementDAL", ex.Message);
            }
            return isExists;
        }

        /// <summary>
        /// Updates the offer player detail.
        /// </summary>
        /// <param name="objPlyersOffer">The object plyers offer.</param>
        /// <returns></returns>
        public long UpdateOfferPlayerDetail(PlyersOffer objPlyersOffer)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_PlayerOffer_Update");
            try
            {
                db.AddInParameter(dbCommand, "@PlayerOfferID", DbType.Int64, objPlyersOffer.PlayerOfferID);
                db.AddInParameter(dbCommand, "@PlayerOfferBarCode", DbType.String, objPlyersOffer.PlayerOfferBarCodeValue);
                db.AddOutParameter(dbCommand, "@OfferPrinted", DbType.Int32, 1);

                db.ExecuteNonQuery(dbCommand);

                string output = db.GetParameterValue(dbCommand, "@OfferPrinted").ToString();
                int iret = Convert.ToInt32(output);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOfferPlayerDetail", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        public DataSet getPlayerInfo(string str_UniversalPlayerID)
        {
            bool isArchivedAccount = false;
            DataSet dsComp = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_PL_Player_Get");
                _db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, str_UniversalPlayerID);
                _db.AddInParameter(dbCommand, "@IncludeArchived", DbType.Boolean, isArchivedAccount);
                if (str_UniversalPlayerID != "")
                {

                    dsComp = _db.ExecuteDataSet(dbCommand);
                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerInfo", "ManageCampaignDAL", ex.Message);
            }

            return dsComp;
        }

        /// <summary>
        /// Usps the uc pl offer insert.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="segmentID">The segment identifier.</param>
        /// <param name="playerMod">The player mod.</param>
        /// <param name="outletID">The outlet identifier.</param>
        /// <param name="gamingDate">The gaming date.</param>
        /// <param name="transactionDate">The transaction date.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="barcode">The barcode.</param>
        /// <returns></returns>
        public int AssignOfferToPlayer(long playerID, long segmentID, long playerMod, long propertyId, long? outletID = null, DateTime? gamingDate = null, DateTime? transactionDate = null, string updatedBy = null, string barcode = null, string authorizerid = null)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand(ASSIGN_OFFER_TO_PLAYER);
            try
            {
                db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerID);
                db.AddInParameter(dbCommand, SEGMENTID, DbType.Int64, segmentID);
                db.AddInParameter(dbCommand, OUTLET_ID, DbType.Int64, outletID);
                db.AddInParameter(dbCommand, PLAYER_MOD, DbType.Int64, playerMod);
                db.AddInParameter(dbCommand, GAMING_DATE, DbType.DateTime, gamingDate);
                db.AddInParameter(dbCommand, TRANSACTION_DATE, DbType.DateTime, transactionDate);
                db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, CREATEDBY, DbType.AnsiString, updatedBy);
                db.AddInParameter(dbCommand, AUTHORIZER_ID, DbType.String, authorizerid);
                db.AddInParameter(dbCommand, SOURCE, DbType.String, GlobalConstants.WebApp);
                db.AddOutParameter(dbCommand, ROW_COUNT_OUT_PARAM, DbType.Int16, Int16.MaxValue);

                int impactedRows = 0;
                db.ExecuteNonQuery(dbCommand);
                string output = db.GetParameterValue(dbCommand, ROW_COUNT_OUT_PARAM).ToString();
                impactedRows = Convert.ToInt16(output);

                return impactedRows;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return 0;
            }
        }

        #endregion

        #region Manage Master Offers
        /// <summary>
        /// Gets the type of the offer.
        /// </summary>
        /// <param name="offerTypeID">The offer type identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferType(long? offerTypeID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new DataSet();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferType_Get");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, offerTypeID);
                result = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferType", "ManageCampaignDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the offer detailby offer identifier.
        /// </summary>
        /// <param name="objofferDetails">The objoffer details.</param>
        /// <returns></returns>
        public DataSet GetOfferDetailbyOfferId(OfferDetails objofferDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsSegment = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferProperty_GetByOffferID");
                db.AddInParameter(dbCommand, "@OfferID", DbType.String, objofferDetails.OfferID);
                dsSegment = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferDetailbyOfferId", "CampaignManagementDAL", ex.Message);
            }
            return dsSegment;
        }

        /// <summary>
        /// Gets the master offers by segment.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public List<OfferDetails> GetMasterOffersBySegment(OfferDetails objOfferDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new List<OfferDetails>();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand(FILTER_OFFERS);
                db.AddInParameter(dbCommand, SEGMENTID, DbType.Int64, objOfferDetails.SegmentID);
                db.AddInParameter(dbCommand, OFFERTYPE_ID, DbType.Int64, objOfferDetails.OfferTypeID);
                db.AddInParameter(dbCommand, DEFAULT_PROPERTY_ID, DbType.Int64, string.IsNullOrEmpty(objOfferDetails.Property) ? 0 : Convert.ToInt64(objOfferDetails.Property));
                db.AddInParameter(dbCommand, OFFER_DESC, DbType.String, objOfferDetails.OfferDescription == string.Empty ? null : objOfferDetails.OfferDescription);
                db.AddInParameter(dbCommand, ALTER_DESC, DbType.String, objOfferDetails.AlternateDescription == string.Empty ? null : objOfferDetails.AlternateDescription);
                db.AddInParameter(dbCommand, STATUS, DbType.String, objOfferDetails.Status == string.Empty ? null : objOfferDetails.Status);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new OfferDetails
                        {
                            OfferID = DataParser.GetSafeLong(reader, "ID", 0),
                            OfferName = DataParser.GetSafeString(reader, "OfferName", string.Empty),
                            IsExpired = DataParser.GetSafeBool(reader, "IsExpired", false),
                            OfferCode = DataParser.GetSafeString(reader, "OfferCode", string.Empty),
                            OfferType = DataParser.GetSafeString(reader, "OfferType", string.Empty),
                            OfferSubType = DataParser.GetSafeString(reader, "OfferSubType", string.Empty),
                            Property = DataParser.GetSafeString(reader, "Property", string.Empty),
                            StartDate = DataParser.GetSafeDateTime(reader, "ValidFrom", DateTime.MinValue),
                            EndDate = DataParser.GetSafeDateTime(reader, "ValidTo", DateTime.MinValue),
                            IsPrivate = DataParser.GetSafeBool(reader, "IsPrivate", false)
                        };
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the master offers by campaign.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public List<OfferDetails> GetMasterOffersByCampaign(OfferDetails objOfferDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new List<OfferDetails>();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Offer_FilterSearch_CampaignID");
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objOfferDetails.CampaignID);
                db.AddInParameter(dbCommand, OFFERTYPE_ID, DbType.Int64, objOfferDetails.OfferTypeID);
                db.AddInParameter(dbCommand, "@OfferDesc", DbType.String, objOfferDetails.OfferDescription == string.Empty ? null : objOfferDetails.OfferDescription);
                db.AddInParameter(dbCommand, "@AlterDesc", DbType.String, objOfferDetails.AlternateDescription == string.Empty ? null : objOfferDetails.AlternateDescription);
                db.AddInParameter(dbCommand, "@Status", DbType.String, objOfferDetails.Status == string.Empty ? null : objOfferDetails.Status);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new OfferDetails
                        {
                            OfferID = DataParser.GetSafeLong(reader, "ID", 0),
                            OfferName = DataParser.GetSafeString(reader, "OfferName", string.Empty),
                            IsExpired = DataParser.GetSafeBool(reader, "IsExpired", false),
                            OfferCode = DataParser.GetSafeString(reader, "OfferCode", string.Empty),
                            OfferType = DataParser.GetSafeString(reader, "OfferType", string.Empty),
                            OfferSubType = DataParser.GetSafeString(reader, "OfferSubType", string.Empty),
                            Property = DataParser.GetSafeString(reader, "Property", string.Empty),
                            StartDate = DataParser.GetSafeDateTime(reader, "ValidFrom", DateTime.MinValue),
                            SegmentName = DataParser.GetSafeString(reader, "SegmentName", string.Empty),
                            EndDate = DataParser.GetSafeDateTime(reader, "ValidTo", DateTime.MinValue),
                            IsPrivate = DataParser.GetSafeBool(reader, "IsPrivate", false),
                            SegmentID = DataParser.GetSafeLong(reader, "SegmentID", 0)
                        };
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMasterOffersBySegment", "ManageCampaignDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the master offers by campaign data set.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public DataSet GetMasterOffersByCampaignDataSet(OfferDetails objOfferDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DataSet ds = new DataSet();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Offer_FilterSearch_CampaignID");
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objOfferDetails.CampaignID);
                db.AddInParameter(dbCommand, OFFERTYPE_ID, DbType.Int64, objOfferDetails.OfferTypeID);
                db.AddInParameter(dbCommand, "@OfferDesc", DbType.String, objOfferDetails.OfferDescription == string.Empty ? null : objOfferDetails.OfferDescription);
                db.AddInParameter(dbCommand, "@AlterDesc", DbType.String, objOfferDetails.AlternateDescription == string.Empty ? null : objOfferDetails.AlternateDescription);
                db.AddInParameter(dbCommand, "@Status", DbType.String, objOfferDetails.Status == string.Empty ? null : objOfferDetails.Status);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMasterOffersBySegment", "ManageCampaignDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the master offers list by segment identifier.
        /// </summary>
        /// <param name="SegmnetId">The segmnet identifier.</param>
        /// <returns></returns>
        public List<OfferDetails> GetMasterOffersListBySegmentID(long SegmnetId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new List<OfferDetails>();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Offer_ListOffersBySegmentAll");
                db.AddInParameter(dbCommand, SEGMENTID, DbType.Int64, SegmnetId);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            var data = new OfferDetails
                            {
                                OfferID = DataParser.GetSafeLong(dataReader, "ID", 0),
                                OfferName = DataParser.GetSafeString(dataReader, "OfferName", string.Empty),
                                OfferCode = DataParser.GetSafeString(dataReader, "OfferCode", string.Empty),
                                SegmentID = DataParser.GetSafeLong(dataReader, "SegmentID", 0),
                                CampaignID = DataParser.GetSafeLong(dataReader, "CampaignID", 0),
                                IsPrivate = DataParser.GetSafeBool(dataReader, "IsPrivate", false)
                            };
                            result.Add(data);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMasterOffersListBySegmentID", "ManageCampaignDAL", ex.Message);
            }
            return result;
        }



        /// <summary>
        /// Inserts the master offer details.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public long InsertMasterOfferDetails(OfferDetails objOfferDetails)
        {
            long value = InserMasterOffer(objOfferDetails);
            long value1 = 0;
            if (value > 0)
            {
                objOfferDetails.OfferMasterExDetails.OfferMasterID = value;
                value1 = InserMasterOfferEx(objOfferDetails.OfferMasterExDetails);
            }
            return value;
        }

        /// <summary>
        /// Insers the master offer.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        private long InserMasterOffer(OfferDetails objOfferDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand(OFFER_MASTER_INSERT);
            try
            {
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objOfferDetails.CampaignID);
                db.AddInParameter(dbCommand, SEGMENTID, DbType.Int64, objOfferDetails.SegmentID);
                db.AddInParameter(dbCommand, OFFERCODE, DbType.String, objOfferDetails.OfferCode);
                db.AddInParameter(dbCommand, OFFERNAME, DbType.String, objOfferDetails.OfferName);
                db.AddInParameter(dbCommand, OFFERTYPE_ID, DbType.String, objOfferDetails.OfferTypeID);
                db.AddInParameter(dbCommand, DESCRIPTION, DbType.String, objOfferDetails.OfferDescription);
                db.AddInParameter(dbCommand, ALTER_DESCRIPTION, DbType.String, objOfferDetails.AlternateDescription);
                db.AddInParameter(dbCommand, AMOUNT, DbType.Decimal, objOfferDetails.Amount);
                db.AddInParameter(dbCommand, AVAILABLESTARTDATE, DbType.DateTime, objOfferDetails.AvailableStartDateTime);
                db.AddInParameter(dbCommand, AVAILABLEENDDATE, DbType.DateTime, objOfferDetails.AvailableEndDateTime);
                db.AddInParameter(dbCommand, PRINTABLE, DbType.Boolean, objOfferDetails.Printable);
                db.AddInParameter(dbCommand, ALLOW_PART_REDEMPTION, DbType.Boolean, objOfferDetails.AllowPartialRedemption);
                db.AddInParameter(dbCommand, ACTIVE, DbType.String, objOfferDetails.Status);
                db.AddInParameter(dbCommand, CREATEDBY, DbType.String, objOfferDetails.CreatedBy);
                db.AddInParameter(dbCommand, PROPERTYIDS, DbType.String, objOfferDetails.ProperityList);
                db.AddInParameter(dbCommand, ISRESERVE, DbType.Boolean, objOfferDetails.Reservable);
                db.AddInParameter(dbCommand, VISIBLE_BEFORE_DAYS, DbType.Int64, objOfferDetails.VisibleBeforeDays);
                db.AddInParameter(dbCommand, DISTRIBUTIONIDS, DbType.String, objOfferDetails.DistributionList);
                db.AddInParameter(dbCommand, DISCLAIMERID, DbType.Int64, objOfferDetails.DisclaimerID);
                db.AddInParameter(dbCommand, OFFERSUBTYPEID, DbType.Int64, objOfferDetails.OfferSubTypeID);
                db.AddInParameter(dbCommand, VALIDMONDAY, DbType.Boolean, objOfferDetails.MondayEnabled);
                db.AddInParameter(dbCommand, VALIDTUESDAY, DbType.Boolean, objOfferDetails.TuesdayEnabled);
                db.AddInParameter(dbCommand, VALIDWEDNESDAY, DbType.Boolean, objOfferDetails.WednesdayEnabled);
                db.AddInParameter(dbCommand, VALIDTHURSDAY, DbType.Boolean, objOfferDetails.ThursdayEnabled);
                db.AddInParameter(dbCommand, VALIDFRIDAY, DbType.Boolean, objOfferDetails.FridayEnabled);
                db.AddInParameter(dbCommand, VALIDSATURDAY, DbType.Boolean, objOfferDetails.SaturdayEnabled);
                db.AddInParameter(dbCommand, VALIDSUNDAY, DbType.Boolean, objOfferDetails.SundayEnabled);
                db.AddInParameter(dbCommand, PACKAGEID, DbType.Int64, objOfferDetails.PackageID);
                db.AddInParameter(dbCommand, PROPERTYGROUPIDS, DbType.String, objOfferDetails.PropertyGroupIDs);
                db.AddInParameter(dbCommand, BARCODE, DbType.String, objOfferDetails.Barcode);
                db.AddInParameter(dbCommand, EXPIRATION_DATE, DbType.DateTime, objOfferDetails.ExpirationDate);
                db.AddInParameter(dbCommand, EXPIRATION_DAYS, DbType.Byte, objOfferDetails.ExpirationDays);
                db.AddInParameter(dbCommand, EXPIRATION_HOURS, DbType.Byte, objOfferDetails.ExpirationHours);
                db.AddInParameter(dbCommand, ISPRIVATE, DbType.Boolean, objOfferDetails.IsPrivate);
                long masterOfferId = 0;
                using (TransactionScope scope = new TransactionScope())
                {
                    masterOfferId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                    scope.Complete();
                }

                return masterOfferId;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertMasterOffer", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Insers the master offer ex.
        /// </summary>
        /// <param name="objOfferMaster">The object offer master.</param>
        /// <returns></returns>
        private long InserMasterOfferEx(OfferMasterEx objOfferMaster)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterEx_Ins");
            try
            {
                db.AddInParameter(dbCommand, "@OfferMasterID", DbType.Int64, objOfferMaster.OfferMasterID);
                db.AddInParameter(dbCommand, "@EventCode", DbType.String, objOfferMaster.EventCode);
                db.AddInParameter(dbCommand, "@GeneralOffer", DbType.Boolean, objOfferMaster.GeneralOffer);
                db.AddInParameter(dbCommand, "@GeneralOfferBarcode", DbType.String, objOfferMaster.GeneralOfferBarcode);
                db.AddInParameter(dbCommand, "@ProgramID", DbType.Int64, objOfferMaster.ProgramID);
                db.AddInParameter(dbCommand, "@FriendlyName", DbType.String, objOfferMaster.FriendlyName);
                db.AddInParameter(dbCommand, "@FriendlyDescription", DbType.String, objOfferMaster.FriendlyDescription);
                db.AddInParameter(dbCommand, "@FriendlyStartDate", DbType.String, objOfferMaster.FriendlyStartDate);
                db.AddInParameter(dbCommand, "@FriendlyDisclaimer", DbType.String, objOfferMaster.FriendlyDisclaimer);
                db.AddInParameter(dbCommand, "@PIN", DbType.Boolean, objOfferMaster.PIN);
                db.AddInParameter(dbCommand, "@RatedPlay", DbType.Boolean, objOfferMaster.RatedPlay);
                db.AddInParameter(dbCommand, "@ReqOfferRedemption", DbType.Boolean, objOfferMaster.ReqOfferRedemption);
                db.AddInParameter(dbCommand, "@NCAEarnRate", DbType.Decimal, objOfferMaster.NCAEarnRate);
                db.AddInParameter(dbCommand, "@PostingDate", DbType.DateTime, objOfferMaster.PostingDate);
                db.AddInParameter(dbCommand, "@FinalDate", DbType.DateTime, objOfferMaster.FinalDate);
                db.AddInParameter(dbCommand, "@DisplayBCO", DbType.Boolean, objOfferMaster.DisplayBCO);
                db.AddInParameter(dbCommand, "@PrintBCO", DbType.Boolean, objOfferMaster.PrintBCO);
                db.AddInParameter(dbCommand, "@DNDReasonID", DbType.Double, objOfferMaster.DNDReasonID);
                db.AddInParameter(dbCommand, "@DNPReasonID", DbType.Double, objOfferMaster.DNPReasonID);
                db.AddInParameter(dbCommand, "@BookingTypeID", DbType.Double, objOfferMaster.BookingTypeID);
                db.AddInParameter(dbCommand, "@BookingPhoneNumber", DbType.String, objOfferMaster.BookingPhoneNumber);
                db.AddInParameter(dbCommand, "@BookingPhoneExt", DbType.String, objOfferMaster.BookingPhoneExt);
                db.AddInParameter(dbCommand, "@OnlineOnly", DbType.Boolean, objOfferMaster.OnlineOnly);
                db.AddInParameter(dbCommand, "@ResnetCode", DbType.String, objOfferMaster.ResnetCode);
                db.AddInParameter(dbCommand, "@DaysToQualify", DbType.Int64, objOfferMaster.DaysToQualify);
                db.AddInParameter(dbCommand, "@Increment", DbType.Decimal, objOfferMaster.Increment);
                db.AddInParameter(dbCommand, "@MaxGuests", DbType.Int64, objOfferMaster.MaxGuests);
                db.AddInParameter(dbCommand, "@PlayAmount", DbType.Decimal, objOfferMaster.PlayAmount);
                db.AddInParameter(dbCommand, "@YieldRank", DbType.String, objOfferMaster.YieldRank);
                db.AddInParameter(dbCommand, "@BillingDepartment", DbType.String, objOfferMaster.BillingDepartment);
                db.AddInParameter(dbCommand, "@GroupCode", DbType.String, objOfferMaster.GroupCode);
                db.AddInParameter(dbCommand, "@Multiplier", DbType.String, objOfferMaster.Multiplier);
                db.AddInParameter(dbCommand, "@MysteryPrize", DbType.String, objOfferMaster.MysteryPrize);
                db.AddInParameter(dbCommand, "@SweepTakes", DbType.String, objOfferMaster.SweepTakes);
                db.AddInParameter(dbCommand, "@Entries", DbType.String, objOfferMaster.Entries);
                db.AddInParameter(dbCommand, "@EarnPoints", DbType.String, objOfferMaster.EarnPoints);
                db.AddInParameter(dbCommand, "@EBonusCode", DbType.String, objOfferMaster.EBonusCode);
                db.AddInParameter(dbCommand, "@DaysToExpire", DbType.String, objOfferMaster.DaysToExpire);
                db.AddInParameter(dbCommand, "@CreditType", DbType.String, objOfferMaster.CreditType);
                db.AddInParameter(dbCommand, "@GetAmount", DbType.Decimal, objOfferMaster.GetAmount);
                db.AddInParameter(dbCommand, "@BarCode", DbType.Boolean, objOfferMaster.BarCode);
                long iret = 0;
                iret = Convert.ToInt64(db.ExecuteNonQuery(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOfferMasterEx", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the master offer details.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public long UpdateMasterOfferDetails(OfferDetails objOfferDetails)
        {
            long value = UpdateMasterOffer(objOfferDetails);
            if (value > 0)
            {
                value = UpdateOfferMasterEx(objOfferDetails.OfferMasterExDetails);
            }
            return value;
        }

        /// <summary>
        /// Updates the master offer details campaign.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public long UpdateMasterOfferDetailsCampaign(OfferDetails objOfferDetails)
        {
            long value = UpdateMasterOfferCampaign(objOfferDetails);
            if (value > 0)
            {
                value = UpdateOfferMasterExCampaign(objOfferDetails.OfferMasterExDetails);
            }
            return value;
        }

        /// <summary>
        /// Updates the master offer.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        private long UpdateMasterOffer(OfferDetails objOfferDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferMaster_Update");
            try
            {
                db.AddInParameter(dbCommand, "@OfferID", DbType.Int64, objOfferDetails.OfferID);
                db.AddInParameter(dbCommand, OFFERCODE, DbType.String, objOfferDetails.OfferCode);
                db.AddInParameter(dbCommand, OFFERNAME, DbType.String, objOfferDetails.OfferName);
                db.AddInParameter(dbCommand, DESCRIPTION, DbType.String, objOfferDetails.OfferDescription);
                db.AddInParameter(dbCommand, ALTER_DESCRIPTION, DbType.String, objOfferDetails.AlternateDescription);
                db.AddInParameter(dbCommand, OFFERTYPE_ID, DbType.String, objOfferDetails.OfferTypeID);
                db.AddInParameter(dbCommand, AMOUNT, DbType.Decimal, objOfferDetails.Amount);
                db.AddInParameter(dbCommand, AVAILABLESTARTDATE, DbType.DateTime, objOfferDetails.AvailableStartDateTime);
                db.AddInParameter(dbCommand, AVAILABLEENDDATE, DbType.DateTime, objOfferDetails.AvailableEndDateTime);
                db.AddInParameter(dbCommand, PRINTABLE, DbType.Boolean, objOfferDetails.Printable);
                db.AddInParameter(dbCommand, ALLOW_PART_REDEMPTION, DbType.Boolean, objOfferDetails.AllowPartialRedemption);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objOfferDetails.UpdatedBy);
                db.AddInParameter(dbCommand, ACTIVE, DbType.String, objOfferDetails.Status);
                db.AddInParameter(dbCommand, PROPERTYIDS, DbType.String, objOfferDetails.ProperityList);
                db.AddInParameter(dbCommand, ISRESERVE, DbType.Boolean, objOfferDetails.Reservable);
                db.AddInParameter(dbCommand, VISIBLE_BEFORE_DAYS, DbType.Int64, objOfferDetails.VisibleBeforeDays);
                db.AddInParameter(dbCommand, DISTRIBUTIONIDS, DbType.String, objOfferDetails.DistributionList);
                db.AddInParameter(dbCommand, DISCLAIMERID, DbType.Int64, objOfferDetails.DisclaimerID);
                db.AddInParameter(dbCommand, OFFERSUBTYPEID, DbType.Int64, objOfferDetails.OfferSubTypeID);
                db.AddInParameter(dbCommand, VALIDMONDAY, DbType.Boolean, objOfferDetails.MondayEnabled);
                db.AddInParameter(dbCommand, VALIDTUESDAY, DbType.Boolean, objOfferDetails.TuesdayEnabled);
                db.AddInParameter(dbCommand, VALIDWEDNESDAY, DbType.Boolean, objOfferDetails.WednesdayEnabled);
                db.AddInParameter(dbCommand, VALIDTHURSDAY, DbType.Boolean, objOfferDetails.ThursdayEnabled);
                db.AddInParameter(dbCommand, VALIDFRIDAY, DbType.Boolean, objOfferDetails.FridayEnabled);
                db.AddInParameter(dbCommand, VALIDSATURDAY, DbType.Boolean, objOfferDetails.SaturdayEnabled);
                db.AddInParameter(dbCommand, VALIDSUNDAY, DbType.Boolean, objOfferDetails.SundayEnabled);
                db.AddInParameter(dbCommand, PACKAGEID, DbType.Int64, objOfferDetails.PackageID);
                db.AddInParameter(dbCommand, PROPERTYGROUPIDS, DbType.String, objOfferDetails.PropertyGroupIDs);
                db.AddInParameter(dbCommand, BARCODE, DbType.String, objOfferDetails.Barcode);
                db.AddInParameter(dbCommand, EXPIRATION_DATE, DbType.DateTime, objOfferDetails.ExpirationDate);
                db.AddInParameter(dbCommand, EXPIRATION_DAYS, DbType.Byte, objOfferDetails.ExpirationDays);
                db.AddInParameter(dbCommand, EXPIRATION_HOURS, DbType.Byte, objOfferDetails.ExpirationHours);
                db.AddInParameter(dbCommand, ISPRIVATE, DbType.Boolean, objOfferDetails.IsPrivate);
                long returnValue = 0;
                using (TransactionScope scope = new TransactionScope())
                {
                    returnValue = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                    scope.Complete();
                }

                return returnValue;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateMasterOffer", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the master offer campaign.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        private long UpdateMasterOfferCampaign(OfferDetails objOfferDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferMaster_Update_campaign");
            try
            {
                db.AddInParameter(dbCommand, "@OfferID", DbType.Int64, objOfferDetails.OfferID);
                if (objOfferDetails.OfferCode != "")
                {
                    db.AddInParameter(dbCommand, OFFERCODE, DbType.String, objOfferDetails.OfferCode);
                }
                if (objOfferDetails.OfferName != "")
                {
                    db.AddInParameter(dbCommand, OFFERNAME, DbType.String, objOfferDetails.OfferName);
                }
                if (objOfferDetails.OfferDescription != "")
                {
                    db.AddInParameter(dbCommand, DESCRIPTION, DbType.String, objOfferDetails.OfferDescription);
                }
                if (objOfferDetails.AlternateDescription != "")
                {
                    db.AddInParameter(dbCommand, ALTER_DESCRIPTION, DbType.String, objOfferDetails.AlternateDescription);
                }
                if (objOfferDetails.OfferTypeID != null)
                {
                    db.AddInParameter(dbCommand, OFFERTYPE_ID, DbType.String, objOfferDetails.OfferTypeID);
                }
                if (objOfferDetails.Amount != 0)
                {
                    db.AddInParameter(dbCommand, AMOUNT, DbType.Decimal, objOfferDetails.Amount);
                }
                if (objOfferDetails.AvailableStartDateTime != null)
                {
                    db.AddInParameter(dbCommand, AVAILABLESTARTDATE, DbType.DateTime, objOfferDetails.AvailableStartDateTime);
                }
                if (objOfferDetails.AvailableEndDateTime != null)
                {
                    db.AddInParameter(dbCommand, AVAILABLEENDDATE, DbType.DateTime, objOfferDetails.AvailableEndDateTime);
                }
                db.AddInParameter(dbCommand, PRINTABLE, DbType.Boolean, objOfferDetails.Printable);
                db.AddInParameter(dbCommand, ALLOW_PART_REDEMPTION, DbType.Boolean, objOfferDetails.AllowPartialRedemption);
                if (objOfferDetails.UpdatedBy != "")
                {
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objOfferDetails.UpdatedBy);
                }
                if (objOfferDetails.Status != "")
                {
                    db.AddInParameter(dbCommand, ACTIVE, DbType.String, objOfferDetails.Status);
                }
                if (objOfferDetails.ProperityList != "")
                {
                    db.AddInParameter(dbCommand, PROPERTYIDS, DbType.String, objOfferDetails.ProperityList);
                }
                db.AddInParameter(dbCommand, ISRESERVE, DbType.Boolean, objOfferDetails.Reservable);
                if (objOfferDetails.VisibleBeforeDays != null)
                {
                    db.AddInParameter(dbCommand, VISIBLE_BEFORE_DAYS, DbType.Int64, objOfferDetails.VisibleBeforeDays);
                }
                if (objOfferDetails.DistributionList != "")
                {
                    db.AddInParameter(dbCommand, DISTRIBUTIONIDS, DbType.String, objOfferDetails.DistributionList);
                }
                if (objOfferDetails.DisclaimerID != null)
                {
                    db.AddInParameter(dbCommand, DISCLAIMERID, DbType.Int64, objOfferDetails.DisclaimerID);
                }
                if (objOfferDetails.OfferSubTypeID != null)
                {
                    db.AddInParameter(dbCommand, OFFERSUBTYPEID, DbType.Int64, objOfferDetails.OfferSubTypeID);
                }
                db.AddInParameter(dbCommand, VALIDMONDAY, DbType.Boolean, objOfferDetails.MondayEnabled);
                db.AddInParameter(dbCommand, VALIDTUESDAY, DbType.Boolean, objOfferDetails.TuesdayEnabled);
                db.AddInParameter(dbCommand, VALIDWEDNESDAY, DbType.Boolean, objOfferDetails.WednesdayEnabled);
                db.AddInParameter(dbCommand, VALIDTHURSDAY, DbType.Boolean, objOfferDetails.ThursdayEnabled);
                db.AddInParameter(dbCommand, VALIDFRIDAY, DbType.Boolean, objOfferDetails.FridayEnabled);
                db.AddInParameter(dbCommand, VALIDSATURDAY, DbType.Boolean, objOfferDetails.SaturdayEnabled);
                db.AddInParameter(dbCommand, VALIDSUNDAY, DbType.Boolean, objOfferDetails.SundayEnabled);
                if (objOfferDetails.PackageID != null)
                {
                    db.AddInParameter(dbCommand, PACKAGEID, DbType.Int64, objOfferDetails.PackageID);
                }
                if (objOfferDetails.PropertyGroupIDs != "")
                {
                    db.AddInParameter(dbCommand, PROPERTYGROUPIDS, DbType.String, objOfferDetails.PropertyGroupIDs);
                }
                if (objOfferDetails.IsPrivate.HasValue)
                    db.AddInParameter(dbCommand, ISPRIVATE, DbType.Boolean, objOfferDetails.IsPrivate);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateMasterOffer", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the offer master ex campaign.
        /// </summary>
        /// <param name="objOfferMaster">The object offer master.</param>
        /// <returns></returns>
        private long UpdateOfferMasterExCampaign(OfferMasterEx objOfferMaster)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterEx_Upd_Campaign");
            try
            {
                db.AddInParameter(dbCommand, "@OfferMasterID", DbType.Int64, objOfferMaster.OfferMasterID);
                if (objOfferMaster.EventCode != "")
                {
                    db.AddInParameter(dbCommand, "@EventCode", DbType.String, objOfferMaster.EventCode);
                }
                db.AddInParameter(dbCommand, "@GeneralOffer", DbType.Boolean, objOfferMaster.GeneralOffer);
                if (objOfferMaster.ProgramID != null)
                {
                    db.AddInParameter(dbCommand, "@ProgramID", DbType.Int64, objOfferMaster.ProgramID);
                }
                if (objOfferMaster.FriendlyName != "")
                {
                    db.AddInParameter(dbCommand, "@FriendlyName", DbType.String, objOfferMaster.FriendlyName);
                }
                if (objOfferMaster.FriendlyDescription != "")
                {
                    db.AddInParameter(dbCommand, "@FriendlyDescription", DbType.String, objOfferMaster.FriendlyDescription);
                }
                if (objOfferMaster.FriendlyStartDate != "")
                {
                    db.AddInParameter(dbCommand, "@FriendlyStartDate", DbType.String, objOfferMaster.FriendlyStartDate);
                }
                if (objOfferMaster.FriendlyDisclaimer != "")
                {
                    db.AddInParameter(dbCommand, "@FriendlyDisclaimer", DbType.String, objOfferMaster.FriendlyDisclaimer);
                }
                db.AddInParameter(dbCommand, "@PIN", DbType.Boolean, objOfferMaster.PIN);
                db.AddInParameter(dbCommand, "@RatedPlay", DbType.Boolean, objOfferMaster.RatedPlay);
                db.AddInParameter(dbCommand, "@ReqOfferRedemption", DbType.Boolean, objOfferMaster.ReqOfferRedemption);
                if (objOfferMaster.NCAEarnRate != null)
                {
                    db.AddInParameter(dbCommand, "@NCAEarnRate", DbType.Decimal, objOfferMaster.NCAEarnRate);
                }
                if (objOfferMaster.PostingDate != null)
                {
                    db.AddInParameter(dbCommand, "@PostingDate", DbType.DateTime, objOfferMaster.PostingDate);
                }
                if (objOfferMaster.FinalDate != null)
                {
                    db.AddInParameter(dbCommand, "@FinalDate", DbType.DateTime, objOfferMaster.FinalDate);
                }
                db.AddInParameter(dbCommand, "@DisplayBCO", DbType.Boolean, objOfferMaster.DisplayBCO);
                db.AddInParameter(dbCommand, "@PrintBCO", DbType.Boolean, objOfferMaster.PrintBCO);
                if (objOfferMaster.DNDReasonID != null)
                {
                    db.AddInParameter(dbCommand, "@DNDReasonID", DbType.Double, objOfferMaster.DNDReasonID);
                }
                if (objOfferMaster.BookingTypeID != null)
                {
                    db.AddInParameter(dbCommand, "@BookingTypeID", DbType.Double, objOfferMaster.BookingTypeID);
                }
                if (objOfferMaster.BookingPhoneNumber != "")
                {
                    db.AddInParameter(dbCommand, "@BookingPhoneNumber", DbType.String, objOfferMaster.BookingPhoneNumber);
                }
                if (objOfferMaster.BookingPhoneExt != "")
                {
                    db.AddInParameter(dbCommand, "@BookingPhoneExt", DbType.String, objOfferMaster.BookingPhoneExt);
                }
                db.AddInParameter(dbCommand, "@OnlineOnly", DbType.Boolean, objOfferMaster.OnlineOnly);
                if (objOfferMaster.ResnetCode != "")
                {
                    db.AddInParameter(dbCommand, "@ResnetCode", DbType.String, objOfferMaster.ResnetCode);
                }
                if (objOfferMaster.DaysToQualify != null)
                {
                    db.AddInParameter(dbCommand, "@DaysToQualify", DbType.Int64, objOfferMaster.DaysToQualify);
                }
                if (objOfferMaster.Increment != null)
                {
                    db.AddInParameter(dbCommand, "@Increment", DbType.Decimal, objOfferMaster.Increment);
                }
                if (objOfferMaster.MaxGuests != null)
                {
                    db.AddInParameter(dbCommand, "@MaxGuests", DbType.Int64, objOfferMaster.MaxGuests);
                }
                if (objOfferMaster.PlayAmount != null)
                {
                    db.AddInParameter(dbCommand, "@PlayAmount", DbType.Decimal, objOfferMaster.PlayAmount);
                }
                if (objOfferMaster.YieldRank != "")
                {
                    db.AddInParameter(dbCommand, "@YieldRank", DbType.String, objOfferMaster.YieldRank);
                }
                if (objOfferMaster.BillingDepartment != "")
                {
                    db.AddInParameter(dbCommand, "@BillingDepartment", DbType.String, objOfferMaster.BillingDepartment);
                }
                if (objOfferMaster.GroupCode != "")
                {
                    db.AddInParameter(dbCommand, "@GroupCode", DbType.String, objOfferMaster.GroupCode);
                }
                if (objOfferMaster.Multiplier != null)
                {
                    db.AddInParameter(dbCommand, "@Multiplier", DbType.String, objOfferMaster.Multiplier);
                }
                if (objOfferMaster.MysteryPrize != "")
                {
                    db.AddInParameter(dbCommand, "@MysteryPrize", DbType.String, objOfferMaster.MysteryPrize);
                }
                if (objOfferMaster.SweepTakes != "")
                {
                    db.AddInParameter(dbCommand, "@SweepTakes", DbType.String, objOfferMaster.SweepTakes);
                }
                if (objOfferMaster.Entries != null)
                {
                    db.AddInParameter(dbCommand, "@Entries", DbType.String, objOfferMaster.Entries);
                }
                if (objOfferMaster.EarnPoints != null)
                {
                    db.AddInParameter(dbCommand, "@EarnPoints", DbType.String, objOfferMaster.EarnPoints);
                }
                if (objOfferMaster.EBonusCode != "")
                {
                    db.AddInParameter(dbCommand, "@EBonusCode", DbType.String, objOfferMaster.EBonusCode);
                }
                if (objOfferMaster.DaysToExpire != null)
                {
                    db.AddInParameter(dbCommand, "@DaysToExpire", DbType.String, objOfferMaster.DaysToExpire);
                }
                if (objOfferMaster.GetAmount != null)
                {
                    db.AddInParameter(dbCommand, "@GetAmount", DbType.Decimal, objOfferMaster.GetAmount);
                }
                if (objOfferMaster.CreditType != "")
                {
                    db.AddInParameter(dbCommand, "@CreditType", DbType.String, objOfferMaster.CreditType);
                }
                db.AddInParameter(dbCommand, "@BarCode", DbType.Boolean, objOfferMaster.BarCode);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOfferMasterEx", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the master offer start end date.
        /// </summary>
        /// <param name="OfferID">The offer identifier.</param>
        /// <param name="AvailableStartDateTime">The available start date time.</param>
        /// <param name="AvailableEndDateTime">The available end date time.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public long UpdateMasterOfferStartEndDate(long OfferID, DateTime AvailableStartDateTime, DateTime AvailableEndDateTime, string UpdatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferMaster_UpdateStartEndDate");
            try
            {
                db.AddInParameter(dbCommand, "@OfferID", DbType.Int64, OfferID);
                db.AddInParameter(dbCommand, AVAILABLESTARTDATE, DbType.DateTime, AvailableStartDateTime);
                db.AddInParameter(dbCommand, AVAILABLEENDDATE, DbType.DateTime, AvailableEndDateTime);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);

                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateMasterOfferStartEndDate", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the offer master ex.
        /// </summary>
        /// <param name="objOfferMaster">The object offer master.</param>
        /// <returns></returns>
        private long UpdateOfferMasterEx(OfferMasterEx objOfferMaster)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterEx_Upd");
            try
            {
                db.AddInParameter(dbCommand, "@OfferMasterID", DbType.Int64, objOfferMaster.OfferMasterID);
                db.AddInParameter(dbCommand, "@EventCode", DbType.String, objOfferMaster.EventCode);
                db.AddInParameter(dbCommand, "@GeneralOffer", DbType.Boolean, objOfferMaster.GeneralOffer);
                db.AddInParameter(dbCommand, "@GeneralOfferBarcode", DbType.String, objOfferMaster.GeneralOfferBarcode);
                db.AddInParameter(dbCommand, "@ProgramID", DbType.Int64, objOfferMaster.ProgramID);
                db.AddInParameter(dbCommand, "@FriendlyName", DbType.String, objOfferMaster.FriendlyName);
                db.AddInParameter(dbCommand, "@FriendlyDescription", DbType.String, objOfferMaster.FriendlyDescription);
                db.AddInParameter(dbCommand, "@FriendlyStartDate", DbType.String, objOfferMaster.FriendlyStartDate);
                db.AddInParameter(dbCommand, "@FriendlyDisclaimer", DbType.String, objOfferMaster.FriendlyDisclaimer);
                db.AddInParameter(dbCommand, "@PIN", DbType.Boolean, objOfferMaster.PIN);
                db.AddInParameter(dbCommand, "@RatedPlay", DbType.Boolean, objOfferMaster.RatedPlay);
                db.AddInParameter(dbCommand, "@ReqOfferRedemption", DbType.Boolean, objOfferMaster.ReqOfferRedemption);
                db.AddInParameter(dbCommand, "@NCAEarnRate", DbType.Decimal, objOfferMaster.NCAEarnRate);
                db.AddInParameter(dbCommand, "@PostingDate", DbType.DateTime, objOfferMaster.PostingDate);
                db.AddInParameter(dbCommand, "@FinalDate", DbType.DateTime, objOfferMaster.FinalDate);
                db.AddInParameter(dbCommand, "@DisplayBCO", DbType.Boolean, objOfferMaster.DisplayBCO);
                db.AddInParameter(dbCommand, "@PrintBCO", DbType.Boolean, objOfferMaster.PrintBCO);
                db.AddInParameter(dbCommand, "@DNDReasonID", DbType.Double, objOfferMaster.DNDReasonID);
                db.AddInParameter(dbCommand, "@DNPReasonID", DbType.Double, objOfferMaster.DNPReasonID);
                db.AddInParameter(dbCommand, "@BookingTypeID", DbType.Double, objOfferMaster.BookingTypeID);
                db.AddInParameter(dbCommand, "@BookingPhoneNumber", DbType.String, objOfferMaster.BookingPhoneNumber);
                db.AddInParameter(dbCommand, "@BookingPhoneExt", DbType.String, objOfferMaster.BookingPhoneExt);
                db.AddInParameter(dbCommand, "@OnlineOnly", DbType.Boolean, objOfferMaster.OnlineOnly);
                db.AddInParameter(dbCommand, "@ResnetCode", DbType.String, objOfferMaster.ResnetCode);
                db.AddInParameter(dbCommand, "@DaysToQualify", DbType.Int64, objOfferMaster.DaysToQualify);
                db.AddInParameter(dbCommand, "@Increment", DbType.Decimal, objOfferMaster.Increment);
                db.AddInParameter(dbCommand, "@MaxGuests", DbType.Int64, objOfferMaster.MaxGuests);
                db.AddInParameter(dbCommand, "@PlayAmount", DbType.Decimal, objOfferMaster.PlayAmount);
                db.AddInParameter(dbCommand, "@YieldRank", DbType.String, objOfferMaster.YieldRank);
                db.AddInParameter(dbCommand, "@BillingDepartment", DbType.String, objOfferMaster.BillingDepartment);
                db.AddInParameter(dbCommand, "@GroupCode", DbType.String, objOfferMaster.GroupCode);
                db.AddInParameter(dbCommand, "@Multiplier", DbType.String, objOfferMaster.Multiplier);
                db.AddInParameter(dbCommand, "@MysteryPrize", DbType.String, objOfferMaster.MysteryPrize);
                db.AddInParameter(dbCommand, "@SweepTakes", DbType.String, objOfferMaster.SweepTakes);
                db.AddInParameter(dbCommand, "@Entries", DbType.String, objOfferMaster.Entries);
                db.AddInParameter(dbCommand, "@EarnPoints", DbType.String, objOfferMaster.EarnPoints);
                db.AddInParameter(dbCommand, "@EBonusCode", DbType.String, objOfferMaster.EBonusCode);
                db.AddInParameter(dbCommand, "@DaysToExpire", DbType.String, objOfferMaster.DaysToExpire);
                db.AddInParameter(dbCommand, "@GetAmount", DbType.Decimal, objOfferMaster.GetAmount);
                db.AddInParameter(dbCommand, "@CreditType", DbType.String, objOfferMaster.CreditType);
                db.AddInParameter(dbCommand, "@BarCode", DbType.Boolean, objOfferMaster.BarCode);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOfferMasterEx", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Validates the get barcode details.
        /// </summary>
        /// <param name="VrifyBarcode">The vrify barcode.</param>
        /// <returns></returns>
        public DataSet ValidateGetBarcodeDetails(string VrifyBarcode)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsBarcode = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferBarcode_Get");
                db.AddInParameter(dbCommand, BARCODE, DbType.String, VrifyBarcode);
                dsBarcode = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBarcodeDetails", "CampaignManagementDAL", ex.Message);
            }
            return dsBarcode;
        }
        /// <summary>
        /// Gets the offer details by identifier.
        /// </summary>
        /// <param name="OfferId">The offer identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferDetailsByID(long OfferId)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Offer_GetByOfferID");
                db.AddInParameter(dbCommand, "OfferID", DbType.Int64, OfferId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferDetailsByID", "CampaignManagementDAL", ex.Message);
            }
            return ds;

        }
        #endregion

        #region Manage Master Offer Blackouts
        /// <summary>
        /// Gets the offer blackouts.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public DataSet GetOfferBlackouts(OfferDetails objOfferDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DataSet ds = null;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterBlackOutDate_FilterSearch");
                db.AddInParameter(dbCommand, "@OfferMasterID", DbType.Int64, objOfferDetails.OfferID);
                db.AddInParameter(dbCommand, "@StartDate", DbType.String, objOfferDetails.StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.String, objOfferDetails.EndDate);
                db.AddInParameter(dbCommand, "@Status", DbType.String, objOfferDetails.IsActive == string.Empty ? null : objOfferDetails.IsActive);
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferBlackouts", "ManageCampaignDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the offer blackouts by identifier.
        /// </summary>
        /// <param name="BlackOutOfferID">The black out offer identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferBlackoutsByID(long BlackOutOfferID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterBlackOutDate_GetByID");
                db.AddInParameter(dbCommand, "@BlackOutDateID", DbType.Int64, BlackOutOfferID);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferBlackoutsByID", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }
        /// <summary>
        /// Inserts the offer master black out date.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public long InsertOfferMasterBlackOutDate(OfferDetails objOfferDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterBlackOutDate_Ins");
            try
            {
                db.AddInParameter(dbCommand, "@OfferMasterId", DbType.Int64, objOfferDetails.OfferID);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, objOfferDetails.StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, objOfferDetails.EndDate);
                db.AddInParameter(dbCommand, CREATEDBY, DbType.String, objOfferDetails.CreatedBy);
                db.AddInParameter(dbCommand, ACTIVE, DbType.String, objOfferDetails.IsActive);
                if (objOfferDetails.MondayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@MondayStart", DbType.DateTime, objOfferDetails.MondayStart);
                    db.AddInParameter(dbCommand, "@MondayEnd", DbType.DateTime, objOfferDetails.MondayEnd);
                }
                if (objOfferDetails.TuesdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@TuesdayStart", DbType.DateTime, objOfferDetails.TuesdayStart);
                    db.AddInParameter(dbCommand, "@TuesdayEnd", DbType.DateTime, objOfferDetails.TuesdayEnd);
                }
                if (objOfferDetails.WednesdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@WednesdayStart", DbType.DateTime, objOfferDetails.WednesdayStart);
                    db.AddInParameter(dbCommand, "@WednesdayEnd", DbType.DateTime, objOfferDetails.WednesdayEnd);
                }
                if (objOfferDetails.ThursdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@ThursdayStart", DbType.DateTime, objOfferDetails.ThursdayStart);
                    db.AddInParameter(dbCommand, "@ThursdayEnd", DbType.DateTime, objOfferDetails.ThursdayEnd);
                }
                if (objOfferDetails.FridayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@FridayStart", DbType.DateTime, objOfferDetails.FridayStart);
                    db.AddInParameter(dbCommand, "@FridayEnd", DbType.DateTime, objOfferDetails.FridayEnd);
                }
                if (objOfferDetails.SaturdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@SaturdayStart", DbType.DateTime, objOfferDetails.SaturdayStart);
                    db.AddInParameter(dbCommand, "@SaturdayEnd", DbType.DateTime, objOfferDetails.SaturdayEnd);
                }
                if (objOfferDetails.SundayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@SundayStart", DbType.DateTime, objOfferDetails.SundayStart);
                    db.AddInParameter(dbCommand, "@SundayEnd", DbType.DateTime, objOfferDetails.SundayEnd);
                }
                db.AddInParameter(dbCommand, "@MondayEnabled", DbType.Boolean, objOfferDetails.MondayEnabled);
                db.AddInParameter(dbCommand, "@TuesdayEnabled", DbType.Boolean, objOfferDetails.TuesdayEnabled);
                db.AddInParameter(dbCommand, "@WednesdayEnabled", DbType.Boolean, objOfferDetails.WednesdayEnabled);
                db.AddInParameter(dbCommand, "@ThursdayEnabled", DbType.Boolean, objOfferDetails.ThursdayEnabled);
                db.AddInParameter(dbCommand, "@FridayEnabled", DbType.Boolean, objOfferDetails.FridayEnabled);
                db.AddInParameter(dbCommand, "@SaturdayEnabled", DbType.Boolean, objOfferDetails.SaturdayEnabled);
                db.AddInParameter(dbCommand, "@SundayEnabled", DbType.Boolean, objOfferDetails.SundayEnabled);
                db.AddInParameter(dbCommand, "@MondayAllDay", DbType.Boolean, objOfferDetails.MondayAllday);
                db.AddInParameter(dbCommand, "@TuesdayAllDay", DbType.Boolean, objOfferDetails.TuesdayAllDay);
                db.AddInParameter(dbCommand, "@WednesdayAllDay", DbType.Boolean, objOfferDetails.WednesdayAllDay);
                db.AddInParameter(dbCommand, "@ThursdayAllDay", DbType.Boolean, objOfferDetails.ThursdayAllDay);
                db.AddInParameter(dbCommand, "@FridayAllDay", DbType.Boolean, objOfferDetails.FridayAllDay);
                db.AddInParameter(dbCommand, "@SaturdayAllDay", DbType.Boolean, objOfferDetails.SaturdayAllDay);
                db.AddInParameter(dbCommand, "@SundayAllDay", DbType.Boolean, objOfferDetails.SundayAllDay);
                db.AddInParameter(dbCommand, "@BlackOutName", DbType.String, objOfferDetails.BlackOutName);
                db.AddInParameter(dbCommand, "@ScheduleType", DbType.Int64, objOfferDetails.ScheduleType);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOfferMasterBlackOutDate", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the offer master black out date.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public long UpdateOfferMasterBlackOutDate(OfferDetails objOfferDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferMasterBlackOutDate_Upd");
            try
            {
                db.AddInParameter(dbCommand, "@BlackoutDateId", DbType.Int64, objOfferDetails.BlackOutOfferID);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, objOfferDetails.StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, objOfferDetails.EndDate);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objOfferDetails.UpdatedBy);
                db.AddInParameter(dbCommand, ACTIVE, DbType.String, objOfferDetails.IsActive);
                db.AddInParameter(dbCommand, "@MondayStart", DbType.DateTime, objOfferDetails.MondayStart);
                db.AddInParameter(dbCommand, "@MondayEnd", DbType.DateTime, objOfferDetails.MondayEnd);
                db.AddInParameter(dbCommand, "@TuesdayStart", DbType.DateTime, objOfferDetails.TuesdayStart);
                db.AddInParameter(dbCommand, "@TuesdayEnd", DbType.DateTime, objOfferDetails.TuesdayEnd);
                db.AddInParameter(dbCommand, "@WednesdayStart", DbType.DateTime, objOfferDetails.WednesdayStart);
                db.AddInParameter(dbCommand, "@WednesdayEnd", DbType.DateTime, objOfferDetails.WednesdayEnd);
                db.AddInParameter(dbCommand, "@ThursdayStart", DbType.DateTime, objOfferDetails.ThursdayStart);
                db.AddInParameter(dbCommand, "@ThursdayEnd", DbType.DateTime, objOfferDetails.ThursdayEnd);
                db.AddInParameter(dbCommand, "@FridayStart", DbType.DateTime, objOfferDetails.FridayStart);
                db.AddInParameter(dbCommand, "@FridayEnd", DbType.DateTime, objOfferDetails.FridayEnd);
                db.AddInParameter(dbCommand, "@SaturdayStart", DbType.DateTime, objOfferDetails.SaturdayStart);
                db.AddInParameter(dbCommand, "@SaturdayEnd", DbType.DateTime, objOfferDetails.SaturdayEnd);
                db.AddInParameter(dbCommand, "@SundayStart", DbType.DateTime, objOfferDetails.SundayStart);
                db.AddInParameter(dbCommand, "@SundayEnd", DbType.DateTime, objOfferDetails.SundayEnd);
                db.AddInParameter(dbCommand, "@MondayEnabled", DbType.Boolean, objOfferDetails.MondayEnabled);
                db.AddInParameter(dbCommand, "@TuesdayEnabled", DbType.Boolean, objOfferDetails.TuesdayEnabled);
                db.AddInParameter(dbCommand, "@WednesdayEnabled", DbType.Boolean, objOfferDetails.WednesdayEnabled);
                db.AddInParameter(dbCommand, "@ThursdayEnabled", DbType.Boolean, objOfferDetails.ThursdayEnabled);
                db.AddInParameter(dbCommand, "@FridayEnabled", DbType.Boolean, objOfferDetails.FridayEnabled);
                db.AddInParameter(dbCommand, "@SaturdayEnabled", DbType.Boolean, objOfferDetails.SaturdayEnabled);
                db.AddInParameter(dbCommand, "@SundayEnabled", DbType.Boolean, objOfferDetails.SundayEnabled);
                db.AddInParameter(dbCommand, "@MondayAllDay", DbType.Boolean, objOfferDetails.MondayAllday);
                db.AddInParameter(dbCommand, "@TuesdayAllDay", DbType.Boolean, objOfferDetails.TuesdayAllDay);
                db.AddInParameter(dbCommand, "@WednesdayAllDay", DbType.Boolean, objOfferDetails.WednesdayAllDay);
                db.AddInParameter(dbCommand, "@ThursdayAllDay", DbType.Boolean, objOfferDetails.ThursdayAllDay);
                db.AddInParameter(dbCommand, "@FridayAllDay", DbType.Boolean, objOfferDetails.FridayAllDay);
                db.AddInParameter(dbCommand, "@SaturdayAllDay", DbType.Boolean, objOfferDetails.SaturdayAllDay);
                db.AddInParameter(dbCommand, "@SundayAllDay", DbType.Boolean, objOfferDetails.SundayAllDay);
                db.AddInParameter(dbCommand, "@BlackOutName", DbType.String, objOfferDetails.BlackOutName);
                db.AddInParameter(dbCommand, "@ScheduleType", DbType.Int64, objOfferDetails.ScheduleType);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOfferMasterBlackOutDate", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        #endregion

        #region Dropdown Values
        /// <summary>
        /// Gets the bco package.
        /// </summary>
        /// <param name="packageID">The package identifier.</param>
        /// <param name="campaignId">The campaign identifier.</param>
        /// <returns></returns>
        public DataSet GetBCOPackage(long? packageID, long? campaignId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new DataSet();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_Package_Get");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, packageID);
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, campaignId);
                db.AddInParameter(dbCommand, ACTIVE, DbType.Boolean, true);
                result = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPackageType", "ManageCampaignDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the type of the bco program.
        /// </summary>
        /// <param name="programtypeID">The programtype identifier.</param>
        /// <returns></returns>
        public DataSet GetBCOProgramType(long? programtypeID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new DataSet();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_ProgramType_Get");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, programtypeID);
                db.AddInParameter(dbCommand, ACTIVE, DbType.Byte, true);
                result = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBCOProgramType", "ManageCampaignDAL", ex.Message);
            }
            return result;

        }

        /// <summary>
        /// Gets the bco program.
        /// </summary>
        /// <param name="programtypeID">The programtype identifier.</param>
        /// <returns></returns>
        public DataSet GetBCOProgram(long? programtypeID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new DataSet();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_Program_Get");
                db.AddInParameter(dbCommand, "@ProgramTypeID", DbType.Int64, programtypeID);
                db.AddInParameter(dbCommand, ACTIVE, DbType.Byte, true);
                result = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBCOProgram", "ManageCampaignDAL", ex.Message);
            }
            return result;

        }

        /// <summary>
        /// Gets the type of the bco booking.
        /// </summary>
        /// <param name="bookingTypeID">The booking type identifier.</param>
        /// <returns></returns>
        public DataSet GetBCOBookingType(long? bookingTypeID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new DataSet();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_BookingType_Get");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, bookingTypeID);
                db.AddInParameter(dbCommand, ACTIVE, DbType.Byte, true);
                result = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBCOBookingType", "ManageCampaignDAL", ex.Message);
            }
            return result;

        }

        /// <summary>
        /// Gets the campaign status.
        /// </summary>
        /// <param name="StatusId">The status identifier.</param>
        /// <returns></returns>
        public DataSet GetCampaignStatus(long? StatusId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new DataSet();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_CampaignStatus_Get");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, StatusId);
                result = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCampaignStatus", "ManageCampaignDAL", ex.Message);
            }
            return result;

        }
        /// <summary>
        /// Gets the type of the remainder.
        /// </summary>
        /// <param name="RemainderId">The remainder identifier.</param>
        /// <returns></returns>
        public DataSet GetRemainderType(long? RemainderId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var result = new DataSet();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_ReminderType_Get");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, RemainderId);
                result = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRemainderType", "ManageCampaignDAL", ex.Message);
            }
            return result;

        }

        /// <summary>
        /// Gets the distribution channel list.
        /// </summary>
        /// <returns></returns>
        public DataSet GetDistributionChannelList()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("ofr.usp_UC_X_DistributionChannel_Get");
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDistributionChannelList", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Gets the type of the offer sub.
        /// </summary>
        /// <param name="offerTypeID">The offer type identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferSubType(long? offerTypeID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("ofr.usp_UC_X_OfferSubType_Get");
                db.AddInParameter(dbCommand, OFFERTYPE_ID, DbType.Int64, offerTypeID);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferSubType", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Gets the disclaimer.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <param name="OfrSubType">Type of the ofr sub.</param>
        /// <param name="PropertyIDs">The property i ds.</param>
        /// <param name="PropertyGrpIDs">The property GRP i ds.</param>
        /// <returns></returns>
        public DataSet GetDisclaimer(long? ID, long? OfrSubType, string PropertyIDs, string PropertyGrpIDs)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("ofr.usp_UC_X_Disclaimer_Get");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                db.AddInParameter(dbCommand, OFFERSUBTYPEID, DbType.Int64, OfrSubType);
                db.AddInParameter(dbCommand, PROPERTYIDS, DbType.String, PropertyIDs);
                db.AddInParameter(dbCommand, "@PropertyGrpIDs", DbType.String, PropertyGrpIDs);
                db.AddInParameter(dbCommand, ACTIVE, DbType.Byte, true);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDisclaimer", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }

        /// <summary>
        /// Gets the offer sub type panel.
        /// </summary>
        /// <param name="OfferSubTypeID">The offer sub type identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferSubTypePanel(long? OfferSubTypeID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsCampaign = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_X_OfferSubTypePanel_Get]");
                db.AddInParameter(dbCommand, OFFERSUBTYPEID, DbType.Int64, OfferSubTypeID);
                dsCampaign = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferSubTypePanel", "CampaignManagementDAL", ex.Message);
            }
            return dsCampaign;
        }
        #endregion

        #region CampaignDocuments
        /// <summary>
        /// Inserts the campaign documents.
        /// </summary>
        /// <param name="objCampaignDocuments">The object campaign documents.</param>
        /// <returns></returns>
        public long InsertCampaignDocuments(CampaignDocuments objCampaignDocuments)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_X_CampaignDocuments_Insert]");
            try
            {
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objCampaignDocuments.CampaignID);
                db.AddInParameter(dbCommand, "@DocumentTypeID", DbType.Int64, objCampaignDocuments.DocumentTypeID);
                db.AddInParameter(dbCommand, "@DocumentLocation", DbType.String, objCampaignDocuments.DocumentLocation);
                db.AddInParameter(dbCommand, CREATEDBY, DbType.String, objCampaignDocuments.CreatedBy);
                db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, objCampaignDocuments.CreatedDate);
                db.AddInParameter(dbCommand, "@DocumentName", DbType.String, objCampaignDocuments.Name);
                db.AddInParameter(dbCommand, "@DocumentDesc", DbType.String, objCampaignDocuments.Description);
                db.AddInParameter(dbCommand, ACTIVE, DbType.Boolean, objCampaignDocuments.Active);
                db.AddInParameter(dbCommand, "@PrimaryImage", DbType.Boolean, objCampaignDocuments.IsPrimaryImage);
                db.AddInParameter(dbCommand, "@MimeType", DbType.String, objCampaignDocuments.MimeType);
                db.AddInParameter(dbCommand, "@Document", DbType.Binary, objCampaignDocuments.Document);

                long iret = 0;
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertCampaignDocuments", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the campaign documents.
        /// </summary>
        /// <param name="objCampaignDocuments">The object campaign documents.</param>
        /// <returns></returns>
        public long UpdateCampaignDocuments(CampaignDocuments objCampaignDocuments)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_X_CampaignDocuments_Update]");
            try
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, objCampaignDocuments.ID);
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objCampaignDocuments.CampaignID);
                db.AddInParameter(dbCommand, "@DocumentTypeID", DbType.Int64, objCampaignDocuments.DocumentTypeID);
                db.AddInParameter(dbCommand, "@DocumentLocation", DbType.String, objCampaignDocuments.DocumentLocation);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objCampaignDocuments.UpdatedBy);
                db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, objCampaignDocuments.UpdatedDate);
                db.AddInParameter(dbCommand, "@DocumentName", DbType.String, objCampaignDocuments.Name);
                db.AddInParameter(dbCommand, "@DocumentDesc", DbType.String, objCampaignDocuments.Description);
                db.AddInParameter(dbCommand, ACTIVE, DbType.Boolean, objCampaignDocuments.Active);
                db.AddInParameter(dbCommand, "@PrimaryImage", DbType.Boolean, objCampaignDocuments.IsPrimaryImage);
                db.AddInParameter(dbCommand, "@MimeType", DbType.String, objCampaignDocuments.MimeType);
                db.AddInParameter(dbCommand, "@Document", DbType.Binary, objCampaignDocuments.Document);

                long iret = 0;
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateCampaignDocuments", "ManageCampaignDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Gets the campaign documents.
        /// </summary>
        /// <param name="objCampaignDocuments">The object campaign documents.</param>
        /// <returns></returns>
        public List<CampaignDocuments> GetCampaignDocuments(CampaignDocuments objCampaignDocuments)
        {
            var result = new List<CampaignDocuments>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_CampaignDocuments_GetByID");
            try
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, objCampaignDocuments.ID);
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objCampaignDocuments.CampaignID);
                db.AddInParameter(dbCommand, ACTIVE, DbType.Boolean, objCampaignDocuments.Active);
                db.AddInParameter(dbCommand, "@DocumentTypeID", DbType.Int64, objCampaignDocuments.DocumentTypeID);
                //db.AddInParameter(dbCommand, "@DocumentLocation", DbType.String, objCampaignDocuments.DocumentLocation);


                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new CampaignDocuments();

                        data.ID = DataParser.GetSafeLong(reader, "ID", 0);
                        data.CampaignID = DataParser.GetSafeLong(reader, "CampaignID", 0);
                        data.DocumentTypeID = DataParser.GetSafeLong(reader, "DocumentTypeID", 0);
                        data.DocumentLocation = DataParser.GetSafeString(reader, "DocumentLocation", string.Empty);
                        data.CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty);
                        data.CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.Now);
                        data.UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty);
                        data.UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now);
                        data.Name = DataParser.GetSafeString(reader, "DocumentName", string.Empty);
                        data.Description = DataParser.GetSafeString(reader, "DocumentDesc", string.Empty);
                        data.Active = DataParser.GetSafeBool(reader, "Active", false);
                        data.IsPrimaryImage = DataParser.GetSafeBool(reader, "PrimaryImage", false);
                        data.MimeType = DataParser.GetSafeString(reader, "MimeType", string.Empty);
                        data.Document = DataParser.GetSafeBytes(reader, "Document", null);
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCampaignDocuments", "ManageCampaignDAL", ex.Message);
                return result;
            }
            return result;
        }


        #endregion

        #region CampaignDocumentType
        /// <summary>
        /// Gets the type of the campaign document.
        /// </summary>
        /// <param name="objCampaignDocumentType">Type of the object campaign document.</param>
        /// <returns></returns>
        public List<CampaignDocumentType> GetCampaignDocumentType(CampaignDocumentType objCampaignDocumentType)
        {
            var result = new List<CampaignDocumentType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_X_CampaignDocumentType_GetAll]");
            try
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, objCampaignDocumentType.ID);
                db.AddInParameter(dbCommand, "@Name", DbType.String, objCampaignDocumentType.Name);
                db.AddInParameter(dbCommand, DESCRIPTION, DbType.String, objCampaignDocumentType.Description);
                db.AddInParameter(dbCommand, "@IsImage", DbType.Boolean, objCampaignDocumentType.IsImage);
                db.AddInParameter(dbCommand, ACTIVE, DbType.Boolean, objCampaignDocumentType.Active);
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new CampaignDocumentType();

                        data.ID = DataParser.GetSafeLong(reader, "ID", 0);
                        data.Name = DataParser.GetSafeString(reader, "Name", string.Empty);
                        data.Description = DataParser.GetSafeString(reader, "Description", string.Empty);
                        data.IsImage = DataParser.GetSafeBool(reader, "IsImage", false);
                        data.Active = DataParser.GetSafeBool(reader, "Active", false);
                        data.CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty);
                        data.CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.Now);
                        data.UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty);
                        data.UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now);
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCampaignDocumentType", "ManageCampaignDAL", ex.Message);
                return result;
            }
            return result;
        }

        #endregion

        #region   DisclaimerVariables
        /// <summary>
        /// Gets the disclaimer variables.
        /// </summary>
        /// <param name="objDisclaimerVariables">The object disclaimer variables.</param>
        /// <returns></returns>
        public List<DisclaimerVariables> GetDisclaimerVariables(DisclaimerVariables objDisclaimerVariables)
        {
            var result = new List<DisclaimerVariables>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_X_DisclaimerVariables_Get]");
            try
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, objDisclaimerVariables.ID);
                db.AddInParameter(dbCommand, ACTIVE, DbType.String, objDisclaimerVariables.Name);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new DisclaimerVariables();

                        data.ID = DataParser.GetSafeLong(reader, "ID", 0);
                        data.Name = DataParser.GetSafeString(reader, "Name", string.Empty);
                        data.Description = DataParser.GetSafeString(reader, "Description", string.Empty);
                        data.VariableName = DataParser.GetSafeString(reader, "VariableName", string.Empty);
                        data.Active = DataParser.GetSafeBool(reader, "Active", false);
                        data.CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty);
                        data.CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.Now);
                        data.UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty);
                        data.UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now);
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDisclaimerVariables", "ManageCampaignDAL", ex.Message);
                return result;
            }
            return result;
        }
        #endregion

        #region Copy Offers
        /// <summary>
        /// Gets the segment comparisons.
        /// </summary>
        /// <param name="sourceCampaignID">The source campaign identifier.</param>
        /// <param name="targetCampaignID">The target campaign identifier.</param>
        /// <returns></returns>
        public List<SegmentCompare> GetSegmentComparisons(long sourceCampaignID, long targetCampaignID)
        {
            var result = new List<SegmentCompare>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_X_CompareCampaigns]");

            db.AddInParameter(dbCommand, "@FromCampaignID", DbType.Int64, sourceCampaignID);
            db.AddInParameter(dbCommand, "@ToCampaignID", DbType.Int64, targetCampaignID);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new SegmentCompare();
                        data.SegmentID = Convert.ToInt64(reader["SegmentId"].ToString());
                        data.SegmentName = reader["SegmentName"].ToString();
                        data.Status = Convert.ToBoolean(reader["IsSame"]);
                        long toSegmentID = -1;
                        if (reader["ToSegmentID"] == DBNull.Value || reader["ToSegmentID"] == null || !Int64.TryParse(reader["ToSegmentID"].ToString(), out toSegmentID))
                        {
                            data.ToSegmentID = null;
                        }
                        else
                        {
                            data.ToSegmentID = toSegmentID;
                        }
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllActiveCampaigns", "ManageCampaignDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets all active campaigns.
        /// </summary>
        /// <returns></returns>
        public List<Campaign> GetAllActiveCampaigns()
        {
            var result = new List<Campaign>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_X_GetAllActiveCampaigns]");

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new Campaign();
                        data.CampaignID = Convert.ToInt64(reader["CampaignID"].ToString());
                        data.CampaignName = reader["CampaignName"].ToString();
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllActiveCampaigns", "ManageCampaignDAL", ex.Message);
            }
            return result;
        }


        /// <summary>
        /// Copies the offers by segment identifier.
        /// </summary>
        /// <param name="fromCampaignId">From campaign identifier.</param>
        /// <param name="toCampaignID">To campaign identifier.</param>
        /// <param name="fromSegmentID">From segment identifier.</param>
        /// <param name="toSegmentID">To segment identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="AssignedProperties">The assigned properties.</param>
        public void CopyOffersBySegmentId(long fromCampaignId, long toCampaignID, long fromSegmentID, long? toSegmentID, string createdBy, string AssignedProperties)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_X_CopyOffers_BySegmentID]");
            try
            {
                db.AddInParameter(dbCommand, "@FromCampaignID", DbType.Int64, fromCampaignId);
                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, toCampaignID);
                db.AddInParameter(dbCommand, "@FromSegmentID", DbType.String, fromSegmentID);
                if (toSegmentID != null)
                {
                    db.AddInParameter(dbCommand, "@ToSegmentID", DbType.Int64, toSegmentID);
                }
                db.AddInParameter(dbCommand, CREATEDBY, DbType.String, createdBy);
                db.AddInParameter(dbCommand, PROPERTYIDS, DbType.String, AssignedProperties);

                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CopyOffersBySegmentId", "ManageCampaignDAL", ex.Message);
            }
        }

        /// <summary>
        /// Copies the bco package.
        /// </summary>
        /// <param name="fromCampaignId">From campaign identifier.</param>
        /// <param name="toCampaignID">To campaign identifier.</param>
        public void CopyBcoPackage(long fromCampaignId, long toCampaignID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_X_Package_Insert_Existing]");
            try
            {
                db.AddInParameter(dbCommand, "@FromCampaignID", DbType.Int64, fromCampaignId);
                db.AddInParameter(dbCommand, "@ToCampaignID", DbType.Int64, toCampaignID);
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CopyBCOPackage", "ManageCampaignDAL", ex.Message);
            }
        }

        #endregion

        /// <summary>
        /// Gets the sub type element.
        /// </summary>
        /// <param name="panel">The panel.</param>
        /// <param name="subType">Type of the sub.</param>
        /// <returns></returns>
        public List<SubTypeElement> GetSubTypeElement(PanelTypeEnum panel, string subType)
        {
            OfferSubTypes elements;
            if (!Enum.TryParse<OfferSubTypes>(subType.Trim().ToUpper().Replace("/", "").Replace(" ", "").Replace("-", ""), out elements))
                elements = OfferSubTypes.DEFAULT;
            List<SubTypeElement> lst = new List<SubTypeElement>();
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.YieldRank, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.GeneralOffer, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.ResNetCode, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.GroupCode, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.Multiplier, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.MysteryPrize, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.SweepStakes, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.Entries, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.EventCode, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.MaxGuests, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.RequireOfferRedemption, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.EarnPoints, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.EbonusCode, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.DaysToExpire, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.DaysToQualify, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.PlayAmount, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.GetAmount, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.CreditType, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.PINRequired, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.Increment, ElementVisibility = false });
            lst.Add(new SubTypeElement { ElementName = OfferPanelElements.NA, ElementVisibility = false });



            if (panel == PanelTypeEnum.HOTEL)
            {
                switch (elements)
                {
                    case OfferSubTypes.RATEPLAN:
                    case OfferSubTypes.DMCOMP:
                    case OfferSubTypes.DISCOUNT:
                    case OfferSubTypes.BOGO:
                    case OfferSubTypes.FOLIO:
                    case OfferSubTypes.FIT:
                    case OfferSubTypes.CASINORATE:
                    case OfferSubTypes.COMPANDRATE:
                    case OfferSubTypes.COMPANDFOOD:
                    case OfferSubTypes.ACQUISITION:
                        lst.Where(x => x.ElementName == OfferPanelElements.YieldRank).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.GeneralOffer).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.ResNetCode).ToList().ForEach(x => { x.ElementVisibility = true; });
                        break;
                }
            }
            else if (panel == PanelTypeEnum.FOOD)
            {
                switch (elements)
                {
                    case OfferSubTypes.DISCOUNT:
                    case OfferSubTypes.COMP:
                    case OfferSubTypes.BOGO:
                    case OfferSubTypes.PAYWITHPOINTS:
                    case OfferSubTypes.PLAYANDEAT:
                    case OfferSubTypes.LEASEDNONLEASED:
                    case OfferSubTypes.CREDIT:
                    case OfferSubTypes.BUFFETCOMP:
                    case OfferSubTypes.BUFFETBOGO:
                    case OfferSubTypes.BUFFETDISCOUNT:
                    case OfferSubTypes.BUYANDGET:
                    case OfferSubTypes.OTHER:
                        lst.Where(x => x.ElementName == OfferPanelElements.GeneralOffer).ToList().ForEach(x => { x.ElementVisibility = true; });
                        break;
                }
            }
            else if (panel == PanelTypeEnum.PROMO)
            {
                lst.Where(x => x.ElementName == OfferPanelElements.GeneralOffer).ToList().ForEach(x => { x.ElementVisibility = true; });
            }

            else if (panel == PanelTypeEnum.GAMING)
            {
                switch (elements)
                {
                    case OfferSubTypes.TABLEBET:
                    case OfferSubTypes.BINGO:
                    case OfferSubTypes.KENO:
                    case OfferSubTypes.RACE:
                    case OfferSubTypes.POKER:
                    case OfferSubTypes.SPORTS:
                    case OfferSubTypes.BONUSPOINTS:
                    case OfferSubTypes.TABLEMATCHPLAY:
                        lst.Where(x => x.ElementName == OfferPanelElements.GeneralOffer).ToList().ForEach(x => { x.ElementVisibility = true; });
                        break;
                    case OfferSubTypes.MULTIPLIER:
                        lst.Where(x => x.ElementName == OfferPanelElements.GeneralOffer).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.GroupCode).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.Multiplier).ToList().ForEach(x => { x.ElementVisibility = true; });
                        break;
                }
            }

            else if (panel == PanelTypeEnum.PROMOTIONS)
            {
                switch (elements)
                {
                    case OfferSubTypes.SWEEPSTAKES:
                    case OfferSubTypes.GIVEAWAYFREE:
                    case OfferSubTypes.HOTSEAT:
                    case OfferSubTypes.GIVEAWAYEARN:
                    case OfferSubTypes.KIOSKGAME:
                    case OfferSubTypes.CASHGRAB:
                    case OfferSubTypes.FREESPIN:
                        lst.Where(x => x.ElementName == OfferPanelElements.GeneralOffer).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.MysteryPrize).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.SweepStakes).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.Entries).ToList().ForEach(x => { x.ElementVisibility = true; });

                        break;
                }

            }
            else if (panel == PanelTypeEnum.EVENT)
            {
                switch (elements)
                {
                    case OfferSubTypes.GOLF:
                    case OfferSubTypes.VIP:
                    case OfferSubTypes.SHOW:
                    case OfferSubTypes.FOOD:
                    case OfferSubTypes.SPORT:
                    case OfferSubTypes.HOLIDAY:
                    case OfferSubTypes.MISC:
                        lst.Where(x => x.ElementName == OfferPanelElements.EventCode).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.MaxGuests).ToList().ForEach(x => { x.ElementVisibility = true; });
                        break;
                }

            }
            else if (panel == PanelTypeEnum.AMENITIES)
            {
                switch (elements)
                {
                    case OfferSubTypes.BOWLINGCOMP:
                    case OfferSubTypes.BOWLINGDISCOUNT:
                    case OfferSubTypes.BOWLINGPAYWITHPOINTS:
                    case OfferSubTypes.MOVIECOMP:
                    case OfferSubTypes.MOVIEDISCOUNT:
                    case OfferSubTypes.MOVIEPAYWITHPOINTS:
                    case OfferSubTypes.RACETRACKCOMP:
                    case OfferSubTypes.RACETRACKDISCOUNT:
                    case OfferSubTypes.RACETRACKPAYWITHPOINTS:
                    case OfferSubTypes.SALONCOMP:
                    case OfferSubTypes.SALONDISCOUNT:
                    case OfferSubTypes.SALONPAYWITHPOINTS:
                    case OfferSubTypes.SPACOMP:
                    case OfferSubTypes.SPADISCOUNT:
                    case OfferSubTypes.SPAPAYWITHPOINTS:
                    case OfferSubTypes.GIFTSHOPCOMP:
                    case OfferSubTypes.GIFTSHOPDISCOUNT:
                    case OfferSubTypes.GIFTSHOPPAYWITHPOINTS:
                        lst.Where(x => x.ElementName == OfferPanelElements.GeneralOffer).ToList().ForEach(x => { x.ElementVisibility = true; });
                        break;
                    case OfferSubTypes.MISC:
                        break;
                }

            }

            else if (panel == PanelTypeEnum.MISC)
            {
                switch (elements)
                {
                    case OfferSubTypes.SURVEY:
                    case OfferSubTypes.BUS:
                    case OfferSubTypes.OTHER:
                        lst.Where(x => x.ElementName == OfferPanelElements.GeneralOffer).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.MysteryPrize).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.SweepStakes).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.Entries).ToList().ForEach(x => { x.ElementVisibility = true; });
                        break;
                }

            }


            else if (panel == PanelTypeEnum.SLOTDOLLAR)
            {
                switch (elements)
                {
                    case OfferSubTypes.DIRECTMARKETING:
                    case OfferSubTypes.TRANSPORTATION:
                    case OfferSubTypes.PROMOTION:
                    case OfferSubTypes.SERVICERECOVERY:
                    case OfferSubTypes.GENERALOFFER:
                    case OfferSubTypes.PRIZE:
                    case OfferSubTypes.HOST:
                    case OfferSubTypes.EARNANDGET:
                        lst.Where(x => x.ElementName == OfferPanelElements.RequireOfferRedemption).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.GeneralOffer).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.EarnPoints).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.EbonusCode).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.DaysToExpire).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.DaysToQualify).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.PlayAmount).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.GetAmount).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.CreditType).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.PINRequired).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.Increment).ToList().ForEach(x => { x.ElementVisibility = true; });
                        break;
                }

            }
            else if (panel == PanelTypeEnum.TOURNAMENT)
            {
                switch (elements)
                {
                    case OfferSubTypes.BINGO:
                    case OfferSubTypes.KENO:
                    case OfferSubTypes.SLOT:
                    case OfferSubTypes.TABLE:
                    case OfferSubTypes.POKER:
                    case OfferSubTypes.BLACKJACK:
                    case OfferSubTypes.BACCARAT:
                    case OfferSubTypes.PALGOW:
                    case OfferSubTypes.CRAPS:
                    case OfferSubTypes.GOLF:
                    case OfferSubTypes.SPINYOURWAY:
                    case OfferSubTypes.SHOPPINGSPREE:
                    case OfferSubTypes.MISC:
                        lst.Where(x => x.ElementName == OfferPanelElements.EventCode).ToList().ForEach(x => { x.ElementVisibility = true; });
                        lst.Where(x => x.ElementName == OfferPanelElements.MaxGuests).ToList().ForEach(x => { x.ElementVisibility = true; });
                        break;
                }

            }
            return lst;
        }

        /// <summary>
        /// Deploys the campaign.
        /// </summary>
        /// <param name="campaignId">The campaign identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="workstation">The workstation.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        public long DeployCampaign(long campaignId, string userId, string workstation, long propertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            long iret = 0;
            dbCommand = db.GetStoredProcCommand("OFR.USP_UC_ST_Transaction_ActivateCampaign");
            try
            {

                db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, campaignId);
                db.AddInParameter(dbCommand, "@UserID", DbType.String, userId);
                db.AddInParameter(dbCommand, "@Workstation", DbType.String, workstation);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);

                iret = Convert.ToInt32(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeployCampaign", "ManageCampaignDAL", ex.Message);
                iret = 0;
            }
            return iret;
        }

        /// <summary>
        /// Campaigns the notification email ins upd.
        /// </summary>
        /// <param name="objEmail">The object email.</param>
        /// <returns></returns>
        public long CampaignNotificationEmail_InsUpd(CampaignEmailsNotification objEmail)
        {
            long iret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_X_CampaignNotification_InsUpd]");

            db.AddInParameter(dbCommand, "@ID", DbType.Int64, objEmail.ID == null ? 0 : objEmail.ID);
            db.AddInParameter(dbCommand, "@CampaignNotificationEmailID", DbType.Int64, objEmail.CampaignNotificationEmailID);
            db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objEmail.CampaignID);
            db.AddInParameter(dbCommand, ACTIVE, DbType.Boolean, objEmail.Active);
            db.AddInParameter(dbCommand, CREATEDBY, DbType.AnsiString, objEmail.CreatedBy);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, objEmail.UpdatedBy);
            try
            {
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CampaignNotificationEmail_InsUpd", "ManageCampaignDAL", ex.Message);
                iret = 0;
            }
            return iret;
        }

        /// <summary>
        /// Gets the campaign email notification data.
        /// </summary>
        /// <param name="objCampaignEmail">The object campaign email.</param>
        /// <returns></returns>
        public List<CampaignEmailsNotification> GetCampaignEmailNotificationData(CampaignEmailsNotification objCampaignEmail)
        {
            var result = new List<CampaignEmailsNotification>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_X_CampaignNotification_Get]");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, objCampaignEmail.ID == 0 ? null : objCampaignEmail.ID);
            db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objCampaignEmail.CampaignID == 0 ? null : objCampaignEmail.CampaignID);
            db.AddInParameter(dbCommand, "@CampaignNotificationEmailID", DbType.Int64, objCampaignEmail.CampaignNotificationEmailID == 0 ? null : objCampaignEmail.CampaignNotificationEmailID);
            db.AddInParameter(dbCommand, ACTIVE, DbType.Boolean, objCampaignEmail.Active == false ? null : objCampaignEmail.Active);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new CampaignEmailsNotification();
                        data.ID = DataParser.GetSafeLong(reader, "ID", 0);
                        data.CampaignID = DataParser.GetSafeLong(reader, "CampaignID", 0);
                        data.CampaignNotificationEmailID = DataParser.GetSafeLong(reader, "CampaignNotificationEmailID", 0);
                        data.Active = DataParser.GetSafeBool(reader, "Active", false);
                        data.CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty);
                        data.UpdatedBy = DataParser.GetSafeString(reader, "updatedBy", string.Empty);
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCampaignEmailNotificationData", "ManageCampaignDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the pre post message data.
        /// </summary>
        /// <param name="objPrePostMessage">The object pre post message.</param>
        /// <returns></returns>
        public DataSet GetPrePostMessageData(CampaignEmailsNotification objPrePostMessage)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_X_CampaignEmailNotificationMessage_Get]");
            db.AddInParameter(dbCommand, CAMPAIGN_ID, DbType.Int64, objPrePostMessage.CampaignID == 0 ? 0 : objPrePostMessage.CampaignID);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPrePostMessageData", "ManageCampaignDAL", ex.Message);
            }
            return ds;
        }
    }
}
