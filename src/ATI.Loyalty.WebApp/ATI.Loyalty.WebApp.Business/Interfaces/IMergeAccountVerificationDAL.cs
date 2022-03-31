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
    public interface IMergeAccountVerificationDAL
    {
        /// <summary>
        /// Gets the player details to merge.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        DataSet GetPlayerDetailsToMerge(long PlayerId);

        /// <summary>
        /// Checks the merge status.
        /// </summary>
        /// <param name="VictimId">The victim identifier.</param>
        /// <param name="SurvivorId">The survivor identifier.</param>
        /// <returns></returns>
        long CheckMergeStatus(long VictimId, long SurvivorId);
        /// <summary>
        /// Inserts the merge session values.
        /// </summary>
        /// <param name="VictimId">The victim identifier.</param>
        /// <param name="SurvivorId">The survivor identifier.</param>
        /// <param name="strUserID">The string user identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        long InsertMergeSessionValues(long VictimId, long SurvivorId, string strUserID, long PropertyID);

    }
}
