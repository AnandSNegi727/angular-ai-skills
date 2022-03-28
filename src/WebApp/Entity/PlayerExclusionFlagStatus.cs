using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    [Serializable]
    public class PlayerExclusionFlagStatus
    {
        public bool IsPlayerExclusion { get; set; }
        public bool IsConfigurableExclusion { get; set; }
        public bool IsLocalExclusion { get; set; }
        public bool IsUniversalExclusion { get; set; }
        public bool IsFlag { get; set; }
    }
}
