using System;

namespace ATI.Loyalty.Lite.Entity
{
    public static class StaticGlobalInfo
    {
        public static class StaticGlobalValues
        {
            public const string _source = "ATI Loyalty Lite Application";
        }

        public static long? longornull(object obj)
        {
            if (obj == null) return null;
            else return Convert.ToInt64(obj);
        }
    }
}
