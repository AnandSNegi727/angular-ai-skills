using HA.Flex.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Data;
using System.Data.Common;
using System.Transactions;

namespace BUSINESS.Utility
{
	public class ConfigBucketViewDal
	{
		public long UpdatePrimaryBucketView(long oldPrimaryBvId, long newPrimaryBvId, long userId)
		{
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
			long saved = 0;
			try
			{
				using (TransactionScope scope = new TransactionScope())
				{
					using (DbCommand dbCommand = db.GetStoredProcCommand("usp_BucketViewsPrimaryConsolidated_upd"))
					{
						database.AddInParameter(dbCommand, "@PrimaryBucketViewIDNew", DbType.Int32, newPrimaryBvId);
						database.AddInParameter(dbCommand, "@PrimaryBucketViewIDOld", DbType.Int32, oldPrimaryBvId);
						database.AddInParameter(dbCommand, "@UserID", DbType.Int64, userId);
						saved = DBUtil.Parse<long>(database.ExecuteNonQuery(dbCommand));
						scope.Complete();
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "PlayerLinkTypeDAL", ex.Message);
			}
			return saved;
		}
	}

	public class SecondaryBucketView
	{
		public int BucketViewId { get; set; }
		public string BucketViewName { get; set; }
		public bool IsPrimary { get; set; }
	}
}