using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class Property
    {
        public long PropertyId { get; set; }
        public string  PropertyName { get; set; }
        public bool IsSelected { get; set; }
        public bool IsPropertyGroup { get; set; }
    }
}
