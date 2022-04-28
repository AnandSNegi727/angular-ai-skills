using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using HA.HALo.WebApp.Entity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class ManageExternalCampaignDAL
    {
        #region Private variables
        /// <summary>
        /// The bucket balance dal
        /// </summary>
        private readonly ICampaignManagementDAL _manageExternalCampaignDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="BucketBalanceManager"/> class.
        /// </summary>
        public ManageExternalCampaignDAL()
        {
            _manageExternalCampaignDAL = new CampaignManagementDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BucketBalanceManager"/> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public ManageExternalCampaignDAL(ICampaignManagementDAL _dbop)
        {
            _manageExternalCampaignDAL = _dbop;
        }
        #endregion

        #region Get

        public long Get_CampaignByUID(string campaignUID)
        {
            long campaignID = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("VIZ.USP_UC_Campaign_GetByUID");
            db.AddInParameter(dbCommand, "@CampaignUID", DbType.String, campaignUID);
            using(IDataReader dataReader = db.ExecuteReader(dbCommand))
            { 
            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    campaignID = dataReader.GetInt64(0);
                }
            }
            }
            return campaignID;
        }

        #endregion

        #region Get Lists
        public DataSet Get_ImportList()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("VIZ.BIS2_Get_ImportList");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Get_ImportList", "ManageExternalCampaignDAL", ex.Message);
            }
            return ds;
        }

        public DataSet Get_HistoryList()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("VIZ.BIS2_Get_HistoryList");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Get_HistoryList", "ManageExternalCampaignDAL", ex.Message);
            }
            return ds;
        }
        #endregion

        #region Import
        public ManageExternalCampaignResult CampaignImportStart(long campaignID, string userID)
        {
            ManageExternalCampaignResult result = new ManageExternalCampaignResult();

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("VIZ.USP_UC_Campaign_Import_Start");
            db.AddInParameter(dbCommand, "@CampaignID", DbType.Int64, campaignID);
            db.AddInParameter(dbCommand, "@UserID", DbType.String, userID);
            using (IDataReader dataReader = db.ExecuteReader(dbCommand))
            {

                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        result.Result = dataReader.GetString(0);
                        result.Reason = dataReader.GetString(1);
                    }
                }
            }

            return result;
        }

        public bool CampaignImportExecute(string campaignID, string userId, long? propertyId)
        {
            bool isPrcoessedSuccess;
            try
            {
                long ofrCampaignId = 0;
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("VIZ.USP_VIZ_Campaign_Import");
                db.AddInParameter(dbCommand, "@CampaignID", DbType.String, campaignID);
                db.AddInParameter(dbCommand, "@UserID", DbType.String, userId);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {

                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            ofrCampaignId = DataParser.GetSafeLong(dataReader, "OFRCampaignID", 0);
                        }
                    }
                }

                SegmentImport(campaignID, userId);

                DataSet ds = GetImportedSegments(campaignID);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow drow in ds.Tables[0].Rows)
                    {
                        string segment_uid = drow["SEGMENT_UID"].ToString();
                        long segmentId = Convert.ToInt64(drow["HALoSegmentID"]);
                        string segName = drow["Name"].ToString();

                         SegmentCustomerImport(segment_uid, userId);

                         List<OfferDetails> offers = _manageExternalCampaignDAL.GetMasterOffersListBySegmentID(segmentId);

                         if (offers != null && offers.Count > 0 )
                         {
                             foreach (OfferDetails row in offers)
                             {
                                 long offerMasterId = row.OfferID;
                                 PlayerOfferImport(segmentId, offerMasterId, userId, segment_uid, propertyId);
                             }
                         }
                    }
                }
                isPrcoessedSuccess = true;
            }
            catch (Exception ex)
            {
                isPrcoessedSuccess = false;
                ErrorLoggerDAL.ErrorLog("CampaignImportExecute", "ManageExternalCampaignDAL", ex.Message);
            }
            return isPrcoessedSuccess;
        }
        #endregion

        #region GetIncompleteMessage
        public string GetIncompleteMessage(long campaignID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[VIZ].[VIZ_Campaign_IncompleteDetails]");
            string result = string.Empty;

            db.AddInParameter(dbCommand, "@CampaignID", DbType.Int64, campaignID);
            try
            {
                result = Convert.ToString(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetIncompleteMessage", "ManageExternalCampaignDAL", ex.Message);

            }
            return result;
        }
        #endregion

        #region SegmentImport

        public void SegmentImport(string campaignID, string userID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("VIZ.USP_VIZ_Segment_Import");

            db.AddInParameter(dbCommand, "@CampaignID", DbType.String, campaignID);
            db.AddInParameter(dbCommand, "@userID", DbType.String, userID);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SegmentImport", "ManageExternalCampaignDAL", ex.Message);
            }
        }

        public DataSet GetImportedSegments(string campaignID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("VIZ.USP_VIZ_Segment_Get");

            db.AddInParameter(dbCommand, "@CampaignID", DbType.String, campaignID);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetImportedSegments", "ManageExternalCampaignDAL", ex.Message);
            }
            return ds;
        }

        public bool SegmentOfferImport(string segmentID, string userID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("VIZ.USP_VIZ_SegmentOffer_Import");

            db.AddInParameter(dbCommand, "@SegmentID", DbType.String, segmentID);
            db.AddInParameter(dbCommand, "@UserID", DbType.String, userID);
            try
            {
                db.ExecuteNonQuery(dbCommand);
                result = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SegmentOfferImport", "ManageExternalCampaignDAL", ex.Message);

            }
            return result;
        }

        public bool SegmentCustomerImport(string segmentID, string userID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("VIZ.USP_VIZ_SegmentCustomer_Import");
            bool result = false;

            db.AddInParameter(dbCommand, "@SegmentID", DbType.String, segmentID);
            db.AddInParameter(dbCommand, "@UserID", DbType.String, userID);
            try
            {
                db.ExecuteNonQuery(dbCommand);
                result = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SegmentCustomerImport", "ManageExternalCampaignDAL", ex.Message);

            }
            return result;
        }

        public DataSet GetImportedSegmentOffers(string segmentId)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("VIZ.USP_VIZ_SegmentOffer_Get");

            db.AddInParameter(dbCommand, "@SegmentID", DbType.String, segmentId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetImportedSegments", "ManageExternalCampaignDAL", ex.Message);
            }
            return ds;
        }

        public bool PlayerOfferImport(long segmentId, long offerCodeId, string userId, string segment_uid, long? propertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("VIZ.USP_UC_PL_Offer_Import");
            bool result = false;

            db.AddInParameter(dbCommand, "@SegmentID", DbType.Int64, segmentId);
            db.AddInParameter(dbCommand, "@OfferMasterID", DbType.Int64, offerCodeId);
            db.AddInParameter(dbCommand, "@UserID", DbType.String, userId);
            db.AddInParameter(dbCommand, "@Segment_UID", DbType.String, segment_uid);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.String, propertyId);
            try
            {
                db.ExecuteNonQuery(dbCommand);
                result = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerOfferImport", "ManageExternalCampaignDAL", ex.Message);

            }
            return result;
        }

        #endregion
    }
}
