using System.Collections.Generic;
using ATI.Loyalty.Common.Authentication;
using System;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class SessionInfo
    {
        public string SessionId
        {
            get;
            set;
        }
        public string LoginName
        {
            get;
            set;
        }
        public string ADGroups
        {
            get;
            set;
        }
        public string ADGroupSites
        {
            get;
            set;
        }
        public string ADGroupName
        {
            get;
            set;
        }

      
        public StringBuilder LoginProperties
        {
            get;
            set;
        }

        // PUMA 12 change sep 18
        public bool GlobalPrivilege
        {
            get;
            set;
        }
        // PUMA 12 change sep 18
        public List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo
        {
            get;
            set;
        }
    }
}
