using System;

namespace BUSINESS
{
	/// <summary>
	///
	/// </summary>
	[Serializable]
	public class Bucket
	{
		/// <summary>
		/// Gets or sets the bucket identifier.
		/// </summary>
		/// <value>
		/// The bucket identifier.
		/// </value>
		public long BucketID { get; set; }

		/// <summary>
		/// Gets or sets the bucket type identifier.
		/// </summary>
		/// <value>
		/// The bucket type identifier.
		/// </value>
		public long BucketTypeID { get; set; }

		/// <summary>
		/// Gets or sets the type of the bucket.
		/// </summary>
		/// <value>
		/// The type of the bucket.
		/// </value>
		public string BucketType { get; set; }

		/// <summary>
		/// Gets or sets the bucket type desc.
		/// </summary>
		/// <value>
		/// The bucket type desc.
		/// </value>
		public string BucketTypeDesc { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this <see cref="Bucket"/> is active.
		/// </summary>
		/// <value>
		///   <c>true</c> if active; otherwise, <c>false</c>.
		/// </value>
		public bool Active { get; set; }

		/// <summary>
		/// Gets or sets the maximum balance.
		/// </summary>
		/// <value>
		/// The maximum balance.
		/// </value>
		public decimal? MaxBalance { get; set; }

		/// <summary>
		/// Gets or sets the daily earning cap.
		/// </summary>
		/// <value>
		/// The daily earning cap.
		/// </value>
		public decimal? DailyEarningCap { get; set; }

		/// <summary>
		/// Gets or sets the maximum daily redemption.
		/// </summary>
		/// <value>
		/// The maximum daily redemption.
		/// </value>
		public decimal? MaxDailyRedemption { get; set; }

		/// <summary>
		/// Gets or sets the maximum single trans redemption.
		/// </summary>
		/// <value>
		/// The maximum single trans redemption.
		/// </value>
		public decimal? MaxSingleTransRedemption { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this <see cref="Bucket"/> is primary.
		/// </summary>
		/// <value>
		///   <c>true</c> if primary; otherwise, <c>false</c>.
		/// </value>
		public bool Primary { get; set; }

		/// <summary>
		/// Gets or sets the redemption by property.
		/// </summary>
		/// <value>
		/// The redemption by property.
		/// </value>
		public bool? RedemptionByProperty { get; set; }

		/// <summary>
		/// Gets or sets the earn by property.
		/// </summary>
		/// <value>
		/// The earn by property.
		/// </value>
		public bool? EarnByProperty { get; set; }

		/// <summary>
		/// Gets or sets the updated by.
		/// </summary>
		/// <value>
		/// The updated by.
		/// </value>
		public string UpdatedBy { set; get; }
	}
}