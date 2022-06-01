using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class MergeAccountVerifcationManager
    {
        #region private variables

        /// <summary>
        /// The merge account verification dal
        /// </summary>
        private readonly IMergeAccountVerificationDAL _mergeAccountVerificationDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeAccountVerifcationManager" /> class.
        /// </summary>
        public MergeAccountVerifcationManager()
        {
            _mergeAccountVerificationDAL = new MergeAccountVerificationDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MergeAccountVerifcationManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public MergeAccountVerifcationManager(IMergeAccountVerificationDAL _dbop)
        {
            _mergeAccountVerificationDAL = _dbop;
        }
        #endregion

        #region  GetPlayerDetailsToMerge

        /// <summary>
        /// Gets the player details to merge.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetPlayerDetailsToMerge(long PlayerID)
        {
            return _mergeAccountVerificationDAL.GetPlayerDetailsToMerge(PlayerID);
        }

        #endregion

        #region CheckForMergeStatus
        /// <summary>
        /// Checks the merge status.
        /// </summary>
        /// <param name="VictimId">The victim identifier.</param>
        /// <param name="SurvivorId">The survivor identifier.</param>
        /// <returns></returns>
        public long CheckMergeStatus(long VictimId, long SurvivorId)
        {
            return _mergeAccountVerificationDAL.CheckMergeStatus(VictimId, SurvivorId);
        }
        #endregion

        #region InsertMergeSessionValues
        /// <summary>
        /// Inserts the merge session values.
        /// </summary>
        /// <param name="VictimId">The victim identifier.</param>
        /// <param name="SurvivorId">The survivor identifier.</param>
        /// <param name="strUserID">The string user identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public long InsertMergeSessionValues(long VictimId, long SurvivorId, string strUserID, long PropertyID)
        {
            return _mergeAccountVerificationDAL.InsertMergeSessionValues(VictimId, SurvivorId, strUserID, PropertyID);
        }
        #endregion
    }
}
