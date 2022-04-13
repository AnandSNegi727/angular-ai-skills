using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.Lounge.Common.Entity;
using HA.HALo.Lounge.Common.Interfaces;
using ATI.Loyalty.Common.Container;
using HA.HALo.Lounge.Common;
using HA.HALo.Lounge.Data;

namespace HA.HALo.Lounge.Business.RedemptionManager
{
    public abstract class RedemptionManager
    {
        protected ILogger _logger = null;
        protected IConfig _config = null;
        protected HALoLoungeDBDB db = new HALoLoungeDBDB();

        public RedemptionManager()
        {
            _logger = Unity.Resolve<ILogger>();
            _config = Unity.Resolve<IConfig>();
        }

        public virtual long Redeem(RedeemRequest redeemRequest, AdjustmentRequests adjustmentRequest)
        {
            _logger.LogMessage(LogLevel.Info, "Redeem Lounge Entry Called", redeemRequest.PlayerId, redeemRequest.LoungeId);

            long returnCode = 0;
            try
            {
                long? refID = 0;
                if (redeemRequest.ChargedGuest > 0)
                {
                    _logger.LogMessage(LogLevel.Trace, "Charged Guest - Lounge Redemption Called", redeemRequest.PlayerId, redeemRequest.LoungeId);
                    refID = db.usp_UC_PL_LoungeRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.LoungeId, (int)RedemptionType.Charged, redeemRequest.EntryAmount, redeemRequest.ChargedGuest, null, null, null, redeemRequest.ClientHostName, redeemRequest.IsOverride);
                    if (refID > 0)
                        _logger.LogMessage(LogLevel.Trace, "Charged Guest - Lounge Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.LoungeId);
                    else
                        returnCode = refID.Value;
                }

                if (returnCode == 0 && redeemRequest.CompedGuest > 0)
                {
                    if (redeemRequest.IsFreeEntry)
                    {
                        _logger.LogMessage(LogLevel.Trace, "Comped Guest, Free Entry -Lounge Redemption Called", redeemRequest.PlayerId, redeemRequest.LoungeId);
                        refID = db.usp_UC_PL_LoungeRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.LoungeId, (int)RedemptionType.FreeEntry, redeemRequest.EntryAmount, 1, null, null, refID, redeemRequest.ClientHostName, redeemRequest.IsOverride);
                        if (refID > 0)
                            _logger.LogMessage(LogLevel.Trace, "Comped Guest, Free Entry -Lounge Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.LoungeId);
                    }

                    if (redeemRequest.GamingComped > 0)
                    {
                        _logger.LogMessage(LogLevel.Trace, "Comped Guest, Gaming Comped - Lounge Redemption Called", redeemRequest.PlayerId, redeemRequest.LoungeId);
                        refID = db.usp_UC_PL_LoungeRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.LoungeId, (int)RedemptionType.GamingComp, redeemRequest.EntryAmount, redeemRequest.GamingComped, null, null, refID, redeemRequest.ClientHostName, redeemRequest.IsOverride);
                        if (refID > 0)
                            _logger.LogMessage(LogLevel.Trace, "Comped Guest, Gaming Comped - Lounge Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.LoungeId);
                    }

                    if (redeemRequest.NonGamingComped > 0)
                    {
                        _logger.LogMessage(LogLevel.Trace, "Comped Guest, Non Gaming Comped - Lounge Redemption Called", redeemRequest.PlayerId, redeemRequest.LoungeId);
                        refID = db.usp_UC_PL_LoungeRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.LoungeId, (int)RedemptionType.NonGamingComp, redeemRequest.EntryAmount, redeemRequest.NonGamingComped, redeemRequest.ReasonCodeId, redeemRequest.CompororId, refID, redeemRequest.ClientHostName, redeemRequest.IsOverride);
                        if (refID > 0)
                            _logger.LogMessage(LogLevel.Trace, "Comped Guest, Non Gaming Comped - Lounge Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.LoungeId);
                    }
                }

                _logger.LogMessage(LogLevel.Info, "Redeeem Lounge Entry Completed Successfully", redeemRequest.PlayerId, redeemRequest.LoungeId);
            }
            catch (Exception ex)
            {
                _logger.LogMessage(LogLevel.Error, ex.Message, redeemRequest.PlayerId, redeemRequest.LoungeId);
                returnCode = -1;
            }

            return returnCode;
        }
    }
}
