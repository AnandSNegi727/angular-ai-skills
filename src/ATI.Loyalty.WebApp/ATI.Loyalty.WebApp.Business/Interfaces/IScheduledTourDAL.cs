using Entity;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface IScheduledTourDAL
    {
        /// <summary>
        /// Gets the player details by tour identifier.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        List<TourPlayerDetails> GetPlayerDetailsByTourID(long tourID, string universalPlayerID);
        /// <summary>
        /// Marks the tour as arrived.
        /// </summary>
        /// <param name="tourId">The tour identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="restrictedPropertyId">The property identifier.</param>
        /// <param name="issuancePropertyId">The issuance property identifier.</param>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        bool MarkTourAsArrived(long tourId, string createdBy, long restrictedPropertyId, long issuancePropertyId, long? playerID, bool dapOverride = false, bool IsPrivateOfferPermission = false, bool hasPrivateAwardPermission = false);

        /// <summary>
        /// Get player detail by UniversalPlayerID
        /// </summary>
        /// <param name="universalID"></param>
        /// <returns></returns>
        TourPlayerDetails GetPlayerDetailsByUniversalID(string universalID);

        /// <summary>
        /// Adds Player To Tour
        /// </summary>
        /// <param name="tourID"></param>
        /// <param name="playerID"></param>
        /// <param name="userName"></param>
        /// <param name="dapOverridePermission"></param>
        /// <returns></returns>
        string AddPlayerToTour(long tourID, long playerID, string userName, bool dapOverridePermission, long propertyId);

        /// <summary>
        /// Gets the active offer master.
        /// </summary>
        /// <returns></returns>
        List<MasterOffer> GetActiveOfferMaster();
    }
}
