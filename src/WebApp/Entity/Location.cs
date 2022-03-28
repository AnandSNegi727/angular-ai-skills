using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class Location
    {
        public long LocationID { get; set; }
        public string LocationName { get; set; }
        public bool Active { get; set; }
        public int CategoryID { get; set; }
        public string Category { get; set; }
        public string Serial { get; set; }
        public string Member { get; set; }
        public string ContactName { get; set; }
        public long ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public long LocationCategoryID { get; set; }
        public string LocationCategoryCode { get; set; }
        public bool IsSelected { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
