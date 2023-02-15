using ATI.Loyalty.WebApp.Business.ReportFilterHelper.Base;
using System;
using System.Data.SqlClient;

namespace BUSINESS.ReportFilterHelper
{
    public class NonQuerySQLCommandExecuter : DBCommandExecuter
    {
        public NonQuerySQLCommandExecuter(ReportCommandJsonModel reportCommandJsonModel) :base(reportCommandJsonModel)
        {

        }
        protected override object ExecuteCommand(SqlCommand cmd)
        {
            cmd.ExecuteNonQuery();
            return cmd.Parameters[ReportCommandJson.OutResultName].Value;
        }
        protected override object FormatResult(Object result)
        {
            return result;
        }             
    }
}