using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.BulkUpdateUtility.Entities
{
    public class AddressNCOA
    {
        public long RunId { get; set; }
        public string UniversalPlayerID { get; set; }
        public string AddressType { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Zip { get; set; }
        public string Zip4 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string CountryCode { get; set; }
        public string Status { get; set; }
        public string ProcessStatus { get; set; }
        public DateTime? ProcessStatusDate { get; set; }
        public string Primary { get; set; }
        public string Active { get; set; }
        public string UpdatedBy { get; set; }
        public string Preferred { get; set; }
        public string Comment { get; set; }
        public long CommentPriorityId { get; set; }
        public DateTime? CommentExpirationDate { get; set; }
        public long? CommentDepartmentId { get; set; }
        public long? CommentLocationId { get; set; }
    }
}
