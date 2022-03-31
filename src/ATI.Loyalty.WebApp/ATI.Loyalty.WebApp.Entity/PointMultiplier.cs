using System;

namespace Entity
{
    public class PointMultiplier
    {
        /// <summary>
        /// Gets or sets the point multiplier identifier.
        /// </summary>
        /// <value>
        /// The point multiplier identifier.
        /// </value>
        public long PointMultiplierID { get; set; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the multiplier.
        /// </summary>
        /// <value>
        /// The multiplier.
        /// </value>
        public int Multiplier { get; set; }
        /// <summary>
        /// Gets or sets the maximum earning limit.
        /// </summary>
        /// <value>
        /// The maximum earning limit.
        /// </value>
        public decimal MaxEarningLimit { get; set; }
        /// <summary>
        /// Gets or sets the is tier filter enabled.
        /// </summary>
        /// <value>
        /// The is tier filter enabled.
        /// </value>
        public bool? IsTierFilterEnabled { set; get; }
        /// <summary>
        /// Gets or sets the is asset filter enabled.
        /// </summary>
        /// <value>
        /// The is asset filter enabled.
        /// </value>
        public bool? IsAssetFilterEnabled { set; get; }
        /// <summary>
        /// Gets or sets the is game filter enabled.
        /// </summary>
        /// <value>
        /// The is game filter enabled.
        /// </value>
        public bool? IsGameFilterEnabled { set; get; }
        /// <summary>
        /// Gets or sets the is user group filter enabled.
        /// </summary>
        /// <value>
        /// The is user group filter enabled.
        /// </value>
        public bool? IsUserGroupFilterEnabled { set; get; }
        /// <summary>
        /// Gets or sets the game filter text.
        /// </summary>
        /// <value>
        /// The game filter text.
        /// </value>
        public string GameFilterText { set; get; }
        /// <summary>
        /// Gets or sets the user group identifier.
        /// </summary>
        /// <value>
        /// The user group identifier.
        /// </value>
        public string UserGroupID { get; set; }
        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public DateTime? CreatedDate { set; get; }
        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public string CreatedBy { get; set; }
        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public DateTime? UpdatedDate { set; get; }
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy { set; get; }
        /// <summary>
        /// Gets or sets the is asset group included.
        /// </summary>
        /// <value>
        /// The is asset group included.
        /// </value>
        public bool? IsAssetGroupIncluded { set; get; }
        /// <summary>
        /// Gets or sets the asset group identifier.
        /// </summary>
        /// <value>
        /// The asset group identifier.
        /// </value>
        public long AssetGroupID { get; set; }
        /// <summary>
        /// Gets or sets the point multiplier status identifier.
        /// </summary>
        /// <value>
        /// The point multiplier status identifier.
        /// </value>
        public long? PointMultiplierStatusID { get; set; }
        /// <summary>
        /// Gets or sets the time frame identifier.
        /// </summary>
        /// <value>
        /// The time frame identifier.
        /// </value>
        public long? TimeFrameId { get; set; }
        /// <summary>
        /// Gets or sets the point multiplier status.
        /// </summary>
        /// <value>
        /// The point multiplier status.
        /// </value>
        public string PointMultiplierStatus { get; set; }
        /// <summary>
        /// Gets or sets the gender identifier.
        /// </summary>
        /// <value>
        /// The gender identifier.
        /// </value>
        public long? GenderID { get; set; }
        /// <summary>
        /// Gets or sets the age filter type identifier.
        /// </summary>
        /// <value>
        /// The age filter type identifier.
        /// </value>
        public byte? AgeFilterTypeID { get; set; }
        /// <summary>
        /// Gets or sets from age.
        /// </summary>
        /// <value>
        /// From age.
        /// </value>
        public byte? FromAge { get; set; }
        /// <summary>
        /// Gets or sets to age.
        /// </summary>
        /// <value>
        /// To age.
        /// </value>
        public byte? ToAge { get; set; }

        /// <summary>
        /// Converts to activerule.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is assocciated to active rule; otherwise, <c>false</c>.
        /// </value>
        public bool IsAssocciatedToActiveRule { get; set; }
        /// <summary>
        /// Gets or sets the reprocess from date time.
        /// </summary>
        /// <value>
        /// The reprocess from date time.
        /// </value>
        public DateTimeOffset ReprocessFromDateTime { get; set; }
        /// <summary>
        /// Converts to datetime.
        /// </summary>
        /// <value>
        /// The reprocess to date time.
        /// </value>
        public DateTimeOffset ReprocessToDateTime { get; set; }
        /// <summary>
        /// Gets or sets the lastest reprocessed date time.
        /// </summary>
        /// <value>
        /// The lastest reprocessed date time.
        /// </value>
        public DateTimeOffset LastestReprocessedDateTime { get; set; }
    }
}
