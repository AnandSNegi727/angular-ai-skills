using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Configuration;
using Entity;
using ATI.Loyalty.Common.Authentication;
using HA.Flex.DAL;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;
using System.Transactions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.DAL
{
    /// <summary>
    /// CRUD Operation for Prize Definition and Bulk Prize Definition Upload
    /// </summary>
    public class AwardsPrizeDetailDAL
    {
        #region Variables, Properties & Objects

        private readonly Database _db;
        private readonly LogDAL _logger;
        protected const int _batchSize = 100000;

        private const string AWA_USP_UC_X_PrizeInventory_GetAll = "awa.usp_UC_X_PrizeInventory_GetAll";
        private const string AWA_USP_UC_X_PrizeType_GetAll = "AWA.usp_UC_X_PrizeType_GetAll";
        private const string AWA_usp_UC_X_PrizeFulfillmentType_GetAll = "AWA.usp_UC_X_PrizeFulfillmentType_GetAll";        
        private const string AWA_USP_UCXPRIZEINVENTORY_MRG = "AWA.usp_UCXPrizeInventory_mrg";
        private const string AWA_UC_X_PrizeInventory = "AWA.UC_X_PrizeInventory";       

        private const string ID = "@ID";
        private const string PrizeInventoryID = "@PrizeInventoryID";
        private const string Name = "@Name";
        private const string Description = "@Description";
        private const string PrizeType = "@PrizeType";
        private const string FulfillmentType = "@FulfillmentType";
        private const string MaxRedeemPerEvent = "@MaxRedeemPerEvent";
        private const string Value = "@Value";
        private const string ExtermalItemID = "@ExtermalItemID";
        private const string RequiredCost = "@RequiredCost";
        private const string RequiredBucketTypeID = "@RequiredBucketTypeID";
        private const string RequiredBucketViewID = "@RequiredBucketViewID";
        private const string ActualCost = "@ActualCost";
        private const string ActualBucketTypeID = "@ActualBucketTypeID";
        private const string ActualBucketViewID = "@ActualBucketViewID";
        private const string OnHandNoLimit = "@OnHandNoLimit";
        private const string OnHandCount = "@OnHandCount";
        private const string DropShipNoLimit = "@DropShipNoLimit";
        private const string DropShipCount = "@DropShipCount";
        private const string SplitCount = "@SplitCount";
        private const string CanSplit = "@CanSplit";
        private const string CanReturn = "@CanReturn";
        private const string PinValidate = "@PinValidate";
        private const string Active = "@Active";
        private const string CreatedBy = "@CreatedBy";
        private const string CreatedDate = "@CreatedDate";
        private const string UpdatedBy = "@UpdatedBy";
        private const string UpdatedDate = "@UpdatedDate";
        private const string Skip = "@Skip";
        private const string Top = "@Top";

        #endregion

        #region Constructor

        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public AwardsPrizeDetailDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }

        #endregion

        #region Get Data Operations

        /// <summary>
        /// Get Shipping Address
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DataSet GetShippingAddress(long id)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_PL_GetShippingAddress");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, id);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeRedemptionDAL", "ValidatePrizeRedemptions", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get Prize Details
        /// </summary>
        /// <param name="prizeDetailId" optional="True"></param>
        /// <param name="isActive"></param>
        /// <param name="pullforView"></param>
        /// <returns>List typeOf PrizeDetailEntity</returns>
        public List<PrizeDetailEntity> GetPrizeDetailList(string name, int skip, int top = 100, long? prizeDetailId = null, bool? isActive = null, bool pullforView = false)
        {
            var list = new List<PrizeDetailEntity>();
            DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USP_UC_X_PrizeInventory_GetAll);
            _db.AddInParameter(dbCommand, ID, DbType.Int64, prizeDetailId);
            _db.AddInParameter(dbCommand, Name, DbType.AnsiString, string.IsNullOrEmpty(Name) ? null : name);
            _db.AddInParameter(dbCommand, Active, DbType.Boolean, isActive);
            _db.AddInParameter(dbCommand, Skip, DbType.Int64, skip);
            _db.AddInParameter(dbCommand, Top, DbType.Int64, top);

            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new PrizeDetailEntity
                        {
                            ID = DataParser.GetSafeLong(reader, "ID", 0),
                            Name = DataParser.GetSafeString(reader, "Name", String.Empty),
                            Active = DataParser.GetSafeBool(reader, "Active", false),
                            ActualBucketViewId = DataParser.GetSafeShort(reader, "ActualBucketViewID", 0),
                            ActualCost = DataParser.GetSafeDecimal(reader, "ActualCost", 0),
                            CanReturn = DataParser.GetSafeBool(reader, "CanReturn", false),
                            PinValidate = DataParser.GetSafeBool(reader, "PinValidate", false),
                            CanSplit = DataParser.GetSafeBool(reader, "CanSplit", false),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.Now),
                            Description = DataParser.GetSafeString(reader, "Description", string.Empty),
                            DropShipCount = DataParser.GetSafeLong(reader, "DropShipCount", 0),
                            DropShipNoLimit = DataParser.GetSafeBool(reader, "DropShipNoLimit", false),
                            ExternalItemID = DataParser.GetSafeString(reader, "ExternalItemID", string.Empty),
                            FulfillmentType = DataParser.GetSafeLong(reader, "FulfillmentType", 0),
                            MaxRedeemPerEvent = DataParser.GetSafeLong(reader, "MaxRedeemPerEvent", 0),
                            OnHandCount = DataParser.GetSafeLong(reader, "OnHandCount", 0),
                            OnHandNoLimit = DataParser.GetSafeBool(reader, "OnHandNoLimit", false),
                            PrizeType = DataParser.GetSafeLong(reader, "PrizeType", 0),
                            RequiredBucketViewId = DataParser.GetSafeShort(reader, "RequiredBucketViewID", 0),
                            RequiredCost = DataParser.GetSafeDecimal(reader, "RequiredCost", 0),
                            SplitCount = DataParser.GetSafeLong(reader, "SplitCount", 0),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now),
                            Value = DataParser.GetSafeDecimal(reader, "Value", 0),
                            PrizeTypeName = DataParser.GetSafeString(reader, "PRIZETYPENAME", string.Empty),
                            FulfillmentTypeName = DataParser.GetSafeString(reader, "FULFILLMENTTYPENAME", string.Empty)
                        };
                        list.Add(data);
                    }
                }
               
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsPrizeDetailDAL", "GetPrizeDetailList", ex);
            }

            return list;
        }


        public List<PrizeDetailEntity> GetPrizeDetailList(long? prizeDetailId = null, bool? isActive = null, bool pullforView = false, int top = 100)
        {
            var list = new List<PrizeDetailEntity>();
            DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USP_UC_X_PrizeInventory_GetAll);
            _db.AddInParameter(dbCommand, ID, DbType.Int64, prizeDetailId);
            _db.AddInParameter(dbCommand, Name, DbType.AnsiString, null);           
            _db.AddInParameter(dbCommand, Active, DbType.Boolean, isActive);
            _db.AddInParameter(dbCommand, Top, DbType.Int32, top);
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new PrizeDetailEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            Name = DataParser.GetSafeString(reader, "Name", String.Empty),
                            Active = DataParser.GetSafeBool(reader, "Active", false),
                            ActualBucketViewId = DataParser.GetSafeInt16(reader, "ActualBucketViewID", 0),
                            ActualCost = DataParser.GetSafeDecimal(reader, "ActualCost", 0),
                            CanReturn = DataParser.GetSafeBool(reader, "CanReturn", false),
                            PinValidate = DataParser.GetSafeBool(reader, "PinValidate", false),
                            CanSplit = DataParser.GetSafeBool(reader, "CanSplit", false),
                            CreatedBy = DataParser.GetSafeString(reader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(reader, "CreatedDate", DateTime.Now),
                            Description = DataParser.GetSafeString(reader, "Description", string.Empty),
                            DropShipCount = DataParser.GetSafeLong(reader, "DropShipCount", 0),
                            DropShipNoLimit = DataParser.GetSafeBool(reader, "DropShipNoLimit", false),
                            ExternalItemID = DataParser.GetSafeString(reader, "ExternalItemID", string.Empty),
                            FulfillmentType = DataParser.GetSafeLong(reader, "FulfillmentType", 0),
                            MaxRedeemPerEvent = DataParser.GetSafeLong(reader, "MaxRedeemPerEvent", 0),
                            OnHandCount = DataParser.GetSafeLong(reader, "OnHandCount", 0),
                            OnHandNoLimit = DataParser.GetSafeBool(reader, "OnHandNoLimit", false),
                            PrizeType = DataParser.GetSafeLong(reader, "PrizeType", 0),
                            RequiredBucketViewId = DataParser.GetSafeInt16(reader, "RequiredBucketViewID", 0),
                            RequiredCost = DataParser.GetSafeDecimal(reader, "RequiredCost", 0),
                            SplitCount = DataParser.GetSafeLong(reader, "SplitCount", 0),
                            UpdatedBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.Now),
                            Value = DataParser.GetSafeDecimal(reader, "Value", 0),                            
                            PrizeTypeName = DataParser.GetSafeString(reader, "PRIZETYPENAME", string.Empty),
                            FulfillmentTypeName = DataParser.GetSafeString(reader, "FULFILLMENTTYPENAME", string.Empty)
                        };
                        list.Add(data);
                    }
                }

                if (pullforView)
                {
                    list.ForEach(x =>
                    {                      
                        x.FulfillmentTypeName =
                            Convert.ToString(
                                GetFulfillmentTypeInfo(Convert.ToInt16(x.FulfillmentType)).Tables[0].Rows[0]["Name"]);
                        x.PrizeTypeName = Convert.ToString(GetPrizeTypeInfo(x.PrizeType).Tables[0].Rows[0]["Name"]);
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsPrizeDetailDAL", "GetPrizeDetailList", ex);
            }

            return list;
        }

        public List<PrizeDetailEntity> GetAllPrizeDetailList()
        {
            var list = new List<PrizeDetailEntity>();
            DbCommand dbCommand = _db.GetStoredProcCommand("AWA.usp_UCXPrizeInventory_sel");           
            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new PrizeDetailEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            Name = DataParser.GetSafeString(reader, "Name", String.Empty),
                            Active = DataParser.GetSafeBool(reader, "Active", false) 
                        };
                        list.Add(data);
                    }
                }                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsPrizeDetailDAL", "GetPrizeDetailList", ex);
            }

            return list;
        }

        /// <summary>
        /// Get Prize Type
        /// </summary>
        /// <param name="prizeTypeId" optional="True"></param>
        /// <param name="prizeTypeName" optional="True"></param>
        /// <param name="isActive" optional="True"></param>
        /// <returns>DataSet</returns>
        public DataSet GetPrizeTypeInfo(long? prizeTypeId = null, string prizeTypeName = null, bool? isActive = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand(AWA_USP_UC_X_PrizeType_GetAll);
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, prizeTypeId);
                db.AddInParameter(dbCommand, Name, DbType.AnsiString, prizeTypeName);
                db.AddInParameter(dbCommand, Active, DbType.Boolean, isActive);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsPrizeDetailDAL", "GetPrizeTypeInfo", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get Prize FulFillment Type
        /// </summary>
        /// <param name="fulfillmentTypeId" optional="True"></param>
        /// <param name="fulfillmentCode" optional="True"></param>
        /// <param name="fulfillmentTypeName" optional="True"></param>
        /// <param name="isActive" optional="True"></param>
        /// <returns>DataSet</returns>
        public DataSet GetFulfillmentTypeInfo(int? fulfillmentTypeId = null, string fulfillmentCode = null,
            string fulfillmentTypeName = null, bool? isActive = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand(AWA_usp_UC_X_PrizeFulfillmentType_GetAll);
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, fulfillmentTypeId);
                db.AddInParameter(dbCommand, Name, DbType.AnsiString, fulfillmentTypeName);
                db.AddInParameter(dbCommand, "@FulfillmentCode", DbType.AnsiString, fulfillmentCode);
                db.AddInParameter(dbCommand, Active, DbType.Boolean, isActive);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsPrizeDetailDAL", "GetFulfillmentTypeInfo", ex);
            }
            return ds;
        }
        
        #endregion

        #region Insert/Update/Delete Operations


        /// <summary>
        /// Update Shipping Address
        /// </summary>
        /// <param name="prizeRedemptionDetail"></param>
        public void UpdateShippingAddress(PrizeRedemptionDetail prizeRedemptionDetail)
        {
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_PL_PrizeRedemptionDetail_UpdateShippingAddress");

                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, prizeRedemptionDetail.ID);
                _db.AddInParameter(dbCommand, "@Address1", DbType.AnsiString, prizeRedemptionDetail.Address1);
                _db.AddInParameter(dbCommand, "@Address2", DbType.AnsiString, prizeRedemptionDetail.Address2);
                _db.AddInParameter(dbCommand, "@Address3", DbType.AnsiString, prizeRedemptionDetail.Address3);
                _db.AddInParameter(dbCommand, "@City", DbType.AnsiString, prizeRedemptionDetail.City);
                _db.AddInParameter(dbCommand, "@State", DbType.AnsiString, prizeRedemptionDetail.State);
                _db.AddInParameter(dbCommand, "@PostalCode", DbType.AnsiString, prizeRedemptionDetail.PostalCode);
                _db.AddInParameter(dbCommand, "@Country", DbType.AnsiString, prizeRedemptionDetail.Country);
                _db.AddInParameter(dbCommand, "@PhoneNumber", DbType.AnsiString, prizeRedemptionDetail.PhoneNumber);
                _db.AddInParameter(dbCommand, "@Email", DbType.AnsiString, prizeRedemptionDetail.Email);
                _db.AddInParameter(dbCommand, "@Updatedby", DbType.AnsiString, prizeRedemptionDetail.CreatedBy);
                DataSet ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeRedemptionDAL", "UpdateShippingAddress", ex);
            }
        }

        /// <summary>
        /// Insert/Update/Del Prize Definition
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>       

        public long InsertUpdatePrizeDetail(PrizeDetailEntity entity)
        {
            long saved = 1;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USP_UCXPRIZEINVENTORY_MRG))
                    {
                        PopulatePrizeCommand(entity, dbCommand);
                        if (entity.ID > 0)
                        {
                            _db.AddInParameter(dbCommand, PrizeInventoryID, DbType.Int64, entity.ID);
                            _db.AddInParameter(dbCommand, UpdatedBy, DbType.AnsiString, entity.UpdatedBy);
                            _db.AddInParameter(dbCommand, UpdatedDate, DbType.DateTime, entity.UpdatedDate);
                        }
                        else
                        {
                            _db.AddInParameter(dbCommand, CreatedBy, DbType.AnsiString, entity.CreatedBy);
                            _db.AddInParameter(dbCommand, CreatedDate, DbType.DateTime, entity.CreatedDate);
                        }

                        saved = _db.ExecuteNonQuery(dbCommand);                       
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "AwardPrizeDetailDAL", ex.ToString());
                saved = 0;
            }

            return saved;
        }


        private void PopulatePrizeCommand(PrizeDetailEntity entity, System.Data.Common.DbCommand dbCommand)
        {
            _db.AddInParameter(dbCommand, Name, DbType.AnsiString, entity.Name);
            _db.AddInParameter(dbCommand, Description, DbType.AnsiString, entity.Description);
            _db.AddInParameter(dbCommand, PrizeType, DbType.Int64, entity.PrizeType);
            _db.AddInParameter(dbCommand, FulfillmentType, DbType.Int64, entity.FulfillmentType);
            _db.AddInParameter(dbCommand, MaxRedeemPerEvent, DbType.Int64, entity.MaxRedeemPerEvent);
            _db.AddInParameter(dbCommand, Value, DbType.Decimal, entity.Value);
            _db.AddInParameter(dbCommand, ExtermalItemID, DbType.AnsiString, entity.ExternalItemID);
            _db.AddInParameter(dbCommand, RequiredCost, DbType.Decimal, entity.RequiredCost);
            _db.AddInParameter(dbCommand, RequiredBucketViewID, DbType.Int64, entity.RequiredBucketViewId);
            _db.AddInParameter(dbCommand, ActualCost, DbType.Decimal, entity.ActualCost);
            _db.AddInParameter(dbCommand, ActualBucketViewID, DbType.Int64, entity.ActualBucketViewId);
            _db.AddInParameter(dbCommand, OnHandNoLimit, DbType.Boolean, entity.OnHandNoLimit);
            _db.AddInParameter(dbCommand, OnHandCount, DbType.Int64, entity.OnHandCount);
            _db.AddInParameter(dbCommand, DropShipNoLimit, DbType.Boolean, entity.DropShipNoLimit);
            _db.AddInParameter(dbCommand, DropShipCount, DbType.Int64, entity.DropShipCount);
            _db.AddInParameter(dbCommand, SplitCount, DbType.Int64, entity.SplitCount);
            _db.AddInParameter(dbCommand, CanSplit, DbType.Boolean, entity.CanSplit);
            _db.AddInParameter(dbCommand, CanReturn, DbType.Boolean, entity.CanReturn);
            _db.AddInParameter(dbCommand, PinValidate, DbType.Boolean, entity.PinValidate);
            _db.AddInParameter(dbCommand, Active, DbType.Boolean, entity.Active);
        }      
       

        #endregion

        #region CSV Upload

        /// <summary>
        /// Get CSV Data to DataTable With Column as First Row
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public DataTable CsvToDataTableWithHeader(string filePath)
        {
            var csvDataTable = new DataTable();
            try
            {
                String[] csvData = File.ReadAllLines(filePath);
                if (csvData.Length == 0)
                {
                    throw new Exception("CSV File Appears to be Empty");
                }
                String[] headings = csvData[0].Split(',');
                const int index = 1;

                csvDataTable.Columns.AddRange(
                    headings.Join(typeof(PrizeDetailEntity).GetProperties(), x => x.Replace(" ", "_").ToLower(),
                        y => y.Name.ToLower(),
                        (x, y) => new DataColumn(y.Name, y.PropertyType)).ToArray());

                for (int i = index; i < csvData.Length; i++)
                {
                    DataRow row = csvDataTable.NewRow();
                    for (int j = 0; j < headings.Length; j++)
                    {
                        if (csvDataTable.Columns[j].DataType == (typeof(bool)))
                            row[j] = Convert.ToBoolean(Convert.ToInt32(csvData[i].Split(',')[j]));
                        else
                            row[j] = csvData[i].Split(',')[j];
                    }
                    csvDataTable.Rows.Add(row);
                }
                csvDataTable.Columns.Add("Active", typeof(bool));
                csvDataTable.Columns.Add("CreatedBy", typeof(string));
                csvDataTable.Columns.Add("CreatedDate", typeof(DateTime));
                foreach (DataRow dr in csvDataTable.Rows)
                {
                    dr["Active"] = true;
                    dr["CreatedBy"] = "";
                    dr["CreatedDate"] = DateTime.Now;
                }
                csvDataTable.AcceptChanges();
                //return the CSV DataTable
                File.Delete(filePath);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsPrizeDetailDAL", "CsvToDataTable", ex);
            }
            return csvDataTable;
        }

        /// <summary>
        /// Get CSV Data to DataTable With No column name
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public DataTable CsvToDataTableNoHeader(string filePath)
        {          
            var csvDataTable = CreateValidDatatable();
            try
            {
                String[] csvData = File.ReadAllLines(filePath);
                if (csvData.Length == 0)
                {
                    throw new Exception("CSV File Appears to be Empty");
                }

                String[] headings = csvData[0].Split(',');
                const int index = 1;
                
                for (int i = index; i < csvData.Length; i++)
                {
                    DataRow row = csvDataTable.NewRow();
                    bool converted = false;
                    string[] colData = csvData[i].Split(',');

                    for (int j = 0; j < headings.Length; j++)
                    {
                        Type typeOfColumn = csvDataTable.Columns[j].DataType;
                        object outValue = "";
                        converted = colData[j].TryParse(typeOfColumn, out outValue);
                        if (converted == true)
                        {
                            row[j] = outValue;
                        }
                        else
                        {
                            throw new Exception("Invalid file format. Check value at row " + i.ToString() + " Column-" + j.ToString());
                        }
                    }

                    //if converted is false that means any of the value coudn't be converted correctedly 
                    if (converted)
                    {
                        csvDataTable.Rows.Add(row);
                    }

                }
                csvDataTable.AcceptChanges();
                //return the CSV DataTable
                File.Delete(filePath);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AwardsPrizeDetailDAL", "CsvToDataTable", ex);
                throw ex;
            }
            return csvDataTable;
        }

        private DataTable CreateValidDatatable()
        {
            var csvDataTable = new DataTable();
            csvDataTable.Columns.Add("Name", typeof(string));
            csvDataTable.Columns.Add("Description", typeof(string));
            csvDataTable.Columns.Add("PrizeType", typeof(string));
            csvDataTable.Columns.Add("FulfillmentType", typeof(string));
            csvDataTable.Columns.Add("MaxRedeemPerEvent", typeof(long));
            csvDataTable.Columns.Add("Value", typeof(decimal));
            csvDataTable.Columns.Add("ExternalItemID", typeof(string));
            csvDataTable.Columns.Add("RequiredCost", typeof(decimal));
            csvDataTable.Columns.Add("RequiredBucketViewName", typeof(string));
            csvDataTable.Columns.Add("ActualCost", typeof(decimal));
            csvDataTable.Columns.Add("ActualBucketViewName", typeof(string));
            csvDataTable.Columns.Add("OnHandNoLimit", typeof(bool));
            csvDataTable.Columns.Add("OnHandCount", typeof(long));
            csvDataTable.Columns.Add("DropShipNoLimit", typeof(bool));
            csvDataTable.Columns.Add("DropShipCount", typeof(long));
            csvDataTable.Columns.Add("SplitCount", typeof(long));
            csvDataTable.Columns.Add("CanSplit", typeof(bool));
            csvDataTable.Columns.Add("CanReturn", typeof(bool));
            csvDataTable.Columns.Add("Active", typeof(bool));
            csvDataTable.Columns.Add("CreatedBy", typeof(string));
            csvDataTable.Columns.Add("CreatedDate", typeof(DateTime));
            csvDataTable.Columns.Add("PinValidate", typeof(bool));
            return csvDataTable;
        }

        public string IsPrizeDataValid(DataTable dtPrizes)
        {
            string error = string.Empty;
            var validDatatable = CreateValidDatatable();
            for (int i = 0; i < dtPrizes.Rows.Count; i++)
            {
                bool converted = false;

                for (int j = 0; j < dtPrizes.Columns.Count; j++)
                {
                    Type typeOfColumn = validDatatable.Columns[j].DataType;
                    object outValue = "";
                    converted = dtPrizes.Rows[i][j].ToString().TryParse(typeOfColumn, out outValue);
                    if (converted == true)
                    {
                        dtPrizes.Rows[i][j] = outValue;
                    }
                    else
                    {
                        error = "Invalid file format. Check value at row " +  i.ToString() + " Column - " + j.ToString();
                        break;                       
                    }
                }

            }

            return error;
        }
        /// <summary>
        /// Bulk Upload Prize definition to Database from CSV and Xlsx
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>   

        public void InsertPrizeDetailsInBulk(DataTable lstPrizeDetails)
        {                      
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;
            using (var objSqlCon = new SqlConnection(strConnectionString))
            {
                try
                {                   
                    using (var objBulkCopy = new SqlBulkCopy(objSqlCon.ConnectionString))
                    {
                        objBulkCopy.DestinationTableName = AWA_UC_X_PrizeInventory;
                        objBulkCopy.ColumnMappings.Add("Name", "Name");
                        objBulkCopy.ColumnMappings.Add("Description", "Description");
                        objBulkCopy.ColumnMappings.Add("PrizeType", "PrizeType");
                        objBulkCopy.ColumnMappings.Add("FulfillmentType", "FulfillmentType");
                        objBulkCopy.ColumnMappings.Add("MaxRedeemPerEvent", "MaxRedeemPerEvent");
                        objBulkCopy.ColumnMappings.Add("Value", "Value");
                        objBulkCopy.ColumnMappings.Add("ExternalItemID", "ExternalItemID");
                        objBulkCopy.ColumnMappings.Add("RequiredCost", "RequiredCost");
                        objBulkCopy.ColumnMappings.Add("RequiredBucketViewID", "RequiredBucketViewID");
                        objBulkCopy.ColumnMappings.Add("ActualCost", "ActualCost");
                        objBulkCopy.ColumnMappings.Add("ActualBucketViewID", "ActualBucketViewID");
                        objBulkCopy.ColumnMappings.Add("OnHandNoLimit", "OnHandNoLimit");
                        objBulkCopy.ColumnMappings.Add("OnHandCount", "OnHandCount");
                        objBulkCopy.ColumnMappings.Add("DropShipNoLimit", "DropShipNoLimit");
                        objBulkCopy.ColumnMappings.Add("DropShipCount", "DropShipCount");
                        objBulkCopy.ColumnMappings.Add("SplitCount", "SplitCount");
                        objBulkCopy.ColumnMappings.Add("CanSplit", "CanSplit");
                        objBulkCopy.ColumnMappings.Add("CanReturn", "CanReturn");
                        objBulkCopy.ColumnMappings.Add("CreatedDate", "CreatedDate");
                        objBulkCopy.ColumnMappings.Add("CreatedBy", "CreatedBy");
                        objBulkCopy.ColumnMappings.Add("Active", "Active");
                        objBulkCopy.ColumnMappings.Add("PinValidate", "PinValidate");
                        objBulkCopy.WriteToServer(lstPrizeDetails);                        
                    }
                }
                catch (Exception ex)
                {                    
                    _logger.InsertLog("AwardsPrizeDetailDAL", "InsertPrizeDetailsInBulk", ex);                   
                }
                finally
                {
                    objSqlCon.Close();
                }                
            }
        }
        #endregion

    }  

    public static class StringExtension
    {
        public static bool TryParse(this string value, Type targetType, out object convertedValue)
        {

            //var targetType = typeof(T);
            if (targetType == typeof(string))
            {
                convertedValue = value;
                return true;
            }
            if (targetType == typeof(bool))
            {
                if (value == "0" || value == "N" || value == "F") value = "False";
                else if (value == "1" || value == "Y" || value == "T") value = "True";

            }

            Type[] argTypes = { typeof(string), targetType.MakeByRefType() };
            var tryParseMethod = targetType.GetMethod("TryParse", argTypes);
            if (tryParseMethod == null)
            {
                convertedValue = value;
                return false;
            }

            object[] args = { value, null };
            var successfulParse = (bool)tryParseMethod.Invoke(null, args);
            if (!successfulParse)
            {
                convertedValue = value;
                return false;
            }

            convertedValue = args[1];
            return true;
        }
    }
}