using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data
{
    [Serializable]
    public class UC_X_OverrideType
    {
        public long OverrideTypeId { set; get; }
        public string UpdatedBy { set; get; }
        public bool Active { set; get; }
        public string OverrideType { set; get; }
        public string OverrideTypeDesc { set; get; }
        public bool ShowPassword { set; get; }
        public bool RequirePassword { set; get; }
        public bool ShowReason { set; get; }
        public bool RequireReason { set; get; }
        public bool ShowComment { set; get; }
        public bool RequireComment { set; get; }
        public bool ShowPlayerPIN { set; get; }
        public bool RequirePlayerPIN { set; get; }
        public bool IsVisibleSecondaryUserAuthorization { get; set; }
        public bool IsActiveSecondaryUserAuthorization { get; set; }
    }
}
