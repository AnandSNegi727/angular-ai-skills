using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web.Configuration;
using Entity;
using ATI.Loyalty.Common.Authentication;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared;
using System.Transactions;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace BUSINESS.DAL
{
    /// <summary>
    /// CRUD Operation for Event Definition, Schedule, Prize and Criteria Settings and Player WhiteList/BlackList upload
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class AwardsEventDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        private readonly AwardsPrizeDetailDAL _awardsPrizeDetailDal;
        private const string AWA_USP_UC_X_EventDefinition_GetAll = "AWA.usp_UC_X_EventDefinition_GetAll";
        private const string AWA_USP_usp_UC_X_EventDefinitionPrize_GetAll = "AWA.usp_UC_X_EventDefinitionPrize_GetAll";
        private const string AWA_UCXEventDefinitionPrize_MRG = "AWA.usp_UCXEventDefinitionPrize_mrg";
        private const string awa_USP_UCXEventPrintTemplate_GetAll = "awa.usp_UC_X_EventPrintTemplate_GetAll";

        private const string EventDefinitionID = "@EventDefinitionID";
        private const string ID = "@ID";
        private const string Name = "@Name";
        private const string Description = "@Description";
        private const string EarningScheduleID = "@EarningScheduleID";
        private const string RedemptionSameAsEarning = "@RedemptionSameAsEarning";
        private const string RedemptionScheduleID = "@RedemptionScheduleID";
        private const string PrizeID = "@PrizeID";
        private const string AllowPrint = "@AllowPrint";


        private const string Active = "@Active";
        private const string Top = "@Top";
        private const string Skip = "@Skip";
        private const string NAME = "@Name";
        private const string TEMPLATE ="@Template";
        private const string STARTDATE = "@StartDate";
        private const string ENDDATE = "@EndDate";
        #endregion

        #region Constructor
        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public AwardsEventDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _logger = new LogDAL();
            _awardsPrizeDetailDal = new AwardsPrizeDetailDAL();
        }
        #endregion

        #region Event Definition & Schedule

        #region Get Data Operations
        /// <summary>
        /// Get All Events Definition with schedules
        /// </summary>
        /// <param name="eventDefId"></param>
        /// <param name="name"></param>
        /// <param name="desciption"></param>
        /// <param name="earningScheduleId"></param>
        /// <param name="redemptionSameAsEarning"></param>
        /// <param name="redemptionScheduleId"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public List<EventDefinitionEntity> GetAllEventsWithSchedules(long? eventDefId = null, string name = null, string desciption = null, long? earningScheduleId = null, 
                                                                     bool? redemptionSameAsEarning = null, long? redemptionScheduleId = null, bool? active = null,
                                                                     DateTime? startDate = null, DateTime? endDate = null)
        {
            var list = new List<EventDefinitionEntity>();
            DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USP_UC_X_EventDefinition_GetAll);
            _db.AddInParameter(dbCommand, ID, DbType.Int64, eventDefId);
            _db.AddInParameter(dbCommand, Name, DbType.AnsiString, name);
            _db.AddInParameter(dbCommand, Description, DbType.AnsiString, desciption);
            _db.AddInParameter(dbCommand, EarningScheduleID, DbType.Int64, earningScheduleId);
            _db.AddInParameter(dbCommand, RedemptionSameAsEarning, DbType.Boolean, redemptionSameAsEarning);
            _db.AddInParameter(dbCommand, RedemptionScheduleID, DbType.Int64, redemptionScheduleId);
            _db.AddInParameter(dbCommand, Active, DbType.Boolean, active);
            if (startDate != null && endDate != null)
            {
                _db.AddInParameter(dbCommand, STARTDATE, DbType.DateTime, startDate);
                _db.AddInParameter(dbCommand, ENDDATE, DbType.DateTime, endDate);
            }
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new EventDefinitionEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            Name = DataParser.GetSafeString(reader, "Name", String.Empty),
                            Active = DataParser.GetSafeBool(reader, "Active", false),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.Now),
                            Description = DataParser.GetSafeString(reader, "Description", string.Empty),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now),
                            EarningScheduleID = DataParser.GetSafeLong(reader, "EarningScheduleID", 0),
                            RedemptionSameAsEarning = DataParser.GetSafeBool(reader, "RedemptionSameAsEarning", false),
                            RedemptionScheduleID = DataParser.GetSafeLong(reader, "RedemptionScheduleID", 0)
                        };
                        list.Add(data);
                    }
                }
                list.ForEach(x => { x.EventSchedules = new List<EventScheduleEntity>(); });

                list.Where(x => x.EarningScheduleID != 0).ToList().ForEach(x =>
                {
                    x.EventSchedules = new List<EventScheduleEntity> { GetEventSchedule(x.EarningScheduleID) };
                    if (x.RedemptionScheduleID.HasValue && x.RedemptionScheduleID.Value != 0)
                    {
                        x.EventSchedules.Add(GetEventSchedule(x.RedemptionScheduleID.Value));
                    }
                });

            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "GetAllEventsWithSchedules", ex);
            }

            return list;
        }

        /// <summary>
        /// Get Event Schedule Detail for selected Event
        /// </summary>
        /// <param name="scheduleId"></param>
        /// <returns>Single Enity typeOf EventScheduleEntity</returns>
        private EventScheduleEntity GetEventSchedule(long scheduleId)
        {
            var entity = new EventScheduleEntity();
            DbCommand dbCommand = _db.GetStoredProcCommand("AWA.usp_UC_X_EventSchedule_GetAll");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, scheduleId);
            _db.AddInParameter(dbCommand, "@EventScheduleTypeID", DbType.Int64, null);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, null);

            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new EventScheduleEntity
                        {
                            Active = DataParser.GetSafeBool(reader, "Active", true),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.MinValue),
                            EventScheduleTypeID = DataParser.GetSafeLong(reader, "EventScheduleTypeID", 0),
                            Mon = DataParser.GetSafeBool(reader, "Monday", false),
                            Tue = DataParser.GetSafeBool(reader, "Tuesday", false),
                            Wed = DataParser.GetSafeBool(reader, "Wednesday", false),
                            Thu = DataParser.GetSafeBool(reader, "Thursday", false),
                            Fri = DataParser.GetSafeBool(reader, "Friday", false),
                            Sat = DataParser.GetSafeBool(reader, "Saturday", false),
                            Sun = DataParser.GetSafeBool(reader, "Sunday", false),
                            FromDate = DataParser.GetSafeDateTime(reader, "FromDate", DateTime.MinValue),
                            ToDate = DataParser.GetSafeDateTime(reader, "ToDate", DateTime.MinValue),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            ID = DataParser.GetSafeLong(reader, "ID", 0)
                        };
                        entity = data;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "GetAllEventsWithSchedules", ex);
            }
            return entity;
        }

        /// <summary>
        /// Get Event Schedule Types like "Fixed" or "Recurring"
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="active"></param>
        /// <returns>Dataset</returns>
        public DataSet GetEventScheduleType(long? id = null, string name = null, bool? active = true)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventScheduleType_GetAll");
                _db.AddInParameter(dbCommand, ID, DbType.Int64, id);
                _db.AddInParameter(dbCommand, Name, DbType.AnsiString, name);
                _db.AddInParameter(dbCommand, Active, DbType.Boolean, active);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "GetEventScheduleType", ex);
            }
            return ds;
        }
        #endregion

        #region Insert/Update/Delete Operations

        /// <summary>
        /// Insert Event Definition and Schedule
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public long InsertEventDefinition(EventDefinitionEntity entity)
        {
            long EventDefinitionId = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventDefinition_Insert");
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, entity.Name);
                _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, entity.Description);
                _db.AddInParameter(dbCommand, "@EarningScheduleID", DbType.Int64, entity.EarningScheduleID);
                _db.AddInParameter(dbCommand, "@RedemptionSameAsEarning", DbType.Boolean, entity.RedemptionSameAsEarning);
                _db.AddInParameter(dbCommand, "@RedemptionScheduleID", DbType.Int64, entity.RedemptionScheduleID);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, entity.CreatedDate);

                EventDefinitionId = Convert.ToInt64(_db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "InsertEventDefinitionAndSchedule", ex);
                throw;
            }
            return EventDefinitionId;
        }

        /// <summary>
        /// Insert Event Schedule & Update Earning & Redemption Period ID's In Definition Table
        /// </summary>
        /// <param name="entity"></param>
        public void InsertEventSchedule(EventDefinitionEntity entity)
        {
            try
            {
                int counter = 0;
                foreach (var scheduleEntity in entity.EventSchedules)
                {
                    DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventSchedule_Insert");
                    _db.AddInParameter(dbCommand, "@EventScheduleTypeID", DbType.Int64, scheduleEntity.EventScheduleTypeID);
                    _db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, scheduleEntity.FromDate);
                    _db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, scheduleEntity.ToDate);
                    _db.AddInParameter(dbCommand, "@Monday", DbType.Boolean, scheduleEntity.Mon);
                    _db.AddInParameter(dbCommand, "@Tuesday", DbType.Boolean, scheduleEntity.Tue);
                    _db.AddInParameter(dbCommand, "@Wednesday", DbType.Boolean, scheduleEntity.Wed);
                    _db.AddInParameter(dbCommand, "@Thursday", DbType.Boolean, scheduleEntity.Thu);
                    _db.AddInParameter(dbCommand, "@Friday", DbType.Boolean, scheduleEntity.Fri);
                    _db.AddInParameter(dbCommand, "@Saturday", DbType.Boolean, scheduleEntity.Sat);
                    _db.AddInParameter(dbCommand, "@Sunday", DbType.Boolean, scheduleEntity.Sun);
                    _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, scheduleEntity.Active);
                    _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, scheduleEntity.CreatedBy);
                    _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, scheduleEntity.CreatedDate);

                    var obj = _db.ExecuteScalar(dbCommand);
                    long saved;
                    if (obj != null)
                    {
                        saved = (long)obj;
                    }
                    else
                    {
                        throw new Exception("Event Schedule Not Inserted");
                    }
                    switch (counter)
                    {
                        case 0:
                            entity.EarningScheduleID = saved;
                            break;
                        case 1:
                            entity.RedemptionScheduleID = saved;
                            break;
                    }
                    counter++;

                    dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventDefinition_Update");
                    _db.AddInParameter(dbCommand, "@ID", DbType.Int64, entity.ID);
                    _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, entity.Name);
                    _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, entity.Description);
                    _db.AddInParameter(dbCommand, "@EarningScheduleID", DbType.Int64, entity.EarningScheduleID);
                    _db.AddInParameter(dbCommand, "@RedemptionSameAsEarning", DbType.Boolean, entity.RedemptionSameAsEarning);
                    _db.AddInParameter(dbCommand, "@RedemptionScheduleID", DbType.Int64, entity.RedemptionScheduleID);
                    _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
                    _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);
                    _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, entity.CreatedDate);
                    _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, entity.UpdatedBy);
                    _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, entity.UpdatedDate);
                    _db.ExecuteScalar(dbCommand);
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "InsertEventSchedule", ex);
                throw;
            }
        }

        /// <summary>
        /// Update Event Definition and Schedule
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public long UpdateEventDefinition(EventDefinitionEntity entity)
        {
            long saved = 1;

            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventDefinition_Update");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, entity.ID);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, entity.Name);
                _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, entity.Description);
                _db.AddInParameter(dbCommand, "@EarningScheduleID", DbType.Int64, entity.EarningScheduleID);
                _db.AddInParameter(dbCommand, "@RedemptionSameAsEarning", DbType.Boolean, entity.RedemptionSameAsEarning);
                _db.AddInParameter(dbCommand, "@RedemptionScheduleID", DbType.Int64, entity.RedemptionScheduleID);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, entity.CreatedDate);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, entity.UpdatedBy);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, entity.UpdatedDate);
                _db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "UpdateEventDefinitionAndSchedules", ex);
                saved = 0;
            }
            return saved;
        }

        /// <summary>
        /// Update Event Schedules
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="rowNeedToBeAdded"></param>
        public void UpdateEventSchedules(EventDefinitionEntity entity, bool rowNeedToBeAdded = false)
        {
            long saved = 1;

            try
            {
                DbCommand dbCommand;

                #region Update Event Schedules

                int counter = 0;
                foreach (var scheduleEntity in entity.EventSchedules)
                {
                    if (counter == 0 || rowNeedToBeAdded == false)
                    {
                        dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventSchedule_Update");
                        _db.AddInParameter(dbCommand, "@ID", DbType.Int64, scheduleEntity.ID);
                        _db.AddInParameter(dbCommand, "@EventScheduleTypeID", DbType.Int64, scheduleEntity.EventScheduleTypeID);
                        _db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, scheduleEntity.FromDate);
                        _db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, scheduleEntity.ToDate);
                        _db.AddInParameter(dbCommand, "@Monday", DbType.Boolean, scheduleEntity.Mon);
                        _db.AddInParameter(dbCommand, "@Tuesday", DbType.Boolean, scheduleEntity.Tue);
                        _db.AddInParameter(dbCommand, "@Wednesday", DbType.Boolean, scheduleEntity.Wed);
                        _db.AddInParameter(dbCommand, "@Thursday", DbType.Boolean, scheduleEntity.Thu);
                        _db.AddInParameter(dbCommand, "@Friday", DbType.Boolean, scheduleEntity.Fri);
                        _db.AddInParameter(dbCommand, "@Saturday", DbType.Boolean, scheduleEntity.Sat);
                        _db.AddInParameter(dbCommand, "@Sunday", DbType.Boolean, scheduleEntity.Sun);
                        _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, scheduleEntity.Active);
                        _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, scheduleEntity.CreatedBy);
                        _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, scheduleEntity.CreatedDate);
                        _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, scheduleEntity.UpdatedBy);
                        _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, scheduleEntity.UpdatedDate);

                        _db.ExecuteScalar(dbCommand);
                    }
                    else if (counter == 1)
                    {
                        dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventSchedule_Insert");
                        _db.AddInParameter(dbCommand, "@EventScheduleTypeID", DbType.Int64, scheduleEntity.EventScheduleTypeID);
                        _db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, scheduleEntity.FromDate);
                        _db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, scheduleEntity.ToDate);
                        _db.AddInParameter(dbCommand, "@Monday", DbType.Boolean, scheduleEntity.Mon);
                        _db.AddInParameter(dbCommand, "@Tuesday", DbType.Boolean, scheduleEntity.Tue);
                        _db.AddInParameter(dbCommand, "@Wednesday", DbType.Boolean, scheduleEntity.Wed);
                        _db.AddInParameter(dbCommand, "@Thursday", DbType.Boolean, scheduleEntity.Thu);
                        _db.AddInParameter(dbCommand, "@Friday", DbType.Boolean, scheduleEntity.Fri);
                        _db.AddInParameter(dbCommand, "@Saturday", DbType.Boolean, scheduleEntity.Sat);
                        _db.AddInParameter(dbCommand, "@Sunday", DbType.Boolean, scheduleEntity.Sun);
                        _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, scheduleEntity.Active);
                        _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, scheduleEntity.CreatedBy);
                        _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, scheduleEntity.CreatedDate);

                        var obj = _db.ExecuteScalar(dbCommand);
                        if (obj != null)
                        {
                            saved = (long)obj;
                        }
                        entity.RedemptionScheduleID = saved;
                    }
                    counter++;
                }

                #endregion

                #region Update Event Definition

                dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventDefinition_Update");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, entity.ID);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, entity.Name);
                _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, entity.Description);
                _db.AddInParameter(dbCommand, "@EarningScheduleID", DbType.Int64, entity.EarningScheduleID);
                _db.AddInParameter(dbCommand, "@RedemptionSameAsEarning", DbType.Boolean, entity.RedemptionSameAsEarning);
                _db.AddInParameter(dbCommand, "@RedemptionScheduleID", DbType.Int64, entity.RedemptionScheduleID);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, entity.CreatedDate);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, entity.UpdatedBy);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, entity.UpdatedDate);
                _db.ExecuteScalar(dbCommand);

                #endregion
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "UpdateEventDefinitionAndSchedules", ex);
                throw;
            }
        }

        #endregion

        #endregion

        #region Event Prize Criteria

        #region Get Data Operations
        /// <summary>
        /// Get Print Template
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="template"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public DataSet GetPrintTemplates(long? id = null, string name = null, string template = null, bool? active = true)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand(awa_USP_UCXEventPrintTemplate_GetAll);
                _db.AddInParameter(dbCommand, ID, DbType.Int64, id);
                _db.AddInParameter(dbCommand, NAME, DbType.AnsiString, name);
                _db.AddInParameter(dbCommand, TEMPLATE, DbType.AnsiString, template);
                _db.AddInParameter(dbCommand, Active, DbType.Boolean, active);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "GetPrintTemplates", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get Print Template Data 
        /// </summary>
        /// <param name="prizeRedemptionDetailId"></param>
        /// <returns></returns>
        public List<PrizePrintVoucher> GetPrintTemplateData(long prizeRedemptionDetailId)
        {
            List<PrizePrintVoucher> _objList = new List<PrizePrintVoucher>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("AWA.usp_UC_PL_PrintVoucherData_Get");
                db.AddInParameter(dbCommand, "@PrizeRedemptionDetailId", DbType.Int64, prizeRedemptionDetailId);
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var lst = new PrizePrintVoucher
                        {
                            PrizeName = DataParser.GetSafeString(reader, "PrizeName", string.Empty),
                            PrizeDescription = DataParser.GetSafeString(reader, "PrizeDescription", string.Empty),
                            PrizeType = DataParser.GetSafeString(reader, "PrizeType", string.Empty),
                            PrizeValue = DataParser.GetSafeDecimal(reader, "PrizeValue", 0),
                            ExternalItemID = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CurrentDate = DataParser.GetSafeString(reader, "CurrentDate", DateTime.Now.Date.ToString("MM/dd/yy")),
                            CurrentTime = DataParser.GetSafeString(reader, "CurrentTime", DateTime.Now.ToShortDateString()),
                            EventName = DataParser.GetSafeString(reader, "EventName", string.Empty),
                            PlayerID = DataParser.GetSafeLong(reader, "PlayerID", 0),
                            UniversalPlayerID = DataParser.GetSafeString(reader, "UniversalPlayerID", string.Empty),
                            PlayerIDBC = DataParser.GetSafeString(reader, "PlayerIDBC", string.Empty),
                            UniversalPlayerIDBC = DataParser.GetSafeString(reader, "UniversalPlayerIDBC", string.Empty),
                            RedemptionID = DataParser.GetSafeLong(reader, "RedemptionID", 0),
                            RedemptionIDBC = DataParser.GetSafeString(reader, "RedemptionIDBC", string.Empty),
                            PlayerName = DataParser.GetSafeString(reader, "PlayerName", string.Empty),
                            PlayerFirstName = DataParser.GetSafeString(reader, "PlayerFirstName", string.Empty),
                            PlayerLastName = DataParser.GetSafeString(reader, "PlayerLastName", string.Empty),
                            Address1 = DataParser.GetSafeString(reader, "Address1", string.Empty),
                            Address2 = DataParser.GetSafeString(reader, "Address2", string.Empty),
                            Address3 = DataParser.GetSafeString(reader, "Address3", string.Empty),
                            City = DataParser.GetSafeString(reader, "City", string.Empty),
                            State = DataParser.GetSafeString(reader, "State", string.Empty),
                            PostalCode = DataParser.GetSafeString(reader, "PostalCode", string.Empty),
                            Country = DataParser.GetSafeString(reader, "Country", string.Empty),
                            PhoneNumber = DataParser.GetSafeString(reader, "PhoneNumber", string.Empty),
                            Email = DataParser.GetSafeString(reader, "Email", string.Empty),
                            RedemptionAmount = DataParser.GetSafeDecimal(reader, "RedemptionAmount", 0),
                            RedeemedLocation = DataParser.GetSafeString(reader, "RedeemedLocation", string.Empty),
                            PrizeSplit = DataParser.GetSafeBool(reader, "PrizeSplit", false),
                            //SingleVoucher = DataParser.GetSafeBool(reader, "SingleVoucher", false),
                            CashAmount = DataParser.GetSafeDecimal(reader, "CashAmount", 0).ToString("#,##0"),
                            PointRedeemed = DataParser.GetSafeDecimal(reader, "PointRedeemed", 0).ToString("#,##0"),
                            EnteredBy = DataParser.GetSafeString(reader, "EnteredBy",string.Empty),
                            DocumentNumber = DataParser.GetSafeLong(reader, "DocumentNumber", 0),
                        };
                        _objList.Add(lst);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsPrizeDetailDAL", "GetPrintTemplateData", ex);
            }
            return _objList;
        }
        /// <summary>
        /// Get Event  Prize Criteria Type
        /// </summary>
        /// <param name="id"></param>
        /// <param name="eventDefinitionPrizeId"></param>
        /// <param name="eventCriteriaTypeID"></param>
        /// <param name="fromAmount"></param>
        /// <param name="toAmount"></param>
        /// <param name="active"></param>
        /// <returns>List typeOf EventPrizeCriteriaTypeEntity</returns>
        public List<EventPrizeCriteriaTypeEntity> GetEventPrizeCriteriaType(long? id = null, long? eventDefinitionPrizeId = null, long? eventCriteriaTypeID = null, string fromAmount = null, string toAmount = null, bool? active = true)
        {
            var lstEventPrizeCriteriaTypes = new List<EventPrizeCriteriaTypeEntity>();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventDefinitionPrizeCriteriaType_GetAll");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, id);
                _db.AddInParameter(dbCommand, "@EventDefinitionPrizeID", DbType.Int64, eventDefinitionPrizeId);
                _db.AddInParameter(dbCommand, "@EventCriteriaTypeID", DbType.Int64, eventCriteriaTypeID);
                _db.AddInParameter(dbCommand, "@FromAmount", DbType.AnsiString, fromAmount);
                _db.AddInParameter(dbCommand, "@ToAmount", DbType.AnsiString, toAmount);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var eventPrizeCriteriaType = new EventPrizeCriteriaTypeEntity
                        {
                            Active = DataParser.GetSafeBool(reader, "Active", true),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.MinValue),
                            ID = DataParser.GetSafeLong(reader, "ID", 0),
                            ListQuery = DataParser.GetSafeString(reader, "ListQuery", string.Empty),
                            Name = DataParser.GetSafeString(reader, "Name", string.Empty),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue)
                        };
                        lstEventPrizeCriteriaTypes.Add(eventPrizeCriteriaType);
                    }
                }
            }
            catch (Exception)
            {
                lstEventPrizeCriteriaTypes.Add(new EventPrizeCriteriaTypeEntity { Active = true, ID = 1, ListQuery = "USP_UC_X_Tier_Get", Name = "Tier" });
                lstEventPrizeCriteriaTypes.Add(new EventPrizeCriteriaTypeEntity { Active = true, ID = 2, ListQuery = "", Name = "Zipcode" });
                lstEventPrizeCriteriaTypes.Add(new EventPrizeCriteriaTypeEntity { Active = true, ID = 3, ListQuery = "", Name = "Age" });
                lstEventPrizeCriteriaTypes.Add(new EventPrizeCriteriaTypeEntity { Active = true, ID = 4, ListQuery = "", Name = "Points" });
                //_logger.InsertLog("AwardsEventDAL", "GetEventPrizeCriteriaType", ex);
            }
            return lstEventPrizeCriteriaTypes;
        }

        /// <summary>
        /// Call Procedure as Set in Table "Prize Criteria Type" to Get the From and To Values Limit
        /// </summary>
        /// <param name="spName"></param>
        /// <returns>Dataset</returns>
        public DataSet CallProc(string spName)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand(spName);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "CallProc", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get listing of prizes whose criterias are defined
        /// </summary>
        /// <param name="eventId"></param>
        /// <returns>List typeOf PrizeDetailEntity</returns>
        public List<PrizeDetailEntity> GetEventPrizesByEventId(long eventId)
        {
            var lstPrizes = new List<PrizeDetailEntity>();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USP_usp_UC_X_EventDefinitionPrize_GetAll);
                _db.AddInParameter(dbCommand, "@EventDefinitionID", DbType.Int64, eventId);
                _db.AddInParameter(dbCommand, "@PrizeID", DbType.Int64, null);
                _db.AddInParameter(dbCommand, "@AllowPrint", DbType.Boolean, null);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    var lstPrizeIds = new List<long>();
                    var lstEventPrizeIds = new List<long>();
                    while (reader.Read())
                    {
                        var eventPrize = new EventPrizeEntity
                        {
                            PrizeID = DataParser.GetSafeLong(reader, "PrizeID", 0),
                            ID = DataParser.GetSafeLong(reader, "ID", 0)
                        };
                        lstPrizeIds.Add(eventPrize.PrizeID);
                        lstEventPrizeIds.Add(eventPrize.ID);
                    }
                    reader.Close();
                    lstPrizes.AddRange(
                        lstPrizeIds.Select(x => _awardsPrizeDetailDal.GetPrizeDetailList(x)[0]).ToList());
                    int index = 0;
                    lstPrizes.ForEach(x =>
                    {
                        x.EventPrizeID = lstEventPrizeIds[index];
                        index++;
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "GetEventPrizesByEventId", ex);
            }
            return lstPrizes;
        }

        /// <summary>
        /// Get Prize criteria detail for selected event and eventPrizeId
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="eventPrizeId"></param>
        /// <param name="pullforView"></param>
        /// <returns>List typeOf EventPrizeEntity</returns>
        public List<EventPrizeEntity> GetEventPrizesWithCriteria(long eventId, long? eventPrizeId = null, bool pullforView = false, int skip = 0, int top = 100)
        {
            var lstEventPrizeEntities = new List<EventPrizeEntity>();
            try
            {
                #region Get Event Prize
                DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USP_usp_UC_X_EventDefinitionPrize_GetAll);
                if(eventPrizeId > 0)
                {
                    _db.AddInParameter(dbCommand, ID, DbType.Int64, eventPrizeId);
                }                
                if(eventId > 0)
                {
                    _db.AddInParameter(dbCommand, EventDefinitionID, DbType.Int64, eventId);
                }                
                _db.AddInParameter(dbCommand, PrizeID, DbType.Int64, null);
                _db.AddInParameter(dbCommand, AllowPrint, DbType.AnsiString, null);
                _db.AddInParameter(dbCommand, Active, DbType.Boolean, true);
                _db.AddInParameter(dbCommand, Top, DbType.Int32, top);
                _db.AddInParameter(dbCommand, Skip, DbType.Int32, skip);
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var eventPrizeEntity = new EventPrizeEntity
                        {
                            Active = DataParser.GetSafeBool(reader, "Active", true),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.MinValue),
                            ID = DataParser.GetSafeLong(reader, "ID", 0),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue),
                            AllowPrint = DataParser.GetSafeBool(reader, "AllowPrint", false),
                            AllowSingleVoucher = DataParser.GetSafeBool(reader, "SingleVoucher", false),
                            EventDefinitionID = DataParser.GetSafeLong(reader, "EventDefinitionID", 0),
                            PrintTemplateID = DataParser.GetSafeLong(reader, "PrintTemplateID", 0),
                            PrizeID = DataParser.GetSafeLong(reader, "PrizeID", 0),
                            EventPrizeCriterias = new List<EventPrizeCriteriaEntity>()
                        };
                        lstEventPrizeEntities.Add(eventPrizeEntity);
                    }
                }
                lstEventPrizeEntities.ToList().ForEach(x =>
                {
                    x.PrizeName = _awardsPrizeDetailDal.GetPrizeDetailList(x.PrizeID)[0].Name;
                });

                if (pullforView)
                {
                    lstEventPrizeEntities.ForEach(x =>
                    {
                        x.EventName = GetAllEventsWithSchedules(x.EventDefinitionID)[0].Name;
                        x.PrintTemplateName = (x.PrintTemplateID != 0)
                            ? Convert.ToString(GetPrintTemplates(x.PrintTemplateID).Tables[0].Rows[0]["Name"])
                            : string.Empty;
                        x.PrizeDescription = _awardsPrizeDetailDal.GetPrizeDetailList(x.PrizeID)[0].Description;
                    });
                }
                #endregion

                #region Get Criterias

                try
                {
                    lstEventPrizeEntities.ToList().ForEach(x =>
                    {
                        x.EventPrizeCriterias = GetEventPrizeCriterias(x.ID);
                    });
                }
                catch (Exception ex)
                {
                    _logger.InsertLog("AwardsEventDAL", "GetEventPrizeCriterias", ex);
                }

                #endregion
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "GetEventPrizesWithCriteria", ex);
            }
            return lstEventPrizeEntities;
        }

        /// <summary>
        /// Get Prize criteria detail for selected eventPrizeId
        /// </summary>
        /// <param name="eventPrizeId"></param>
        /// <returns>List typeOf EventPrizeCriteriaEntity</returns>
        private List<EventPrizeCriteriaEntity> GetEventPrizeCriterias(long eventPrizeId)
        {
            var lstEventPrizeCriteriaEntity = new List<EventPrizeCriteriaEntity>();
            DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventDefinitionPrizeCriteria_GetAll");
            
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, null);            
            _db.AddInParameter(dbCommand, "@EventDefinitionPrizeID", DbType.Int64, eventPrizeId);           
            _db.AddInParameter(dbCommand, "@EventCriteriaTypeID", DbType.Int64, null);
            _db.AddInParameter(dbCommand, "@FromAmount", DbType.AnsiString, null);
            _db.AddInParameter(dbCommand, "@ToAmount", DbType.AnsiString, null);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            using (var reader = _db.ExecuteReader(dbCommand))
            {
                while (reader.Read())
                {
                    var eventPrizeCriteria = new EventPrizeCriteriaEntity
                    {
                        Active = DataParser.GetSafeBool(reader, "Active", true),
                        CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                        CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.MinValue),
                        ID = DataParser.GetSafeLong(reader, "ID", 0),
                        UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                        UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue),
                        EventCriteriaTypeID = DataParser.GetSafeLong(reader, "EventCriteriaTypeID", 0),
                        EventDefinitionPrizeID = DataParser.GetSafeLong(reader, "EventDefinitionPrizeID", 0),
                        FromAmount = DataParser.GetSafeString(reader, "FromAmount", string.Empty),
                        ToAmount = DataParser.GetSafeString(reader, "ToAmount", string.Empty)
                    };
                    lstEventPrizeCriteriaEntity.Add(eventPrizeCriteria);
                }
            }
            return lstEventPrizeCriteriaEntity;
        }
        #endregion

        #region Insert/Update/Delete Operations
        public long InsertEventPrizesWithCriteria(EventPrizeEntity entity)
        {
            long saved = 0;

            try
            {
                #region Insert Event Prize Details
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = _db.GetStoredProcCommand(AWA_UCXEventDefinitionPrize_MRG))
                    {
                        if(entity.ID > 0)
                        {
                            _db.AddInParameter(dbCommand, "@EventDefinitionPrizeID", DbType.Int64, entity.ID);
                        }                        
                        _db.AddInParameter(dbCommand, "@EventDefinitionID", DbType.Int64, entity.EventDefinitionID);
                        _db.AddInParameter(dbCommand, "@PrizeID", DbType.Int64, entity.PrizeID);
                        _db.AddInParameter(dbCommand, "@AllowPrint", DbType.Boolean, entity.AllowPrint);
                        _db.AddInParameter(dbCommand, "@PrintTemplateID", DbType.Int64, entity.PrintTemplateID > 0 ? entity.PrintTemplateID : null);
                        _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
                        _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);
                        _db.AddInParameter(dbCommand, "@singleVoucher", DbType.Boolean, entity.AllowSingleVoucher);
                        dbCommand.Parameters.Add(new SqlParameter("@EventDefinitionPrizeCriterias", ConvertPrizeCriteriaToDataTable(entity.EventPrizeCriterias)) { SqlDbType = SqlDbType.Structured });
                        saved = _db.ExecuteNonQuery(dbCommand);
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "InsertEventPrizeCriterias", ex);
                saved = 0;
            }


            return saved;
        }

        private DataTable ConvertPrizeCriteriaToDataTable(List<EventPrizeCriteriaEntity> lstEventPrizeCriteria)
        {
            DataTable dt = new DataTable();  
            
            DataColumn dcID = new DataColumn("EventDefinitionPrizeCriteriaID", typeof(Int64));
            dcID.AllowDBNull = true;
            dt.Columns.Add(dcID);
            dt.Columns.Add("EventCriteriaTypeID", typeof(Int64)); 
            dt.Columns.Add("FromAmount", typeof(Int64));
            DataColumn dcToAmount = new DataColumn("ToAmount", typeof(string));
            dcToAmount.AllowDBNull = true;
            dt.Columns.Add(dcToAmount);
            dt.Columns.Add("Active", typeof(Boolean));
            foreach (var row in lstEventPrizeCriteria)
            {
                DataRow dr = dt.NewRow(); 
                if(row.ID > 0)
                {
                    dr["EventDefinitionPrizeCriteriaID"] = row.ID;
                }                             
                dr["EventCriteriaTypeID"] = row.EventCriteriaTypeID;
                dr["FromAmount"] = row.FromAmount;               
                dr["ToAmount"] =  row.ToAmount;                           
                dr["Active"] = row.Active;
                dt.Rows.Add(dr);
            }
            return dt;
        }
       
        #endregion

        #endregion

        #region Event Lists

        #region Get Data Operations
        /// <summary>
        /// Get PlayerCount under WhiteList and BlackList for selected Event
        /// </summary>
        /// <param name="eventDefinitionId"></param>
        /// <param name="whiteListCount"></param>
        /// <param name="blackListCount"></param>
        public void GetEventListCounts(long eventDefinitionId, ref long whiteListCount, ref long blackListCount)
        {
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventDefinitionInvited_GetCount");
                _db.AddInParameter(dbCommand, "@EventDefinitionID", DbType.Int64, eventDefinitionId);
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, null);
                _db.AddInParameter(dbCommand, "@Blacklist", DbType.Boolean, true);
                blackListCount = (long)_db.ExecuteScalar(dbCommand);
                dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventDefinitionInvited_GetCount");
                _db.AddInParameter(dbCommand, "@EventDefinitionID", DbType.Int64, eventDefinitionId);
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, null);
                _db.AddInParameter(dbCommand, "@Blacklist", DbType.Boolean, false);
                whiteListCount = (long)_db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "GetAllInvitations", ex);
            }
        }

        /// <summary>
        /// CheckPlayerCounts
        /// </summary>
        /// <param name="PlayerID"></param>
        /// <returns></returns>
        public long CheckPlayerCounts(string UniversalPlayerID, long eventDefinitionId)
        {
            long counts = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventDefinitionInvited_GetCount");
                _db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalPlayerID);
                _db.AddInParameter(dbCommand, "@EventDefinitionID", DbType.Int64, eventDefinitionId);
                counts= (long)_db.ExecuteScalar(dbCommand);
                return counts;
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "GetAllInvitations", ex);
                return counts;
            }
        }

        /// <summary>
        /// Get PlayerID By UniversalPlayerID
        /// </summary>
        /// <param name="UniversalPlayerID"></param>
        /// <returns></returns>
        public long GetPlayerID(string UniversalPlayerID)
        {
            long PlayerID = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_GetPlayerByUniversalID");
                _db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalPlayerID);
                PlayerID = (long)_db.ExecuteScalar(dbCommand);
                return PlayerID;
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "GetAllInvitations", ex);
                return PlayerID;
            }
        }

        /// <summary>
        /// Get Player Status (Whitelist or BlackList)
        /// </summary>
        /// <param name="eventDefinitionId"></param>
        /// <param name="universalPlayerId"></param>
        /// <returns></returns>
        public DataSet GetPlayerListStatus(long eventDefinitionId, string universalPlayerId)
        {
            DataSet ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.UC_PL_PlayerListStatus");
                _db.AddInParameter(dbCommand, "@EventDefinitionID", DbType.Int64, eventDefinitionId);
                _db.AddInParameter(dbCommand, "@universalPlayerId", DbType.AnsiString, universalPlayerId);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "GetAllInvitations", ex);
            }
            return ds;
        }
        #endregion

        #region Insert/Update/Delete Operations
        /// <summary>
        /// Insert Event Invitation (WhiteList / BlackList) update
        /// </summary>
        /// <param name="eventInvitations"></param>
        /// <returns></returns>
        public long InsertEventInvitations(Dictionary<string, EventDefinitionInvitedEntity> eventInvitations)
        {
            long saved;
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            using (var objSqlCon = new SqlConnection(strConnectionString))
            {
                try
                {
                    using (var bulkCopy = new SqlBulkCopy(strConnectionString, SqlBulkCopyOptions.FireTriggers))
                    {
                        bulkCopy.BatchSize = eventInvitations.Count;
                        bulkCopy.DestinationTableName = "AWA.UC_X_EventDefinitionInvited";

                        var table = new DataTable();
                        var props =
                            typeof(EventDefinitionInvitedEntity).GetProperties().Where(x => x.Name != "ID").ToList();

                        foreach (var propertyInfo in props)
                        {
                            bulkCopy.ColumnMappings.Add(propertyInfo.Name, propertyInfo.Name);
                            table.Columns.Add(propertyInfo.Name, Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType);
                        }

                        var values = new object[props.Count];
                        foreach (var item in eventInvitations)
                        {
                            for (var i = 0; i < values.Length; i++)
                            {
                                values[i] = props[i].GetValue(item.Value, null);
                            }

                            table.Rows.Add(values);
                        }

                        bulkCopy.WriteToServer(table);
                        saved = 1;
                    }
                }
                catch (Exception ex)
                {
                    _logger.InsertLog("AwardsEventDAL", "InsertEventInvitations", ex);
                    return 0;
                }
                finally
                {
                    objSqlCon.Close();
                }
            }
            return saved;
        }

        /// <summary>
        /// Delete Invitation associated with Event
        /// </summary>
        /// <param name="eventID"></param>
        /// <returns></returns>
        public long DeleteAllEventInvitations(long eventID)
        {
            long deleted = 0;
            try
            {
                #region
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_X_EventDefinitionInvited_DeleteAll");
                _db.AddInParameter(dbCommand, "@EventDefinitionID", DbType.Int64, eventID);
                deleted = Convert.ToInt64(_db.ExecuteScalar(dbCommand));
                #endregion
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsEventDAL", "DeleteAllEventInvitations", ex);
            }

            return deleted;
        }

        #endregion

        #endregion

        #endregion


    }
}