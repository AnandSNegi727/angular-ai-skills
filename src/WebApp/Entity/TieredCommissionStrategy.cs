using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class TieredCommisionStrategy
    {

        public bool Active { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Property { get; set; }

        public decimal MinAverageRange { get; set; }

        public decimal MaxAverageRange { get; set; }

        public decimal CommissionPerCustomer { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }
    }
}
