using System;
using System.Data;
using System.Data.Common;
using HA.Flex.DAL;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Reflection;
using BUSINESS.Utitlity;
using System.Data.SqlClient;
using System.Transactions;

namespace BUSINESS.DAL
{
    public class PlayerLinkTypeDAL
    {
        private readonly Database _db;
        private readonly LogDAL _logger;

        /// <summary>Initializes a new instance of the <see cref="PlayerLinkTypeDAL" /> class.</summary>
        public PlayerLinkTypeDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }

        /// <summary>Gets the type of all player link.</summary>
        /// <param name="linkTypeId">The link type identifier.</param>
        /// <returns></returns>
        public DataSet GetAllPlayerLinkType(long? linkTypeId = null)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("usp_UCXPlayerLinkType_Sel");
                _db.AddInParameter(dbCommand, "@LinkTypeID", DbType.Int64, linkTypeId);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                throw ex;
            }
            return ds;

        }

        /// <summary>Players the link type bucket ins and update.</summary>
        /// <param name="linkType">Type of the link.</param>
        /// <param name="LinkTypeBucketViews">The link type bucket views.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="menuId">The menu identifier.</param>
        /// <param name="linkTypeId">The link type identifier.</param>
        /// <returns></returns>
        public long PlayerLinkTypeBucket_InsAndUpdate(PlayerLinkType linkType, DataTable LinkTypeBucketViews, Int32 userId, Int32 menuId, out string linkTypeId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            linkTypeId = string.Empty;
            long saved = 0;

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UCXPlayerLinkType_Mrg"))
                    {
                        
                        SqlParameter parameter = new SqlParameter("@LinkTypeID", SqlDbType.SmallInt, 250)
                        {
                            Direction = ParameterDirection.InputOutput
                        };
                        if (linkType.ID.Equals(-1))
                        {
                            parameter.Value = DBNull.Value;
                        }
                        else
                        {
                            parameter.Value = linkType.ID;
                        }
                        dbCommand.Parameters.Add(parameter);
                        database.AddInParameter(dbCommand,"@Name", DbType.String, linkType.Name);
                        database.AddInParameter(dbCommand,"@Description", DbType.String, linkType.Description);
                        database.AddInParameter(dbCommand,"@Active", DbType.Boolean, linkType.Active);
                        if (linkType.MaxCount.Equals(0))
                        {
                            database.AddInParameter(dbCommand, "@MaxCount", DbType.Int32, DBNull.Value);
                        }
                        else
                        {
                            database.AddInParameter(dbCommand, "@MaxCount", DbType.Int32, linkType.MaxCount);
                        }
                        database.AddInParameter(dbCommand,"@ShareHighestTier", DbType.Boolean, linkType.ShareHighestTier);
                        database.AddInParameter(dbCommand,"@ShareHighestTierCount", DbType.Int32, linkType.ShareHighestTierCount);
                        database.AddInParameter(dbCommand,"@ShareDiscretionaryComp",DbType.Boolean, linkType.ShareDiscretionaryComp);
                        database.AddInParameter(dbCommand,"@ShareDiscretionaryCompCount", DbType.Int32, linkType.ShareDiscretionaryCompCount);
                        database.AddInParameter(dbCommand,"@ShareBucketAward", DbType.Boolean, linkType.ShareBucketAward);
                        database.AddInParameter(dbCommand,"@ShareBucketAwardCount", DbType.Int32, linkType.ShareBucketAwardCount);
                        database.AddInParameter(dbCommand,"@SharePromoOffer", DbType.Boolean, linkType.SharePromoOffer);
                        database.AddInParameter(dbCommand,"@SharePromoOfferCount", DbType.Int32, linkType.SharePromoOfferCount);
                        database.AddInParameter(dbCommand,"@ShareBuckets", DbType.Boolean, linkType.ShareBuckets);
                        database.AddInParameter(dbCommand,"@LinkTypeBucketViews", SqlDbType.Structured, LinkTypeBucketViews);
                        database.AddInParameter(dbCommand,"@UserID", DbType.Int64, userId);
                        database.AddInParameter(dbCommand, "@MenuID", DbType.Int32, menuId);
                        saved = DBUtil.Parse<Int64>(database.ExecuteNonQuery(dbCommand));
                        linkTypeId = Convert.ToString(dbCommand.Parameters["@LinkTypeID"].Value);
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                linkTypeId = ex.Message;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "PlayerLinkTypeDAL", ex.Message);
            }                      
        
            return saved;
        }

        /// <summary>Players the link type count ins and update.</summary>
        /// <param name="entity">The entity.</param>
        /// <param name="LinkTypeBucketViewsCount">The link type bucket views count.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="menuId">The menu identifier.</param>
        /// <returns></returns>
        public long PlayerLinkTypeCount_InsAndUpdate(PlayerLinkType entity, DataTable LinkTypeBucketViewsCount, Int32 userId, Int32 menuId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            long saved = 0;

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UCXPlayerLinkTypeCount_mrg"))
                    { 

                        database.AddInParameter(dbCommand, "@LinkTypeID", DbType.Int64, entity.ID);
                        database.AddInParameter(dbCommand, "@ShareHighestTierCount", DbType.Int16, entity.ShareHighestTierCount);
                        database.AddInParameter(dbCommand, "@ShareDiscretionaryCompCount", DbType.Int16, entity.ShareDiscretionaryCompCount);
                        database.AddInParameter(dbCommand, "@LinkTypeBucketViews", SqlDbType.Structured, LinkTypeBucketViewsCount);
                        database.AddInParameter(dbCommand, "@ShareBucketAwardCount", DbType.Int16, entity.ShareBucketAwardCount);
                        database.AddInParameter(dbCommand, "@SharePromoOfferCount", DbType.Int16, entity.SharePromoOfferCount);
                        database.AddInParameter(dbCommand, "@UserID", DbType.Int64, userId);
                        database.AddInParameter(dbCommand, "@MenuID", DbType.Int64, menuId);
                        
                        saved = DBUtil.Parse<Int64>(database.ExecuteNonQuery(dbCommand));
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
}
