using System;
using System.Collections.Generic;

namespace Entity
{
    public class PropertyGroup
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string GroupCode { get; set; }
        public string DisplayValue { get; set; }
        public bool? Active { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string PropertyIds{ get; set; }
        public List<Property> PropertyList { get; set; }
    }
}
