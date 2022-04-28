using System;
using System.Data;
using System.Data.Common;
using HA.Flex.DAL;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;
using System.Transactions;

namespace BUSINESS.DAL
{
	public class CommentEntryDAL
	{
		public readonly Database _db;
		public readonly LogDAL _logger;

		public CommentEntryDAL()
		{
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			_logger = new LogDAL();
		}

		public DataSet InsertCommentEntry(CommentEntryEntity entity)
		{
			DataSet ds = new DataSet();
			DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_CommentEntry_Insert");
			_db.AddInParameter(dbCommand, "@CommentID", DbType.Int64, entity.CommentID);
			_db.AddInParameter(dbCommand, "@Comment", DbType.AnsiString, entity.Comment);
			_db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);
			try
			{
				using (TransactionScope scope = new TransactionScope())
				{
					ds = _db.ExecuteDataSet(dbCommand);
					scope.Complete();
				}
			}
			catch (Exception ex)
			{
				_logger.InsertLog("CommentEntryDAL", "InsertCommentEntry", ex);
				ds = null;
			}
			return ds;
		}

		public DataSet GetCommentEntryByComment(long CommentID)
		{
			var ds = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			try
			{
				DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_CommentEntry_GetByComment");
				_db.AddInParameter(dbCommand, "@CommentID", DbType.Int64, CommentID);
				ds = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("CommentEntryDAL", "GetCommentEntryByComment", ex.Message);
			}
			return ds;
		}

		public DataSet GetCommentEntryByKey(long ID)
		{
			var ds = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			try
			{
				DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_CommentEntry_GetByKey");
				_db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
				ds = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("CommentEntryDAL", "GetCommentEntryByKey", ex.Message);
			}
			return ds;
		}

		public DataSet UpdateCommentEntry(CurrentCommentDetails commententry)
		{
			DataSet ds = new DataSet();
			DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_CommentEntry_Update");
			_db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, commententry.UpdatedDate);
			_db.AddInParameter(dbCommand, "@Active", DbType.Boolean, commententry.Active);
			_db.AddInParameter(dbCommand, "@ID", DbType.Int64, commententry.CommentEntryID);
			_db.AddInParameter(dbCommand, "@CommentID", DbType.Int64, commententry.CommentID);
			_db.AddInParameter(dbCommand, "@Comment", DbType.AnsiString, commententry.Comment);
			_db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, commententry.UpdatedBy);
			try
			{
				using (TransactionScope scope = new TransactionScope())
				{
					ds = _db.ExecuteDataSet(dbCommand);
					scope.Complete();
				}
			}
			catch (Exception ex)
			{
				_logger.InsertLog("CommentEntryDAL", "UpdateCommentEntry", ex);
				ds = null;
			}
			return ds;
		}
	}
}