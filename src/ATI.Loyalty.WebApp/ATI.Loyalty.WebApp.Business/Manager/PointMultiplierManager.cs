using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using Entity;

namespace BUSINESS.Manager
{
    /// <summary>
    /// PointMultiplierManager Class
    /// </summary>
    public class PointMultiplierManager
    {

        #region Private Field
        private IPointMultiplierDAL _pointMultiplierDAL;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="PointMultiplierManager"/> class.
        /// </summary>
        public PointMultiplierManager()
        {
            this._pointMultiplierDAL = new PointMultiplierDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PointMultiplierManager"/> class.
        /// </summary>
        /// <param name="pointMultiplierDAL">The point multiplier dal.</param>
        public PointMultiplierManager(IPointMultiplierDAL pointMultiplierDAL)
        {
            this._pointMultiplierDAL = pointMultiplierDAL;
        }

        #endregion        
  

        /// <summary>
        /// Gets the point multiplier by identifier.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public List<PointMultiplier> GetPointMultiplierById(PointMultiplier obj)
        {
            return this._pointMultiplierDAL.GetPointMultiplierById(obj);
        }       

        /// <summary>
        /// Initiates the reprocess point multiplier.
        /// </summary>
        /// <param name="pointMultiplierID">The point multiplier identifier.</param>
        /// <param name="reprocessStartDateTime">The reprocess start date time.</param>
        /// <param name="reprocessEndDateTime">The reprocess end date time.</param>
        /// <param name="userID">The userID.</param>
        /// <param name="userPropertyID">The user property identifier.</param>
        /// <returns></returns>
        public byte InitiateReprocessPointMultiplier(long pointMultiplierID, DateTimeOffset reprocessStartDateTime, DateTimeOffset reprocessEndDateTime, int userID, int userPropertyID, bool dapOverride)
        {
            var (result, dsTransaction) = _pointMultiplierDAL.InitiateReprocessPointMultiplier(pointMultiplierID, reprocessStartDateTime, reprocessEndDateTime, userID, userPropertyID, (short)Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb, dapOverride);
            if (result == 2 && dsTransaction != null && dsTransaction.Tables.Count > 0)
            {
                PublishHelper publishHelper = new PublishHelper();
                publishHelper.FLX_PublishMessage(dsTransaction, userID, "REPROCESSED");
            }
            return result;
        }
    }
}
