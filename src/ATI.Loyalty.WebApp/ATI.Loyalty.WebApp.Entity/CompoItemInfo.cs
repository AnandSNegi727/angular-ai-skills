using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
   public class CompItemInfo
    {
        public long CompItemID
        {
            get;
            set;
        }
        public long OutletID
        {
            get;
            set;
        }
        public long FormID
        {
            get;
            set;
        }
        public string FormName
        {
            get;
            set;
        }
        public string CMSCompID
        {
            get;
            set;
        }
        public string CompItem
        {
            get;
            set;
        }
        public decimal CompValue
        {
            get;
            set;
        }
        public decimal CompDollarLImit
        {
            get;
            set;
        }

        public bool AutoSettle
        {
            get;
            set;
        }
       
    }
}
