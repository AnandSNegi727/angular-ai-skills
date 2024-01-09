using System;
using System.Collections.Generic;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Enums;

namespace ATI.Loyalty.Doorman.Common.Interfaces
{
    public interface IConfig
    {
        string GetConfigValue(string configCode);
        string GetConfigDetailValue(string configCode);
        string GetConfigPropDetailValue(string configPropDetailCode, string corpProp);

        bool UserSecurityEnabled(string corpProp);
        String AuthUserName(string corpProp);
        String AuthPassword(string corpProp);
        bool SingleProperty { get; }
        bool NineDigitPlayerId { get; }
        String SinglePropertyCorpProp { get; }
        HostMode HostMode { get; }
        long S2SMoney { get; }
        String DoormanEmployeeID { get;  }
        String DoormanDefaultPurposeID { get; }
        List<Entity.DoormanLocation> GetDoormanDetail(long doormanId);
        ApplicationData GetApplicationData(string corpProp);
        OverrideInfo GetOVerrideType(long overrideTypeId);
    }
}
