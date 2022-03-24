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
    public interface IMergeAccountInquiryDAL
    {
        /// <summary>
        /// Gets the inquiry status.
        /// </summary>
        /// <param name="_PropertyList">The property list.</param>
        /// <param name="_enquirySessionID">The enquiry session identifier.</param>
        /// <param name="_action">The action.</param>
        /// <returns></returns>
        DataSet GetInquiryStatus(string _PropertyList, long _enquirySessionID, string _action);
        /// <summary>
        /// Inserts the merge inquiry action.
        /// </summary>
        /// <param name="_MergeEnquirySessionID">The merge enquiry session identifier.</param>
        /// <param name="_PropertyID">The property identifier.</param>
        /// <param name="_Action">The action.</param>
        /// <param name="_status">The status.</param>
        /// <param name="_VictimPlayerID">The victim player identifier.</param>
        /// <param name="_VictimStatus">The victim status.</param>
        /// <param name="_SurvivorPlayerID">The survivor player identifier.</param>
        /// <param name="_SurvivorStatus">The survivor status.</param>
        void InsertMergeInquiryAction(long _MergeEnquirySessionID, long _PropertyID, char _Action, char _status, long _VictimPlayerID, char _VictimStatus, long _SurvivorPlayerID, char _SurvivorStatus);
        /// <summary>
        /// Executes the merge universe.
        /// </summary>
        /// <param name="_MergeEnquirySessionID">The merge enquiry session identifier.</param>
        /// <param name="_VictimPlayerID">The victim player identifier.</param>
        /// <param name="_SurvivorPlayerID">The survivor player identifier.</param>
        void executeMergeUniverse(long _MergeEnquirySessionID, long _VictimPlayerID, long _SurvivorPlayerID);
        /// <summary>
        /// Determines whether [is player merge victim] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player merge victim] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool IsPlayerMergeVictim(long PlayerID);

    }
}
