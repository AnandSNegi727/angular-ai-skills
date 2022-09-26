using ATI.Loyalty.Common.Shared;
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
    public class DataSetSQLCommandExecuter : DBCommandExecuter
    {
        public DataSetSQLCommandExecuter(ReportCommandJsonModel reportCommandJsonModel):base(reportCommandJsonModel)
        {

        }
        public DataSet DataSetResult { get; set; }
        protected override void ExecuteCommandType(SqlCommand cmd)
        {
            DataSetResult = new DataSet();
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
            sqlDataAdapter.Fill(DataSetResult);
        }
        protected override object GetCommandResult(SqlCommand cmd)
        {
            if (DataSetResult?.Tables?.Count > 0)
            {
                if (ReportCommandJsonModel?.NameColumn != null && ReportCommandJsonModel?.IsSortOrder != "0")
                {
                    DataTable dt = new DataTable();
                    dt = DataSetResult.Tables[0];
                    dt.DefaultView.Sort = $"{ReportCommandJsonModel.NameColumn} ASC";
                    DataSetResult.Tables.Clear();
                    DataSetResult.Tables.Add(dt.DefaultView.ToTable());
                }
            }
            return DataSetResult;
        }        
    }
    
}