using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;

namespace ATI.Loyalty.WebApp.Business
{
    public class AdministrationReportDAL
    {
        public static DataSet GetReport(string AdGroup, Int64 ReportType, string ReportName, bool? IsRestrictedPermission )
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Report_Get");
            db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, AdGroup);
            db.AddInParameter(dbCommand, "@ReportType", DbType.Int64, ReportType);
            db.AddInParameter(dbCommand, "@ReportName", DbType.String, ReportName);
            db.AddInParameter(dbCommand, "@IsRestricted", DbType.Boolean, IsRestrictedPermission);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public static DataSet GetProperty()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_Get");
            db.AddInParameter(dbCommand, "@Global", DbType.Boolean, true);
            //USP_UC_PL_PropPlay_Get
            //if (int_PlayerId != 0)
            //{
            //    db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, int_PlayerId);
            //}
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public static DataSet GetReportDescription(long ln_ReportID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Report_GetById");
            if (ln_ReportID != 0)
            {
                db.AddInParameter(dbCommand, "@ReportID", DbType.Int64, ln_ReportID);
            }
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }



        public static List<HReportParameter> GetReportParameterById(long ln_ReportID)
        {
            List<HReportParameter> reportParameterList = new List<HReportParameter>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ReportParameter_GetByReportId");
                db.AddInParameter(dbCommand, "@ReportID", DbType.Int64, ln_ReportID);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        HReportParameter rp = new HReportParameter();

                        rp.ReportId = Convert.ToInt64(reader["ReportID"] == DBNull.Value ? 0 : reader["ReportID"]);
                        rp.ReportCriteriaId = Convert.ToInt64(reader["ReportCriteriaID"] == DBNull.Value ? 0 : reader["ReportCriteriaID"]);
                        rp.Mandatory = Convert.ToBoolean(reader["Mandatory"] == DBNull.Value ? false : reader["Mandatory"]);
                        rp.NotRequired = Convert.ToBoolean(reader["NotRequired"] == DBNull.Value ? false : reader["NotRequired"]);

                        reportParameterList.Add(rp);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return reportParameterList;
        }

        public static DataSet GetReportType()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ReportType_GetAll");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public static DataTable GetCalendarYear()
        {
            DataTable dt = new DataTable();
            DataSet ds;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_RPT_CalendarYear_sel");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {                    
                    dt = ds.Tables[0];                 
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
    }

    public enum ReportCriteria
    {
        FromDate = 1,
        ToDate = 2,
        PlayerId = 3,
        PropertyId = 4,
        Region = 5,
        CoinIn = 6
    }

    public class HReportParameter 
    {
        public long ReportId { get; set; }
        public long ReportCriteriaId { get; set; }
        public bool Mandatory { get; set; }
        public bool NotRequired { get; set; }
    }
}