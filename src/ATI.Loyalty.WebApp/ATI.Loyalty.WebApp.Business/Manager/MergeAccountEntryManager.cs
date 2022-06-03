using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class MergeAccountEntryManager
    {
        #region private variables
        /// <summary>
        /// The merge account entry dal
        /// </summary>
        private readonly IMergeAccountEntryDAL _mergeAccountEntryDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MergeAccountEntryManager" /> class.
        /// </summary>
        public MergeAccountEntryManager()
        {
            _mergeAccountEntryDAL = new MergeAccountEntryDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MergeAccountEntryManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public MergeAccountEntryManager(IMergeAccountEntryDAL _dbop)
        {
            _mergeAccountEntryDAL = _dbop;
        }
        #endregion
        /// <summary>
        /// Gets the merge player information.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public long GetMergePlayerInfo(string PlayerID)
        {
            return _mergeAccountEntryDAL.GetMergePlayerInfo(PlayerID);
        }


        /// <summary>
        /// Gets the merge session information.
        /// </summary>
        /// <param name="UserID">The user identifier.</param>
        /// <returns></returns>
        public DataSet GetMergeSessionInfo(string UserID)
        {
            return _mergeAccountEntryDAL.GetMergeSessionInfo(UserID);
        }


        /// <summary>
        /// Gets the merge session information.
        /// </summary>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="VictimUID">The victim uid.</param>
        /// <param name="SurvivorUID">The survivor uid.</param>
        /// <returns></returns>
        public DataSet GetMergeSessionInfo(string UserID, string VictimUID, string SurvivorUID)
        {
            return _mergeAccountEntryDAL.GetMergeSessionInfo(UserID,VictimUID, SurvivorUID);
        }

        /// <summary>
        /// Gets the playe univers identifier merge information.
        /// </summary>
        /// <param name="ln_PlayerId">The ln player identifier.</param>
        /// <returns></returns>
        public string GetPlayeUniversID_MergeInfo(long ln_PlayerId)
        {
            return _mergeAccountEntryDAL.GetPlayeUniversID_MergeInfo(ln_PlayerId);
        }
        /// <summary>
        /// Mergers the player prperty validate.
        /// </summary>
        /// <param name="victim">The victim.</param>
        /// <param name="survivor">The survivor.</param>
        /// <param name="PropertyList">The property list.</param>
        /// <returns></returns>
        public Boolean MergerPlayerPrpertyValidate(long victim, long survivor, string PropertyList)
        {
            return _mergeAccountEntryDAL.MergerPlayerPrpertyValidate( victim,survivor,PropertyList);
        }
    }
}
