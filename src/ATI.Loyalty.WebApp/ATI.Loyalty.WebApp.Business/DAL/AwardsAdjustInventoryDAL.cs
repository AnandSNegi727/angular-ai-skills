using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using Entity;
using HA.Flex.DAL;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using System.Transactions;

namespace BUSINESS.DAL
{
    /// <summary>
    /// CRUD Operation for Adjust Inventory
    /// </summary>
    public class AwardsAdjustInventoryDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        private const string AWA_USP_UCXInventoryAdjustmentTransactionInsert = "awa.usp_UC_X_InventoryAdjustmentTransaction_Insert";
        private const string AWA_USP_UCXAdjustInventoryReasonGetAll = "AWA.usp_UC_X_AdjustInventoryReason_GetAll";        
        #endregion

        #region Constructor
        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public AwardsAdjustInventoryDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region Get Data Operations

       /// <summary>
        /// Get Adjust Inventory Reason
       /// </summary>
       /// <param name="Id"></param>
       /// <param name="Name"></param>
       /// <param name="Active"></param>
       /// <returns></returns>
        public List<AdjustInventoryReason> GetAdjustInventoryReason(long? Id = null, string Name = null, bool? Active = null)
        {
            var _lstobj = new List<AdjustInventoryReason>();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USP_UCXAdjustInventoryReasonGetAll);
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, Id);
                _db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, Name);
                _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);
               using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var _objData = new AdjustInventoryReason
                        {
                            Name = DataParser.GetSafeString(reader, "Name", string.Empty),
                            Active = DataParser.GetSafeBool(reader, "Active", true),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.MinValue),
                            ID = DataParser.GetSafeLong(reader, "ID", 0),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue),
                        };
                        _lstobj.Add(_objData);
                    }
                }
                return _lstobj;
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsAdjustInventoryDAL", "GetAdjustInventoryReason", ex);
            }
            return _lstobj;
        }

        #endregion

        #region Insert/Update/Delete Operations
        /// <summary>
        /// Insert Inventory Adjustment Transaction
        /// </summary>
        /// <param name="inventoryAdjustmentTransaction"></param>
        public int InsertInventoryAdjustmentTransaction(InventoryAdjustmentTransaction inventoryAdjustmentTransaction)
        {
            int saved = 0;
            try
            {               
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USP_UCXInventoryAdjustmentTransactionInsert))
                    {
                        _db.AddInParameter(dbCommand, "@Date", DbType.DateTime, inventoryAdjustmentTransaction.Date);
                        _db.AddInParameter(dbCommand, "@UserID", DbType.AnsiString, inventoryAdjustmentTransaction.UserID);
                        _db.AddInParameter(dbCommand, "@PrizeID", DbType.Int64, inventoryAdjustmentTransaction.PrizeID);
                        _db.AddInParameter(dbCommand, "@Quantity", DbType.Int64, inventoryAdjustmentTransaction.Quantity);
                        _db.AddInParameter(dbCommand, "@AdjustInventoryReasonID", DbType.Int64, inventoryAdjustmentTransaction.AdjustInventoryReasonID);
                        _db.AddInParameter(dbCommand, "@InventoryType", DbType.AnsiString, inventoryAdjustmentTransaction.InventoryType);
                        saved = _db.ExecuteNonQuery(dbCommand);
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {                
                _logger.InsertLog("AwardsAdjustInventoryDAL", "InsertInventoryAdjustmentTransaction", ex);
                saved = 0;
            }            
            return saved;
        }
        #endregion
    }
}
