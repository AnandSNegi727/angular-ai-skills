using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Entity;

namespace ATI.Loyalty.Doorman.Client.Utility
{
   public class StringModifier
    {
        #region ADJUST UNIVERSAL PLAYERID LENGTH ***** TO ADJUST LENGTH LEADING ZERO SO THAT UNIVERSAL PLAYER ID LENGTH TO 11
        public static string AdjustUniversalPlayerIdLength(string strUnivPlayerId)
        {
            string retString = strUnivPlayerId;
            string LeftPart = string.Empty;
            string RightPart = string.Empty;
            if (!string.IsNullOrEmpty(strUnivPlayerId))
            {
                //if (strUnivPlayerId.Trim().Length < 10)
                //{
                //    LeftPart = StaticGlobalInfo.objConfigInfo.CorpProp;
                //    RightPart = strUnivPlayerId.Trim();
                //}
                //else
                //{
                    LeftPart = strUnivPlayerId.Trim().Substring(0, 2);
                    RightPart = strUnivPlayerId.Trim().Substring(2);
                //}
                if (RightPart.Length < 9)
                {
                    RightPart = RightPart.PadLeft(9, '0');

                }
                else if (RightPart.Length > 9)
                {
                    RightPart = RightPart.Substring(RightPart.Length - 9);
                }
                retString = LeftPart + RightPart;
            }
            return retString;
        }
        #endregion
    }
}
