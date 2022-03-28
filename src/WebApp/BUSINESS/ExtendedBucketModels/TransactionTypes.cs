using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.ExtendedBucketModels
{

    [Serializable]
    public class TransactionTypes
    {
        public int TransactionTypeID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public char LedgerType { get; set; }
        public bool IsVisible { get; set; }
    }
}
