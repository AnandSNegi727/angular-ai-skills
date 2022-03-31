using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class MobileDeviceEntity
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the UDID
        /// </summary>
        public string UDID
        { get; set; }

        /// <summary>
        /// Gets or sets the DeviceID
        /// </summary>
        public long DeviceID
        { get; set; }

        /// <summary>
        /// Gets or sets the Status
        /// </summary>
        public string Status
        { get; set; }

        /// <summary>
        /// Gets or sets the UpdatedBy
        /// </summary>
        public string UpdatedBy { get; set; }

        /// <summary>
        /// Gets or sets the SearchParam
        /// </summary>
        public string SearchText { get; set; }

        public string DeviceName { get; set; }
        public string DeviceDescription { get; set; }
        public long DeviceTypeID { get; set; }
        public long DeviceOwnershipID { get; set; }
        public DateTime Added { get; set; }
        public DateTime LastLoginDate { get; set; }

        #endregion
    }

    public class UC_X_DeviceOwnership
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool ActiveFlag { get; set; }
    }

    public class UC_X_DeviceType
    {
        public long ID { get; set; }
        public string Name { get; set; }
    }

    public class UC_L_ActionLog
    {
        public long ActionLogId { get; set; }
        public long DeviceID { get; set; }
        public string Method { get; set; }
        public string LogMessage { get; set; }
        public DateTime LogDate { get; set; }
        public string LogUser { get; set; }
    }
}
