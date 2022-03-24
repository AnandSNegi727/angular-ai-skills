using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPrintCardDAL
    {

        /// <summary>
        /// Gets the printcard details.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        DataSet GetPrintcardDetails(long PlayerId);
        /// <summary>
        /// Gets the print template formate.
        /// </summary>
        /// <param name="lnFormId">The ln form identifier.</param>
        /// <returns></returns>
        DataSet GetPrintTemplateFormate(long lnFormId);
        /// <summary>
        /// Gets the card suffix.
        /// </summary>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <returns></returns>
        DataSet GetCardSuffix(long lnPlayerID);
        /// <summary>
        /// Inserts the print card details.
        /// </summary>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PrintCount">The print count.</param>
        /// <returns></returns>
        int InsertPrintCardDetails(string CreatedBy, long PropertyId, long PlayerId, int PrintCount);
        /// <summary>
        /// Checks the player daily print limit.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <returns></returns>
        int CheckPlayerDailyPrintLimit(long PlayerId, long PropertyId, bool IsReIssue = false);
        /// <summary>
        /// Gets the system messages.
        /// </summary>
        /// <param name="MessageConfigID">The message configuration identifier.</param>
        /// <returns></returns>
        string GetSystemMessages(long MessageConfigID);

        /// <summary>
        /// Prints the card count.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        int PrintCardCount(long PlayerID);

        /// <summary>
        /// Gets the card track data.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="isReissue">if set to <c>true</c> [is reissue].</param>
        /// <returns></returns>
        DataSet GetCardTrackData(long propertyId, long playerId, bool isReissue = false);
    }
}
