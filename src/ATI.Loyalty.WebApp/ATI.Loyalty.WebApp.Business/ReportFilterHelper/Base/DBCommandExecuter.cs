using ATI.Loyalty.Common.Shared;
using BUSINESS.ReportFilterHelper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Common.Data;

namespace ATI.Loyalty.WebApp.Business.ReportFilterHelper.Base
{
    public abstract class DBCommandExecuter : ICommandExecuter
    {
        protected ReportCommandJsonModel ReportCommandJsonModel;
        public DBCommandExecuter(ReportCommandJsonModel reportCommandJsonModel)
        {
            ReportCommandJsonModel = reportCommandJsonModel;
        }
        public object Execute(ReportCommandJsonModel reportCommandJsonModel, DateTime currentPropertyDateTime)
        {
            Object result = null;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    using (SqlCommand cmd = new SqlCommand(reportCommandJsonModel.CommandName, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SetParameters(cmd);
                        con.Open();
                        ExecuteCommandType(cmd);
                        result = GetCommandResult(cmd);
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DBCommandExecuter", "Execute", ex.ToString());
            }
            return result;
        }

        protected virtual void SetParameters(SqlCommand cmd)
        {
            SetInputParameters(cmd);
            SetOutPutParamaters(cmd);
        }

        protected virtual void SetOutPutParamaters(SqlCommand cmd)
        {
            if (ReportCommandJsonModel.OutResultName != null)
            {
                var outsqlParam = new SqlParameter(ReportCommandJsonModel.OutResultName, SqlDbType.Bit);
                outsqlParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outsqlParam);
            }
        }

        protected virtual void SetInputParameters(SqlCommand cmd)
        {
            if (ReportCommandJsonModel.Param != null)
            {
                foreach (KeyValuePair<string, object> kvp in ReportCommandJsonModel.Param)
                {
                    cmd.Parameters.Add(new SqlParameter(kvp.Key, String.IsNullOrEmpty(kvp.Value.ToString()) ? (object)DBNull.Value : (object)kvp.Value));
                }
            }
        }

        protected virtual string GetConnectionString()
        {
            string loyaltyDBConnectionString=ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;            
            if (ReportCommandJsonModel != null && !string.IsNullOrWhiteSpace(ReportCommandJsonModel.ConnectionKey))
            {
                var systemSettingDal = new SystemSettingsDal(loyaltyDBConnectionString);
                return systemSettingDal.GetSettingByName(ReportCommandJsonModel.ConnectionKey);
            }
            else
            {
                return loyaltyDBConnectionString;
            }           
        }
        protected abstract void ExecuteCommandType(SqlCommand cmd);
        protected abstract object GetCommandResult(SqlCommand cmd);
    }
}
