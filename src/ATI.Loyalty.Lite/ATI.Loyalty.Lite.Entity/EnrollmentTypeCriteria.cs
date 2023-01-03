using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class EnrollmentTypeCriteria
    {
        public long EnrollmentTypeCriteriaID { get; set; }

        public EnrollmentType EnrollmentTypeData { get; set; }

        public List<EnrollmentTypeField> EnrollmentTypeFieldList { get; set; }

    }

    public class EnrollmentTypeField
    {
        public long EnrollmentTypeFieldID { get; set; }

        public string FieldName { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public long EnrollmentTypeCriteriaID { get; set; }

        public bool IsRequired { get; set; }

        public bool IsOptional { get; set; }

        public bool IsNotVisible { get; set; }
    }
}
