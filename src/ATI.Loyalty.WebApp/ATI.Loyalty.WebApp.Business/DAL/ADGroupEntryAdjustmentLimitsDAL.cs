using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.WebApp.Entity;
using System.Data.SqlClient;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using Entity;

namespace BUSINESS
{
	public static class ADGroupEntryAdjustmentLimitsDAL
	{
		public static decimal GetAdjustmentsLimits(string ADGroupIds)
		{
			decimal maxLimit = 0;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ADGroupEntryAdjustmentLimits_GetByADGroup");

			db.AddInParameter(dbCommand, "@ADGroupNameList", DbType.String, ADGroupIds);
			try
			{
				maxLimit = Convert.ToDecimal(db.ExecuteScalar(dbCommand) == DBNull.Value ? Decimal.MaxValue : db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return maxLimit;
		}

		public static decimal GetAdjustmentsLimitsByID(long ADGroupId)
		{
			decimal maxLimit = 0;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ADGroupEntryAdjustmentLimits_Get");

			db.AddInParameter(dbCommand, "@ADGroupId", DbType.Int64, ADGroupId);
			try
			{
				maxLimit = Convert.ToDecimal(db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return maxLimit;
		}

		public static long AdjustmentsLimits_InsertUpdate(ADGroupEntryAdjustmentLimits ADGroupEntryAdjustmentLimits)
		{
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ADGroupEntryAdjustmentLimits_InsertUpdate");
			long result = 0;

			db.AddInParameter(dbCommand, "@ADGroupID", DbType.Int64, ADGroupEntryAdjustmentLimits.ADGroupID);
			db.AddInParameter(dbCommand, "@MaxEntryAdjustment", DbType.Decimal, ADGroupEntryAdjustmentLimits.MaxEntryAdjustment);
			db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ADGroupEntryAdjustmentLimits.Active);
			db.AddInParameter(dbCommand, "@UserBy", DbType.AnsiString, ADGroupEntryAdjustmentLimits.CreatedBy);

			try
			{
				result = Convert.ToInt64(db.ExecuteNonQuery(dbCommand));
			}
			catch (Exception ex)
			{
				string err = ex.Message;
			}

			return result;
		}
	}
}