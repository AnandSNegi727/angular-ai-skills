using System.Collections.Generic;
using ATI.Loyalty.WebApp.Entity;

namespace BUSINESS.DAL
{
    public class GeneralDAL
    {
        public static List<TypeInfo> GetGenderList()
        {
            var lstGender = new List<TypeInfo>();
            var li = new TypeInfo { TypeName = "M", TypeDesc = "M" };
            lstGender.Add(li);
            li = new TypeInfo { TypeName = "F", TypeDesc = "F" };
            lstGender.Add(li);
            li = new TypeInfo { TypeName = "U", TypeDesc = "U" };
            lstGender.Add(li);
            return lstGender;
        }        
    }
}
