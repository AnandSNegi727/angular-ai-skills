using ATI.Loyalty.Lite.Entity;
using System.Collections.Generic;

namespace ATI.Loyalty.Lite.Client.Interfaces
{
    public interface IPlayerBusiness
    {
        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="universalId">The universal identifier.</param>
        /// <param name="lastName">The last name.</param>
        /// <param name="firstName">The first name.</param>
        /// <param name="middleInitialName">Initial name of the middle.</param>
        /// <param name="cityName">Name of the city.</param>
        /// <param name="dob">The dob.</param>
        /// <returns>PlayerInfo entity </returns>
        PlayerInfo GetPlayerInfo(string universalId, string lastName, string firstName, string middleInitialName, string cityName, string dob, string emailAddress, string phoneNumber, bool archived);

        /// <summary>
        /// Searches the player. 
        /// </summary>
        /// <param name="player">The player.</param>
        /// <returns></returns>
        List<PlayerSearch> SearchPlayer(PlayerInfo player);
    }
}
