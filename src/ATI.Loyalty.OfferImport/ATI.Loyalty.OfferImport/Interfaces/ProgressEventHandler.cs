using System;

namespace ATI.Loyalty.OfferImport.Interfaces
{
    public class ProgressEventArgs : EventArgs
    {
        public int TotalCount { get; set; }
        public int UploadCount { get; set; }
        public int OpenCount { get; set; }
        public int ProcessedCount { get; set; }
        public int TransmittedCount { get; set; }
        public int ErrorCount { get; set; }
    }

    public delegate void ProgressEventHandler(object sender, ProgressEventArgs args);


    public class UpdateEventArgs : EventArgs
    {
        public int TotalCount { get; set; }
        public int ProcessedCount { get; set; }
    }

    public delegate void UpdateEventHandler(object sender, UpdateEventArgs args);
}
