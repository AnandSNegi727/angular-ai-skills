using System;
namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class PlayerLink
    {
        public long ID { get; set; }

        public string Source { get; set; }

        public char Status { get; set; }

        public long PlayerID { get; set; }

        public long LinkedPlayerID { get; set; }

        public long LinkTypeID { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

    }

}
