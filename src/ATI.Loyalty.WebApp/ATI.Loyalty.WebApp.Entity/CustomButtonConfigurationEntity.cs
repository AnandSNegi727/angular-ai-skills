using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
   public class CustomButtonConfigurationEntity
    {
       public long ID { get; set; }
       public string Name { get; set; }
       public string DisplayName { get; set; }
       public string Description { get; set; }
       public bool? Active { get; set; }
       public long FuntionID { get; set; }
       public string URL { get; set; }
       public bool? UniversalPlayerID { get; set; }
       public bool? UserDefaultProperty { get; set; }
       public bool? UserProperties { get; set; }
       public string SelectedProperties { get; set; }
       public bool? UserID { get; set; }
       public bool? UserSecurityGroups { get; set; }
       public bool? MenuOption { get; set; }
       public bool? Dashboard { get; set; }
       public string CreatedBy { get; set; }
       public DateTime CreatedDate { get; set; }
       public string UpdatedBy { get; set; }
       public DateTime UpdatedDate { get; set; }
       public bool? IsChrome { get; set; }
    }
}
