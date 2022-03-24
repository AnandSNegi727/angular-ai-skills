using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Entity
{
    [Serializable]
    public class ADGroupDepartmentXRefEntity
    {
        public long ID { get; set; }
        public long DepartmentID { get; set; }
        public long ADGroupID { get; set; }
        public bool Active { get; set; }
        public bool Default { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
