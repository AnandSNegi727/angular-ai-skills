using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using System.Data.SqlTypes;
using System.Text.RegularExpressions;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{

    /// <summary>
    /// OperatorsDal
    /// </summary>
    public class OperatorsDal
    {
        /// <summary>
        /// The xc CNN string
        /// </summary>
        private const string XcCnnString = "HALOCoreCnnString";
       

        /// <summary>
        /// The type id.
        /// </summary>
        public const string TYPE_ID = "ID";
        /// <summary>
        /// The type name.
        /// </summary>
        public const string TYPE_NAME = "Name";
        /// <summary>
        /// The type active.
        /// </summary>
        public const string ACTIVE = "Active";

        /// <summary>
        /// Gets the operators summary.
        /// </summary>
        /// <returns></returns>
        public DataTable GetOperatorsSummary()
        {
            DataSet dsOperatorSummary = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetOperatorsSummary]");

            try
            {
                dsOperatorSummary = db.ExecuteDataSet(dbCommand);
                if (dsOperatorSummary != null && dsOperatorSummary.Tables != null && dsOperatorSummary.Tables.Count > 0)
                {
                    dt = dsOperatorSummary.Tables[0];
                    if (dsOperatorSummary != null && dsOperatorSummary.Tables != null && dsOperatorSummary.Tables.Count > 0)
                    {
                        dt = dsOperatorSummary.Tables[0];
                        foreach (DataRow row in dt.Rows)
                        {
                            row["PrimaryPhone"] = row["PrimaryPhone"] == DBNull.Value || string.IsNullOrWhiteSpace(row["PrimaryPhone"].ToString())
                                ? string.Empty : Regex.Replace(row["PrimaryPhone"].ToString(), @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
                        }
                    } 
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetContactTypeStatus", "EnrollmentDAL", ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Gets the operator details.
        /// </summary>
        /// <param name="operatorId">The operator identifier.</param>
        /// <returns></returns>
        public Operator GetOperatorDetails(long operatorId)
        {
            Operator operatorObj = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetOperatorById]");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, operatorId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            operatorObj = new Operator();
                            operatorObj.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                            operatorObj.PropertyID = DataParser.GetSafeString(dataReader, "PropertyID", string.Empty);
                            //operatorObj.PropertyName = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty);
                            operatorObj.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                            operatorObj.VendorNumber = DataParser.GetSafeString(dataReader, "VendorNumber", string.Empty);
                            operatorObj.ContactName1 = DataParser.GetSafeString(dataReader, "ContactName1", string.Empty);
                            operatorObj.ContactName2 = DataParser.GetSafeString(dataReader, "ContactName2", string.Empty);
                            operatorObj.PrimaryPhone = DataParser.GetSafeString(dataReader, "PrimaryPhone", string.Empty);
                            operatorObj.MainCity = DataParser.GetSafeString(dataReader, "MainCity", string.Empty);
                            operatorObj.OperatorTypeID = DataParser.GetSafeLong(dataReader, "OperatorTypeID", 0);
                            operatorObj.MainAddressID = DataParser.GetSafeLong(dataReader, "MainAddressID", 0);
                            operatorObj.MainZip = DataParser.GetSafeString(dataReader, "MainZip", string.Empty);
                            operatorObj.InvoiceAddressID = DataParser.GetSafeLong(dataReader, "InvoiceAddressID", 0);
                            operatorObj.InvoiceAddressSameAsMain = DataParser.GetSafeBool(dataReader, "InvoiceAddressSameAsMain", false);
                            operatorObj.InvoiceTo = DataParser.GetSafeString(dataReader, "InvoiceTo", string.Empty);
                            operatorObj.EmailAddress = DataParser.GetSafeString(dataReader, "EmailAddress", string.Empty);
                            operatorObj.AltPhone = DataParser.GetSafeString(dataReader, "AltPhone", string.Empty);
                            operatorObj.EmergencyPhone = DataParser.GetSafeString(dataReader, "EmergencyPhone", string.Empty);
                            operatorObj.Fax = DataParser.GetSafeString(dataReader, "Fax", string.Empty);
                            operatorObj.Comments = DataParser.GetSafeString(dataReader, "Comments", string.Empty);
                            operatorObj.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            operatorObj.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                            operatorObj.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                            operatorObj.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                            operatorObj.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                            operatorObj.OperatorName = DataParser.GetSafeString(dataReader, "OperatorName", string.Empty);
                            operatorObj.MainAddress1 = DataParser.GetSafeString(dataReader, "MainAddress1", string.Empty);
                            operatorObj.MainAddress2 = DataParser.GetSafeString(dataReader, "MainAddress2", string.Empty);
                            operatorObj.MainAddress3 = DataParser.GetSafeString(dataReader, "MainAddress3", string.Empty);
                            operatorObj.MainCity = DataParser.GetSafeString(dataReader, "MainCity", string.Empty);
                            operatorObj.MainState = DataParser.GetSafeString(dataReader, "MainState", string.Empty);
                            operatorObj.MainCountryID = DataParser.GetSafeLong(dataReader, "MainCountryID", 0);

                            operatorObj.InvoiceAddress1 = DataParser.GetSafeString(dataReader, "InvoiceAddress1", string.Empty);
                            operatorObj.InvoiceAddress2 = DataParser.GetSafeString(dataReader, "InvoiceAddress2", string.Empty);
                            operatorObj.InvoiceAddress3 = DataParser.GetSafeString(dataReader, "InvoiceAddress3", string.Empty);
                            operatorObj.InvoiceCity = DataParser.GetSafeString(dataReader, "InvoiceCity", string.Empty);
                            operatorObj.InvoiceState = DataParser.GetSafeString(dataReader, "InvoiceState", string.Empty);
                            operatorObj.InvoiceCountryID = DataParser.GetSafeLong(dataReader, "InvoiceCountryID", 0);
                            operatorObj.InvoiceZip = DataParser.GetSafeString(dataReader, "InvoiceZip", string.Empty);
                            operatorObj.Tax = DataParser.GetSafeDecimal(dataReader, "Tax", 0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOperatorDetails", "OperatorDAL", ex.Message);
            }
            return operatorObj;
        }


        /// <summary>
        /// Updates the operator details.
        /// </summary>
        /// <param name="operatorObj">The operator object.</param>
        public void UpdateOperatorDetails(Operator operatorObj)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateOperator]");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, operatorObj.ID);
            db.AddInParameter(dbCommand, "@MainAddressID", DbType.Int64, operatorObj.MainAddressID);
            if (operatorObj.InvoiceAddressID != -1)
            {
                db.AddInParameter(dbCommand, "@InvoiceAddressID", DbType.Int64, operatorObj.InvoiceAddressID);
            }
            else
            {
                db.AddInParameter(dbCommand, "@InvoiceAddressID", DbType.Int64, DBNull.Value);
            }

            PopulateCommandParams(operatorObj, db, dbCommand);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOperatorDetails", "OperatorDAL", ex.Message);
            }
        }

        /// <summary>
        /// Inserts the operator details.
        /// </summary>
        /// <param name="operatorObj">The operator object.</param>
        /// <returns></returns>
        public long InsertOperatorDetails(Operator operatorObj)
        {
            long operatorId = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertOperator]");
            PopulateCommandParams(operatorObj, db, dbCommand);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.String, operatorObj.CreatedDate != DateTime.MinValue ? operatorObj.CreatedDate : SqlDateTime.MinValue.Value);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, operatorObj.CreatedBy);
            try
            {
                operatorId = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOperatorDetails", "OperatorDAL", ex.Message);
            }
            return operatorId;
        }

        /// <summary>
        /// Populates the command parameters.
        /// </summary>
        /// <param name="operatorObj">The operator object.</param>
        /// <param name="db">The database.</param>
        /// <param name="dbCommand">The database command.</param>
        private void PopulateCommandParams(Operator operatorObj, Database db, System.Data.Common.DbCommand dbCommand)
        {

            db.AddInParameter(dbCommand, "@Name", DbType.String, operatorObj.Name);
            db.AddInParameter(dbCommand, "@VendorNumber", DbType.String, operatorObj.VendorNumber);
            db.AddInParameter(dbCommand, "@OperatorTypeID", DbType.Int64, operatorObj.OperatorTypeID);
            db.AddInParameter(dbCommand, "@InvoiceAddressSameAsMain", DbType.Boolean, operatorObj.InvoiceAddressSameAsMain);
            db.AddInParameter(dbCommand, "@ContactName1", DbType.String, operatorObj.ContactName1);
            db.AddInParameter(dbCommand, "@ContactName2", DbType.String, operatorObj.ContactName2);
            db.AddInParameter(dbCommand, "@InvoiceTo", DbType.String, operatorObj.InvoiceTo);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, operatorObj.EmailAddress);
            db.AddInParameter(dbCommand, "@PrimaryPhone", DbType.String, operatorObj.PrimaryPhone);
            db.AddInParameter(dbCommand, "@AltPhone", DbType.String, operatorObj.AltPhone);
            db.AddInParameter(dbCommand, "@Fax", DbType.String, operatorObj.Fax);
            db.AddInParameter(dbCommand, "@EmergencyPhone", DbType.String, operatorObj.EmergencyPhone);
            db.AddInParameter(dbCommand, "@Comments", DbType.String, operatorObj.Comments);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, operatorObj.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, operatorObj.UpdatedBy);


            db.AddInParameter(dbCommand, "@Address1_invoice", DbType.String, operatorObj.InvoiceAddress1);
            db.AddInParameter(dbCommand, "@Address2_invoice", DbType.String, operatorObj.InvoiceAddress2);
            db.AddInParameter(dbCommand, "@Address3_invoice", DbType.String, operatorObj.InvoiceAddress3);
            db.AddInParameter(dbCommand, "@City_invoice", DbType.String, operatorObj.InvoiceCity);
            db.AddInParameter(dbCommand, "@CountryID_invoice", DbType.Int64, operatorObj.InvoiceCountryID);
            db.AddInParameter(dbCommand, "@State_invoice", DbType.String, operatorObj.InvoiceState);
            db.AddInParameter(dbCommand, "@Zip_Invoice", DbType.String, operatorObj.InvoiceZip);

            db.AddInParameter(dbCommand, "@Address1_Main", DbType.String, operatorObj.MainAddress1);
            db.AddInParameter(dbCommand, "@Address2_Main", DbType.String, operatorObj.MainAddress2);
            db.AddInParameter(dbCommand, "@Address3_Main", DbType.String, operatorObj.MainAddress3);
            db.AddInParameter(dbCommand, "@City_Main", DbType.String, operatorObj.MainCity);
            db.AddInParameter(dbCommand, "@CountryID_Main", DbType.Int64, operatorObj.MainCountryID);
            db.AddInParameter(dbCommand, "@State_Main", DbType.String, operatorObj.MainState);
            db.AddInParameter(dbCommand, "@Zip_Main", DbType.String, operatorObj.MainZip);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.String, operatorObj.PropertyID);
            db.AddInParameter(dbCommand, "@Tax", DbType.Decimal, operatorObj.Tax);
        }

        /// <summary>
        /// Gets all operator types.
        /// </summary>
        /// <returns></returns>
        public List<OperatorType> GetAllOperatorTypes()
        {
            List<OperatorType> operatorTypeList = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetAllOperatorType]");

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        operatorTypeList = new List<OperatorType>();
                        while (dataReader.Read())
                        {
                            OperatorType operatorTypeObj = new OperatorType();
                            operatorTypeObj.ID = DataParser.GetSafeLong(dataReader, TYPE_ID, 0);
                            operatorTypeObj.Name = DataParser.GetSafeString(dataReader, TYPE_NAME, string.Empty);
                            operatorTypeObj.Active = DataParser.GetSafeBool(dataReader, ACTIVE, false);
                            operatorTypeList.Add(operatorTypeObj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllOperatorTypes", "OperatorDAL", ex.Message);
            }
            return operatorTypeList;
        }
    }
}
