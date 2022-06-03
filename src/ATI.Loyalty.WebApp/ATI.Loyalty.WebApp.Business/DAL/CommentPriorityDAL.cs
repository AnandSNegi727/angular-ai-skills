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
    public class CommentPriorityDAL
    {
        public readonly Database _db;
        public readonly LogDAL _logger;

        public CommentPriorityDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _logger = new LogDAL();
        }
        public DataSet GetAllCommentPriority()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CommentPriority_GetAll");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CommentPriorityDAL", "GetAllCommentPriority", ex.Message);
            }
            return ds;
        }
    }
}