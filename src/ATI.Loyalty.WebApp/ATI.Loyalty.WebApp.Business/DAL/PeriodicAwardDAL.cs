using System;
using System.Collections.Generic;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.HALo.WebApp.Business;
using System.Data;
using Entity;
using ATI.Loyalty.Common.Shared;
using System.Data.SqlClient;
using ATI.Loyalty.Common.Shared.Entity;

namespace BUSINESS.DAL
{
    public class PeriodicAwardDAL
    {
        private const string USPUcXPeriodicAwardIns = "dbo.usp_UC_X_PeriodicAward_Ins";
        private const string USPUcXPeriodicAwardUpd = "dbo.usp_UC_X_PeriodicAward_Upd";
        private const string UspUcXPeriodicAwardGetAll = "dbo.usp_UC_X_PeriodicAward_GetAll";

        #region periodic Region for get data
        public static DataSet GetAllUserAssociatedProperties(string userName)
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
                ErrorLoggerDAL.ErrorLog("GetAllUserAssociatedProperties", "PeriodicAwardDAL", ex.Message);
            }
            return dsCampaign;
        }
        #endregion

        #region Campaign Rerion for Insert/Update/Delete Data

        public static long InsertPeriodicAward(PeriodicAward periodicAward)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Config.ConnectionString.HaloConnectionString))
                {
                    using (SqlCommand command = new SqlCommand { CommandText = USPUcXPeriodicAwardIns, CommandType = CommandType.StoredProcedure, Connection = connection })
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Name", DbType = DbType.String, Value = periodicAward.Name });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Description", DbType = DbType.String, Value = periodicAward.Description });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@PeriodicAwardTypeID", DbType = DbType.Int64, Value = periodicAward.PeriodicAwardTypeID });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@PeriodicTimeframeID", DbType = DbType.Int64, Value = periodicAward.PeriodicTimeframeID });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@StartDate", DbType = DbType.DateTime, Value = periodicAward.StartDate });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@EndDate", DbType = DbType.DateTime, Value = periodicAward.EndDate });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Amount", DbType = DbType.String, Value = periodicAward.Amount });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MaxCountPerPeriod", DbType = DbType.Int64, Value = periodicAward.MaxCountPerPeriod });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MaxCountPerPromotion", DbType = DbType.Int64, Value = periodicAward.MaxCountPerPromotion });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Active", DbType = DbType.Boolean, Value = periodicAward.Active });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@BucketViewID", DbType = DbType.Int16, Value = periodicAward.BucketViewID });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Threshold", DbType = DbType.Int64, Value = periodicAward.Threshold });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@PropertyID", DbType = DbType.String, Value = periodicAward.PropertyID });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@UserID", DbType = DbType.Int32, Value = periodicAward.UserID });

                        if (command.Connection.State != ConnectionState.Open)
                        {
                            command.Connection.Open();
                        }

                        long result = 0;

                        using (SqlTransaction sqlTran = connection.BeginTransaction())
                        {
                            command.Transaction = sqlTran;
                            result = Convert.ToInt64(command.ExecuteScalar());
                            sqlTran.Commit();
                        }

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertPeriodicAward", "PeriodicAwardDAL", ex.Message);
                return 0;
            }
        }

        public static long UpdatePeriodicAward(PeriodicAward periodicAward)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Config.ConnectionString.HaloConnectionString))
                {
                    using (SqlCommand command = new SqlCommand { CommandText = USPUcXPeriodicAwardUpd, CommandType = CommandType.StoredProcedure, Connection = connection })
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@ID", DbType = DbType.Int64, Value = periodicAward.ID });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Name", DbType = DbType.String, Value = periodicAward.Name });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Description", DbType = DbType.String, Value = periodicAward.Description });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@PeriodicAwardTypeID", DbType = DbType.Int64, Value = periodicAward.PeriodicAwardTypeID });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@PeriodicTimeframeID", DbType = DbType.Int64, Value = periodicAward.PeriodicTimeframeID });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@StartDate", DbType = DbType.DateTime, Value = periodicAward.StartDate });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@EndDate", DbType = DbType.DateTime, Value = periodicAward.EndDate });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Amount", DbType = DbType.String, Value = periodicAward.Amount });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MaxCountPerPeriod", DbType = DbType.Int64, Value = periodicAward.MaxCountPerPeriod });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MaxCountPerPromotion", DbType = DbType.Int64, Value = periodicAward.MaxCountPerPromotion });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Active", DbType = DbType.Boolean, Value = periodicAward.Active });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@BucketViewID", DbType = DbType.Int16, Value = periodicAward.BucketViewID });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@Threshold", DbType = DbType.Int64, Value = periodicAward.Threshold });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@PropertyId", DbType = DbType.String, Value = periodicAward.PropertyID });
                        command.Parameters.Add(new SqlParameter { ParameterName = "@UserID", DbType = DbType.Int32, Value = periodicAward.UserID });

                        if (command.Connection.State != ConnectionState.Open)
                        {
                            command.Connection.Open();
                        }

                        using (SqlTransaction sqlTran = connection.BeginTransaction())
                        {
                            command.Transaction = sqlTran;
                            command.ExecuteScalar();
                            sqlTran.Commit();
                        }

                        return periodicAward.ID;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePeriodicAward", "PeriodicAwardDAL", ex.Message);
                return periodicAward.ID;
            }
        }

        public static List<PeriodicAward> GetPeriodicAward(long id)
        {
            var objReturn = new List<PeriodicAward>();
            try
            {
                using (SqlConnection connection = new SqlConnection(Config.ConnectionString.HaloConnectionString))
                {
                    using (SqlCommand command = new SqlCommand { CommandText = UspUcXPeriodicAwardGetAll, CommandType = CommandType.StoredProcedure, Connection = connection })
                    {
                        if (id > 0)
                        {
                            command.Parameters.Add(new SqlParameter { ParameterName = "@ID", DbType = DbType.Int64, Value = id });
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter { ParameterName = "@ID", DbType = DbType.Int64, Value = DBNull.Value });
                        }

                        if (command.Connection.State != ConnectionState.Open)
                        {
                            command.Connection.Open();
                        }

                        SqlDataReader dataReader = command.ExecuteReader();

                        while (dataReader.Read())
                        {
                            PeriodicAward result = new PeriodicAward();
                            result.ID = Convert.ToInt64(dataReader["ID"]);
                            if (dataReader["Active"] != DBNull.Value)
                            {
                                result.Active = Convert.ToBoolean(dataReader["Active"]);
                            }
                            if (dataReader["Description"] != DBNull.Value)
                            {
                                result.Description = dataReader["Description"].ToString();
                            }
                            if (dataReader["Name"] != DBNull.Value)
                            {
                                result.Name = dataReader["Name"].ToString();
                            }
                            if (dataReader["StartDate"] != DBNull.Value)
                            {
                                result.StartDate = Convert.ToDateTime(dataReader["StartDate"]);
                            }
                            if (dataReader["EndDate"] != DBNull.Value)
                            {
                                result.EndDate = Convert.ToDateTime(dataReader["EndDate"]);
                            }
                            if (dataReader["Amount"] != DBNull.Value)
                            {
                                result.Amount = Convert.ToDecimal(dataReader["Amount"]);
                            }
                            if (dataReader["Threshold"] != DBNull.Value)
                            {
                                result.Threshold = Convert.ToInt64(dataReader["Threshold"]);
                            }
                            if (dataReader["BucketViewID"] != DBNull.Value)
                            {
                                result.BucketViewID = Convert.ToInt32(dataReader["BucketViewID"]);
                            }
                            if (dataReader["PropertyID"] != DBNull.Value)
                            {
                                result.PropertyID = dataReader["PropertyID"].ToString();
                            }
                            if (dataReader["PeriodicTimeframeID"] != DBNull.Value)
                            {
                                result.PeriodicTimeframeID = Convert.ToInt64(dataReader["PeriodicTimeframeID"]);
                            }
                            if (dataReader["PeriodicAwardTypeID"] != DBNull.Value)
                            {
                                result.PeriodicAwardTypeID = Convert.ToInt64(dataReader["PeriodicAwardTypeID"]);
                            }
                            if (dataReader["MaxCountPerPromotion"] != DBNull.Value)
                            {
                                result.MaxCountPerPromotion = Convert.ToInt64(dataReader["MaxCountPerPromotion"]);
                            }
                            if (dataReader["MaxCountPerPeriod"] != DBNull.Value)
                            {
                                result.MaxCountPerPeriod = Convert.ToInt64(dataReader["MaxCountPerPeriod"]);
                            }
                            objReturn.Add(result);
                        };


                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPeriodicAwardById", "PeriodicAwardDAL", ex.Message);
            }
            return objReturn;
        }
        public static bool DeletePeriodicAward(long ID, string UpdatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_PeriodicAward_Del");
            try
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
                db.ExecuteNonQuery(dbCommand);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeletePeriodicAward", "PeriodicAwardDAL", ex.Message);
                return false;
            }
        }

        public static DataSet GetPeriodicAwardType()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsPeriodicAwardType = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("[DBO].[usp_UC_X_PeriodicAwardType_GetAll]");
                dsPeriodicAwardType = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPeriodicAwardType", "PeriodicAwardDAL", ex.Message);
            }
            return dsPeriodicAwardType;
        }
        public static DataSet GetPeriodicAwardTimeframe()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsTimeframe = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("[DBO].[usp_UC_X_PeriodicTimeframe_GetAll]");
                dsTimeframe = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPeriodicAwardTimeframe", "PeriodicAwardDAL", ex.Message);
            }
            return dsTimeframe;
        }
       
        #endregion

        #region Periodic Award Blackout 
        public static long InsertUpdatePeriodicAwardblackout(PeriodicAwardBlackout objAwardBlackout)
        {
            long iret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_PeriodicAwardBlackOutDate_InsUpd");
            try
            {
                if (objAwardBlackout.PeriodicAwardBlackOutID > 0)
                {
                    db.AddInParameter(dbCommand, "@BlackOutDateID", DbType.String, objAwardBlackout.PeriodicAwardBlackOutID);
                }
                db.AddInParameter(dbCommand, "@PeriodicAwardID", DbType.String, objAwardBlackout.PeriodicAwardID);
                db.AddInParameter(dbCommand, "@BlackOutName", DbType.String, objAwardBlackout.BlackOutName);
                db.AddInParameter(dbCommand, "@ScheduleType", DbType.Int64, objAwardBlackout.ScheduleType);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, objAwardBlackout.StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, objAwardBlackout.EndDate);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objAwardBlackout.CreatedBy);
                db.AddInParameter(dbCommand, "@Active", DbType.String, objAwardBlackout.Active);
                if (objAwardBlackout.MondayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@MondayStart", DbType.DateTime, objAwardBlackout.MondayStart);
                    db.AddInParameter(dbCommand, "@MondayEnd", DbType.DateTime, objAwardBlackout.MondayEnd);
                }
                if (objAwardBlackout.TuesdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@TuesdayStart", DbType.DateTime, objAwardBlackout.TuesdayStart);
                    db.AddInParameter(dbCommand, "@TuesdayEnd", DbType.DateTime, objAwardBlackout.TuesdayEnd);
                }
                if (objAwardBlackout.WednesdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@WednesdayStart", DbType.DateTime, objAwardBlackout.WednesdayStart);
                    db.AddInParameter(dbCommand, "@WednesdayEnd", DbType.DateTime, objAwardBlackout.WednesdayEnd);
                }
                if (objAwardBlackout.ThursdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@ThursdayStart", DbType.DateTime, objAwardBlackout.ThursdayStart);
                    db.AddInParameter(dbCommand, "@ThursdayEnd", DbType.DateTime, objAwardBlackout.ThursdayEnd);
                }
                if (objAwardBlackout.FridayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@FridayStart", DbType.DateTime, objAwardBlackout.FridayStart);
                    db.AddInParameter(dbCommand, "@FridayEnd", DbType.DateTime, objAwardBlackout.FridayEnd);
                }
                if (objAwardBlackout.SaturdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@SaturdayStart", DbType.DateTime, objAwardBlackout.SaturdayStart);
                    db.AddInParameter(dbCommand, "@SaturdayEnd", DbType.DateTime, objAwardBlackout.SaturdayEnd);
                }
                if (objAwardBlackout.SundayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@SundayStart", DbType.DateTime, objAwardBlackout.SundayStart);
                    db.AddInParameter(dbCommand, "@SundayEnd", DbType.DateTime, objAwardBlackout.SundayEnd);
                }
                db.AddInParameter(dbCommand, "@MondayEnabled", DbType.Boolean, objAwardBlackout.MondayEnabled);
                db.AddInParameter(dbCommand, "@TuesdayEnabled", DbType.Boolean, objAwardBlackout.TuesdayEnabled);
                db.AddInParameter(dbCommand, "@WednesdayEnabled", DbType.Boolean, objAwardBlackout.WednesdayEnabled);
                db.AddInParameter(dbCommand, "@ThursdayEnabled", DbType.Boolean, objAwardBlackout.ThursdayEnabled);
                db.AddInParameter(dbCommand, "@FridayEnabled", DbType.Boolean, objAwardBlackout.FridayEnabled);
                db.AddInParameter(dbCommand, "@SaturdayEnabled", DbType.Boolean, objAwardBlackout.SaturdayEnabled);
                db.AddInParameter(dbCommand, "@SundayEnabled", DbType.Boolean, objAwardBlackout.SundayEnabled);
                db.AddInParameter(dbCommand, "@MondayAllDay", DbType.Boolean, objAwardBlackout.MondayAllday);
                db.AddInParameter(dbCommand, "@TuesdayAllDay", DbType.Boolean, objAwardBlackout.TuesdayAllDay);
                db.AddInParameter(dbCommand, "@WednesdayAllDay", DbType.Boolean, objAwardBlackout.WednesdayAllDay);
                db.AddInParameter(dbCommand, "@ThursdayAllDay", DbType.Boolean, objAwardBlackout.ThursdayAllDay);
                db.AddInParameter(dbCommand, "@FridayAllDay", DbType.Boolean, objAwardBlackout.FridayAllDay);
                db.AddInParameter(dbCommand, "@SaturdayAllDay", DbType.Boolean, objAwardBlackout.SaturdayAllDay);
                db.AddInParameter(dbCommand, "@SundayAllDay", DbType.Boolean, objAwardBlackout.SundayAllDay);


                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertPeriodicAward", "PeriodicAwardDAL", ex.Message);
                return 0;
            }
            return iret;
        }

        public static DataSet GetPeriodicAwardBlackout(PeriodicAwardBlackout objEntity)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet dsperiodicAwardblackout = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_PeriodicAwardBlackOutDate_Get]");
                if (objEntity.PeriodicAwardID > 0)
                    db.AddInParameter(dbCommand, "@PeriodicAwardID", DbType.Int64, objEntity.PeriodicAwardID);
                if (objEntity.PeriodicAwardBlackOutID > 0)
                    db.AddInParameter(dbCommand, "@BlackoutDateID", DbType.Int64, objEntity.PeriodicAwardBlackOutID);

                db.AddInParameter(dbCommand, "@BlackoutName", DbType.AnsiString, objEntity.BlackOutName);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, objEntity.StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, objEntity.EndDate);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
                dsperiodicAwardblackout = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPeriodicAwardBlackout", "PeriodicAwardDAL", ex.Message);
            }
            return dsperiodicAwardblackout;
        }


        #endregion

    }
}
