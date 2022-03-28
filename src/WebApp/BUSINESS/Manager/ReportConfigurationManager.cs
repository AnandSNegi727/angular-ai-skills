using BUSINESS.DAL;
using BUSINESS.Interfaces;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Manager
{
    /// <summary>
    /// 
    /// </summary>
    public class ReportConfigurationManager
    {
        #region Private Variables
        /// <summary>
        /// The configuration property dal
        /// </summary>
        private readonly IReportConfigurationDAL _reportConfigurationDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationPropertyManager" /> class.
        /// </summary>
        public ReportConfigurationManager()
        {
            _reportConfigurationDAL = new ReportConfigurationDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationPropertyManager" /> class.
        /// </summary>
        /// <param name="dbop">The dbop.</param>
        public ReportConfigurationManager(IReportConfigurationDAL dbop)
        {
            _reportConfigurationDAL = dbop;
        }
        #endregion

        #region Report Configuration Manager Methods

        /// <summary>
        /// Gets the reports configuration details.
        /// </summary>
        /// <param name="reportType">Type of the report.</param>
        /// <returns></returns>
        public List<ReportConfiguration> GetReportsConfigurationDetails(long reportType)
        {
            return _reportConfigurationDAL.GetReportsConfigurationDetails(reportType);
        }

        /// <summary>
        /// Saves the report configurations details.
        /// </summary>
        /// <param name="reportConfiguration">The report configuration.</param>
        /// <returns></returns>
        public long SaveReportConfigurationsDetails(DataTable reportConfiguration)
        {
            return _reportConfigurationDAL.SaveReportConfigurationsDetails(reportConfiguration);
        }

        /// <summary>
        /// Gets the report types.
        /// </summary>
        /// <returns></returns>
        public DataSet GetReportTypes()
        {
            return _reportConfigurationDAL.GetReportTypes();
        }
        #endregion

    }
}
