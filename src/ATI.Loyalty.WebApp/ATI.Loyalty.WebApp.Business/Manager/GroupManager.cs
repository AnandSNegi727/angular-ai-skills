using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Entity;
using System.Collections.Generic;
using System.Data;
using ATI.Loyalty.Common.Shared;
using System;
using ATI.Loyalty.WebApp.Entity.BulkApi;

namespace ATI.Loyalty.WebApp.Business
{
    public class GroupManager
    {
        #region Private Members
        /// <summary>
        /// The group permission dal
        /// </summary>
        private readonly IGroupDal _groupDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="GroupPermissionManager" /> class.
        /// </summary>
        public GroupManager()
        {
            _groupDAL = new GroupDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupPermissionManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public GroupManager(IGroupDal _dbop)
        {
            _groupDAL = _dbop;
        }
        #endregion

        #region Public Methods

        /// <summary>
        /// Get Group details
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public DataSet GetGroupdetails(GroupDetail objEntity)
        {
            return GroupDAL.GetGroupDetails(objEntity);
        }

        /// <summary>
        /// Insert Group Player
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="groupId"></param>
        /// <param name="createdBy"></param>
        /// <returns></returns>
        public long InsertGroupPlayer(long playerId, long groupId, string createdBy)
        {
            return GroupDAL.InsertGroupPlayer(playerId, groupId, createdBy);
        }

        /// <summary>
        /// Gets the groups.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public List<GroupDetail> GetGroups(GroupDetail objEntity)
        {
            return _groupDAL.GetGroups(objEntity);
        }

        /// <summary>
        /// Inserts the group.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long InsertGroup(GroupDetail objEntity)
        {
            return _groupDAL.InsertGroup(objEntity);
        }

        /// <summary>
        /// Updates the group.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long UpdateGroup(GroupDetail objEntity)
        {
            return _groupDAL.UpdateGroup(objEntity);
        }

        /// <summary>
        /// Determines whether [is group already exists] [the specified name].
        /// </summary>
        /// <param name="Name">The name.</param>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        public DataSet IsGroupAlreadyExists(string Name, long ID)
        {
            return _groupDAL.IsGroupAlreadyExists(Name, ID);
        }

        /// <summary>
        /// Updates the group multiplier.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long UpdateGroupMultiplier(GroupMultiplier objEntity)
        {
            return _groupDAL.UpdateGroupMultiplier(objEntity);
        }

        /// <summary>
        /// Gets the player identifier.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public long GetPlayerId(string universalPlayerId)
        {
            return _groupDAL.GetPlayerId(universalPlayerId);
        }

        /// <summary>
        /// Inserts the group player.
        /// </summary>
        /// <param name="lstPlayer">The LST player.</param>
        /// <param name="userID">The user identifier.</param>
        /// <returns></returns>
        public long InsertGroupPlayer(Dictionary<string, PlayerGroupUpload> lstPlayer, string userID)
        {
            return GroupDAL.InsertGroupPlayer(lstPlayer, userID);
        }

        /// <summary>
        /// Gets the player count.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long GetPlayerCount(GroupDetail objEntity)
        {
            return GroupDAL.GetPlayerCount(objEntity);
        }

        /// <summary>
        /// Determines whether [is player exists] [the specified object entity].
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns>
        ///   <c>true</c> if [is player exists] [the specified object entity]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerExists(PlayerGroup objEntity)
        {
            return GroupDAL.IsPlayerExists(objEntity);
        }

        /// <summary>
        /// Gets the player list status.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public PlayerGroup GetPlayerListStatus(PlayerGroup objEntity)
        {
            return GroupDAL.GetPlayerListStatus(objEntity);
        }

        /// <summary>
        /// Clears the list.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long ClearList(GroupDetail objEntity)
        {
            return GroupDAL.ClearList(objEntity);
        }

        /// <summary>
        /// Gets the group multiplier detail.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns></returns>
        public GroupMultiplier GetGroupMultiplierDetail(long groupId)
        {
            return GroupDAL.GetGroupMultiplierDetail(groupId);
        }
        /// <summary>
        /// Gets the player list by group.
        /// </summary>
        /// <param name="GroupID">The group identifier.</param>
        /// <returns></returns>
        public DataSet GetPlayerListByGroup(long GroupID)
        {
            return GroupDAL.GetPlayerListByGroup(GroupID);
        }

        /// <summary>
        /// Determines whether [is player valid] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="UniversalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public PlayerValid IsPlayerValid(long? PlayerId, string UniversalPlayerId)
        {
            return _groupDAL.usp_playerValid_sel(PlayerId, UniversalPlayerId);
        }
        #endregion


        public bool InsertBulkReference(Guid bulkId, int groupMasterId, short interfaceId, int userId)
        {
            return _groupDAL.InsertBulkReference(bulkId, groupMasterId, interfaceId, userId);
        }

        public IEnumerable<BulkOperationResponse> GetBulkOperationDetails(int groupMasterId, int userId)
        {
            return _groupDAL.GetBulkOperationDetails(groupMasterId, userId);
        }
    }
}
