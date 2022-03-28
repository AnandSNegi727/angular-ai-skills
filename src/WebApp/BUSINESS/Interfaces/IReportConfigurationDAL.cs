using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IReportConfigurationDAL
    {
        /// <summary>
        /// Gets the reports configuration details.
        /// </summary>
        /// <param name="reportType">Type of the report.</param>
        /// <returns></returns>
        List<ReportConfiguration> GetReportsConfigurationDetails(long reportType);

        /// <summary>
        /// Saves the report configurations details.
        /// </summary>
        /// <param name="_reportConfiguration">The report configuration.</param>
        /// <returns></returns>
        long SaveReportConfigurationsDetails(DataTable _reportConfiguration);

        /// <summary>
        /// Gets the report types.
        /// </summary>
        /// <returns></returns>
        DataSet GetReportTypes();
    }
}
