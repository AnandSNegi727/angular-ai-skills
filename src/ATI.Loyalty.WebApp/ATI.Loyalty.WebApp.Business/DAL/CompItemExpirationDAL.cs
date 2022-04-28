using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.CompItemExpiration;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Authentication;
using HA.Flex.DAL;
using ATI.Loyalty.Common.Shared;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Configuration;

namespace BUSINESS.DAL
{
    public class CompItemExpirationDAL : ICompItemExpirationDAL
    {
        Database db;
        LogDAL logger = null;

        public CompItemExpirationDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();
        }
        public List<TimePeriodEntity> GetTimePeriodOptions(bool isHourRequired)
        {
            List<TimePeriodEntity> lstTimePeriodEntity = new List<TimePeriodEntity>();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_TimePeriod_GetAll");
            db.AddInParameter(dbCommand, "@IsHourRequired", DbType.Boolean, isHourRequired);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new TimePeriodEntity();
                        data.TimePeriod = reader.GetString(reader.GetOrdinal("TimePeriod"));
                        data.TimePeriodName = DataParser.GetSafeString(reader, "TimePeriodName", String.Empty);
                        data.Active = DataParser.GetSafeBool(reader, "Active", false);
                        data.TimePeriodID = DataParser.GetSafeLong(reader, "TimePeriodID", 1);
                        data.TimePeriodDesc = reader.GetString(reader.GetOrdinal("TimePeriodDesc"));
                        data.SortOrder = DataParser.GetSafeByte(reader, "SortOrder", 0);
                        lstTimePeriodEntity.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigTierExpirationRuleDAL", "GetTimePeriodOptions", ex);
            }
            return lstTimePeriodEntity;
        }
        public List<OutletInfo> GetOutletsByPropertyId(long propertyId)
        {
            List<OutletInfo> list = new List<OutletInfo>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_Outlet_GetAll");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new OutletInfo();
                        data.OutletID = reader.GetInt64(reader.GetOrdinal("OutletID"));
                        data.OutletName = reader.GetString(reader.GetOrdinal("OutletName"));
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("CompItemExpirationDAL", "GetOutletsByPropertyId", ex);
            }

            return list;
        }
        public List<CompItemExpiration> GetCompItemExpirationRuleList(long? compItemExpirationRuleId)
        {
            List<CompItemExpiration> list = new List<CompItemExpiration>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_CompItemExpirationRules_sel");
            if (compItemExpirationRuleId != null)
            {
                db.AddInParameter(dbCommand, "@CompItemExpirationRuleID", DbType.Int16, compItemExpirationRuleId);
            }

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new CompItemExpiration();
                        data.CompItemExpirationRuleID = reader.GetInt16(reader.GetOrdinal("CompItemExpirationRuleID"));
                        data.CompItemExpirationRuleName = DataParser.GetSafeString(reader, "CompItemExpirationRuleName", String.Empty);
                        data.IsActive = DataParser.GetSafeBool(reader, "IsActive", false);
                        data.TimePeriodID = DataParser.GetSafeLong(reader, "TimePeriodID", 0);
                        data.PropertyID = DataParser.GetSafeLong(reader, "PropertyID", 0);
                        data.Value = DataParser.GetSafeShort(reader, "Value", 0);
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("CompItemExpirationDAL", "GetCompItemExpirationRuleList", ex);
            }

            return list;
        }
        public CompItemExpirationSchedules GetExpirationScheduleByExpirationRuleId(long compItemExpirationRuleId)
        {
            DataSet dsSchedules;
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_CompItemExpirationSchedules_sel");
            db.AddInParameter(dbCommand, "@CompItemExpirationRuleID", DbType.Int16, compItemExpirationRuleId);
            dsSchedules = db.ExecuteDataSet(dbCommand);
            List<CompItemExpirationSchedules> expirationSchedule = (List<CompItemExpirationSchedules>)dsSchedules.Tables[0].AsEnumerable<CompItemExpirationSchedules>();
            return expirationSchedule != null && expirationSchedule.Any() ? expirationSchedule[0] : null;
        }
        public List<CompItemExpirationOutlets> GetOutletsByExpirationRuleId(short compItemExpirationRuleId)
        {
            List<CompItemExpirationOutlets> list = new List<CompItemExpirationOutlets>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_CompItemExpirationOutlets_sel");

            db.AddInParameter(dbCommand, "@CompItemExpirationRuleID", DbType.Int16, compItemExpirationRuleId);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new CompItemExpirationOutlets();
                        data.OutletID = reader.GetInt64(reader.GetOrdinal("OutletID"));

                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("CompItemExpirationDAL", "GetOuletsByExpirationRuleId", ex);
            }

            return list;
        }
        public int InsertUpdateCompItemExpirationRule(CompItemExpiration compItemExpirationRule)
        {
            int output = -1;
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;

                    using (var objSqlCon = new SqlConnection(strConnectionString))
                    {
                        DataTable tvpDatatable = new DataTable();
                        tvpDatatable.Columns.Add("OutletID", typeof(long));
                        foreach (var compItemExpirationOutlet in compItemExpirationRule.CompItemExpirationOutlets)
                        {
                            tvpDatatable.Rows.Add(compItemExpirationOutlet.OutletID);
                        }

                        SqlCommand sqlCommand = new SqlCommand("dbo.usp_CompItemExpirationRules_mrg", objSqlCon);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@Outlets", tvpDatatable);
                        tvpParam.SqlDbType = SqlDbType.Structured;

                        sqlCommand.Parameters.AddWithValue("@CompItemExpirationRuleName", compItemExpirationRule.CompItemExpirationRuleName);
                        sqlCommand.Parameters.AddWithValue("@TimePeriodID", compItemExpirationRule.TimePeriodID);
                        sqlCommand.Parameters.AddWithValue("@PropertyID", compItemExpirationRule.PropertyID);
                        sqlCommand.Parameters.AddWithValue("@Value", compItemExpirationRule.Value);
                        sqlCommand.Parameters.AddWithValue("@IsActive", compItemExpirationRule.IsActive);
                        sqlCommand.Parameters.AddWithValue("@UserID", compItemExpirationRule.UpdatedBy);
                        sqlCommand.Parameters.AddWithValue("@MenuID", compItemExpirationRule.MenuID);
                        if (compItemExpirationRule.CompItemExpirationRuleID != -1)
                        {
                            sqlCommand.Parameters.AddWithValue("@CompItemExpirationRuleID", compItemExpirationRule.CompItemExpirationRuleID);
                        }
                        else
                        {
                            sqlCommand.Parameters.Add("@CompItemExpirationRuleID", SqlDbType.SmallInt, 1);
                            sqlCommand.Parameters["@CompItemExpirationRuleID"].Direction = ParameterDirection.Output;
                        }

                        if (objSqlCon.State != ConnectionState.Open)
                            objSqlCon.Open();
                        sqlCommand.ExecuteNonQuery();
                        output = Convert.ToInt32(sqlCommand.Parameters["@CompItemExpirationRuleID"].Value);
                        scope.Complete();
                    }
                }
                catch (SqlException sqlException)
                {
                    if (sqlException.Number.Equals(90052))
                    {
                        return -100;
                    }
                    return 0;
                }
                catch (Exception ex)
                {
                    logger.InsertLog("ConfigTierExpirationRuleDAL", "UpdateTierExpirationRule", ex);
                    output = 0;
                }
            }
            return output;
        }
        public int InsertCompItemExpirationSchedule(CompItemExpirationSchedules compItemExpirationSchedule, int userId, long menuId, bool IsUpdate)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            int ret = 0;
            dbCommand = db.GetStoredProcCommand("usp_CompItemExpirationSchedules_mrg");
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    db.AddInParameter(dbCommand, "@CompItemExpirationRuleID", DbType.Int16, compItemExpirationSchedule.CompItemExpirationRuleID);
                    db.AddInParameter(dbCommand, "@TimePeriodID", DbType.Int64, compItemExpirationSchedule.TimePeriodID);
                    db.AddInParameter(dbCommand, "@Frequency", DbType.Int16, compItemExpirationSchedule.Frequency);
                    db.AddInParameter(dbCommand, "@ScheduleTime", DbType.Time, (DateTime.Now.Date + compItemExpirationSchedule.ScheduleTime));
                    db.AddInParameter(dbCommand, "@UserId", DbType.Int32, userId);
                    db.AddInParameter(dbCommand, "@MenuId", DbType.Int64, menuId);
                    if (IsUpdate)
                    {
                        db.AddInParameter(dbCommand, "@CompItemExpirationScheduleID", DbType.Int16, compItemExpirationSchedule.CompItemExpirationScheduleID);
                    }
                    else
                    {
                        db.AddOutParameter(dbCommand, "@CompItemExpirationScheduleID", DbType.Int16, 1);
                    }


                    ret = db.ExecuteNonQuery(dbCommand);
                    string output = db.GetParameterValue(dbCommand, "@CompItemExpirationScheduleID").ToString();
                    scope.Complete();
                    return Convert.ToInt16(output);
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("CompItemExpirationDAL", "InsertCompItemExpirationSchedule", ex);
                return 0;
            }
        }
        public int InsertCompItemExpirationOutlets(List<CompItemExpirationOutlets> compItemExpirationOutlets, short compItemExpirationRuleId, int userId, long menuId)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;

                    using (var objSqlCon = new SqlConnection(strConnectionString))
                    {
                        DataTable tvpDatatable = new DataTable();
                        tvpDatatable.Columns.Add("OutletID", typeof(long));
                        foreach (var compItemExpirationOutlet in compItemExpirationOutlets)
                        {
                            tvpDatatable.Rows.Add(compItemExpirationOutlet.OutletID);
                        }

                        SqlCommand sqlCommand = new SqlCommand("dbo.usp_CompItemExpirationOutlets_mrg", objSqlCon);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@Outlets", tvpDatatable);
                        tvpParam.SqlDbType = SqlDbType.Structured;

                        sqlCommand.Parameters.AddWithValue("@UserID", userId);
                        sqlCommand.Parameters.AddWithValue("@MenuID", menuId);
                        sqlCommand.Parameters.AddWithValue("@CompItemExpirationRuleID",compItemExpirationRuleId);
                      

                        if (objSqlCon.State != ConnectionState.Open)
                            objSqlCon.Open();
                        sqlCommand.ExecuteNonQuery();
                        scope.Complete();
                        return 1;

                    }
                }
                catch (Exception ex)
                {
                    logger.InsertLog("CompItemExpirationDAL", "InsertCompItemExpirationOutlets", ex);
                    scope.Complete();
                    return 0;
                }
            }
        }
    }
}
