using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class StaggingBulkAsset
    {
        public long ID { get; set; }
        public long RunID { get; set; }
        public string CorpProp { get; set; }
        public string MachineCode { get; set; }
        public string RowStatus { get; set; }
        public string Comments { get; set; }
    }
}
