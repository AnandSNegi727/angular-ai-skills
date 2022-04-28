using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.Lounge.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
	public class ConfigBucketDetailDAL : IConfigBucketDetailDAL
	{
		/// <summary>
		/// Gets all property.
		/// </summary>
		/// <returns></returns>
		public DataSet getAllProperty()
		{
			DataSet dsAllProperty = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Property_GetActive");
			dsAllProperty = db.ExecuteDataSet(dbCommand);
			return dsAllProperty;
		}

		/// <summary>
		/// Gets the bucket.
		/// </summary>
		/// <returns></returns>
		public DataSet getBucket()
		{
			DataSet dsBucket = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Bucket_Get");
			dsBucket = db.ExecuteDataSet(dbCommand);
			return dsBucket;
		}
	}
}