using Entity;
using ATI.Loyalty.Common.Shared.Constants.Global;
using System;
using System.Collections.Generic;
using System.Data;

namespace BUSINESS.Interfaces
{
    public interface IExclusionManagementDAL
    {
        /// <summary>
        /// Gets the restrictions.
        /// </summary>
        /// <returns></returns>
        List<Restriction> GetRestrictions();
        /// <summary>
        /// Gets all properties.
        /// </summary>
        /// <param name="global">The active.</param>
        /// <returns></returns>
        List<Property> GetAllProperties(bool? global = null);
        /// <summary>
        /// Gets all configurable exclusion.
        /// </summary>
        /// <param name="exclusionId">The exclusion identifier.</param>
        /// <param name="isIncludeRestrictedList">if set to <c>true</c> [is include restricted list].</param>
        /// <param name="active">The active.</param>
        /// <param name="adGroups">The ad groups.</param>
        /// <param name="patronId">The patron identifier.</param>
        /// <returns></returns>
        List<ExclusionPlan> GetAllConfigurableExclusion(long? exclusionId = null, bool isIncludeRestrictedList = false, bool? active = null, string adGroups = "", long patronId = 0);
        /// <summary>
        /// Saves the configurable exclusion.
        /// </summary>
        /// <param name="exclusionPlan">The exclusion plan.</param>
        /// <returns></returns>
        int SaveConfigurableExclusion(ExclusionPlan exclusionPlan);
        /// <summary>
        /// Assigns the exclusion to patron.
        /// </summary>
        /// <param name="exclusionPlan">The exclusion plan.</param>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="isEdit">if set to <c>true</c> [is edit].</param>
        /// <returns></returns>
        (long,string) AssignExclusionToPatron(ExclusionPlan exclusionPlan, long patronId, DateTime startDate, DateTime? endDate, bool isEdit);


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
        DataTable AssignExclusionToPatrons(DataTable patrons, ExclusionPlan exclusionPlan, DateTime startDate, DateTime? endDate, long overrideTypeId, string ipAddress, long? reasonId, bool isPasswordUsed, char operation);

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
        DataTable RemoveExclusionFromPatrons(DataTable patrons, ExclusionPlan exclusionPlan, long overrideTypeId, string ipAddress, long? reasonId, bool isPasswordUsed, string errorHeader, string errorMessage, char operation, DateTime endDateTime);

        /// <summary>
        /// Gets the patron exclusions.
        /// </summary>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="currentDate">The current date.</param>
        /// <param name="userGroup">The user group.</param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <returns></returns>
        List<ExclusionPlan> GetPatronExclusions(long patronId, DateTime currentDate, string userGroup, bool active = true);
        /// <summary>
        /// Gets the patron exclusion plans status
        /// </summary>
        /// <param name="PlayerId"></param>
        /// <returns></returns>
        List<PlayerExclusionFlagStatus> usp_UC_PL_StatusCodeFlag_Get(long PlayerId, DateTime currentDate);
    }
}
