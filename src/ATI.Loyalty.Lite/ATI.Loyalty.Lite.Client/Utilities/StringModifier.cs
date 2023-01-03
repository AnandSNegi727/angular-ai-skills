using ATI.Loyalty.Lite.Client.Manager;
namespace ATI.Loyalty.Lite.Client.Utilities
{
    public class StringModifier
    {
        #region ADJUST UNIVERSAL PLAYERID LENGTH ***** TO ADJUST LENGTH LEADING ZERO SO THAT UNIVERSAL PLAYER ID LENGTH TO 11
        public static string AdjustUniversalPlayerIdLength(string strUnivPlayerId, out string externalPlayerID)
        {
            ClientManager clientmgr = new ClientManager();
            externalPlayerID = string.Empty;

            if (!string.IsNullOrEmpty(strUnivPlayerId))
            {
                if (ClientManager.IsEncoreSearch)
                    return clientmgr.GetUniversalPlayerByEncoreID(strUnivPlayerId);


                //AdjustUniversalPlayerIdLength
                if (strUnivPlayerId.Length < 9)
                {
                    strUnivPlayerId = strUnivPlayerId.PadLeft(9, '0');

                }
                else if (strUnivPlayerId.Length == 10)
                {
                    strUnivPlayerId = strUnivPlayerId.PadLeft(11, '0');

                }
                // Convert 11 Digit from 9
                if (ClientManager.IsAccountDigitConversion && strUnivPlayerId.Length == 9)
                {
                    externalPlayerID = strUnivPlayerId;
                    strUnivPlayerId = clientmgr.ConvertFromNineDigitPlayerID(strUnivPlayerId);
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
