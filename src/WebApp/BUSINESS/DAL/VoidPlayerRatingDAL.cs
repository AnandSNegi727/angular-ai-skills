using BUSINESS.Interfaces;
using Entity;
using HA.Common.Authentication;
using HA.Flex.DAL;
using HA.HALo.Common.Shared;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using HA.RatingVoid;
using HA.RatingVoid.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.DAL
{
    public class VoidPlayerRatingDAL: IVoidPlayerRatingDal
    {
        public readonly Database _db;
        public VoidPlayerRatingDAL()
        {
            _db = DatabaseFactory.CreateDatabase(GlobalConstants.HALOCoreCnnString);
        }
        public List<LookupInfo> GetRatingTypeList()
        {
            List<LookupInfo> list = new List<LookupInfo>();
            DbCommand dbCommand = _db.GetStoredProcCommand("dbo.USP_UC_X_RatingType_Get");
            _db.AddInParameter(dbCommand, "@EarningRuleID", DbType.Int64, 0);

            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();

                        data.ID = reader.GetInt64(reader.GetOrdinal("RatingTypeID"));
                        data.Name = reader.GetString(reader.GetOrdinal("RatingType"));

                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRatingTypeList", "VoidPlayerRatingDAL", ex.Message);
            }

            return list;
        }
        public List<Entity.Property> GetAllProperties(bool? active = null)
        {
            List<Entity.Property> lstProperties = new List<Entity.Property>();

            DbCommand dbCommand = _db.GetStoredProcCommand("dbo.usp_UC_X_Property_GetAll");
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);


            try
            {
                using (IDataReader dataReader = _db.ExecuteReader(dbCommand))
                {
                    lstProperties = ReadProperty(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllProperties", "VoidPlayerRatingDAL", ex.Message);
            }

            return lstProperties;
        }
        private static List<Entity.Property> ReadProperty(IDataReader dataReader)
        {
            List<Entity.Property> list = new List<Entity.Property>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        Entity.Property obj = new Entity.Property();
                        obj.PropertyId = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                        obj.PropertyName = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty);
                        obj.IsSelected = DataParser.GetSafeBool(dataReader, "Active", false);
                        list.Add(obj);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadProperty", "VoidPlayerRatingDAL", ex.Message);
            }
            return list.OrderBy(u => u.PropertyName).ToList();
        }
        public List<VoidPlayerRating> GetVoidPlayerRating(string PlayerID = null, long? PropertyID = null, long? RatingTypeId = null, string FromDate = null, string ToDate = null)
        {
            List<VoidPlayerRating> lstvoidPlayerRating = new List<VoidPlayerRating>();

            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("dbo.usp_UC_PL_RatingTableGame_Search");
                _db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, PlayerID);
                _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                _db.AddInParameter(dbCommand, "@RatingTypeId", DbType.Int64, RatingTypeId);
                _db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, FromDate);
                _db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, ToDate);

                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        VoidPlayerRating objvoidPlayerRating = new VoidPlayerRating();
                        objvoidPlayerRating.UniversalPlayerID = DataParser.GetSafeString(reader, "UniversalPlayerID", string.Empty).Trim();
                        objvoidPlayerRating.GamingDate = DataParser.GetSafeDateTime(reader, "GamingDate", DateTime.MinValue);
                        objvoidPlayerRating.RatingId = DataParser.GetSafeLong(reader, "RatingId", 0);
                        objvoidPlayerRating.RatingSourceId = DataParser.GetSafeString(reader, "RatingSourceId", string.Empty);
                        objvoidPlayerRating.RatingType = DataParser.GetSafeString(reader, "RatingType", string.Empty);
                        objvoidPlayerRating.TransactionDateTime = DataParser.GetSafeDateTime(reader, "TransactionDateTime", DateTime.MinValue);

                        lstvoidPlayerRating.Add(objvoidPlayerRating);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetVoidPlayerRating", "VoidPlayerRatingDAL", ex.Message);
            }
            return lstvoidPlayerRating;
        }
        public DataSet BindRatingDetailsByRatingId(long RatingId)
        {
            DataSet ds = new DataSet();
            try
            {

                DbCommand dbCommand = _db.GetStoredProcCommand("UC_PL_RatingTableGames_getbyId");
                _db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, RatingId);
                ds = _db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRatingDetailsByRatingId", "VoidPlayerRatingDAL", ex.Message);
            }
            return ds;
        }
        public long VoidRating(long RatingId, string strUserName)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["HALOCoreCnnString"].ConnectionString;

            //// #9552 - Move VoidRating logic to new DLL - Parth Patel
            RatingVoid ratingVoid = new RatingVoid();
            VoidRatingResponse voidRatingResponse = new VoidRatingResponse();

            VoidRatingRequest voidRatingRequest = new VoidRatingRequest()
            {
                ConnectionString = connectionString,
                RatingID = RatingId,
                CreatedBy = strUserName
            };

            voidRatingResponse = ratingVoid.VoidPlayerRating(voidRatingRequest);
            return voidRatingResponse.TransactionId;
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
                ErrorLoggerDAL.ErrorLog("GetVoidPlayerRating", "GetAllInvitations", ex.Message);
                return PlayerID;
            }
        }
    }
}
