using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class MenuDetailsInfo
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the MenuId
        /// </summary>

        public int MenuId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the CreatedBy
        /// </summary>

        public string CreatedBy
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the CreatedDate
        /// </summary>

        public DateTime CreatedDate
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the UpdatedBy
        /// </summary>

        public string UpdatedBy
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the UpdatedDate
        /// </summary>

        public DateTime UpdatedDate
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ActiveFlag
        /// </summary>

        public bool ActiveFlag
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the MenuName
        /// </summary>

        public string MenuName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the DefaultFlag
        /// </summary>

        public bool DefaultFlag
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the Description
        /// </summary>

        public string Description
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the AccessMenuId
        /// </summary>

        public long AccessMenuId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ParentAccessMenuId
        /// </summary>

        public long ParentAccessMenuId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the FunctionId
        /// </summary>

        public long FunctionId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the DisplayName
        /// </summary>

        public string DisplayName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the Status
        /// </summary>

        public string Status
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the SortOrder
        /// </summary>

        public long SortOrder
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the MenuSiteId
        /// </summary>

        public int MenuSiteId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the SiteId
        /// </summary>

        public int SiteId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the HasSubMenu
        /// </summary>

        public bool HasSubMenu
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the HasAccess
        /// </summary>

        public string HasAccess
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the CustomContentID
        /// </summary>
        public long CustomContentID
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the MenuOption
        /// </summary>
        public bool? MenuOption
        {
            get;
            set;
        }
        #endregion
    }
}
