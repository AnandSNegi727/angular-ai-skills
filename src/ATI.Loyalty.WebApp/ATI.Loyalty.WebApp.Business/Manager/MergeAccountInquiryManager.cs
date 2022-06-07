using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class MergeAccountInquiryManager
    {
        #region Private variables
        /// <summary>
        /// The merge account inquiry dal
        /// </summary>
        private readonly IMergeAccountInquiryDAL _mergeAccountInquiryDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeAccountInquiryManager" /> class.
        /// </summary>
        public MergeAccountInquiryManager()
        {
            _mergeAccountInquiryDAL = new MergeAccountInquiryDAL();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeAccountInquiryManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public MergeAccountInquiryManager(IMergeAccountInquiryDAL _dbop)
        {
            _mergeAccountInquiryDAL = _dbop;
        }
        #endregion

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
        public void InsertMergeInquiryAction(long _MergeEnquirySessionID, long _PropertyID, char _Action, char _status, long _VictimPlayerID, char _VictimStatus, long _SurvivorPlayerID, char _SurvivorStatus)
        {
            _mergeAccountInquiryDAL.InsertMergeInquiryAction(_MergeEnquirySessionID, _PropertyID, _Action, _status, _VictimPlayerID, _VictimStatus, _SurvivorPlayerID, _SurvivorStatus);
        }
        /// <summary>
        /// Gets the inquiry status.
        /// </summary>
        /// <param name="_PropertyList">The property list.</param>
        /// <param name="_enquirySessionID">The enquiry session identifier.</param>
        /// <param name="_Action">The action.</param>
        /// <returns></returns>
        public DataSet GetInquiryStatus(string _PropertyList, long _enquirySessionID,string _Action)
        {
            return _mergeAccountInquiryDAL.GetInquiryStatus(_PropertyList, _enquirySessionID, _Action);
        }
        /// <summary>
        /// Executes the merge universe.
        /// </summary>
        /// <param name="_MergeEnquirySessionID">The merge enquiry session identifier.</param>
        /// <param name="_VictimPlayerID">The victim player identifier.</param>
        /// <param name="_SurvivorPlayerID">The survivor player identifier.</param>
        public void executeMergeUniverse(long _MergeEnquirySessionID, long _VictimPlayerID, long _SurvivorPlayerID)
        {
            _mergeAccountInquiryDAL.executeMergeUniverse(_MergeEnquirySessionID, _VictimPlayerID, _SurvivorPlayerID);
        }

        /// <summary>
        /// Determines whether [is player merge victim] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player merge victim] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerMergeVictim(long PlayerID)
        {
            return _mergeAccountInquiryDAL.IsPlayerMergeVictim(PlayerID);
        }
    }
}
