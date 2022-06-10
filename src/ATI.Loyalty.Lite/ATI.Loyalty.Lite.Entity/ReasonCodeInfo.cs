using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
   public  class ReasonCodeInfo
    {
      
        [DataMember]
        public string   ReasonCode { get; set; }
        [DataMember]
        public string  ReasonDesc { get; set; }
        [DataMember]
        public long  ReasoncodeID { get; set; }


    }


   
}
