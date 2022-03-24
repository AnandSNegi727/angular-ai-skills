using System;

namespace Entity
{
    public class PromotionAnalysisEntity
    {
        public long Id { get; set; }
        public string Promotion { get; set; }
        public bool Active { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UID { get; set; }
        public long TotalEntries { get; set; }
        public long TotalActivatedEnties { get; set; }
        public long TotalAvailableEnties { get; set; }
    }
}
