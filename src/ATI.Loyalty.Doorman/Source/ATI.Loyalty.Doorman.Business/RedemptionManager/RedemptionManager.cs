using System;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.Doorman.Data.DAL;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.Doorman.Business.RedemptionManager
{
    public abstract class RedemptionManager
    {
        protected ILogger _logger = null;
        protected IConfig _config = null;
        protected IDoormanDAL db = null;

        public RedemptionManager()
        {
            _logger = ContainerUnity.Resolve<ILogger>();
            _config = ContainerUnity.Resolve<IConfig>();
            db = ContainerUnity.Resolve<IDoormanDAL>();
        }

        public virtual long Redeem(RedeemRequest redeemRequest, AdjustmentRequests adjustmentRequest, string corpProp)
        {
            _logger.LogMessage(LogLevel.Info, "Redeem Doorman Entry Called", redeemRequest.PlayerId, redeemRequest.DoormanId);

            long returnCode = 0;
            try
            {
                long? refID = 0;
                if (redeemRequest.ChargedGuest > 0)
                {
                    _logger.LogMessage(LogLevel.Trace, "Charged Guest - Doorman Redemption Called", redeemRequest.PlayerId, redeemRequest.DoormanId);
                    refID = db.usp_UC_PL_DoormanRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.DoormanId, (int)RedemptionType.Charged, redeemRequest.EntryAmount, redeemRequest.ChargedGuest, null, null, null, redeemRequest.ClientHostName, redeemRequest.IsOverride);
                    if (refID > 0)
                        _logger.LogMessage(LogLevel.Trace, "Charged Guest - Doorman Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.DoormanId);
                    else
                        returnCode = refID.Value;
                }

                if (returnCode == 0 && redeemRequest.CompedGuest > 0)
                {
                    if (redeemRequest.IsFreeEntry)
                    {
                        _logger.LogMessage(LogLevel.Trace, "Comped Guest, Free Entry -Doorman Redemption Called", redeemRequest.PlayerId, redeemRequest.DoormanId);
                        refID = db.usp_UC_PL_DoormanRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.DoormanId, (int)RedemptionType.FreeEntry, redeemRequest.EntryAmount, 1, null, null, refID, redeemRequest.ClientHostName, redeemRequest.IsOverride);
                        if (refID > 0)
                            _logger.LogMessage(LogLevel.Trace, "Comped Guest, Free Entry -Doorman Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.DoormanId);
                    }

                    if (redeemRequest.GamingComped > 0)
                    {
                        _logger.LogMessage(LogLevel.Trace, "Comped Guest, Gaming Comped - Doorman Redemption Called", redeemRequest.PlayerId, redeemRequest.DoormanId);
                        refID = db.usp_UC_PL_DoormanRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.DoormanId, (int)RedemptionType.GamingComp, redeemRequest.EntryAmount, redeemRequest.GamingComped, null, null, refID, redeemRequest.ClientHostName, redeemRequest.IsOverride);
                        if (refID > 0)
                            _logger.LogMessage(LogLevel.Trace, "Comped Guest, Gaming Comped - Doorman Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.DoormanId);
                    }

                    if (redeemRequest.NonGamingComped > 0)
                    {
                        _logger.LogMessage(LogLevel.Trace, "Comped Guest, Non Gaming Comped - Doorman Redemption Called", redeemRequest.PlayerId, redeemRequest.DoormanId);
                        refID = db.usp_UC_PL_DoormanRedemption_Insert(redeemRequest.PlayerId, redeemRequest.UserId, redeemRequest.DoormanId, (int)RedemptionType.NonGamingComp, redeemRequest.EntryAmount, redeemRequest.NonGamingComped, redeemRequest.ReasonCodeId, redeemRequest.CompororId, refID, redeemRequest.ClientHostName, redeemRequest.IsOverride);
                        if (refID > 0)
                            _logger.LogMessage(LogLevel.Trace, "Comped Guest, Non Gaming Comped - Doorman Redemption Call Completed Successfully", redeemRequest.PlayerId, redeemRequest.DoormanId);
                    }
                }

                _logger.LogMessage(LogLevel.Info, "Redeeem Doorman Entry Completed Successfully", redeemRequest.PlayerId, redeemRequest.DoormanId);
            }
            catch (Exception ex)
            {
                _logger.LogMessage(LogLevel.Error, ex.Message, redeemRequest.PlayerId, redeemRequest.DoormanId);
                returnCode = -1;
            }

            return returnCode;
        }
    }
}
