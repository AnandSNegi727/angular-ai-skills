using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class TierConfigInfo
    {
        #region Public Properties
        /// <summary>
        ///  Gets or sets the TierName
        /// </summary>
        public string TierName
        {
            get;
            set;
        }
        /// <summary>
        ///  Gets or sets the TierThreshold
        /// </summary>
        public decimal TierThreshold
        {
            get;
            set;
        }
        /// <summary>
        ///  Gets or sets the AutoPromote
        /// </summary>
        public bool AutoPromote
        {
            get;
            set;
        }
        /// <summary>
        ///  Gets or sets the AutoDemote
        /// </summary>
        public bool AutoDemote
        {
            get;
            set;
        }
        /// <summary>
        ///  Gets or sets the InvitationOnly
        /// </summary>
        public bool InvitationOnly
        {
            get;
            set;
        }
        /// <summary>
        ///  Gets or sets  Visible
        /// </summary>
        public bool Visible
        {
            get;
            set;
        }
        /// <summary>
        ///  Gets or sets  Active
        /// </summary>
        public bool Active
        {
            get;
            set;

        }
        /// <summary>
        ///  Gets or sets  SortOrder
        /// </summary>
        public int SortOrder
        {
            get;
            set;
        }
        /// <summary>
        ///  Gets or sets  CreatedDate
        /// </summary>
        public DateTime CreatedDate
        {
            get;
            set;
        }
        /// <summary>
        ///  Gets or sets  CreatedBy
        /// </summary>
        public string CreatedBy
        {
            get;
            set;
        }
        /// <summary>
        ///  Gets or sets  UpdatedDate
        /// </summary>
        public DateTime UpdatedDate
        {

            get;
            set;
        }
        /// <summary>
        ///  Gets or sets  UpdatedBy
        /// </summary>
        public string UpdatedBy
        {
            get;
            set;
        }

        public string ATITierID
        {
            get;
            set;
        }

        public string BallyTierID
        {
            get;
            set;
        }

        public string BallyTierID2
        {
            get;
            set;
        }

        public long TierID
        {
            get;
            set;
        }

        public bool DiaplayExpiration
        {
            get;
            set;

        }
        public bool PrintExpirationDate
        {
            get;
            set;

        }

        #endregion

    }
}
