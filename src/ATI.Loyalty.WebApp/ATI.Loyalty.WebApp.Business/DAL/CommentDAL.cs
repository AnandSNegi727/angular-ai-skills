using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL;
using HA.HALo.WebApp.Entity;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Common.Shared;
using System.Transactions;

namespace BUSINESS.DAL
{
	public class CommentDAL
	{
		public readonly Database _db;
		public readonly LogDAL _logger;

		public CommentDAL()
		{
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			_logger = new LogDAL();
		}

		public DataSet Create_Comment(CommentEntity comment, string User, string Location, string Comment)
		{
			DataSet ds = new DataSet();
			DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_Comment_Create");
			_db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, comment.ExpireDate);
			if (comment.PriorityID > 0)
				_db.AddInParameter(dbCommand, "@PriorityID", DbType.Int64, comment.PriorityID);
			if (comment.DepartmentID > 0)
				_db.AddInParameter(dbCommand, "@DepartmentID", DbType.Int64, comment.DepartmentID);
			if (comment.PropertyID > 0)
				_db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, comment.PropertyID);
			_db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, comment.PlayerID);
			_db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, comment.CreatedBy);
			_db.AddInParameter(dbCommand, "@User", DbType.AnsiString, User);
			_db.AddInParameter(dbCommand, "@Comment", DbType.AnsiString, Comment);
			if (comment.CommentTypeID > 0)
				_db.AddInParameter(dbCommand, "@CommentType", DbType.Int64, comment.CommentTypeID);
			if (comment.TypeDueDate != DateTime.MinValue)
				_db.AddInParameter(dbCommand, "@TypeDueDate", DbType.DateTime, comment.TypeDueDate);
			_db.AddInParameter(dbCommand, "@TypeOwner", DbType.String, comment.TypeOwner);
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
				_logger.InsertLog("CommentDAL", "Create_Comment", ex);
				ds = null;
			}
			return ds;
		}

		public DataSet GetActive(long PlayerID, string ADGroups, string User)
		{
			var ds = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			try
			{
				DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Comment_GetActive");
				_db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
				_db.AddInParameter(dbCommand, "@ADGroupIDs", DbType.AnsiString, ADGroups);
				_db.AddInParameter(dbCommand, "@User", DbType.AnsiString, User);
				_db.AddInParameter(dbCommand, "@RequestSource", DbType.AnsiString, "WEBAPP");
				ds = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("CommentDAL", "GetActive", ex.Message);
			}
			return ds;
		}

		public DataSet GetByKey(long ID)
		{
			var ds = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			try
			{
				DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Comment_GetByKey");
				_db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
				ds = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("CommentDAL", "GetByKey", ex.Message);
			}
			return ds;
		}

		public DataSet Update_Comment(CurrentCommentDetails comment, bool isOriginal)
		{
			DataSet ds = new DataSet();
			DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_Comment_Update");
			_db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, comment.ExpireDate);
			_db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, comment.UpdatedDate);
			_db.AddInParameter(dbCommand, "@ID", DbType.Int64, comment.CommentID);
			_db.AddInParameter(dbCommand, "@CommentType", DbType.Int64, comment.CommentTypeID);
			_db.AddInParameter(dbCommand, "@TypeDueDate", DbType.DateTime, comment.TypeDueDate);
			_db.AddInParameter(dbCommand, "@TypeOwner", DbType.String, comment.TypeOwner);
			if (comment.PriorityID > 0)
				_db.AddInParameter(dbCommand, "@PriorityID", DbType.Int64, comment.PriorityID);
			if (comment.DepartmentID > 0)
				_db.AddInParameter(dbCommand, "@DepartmentID", DbType.Int64, comment.DepartmentID);
			if (comment.PropertyID > 0)
				_db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, comment.PropertyID);
			_db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, comment.UpdatedBy);
			_db.AddInParameter(dbCommand, "@Active", DbType.Boolean, comment.Active);
			if (isOriginal)
			{
				_db.AddInParameter(dbCommand, "@CommentEntryID", DbType.Int64, comment.CommentEntryID);
				_db.AddInParameter(dbCommand, "@User", DbType.AnsiString, comment.User);
				_db.AddInParameter(dbCommand, "@Comment", DbType.AnsiString, comment.Comment);
			}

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
				_logger.InsertLog("CommentDAL", "Update_Comment", ex);
				ds = null;
			}
			return ds;
		}
	}
}