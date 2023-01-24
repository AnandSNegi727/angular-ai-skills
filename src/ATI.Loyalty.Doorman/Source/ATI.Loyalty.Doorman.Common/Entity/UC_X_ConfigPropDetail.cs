using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class UC_X_ConfigPropDetail
    {
        public long ID { get; set; }
        public long ConfigID { get; set; }
        public long PropertyID { get; set; }
        public string ConfigValue1 { get; set; }
        public string ConfigValue2 { get; set; }
        public string ConfigValue3 { get; set; }
        public bool Active { get; set; }
    }
}
