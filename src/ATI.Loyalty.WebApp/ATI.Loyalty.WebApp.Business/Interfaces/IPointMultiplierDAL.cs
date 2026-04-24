using System;
using System.Collections.Generic;
using System.Data;
using Entity;


namespace BUSINESS.Interfaces
{
    /// <summary>
    /// IPointMultiplierDAL Interface
    /// </summary>
    public interface IPointMultiplierDAL
    {
        /// <summary>
        /// Gets the point multiplier by identifier.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        List<PointMultiplier> GetPointMultiplierById(PointMultiplier objEntity);
        /// <summary>
        /// Initiates the reprocess point multiplier.
        /// </summary>
        /// <param name="pointMultiplierID">The point multiplier identifier.</param>
        /// <param name="reprocessStartDateTime">The reprocess start date time.</param>
        /// <param name="reprocessEndDateTime">The reprocess end date time.</param>
        /// <param name="username">The username.</param>
        /// <param name="userPropertyID">The user property identifier.</param>
        /// <param name="interfaceID">InterfaceID</param>
        /// <returns></returns>
        (byte resultCode, DataSet dsTransaction) InitiateReprocessPointMultiplier(long pointMultiplierID, DateTimeOffset reprocessStartDateTime, DateTimeOffset reprocessEndDateTime, int userID, int userPropertyID, short interfaceID, bool dapOverride);
    }
}
