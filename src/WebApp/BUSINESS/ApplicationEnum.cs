using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS
{
    public static class ApplicationEnum
    {
        public enum ListFilter { Active, Inactive, All, Current, Past }
        public static T ParseEnum<T>(string value)
        {
            return (T)Enum.Parse(typeof(T), value, true);
        }
    }
}
