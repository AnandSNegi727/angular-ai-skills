using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.Lounge.Common.Interfaces;
using HA.HALo.Lounge.Common.Entity;
using HA.HALo.Lounge.Common;
using HA.HALo.Lounge.Data;
using HA.HALo.Lounge.Business.PlayerCompService;
using ATI.Loyalty.Common.Serializer;
using HA.HALo.Lounge.Common.Constants;

namespace HA.HALo.Lounge.Business.RedemptionManager
{
    public class MSRedemptionManager : RedemptionManager, IRedemptionManager
    {
        public MSRedemptionManager() : base()
        {

        }

        public RedeemResponse RedeemLoungeEntry(RedeemRequest redeemRequest, AdjustmentRequests adjustmentRequest)
        {
            RedeemResponse response = new RedeemResponse { Success = false };
            try
            {
                _logger.LogMessage(LogLevel.Info, "issuePlayerComp service called.", redeemRequest.PlayerId, redeemRequest.LoungeId);

                string compServiceURL = _config.GetConfigPropDetailValue(LoungeConstants.PlayerCompServiceURLConfigName);
                //string compServiceURL = _config.GetConfigValue(LoungeConstants.PlayerCompServiceURLConfigName);

                if (!string.IsNullOrWhiteSpace(compServiceURL))
                {
                    using (PlayerCompService.PlayerCompServiceClient client = new PlayerCompService.PlayerCompServiceClient("BasicHttpBinding_PlayerCompService", compServiceURL))
                    {
                        if (_config.UserSecurityEnabled())
                        {
                            client.ClientCredentials.UserName.UserName = _config.AuthUserName();
                            client.ClientCredentials.UserName.Password = _config.AuthPassword();
                        }

                        List<LoungeLocation> location = _config.GetLoungeDetail(redeemRequest.LoungeId);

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
                        req.playerCompDetail.compDesc = string.Format("{0} access granted.", redeemRequest.LoungeName);
                        req.playerCompDetail.compAmount = compAmount;
                        req.playerCompDetail.employeeId = redeemRequest.IsUnCardedPlayer ? redeemRequest.CompororId : _config.LoungeEmployeeID;

                        if (String.IsNullOrEmpty(redeemRequest.ReasonCode))
                            req.playerCompDetail.compPurposeId = _config.LoungeDefaultPurposeID;
                        else
                            req.playerCompDetail.compPurposeId = redeemRequest.ReasonCode;

                        logmsg = String.Format("Issuing comp: num {0}; enteredBy {1}; propId {2}; transTime {3}; acctId {4}; compLoc {5}; compDesc {6}; amt {7}; empId {8}; purpId {9}",
                                    req.numberOfPeople, req.enteredBy, req.propertyId, req.transDateTime, req.playerCompDetail.accountId,
                                    req.playerCompDetail.compLocId, req.playerCompDetail.compDesc, req.playerCompDetail.compAmount,
                                    req.playerCompDetail.employeeId, req.playerCompDetail.compPurposeId);
                        _logger.LogMessage(LogLevel.Info, logmsg, redeemRequest.PlayerId, redeemRequest.LoungeId);

                        ATISerializer<issuePlayerCompReqest> serializer = new ATISerializer<issuePlayerCompReqest>();
                        string reqString = serializer.Serialize(req);
                        _logger.LogMessage(LogLevel.Info, "Request XML: " + reqString, redeemRequest.PlayerId, redeemRequest.LoungeId);

                        c_playerCompAction compActionResponse = client.issuePlayerComp(req);

                        if (compActionResponse != null
                            && !string.IsNullOrWhiteSpace(compActionResponse.playerCompId)
                            && compActionResponse.playerCompId != "0")
                        {
                            _logger.LogMessage(LogLevel.Info, "CompAction response Success", redeemRequest.PlayerId, redeemRequest.LoungeId);
                            response.Success = Redeem(redeemRequest, adjustmentRequest) > 0;

                            ATISerializer<c_playerCompAction> responseSerializer = new ATISerializer<c_playerCompAction>();
                            string resString = responseSerializer.Serialize(compActionResponse);
                            _logger.LogMessage(LogLevel.Info, "Response XML: " + resString, redeemRequest.PlayerId, redeemRequest.LoungeId);
                        }
                        else
                        {
                            _logger.LogMessage(LogLevel.Info, "CompAction response Failed", redeemRequest.PlayerId, redeemRequest.LoungeId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogMessage(LogLevel.Error, ex.Message, redeemRequest.PlayerId, redeemRequest.LoungeId);
            }

            return response;
        }

        public Int64? VoidLoungeEntry(AdjustmentRequests adjustmentRequest)
        {
            throw new NotImplementedException();
        }
    }
}
