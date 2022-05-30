using System;
using System.Collections.Generic;
using HA.HALo.Lounge.Common.Entity;
using HA.HALo.Lounge.Common.Enums;

namespace HA.HALo.Lounge.Common.Interfaces
{
    public interface IConfig
    {
        string GetConfigValue(string configCode);
        string GetConfigDetailValue(string configCode);
        string GetConfigPropDetailValue(string configPropDetailCode);

        bool UserSecurityEnabled();
        String AuthUserName();
        String AuthPassword();
        bool SingleProperty { get; }
        bool NineDigitPlayerId { get; }
        String SinglePropertyCorpProp { get; }
        HostMode HostMode { get; }
        long S2SMoney { get; }
        String LoungeEmployeeID { get;  }
        String LoungeDefaultPurposeID { get; }
        List<Entity.LoungeLocation> GetLoungeDetail(long loungeId);
        ApplicationData GetApplicationData();
        OverrideInfo GetOVerrideType(long overrideTypeId);
    }
}
