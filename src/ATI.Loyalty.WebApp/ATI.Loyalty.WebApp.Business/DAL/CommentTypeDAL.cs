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
    public class CommentTypeDal
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public CommentTypeDal()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region GET Operations

        public DataSet GetActiveCommentTypes()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_X_CommentType_GetAll");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CommentTypeDAL", "GetActiveCommentTypes", ex);
            }
            return ds;
        }

        public CommentType GetCommentTypesByID(long ID)
        {
            CommentType commentType = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_X_CommentType_GetAll");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    if (reader.Read())
                    {
                        commentType = new CommentType()
                        {
                            ID = Convert.ToInt64(reader["ID"] == DBNull.Value ? 0 : reader["ID"]),
                            Name = Convert.ToString(reader["Name"] == DBNull.Value ? string.Empty : reader["Name"]),
                            Description = Convert.ToString(reader["Description"] == DBNull.Value ? string.Empty : reader["Description"]),
                            HasDueDate = Convert.ToBoolean(reader["HasDueDate"] == DBNull.Value ? false : reader["HasDueDate"]),
                            HasOwner = Convert.ToBoolean(reader["HasOwner"] == DBNull.Value ? false : reader["HasOwner"])
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CommentTypeDAL", "GetCommentTypesByID", ex);
            }
            return commentType;
        }

        #endregion GET Operations
    }
}
