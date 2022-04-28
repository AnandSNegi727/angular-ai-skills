using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace BUSINESS.DAL
{
    public class ReportFilterDAL : IReportFilterDAL
    {
        /// <summary>
        /// Gets all property.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <returns></returns>
        public DataSet GetReportFilterByReportID(long reportID)
        {
            DataSet dsReportFilter = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_ReportFilters_sel");
            if (reportID != 0)
            {
                db.AddInParameter(dbCommand, "@ReportID", DbType.Int64, reportID);
            }
            try
            {
                dsReportFilter = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetReportFilter", "ReportFilterDAL", ex.ToString());
            }

            return dsReportFilter;
        }

       
    }
}
