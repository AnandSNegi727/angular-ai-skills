using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
   public class CompGroupXRef
    {
        public long TerminalGroupID { get; set; }

        public CompGroup compGroup { get; set; }
    }
    public class CompGroup
    {
        public long TerminalGroupID { get; set; }

        public long CompMasterId { get; set; }

        public string CompName { get; set; }

        public bool Active { get; set; }

        public string CompIDs { get; set; }

        public long PropertyID { get; set; }
    }
    public class CompTerminalGroupXRef
    {
        public long CompMasterId { get; set; }

        public TerminalGroup terminalGroup { get; set; }
    }
}
