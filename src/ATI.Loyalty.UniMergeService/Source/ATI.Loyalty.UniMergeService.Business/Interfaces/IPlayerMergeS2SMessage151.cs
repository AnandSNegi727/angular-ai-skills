namespace ATI.Loyalty.UniMergeService.Business.Interfaces
{
    public interface IPlayerMergeS2SMessage151
    {
        bool SendMergeToServiceBus(string survivorId, string victimPlayerId, long propId, string mergeAction, long survivorPlayerId);
    }
}
