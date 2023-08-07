using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Entity.BulkApi;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface IGroupDal
    {
        /// <summary>
        /// Gets the groups.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        List<GroupDetail> GetGroups(GroupDetail objEntity);

        /// <summary>
        /// Inserts the group.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        long InsertGroup(GroupDetail objEntity);

        /// <summary>
        /// Updates the group.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        long UpdateGroup(GroupDetail objEntity);

        /// <summary>
        /// Determines whether [is group already exists] [the specified name].
        /// </summary>
        /// <param name="Name">The name.</param>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        DataSet IsGroupAlreadyExists(string Name, long ID);

        /// <summary>
        /// Updates the group multiplier.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        long UpdateGroupMultiplier(GroupMultiplier objEntity);

        /// <summary>
        /// Gets the player identifier.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        long GetPlayerId(string universalPlayerId);

        /// <summary>
        /// Usps the player valid sel.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="UniversalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        PlayerValid usp_playerValid_sel(long? PlayerId, string UniversalPlayerId);

        // TODO : below methods will be moved to Backend API
        bool InsertBulkReference(Guid bulkId, int groupMasterId, short interfaceId, int userId);

        IEnumerable<BulkOperationResponse> GetBulkOperationDetails(int groupMasterId, int userId);
    }
}
