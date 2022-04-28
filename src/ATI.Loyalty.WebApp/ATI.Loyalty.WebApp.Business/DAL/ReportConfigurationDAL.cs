using BUSINESS.Interfaces;
using Entity;
using ATI.Loyalty.Common.Authentication;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace BUSINESS.DAL
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IReportConfigurationDAL" />
    public class ReportConfigurationDAL : IReportConfigurationDAL
    {
        #region Private variables
        private const string REPORT_CONFIGURATION_DAL = "ReportConfigurationDAL";
        #endregion

        #region Report Configuration Methods
        /// <summary>
        /// Gets the reports configuration details.
        /// </summary>
        /// <param name="reportType">Type of the report.</param>
        /// <returns></returns>
        public List<ReportConfiguration> GetReportsConfigurationDetails(long reportType)
        {
            List<ReportConfiguration> lstReportConfiguration = new List<ReportConfiguration>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Report_GetAll");

            try
            {
                db.AddInParameter(dbCommand, "@ReportType", DbType.Int64, reportType);

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstReportConfiguration = ReadReportsConfigurationDetails(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetReportsConfigurationDetails", REPORT_CONFIGURATION_DAL, ex.Message);
            }
            return lstReportConfiguration;
        }

        /// <summary>
        /// Saves the report configurations details.
        /// </summary>
        /// <param name="_reportConfiguration">The report configuration.</param>
        /// <returns></returns>
        public long SaveReportConfigurationsDetails(DataTable _reportConfiguration)
        {
            long retValue = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("dbo.usp_UpdateReportsStatus");

            try
            {
                if (_reportConfiguration != null)
                {
                    SqlParameter p = new SqlParameter("@tvpReportConfiguration", _reportConfiguration);
                    p.SqlDbType = SqlDbType.Structured;
                    dbCommand.Parameters.Add(p);
                }

                db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SaveReportConfigurationsDetails", REPORT_CONFIGURATION_DAL, ex.Message);
            }
            return retValue;
        }

        /// <summary>
        /// Gets the report types.
        /// </summary>
        /// <returns></returns>
        public DataSet GetReportTypes()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_ReportType_GetAll");

            try
            {
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetReportTypes", REPORT_CONFIGURATION_DAL, ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Reads the reports configuration details.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<ReportConfiguration> ReadReportsConfigurationDetails(IDataReader dataReader)
        {
            List<ReportConfiguration> lstReportConfigurationInfo = new List<ReportConfiguration>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        ReportConfiguration objReportConfiguration = new ReportConfiguration();
                        objReportConfiguration.ReportID = DataParser.GetSafeLong(dataReader, "ReportID", 0);
                        objReportConfiguration.ReportName = DataParser.GetSafeString(dataReader, "ReportName", string.Empty);
                        objReportConfiguration.ReportDescription = DataParser.GetSafeString(dataReader, "ReportDesc", string.Empty);
                        objReportConfiguration.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        lstReportConfigurationInfo.Add(objReportConfiguration);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadReportsConfigurationDetails", REPORT_CONFIGURATION_DAL, ex.Message);
            }
            return lstReportConfigurationInfo;
        }
        #endregion
    }
}
