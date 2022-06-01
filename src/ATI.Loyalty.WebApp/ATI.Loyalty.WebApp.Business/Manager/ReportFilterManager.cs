using BUSINESS.DAL;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Business;
using System;
using System.Collections.Generic;
using System.Data;

namespace BUSINESS.Manager
{
    public class ReportFilterManager
    {
        /// <summary>
        /// The property dal
        /// </summary>
        #region[Constants]
        private const string parameterName = "ParameterName";
        private const string datatype = "DataType";
        private const string AttributeName = "AttributeName";
        private const string AttributeValue = "AttributeValue";
        private const string TransactionType = "Transaction Type";
        private const string Buckets = "Buckets";
        private const string properties = "Property";
        private const string PropertyID = "PropertyID";
        private const string PropertyName = "PropertyName";
        private const string Id = "Id";
        private const string DisplayName = "DisplayName";
        private const string TransactionTypeID = "TransactionTypeID";
        private const string Name = "Name";
        private const string EndDate = "End Date";
        private const string ToDate = "To Date";
        private const string SQLCommand = "SQLCommand";
        private const string asc = "AttributeValue asc";
        private const string filter = "AttributeValue like '*Max*'";
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyManager" /> class.
        /// </summary>
        public ReportFilterManager()
        {
            // reportFilterDAL = new ReportFilterDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportFilterManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public ReportFilterManager(IReportFilterDAL objReportFilterDAL)
        {
            // reportFilterDAL = objReportFilterDAL;
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reportFilterID"></param>
        /// <returns></returns>
        public List<ReportFilter> GetReportFilterByReportID(long reportFilterID)
        {
            ReportFilterDAL objreportFilterDAL = new ReportFilterDAL();
            List<ReportFilter> reportFilters = new List<ReportFilter>();
            if (reportFilters.Count == 0)
            {
                try
                {
                    DataSet dscopy = new DataSet();
                    ReportFilterManager objReportFilterManager = new ReportFilterManager();
                    DataSet ds = objreportFilterDAL.GetReportFilterByReportID(reportFilterID);
                    dscopy = ds.Clone();

                    if (ds.Tables.Count > 0)
                    {
                        ds.Tables[0].DefaultView.Sort = asc;
                        DataTable dt = ds.Tables[0].DefaultView.ToTable();
                        DataRow[] rows;
                        rows = dt.Select(filter);
                        dscopy.Tables[0].Rows.Clear();
                        if (rows.Length > 0)
                        {
                            foreach (DataRow row in rows)
                            {
                                dscopy.Tables[0].Rows.Add(row.ItemArray);
                            }
                            foreach (DataRow row in rows)
                            {
                                dt.Rows.Remove(row);
                            }
                        }
                        ds.Tables[0].Rows.Clear();
                        foreach (DataRow row in dt.Rows)
                        {
                            ds.Tables[0].Rows.Add(row.ItemArray);
                        }
                        ds.Merge(dscopy);
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (ds.Tables[0].Rows[i][parameterName].ToString() != null)
                            {
                                string param = ds.Tables[0].Rows[i][parameterName].ToString();
                                var filters = reportFilters.Find(e => e.ParameterName.Equals(ds.Tables[0].Rows[i][parameterName].ToString()));
                                if (filters == null)
                                {
                                    filters = new ReportFilter();
                                    filters.ParameterName = ds.Tables[0].Rows[i][parameterName].ToString();
                                    filters.DataType = ds.Tables[0].Rows[i][datatype].ToString();
                                    filters.Command = ds.Tables[0].Rows[i][SQLCommand].ToString();
                                    filters.Attributes = new Dictionary<ReportAttribute, string>();
                                    reportFilters.Add(filters);
                                }

                                string attributename = ds.Tables[0].Rows[i][AttributeName].ToString();
                                if (attributename != "")
                                {
                                    ReportAttribute key = (ReportAttribute)Enum.Parse(typeof(ReportAttribute), attributename);
                                    filters.Attributes.Add(key, ds.Tables[0].Rows[i][AttributeValue].ToString());
                                }
                            }
                        }
                    }
                    reportFilters.RemoveAll(p => p.ParameterName.Contains(EndDate) || p.ParameterName.Contains("To"));
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("GetReportFilterByReportID", "ReportFilterManager", ex.ToString());
                }
            }
            return reportFilters;
        }



    }
    
}
   
      


