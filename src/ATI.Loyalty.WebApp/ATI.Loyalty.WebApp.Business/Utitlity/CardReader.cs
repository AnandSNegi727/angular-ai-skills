using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using System;

namespace BUSINESS.Utitlity
{
    /// <summary>
    /// Enum card Track
    /// </summary>
    public enum CardTrack
    {
        Track1 = 1,
        Track2
    }

    /// <summary>
    /// Card Reader
    /// </summary>
    public static class CardReader
    {
        /// <summary>
        /// GetUniversal Player ID
        /// </summary>
        /// <param name="rawData">Data as Generated From by Card Swiping</param>
        /// <param name="readTrack">Track1 or Track2</param>
        /// <returns></returns>
        public static string GetUniversalPlayerID(string rawData, CardTrack readTrack, out bool IsParsed, out bool isCardSwipe)
        {
            string output = string.Empty;
            isCardSwipe=false;
            try
            {
                if (rawData.Length == 11 || rawData.Length == 9)
                {
                    output = rawData;
                }
                else
                {
                    string[] split = rawData.Split(';');
                    switch (readTrack.ToString())
                    {
                        case "Track1":
                            output = ParseTrack1(split[0].Substring(1, split[0].Length - 2));
                            break;
                        case "Track2":

                            CardReaderHelper cardReaderHelper = new CardReaderHelper();
                            UC_PL_Player player = cardReaderHelper.GetUniversalIdFromMagneticCardSwipeNumber(Convert.ToString(rawData));
                            output = player.UniversalPlayerID;
                            isCardSwipe = player.IsCardSwipe;
                            break;
                    }

                }
                IsParsed = true;
            }
            catch (Exception)
            {
                IsParsed = false;
            }
            return output;
        }

        /// <summary>
        /// Parse Track 1
        /// </summary>
        /// <param name="rawId"></param>
        /// <returns></returns>
        private static String ParseTrack1(String rawId)
        {
            try
            {
                String propCode = rawId.Substring(0, 2);
                String playerId = rawId.Substring(12, 9);
                long checkDigit = long.Parse(rawId.Substring(21, 1));

                if (VerifyCheck(playerId, checkDigit))
                    return propCode + playerId;
            }
            catch (Exception)
            {
            }
            return String.Empty;
        }

        /// <summary>
        /// Parse Track 2
        /// </summary>
        /// <param name="rawID"></param>
        /// <returns></returns>
        private static String ParseTrack2(String rawID)
        {
            try
            {
                char propDigit1 = (char)int.Parse(rawID.Substring(1, 2));
                char propDigit2 = (char)int.Parse(rawID.Substring(3, 2));

                String propertyCode = propDigit1.ToString() + propDigit2.ToString();

                String playerId = rawID.Substring(5, 9);
                long checkDigit = long.Parse(rawID.Substring(14, 1));

                if (VerifyCheck(playerId, checkDigit))
                    return propertyCode + playerId;
            }
            catch (Exception)
            {
            }
            return String.Empty;
        }

        /// <summary>
        /// Verify PlayerID from CheckSum
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="checkDigit"></param>
        /// <returns></returns>
        private static bool VerifyCheck(string playerId, long checkDigit)
        {
            int modval = 0;

            for (int i = 0; i < playerId.Length; i++)
            {
                int charVal = int.Parse(playerId[i].ToString()) * (2 - (i % 2));
                modval += charVal % 10;
                modval += charVal / 10;
            }

            return checkDigit == (10 - (modval % 10)) % 10;
        }
    }
}
