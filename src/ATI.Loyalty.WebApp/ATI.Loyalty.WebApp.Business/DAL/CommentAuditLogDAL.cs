using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Configuration;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class CommentAuditLogDAL
    {
        public readonly Database _db;
        public readonly LogDAL _logger;

        public CommentAuditLogDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _logger = new LogDAL();
        }
        public long InsertCommentAuditLogEntity(CommentAuditLogEntity entity)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_CommentAuditLog_Insert");
            _db.AddInParameter(dbCommand, "@AuditDate", DbType.DateTime, entity.AuditDate);
            _db.AddInParameter(dbCommand, "@CommentID", DbType.Int64, entity.CommentID);
            _db.AddInParameter(dbCommand, "@ViewActionID", DbType.Int64, entity.ViewActionID);
            _db.AddInParameter(dbCommand, "@User", DbType.AnsiString, entity.User);            
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CommentAuditLogDAL", "InsertCommentAuditLogEntity", ex);
                saved = 0;
            }
            return saved;
        }

    }
}