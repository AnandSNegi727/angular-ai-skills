using System;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp.Utitlity
{
    public class StringModifier
    {
        #region ADJUST UNIVERSAL PLAYERID LENGTH ***** TO ADJUST LENGTH LEADING ZERO SO THAT UNIVERSAL PLAYER ID LENGTH TO 11
        /// <summary>
        /// Adjusts the length of the Universal player identifier.
        /// </summary>
        /// <param name="strUnivPlayerId">The Universal player identifier.</param>
        /// <returns>Adjusted player Id</returns>
        public static string AdjustUniversalPlayerIdLength(string strUnivPlayerId, out string externalPlayerID)
        {
            externalPlayerID = string.Empty;

            long encoreID = 0;
            if (!string.IsNullOrEmpty(strUnivPlayerId))
            {

                if (StaticGlobalInfo.objConfigInfo.IsEncoreSearchEnabled && Int64.TryParse(strUnivPlayerId, out encoreID))
                    return Business.PlayerDAL.GetUniversalPlayerByEncoreID(strUnivPlayerId);

                //AdjustUniversalPlayerIdLength
                if (strUnivPlayerId.Length < 11)
                {
                    strUnivPlayerId = strUnivPlayerId.PadLeft(11, '0');

                }
                else if (strUnivPlayerId.Length == 10)
                {
                    strUnivPlayerId = strUnivPlayerId.PadLeft(11, '0');

                }
                // Convert 11 Digit from 9
                if (StaticGlobalInfo.objConfigInfo.IsAccountDigitConversion && strUnivPlayerId.Length == 9)
                {
                    externalPlayerID = strUnivPlayerId;
                    strUnivPlayerId = new PlayerManager().ConvertFromNineDigitPlayerID(strUnivPlayerId);
                }
            }
            return strUnivPlayerId;
        }

        public static string DisplayPlayerID(string strUniversalPlayerID, string strExternalID)
        {
            return string.IsNullOrEmpty(strExternalID) ? strUniversalPlayerID : strExternalID;
        }
        #endregion
    }
}
