using Entity;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface ITourManager
    {
        /// <summary>
        /// Validates players and adds valid players to tour.
        /// </summary>
        /// <param name="universalIDList"></param>
        /// <param name="playerDetailsList"></param>
        /// <param name="failedPlayers"></param>
        /// <param name="successValidationCode"></param>
        /// <param name="dapOverridePermission"></param>
        /// <param name="loginName"></param>
        /// <param name="tourId"></param>
        void ValidateAndAssociatePlayersToTour(List<string> universalIDList, List<TourPlayerDetails> playerDetailsList, Dictionary<string, List<string>> failedPlayers, string successValidationCode, bool dapOverridePermission, string loginName, long tourId, long propertyId);

        /// <summary>
        /// Gets the active offer master.
        /// </summary>
        /// <returns></returns>
        List<MasterOffer> GetActiveOfferMaster();
    }
}
