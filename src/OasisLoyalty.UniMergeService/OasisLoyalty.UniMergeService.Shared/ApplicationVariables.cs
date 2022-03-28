
using HA.HALo.Common.Business.System.Configuration.UniMerge;
using HA.HALo.Common.Shared;
using System.Collections.Generic;

namespace OasisLoyalty.UniMergeService.Shared
{
    public static class ApplicationVariables
    {
        public static long UserDefaultProperty { get; set; }
        public static int UserId { get; set; }
        public static UC_X_Config PushEnginePlayerModConfig { get; set; }
        public static UC_X_Config PushEnginePropertyModConfig { get; set; }
    }
}
