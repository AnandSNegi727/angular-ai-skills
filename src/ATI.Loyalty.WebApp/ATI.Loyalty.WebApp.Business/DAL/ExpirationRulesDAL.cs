using System;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using System.Data;
using System.Data.SqlClient;
using log4net.Util.TypeConverters;

namespace HA.HALo.WebApp.Business
{
    public class ExpirationRulesDAL
    {
        public DataSet GetDateTypeInfo()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_EX_DateType_GetAll");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDateTypeInfo", "ExpirationRulesDAL", ex.Message);
            }
            return ds;
        }

        public DataSet ExpirationRuleTypes()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_ExpirationRuleTypes_sel");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDateTypeInfo", "ExpirationRulesDAL", ex.Message);
            }
            return ds;
        }

        public DataSet ExpirationScheduleTypes()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_ScheduleTypes_sel");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDateTypeInfo", "ExpirationRulesDAL", ex.Message);
            }
            return ds;
        }
        public DataSet GetSeedingTypes()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_BucketSeedingTypes_sel");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSeedingTypes", "ExpirationRulesDAL", ex.Message);
            }
            return ds;
        }
        public int BulkInsertPlayers(DataTable dtPlayers,long balanceExpirationRuleID, int insertedBy)
        {
            int id = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            using (DbConnection con = db.CreateConnection())
            {
                try
                {
                    DataTable dtTable = new DataTable();  
                    dtTable.Columns.Add("BalanceExpirationRuleID", typeof(short));
                    dtTable.Columns.Add("PropertyID", typeof(long));
                    dtTable.Columns.Add("UniversalPlayerID", typeof(string));
                    dtTable.Columns.Add("Amount", typeof(decimal));
                    dtTable.Columns.Add("InsertedBy", typeof(int));
                    dtTable.Columns.Add("InsertedDTO", typeof(DateTimeOffset));                   

                    using (var bulkCopy = new SqlBulkCopy(con.ConnectionString))
                    {
                        foreach (var column in dtTable.Columns)
                        {
                            bulkCopy.ColumnMappings.Add(column.ToString(), column.ToString());
                        }
                        foreach (DataRow row in dtPlayers.Rows)
                        {
                            DataRow dtrow = dtTable.NewRow();
                            dtrow["BalanceExpirationRuleID"] = balanceExpirationRuleID;
                            dtrow["PropertyID"] = row["PropertyID"];
                            dtrow["UniversalPlayerId"] = row["UniversalPlayerId"];
                            dtrow["Amount"] = row["Amount"];
                            dtrow["InsertedBy"] = insertedBy;
                            dtrow["InsertedDTO"] = row["InsertedDTO"];
                            dtTable.Rows.Add(dtrow);
                        }
                        bulkCopy.DestinationTableName = "BucketSeedingBulkUpload";
                        bulkCopy.BulkCopyTimeout = con.ConnectionTimeout;
                        bulkCopy.WriteToServer(dtTable);
                        id = 1;
                    }
                }

                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("BulkInsertPlayers", "ExpirationRulesDAL", ex.Message);
                }
            }
            return id;
        }
       
    }
}
