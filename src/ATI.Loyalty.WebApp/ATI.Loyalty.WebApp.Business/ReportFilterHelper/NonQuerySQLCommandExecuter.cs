using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.External.DataMagine.DataMagine;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.ReportFilterHelper
{
    public class NonQuerySQLCommandExecuter : ICommandExecuter
    {
        public object Execute(ReportCommandJsonModel reportCommandJsonModel, DateTime currentPropertyDateTime)
        {
            object result= null;            
            try
            {
                string connectionString= ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                if(reportCommandJsonModel != null && !string.IsNullOrWhiteSpace(reportCommandJsonModel.ConnectionKey))
                {
                    var systemSettingDal = new SystemSettingsDal(connectionString);
                    var overriddednConnectionString=systemSettingDal.GetSettingByName(reportCommandJsonModel.ConnectionKey);
                    connectionString = overriddednConnectionString;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(reportCommandJsonModel.CommandName, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (reportCommandJsonModel.Param != null)
                        {
                            foreach (KeyValuePair<string, object> kvp in reportCommandJsonModel.Param)
                            {
                                cmd.Parameters.Add(new SqlParameter(kvp.Key, String.IsNullOrEmpty(kvp.Value.ToString()) ? (object)DBNull.Value : (object)kvp.Value));
                            }
                        }     
                        if(reportCommandJsonModel.OutResultName != null)
                        {
                            var outsqlParam = new SqlParameter(reportCommandJsonModel.OutResultName, SqlDbType.Bit);
                            outsqlParam.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(outsqlParam);
                        }
                        con.Open();
                        cmd.ExecuteNonQuery();
                        result = cmd.Parameters[reportCommandJsonModel.OutResultName].Value;
                        con.Close();
                    }
                }               
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("NonQuerySQLCommandExecuter", "Execute", ex.ToString());
            }
            return result;
        }
    }
}