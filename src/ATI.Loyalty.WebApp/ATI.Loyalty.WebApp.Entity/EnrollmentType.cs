using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class EnrollmentType
    {
        public long EnrollmentTypeID { get; set; }

        public string Name { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        public EnrollmentTypeMaster EnrollmentTypeMasterData { get; set; }
    }
}
