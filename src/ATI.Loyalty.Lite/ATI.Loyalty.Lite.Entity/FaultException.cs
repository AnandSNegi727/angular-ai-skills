using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
   public  class FaultException
    {
        [DataMember()]
        public string Title { get; set; }
        [DataMember()]
        public string ExceptionMessage { get; set; }
        [DataMember()]
        public string InnerException { get; set; }
        [DataMember()]
        public string StackTrace { get; set; }
    }
}
