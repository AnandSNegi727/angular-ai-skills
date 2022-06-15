using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PlayerInfoSyncData
    {
        private List<propertyIdDet> _properties = new List<propertyIdDet>();

        [DataMember]
        public List<propertyIdDet> Properties { get { return _properties; } set { _properties = value; }}
    }
}
