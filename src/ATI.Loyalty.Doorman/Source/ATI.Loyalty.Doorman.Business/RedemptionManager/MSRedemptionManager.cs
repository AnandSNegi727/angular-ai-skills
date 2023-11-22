using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.Doorman.Business.PlayerCompService;
using ATI.Loyalty.Common.Serializer;
using ATI.Loyalty.Doorman.Common.Constants;

namespace ATI.Loyalty.Doorman.Business.RedemptionManager
{
    public class MSRedemptionManager : RedemptionManager, IRedemptionManager
    {
        public MSRedemptionManager() : base()
        {

        }

        public RedeemResponse RedeemDoormanEntry(RedeemRequest redeemRequest, AdjustmentRequests adjustmentRequest, string corpProp)
        {
            RedeemResponse response = new RedeemResponse { Success = false };
            try
            {
                _logger.LogMessage(LogLevel.Info, "issuePlayerComp service called.", redeemRequest.PlayerId, redeemRequest.DoormanId);

                string compServiceURL = _config.GetConfigPropDetailValue(DoormanConstants.PlayerCompServiceURLConfigName, corpProp);
                //string compServiceURL = _config.GetConfigValue(DoormanConstants.PlayerCompServiceURLConfigName);

                if (!string.IsNullOrWhiteSpace(compServiceURL))
                {
                    using (PlayerCompService.PlayerCompServiceClient client = new PlayerCompService.PlayerCompServiceClient("BasicHttpBinding_PlayerCompService", compServiceURL))
                    {
                        if (_config.UserSecurityEnabled(corpProp))
                        {
                            client.ClientCredentials.UserName.UserName = _config.AuthUserName(corpProp);
                            client.ClientCredentials.UserName.Password = _config.AuthPassword(corpProp);
                        }

                        List<DoormanLocation> location = _config.GetDoormanDetail(redeemRequest.DoormanId);

                        issuePlayerCompReqest req = new issuePlayerCompReqest();
                        req.playerCompDetail = new c_issuePlayerCompPlayerCompDetail();

                        string revenueCenter = string.Empty;
                        decimal nonGamingCompPrice = 0;
                        if (location != null && location.Count > 0)
                        {
                            revenueCenter = location[0].RevenueCenter;
                            nonGamingCompPrice = location[0].NonGamingCompPrice;
                        }

                        // convert to S2S money
                        String logmsg = String.Format("compAmount: persons {0}; NG price {1}; S2SMoney: {2};", nonGamingCompPrice, redeemRequest.NumberofPeople, _config.S2SMoney);

                        long compAmount = (long)(nonGamingCompPrice * redeemRequest.NumberofPeople * _config.S2SMoney);

                        req.numberOfPeople = redeemRequest.NumberofPeople.ToString();
                        req.enteredBy = redeemRequest.ACSCID;
                        req.propertyId = UniversalPlayerIDConverter.GetPropertyId(redeemRequest.UniversalPlayerId);
                        req.transDateTime = DateTime.Now; // This may impact application in different time zone;
                        req.playerCompDetail.accountId = redeemRequest.IsUnCardedPlayer ? redeemRequest.AccountNumber : UniversalPlayerIDConverter.ConvertFromUniversalId(redeemRequest.UniversalPlayerId);
                        req.playerCompDetail.compLocId = revenueCenter;
                        req.playerCompDetail.compDesc = string.Format("{0} access granted.", redeemRequest.DoormanName);
                        req.playerCompDetail.compAmount = compAmount;
                        req.playerCompDetail.employeeId = redeemRequest.IsUnCardedPlayer ? redeemRequest.CompororId : _config.DoormanEmployeeID;

                        if (String.IsNullOrEmpty(redeemRequest.ReasonCode))
                            req.playerCompDetail.compPurposeId = _config.DoormanDefaultPurposeID;
                        else
                            req.playerCompDetail.compPurposeId = redeemRequest.ReasonCode;

                        logmsg = String.Format("Issuing comp: num {0}; enteredBy {1}; propId {2}; transTime {3}; acctId {4}; compLoc {5}; compDesc {6}; amt {7}; empId {8}; purpId {9}",
                                    req.numberOfPeople, req.enteredBy, req.propertyId, req.transDateTime, req.playerCompDetail.accountId,
                                    req.playerCompDetail.compLocId, req.playerCompDetail.compDesc, req.playerCompDetail.compAmount,
                                    req.playerCompDetail.employeeId, req.playerCompDetail.compPurposeId);
                        _logger.LogMessage(LogLevel.Info, logmsg, redeemRequest.PlayerId, redeemRequest.DoormanId);

                        ATISerializer<issuePlayerCompReqest> serializer = new ATISerializer<issuePlayerCompReqest>();
                        string reqString = serializer.Serialize(req);
                        _logger.LogMessage(LogLevel.Info, "Request XML: " + reqString, redeemRequest.PlayerId, redeemRequest.DoormanId);

                        c_playerCompAction compActionResponse = client.issuePlayerComp(req);

                        if (compActionResponse != null
                            && !string.IsNullOrWhiteSpace(compActionResponse.playerCompId)
                            && compActionResponse.playerCompId != "0")
                        {
                            _logger.LogMessage(LogLevel.Info, "CompAction response Success", redeemRequest.PlayerId, redeemRequest.DoormanId);
                            response.Success = Redeem(redeemRequest, adjustmentRequest, corpProp) > 0;

                            ATISerializer<c_playerCompAction> responseSerializer = new ATISerializer<c_playerCompAction>();
                            string resString = responseSerializer.Serialize(compActionResponse);
                            _logger.LogMessage(LogLevel.Info, "Response XML: " + resString, redeemRequest.PlayerId, redeemRequest.DoormanId);
                        }
                        else
                        {
                            _logger.LogMessage(LogLevel.Info, "CompAction response Failed", redeemRequest.PlayerId, redeemRequest.DoormanId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogMessage(LogLevel.Error, ex.Message, redeemRequest.PlayerId, redeemRequest.DoormanId);
            }

            return response;
        }

        public Int64? VoidDoormanEntry(AdjustmentRequests adjustmentRequest, string corpProp)
        {
            throw new NotImplementedException();
        }
    }
}
