using System;
using System.Collections.Generic;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using ATI.Loyalty.WebApp.Business;
using Entity;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Reflection;
using System.Transactions;

namespace BUSINESS.DAL
{
    /// <summary>
    /// 
    /// </summary>
    public partial class EventManagementDal
    {
        #region Constants
        private const string OFFER_TYPE_ID_PARAM_NAME = "OfferTypeId";
        private const string OFFER_TYPE_PARAM_NAME = "OfferTypeName";
        private enum EnumEventStatus { New = 1, Active = 2, Inactive = 3, Expired = 4};
        #endregion
        /// <summary>
        /// Gets the master event details.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public DataTable GetMasterEventDetails(string value)
        {
            _ = new DataSet();
            DataTable ds = new DataTable();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetMasterEventDetails");
                db.AddInParameter(dbCommand, "@Status", DbType.String, value);
                DataSet masterDetails = db.ExecuteDataSet(dbCommand);
                if (masterDetails != null && masterDetails.Tables.Count > 0)
                {
                    ds = masterDetails.Tables[0];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMasterEventDetails", "EventManagementDal", ex.Message);
            }

            return ds;
        }

        /// <summary>
        /// Gets the master event details by master event identifier.
        /// </summary>
        /// <param name="masterEventId">The master event identifier.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <returns></returns>
        public DataSet GetMasterEventDetailsByMasterEventId(long masterEventId, long eventId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dsMasterEvent = new DataSet();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetMasterEventDetailsByMasterID");
                if (masterEventId > 0)
                    db.AddInParameter(dbCommand, "@EventMasterID", DbType.Int64, masterEventId);
                if (eventId > 0)
                    db.AddInParameter(dbCommand, "@EventID", DbType.Int64, eventId);
                dsMasterEvent = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMasterEventDetailsByMasterEventId", "EventManagementDal", ex.Message);
            }
            return dsMasterEvent;
        }

