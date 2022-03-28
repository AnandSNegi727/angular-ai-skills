using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Runtime.Serialization;

namespace WCFService.Model
{
    [DataContract]
    public class ProcessStatus
    {
        private int _processedCount = 0;

        [DataMember(EmitDefaultValue = false)]
        public DateTime StartTime
        {
            get;
            set;
        }

        [DataMember(EmitDefaultValue = false)]
        public DateTime EndTime
        {
            get;
            set;
        }

        [DataMember(EmitDefaultValue = false)]
        public int TotalCount
        {
            get;
            set;
        }

        [DataMember(EmitDefaultValue = false)]
        public int ProcessedCount
        {
            get
            {
                return _processedCount;
            }
            set
            {
                _processedCount = value;
            }
        }
    }
}