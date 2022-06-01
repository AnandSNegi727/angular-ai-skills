using ATI.Loyalty.WebApp.Entity;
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
    }
}
