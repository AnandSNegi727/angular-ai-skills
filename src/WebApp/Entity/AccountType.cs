using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    [Serializable]
    public class AccountType
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public bool Description { get; set; }

        public long AccountTypeMasterID { get; set; }

        public long PropertyID { get; set; }

        public string PropertyName { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        public bool IsEnrollmentDefault { get; set; }

        public AccountTypeMaster AccountTypeMasterData { get; set; }
    }
}
