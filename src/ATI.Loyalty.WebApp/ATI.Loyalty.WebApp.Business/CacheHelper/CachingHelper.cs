using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business.BusinessCommon;
using System;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp.Business.CacheHelper
{
    public static class CachingHelper
    {
        private const string PlayerInfo = "PlayerInfo";

        public static void InvalidatePlayerInfoCache(List<string> cacheKeys, string routingKey = PlayerInfo)
        {
            if (cacheKeys != null && cacheKeys.Count > 0)
            {
                try
                {
                    APIHandler.RestApiAccess.InvalidateCache(cacheKeys, routingKey);
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteError($"Error while invalidating the player info cache for \n {string.Join(",", cacheKeys)},\n {ex}");
                }
            }
        }
    }
}
