using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class TypeInfo
    {
        public long TypeID
        {
            get;
            set;
        }
        public string TypeName
        {
            get;
            set;
        }
        public string TypeDesc
        {
            get;
            set;
        }

        public int Value
        {
            get;
            set;
        }

        public long ln_Value
        {
            get;
            set;
        }

        public bool Active { get; set; }
        public bool External { get; set; }
        public bool Freeplay { get; set; }

    }

    public class UC_X_Outlet
    {
        public long OutletID { set; get; }
        public long PropertyID { set; get; }
        public string OutletName { set; get; }
        public string OutletDesc { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public long? FormId { set; get; }
        public long OutletTypeId { set; get; }
        public bool AutoSettle { set; get; }
        public string POSID { set; get; }
    }

    public class UC_X_CompItem
    {
        public long CompItemID { set; get; }
        public long PropertyID { set; get; }
        public long OutletID { set; get; }
        public string CMSCompID { set; get; }
        public string UpdatedBy { set; get; }
        public decimal CompValue { set; get; }
        public string CompName { set; get; }
        public string CompDesc { set; get; }
        public long? FormId { set; get; }
        public bool Active { set; get; }
        public decimal CompCost { get; set; }
    }

    [Serializable]
    public class RatingTypeInfo
    {
        public long Id { get; set; }
        public string Name { get; set; }
    }

    [Serializable]
    public class RedemptionTypeInfo
    {
        public long InterfaceID { get; set; }
        public string InterfaceName { get; set; }
        public string  DisplayName { get; set; }

    }
}
