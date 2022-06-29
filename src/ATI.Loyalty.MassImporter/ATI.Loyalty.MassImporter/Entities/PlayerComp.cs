using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.BulkUpdateUtility.Entities
{
    public class PlayerComp
    {
        public long RunID { get; set; }
        public string UniversalPlayerID { get; set; }
        public DateTime CompDate { get; set; }
        public string CompIssuer { get; set; }
        public int CompQuantity { get; set; }
        public decimal CompValue { get; set; }
        public decimal CompCost { get; set; }
        public string BucketViewName { get; set; }
        public string CompName { get; set; }
        public string OutletType { get; set; }
        public string OutletName { get; set; }
        public string CompStatus { get; set; }
        public string CorpProp { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ProcessStatus { get; set; }
        public DateTime ProcessStatusDate { get; set; }
        public string Comments { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public long UserPropertyID { get; set; }

    }
}
