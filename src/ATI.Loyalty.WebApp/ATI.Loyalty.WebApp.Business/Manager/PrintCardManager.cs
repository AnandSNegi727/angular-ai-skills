using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.Interfaces;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class PrintCardManager
    {
        #region private variables
        /// <summary>
        /// The print card dal
        /// </summary>
        private readonly IPrintCardDAL _printCardDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="PrintCardManager" /> class.
        /// </summary>
        public PrintCardManager()
        {
            _printCardDAL = new PrintCardDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PrintCardManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public PrintCardManager(IPrintCardDAL _dbop)
        {
            _printCardDAL = _dbop;
        }
        #endregion

        /// <summary>
        /// Gets the printcard details.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetPrintcardDetails(long PlayerId)
        {
            return _printCardDAL.GetPrintcardDetails(PlayerId);
        }
        /// <summary>
        /// Gets the print template formate.
        /// </summary>
        /// <param name="lnFormId">The ln form identifier.</param>
        /// <returns></returns>
        public DataSet GetPrintTemplateFormate(long lnFormId)
        {
            return _printCardDAL.GetPrintTemplateFormate(lnFormId);
        }

        /// <summary>
        /// Gets the card suffix.
        /// </summary>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <returns></returns>
        public DataSet GetCardSuffix(long lnPlayerID)
        {
            return _printCardDAL.GetCardSuffix(lnPlayerID);
        }

        /// <summary>
        /// Inserts the print card details.
        /// </summary>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PrintCount">The print count.</param>
        /// <returns></returns>
        public int InsertPrintCardDetails(string CreatedBy, long PropertyId, long PlayerId, int PrintCount)
        {
            return _printCardDAL.InsertPrintCardDetails(CreatedBy, PropertyId, PlayerId, PrintCount);
        }
        /// <summary>
        /// Checks the player daily print limit.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <returns></returns>
        public int CheckPlayerDailyPrintLimit(long PlayerId, long PropertyId, bool IsReIssue)
        {
            return _printCardDAL.CheckPlayerDailyPrintLimit(PlayerId, PropertyId, IsReIssue);
        }

        /// <summary>
        /// Gets the system messages.
        /// </summary>
        /// <param name="MessageConfigID">The message configuration identifier.</param>
        /// <returns></returns>
        public string GetSystemMessages(long MessageConfigID)
        {
            return _printCardDAL.GetSystemMessages(MessageConfigID);
        }

        /// <summary>
        /// Prints the card count.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public int PrintCardCount(long PlayerID)
        {
            return _printCardDAL.PrintCardCount(PlayerID);
        }

        /// <summary>
        /// Gets the card track data.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="isReissue">if set to <c>true</c> [is reissue].</param>
        /// <returns></returns>
        public DataSet GetCardTrackData(long propertyId, long playerId, bool isReissue = false)
        {
            return _printCardDAL.GetCardTrackData(propertyId, playerId, isReissue);
        }
    }
}
