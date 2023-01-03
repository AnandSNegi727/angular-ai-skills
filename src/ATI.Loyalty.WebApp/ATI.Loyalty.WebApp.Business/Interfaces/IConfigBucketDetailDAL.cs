using ATI.Loyalty.Doorman.Data;
using System.Collections.Generic;
using System.Data;

namespace BUSINESS.Interfaces
{
	/// <summary>
	///
	/// </summary>
	public interface IConfigBucketDetailDAL
	{
		/// <summary>
		/// Gets all property.
		/// </summary>
		/// <returns></returns>
		DataSet getAllProperty();

		/// <summary>
		/// Gets the bucket.
		/// </summary>
		/// <returns></returns>
		DataSet getBucket();

	}
}