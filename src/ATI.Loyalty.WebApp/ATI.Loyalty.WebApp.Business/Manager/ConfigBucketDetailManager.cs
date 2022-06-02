using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
	public class ConfigBucketDetailManager
	{
		#region Private Variable

		/// <summary>
		/// The configuration bucket dal
		/// </summary>
		private readonly IConfigBucketDetailDAL _configBucketDAL = null;

		#endregion Private Variable

		#region constructor

		/// <summary>
		/// Initializes a new instance of the <see cref="ConfigBucketDetailManager"/> class.
		/// </summary>
		public ConfigBucketDetailManager()
		{
			_configBucketDAL = new ConfigBucketDetailDAL();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="ConfigBucketDetailManager"/> class.
		/// </summary>
		/// <param name="_dbop">The dbop.</param>
		public ConfigBucketDetailManager(IConfigBucketDetailDAL _dbop)
		{
			_configBucketDAL = _dbop;
		}

		#endregion constructor

		#region GetProperty

		/// <summary>
		/// Gets all property.
		/// </summary>
		/// <returns></returns>
		public DataSet GetAllProperty()
		{
			return _configBucketDAL.getAllProperty();
		}

		#endregion GetProperty

		#region GetBucket

		/// <summary>
		/// Gets the bucket.
		/// </summary>
		/// <returns></returns>
		public DataSet GetBucket()
		{
			return _configBucketDAL.getBucket();
		}

		#endregion GetBucket
	}
}