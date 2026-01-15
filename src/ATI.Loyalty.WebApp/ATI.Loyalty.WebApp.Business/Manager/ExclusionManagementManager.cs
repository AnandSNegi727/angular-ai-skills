using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using Entity;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.Manager
{
    public class ExclusionManagementManager
    {
        #region Variable Declaration
        readonly IExclusionManagementDAL _exclusionDal;
        readonly IExclusionManager _exclusionManager;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ExclusionManagementManager"/> class.
        /// </summary>
        public ExclusionManagementManager()
        {
            _exclusionDal = new ExclusionManagementDAL();
            _exclusionManager = new ExclusionManager(GlobalConstants.PennDB);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExclusionManagementManager"/> class.
        /// </summary>
        /// <param name="exclusionDal">The exclusion dal.</param>
        public ExclusionManagementManager(IExclusionManagementDAL exclusionDal, IExclusionManager exclusionManager)
        {
            _exclusionDal = exclusionDal;
            _exclusionManager = exclusionManager;
        }
        #endregion

        #region GetDAP plan details
        public DataSet GetAllExclusionPlan(String propertyIds)
        {
            return ExclusionManagementDAL.GetAllExclusionPlan(propertyIds);

        }

        public DataSet GetAllExclusionPlanByExclusionId(long? exclusionPlanID)
        {
            return ExclusionManagementDAL.GetAllExclusionPlanByExclusionId(exclusionPlanID);

        }
        #endregion

        #region Configurable Exclusion
        /// <summary>
        /// Gets the restrictions.
        /// </summary>
        /// <returns></returns>
        public List<Restriction> GetRestrictions()
        {
            return _exclusionDal.GetRestrictions();
        }

        /// <summary>
        /// Gets all properties.
        /// </summary>
        /// <param name="global">The active.</param>
        /// <returns></returns>
        public List<Entity.Property> GetAllProperties(bool? global = null)
        {
            return _exclusionDal.GetAllProperties(global);
        }

        /// <summary>
        /// Gets all configurable exclusion.
        /// </summary>
        /// <param name="exclusionId">The exclusion identifier.</param>
        /// <param name="isIncludeRestrictedList">if set to <c>true</c> [is include restricted list].</param>
        /// <param name="active">The active.</param>
        /// <param name="adroups">The adroups.</param>
        /// <param name="patronId">The patron identifier.</param>
        /// <returns></returns>
        public List<ExclusionPlan> GetAllConfigurableExclusion(long? exclusionId = null, bool isIncludeRestrictedList = false, bool? active = null, string adroups = "", long patronId = 0)
        {
            var plans = _exclusionDal.GetAllConfigurableExclusion(exclusionId, isIncludeRestrictedList, active, adroups, patronId);
            plans.ForEach(x =>
            {
                var configuredName = _exclusionManager.GetConfiguredExclusionPlanName(x.ExclusionPlanName);
                if (!string.IsNullOrWhiteSpace(configuredName))
                {
                    x.ExclusionPlanName = configuredName;
                }
            });

            return plans;
        }

        /// <summary>
        /// Saves the configurable exclusion.
        /// </summary>
        /// <param name="exclusionPlan">The exclusion plan.</param>
        /// <returns></returns>
        public int SaveConfigurableExclusion(ExclusionPlan exclusionPlan)
        {
            return _exclusionDal.SaveConfigurableExclusion(exclusionPlan);
        }

        /// <summary>
        /// Assigns the exclusion to patron.
        /// </summary>
        /// <param name="exclusionPlan">The exclusion plan.</param>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="isEdit">if set to <c>true</c> [is edit].</param>
        /// <returns></returns>
        public (long,string) AssignExclusionToPatron(ExclusionPlan exclusionPlan, long patronId, DateTime startDate, DateTime? endDate, bool isEdit)
        {
            return _exclusionDal.AssignExclusionToPatron(exclusionPlan, patronId, startDate, endDate, isEdit);
        }

        /// <summary>
        /// Assigns the exclusion to patrons.
        /// </summary>
        /// <param name="patrons">The patrons.</param>
        /// <param name="exclusionPlan">The exclusion plan.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="reasonId">The reason identifier.</param>
        /// <param name="isPasswordUsed">if set to <c>true</c> [is password used].</param>
        /// <returns></returns>
        public DataTable AssignExclusionToPatrons(DataTable patrons, ExclusionPlan exclusionPlan, DateTime startDate, DateTime? endDate, long overrideTypeId, string ipAddress, long? reasonId, bool isPasswordUsed, char operation)
        {
            return _exclusionDal.AssignExclusionToPatrons(patrons, exclusionPlan, startDate, endDate, overrideTypeId, ipAddress, reasonId, isPasswordUsed, operation);
        }

        /// <summary>
        /// Removes the configured exclusion plan from patrons.
        /// </summary>
        /// <param name="patrons">The patrons.</param>
        /// <param name="exclusionPlan">The exclusion plan.</param>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="reasonId">The reason identifier.</param>
        /// <param name="isPasswordUsed">if set to <c>true</c> [is password used].</param>
        /// <returns></returns>
        public DataTable RemoveExclusionFromPatrons(DataTable patrons, ExclusionPlan exclusionPlan, long overrideTypeId, string ipAddress, long? reasonId, bool isPasswordUsed, string errorHeader, string errorMessage, char operation, DateTime endDate)
        {
            return _exclusionDal.RemoveExclusionFromPatrons(patrons, exclusionPlan, overrideTypeId, ipAddress, reasonId, isPasswordUsed, errorHeader, errorMessage, operation, endDate);
        }

        /// <summary>
        /// Gets the patron exclusions.
        /// </summary>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="currentDate">The current date.</param>
        /// <param name="userGroup">The user group.</param>
        /// <param name="localZone">The local zone.</param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <returns></returns>
        public List<ExclusionPlan> GetPatronExclusions(long patronId, DateTime currentDate, string userGroup, TimeZoneInfo localZone, bool active = true)
        {
            var plans = _exclusionDal.GetPatronExclusions(patronId, currentDate, userGroup, active);
            plans.ForEach(x =>
            {
                var configuredName = _exclusionManager.GetConfiguredExclusionPlanName(x.ExclusionPlanName);
                if (!string.IsNullOrWhiteSpace(configuredName))
                {
                    x.ExclusionPlanName = configuredName;
                }
                if (localZone != null)
                {
                    x.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(x.TransactionDTO.UtcDateTime), localZone);
                }

                if (!string.IsNullOrWhiteSpace(x.ExcludedPropertyIds))
                {
                    ExclusionManagementManager _manager = new ExclusionManagementManager();
                    var properties = _manager.GetAllProperties(true);
                    List<string> propertyIds = x.ExcludedPropertyIds.Split(',').ToList();
                    var lstPropertyName = new List<string>();
                    foreach (var property in properties)
                    {
                        if (propertyIds.Any(y => y == property.PropertyId.ToString()))
                        {
                            lstPropertyName.Add(property.PropertyName);
                        }
                    }

                    x.ExcludedPropertyNames = string.Join(", ", lstPropertyName).ToString();
                }

            });

            return plans;

        }

        public List<PlayerExclusionFlagStatus> GetPatronExclusionsPlanStatus(long PlayerId, DateTime currentDate)
        {
            return _exclusionDal.usp_UC_PL_StatusCodeFlag_Get(PlayerId, currentDate);
        }
        #endregion
    }
}
