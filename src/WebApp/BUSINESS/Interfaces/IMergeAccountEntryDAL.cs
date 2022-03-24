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
    public interface IMergeAccountEntryDAL
    {
        /// <summary>
        /// Gets the merge player information.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        long GetMergePlayerInfo(string PlayerID);
        /// <summary>
        /// Gets the merge session information.
        /// </summary>
        /// <param name="UserID">The user identifier.</param>
        /// <returns></returns>
        DataSet GetMergeSessionInfo(string UserID);
        /// <summary>
        /// Gets the merge session information.
        /// </summary>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="VictimUID">The victim uid.</param>
        /// <param name="SurvivorUID">The survivor uid.</param>
        /// <returns></returns>
        DataSet GetMergeSessionInfo(string UserID, string VictimUID, string SurvivorUID);
        /// <summary>
        /// Gets the playe univers identifier merge information.
        /// </summary>
        /// <param name="ln_PlayerId">The ln player identifier.</param>
        /// <returns></returns>
        string GetPlayeUniversID_MergeInfo(long ln_PlayerId);
        /// <summary>
        /// Mergers the player prperty validate.
        /// </summary>
        /// <param name="victim">The victim.</param>
        /// <param name="survivor">The survivor.</param>
        /// <param name="PropertyList">The property list.</param>
        /// <returns></returns>
        bool MergerPlayerPrpertyValidate(long victim, long survivor, string PropertyList);

    }
}
