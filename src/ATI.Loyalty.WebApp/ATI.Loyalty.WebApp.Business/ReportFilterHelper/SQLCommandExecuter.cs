using ATI.Loyalty.Common.Shared;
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
    public class SQLCommandExecuter : ICommandExecuter
    {
        public object Execute(ReportCommandJsonModel reportCommandJsonModel, DateTime currentPropertyDateTime)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(reportCommandJsonModel.CommandName, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (reportCommandJsonModel.Param != null)
                        {
                            foreach (KeyValuePair<string, object> kvp in reportCommandJsonModel.Param)
                            {
                                cmd.Parameters.Add(new SqlParameter(kvp.Key,String.IsNullOrEmpty(kvp.Value.ToString())?(object)DBNull.Value:(object)kvp.Value));
                            }
                        }
                        con.Open();

                        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
                        sqlDataAdapter.Fill(ds);                        
                        con.Close();
                    }
                }
                if (ds?.Tables?.Count > 0)
                {
                    if (reportCommandJsonModel?.NameColumn != null && reportCommandJsonModel?.IsSortOrder!="0")
                    {
                        DataTable dt = new DataTable();
                        dt = ds.Tables[0];
                        dt.DefaultView.Sort = $"{reportCommandJsonModel.NameColumn } ASC";
                        ds.Tables.Clear();
                        ds.Tables.Add(dt.DefaultView.ToTable());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SQLCommandExecuter", "Execute", ex.ToString());
            }
            return ds;
        }
    }
}