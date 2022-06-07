using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class MergeAccountManager
    {
        #region private variables
        /// <summary>
        /// The merge account dal
        /// </summary>
        private readonly IMergeAccountDAL _mergeAccountDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeAccountManager" /> class.
        /// </summary>
        public MergeAccountManager()
        {
            _mergeAccountDAL = new MergeAccountDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MergeAccountManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public MergeAccountManager(IMergeAccountDAL _dbop)
        {
            _mergeAccountDAL = _dbop;
        }
        #endregion

        /// <summary>
        /// Gets the properties to merge.
        /// </summary>
        /// <param name="l_VictimId">The l victim identifier.</param>
        /// <param name="l_SurvivorId">The l survivor identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertiesToMerge(long l_VictimId, long l_SurvivorId)
        {
            return _mergeAccountDAL.GetPropertyToMerge(l_VictimId, l_SurvivorId);
        }

        /// <summary>
        /// Inserts the merge action.
        /// </summary>
        /// <param name="_MergeEnquirySessionID">The merge enquiry session identifier.</param>
        /// <param name="_PropertyID">The property identifier.</param>
        /// <param name="_Action">The action.</param>
        /// <param name="_status">The status.</param>
        /// <param name="_VictimPlayerID">The victim player identifier.</param>
        /// <param name="_VictimStatus">The victim status.</param>
        /// <param name="_SurvivorPlayerID">The survivor player identifier.</param>
        /// <param name="_SurvivorStatus">The survivor status.</param>
        public void InsertMergeAction(long _MergeEnquirySessionID, long _PropertyID, char _Action, char _status, long _VictimPlayerID, char _VictimStatus,  long _SurvivorPlayerID, char _SurvivorStatus)
        {
            _mergeAccountDAL.InsertMergeAction(_MergeEnquirySessionID, _PropertyID, _Action, _status, _VictimPlayerID, _VictimStatus,  _SurvivorPlayerID, _SurvivorStatus);
        }
        /// <summary>
        /// Gets the merge status.
        /// </summary>
        /// <param name="_PropertyList">The property list.</param>
        /// <param name="_enquirySessionID">The enquiry session identifier.</param>
        /// <returns></returns>
        public DataSet GetMergeStatus(string _PropertyList, long _enquirySessionID)
        {
            return _mergeAccountDAL.GetMergeStatus(_PropertyList, _enquirySessionID);
        }
        /// <summary>
        /// Gets the universal property identifier.
        /// </summary>
        /// <returns></returns>
        public long GetUniversalPropertyId()
        {
            return _mergeAccountDAL.GetUniversalPropertyId();
        }
    }
}
