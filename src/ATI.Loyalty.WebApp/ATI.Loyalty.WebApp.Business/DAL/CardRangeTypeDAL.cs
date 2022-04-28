#region Namespaces

using System;
using Entity;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL;
using HA.HALo.WebApp.Entity;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Common.Shared;


#endregion Namespaces

namespace BUSINESS.DAL
{
    public class CardRangeTypeDal
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public CardRangeTypeDal()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region CRUD Operations
        public DataSet GetActiveCardRangeTypes()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRangeType_GetActive");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CardRangeTypeDAL", "GetActiveCardRangeTypes", ex);
            }
            return ds;
        }

        public long CardRangeType_Insert(CardRangeType cardRangeType)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_CardRangeType_Insert");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRangeType.ID);
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, cardRangeType.Name);
            _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, cardRangeType.Description);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, cardRangeType.Active);
            _db.AddInParameter(dbCommand, "@createdBy", DbType.AnsiString, cardRangeType.CreatedBy);
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, cardRangeType.CreatedDate);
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
                _logger.InsertLog("CardRangeTypeDAL", "CardRangeType_Insert", ex);
                saved = 0;
            }
            return saved;
        }

        public long CardRangeType_Update(CardRangeType cardRangeType)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_CardRangeType_Update");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRangeType.ID);
            _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, cardRangeType.Name);
            _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, cardRangeType.Description);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, cardRangeType.Active);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, cardRangeType.UpdatedBy);
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, cardRangeType.UpdatedDate);
           
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CardRangeTypeDAL", "CardRangeType_Update", ex);
                saved = 0;
            }
            return saved;
        }

        public long CardRangeType_Delete(CardRangeType cardRangeType)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_CardRangeType_Delete");
            _db.AddInParameter(dbCommand, "@ID", DbType.AnsiString, cardRangeType.ID);
         
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
               
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CardRangeTypeDAL", "CardRangeType_Delete", ex);
                saved = 0;
            }
            return saved;
        }

        public DataSet Get_All(CardRangeType cardRangeType)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRangeType_GetAll");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRangeType.ID);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, cardRangeType.Name);
                _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, cardRangeType.Description);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, cardRangeType.Active);
                 ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CommentDAL", "Get_All_Comment", ex.Message);
            }
            return ds;
        }

        public DataSet GetByKey(CardRangeType cardRangeType)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRangeType_GetByKey");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRangeType.ID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CommentDAL", "GetByKey", ex.Message);
            }
            return ds;
        }

        public DataSet GetCount(CardRangeType cardRangeType)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRangeType_GetCount");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRangeType.ID);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, cardRangeType.Name);
                _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, cardRangeType.Description);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, cardRangeType.Active);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, cardRangeType.CreatedBy);
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, cardRangeType.CreatedDate);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, cardRangeType.UpdatedBy);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, cardRangeType.UpdatedDate);
               ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CommentDAL", "GetCount", ex.Message);
            }
            return ds;
        }

        public DataSet GetFirst(CardRangeType comment)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRangeType_GetFirst");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, comment.ID);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, comment.Name);
                _db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, comment.Description);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, comment.Active);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, comment.CreatedBy);
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, comment.CreatedDate);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, comment.UpdatedBy);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.Int64, comment.UpdatedDate);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CommentDAL", "GetFirst", ex.Message);
            }
            return ds;
        }

        #endregion CRUD Operations
    }
}
