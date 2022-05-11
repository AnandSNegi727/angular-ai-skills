using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class TripType
    {
        public long TripTypeID { get; set; }
        public string TripTypeName { get; set; }
        public string TripTypeDescription { get; set; }
        public int UserId { get; set; }
        public long MenuId { get; set; }
    }
}
