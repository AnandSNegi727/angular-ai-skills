using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using Entity;
using ATI.Loyalty.Common.Authentication;
using HA.Flex.DAL;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    /// <summary>
    /// Get Operation for Hotel Reservation
    /// </summary>
    public class HotelReservationDAL
    {
        #region Variables, Properties & Objects

        private readonly Database _db;
        private readonly LogDAL _logger;

        #endregion

        #region Constructor

        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public HotelReservationDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }

        #endregion

        #region Get Data Operations   
        /// <summary>
        /// Get Hotel Status History based on PlayerId
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns>DataSet</returns>
        public List<HotelStatusHist> GetHotelStatusHistory(long playerId)
        {
            var list = new List<HotelStatusHist>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = _db.GetStoredProcCommand("htl.usp_UC_PL_HotelStatusHist_Get");
            _db.AddInParameter(dbCommand, "@playerId", DbType.Int64, playerId);
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new HotelStatusHist
                        {
                            ReservationId = DataParser.GetSafeString(reader, "ReservationId", string.Empty),
                            HotelStatusId = DataParser.GetSafeLong(reader, "HotelStatusId", 0),
                            CheckInCheckOutDate = DataParser.GetSafeString(reader, "CheckInCheckOutDate", string.Empty),
                            PropertyId = 0
                        };
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HotelReservationDAL", "GetHotelStatusHistory", ex);
            }

            return list;           
        }

        /// <summary>
        /// Get Hotel Stay based on PlayerId
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns>DataSet</returns>
        public List<HotelStay> GetHotelStayAll(long playerId)
        {
            var list = new List<HotelStay>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("htl.usp_UC_PL_HotelStay_GetAll");
            db.AddInParameter(dbCommand, "@playerId", DbType.Int64, playerId);
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new HotelStay
                        {
                            ReservationId = DataParser.GetSafeString(reader, "ReservationId", string.Empty),
                            PropertyId = DataParser.GetSafeLong(reader, "PropertyId", 0),
                            Adults = DataParser.GetSafeInt(reader, "Adults", 0),
                            Arrival = DataParser.GetSafeDateTime(reader, "Arrival", DateTime.MinValue),
                            Children = DataParser.GetSafeInt(reader, "Children", 0),
                            Company = DataParser.GetSafeString(reader, "Company", string.Empty),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.MinValue),
                            Departure = DataParser.GetSafeDateTime(reader, "Departure", DateTime.MinValue),
                            GroupDesc = DataParser.GetSafeString(reader, "GroupDesc", string.Empty),
                            Id = DataParser.GetSafeLong(reader, "Id", 0),
                            NTS = DataParser.GetSafeInt(reader, "NTS", 0),
                            PlayerId = playerId,
                            Rate = DataParser.GetSafeDecimal(reader, "Rate", 0),
                            RateCode = DataParser.GetSafeString(reader, "RateCode", string.Empty),
                            RoomCount = DataParser.GetSafeInt(reader, "RoomCount", 0),
                            RoomNumber = DataParser.GetSafeString(reader, "RoomNumber", string.Empty),
                            RoomType = DataParser.GetSafeString(reader, "RoomType", string.Empty),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue)
                        };
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HotelReservationDAL", "GetHotelStayAll", ex);
            }

            return list;
        }

        /// <summary>
        /// Get Hotel Stay details based on PlayerId and reservationid
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns>DataSet</returns>
        public HotelStay GetHotelStay(long playerId, long hotelStayId, string reservationId)
        {
            HotelStay data = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("htl.usp_UC_PL_HotelStay_get");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@HotelStayId", DbType.Int64, hotelStayId);
            db.AddInParameter(dbCommand, "@ReservationId", DbType.String, reservationId);
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        data = new HotelStay
                        {
                            ReservationId = DataParser.GetSafeString(reader, "ReservationId", string.Empty),
                            PropertyId = DataParser.GetSafeLong(reader, "PropertyId", 0),
                            PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty),
                            Adults = DataParser.GetSafeInt(reader, "Adults", 0),
                            Arrival = DataParser.GetSafeDateTime(reader, "Arrival", DateTime.MinValue),
                            Children = DataParser.GetSafeInt(reader, "Children", 0),
                            Company = DataParser.GetSafeString(reader, "Company", string.Empty),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.MinValue),
                            Departure = DataParser.GetSafeDateTime(reader, "Departure", DateTime.MinValue),
                            GroupDesc = DataParser.GetSafeString(reader, "GroupDesc", string.Empty),
                            Id = DataParser.GetSafeLong(reader, "Id", 0),
                            NTS = DataParser.GetSafeInt(reader, "NTS", 0),
                            PlayerId = DataParser.GetSafeLong(reader, "PlayerID", 0),
                            Rate = DataParser.GetSafeDecimal(reader, "Rate", 0),
                            RateCode = DataParser.GetSafeString(reader, "RateCode", string.Empty),
                            RoomCount = DataParser.GetSafeInt(reader, "RoomCount", 0),
                            RoomNumber = DataParser.GetSafeString(reader, "RoomNumber", string.Empty),
                            RoomType = DataParser.GetSafeString(reader, "RoomType", string.Empty),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue)
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HotelReservationDAL", "GetHotelStayAll", ex);
            }

            return data;
        }

        /// <summary>
        /// Get Hotel Stay transactions based on PlayerId
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns>DataSet</returns>
        public List<HotelStayTransaction> GetHotelStayTransactions(long playerId, string reservationId)
        {
            var list = new List<HotelStayTransaction>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("htl.usp_UC_PL_HotelStayTransaction_Get");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@ReservationID", DbType.String, reservationId);
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new HotelStayTransaction
                        {
                            ReservationId = DataParser.GetSafeString(reader, "ReservationId", string.Empty),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.MinValue),
                            Id = DataParser.GetSafeLong(reader, "Id", 0),
                            PlayerId = playerId,
                            RoomNumber = DataParser.GetSafeString(reader, "RoomNumber", string.Empty),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue),
                            LastName = DataParser.GetSafeString(reader, "LastName", string.Empty),
                            FMName = DataParser.GetSafeString(reader, "FMName", string.Empty),
                            CheckIn = DataParser.GetSafeString(reader, "CheckIn", string.Empty),
                            CheckInCheckOutTime = DataParser.GetSafeDateTime(reader, "CheckInCheckOutTime", DateTime.MinValue),
                        };
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HotelReservationDAL", "GetHotelStayTransactions", ex);
            }

            return list;
        }

        public List<HotelFolioWindowType> GetHotelFolioWindowType()
        {
            var list = new List<HotelFolioWindowType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = _db.GetStoredProcCommand("htl.usp_UC_X_HotelFolioWindowType_GetAll");
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new HotelFolioWindowType
                        {
                            ID = DataParser.GetSafeLong(reader, "Id", 0),
                            Name = DataParser.GetSafeString(reader, "Name", string.Empty),
                            Description = DataParser.GetSafeString(reader, "Description", string.Empty),
                        };
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HotelReservationDAL", "GetHotelFolioWindowType", ex);
            }

            return list;
        }

        /// <summary>
        /// Get Hotel Window Type Description
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public HotelFolioWindowType GetHotelFolioWindowTypeByKey(long id)
        {
            var data = new HotelFolioWindowType();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = _db.GetStoredProcCommand("htl.usp_UC_X_HotelFolioWindowType_GetByKey");
            _db.AddInParameter(dbCommand, "@id", DbType.Int64, id);
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        data = new HotelFolioWindowType
                        {
                            ID = DataParser.GetSafeLong(reader, "Id", 0),
                            Name = DataParser.GetSafeString(reader, "Name", string.Empty),
                            Description = DataParser.GetSafeString(reader, "Description", string.Empty),
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HotelReservationDAL", "GetHotelFolioWindowTypeByKey", ex);
            }

            return data;
        }

        /// <summary>
        /// Get Hotel Status Transaction like Check-In or Check-Out based Reservation Id for selected player
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="reservationId"></param>
        /// <returns></returns>
        public DataSet GetHotelStatusTransaction(long playerId, string reservationId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("HTL.usp_UC_PL_HotelStatusTransaction_Get");
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@ReservationID", DbType.AnsiString, reservationId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HotelReservationDAL", "GetHotelStatusTransaction", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get Folio Details based on selected reservation Id and Player Id
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="reservationId"></param>
        /// <param name="folioWindowTypeId"></param>
        /// <returns></returns>
        public DataSet GetHotelFolio(long playerId, string reservationId, long? folioWindowTypeId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("HTL.usp_UC_PL_HotelFolio_Get");
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@ReservationID", DbType.AnsiString, reservationId);
                db.AddInParameter(dbCommand, "@FolioWindowTypeId", DbType.Int64, folioWindowTypeId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HotelReservationDAL", "GetHotelFolio", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get Reservation Details like no. of rooms, adults and child count etc. on based of reservation id and player Id
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="reservationId"></param>
        /// <returns></returns>
        public HotelStatus GetHotelReservationDetail(long playerId, string reservationId)
        {
            var list = new List<HotelStatus>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = _db.GetStoredProcCommand("htl.usp_UC_PL_HotelStatus_Get");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@ReservationID", DbType.AnsiString, reservationId);
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new HotelStatus
                        {
                            Id = reader.GetInt64(reader.GetOrdinal("Id")),
                            PlayerId = reader.GetInt64(reader.GetOrdinal("PlayerId")),
                            ReservationId = DataParser.GetSafeString(reader, "ReservationId", string.Empty),
                            RoomNumber = DataParser.GetSafeString(reader, "RoomNumber", string.Empty),
                            CheckInStatus = DataParser.GetSafeBool(reader, "CheckInStatus", false),
                            Company = DataParser.GetSafeString(reader, "Company", string.Empty),
                            GroupDesc = DataParser.GetSafeString(reader, "GroupDesc", string.Empty),
                            RoomType = DataParser.GetSafeString(reader, "RoomType", string.Empty),
                            RateCode = DataParser.GetSafeString(reader, "RateCode", string.Empty),
                            Rate = DataParser.GetSafeDecimal(reader, "Rate", 0),
                            PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID")),
                            PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty),
                            Arrival = DataParser.GetSafeDateTime(reader, "Arrival", DateTime.Now),
                            Departure = DataParser.GetSafeDateTime(reader, "Departure", DateTime.Now),
                            Adults = reader.GetInt32(reader.GetOrdinal("Adults")),
                            Children = reader.GetInt32(reader.GetOrdinal("Children")),
                            RoomCount = reader.GetInt32(reader.GetOrdinal("RoomCount")),
                            NTS = reader.GetInt32(reader.GetOrdinal("NTS")),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.Now),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now)
                        };
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("HotelReservationDAL", "GetHotelReservationDetail", ex);
            }

            return list.FirstOrDefault();              
        }
        #endregion
    }
}