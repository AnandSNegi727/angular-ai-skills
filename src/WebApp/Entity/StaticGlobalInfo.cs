using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HA.HALo.WebApp.Entity
{
    public static class StaticGlobalInfo
    {
        public static ConfigInfo objConfigInfo
        {
            get;
            set;
        }

        public static List<MenuDetailsInfo> objMenuDetailsInfo
        {
            get;
            set;
        }

    }
    public static class StaticGlobalValues
    {
        public const string _source = "Oasis Loyalty Web Application";
    }
}
