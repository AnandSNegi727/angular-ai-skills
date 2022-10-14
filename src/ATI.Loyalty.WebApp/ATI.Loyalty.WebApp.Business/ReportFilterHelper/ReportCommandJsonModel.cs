using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.ReportFilterHelper
{
  public class ReportCommandJsonModel
    {
        public string Type { get; set; }
        public string IsSortOrder { get; set; }
        public string CommandName { get; set; }
        public string IDColumn { get; set; }
        public string NameColumn { get; set; }
        public IDictionary<string,object> Param { get; set; }
        public string ConnectionKey { get; set; }
        public string OutResultName { get; set; }        
    }
   


}
