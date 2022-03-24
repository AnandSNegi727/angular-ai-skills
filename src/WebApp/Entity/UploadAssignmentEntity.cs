using System;

namespace Entity
{
    public class HostFileUploadEntity
    {
        public long ID { get; set; }

        public string Filename { get; set; }

        public DateTime Date { get; set; }

        public long TotalRecords { get; set; }

        public string Status { get; set; }

        public long Processed { get; set; }

        public long Failed { get; set; }

        public long Unprocessed { get; set; }

        public DateTime LastProcessDate { get; set; }

        public string BatchName { get; set; }
    }

    public class HostFileUploadDetailEntity
    {
        public long ID { get; set; }

        public long HostFileUploadID { get; set; }

        public string UniversalPlayerID { get; set; }

        public long HostID { get; set; }

        public bool DoNotReassign { get; set; }

        public string PlayerType { get; set; }

        public string CorpProp { get; set; }

        public string Status { get; set; }

        public string Comments { get; set; }

        public int Assignability { get; set; }

        public string HostStatus { get; set; }

        public bool PlayerFunctionStatus { get; set; }
    }
}