        /// <summary>
        /// Gets the event details by master event identifier.
        /// </summary>
        /// <param name="masterEventId">The master event identifier.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <returns></returns>
        public DataSet GetEventDetailsByMasterEventId(long masterEventId, long eventId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dsMasterEvent = new DataSet();
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetEventDetailsByMasterID");
                if (eventId > 0)
                    db.AddInParameter(dbCommand, "@EventID", DbType.Int64, eventId);
                dsMasterEvent = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMasterEventDetailsByMasterEventId", "EventManagementDal", ex.Message);
            }
            return dsMasterEvent;
        }

        /// <summary>
        /// Gets the offerlevel.
        /// </summary>
        /// <returns></returns>
        public DataSet GetOfferlevel()
        {
            var ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetOfferLevel");
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferLevel", "EventManagementDal", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the type of the offer.
        /// </summary>
        /// <returns></returns>
        public List<MasterOffer> GetOfferType()
        {
            List<MasterOffer> offers = new List<MasterOffer>();
            MasterOffer masterOffer;
            DataSet dsOfferType;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetOfferTypeForEvent");
                dsOfferType = db.ExecuteDataSet(dbCommand);

                if (dsOfferType != null && dsOfferType.Tables.Count > 0)
                {
                    foreach (DataRow offer in dsOfferType.Tables[0].AsEnumerable())
                    {
                        masterOffer = new MasterOffer();
                        masterOffer.OfferTypeName = SafeDataUtil.SafeString(offer[OFFER_TYPE_PARAM_NAME]);
                        masterOffer.OfferTypeId = SafeDataUtil.SafeLong(offer[OFFER_TYPE_ID_PARAM_NAME]);
                        offers.Add(masterOffer);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return offers;
        }

        /// <summary>
        /// Gets the type of the offer sub.
        /// </summary>
        /// <param name="offertypeid">The offertypeid.</param>
        /// <returns></returns>
        public DataSet GetOfferSubType(int offertypeid)
        {
            var ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetOfferSubTypeForEvent");
                db.AddInParameter(dbCommand, "@OfferTypeID", DbType.Int64, offertypeid);
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferSubType", "EventManagementDal", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the property.
        /// </summary>
        /// <returns></returns>
        public DataSet GetProperty()
        {
            var ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetOfferLevel");
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProperty", "EventManagementDal", ex.Message);
            }
            return ds;
        }
        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <returns></returns>
        public DataSet GetStatus()
        {
            var ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetStatus");
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetStatus", "EventManagementDal", ex.Message);
            }
            return ds;

        }

        /// <summary>
        /// Inserts the event type details.
        /// </summary>
        /// <param name="typeDetails">The type details.</param>
        /// <returns></returns>
        public long InsertEventTypeDetails(EventTypeDetail typeDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_EventType_Insert]");
            PopulateEventTypeParams(typeDetails, db, dbCommand);
            long eventTypeId;
            try
            {
                eventTypeId = (long)db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEventTypeDetails", "CarrierDal", ex.Message);
                return 0;
            }
            return eventTypeId;
        }

        /// <summary>
        /// Updates the event type details.
        /// </summary>
        /// <param name="typeDetails">The type details.</param>
        /// <returns></returns>
        public long UpdateEventTypeDetails(EventTypeDetail typeDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);

            long eventTypeId;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    var dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_EventType_Update]");
                    db.AddInParameter(dbCommand, "@EventTypeID", DbType.Int64, typeDetails.EventTypeID);
                    db.AddInParameter(dbCommand, "@EventTypeName", DbType.String, typeDetails.EventTypeName);
                    db.AddInParameter(dbCommand, "@EventTypeDescription", DbType.String, typeDetails.EventTypeDescription);
                    db.AddInParameter(dbCommand, "@Active", DbType.Boolean, typeDetails.Active);
                    db.AddInParameter(dbCommand, "@IsReservationStartDateTime", DbType.Boolean, typeDetails.IsReservationStartDateTime);
                    db.AddInParameter(dbCommand, "@IsReservationEndDateTime", DbType.Boolean, typeDetails.IsReservationEndDateTime);
                    db.AddInParameter(dbCommand, "@IsHotelRoomType", DbType.Boolean, typeDetails.IsHotelRoomType);
                    db.AddInParameter(dbCommand, "@IsTier", DbType.Boolean, typeDetails.IsTier);
                    db.AddInParameter(dbCommand, "@IsInterval", DbType.Boolean, typeDetails.IsInterval);
                    db.AddInParameter(dbCommand, "@UpdatedBY", DbType.String, typeDetails.UpdatedBy);
                    eventTypeId = (long)db.ExecuteScalar(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEventTypeDetails", "CarrierDal", ex.Message);
                return 0;
            }
            return eventTypeId;
        }

        /// <summary>
        /// Populates the event type parameters.
        /// </summary>
        /// <param name="typeDetails">The type details.</param>
        /// <param name="db">The database.</param>
        /// <param name="dbCommand">The database command.</param>
        private void PopulateEventTypeParams(EventTypeDetail typeDetails, Database db, DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@EventTypeName", DbType.String, typeDetails.EventTypeName);
            db.AddInParameter(dbCommand, "@EventTypeDescription", DbType.String, typeDetails.EventTypeDescription);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, typeDetails.Active);
            db.AddInParameter(dbCommand, "@IsReservationStartDateTime", DbType.Boolean, typeDetails.IsReservationStartDateTime);
            db.AddInParameter(dbCommand, "@IsReservationEndDateTime", DbType.Boolean, typeDetails.IsReservationEndDateTime);
            db.AddInParameter(dbCommand, "@IsHotelRoomType", DbType.Boolean, typeDetails.IsHotelRoomType);
            db.AddInParameter(dbCommand, "@IsTier", DbType.Boolean, typeDetails.IsTier);
            db.AddInParameter(dbCommand, "@IsInterval", DbType.Boolean, typeDetails.IsInterval);
            db.AddInParameter(dbCommand, "@CreatedBY", DbType.String, typeDetails.CreatedBy);
            db.AddInParameter(dbCommand, "@UpdatedBY", DbType.String, typeDetails.UpdatedBy);
        }

        /// <summary>
        /// Inserts the master event details.
        /// </summary>
        /// <param name="masterEventObj">The master event object.</param>
        /// <returns></returns>
        public long InsertMasterEventDetails(NewMasterEvent masterEventObj)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_AddEventMaster]");
            try
            {
                PopulateCommandParams(masterEventObj, db, dbCommand);
                long masterEventDetail = (long)db.ExecuteScalar(dbCommand);
                return masterEventDetail;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOperatorDetails", "ManageEventDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Updates the master event details.
        /// </summary>
        /// <param name="masterEventObj">The master event object.</param>
        /// <returns></returns>
        public long UpdateMasterEventDetails(NewMasterEvent masterEventObj)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_AddEventMaster]");
            try
            {
                PopulateCommandParams(masterEventObj, db, dbCommand);
                long masterEventDetail = (long)db.ExecuteScalar(dbCommand);
                return masterEventDetail;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateMasterEventDetails", "ManageEventDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Gets all event type list.
        /// </summary>
        /// <param name="eventType">Type of the event.</param>
        /// <returns></returns>
        public List<EventTypeDetail> GetAllEventTypeList(EventTypeDetail eventType)
        {
            List<EventTypeDetail> eventTypeList = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_EventType_Get]");
            db.AddInParameter(dbCommand, "@EventType", DbType.String, eventType.EventTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, eventType.Active);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        eventTypeList = new List<EventTypeDetail>();
                        while (dataReader.Read())
                        {
                            EventTypeDetail detail = new EventTypeDetail();
                            detail.EventTypeName = dataReader["EventType"].ToString();
                            detail.EventTypeID = Convert.ToInt64(dataReader["EventTypeID"]);
                            detail.Active = Convert.ToBoolean(dataReader["Active"]);
                            eventTypeList.Add(detail);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllEventTypeList", "ManageEventDAL", ex.Message);
            }
            return eventTypeList;
        }

        /// <summary>
        /// Gets the event type by event type identifier.
        /// </summary>
        /// <param name="eventTypeID">The event type identifier.</param>
        /// <returns></returns>
        public EventTypeDetail GetEventTypeByEventTypeID(long eventTypeID)
        {
            EventTypeDetail eventTypeDetail = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_GetEventTypeDetailsByEventTypeID]");
            db.AddInParameter(dbCommand, "@EventTypeID", DbType.String, eventTypeID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        dataReader.Read();
                        eventTypeDetail = new EventTypeDetail();
                        eventTypeDetail.EventTypeID = Convert.ToInt64(dataReader["EventTypeID"]);
                        eventTypeDetail.EventTypeName = dataReader["EventType"].ToString();
                        eventTypeDetail.EventTypeDescription = dataReader["EventTypeDesc"].ToString();
                        eventTypeDetail.Active = Convert.ToBoolean(dataReader["Active"]);
                        eventTypeDetail.IsReservationStartDateTime = Convert.ToBoolean(dataReader["IsReservationStartDateTime"]);
                        eventTypeDetail.IsReservationEndDateTime = Convert.ToBoolean(dataReader["IsReservationEndDateTime"]);
                        eventTypeDetail.IsHotelRoomType = Convert.ToBoolean(dataReader["IsHotelRoomType"]);
                        eventTypeDetail.IsTier = Convert.ToBoolean(dataReader["IsTier"]);
                        eventTypeDetail.IsInterval = Convert.ToBoolean(dataReader["IsInterval"]);
                        eventTypeDetail.CreatedBy = dataReader["CreatedBy"].ToString();


                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPhotoByEventPhotoID", "ManageEventDAL", ex.Message);
            }
            return eventTypeDetail;
        }

        /// <summary>
        /// Populates the command parameters.
        /// </summary>
        /// <param name="_masterObj">The master object.</param>
        /// <param name="db">The database.</param>
        /// <param name="dbCommand">The database command.</param>
        private void PopulateCommandParams(NewMasterEvent _masterObj, Database db, System.Data.Common.DbCommand dbCommand)
        {
            if (_masterObj.MasterEventID > 0)
                db.AddInParameter(dbCommand, "@MasterEventId", DbType.String, _masterObj.MasterEventID);

            db.AddInParameter(dbCommand, "@MasterEventName", DbType.String, _masterObj.MasterEventName);
            db.AddInParameter(dbCommand, "@MasterEventCode", DbType.String, _masterObj.MasterEventCode);
            db.AddInParameter(dbCommand, "@MasterEvenDesc", DbType.String, _masterObj.MasterEventDesc);
            db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, _masterObj.StartDate);
            db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, _masterObj.EndDate);
            if (_masterObj.EventStatusID > 0)
                db.AddInParameter(dbCommand, "@EventStatusID", DbType.Int64, _masterObj.EventStatusID);
            if (_masterObj.OfferLevelID > 0)
                db.AddInParameter(dbCommand, "@OfferLevelID", DbType.Int64, _masterObj.OfferLevelID);
            if (_masterObj.OfferID > 0)
                db.AddInParameter(dbCommand, "@OfferId", DbType.Int64, _masterObj.OfferID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, _masterObj.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, _masterObj.CreatedBy);

        }

        /// <summary>
        /// Gets the master details.
        /// </summary>
        /// <param name="searchCriteria">The search criteria.</param>
        /// <returns></returns>
        public List<EVTMasterEventSearchCriteria> GetMasterDetails(EVTMasterEventSearchCriteria searchCriteria)
        {
            List<EVTMasterEventSearchCriteria> masterSearchDetail = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_SearchMasterEvent]");
            if (!string.IsNullOrWhiteSpace(searchCriteria.MasterEventName))
            {
                db.AddInParameter(dbCommand, "@MasterEventName", DbType.String, searchCriteria.MasterEventName);
            }
            if (!string.IsNullOrWhiteSpace(searchCriteria.MasterEventCode))
            {
                db.AddInParameter(dbCommand, "@MasterEventCode", DbType.String, searchCriteria.MasterEventCode);
            }
            if (searchCriteria.StartDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, searchCriteria.StartDate);
            }

            if (searchCriteria.EndDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, searchCriteria.EndDate);
            }

            if (searchCriteria.EventStatus != -1)
            {
                db.AddInParameter(dbCommand, "@EventStatusID",DbType.Int64, searchCriteria.EventStatus);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        masterSearchDetail = new List<EVTMasterEventSearchCriteria>();
                        while (dataReader.Read())
                        {
                            EVTMasterEventSearchCriteria details = new EVTMasterEventSearchCriteria();
                            details.MasterEventCode = dataReader["MasterEventCode"] == DBNull.Value ? string.Empty : dataReader["MasterEventCode"].ToString();
                            details.MasterEventName = dataReader["MasterEventName"] == DBNull.Value ? string.Empty : dataReader["MasterEventName"].ToString();

                            if (dataReader["StartDate"] != DBNull.Value)
                            {
                                details.StartDate = Convert.ToDateTime(dataReader["StartDate"]);
                            }

                            if (dataReader["EndDate"] != DBNull.Value)
                            {
                                details.EndDate = Convert.ToDateTime(dataReader["EndDate"]);
                            }
                            details.EventStatusVal = dataReader["EventStatus"] == DBNull.Value ? string.Empty : dataReader["EventStatus"].ToString();
                            if (dataReader["EventMasterID"] != DBNull.Value)
                            {
                                details.EventMasterId = Convert.ToInt64(dataReader["EventMasterID"]);
                            }
                            masterSearchDetail.Add(details);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMasterDetails", "AwardManageEventDAL", ex.Message);
            }
            return masterSearchDetail;
        }

        /// <summary>
        /// Gets the offer details.
        /// </summary>
        /// <param name="searchCriteria">The search criteria.</param>
        /// <returns></returns>
        public List<OfferSearchCriteria> GetOfferDetails(OfferSearchCriteria searchCriteria)
        {
            List<OfferSearchCriteria> masterSearchDetail = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_SearchOfferForEvent]");
            if (!string.IsNullOrWhiteSpace(searchCriteria.CampaignName))
            {
                db.AddInParameter(dbCommand, "@CampaignName", DbType.String, searchCriteria.CampaignName);
            }
            if (!string.IsNullOrWhiteSpace(Convert.ToString(searchCriteria.CampaignCode)))
            {
                db.AddInParameter(dbCommand, "@CampaignCode", DbType.String, searchCriteria.CampaignCode);
            }
            if (searchCriteria.StartDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@CampStartDate", DbType.DateTime, searchCriteria.StartDate);
            }

            if (searchCriteria.EndDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@CampEndDate", DbType.DateTime, searchCriteria.EndDate);
            }

            if (searchCriteria.OfferStartDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@OfferStartDate", DbType.DateTime, searchCriteria.OfferStartDate);
            }

            if (searchCriteria.OfferEndDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@OfferEndDate", DbType.DateTime, searchCriteria.OfferEndDate);
            }

            if (!string.IsNullOrWhiteSpace(searchCriteria.OfferName))
            {
                db.AddInParameter(dbCommand, "@OfferName", DbType.String, searchCriteria.OfferName);
            }
            if (!string.IsNullOrWhiteSpace(searchCriteria.OfferCode))
            {
                db.AddInParameter(dbCommand, "@OfferCode", DbType.String, searchCriteria.OfferCode);
            }
            if (Convert.ToInt64(searchCriteria.OfferType) != -1)
            {
                db.AddInParameter(dbCommand, "@OfferTypeID", DbType.Int64, Convert.ToInt64(searchCriteria.OfferType));
            }
            if (!string.IsNullOrWhiteSpace(searchCriteria.OfferSubType))
            {
                if (Convert.ToInt64(searchCriteria.OfferSubType) != -1)
                    db.AddInParameter(dbCommand, "@OfferSubTypeID", DbType.Int64, Convert.ToInt64(searchCriteria.OfferSubType));
            }

            if (searchCriteria.property != -1)
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, searchCriteria.property);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        masterSearchDetail = new List<OfferSearchCriteria>();
                        while (dataReader.Read())
                        {
                            OfferSearchCriteria details = new OfferSearchCriteria();
                            details.CampaignName = dataReader["CampaignName"] == DBNull.Value ? string.Empty : dataReader["CampaignName"].ToString();
                            details.OfferName = dataReader["OfferName"] == DBNull.Value ? string.Empty : dataReader["OfferName"].ToString();

                            if (dataReader["CampaignStartDate"] != DBNull.Value)
                            {
                                details.StartDate = Convert.ToDateTime(dataReader["CampaignStartDate"]);
                            }

                            if (dataReader["CampaignEndDate"] != DBNull.Value)
                            {
                                details.EndDate = Convert.ToDateTime(dataReader["CampaignEndDate"]);
                            }

                            if (dataReader["AvailableStartDate"] != DBNull.Value)
                            {
                                details.OfferStartDate = Convert.ToDateTime(dataReader["AvailableStartDate"]);
                            }

                            if (dataReader["AvailableEndDate"] != DBNull.Value)
                            {
                                details.OfferEndDate = Convert.ToDateTime(dataReader["AvailableEndDate"]);
                            }
                            details.OfferName = dataReader["OfferName"] == DBNull.Value ? string.Empty : dataReader["OfferName"].ToString();
                            if (dataReader["ID"] != DBNull.Value)
                            {
                                details.OfferID = Convert.ToInt64(dataReader["ID"]);
                            }
                            if (dataReader["CampaignID"] != DBNull.Value)
                            {
                                details.CampaignID = Convert.ToInt64(dataReader["CampaignID"]);
                            }
                            details.OfferType = dataReader["OfferTypeName"] == DBNull.Value ? string.Empty : dataReader["OfferTypeName"].ToString();

                            if (dataReader["PropertyID"] != DBNull.Value)
                            {
                                details.property = Convert.ToInt64(dataReader["PropertyID"]);
                            }
                            if (dataReader["propertyName"] != DBNull.Value)
                            {
                                details.propertyName = Convert.ToString(dataReader["propertyName"]);
                            }

                            if (dataReader["IsKiosk"] != DBNull.Value)
                            {
                                details.IsKiosk = Convert.ToBoolean(dataReader["IsKiosk"]);
                            }
                            if (dataReader["IsPrivate"] != DBNull.Value)
                            {
                                details.IsPrivate = Convert.ToBoolean(dataReader["IsPrivate"]);
                            }
                            masterSearchDetail.Add(details);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return masterSearchDetail;
        }

        /// <summary>
        /// Gets the offer search details.
        /// </summary>
        /// <param name="searchCriteria">The search criteria.</param>
        /// <returns></returns>
        public List<OfferSearchCriteria> GetOfferSearchDetails(OfferSearchCriteria searchCriteria)
        {
            List<OfferSearchCriteria> masterSearchDetail = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_X_SearchOfferMaster]");
            if (!string.IsNullOrWhiteSpace(searchCriteria.CampaignName))
            {
                db.AddInParameter(dbCommand, "@CampaignName", DbType.String, searchCriteria.CampaignName);
            }
            if (!string.IsNullOrWhiteSpace(Convert.ToString(searchCriteria.CampaignCode)))
            {
                db.AddInParameter(dbCommand, "@CampaignCode", DbType.String, searchCriteria.CampaignCode);
            }
            if (searchCriteria.StartDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@CampStartDate", DbType.DateTime, searchCriteria.StartDate);
            }

            if (searchCriteria.EndDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@CampEndDate", DbType.DateTime, searchCriteria.EndDate);
            }

            if (searchCriteria.OfferStartDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@OfferStartDate", DbType.DateTime, searchCriteria.OfferStartDate);
            }

            if (searchCriteria.OfferEndDate != DateTime.MinValue)
            {
                db.AddInParameter(dbCommand, "@OfferEndDate", DbType.DateTime, searchCriteria.OfferEndDate);
            }

            if (!string.IsNullOrWhiteSpace(searchCriteria.OfferName))
            {
                db.AddInParameter(dbCommand, "@OfferName", DbType.String, searchCriteria.OfferName);
            }
            if (!string.IsNullOrWhiteSpace(searchCriteria.OfferCode))
            {
                db.AddInParameter(dbCommand, "@OfferCode", DbType.String, searchCriteria.OfferCode);
            }
            if (Convert.ToInt32(searchCriteria.OfferType) != -1)
            {
                db.AddInParameter(dbCommand, "@OfferTypeID", DbType.Int32, Convert.ToInt32(searchCriteria.OfferType));
            }
            if (!string.IsNullOrWhiteSpace(searchCriteria.OfferSubType))
            {
                if (Convert.ToInt32(searchCriteria.OfferSubType) != -1)
                    db.AddInParameter(dbCommand, "@OfferSubTypeID", DbType.Int32, Convert.ToInt32(searchCriteria.OfferSubType));
            }

            if (searchCriteria.property != -1)
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int32, searchCriteria.property);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        masterSearchDetail = new List<OfferSearchCriteria>();
                        while (dataReader.Read())
                        {
                            OfferSearchCriteria details = new OfferSearchCriteria();
                            details.CampaignName = dataReader["CampaignName"] == DBNull.Value ? string.Empty : dataReader["CampaignName"].ToString();
                            details.OfferName = dataReader["OfferName"] == DBNull.Value ? string.Empty : dataReader["OfferName"].ToString();

                            if (dataReader["CampaignStartDate"] != DBNull.Value)
                            {
                                details.StartDate = Convert.ToDateTime(dataReader["CampaignStartDate"]);
                            }

                            if (dataReader["CampaignEndDate"] != DBNull.Value)
                            {
                                details.EndDate = Convert.ToDateTime(dataReader["CampaignEndDate"]);
                            }

                            if (dataReader["AvailableStartDate"] != DBNull.Value)
                            {
                                details.OfferStartDate = Convert.ToDateTime(dataReader["AvailableStartDate"]);
                            }

                            if (dataReader["AvailableEndDate"] != DBNull.Value)
                            {
                                details.OfferEndDate = Convert.ToDateTime(dataReader["AvailableEndDate"]);
                            }
                            details.OfferName = dataReader["OfferName"] == DBNull.Value ? string.Empty : dataReader["OfferName"].ToString();
                            if (dataReader["ID"] != DBNull.Value)
                            {
                                details.OfferID = Convert.ToInt64(dataReader["ID"]);
                            }
                            if (dataReader["CampaignID"] != DBNull.Value)
                            {
                                details.CampaignID = Convert.ToInt64(dataReader["CampaignID"]);
                            }
                            details.OfferType = dataReader["OfferTypeName"] == DBNull.Value ? string.Empty : dataReader["OfferTypeName"].ToString();

                            if (dataReader["PropertyID"] != DBNull.Value)
                            {
                                details.property = Convert.ToInt64(dataReader["PropertyID"]);
                            }
                            if (dataReader["PropertyName"] != DBNull.Value)
                            {
                                details.propertyName = Convert.ToString(dataReader["PropertyName"]);
                            }

                            masterSearchDetail.Add(details);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMasterDetails", "AwardManageEventDAL", ex.Message);
            }
            return masterSearchDetail;
        }

        /// <summary>
        /// Gets the tier.
        /// </summary>
        /// <returns></returns>
        public DataSet GetTier()
        {
            var ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Tier_Get");
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTier", "EventManagementDal", ex.Message);
            }
            return ds;

        }
        /// <summary>
        /// Gets the bucket.
        /// </summary>
        /// <returns></returns>
        public DataSet GetBucket()
        {
            var ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Tier_Get");
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucket", "EventManagementDal", ex.Message);
            }
            return ds;

        }
        
        /// <summary>
        /// Inserts the event block.
        /// </summary>
        /// <param name="objEventblock">The object eventblock.</param>
        /// <returns></returns>
        public long InsertEventBlock(EventSheduleBlock objEventblock)
        {
            long result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_EventScheduleBlock_Insert]");
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    db.AddInParameter(dbCommand, "@EventID", DbType.Int64, objEventblock.EventID);
                    db.AddInParameter(dbCommand, "@EventScheduleID", DbType.Int64, objEventblock.EventScheduleID);
                    db.AddInParameter(dbCommand, "@BlockName", DbType.String, objEventblock.BlockName);
                    db.AddInParameter(dbCommand, "@BlockCode", DbType.String, objEventblock.BlockCode);
                    db.AddInParameter(dbCommand, "@BlockCount", DbType.Int32, objEventblock.BlockCount);
                    db.AddInParameter(dbCommand, "@ReservationStartDateTime", DbType.DateTime, objEventblock.ReservationStartDateTime);
                    db.AddInParameter(dbCommand, "@ReservationEndDateTime", DbType.DateTime, objEventblock.ReservationEndDateTime);
                    db.AddInParameter(dbCommand, "@MaxAllowedPerPlayer", DbType.Int32, objEventblock.MaxAllowedPerPlayer);
                    db.AddInParameter(dbCommand, "@BlockValue", DbType.Decimal, objEventblock.BlockValue);
                    db.AddInParameter(dbCommand, "@CostToPlayer", DbType.Decimal, objEventblock.CostToPlayer);

                    if (objEventblock.BucketViewID > 0)
                        db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int64, objEventblock.BucketViewID);
                    else
                    {
                        db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int64, null);
                    }

                    db.AddInParameter(dbCommand, "@NotificationEmailAddress", DbType.String, objEventblock.NotificationEmailAddress);
                    db.AddInParameter(dbCommand, "@NotifyAvailableCount", DbType.Int32, objEventblock.NotifyAvailableCount);
                    db.AddInParameter(dbCommand, "@BlockOverage", DbType.Int32, objEventblock.BlockOverage);
                    db.AddInParameter(dbCommand, "@BlockOverageType", DbType.Int32, objEventblock.BlockOverageType);

                    if (objEventblock.OfferID > 0)
                        db.AddInParameter(dbCommand, "@OfferID", DbType.Int64, objEventblock.OfferID);
                    if (objEventblock.TierID > 0)
                        db.AddInParameter(dbCommand, "@TierID", DbType.Int64, objEventblock.TierID);

                    db.AddInParameter(dbCommand, "@HotelRoomType", DbType.String, objEventblock.HotelRoomType);
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objEventblock.CreatedBy);
                    db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEventblock.Active);
                    result = Convert.ToInt64(db.ExecuteNonQuery(dbCommand));
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEventBlock", "AwardManageEventDAL", ex.Message);
                return 0;
            }
            return result;
        }

        /// <summary>
        /// Updates the event schedule block.
        /// </summary>
        /// <param name="objEventblock">The object eventblock.</param>
        /// <returns></returns>
        public long UpdateEventScheduleBlock(EventSheduleBlock objEventblock)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_EventScheduleBlock_Upd]");
            long result;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.String, objEventblock.EventScheduleBlockID);
                    if (objEventblock.EventScheduleID > 0)
                        db.AddInParameter(dbCommand, "@EventScheduleID", DbType.Int64, objEventblock.EventScheduleID);
                    db.AddInParameter(dbCommand, "@BlockName", DbType.String, objEventblock.BlockName);
                    db.AddInParameter(dbCommand, "@BlockCount", DbType.Int32, objEventblock.BlockCount);
                    db.AddInParameter(dbCommand, "@BlockCode", DbType.Int32, objEventblock.BlockCode);
                    db.AddInParameter(dbCommand, "@ReservationStartDateTime", DbType.DateTime, objEventblock.ReservationStartDateTime);
                    db.AddInParameter(dbCommand, "@ReservationEndDateTime", DbType.DateTime, objEventblock.ReservationEndDateTime);
                    db.AddInParameter(dbCommand, "@MaxAllowedPerPlayer", DbType.Int32, objEventblock.MaxAllowedPerPlayer);
                    db.AddInParameter(dbCommand, "@BlockValue", DbType.Decimal, objEventblock.BlockValue);
                    db.AddInParameter(dbCommand, "@CostToPlayer", DbType.Decimal, objEventblock.CostToPlayer);
                    if (objEventblock.BucketViewID > 0)
                        db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int64, objEventblock.BucketViewID);
                   
                    db.AddInParameter(dbCommand, "@NotificationEmailAddress", DbType.String, objEventblock.NotificationEmailAddress);
                    db.AddInParameter(dbCommand, "@NotifyAvailableCount", DbType.Int32, objEventblock.NotifyAvailableCount);
                    db.AddInParameter(dbCommand, "@BlockOverage", DbType.Int32, objEventblock.BlockOverage);
                    db.AddInParameter(dbCommand, "@BlockOverageType", DbType.Int32, objEventblock.BlockOverageType);
                    if (objEventblock.OfferID > 0)
                        db.AddInParameter(dbCommand, "@OfferID", DbType.Int64, objEventblock.OfferID);
                    db.AddInParameter(dbCommand, "@TierID", DbType.Int64, objEventblock.TierID);
                    db.AddInParameter(dbCommand, "@HotelRoomType", DbType.String, objEventblock.HotelRoomType);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objEventblock.UpdatedBy);
                    db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEventblock.Active);

                    result = db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateEventBlock", "AwardManageEventDAL", ex.Message);
                return 0;
            }
            return result;
        }

        /// <summary>
        /// Deletes the event block.
        /// </summary>
        /// <param name="objEventblock">The object eventblock.</param>
        /// <returns></returns>
        public long DeleteEventBlock(EventSheduleBlock objEventblock)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            long result;
            try
            {

                using (TransactionScope scope = new TransactionScope())
                {

                    DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_EventBlock_Del]");
                    db.AddInParameter(dbCommand, "@EventBlockID", DbType.String, objEventblock.EventScheduleBlockID);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objEventblock.UpdatedBy);
                    result = db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateEventBlock", "AwardManageEventDAL", ex.Message);
                return 0;
            }
            return result;
        }

        /// <summary>
        /// Inserts the event details.
        /// </summary>
        /// <param name="eventDetails">The event details.</param>
        /// <returns></returns>
        public long InsertEventDetails(Event eventDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            long result;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_Event_Insert]");
                    db.AddInParameter(dbCommand, "@EventMasterID", DbType.Int64, eventDetails.EventMasterID);
                    db.AddInParameter(dbCommand, "@EventName", DbType.String, eventDetails.EventName);
                    db.AddInParameter(dbCommand, "@EventDesc", DbType.String, eventDetails.EventDesc);
                    db.AddInParameter(dbCommand, "@EventCode", DbType.String, eventDetails.EventCode);
                    db.AddInParameter(dbCommand, "@EventTypeID", DbType.Int64, eventDetails.EventTypeID);
                    db.AddInParameter(dbCommand, "@Active", DbType.Boolean, eventDetails.Active);
                    db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, eventDetails.PropertyID);
                    db.AddInParameter(dbCommand, "@HostName", DbType.String, eventDetails.HostName);
                    db.AddInParameter(dbCommand, "@OfferID", DbType.Int64, eventDetails.OfferID);
                    db.AddInParameter(dbCommand, "@IsSpecificDate", DbType.Boolean, eventDetails.IsSpecificDate);
                    db.AddInParameter(dbCommand, "@StartDateTime", DbType.DateTime, eventDetails.StartDateTime);
                    db.AddInParameter(dbCommand, "@EndDateTime", DbType.DateTime, eventDetails.EndDateTime);
                    db.AddInParameter(dbCommand, "@IsWeekly", DbType.Boolean, eventDetails.IsWeekly);
                    db.AddInParameter(dbCommand, "@Monday", DbType.Boolean, eventDetails.Monday);
                    db.AddInParameter(dbCommand, "@Tuesday", DbType.Boolean, eventDetails.Tuesday);
                    db.AddInParameter(dbCommand, "@Wednesday", DbType.Boolean, eventDetails.Wednesday);
                    db.AddInParameter(dbCommand, "@Thursday", DbType.Boolean, eventDetails.Thursday);
                    db.AddInParameter(dbCommand, "@Friday", DbType.Boolean, eventDetails.Friday);
                    db.AddInParameter(dbCommand, "@Saturday", DbType.Boolean, eventDetails.Saturday);
                    db.AddInParameter(dbCommand, "@Sunday", DbType.Boolean, eventDetails.Sunday);
                    db.AddInParameter(dbCommand, "@IsMonthly", DbType.Boolean, eventDetails.IsMonthly);
                    db.AddInParameter(dbCommand, "@DayOfMonth", DbType.Int32, eventDetails.DayOfMonth);
                    db.AddInParameter(dbCommand, "@IsYearly", DbType.Boolean, eventDetails.IsYearly);
                    db.AddInParameter(dbCommand, "@YearlyMonth", DbType.Int32, eventDetails.YearlyMonth);
                    db.AddInParameter(dbCommand, "@YearlyDay", DbType.Int32, eventDetails.YearlyDay);
                    db.AddInParameter(dbCommand, "@RecurranceStartDate", DbType.DateTime, eventDetails.RecurranceStartDate);
                    db.AddInParameter(dbCommand, "@RecurranceEndDate", DbType.DateTime, eventDetails.RecurranceEndDate);
                    db.AddInParameter(dbCommand, "@RecurranceOccurances", DbType.Int32, eventDetails.RecurranceOccurances);
                    db.AddInParameter(dbCommand, "@RecurranceStartTime", DbType.DateTime, eventDetails.RecurranceStartTime);
                    db.AddInParameter(dbCommand, "@RecurranceEndTime", DbType.DateTime, eventDetails.RecurranceEndTime);
                    db.AddInParameter(dbCommand, "@RecurranceNumberOfNights", DbType.Int32, eventDetails.RecurranceNumberOfNights);
                    db.AddInParameter(dbCommand, "@AddInterval", DbType.Boolean, eventDetails.AddInterval);
                    db.AddInParameter(dbCommand, "@BlockName", DbType.String, eventDetails.BlockName);
                    db.AddInParameter(dbCommand, "@BlockMinutes", DbType.Int32, eventDetails.BlockMinutes);
                    db.AddInParameter(dbCommand, "@BlockOccurances", DbType.Int32, eventDetails.BlockOccurances);
                    db.AddInParameter(dbCommand, "@BlockCount", DbType.Int32, eventDetails.BlockCount);
                    db.AddInParameter(dbCommand, "@BlockOverageType", DbType.String, eventDetails.BlockOverageType);
                    db.AddInParameter(dbCommand, "@BlockOverageValue", DbType.Int32, eventDetails.BlockOverageValue);
                    db.AddInParameter(dbCommand, "@BlockOfferID", DbType.Int64, eventDetails.BlockOfferID);
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, eventDetails.CreatedBy);
                    db.AddInParameter(dbCommand, "@BlockCode", DbType.String, eventDetails.BlockCode);
                    result = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEventDetails", "AwardManageEventDAL", ex.Message);
                return 0;
            }
            return result;
        }

        /// <summary>
        /// Updates the event details.
        /// </summary>
        /// <param name="eventDetails">The event details.</param>
        /// <returns></returns>
        public long UpdateEventDetails(Event eventDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            long result;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_Event_Update]");
                    db.AddInParameter(dbCommand, "@EventID", DbType.Int64, eventDetails.EventID);
                    db.AddInParameter(dbCommand, "@EventMasterID", DbType.Int64, eventDetails.EventMasterID);
                    db.AddInParameter(dbCommand, "@EventName", DbType.String, eventDetails.EventName);
                    db.AddInParameter(dbCommand, "@EventDesc", DbType.String, eventDetails.EventDesc);
                    db.AddInParameter(dbCommand, "@EventCode", DbType.String, eventDetails.EventCode);
                    db.AddInParameter(dbCommand, "@EventTypeID", DbType.Int64, eventDetails.EventTypeID);
                    db.AddInParameter(dbCommand, "@Active", DbType.Boolean, eventDetails.Active);
                    db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, eventDetails.PropertyID);
                    db.AddInParameter(dbCommand, "@HostName", DbType.String, eventDetails.HostName);
                    db.AddInParameter(dbCommand, "@OfferID", DbType.Int64, eventDetails.OfferID);
                    db.AddInParameter(dbCommand, "@IsSpecificDate", DbType.Boolean, eventDetails.IsSpecificDate);
                    db.AddInParameter(dbCommand, "@StartDateTime", DbType.DateTime, eventDetails.StartDateTime);
                    db.AddInParameter(dbCommand, "@EndDateTime", DbType.DateTime, eventDetails.EndDateTime);
                    db.AddInParameter(dbCommand, "@IsWeekly", DbType.Boolean, eventDetails.IsWeekly);
                    db.AddInParameter(dbCommand, "@Monday", DbType.Boolean, eventDetails.Monday);
                    db.AddInParameter(dbCommand, "@Tuesday", DbType.Boolean, eventDetails.Tuesday);
                    db.AddInParameter(dbCommand, "@Wednesday", DbType.Boolean, eventDetails.Wednesday);
                    db.AddInParameter(dbCommand, "@Thursday", DbType.Boolean, eventDetails.Thursday);
                    db.AddInParameter(dbCommand, "@Friday", DbType.Boolean, eventDetails.Friday);
                    db.AddInParameter(dbCommand, "@Saturday", DbType.Boolean, eventDetails.Saturday);
                    db.AddInParameter(dbCommand, "@Sunday", DbType.Boolean, eventDetails.Sunday);
                    db.AddInParameter(dbCommand, "@IsMonthly", DbType.Boolean, eventDetails.IsMonthly);
                    db.AddInParameter(dbCommand, "@DayOfMonth", DbType.Int32, eventDetails.DayOfMonth);
                    db.AddInParameter(dbCommand, "@IsYearly", DbType.Boolean, eventDetails.IsYearly);
                    db.AddInParameter(dbCommand, "@YearlyMonth", DbType.Int32, eventDetails.YearlyMonth);
                    db.AddInParameter(dbCommand, "@YearlyDay", DbType.Int32, eventDetails.YearlyDay);
                    if (eventDetails.IsScheduleChanged)
                    {
                        db.AddInParameter(dbCommand, "@RecurranceStartDate", DbType.DateTime, eventDetails.RecurranceStartDate);
                        if (eventDetails.RecurranceEndDate.ToString() != "1/1/0001 12:00:00 AM")
                            db.AddInParameter(dbCommand, "@RecurranceEndDate", DbType.DateTime, eventDetails.RecurranceEndDate);
                    }
                    db.AddInParameter(dbCommand, "@RecurranceOccurances", DbType.Int32, eventDetails.RecurranceOccurances);
                    db.AddInParameter(dbCommand, "@RecurranceStartTime", DbType.DateTime, eventDetails.RecurranceStartTime == "" ? null : eventDetails.RecurranceStartTime);
                    db.AddInParameter(dbCommand, "@RecurranceEndTime", DbType.DateTime, eventDetails.RecurranceEndTime == "" ? null : eventDetails.RecurranceEndTime);
                    db.AddInParameter(dbCommand, "@RecurranceNumberOfNights", DbType.Int32, eventDetails.RecurranceNumberOfNights);
                    db.AddInParameter(dbCommand, "@AddInterval", DbType.Boolean, eventDetails.AddInterval);
                    db.AddInParameter(dbCommand, "@BlockName", DbType.String, eventDetails.BlockName);
                    db.AddInParameter(dbCommand, "@BlockMinutes", DbType.Int32, eventDetails.BlockMinutes);
                    db.AddInParameter(dbCommand, "@BlockOccurances", DbType.Int32, eventDetails.BlockOccurances);
                    db.AddInParameter(dbCommand, "@BlockCount", DbType.Int32, eventDetails.BlockCount);
                    db.AddInParameter(dbCommand, "@BlockOverageType", DbType.String, eventDetails.BlockOverageType);
                    db.AddInParameter(dbCommand, "@BlockOverageValue", DbType.Int32, eventDetails.BlockOverageValue);
                    db.AddInParameter(dbCommand, "@BlockOfferID", DbType.Int64, eventDetails.BlockOfferID);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, eventDetails.UpdatedBy);
                    db.AddInParameter(dbCommand, "@IsScheduleChanged", DbType.Boolean, eventDetails.IsScheduleChanged);
                    result = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEventDetails", "AwardManageEventDAL", ex.Message);
                return 0;
            }
            return result;
        }

        /// <summary>
        /// Gets the event details.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <returns></returns>
        public Event GetEventDetails(long eventId)
        {
            Event objEvent = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_RecurranceEventSchedule_Get]");
            db.AddInParameter(dbCommand, "@EventID", DbType.Int64, eventId);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            objEvent = new Event();
                            objEvent.MasterEventName = DataParser.GetSafeString(dataReader, "MasterEventName", string.Empty);
                            objEvent.EventCode = DataParser.GetSafeString(dataReader, "MasterEventCode", string.Empty);
                            objEvent.EventName = DataParser.GetSafeString(dataReader, "EventName", string.Empty);
                            objEvent.EventTypeID = DataParser.GetSafeLong(dataReader, "EventTypeID", 0);
                            objEvent.HostName = DataParser.GetSafeString(dataReader, "HostName", string.Empty);
                            objEvent.PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                            objEvent.OfferID = DataParser.GetSafeLong(dataReader, "EventOfferID", 0);
                            objEvent.OfferName = DataParser.GetSafeString(dataReader, "OfferName", string.Empty);
                            objEvent.EventDesc = DataParser.GetSafeString(dataReader, "EventDesc", string.Empty);
                            objEvent.RecurranceStartDate = DataParser.GetSafeDateTime(dataReader, "RecurranceStartDate", DateTime.MinValue);
                            objEvent.RecurranceStartTime = DataParser.GetSafeString(dataReader, "RecurranceStartTime", string.Empty);
                            objEvent.RecurranceEndDate = DataParser.GetSafeDateTime(dataReader, "RecurranceEndDate", DateTime.MinValue);
                            objEvent.RecurranceEndTime = DataParser.GetSafeString(dataReader, "RecurranceEndTime", string.Empty);
                            objEvent.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            objEvent.RecurranceType = DataParser.GetSafeInt(dataReader, "RecurranceType", 0);
                            objEvent.Monday = DataParser.GetSafeBool(dataReader, "Monday", false);
                            objEvent.Tuesday = DataParser.GetSafeBool(dataReader, "Tuesday", false);
                            objEvent.Wednesday = DataParser.GetSafeBool(dataReader, "Wednesday", false);
                            objEvent.Thursday = DataParser.GetSafeBool(dataReader, "Thursday", false);
                            objEvent.Friday = DataParser.GetSafeBool(dataReader, "Friday", false);
                            objEvent.Saturday = DataParser.GetSafeBool(dataReader, "Saturday", false);
                            objEvent.Sunday = DataParser.GetSafeBool(dataReader, "Sunday", false);
                            objEvent.DayOfMonth = DataParser.GetSafeInt(dataReader, "DayOfMonth", 0);
                            objEvent.YearlyMonth = DataParser.GetSafeInt(dataReader, "YearlyMonth", 0);
                            objEvent.YearlyDay = DataParser.GetSafeInt(dataReader, "YearlyDay", 0);
                            objEvent.OfferlevelID = DataParser.GetSafeLong(dataReader, "OfferLevelID", 0);
                            objEvent.RecurranceNumberOfNights = DataParser.GetSafeInt(dataReader, "RecurranceNumberOfNights", 0);
                            objEvent.RecurranceOccurances = DataParser.GetSafeInt(dataReader, "RecurranceOccurances", 0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventDetails", "ManageEventDAL", ex.Message);
            }
            return objEvent;
        }

        /// <summary>
        /// Inserts the event schedule details.
        /// </summary>
        /// <param name="objEventSchedules">The object event schedules.</param>
        /// <returns></returns>
        public long InsertEventScheduleDetails(EventSchedules objEventSchedules)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            long result;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_EventSchedule_Insert]");
                    db.AddInParameter(dbCommand, "@EventID", DbType.Int64, objEventSchedules.EventID);
                    db.AddInParameter(dbCommand, "@DateID", DbType.Int64, objEventSchedules.DateID);
                    db.AddInParameter(dbCommand, "@StartDateTime", DbType.DateTime, objEventSchedules.StartDateTime);
                    db.AddInParameter(dbCommand, "@EndDateTime", DbType.DateTime, objEventSchedules.EndDateTime);
                    db.AddInParameter(dbCommand, "@ScheduleStatusID", DbType.Int64, objEventSchedules.ScheduleStatusID);
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objEventSchedules.CreatedBy);
                    db.AddInParameter(dbCommand, "@BCode", DbType.String, objEventSchedules.BCode);
                    result = (long)db.ExecuteScalar(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEventScheduleDetails", "AwardManageEventDAL", ex.Message);
                return 0;
            }
            return result;
        }

        /// <summary>
        /// Updates the event schedule details.
        /// </summary>
        /// <param name="objEventSchedules">The object event schedules.</param>
        /// <returns></returns>
        public long UpdateEventScheduleDetails(EventSchedules objEventSchedules)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            long result;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_EventSchedule_Update]");
                    db.AddInParameter(dbCommand, "@EventScheduleId", DbType.Int64, objEventSchedules.EventScheduleId);
                    db.AddInParameter(dbCommand, "@EventID", DbType.Int64, objEventSchedules.EventID);
                    db.AddInParameter(dbCommand, "@DateID", DbType.Int64, objEventSchedules.DateID);
                    db.AddInParameter(dbCommand, "@ScheduleStartTime", DbType.DateTime, objEventSchedules.StartDateTime);
                    db.AddInParameter(dbCommand, "@ScheduleEndTime", DbType.DateTime, objEventSchedules.EndDateTime);
                    db.AddInParameter(dbCommand, "@ScheduleStatusID", DbType.Int64, objEventSchedules.ScheduleStatusID);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objEventSchedules.UpdatedBy);
                    result = db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateEventScheduleDetails", "AwardManageEventDAL", ex.Message);
                return 0;
            }
            return result;
        }


        /// <summary>
        /// Gets the configuration property.
        /// </summary>
        /// <returns></returns>
        public DataSet GetConfigurationProperty()
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetAll");
            db.AddInParameter(dbCommand, "propertyid", DbType.Int64, null);
            db.AddInParameter(dbCommand, "propertyname", DbType.String, null);
            db.AddInParameter(dbCommand, "createddate", DbType.DateTime, null);
            db.AddInParameter(dbCommand, "updateddate", DbType.DateTime, null);
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getConfigurationProperty", "ConfigurationPropertyDAL", ex.Message);
            }
            return dsProperty;
        }

        #region EventScheduleOneTime
        /// <summary>
        /// Updates the one time event schedule.
        /// </summary>
        /// <param name="eventScehdule">The event scehdule.</param>
        /// <returns></returns>
        public long UpdateOneTimeEventSchedule(EventScheduleOneTime eventScehdule)
        {
            long result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_OneTimeEventSchedule_Update]");
                    db.AddInParameter(dbCommand, "@EventScheduleID", DbType.Int64, eventScehdule.EventScheduleID);
                    db.AddInParameter(dbCommand, "@EventName", DbType.String, eventScehdule.EventName);
                    db.AddInParameter(dbCommand, "@EventTypeID", DbType.Int64, eventScehdule.EventTypeID);
                    db.AddInParameter(dbCommand, "@Active", DbType.Boolean, eventScehdule.Active);
                    db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, eventScehdule.PropertyID);
                    db.AddInParameter(dbCommand, "@HostName", DbType.String, eventScehdule.HostName);
                    db.AddInParameter(dbCommand, "@Description", DbType.String, eventScehdule.Description);
                    db.AddInParameter(dbCommand, "@StartDateTime", DbType.DateTime, eventScehdule.StartDateTime);
                    db.AddInParameter(dbCommand, "@EndDateTime", DbType.DateTime, eventScehdule.EndDateTime);
                    db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, eventScehdule.UpdatedDate);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, eventScehdule.UpdatedBy);
                    if (eventScehdule.OfferID > 0)
                        db.AddInParameter(dbCommand, "@OfferID", DbType.Int64, eventScehdule.OfferID);
                    result = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOneTimeEventSchedule", "AwardManageEventDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the one time event schedule.
        /// </summary>
        /// <param name="eventScheduleId">The event schedule identifier.</param>
        /// <returns></returns>
        public List<EventScheduleOneTime> GetOneTimeEventSchedule(long? eventScheduleId)
        {
            var lstEventSchedule = new List<EventScheduleOneTime>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_OneTimeEventSchedule_Get]");
            if (eventScheduleId != null)
            {
                db.AddInParameter(dbCommand, "@EventScheduleID", DbType.String, eventScheduleId);
            }

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        var data = new EventScheduleOneTime();

                        data.MasterEventName = DataParser.GetSafeString(reader, "MasterEventName", string.Empty);
                        data.MasterEventCode = DataParser.GetSafeString(reader, "MasterEventCode", string.Empty);
                        data.EventName = DataParser.GetSafeString(reader, "EventName", string.Empty);
                        data.EventCode = DataParser.GetSafeString(reader, "MasterEventCode", string.Empty);
                        data.EventTypeID = DataParser.GetSafeLong(reader, "EventTypeID", 0);
                        data.PropertyID = DataParser.GetSafeLong(reader, "PropertyID", 0);
                        data.HostName = DataParser.GetSafeString(reader, "HostName", string.Empty);
                        data.OfferID = DataParser.GetSafeLong(reader, "OfferID", 0);
                        data.OfferName = DataParser.GetSafeString(reader, "OfferName", string.Empty);
                        data.Description = DataParser.GetSafeString(reader, "EventDesc", string.Empty);
                        data.StartDateTime = DataParser.GetSafeDateTime(reader, "StartDateTime", DateTime.MinValue);
                        data.MasterEventID = DataParser.GetSafeLong(reader, "EventMasterID", 0);
                        data.Active = DataParser.GetSafeBool(reader, "Active", false);
                        var startDate = DataParser.GetSafeDateTime(reader, "StartDateTime", DateTime.MinValue);
                        data.StartTime = startDate.ToString("HH:mm");
                        data.EndDateTime = DataParser.GetSafeDateTime(reader, "EndDateTime", DateTime.MinValue);
                        var endDate = DataParser.GetSafeDateTime(reader, "EndDateTime", DateTime.MinValue);
                        data.EndTime = endDate.ToString("HH:mm");
                        data.BlockCount = DataParser.GetSafeInt(reader, "TotalBlockCount", 0);
                        data.Available = DataParser.GetSafeInt(reader, "Available", 0);
                        data.RSVP = DataParser.GetSafeInt(reader, "RSVP", 0);
                        data.PickedUp = DataParser.GetSafeInt(reader, "PickedUp", 0);
                        data.NoShow = DataParser.GetSafeInt(reader, "NoShow", 0);
                        data.Cancelled = DataParser.GetSafeInt(reader, "Cancelled", 0);
                        data.WaitList = DataParser.GetSafeInt(reader, "WaitListed", 0);
                        data.OfferLevelID = DataParser.GetSafeLong(reader, "OfferLevelID", 0);
                        data.EventId = DataParser.GetSafeLong(reader, "EventID", 0);

                        lstEventSchedule.Add(data);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOneTimeEventSchedule", "EventManagementDal", ex.Message);
            }
            return lstEventSchedule;
        }

        /// <summary>
        /// Gets the event.
        /// </summary>
        /// <param name="eventID">The event identifier.</param>
        /// <returns></returns>
        public Event GetEvent(long? eventID)
        {
            Event eventDetail = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_Event_Get]");

            if (eventID != null)
            {
                db.AddInParameter(dbCommand, "@EventID", DbType.String, eventID);
            }

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        eventDetail = new Event();
                        eventDetail.EventID = DataParser.GetSafeLong(reader, "EventID", 0);
                        eventDetail.EventMasterID = DataParser.GetSafeLong(reader, "EventMasterID", 0);
                        eventDetail.EventName = DataParser.GetSafeString(reader, "EventName", string.Empty);
                        eventDetail.EventCode = DataParser.GetSafeString(reader, "EventCode", string.Empty);
                        eventDetail.EventDesc = DataParser.GetSafeString(reader, "EventDesc", string.Empty);
                        eventDetail.EventTypeID = DataParser.GetSafeLong(reader, "EventTypeID", 0);
                        eventDetail.Active = DataParser.GetSafeBool(reader, "Active", true);
                        eventDetail.PropertyID = DataParser.GetSafeLong(reader, "PropertyID", 0);
                        eventDetail.HostName = DataParser.GetSafeString(reader, "EventDesc", string.Empty);
                        eventDetail.StartDateTime = DataParser.GetSafeDateTime(reader, "StartDateTime", DateTime.MinValue);
                        eventDetail.EndDateTime = DataParser.GetSafeDateTime(reader, "EndDateTime", DateTime.MinValue);
                        eventDetail.OfferlevelID = DataParser.GetSafeLong(reader, "OfferLevelID", 0);
                        eventDetail.OfferName = DataParser.GetSafeString(reader, "OfferName", string.Empty);
                        eventDetail.EventOfferID = DataParser.GetSafeLong(reader, "EventOfferID", 0);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOneTimeEventSchedule", "EventManagementDal", ex.Message);
            }
            return eventDetail;
        }


        /// <summary>
        /// Getones the time schedule block.
        /// </summary>
        /// <param name="eventShceduleId">The event shcedule identifier.</param>
        /// <param name="visibility">if set to <c>true</c> [visibility].</param>
        /// <returns></returns>
        public List<EventScheduleOneTime> GetoneTimeScheduleBlock(long? eventShceduleId, bool visibility = true)
        {
            var lstEventSchedule = new List<EventScheduleOneTime>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_EventScheduleBlock_GETByEventSchedule]");
            if (eventShceduleId != null)
            {
                db.AddInParameter(dbCommand, "@EventScheduleID", DbType.String, eventShceduleId);
            }
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        var data = new EventScheduleOneTime
                        {
                            EventScheduleBlockID = reader.GetInt64(reader.GetOrdinal("EventScheduleBlockID")),
                            BlockName = DataParser.GetSafeString(reader, "BlockName", string.Empty),
                            BlockCount = DataParser.GetSafeInt(reader, "BlockCount", 0),
                            Available = DataParser.GetSafeInt(reader, "Available", 0),
                            RSVP = DataParser.GetSafeInt(reader, "RSVP", 0),
                            PickedUp = DataParser.GetSafeInt(reader, "PickedUp", 0),
                            NoShow = DataParser.GetSafeInt(reader, "NoShow", 0),
                            Cancelled = DataParser.GetSafeInt(reader, "Canceled", 0),
                            WaitList = DataParser.GetSafeInt(reader, "WaitListed", 0),
                            FieldVisibility = visibility
                        };

                        lstEventSchedule.Add(data);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetoneTimeScheduleBlock", "EventManagementDal", ex.Message);
            }
            return lstEventSchedule;
        }

        /// <summary>
        /// Deletes the event schedule block.
        /// </summary>
        /// <param name="eventscheduleBlockId">The eventschedule block identifier.</param>
        /// <returns></returns>
        public long DeleteEventScheduleBlock(long? eventscheduleBlockId)
        {
            long result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_EventScheduleBlock_Delete]");
                    result = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteEventScheduleBlock", "AwardManageEventDAL", ex.Message);
            }
            return result;
        }

        #endregion
        /// <summary>
        /// Gets the event block details.
        /// </summary>
        /// <param name="eventScheduleBlockId">The event schedule block identifier.</param>
        /// <returns></returns>
        public DataSet GetEventBlockDetails(long eventScheduleBlockId)
        {
            var ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_EventScheduleBlock_sel]");
                db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.String, eventScheduleBlockId);
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMasterEventDetails", "EventManagementDal", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the event photo.
        /// </summary>
        /// <param name="eventPhotoId">The event photo identifier.</param>
        /// <param name="active">The active.</param>
        /// <param name="eventMasterId">The event master identifier.</param>
        /// <returns></returns>
        public List<EVTEventPhoto> GetEventPhoto(long? eventPhotoId, Boolean? active, long eventMasterId)
        {
            List<EVTEventPhoto> photos = new List<EVTEventPhoto>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_EventPhoto_GetAll]");

            if (eventPhotoId != null)
                db.AddInParameter(dbCommand, "@EventPhotoID", DbType.Int64, eventPhotoId);

            if (active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);

            db.AddInParameter(dbCommand, "@EventMasterID", DbType.Int64, eventMasterId);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow drow in ds.Tables[0].Rows)
                    {
                        var photo = new EVTEventPhoto();
                        photo.EventPhotoId = Convert.ToInt64(drow["EventPhotoID"]);
                        photo.PhotoName = Convert.ToString(drow["PhotoName"]);
                        photo.PhotoDescription = Convert.ToString(drow["PhotoDesc"]);
                        photo.MasterEventId = Convert.ToInt64(drow["EventMasterID"]);
                        if (drow["PhotoImage"] != DBNull.Value)
                            photo.PhotoImage = (byte[])drow["PhotoImage"];
                        photo.FileSize = Convert.ToInt64(drow["FileSize"]);
                        photo.FileName = Convert.ToString(drow["FileName"]);
                        photo.MimeType = Convert.ToString(drow["MimeType"]);
                        photo.Active = Convert.ToBoolean(drow["Active"]);

                        photos.Add(photo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventPhoto", "ManageEventDAL", ex.Message);
            }
            return photos;
        }

        /// <summary>
        /// Inserts the event photo.
        /// </summary>
        /// <param name="photo">The photo.</param>
        /// <returns></returns>
        public bool InsertEventPhoto(EVTEventPhoto photo)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    var dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_MergeEventPhoto]");
                    if (photo.EventPhotoId != null)
                    {
                        db.AddInParameter(dbCommand, "@EventPhotoID", DbType.String, photo.EventPhotoId);
                    }
                    db.AddInParameter(dbCommand, "@EventMasterID", DbType.String, photo.MasterEventId);
                    db.AddInParameter(dbCommand, "@PhotoName", DbType.String, photo.PhotoName);
                    db.AddInParameter(dbCommand, "@PhotoDescription", DbType.String, photo.PhotoDescription);
                    db.AddInParameter(dbCommand, "@PhotoImage", DbType.Binary, photo.PhotoImage);
                    db.AddInParameter(dbCommand, "@MimeType", DbType.String, photo.MimeType);
                    db.AddInParameter(dbCommand, "@Active", DbType.String, photo.Active);
                    db.AddInParameter(dbCommand, "@CreatedDate", DbType.String, photo.CreatedDate);
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, photo.CreatedBy);
                    db.AddInParameter(dbCommand, "@UpdatedDate", DbType.String, photo.UpdatedDate);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, photo.UpdatedBy);
                    db.AddInParameter(dbCommand, "@FileSize", DbType.String, photo.FileSize);
                    db.AddInParameter(dbCommand, "@FileName", DbType.String, photo.FileName);
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
                result = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEventPhoto", "ManageEventDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the event group property.
        /// </summary>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        public DataSet GetEventGroupProperty(string propertyIDs)
        {
            var ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.UC_X_EventPropertyGroup_GetALL");
                if (propertyIDs != "" && propertyIDs.Trim() != ",")
                {
                    db.AddInParameter(dbCommand, "PropertyList", DbType.String, propertyIDs);
                }
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventGroupProperty", "EventManagementDal", ex.Message);
            }
            return ds;
        }

        public bool GetMasterEventActiveStatus(long MasterEventId)
        {
            bool isActive = false;
            try
            {
                var dsMasterEventDetails = GetMasterEventDetailsByMasterEventId(MasterEventId, 0);
                if (dsMasterEventDetails != null && dsMasterEventDetails.Tables[0].Rows.Count > 0)
                {
                    var eventStatusID = Convert.ToInt32(dsMasterEventDetails.Tables[0].Rows[0]["EventStatusID"] != DBNull.Value
                                    ? dsMasterEventDetails.Tables[0].Rows[0]["EventStatusID"]
                                    : 0);
                    if (eventStatusID == (int)EnumEventStatus.Active)
                    {
                        isActive = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
            return isActive;
        }


    }

}