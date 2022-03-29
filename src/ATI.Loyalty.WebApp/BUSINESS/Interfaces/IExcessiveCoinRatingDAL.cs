using System;
using System.Collections.Generic;
using System.Data;
using Entity;

namespace BUSINESS.Interfaces
{
    public interface IExcessiveCoinRatingDAL
    {
        /// <summary>
        /// Gets all excessive coin.
        /// </summary>
        /// <param name="top">The top.</param>
        /// <param name="skip">The skip.</param>
        /// <returns></returns>
        List<UC_PL_RatingSlotGameException> GetAllExcessiveCoin(int top, int skip, string UniversalPlayerID, DateTime? StartDate, DateTime? EndDate, int? PropertyId = null, string MachineId = null, string Status = null);

        /// <summary>
        /// Gets all ignored exception rating.
        /// </summary>
        /// <param name="UniversalPlayerID"></param>
        /// <param name="StartDate"></param>
        /// <param name="EndDate"></param>
        /// <returns></returns>
        List<UC_PL_RatingSlotGameException> GetAllIgnoredExceptionRating(string UniversalPlayerID, DateTime? StartDate, DateTime? EndDate);

        /// <summary>
        /// Get All Exception Rating
        /// </summary>
        /// <param name="UniversalPlayerID"></param>
        /// <param name="StartDate"></param>
        /// <param name="EndDate"></param>
        /// <returns></returns>
        List<UC_PL_RatingSlotGameException> GetAllExceptionRating(string UniversalPlayerID, DateTime? StartDate, DateTime? EndDate);

        /// <summary>
        /// Bind Rating Exception Coin By Key
        /// </summary>
        /// <param name="RatingID"></param>
        /// <returns></returns>
        DataSet BindRatingExceptionCoinByKey(long RatingID);

        /// <summary>
        /// Update Exception Status
        /// </summary>
        /// <param name="RatingIDs"></param>
        /// <param name="Status"></param>
        /// <param name="Createdby"></param>
        /// <returns></returns>
        DataSet UpdateExceptionStatus(DataTable RatingIDs, string Status, string Createdby);
    }
}
