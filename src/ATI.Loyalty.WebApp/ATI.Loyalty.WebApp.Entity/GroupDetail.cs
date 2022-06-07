using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class GroupDetail
    {
        public long Id { get; set; }

        public long GroupTypeId { get; set; }

        public string Name { get; set; }

        public string GroupDescription { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public bool? Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public GroupMultiplier GroupMultiplier { get; set; }

        public long PlayerCount { get; set; }

        public string PropertyIds { get; set; }
    }

    [Serializable]
    public class GroupMultiplier
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Basis { get; set; }

        public decimal Factor { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string UpdatesBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }

    public class PlayerGroup
    {
        public long Id { get; set; }

        public long PlayerId { get; set; }

        public string UniversalPlayerId { get; set; }

        public string PlayerName { get; set; }

        public long GroupId { get; set; }

        public DateTime AddedDate { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

    }

    [Serializable]
    public class PlayerGroupUpload
    {
        public long PlayerID { get; set; }

        public long GroupID { get; set; }

        public DateTime AddedDate { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

    }
}
