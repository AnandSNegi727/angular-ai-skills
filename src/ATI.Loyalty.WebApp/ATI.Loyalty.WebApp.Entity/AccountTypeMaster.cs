using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    
    [Serializable]
    public class AccountTypeMaster
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool Credit { get; set; }

        public bool Limited { get; set; }

        public bool Temporary { get; set; }

        public char AccountTypeChar { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }
    }
}
