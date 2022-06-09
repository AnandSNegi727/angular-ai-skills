using ATI.Loyalty.Common.Shared;
using System.Data;

namespace ATI.Loyalty.WebApp.Common
{
    public class ErrorLogHelper
    {

        /// <summary>
        /// function to log the errors occoured during offer assignment 
        /// </summary>
        /// <param name="dsResult"></param>
        public static void LogPlayerOfferInsertErrors(DataSet dsResult)
        {
            long playerId = 0;
            long campaignId = 0;
            bool isDuplicateOffer = false;
            bool isSameCampaignOffer = false;
            string offerName = string.Empty;
            foreach (DataRow row in dsResult.Tables[0].Rows)
            {
                playerId = (long)row["PlayerID"];
                campaignId = (long)row["CampaignID"];
                isDuplicateOffer = (bool)row["DuplicateOffer"];
                isSameCampaignOffer = (bool)row["CampaignOffer"];
                offerName = (string)row["OfferName"];
                if (isDuplicateOffer)
                {
                    LoggingManager.WriteInfo(string.Format("For playerid:{0} Offer '{1}' can not be assigned as the same offer already exists.;", playerId, offerName));
                }
                else if (isSameCampaignOffer)
                {
                    LoggingManager.WriteInfo(string.Format("For playerid:{0} Offer '{1}' can not be assigned as another offer of campaginId {2} already exists.;", playerId, offerName, campaignId));
                }
            }
        }
        /// <summary>
        /// function to log the erros occoured while removing the offers.
        /// </summary>
        /// <param name="dsResult"></param>
        public static void LogPlayerOfferRemovalErrors(DataSet dsResult)
        {
            long playerId = 0;
            string offerName = string.Empty;
            string status = string.Empty;
            bool isSameOfferSource = false;

            foreach (DataRow row in dsResult.Tables[0].Rows)
            {
                playerId = (long)row["PlayerID"];
                status = (string)row["status"];
                offerName = (string)row["OfferName"];
                isSameOfferSource = (int) row["OfferSource"] != 0;

                if (isSameOfferSource)
                    LoggingManager.WriteInfo(string.Format("For playerid:{0} Offer '{1}' can not be removed as the offer is already {2};", playerId, offerName, status));
                else
                    LoggingManager.WriteInfo(string.Format("For playerid:{0} Offer '{1}' can not be removed as the offer as it is not assigned from same source;", playerId, offerName, status));

            }
        }


    }
}