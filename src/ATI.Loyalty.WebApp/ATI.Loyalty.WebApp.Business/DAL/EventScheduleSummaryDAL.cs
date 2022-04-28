using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utitlity;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    /// <summary>
    /// 
    /// </summary>
    public class EventScheduleSummaryDAL
    {
        /// <summary>
        /// Gets the event schedule summary.
        /// </summary>
        /// <returns></returns>
        public DataTable GetEventScheduleSummary(string status)
        {
            DataSet dsEventScheduleSummary = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_GetEventScheduleSummary]");
            db.AddInParameter(dbCommand, "@Status", DbType.String, status);
            try
            {
                dsEventScheduleSummary = db.ExecuteDataSet(dbCommand);
                if (dsEventScheduleSummary != null && dsEventScheduleSummary.Tables != null && dsEventScheduleSummary.Tables.Count > 0)
                {
                    dt = dsEventScheduleSummary.Tables[0];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventScheduleSummary", "EventScheduleSummaryDAL", ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Gets the search results.
        /// </summary>
        /// <param name="criteria">The criteria.</param>
        /// <returns></returns>
        public List<EventSchedule> GetSearchResults(EventScheduleSearchCriteria criteria)
        {
            List<EventSchedule> eventScheduleList = new List<EventSchedule>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_SearchScheduleSummary]");
            db.AddInParameter(dbCommand, "@MasterEventName", DbType.String, criteria.MasterEventName);
            db.AddInParameter(dbCommand, "@MasterEventCode", DbType.String, criteria.MasterEventCode);
            db.AddInParameter(dbCommand, "@Status", DbType.Int64, criteria.Status);
            db.AddInParameter(dbCommand, "@EventName", DbType.String, criteria.EventName);
            db.AddInParameter(dbCommand, "@EventCode", DbType.String, criteria.EventCode);
            db.AddInParameter(dbCommand, "@EventStartDate", DbType.DateTime, criteria.EventStartDate);
            db.AddInParameter(dbCommand, "@EventEndDateTime", DbType.DateTime, criteria.EventEndDateTime);
            db.AddInParameter(dbCommand, "@EventType", DbType.Int64, criteria.EventType);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, criteria.PropertyID);
            db.AddInParameter(dbCommand, "@HostName", DbType.String, criteria.HostName);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            EventSchedule schedule = new EventSchedule();
                            schedule.EventScheduleID = DataParser.GetSafeLong(dataReader, "EventScheduleID", 0);
                            schedule.EventName = DataParser.GetSafeString(dataReader, "EventName", string.Empty);
                            schedule.EventTypeCode = DataParser.GetSafeString(dataReader, "EventTypeCode", string.Empty);
                            schedule.ScheduleStartTime = DataParser.GetSafeDateTime(dataReader, "ScheduleStartTime", DateTime.MinValue);
                            schedule.ScheduleEndTime = DataParser.GetSafeDateTime(dataReader, "ScheduleEndTime", DateTime.MinValue); 
                            schedule.EventType = DataParser.GetSafeString(dataReader, "EventType", string.Empty);
                            schedule.PropertyName = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty);
                            schedule.HostName = DataParser.GetSafeString(dataReader, "HostName", string.Empty);
                            schedule.ScheduleStatus = DataParser.GetSafeString(dataReader, "Status", string.Empty);
                            eventScheduleList.Add(schedule);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSearchResults", "EventScheduleSummaryDAL", ex.Message);
            }
            return eventScheduleList;
        }

        /// <summary>
        /// Gets the event status.
        /// </summary>
        /// <returns></returns>
        public List<EventStatus> GetEventStatus()
        {
            List<EventStatus> eventStatusList = new List<EventStatus>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_GetMasterEventStatus]");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            EventStatus status = new EventStatus();

                            status.EventStatusID = DataParser.GetSafeLong(dataReader, "EventStatusID", 0);
                            status.EventStatusName = DataParser.GetSafeString(dataReader, "EventStatus", string.Empty); 
                            eventStatusList.Add(status);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventStatus", "EventScheduleSummaryDAL", ex.Message);
            }
            return eventStatusList;
        }

        public List<EventType> GetEventTypes()
        {
            List<EventType> eventTypeList = new List<EventType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[EVT].[usp_UC_X_GetAllEventtypes]");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            EventType type = new EventType();
                            type.EventTypeID = DataParser.GetSafeLong(dataReader, "EventTypeID", 0);
                            type.EventTypeName = DataParser.GetSafeString(dataReader, "EventType", string.Empty); 
                            eventTypeList.Add(type);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventTypes", "EventScheduleSummaryDAL", ex.Message);
            }
            return eventTypeList;
        }
    }
}
