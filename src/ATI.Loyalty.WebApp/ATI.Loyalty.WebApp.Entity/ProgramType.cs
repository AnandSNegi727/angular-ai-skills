using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class ProgramType
    {
        public long ID { get; set; }

        public long ProgramTypeId { get; set; }

        public string ProgramTypeName { get; set; }

        public string ProgramTypeCode { get; set; }

        public string ProgramTypeDescription { get; set; }

        public bool? Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        public bool WebAppRedeemable { get; set; }
    }
    public class ProgramSubType
    {
        public long ProgramTypeId { get; set; }

        public long ProgramSubTypeId { get; set; }

        public string ProgramSubTypeName { get; set; }

        public string ProgramSubTypeDescription { get; set; }

        public bool? Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

    }
}
