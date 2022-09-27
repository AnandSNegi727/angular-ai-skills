using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.External.DataMagine.DataMagine;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Business.ReportFilterHelper;
using ATI.Loyalty.WebApp.Business.ReportFilterHelper.Base;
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