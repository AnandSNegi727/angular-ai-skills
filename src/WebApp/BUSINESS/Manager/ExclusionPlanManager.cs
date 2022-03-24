using BUSINESS.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Entity;

namespace BUSINESS.Manager
{
    public class ExclusionPlanManager
    {
        #region Add/Edit Exclusion Plan
        public DataSet GetTimePeriod(long? TimePeriodID = null, string TimePeriod = null, string TimePeriodName = null, string TimePeriodDesc = null, bool? Active = null, DateTime? CreatedDate = null, string CreatedBy = null, DateTime? UpdatedDate = null, string UpdatedBy = null)
        {
            DataSet dsTimePeriod = new DataSet();
            dsTimePeriod = ExclusionPlanDAL.GetTimePeriod(TimePeriodID, TimePeriod, TimePeriodName, TimePeriodDesc, Active, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy);
            return dsTimePeriod;
        }
        /// <summary>
        /// Gets the configuration property.
        /// </summary>
        /// <returns></returns>
        public DataSet GetConfigurationProperty()
        {
            DataSet dsProperty;
            DataTable tblFiltered = new DataTable();
            dsProperty = ExclusionPlanDAL.GetConfigurationProperty();

            if (dsProperty != null && dsProperty.Tables.Count > 0)
            {
                DataTable table = dsProperty.Tables[0];
                var filteredData = table.AsEnumerable().
                                   Where(row => row.Field<bool?>("ChildProperty") != true);
                if (filteredData.Any())
                {
                    tblFiltered = filteredData.CopyToDataTable();
                }
                
                dsProperty = new DataSet();
                dsProperty.Tables.Add(tblFiltered);
            }
            return dsProperty;
        }
        public DataSet GetStatusCodeByProperty(long propertyId)
        {
            DataSet dsStatusCode = new DataSet();
            dsStatusCode = ExclusionPlanDAL.GetStatusCodeByProperty(propertyId);
            return dsStatusCode;
        }
        public long AddUpdateExclusionPlan(ExclusionPlan objExclusionPlan)
        {
            long result = ExclusionPlanDAL.AddUpdateExclusionPlan(objExclusionPlan);
            return result;
        }

        public long AddUpdateExclusionProperty(long ExclusionPlanID, long PropertyId, long StatusCode, long dapID, bool isSave, string EncryptedPropertyKey = null, string EncryptedExclusionPlanID = null)
        {
            long result = ExclusionPlanDAL.AddUpdateExclusionProperty(ExclusionPlanID, PropertyId, StatusCode, dapID, isSave, EncryptedPropertyKey, EncryptedExclusionPlanID);
            return result;
        }
        #endregion

        #region Exclusion Plan Details
        public List<ExclusionPlan> GetExclusionPlanDetails(bool? Active)
        {
            List<ExclusionPlan> dsExclusionPlan = new List<ExclusionPlan>();
            dsExclusionPlan = ExclusionPlanDAL.GetExclusionPlanDetails(Active);
            return dsExclusionPlan;
        }
        public DataSet GetPropertyDetails(long exclusionPlanId)
        {
            DataSet dsPropertyDetail = new DataSet();
            dsPropertyDetail = ExclusionPlanDAL.GetPropertyDetails(exclusionPlanId);
            return dsPropertyDetail;
        }

        /// <summary>
        /// Deletes the exclusion plan.
        /// </summary>
        /// <param name="ExclusionPlanID">The exclusion plan identifier.</param>
        /// <returns></returns>
        public long DeleteExclusionPlan(long ExclusionPlanID)
        {
            return ExclusionPlanDAL.DeleteExclusionPlan(ExclusionPlanID);
        }
        /// <summary>
        /// Determines whether [is patrons assigned in exclusion plan] [the specified decrypt exclusion plan identifier].
        /// </summary>
        /// <param name="DecryptExclusionPlanID">The decrypt exclusion plan identifier.</param>
        /// <returns></returns>
        public long IsPatronsAssignedInExclusionPlan(string DecryptExclusionPlanID)
        {
            return ExclusionPlanDAL.IsPatronsAssignedInExclusionPlan(DecryptExclusionPlanID);
        }


        public void DeleteExclusionProperty(long ExclusionPlanId, long PropertyId)
        {
            ExclusionPlanDAL.DeleteExclusionProperty(ExclusionPlanId, PropertyId);
        }
        public bool UpdateExclusionSortOrder(long moveTo, long moveFrom, bool moveUp)
        {
            return ExclusionPlanDAL.UpdateExclusionSortOrder(moveTo, moveFrom, moveUp);
        }
        #endregion
    }
}
