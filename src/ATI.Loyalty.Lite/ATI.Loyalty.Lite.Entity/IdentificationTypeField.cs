using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{

    [Serializable]
    public class IdentificationTypeField
    {
        public string FieldName { get; set; }

        public bool IsRequired { get; set; }

        public bool IsOptional { get; set; }

        public bool IsNotVisible { get; set; }
    }

    public class IdentificationCriteria
    {
        public long IdentificationTypeMasterID { get; set; }

        public bool IdentificationTypeRequired { get; set; }
        public bool IdentificationTypeVisible { get; set; }
        public bool IdentificationTypeOptional { get; set; }

        public bool IDNumberRequired { get; set; }
        public bool IDNumberVisible { get; set; }
        public bool IDNumberOptional { get; set; }

        public bool DOBRequired { get; set; }
        public bool DOBVisible { get; set; }
        public bool DOBOptional { get; set; }

        public bool ExpirationDateRequired { get; set; }
        public bool ExpirationDateVisible { get; set; }
        public bool ExpirationDateOptional { get; set; }

        public bool CountryRequired { get; set; }
        public bool CountryVisible { get; set; }
        public bool CountryOptional { get; set; }

        public bool StateRequired { get; set; }
        public bool StateVisible { get; set; }
        public bool StateOptional { get; set; }

        public bool NationalityRequired { get; set; }
        public bool NationalityVisible { get; set; }
        public bool NationalityOptional { get; set; }

        public bool GenderRequired { get; set; }
        public bool GenderVisible { get; set; }
        public bool GenderOptional { get; set; }

    }
}
