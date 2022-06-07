using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class DAPDeletedTableInfo
    {
        public long playerID
        {
            get;set;
        }
        public string UniversalplayerID
        {
            get;
            set;
        }
        public string PlayerName
        {
            get;
            set;
        }
        public long DeletedID
        {
            get;
            set;
        }
        public string DeletedName
        {
            get;
            set;
        }
        public DateTime  DeleteDate
        {
            get;
            set;
        }
        public string DeletedType
        {
            get;
            set;
        }
        public string comments
        {
            get;
            set;
        }

    }
}
