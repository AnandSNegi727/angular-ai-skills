using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using HA.Mohegan.Data;
using HA.Mohegan.Common.Entity;
using HA.Mohegan.LoungeService.PlayerCompService;

namespace HA.Mohegan.LoungeService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "LoungeService" in code, svc and config file together.
    public class LoungeService : ILoungeService
    {
        public ApplicationData GetApplicationData()
        {
            return MoheganData.GetApplicationData();
        }

        public bool IsRegisteredClient()
        {
            return true;
        }

        public LoginResponse Login(string UserName, string Password, string Domain, long LocationID)
        {
            LoginResponse response = new LoginResponse { Success = false };
            try
            {
                response = MoheganData.Login(UserName, Password, Domain, LocationID);

                if (response != null && response.Success)
                {
                    int empID = 12345;
                    string aCSCID = string.Empty;

                    using (ActivityService.ActivityClient client = new ActivityService.ActivityClient())
                    {
                        aCSCID = client.getAcscEnteredBy("G1", empID);
                    }

                    response.ACSCID = aCSCID;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                MoheganData.LogMessage(LogLevel.Error, ex.Message, null, LocationID);
            }

            return response;
        }

        public PlayerInfoResponse GetPlayerInfo(string universalPlayerID, long loungeID)
        {
            return MoheganData.GetPlayerInfo(universalPlayerID, loungeID);
        }

        public RedeemResponse RedeemLoungeEntry(RedeemRequest redeemRequest)
        {
            RedeemResponse response = new RedeemResponse { Success = false };
            try
            {
                MoheganData.LogMessage(LogLevel.Info, "issuePlayerComp service called.", redeemRequest.PlayerID, redeemRequest.LoungeId);

                using (PlayerCompService.PlayerCompServiceClient client = new PlayerCompService.PlayerCompServiceClient())
                {
                    List<LoungeLocation> location = MoheganData.GetLoungeDetail(redeemRequest.LoungeId);

                    issuePlayerCompReqest issuePlayerCompRequest = new issuePlayerCompReqest();
                    issuePlayerCompRequest.playerCompDetail = new c_issuePlayerCompPlayerCompDetail();

                    string revenueCenter = string.Empty;
                    decimal nonGamingCompPrice = 0;
                    if (location != null && location.Count > 0)
                    {
                        revenueCenter = location[0].RevenueCenter;
                        nonGamingCompPrice = location[0].NonGamingCompPrice;
                    }
                    long compAmount = (long)(nonGamingCompPrice * redeemRequest.NumberofPeople);

                    issuePlayerCompRequest.numberOfPeople = redeemRequest.NumberofPeople.ToString();
                    issuePlayerCompRequest.enteredBy = redeemRequest.ACSCID;
                    issuePlayerCompRequest.propertyId = "G1";
                    issuePlayerCompRequest.transDateTime = DateTime.Now; // This may impact application in different time zone;
                    issuePlayerCompRequest.playerCompDetail.accountId = redeemRequest.IsUnCardedPlayer ? redeemRequest.AccountNumber : redeemRequest.UniversalPlayerID;
                    issuePlayerCompRequest.playerCompDetail.compLocId = revenueCenter;
                    issuePlayerCompRequest.playerCompDetail.compDesc = string.Format("{0} access granted.", redeemRequest.LoungeName);
                    issuePlayerCompRequest.playerCompDetail.compAmount = compAmount;
                    issuePlayerCompRequest.playerCompDetail.employeeId = redeemRequest.IsUnCardedPlayer ? redeemRequest.CompororID : redeemRequest.ACSCID;
                    issuePlayerCompRequest.playerCompDetail.playerCompId = string.Empty;
                    issuePlayerCompRequest.playerCompDetail.compPurposeId = redeemRequest.ReasonCode.Trim();
                    c_playerCompAction compActionResponse = client.issuePlayerComp(issuePlayerCompRequest);

                    if (compActionResponse != null
                        && !string.IsNullOrWhiteSpace(compActionResponse.playerCompId)
                        && compActionResponse.playerCompId != "0")
                    {
                        MoheganData.LogMessage(LogLevel.Info, "CompAction response Success", redeemRequest.PlayerID, redeemRequest.LoungeId);
                        response = MoheganData.RedeemLoungeEntry(redeemRequest);
                    }
                    else
                    {
                        MoheganData.LogMessage(LogLevel.Info, "CompAction response Failed", redeemRequest.PlayerID, redeemRequest.LoungeId);
                    }
                }
            }
            catch (Exception ex)
            {
                MoheganData.LogMessage(LogLevel.Error, ex.Message, redeemRequest.PlayerID, redeemRequest.LoungeId);
            }

            return response;
        }
    }
}
