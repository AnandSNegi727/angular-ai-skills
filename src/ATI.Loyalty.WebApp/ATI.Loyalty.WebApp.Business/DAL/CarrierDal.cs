using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using HA.HALo.WebApp.Utitlity;
using HA.HALo.WebApp.Business;
using System.Text.RegularExpressions;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    /// <summary>
    /// CarrierDal
    /// </summary>
    public class CarrierDal
    {
        /// <summary>
        /// Gets the carrier summary.
        /// </summary>
        /// <returns></returns>
        public DataTable GetCarrierSummary()
        {
            DataSet dsCarrierSummary = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetCarrierSummary]");

            try
            {
                dsCarrierSummary = db.ExecuteDataSet(dbCommand);
                if (dsCarrierSummary != null && dsCarrierSummary.Tables != null && dsCarrierSummary.Tables.Count > 0)
                {
                    dt = dsCarrierSummary.Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        row["ContactNumber"] = row["ContactNumber"] == DBNull.Value || string.IsNullOrWhiteSpace(row["ContactNumber"].ToString())
                            ? string.Empty : Regex.Replace(row["ContactNumber"].ToString(), @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
                    }
                } 
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCarrierSummary", "CarrierDal", ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Gets the carrier details.
        /// </summary>
        /// <param name="carrierId">The carrier identifier.</param>
        /// <returns></returns>
        public Carrier GetCarrierDetails(long carrierId)
        {
            Carrier carrierObj = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetCarrier]");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, carrierId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            carrierObj = new Carrier();
                            carrierObj.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                            carrierObj.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                            carrierObj.MainAddressID = DataParser.GetSafeLong(dataReader, "MainAddressID", 0);
                            carrierObj.InvoiceAddressID = DataParser.GetSafeLong(dataReader, "InvoiceAddressID", 0);
                            carrierObj.MainAddress1 = DataParser.GetSafeString(dataReader, "MainAddress1", string.Empty);
                            carrierObj.MainAddress2 = DataParser.GetSafeString(dataReader, "MainAddress2", string.Empty);
                            carrierObj.MainAddress3 = DataParser.GetSafeString(dataReader, "MainAddress3", string.Empty);
                            carrierObj.MainCity = DataParser.GetSafeString(dataReader, "MainCity", string.Empty);
                            carrierObj.MainState = DataParser.GetSafeString(dataReader, "MainState", string.Empty);
                            carrierObj.MainCountryID = DataParser.GetSafeLong(dataReader, "MainCountryID", 0);
                            carrierObj.InvoiceAddress1 = DataParser.GetSafeString(dataReader, "InvoiceAddress1", string.Empty);
                            carrierObj.InvoiceAddress2 = DataParser.GetSafeString(dataReader, "InvoiceAddress2", string.Empty);
                            carrierObj.InvoiceAddress3 = DataParser.GetSafeString(dataReader, "InvoiceAddress3", string.Empty);
                            carrierObj.InvoiceCity = DataParser.GetSafeString(dataReader, "InvoiceCity", string.Empty);
                            carrierObj.InvoiceState = DataParser.GetSafeString(dataReader, "InvoiceState", string.Empty);
                            carrierObj.InvoiceCountryID = DataParser.GetSafeLong(dataReader, "InvoiceCountryId", 0);
                            carrierObj.InvoiceAddressSameAsMain = DataParser.GetSafeBool(dataReader, "InvoiceAddressSameAsMain", false);
                            carrierObj.ContactName1 = DataParser.GetSafeString(dataReader, "ContactName1", string.Empty);
                            carrierObj.ContactName2 = DataParser.GetSafeString(dataReader, "ContactName2", string.Empty);
                            carrierObj.InvoiceZip = DataParser.GetSafeString(dataReader, "InvoiceZip", string.Empty);
                            carrierObj.PropertyID = DataParser.GetSafeString(dataReader, "PropertyID", string.Empty);
                            carrierObj.InvoiceTo = DataParser.GetSafeString(dataReader, "InvoiceTo", string.Empty);
                            carrierObj.EmailAddress = DataParser.GetSafeString(dataReader, "EmailAddress", string.Empty);
                            carrierObj.PrimaryPhone = DataParser.GetSafeString(dataReader, "PrimaryPhone", string.Empty);
                            carrierObj.AltPhone = DataParser.GetSafeString(dataReader, "AltPhone", string.Empty);
                            carrierObj.EmergencyPhone = DataParser.GetSafeString(dataReader, "EmergencyPhone", string.Empty);
                            carrierObj.Fax = DataParser.GetSafeString(dataReader, "Fax", string.Empty);
                            carrierObj.ZipCode = DataParser.GetSafeString(dataReader, "ZipCode", string.Empty);
                            carrierObj.Comments = DataParser.GetSafeString(dataReader, "Comments", string.Empty);
                            carrierObj.LicenseNumber = DataParser.GetSafeString(dataReader, "LicenseNumber", string.Empty);
                            carrierObj.InsuranceNumber = DataParser.GetSafeString(dataReader, "InsuranceNumber", string.Empty);
                            carrierObj.InsuranceExpiration = DataParser.GetNullableDateTime(dataReader, "InsuranceExpiration", null);
                            carrierObj.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            carrierObj.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                            carrierObj.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                            carrierObj.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                            carrierObj.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCarrierDetails", "CarrierDal", ex.Message);
            }
            return carrierObj;
        }

        /// <summary>
        /// Inserts the carrier details.
        /// </summary>
        /// <param name="carrierObj">The carrier object.</param>
        /// <returns></returns>
        public long InsertCarrierDetails(Carrier carrierObj)
        {
            long carrierId = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertCarrier]");
            PopulateCommandParams(carrierObj, db, dbCommand);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, carrierObj.CreatedBy);
            try
            {
                carrierId = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOperatorDetails", "CarrierDal", ex.Message);
            }
            return carrierId;
        }


        /// <summary>
        /// Updates the carrier details.
        /// </summary>
        /// <param name="carrierObj">The carrier object.</param>
        public void UpdateCarrierDetails(Carrier carrierObj)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateCarrier]");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, carrierObj.ID);
            db.AddInParameter(dbCommand, "@MainAddressID", DbType.Int64, carrierObj.MainAddressID);
            if (carrierObj.InvoiceAddressID != -1)
            {
                db.AddInParameter(dbCommand, "@InvoiceAddressID", DbType.Int64, carrierObj.InvoiceAddressID);
            }
            else
            {
                db.AddInParameter(dbCommand, "@InvoiceAddressID", DbType.Int64, DBNull.Value);
            }
          //  db.AddInParameter(dbCommand, "@InvoiceAddressID", DbType.Int64, carrierObj.InvoiceAddressID);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, carrierObj.UpdatedBy);
            PopulateCommandParams(carrierObj, db, dbCommand);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateCarrierDetails", "CarrierDal", ex.Message);
            }
        }

        /// <summary>
        /// Populates the command parameters.
        /// </summary>
        /// <param name="carrierObj">The carrier object.</param>
        /// <param name="db">The database.</param>
        /// <param name="dbCommand">The database command.</param>
        private void PopulateCommandParams(Carrier carrierObj, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@Name", DbType.String, carrierObj.Name);
            db.AddInParameter(dbCommand, "@InvoiceAddressSameAsMain", DbType.Boolean, carrierObj.InvoiceAddressSameAsMain);
            db.AddInParameter(dbCommand, "@ContactName1", DbType.String, carrierObj.ContactName1);
            db.AddInParameter(dbCommand, "@ContactName2", DbType.String, carrierObj.ContactName2);
            db.AddInParameter(dbCommand, "@InvoiceTo", DbType.String, carrierObj.InvoiceTo);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, carrierObj.EmailAddress);
            db.AddInParameter(dbCommand, "@PrimaryPhone", DbType.String, carrierObj.PrimaryPhone);
            db.AddInParameter(dbCommand, "@AltPhone", DbType.String, carrierObj.AltPhone);
            db.AddInParameter(dbCommand, "@EmergencyPhone", DbType.String, carrierObj.EmergencyPhone);
            db.AddInParameter(dbCommand, "@Fax", DbType.String, carrierObj.Fax);
            db.AddInParameter(dbCommand, "@LicenseNumber", DbType.String, carrierObj.LicenseNumber);
            db.AddInParameter(dbCommand, "@InsuranceNumber", DbType.String, carrierObj.InsuranceNumber);
            db.AddInParameter(dbCommand, "@InsuranceExpiration", DbType.DateTime, carrierObj.InsuranceExpiration);
            db.AddInParameter(dbCommand, "@Comments", DbType.String, carrierObj.Comments);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, carrierObj.Active);
            
            db.AddInParameter(dbCommand, "@InvoiceAddress1", DbType.String, carrierObj.InvoiceAddress1);
            db.AddInParameter(dbCommand, "@InvoiceAddress2", DbType.String, carrierObj.InvoiceAddress2);
            db.AddInParameter(dbCommand, "@InvoiceAddress3", DbType.String, carrierObj.InvoiceAddress3);
            db.AddInParameter(dbCommand, "@InvoiceCity", DbType.String, carrierObj.InvoiceCity);
            db.AddInParameter(dbCommand, "@InvoiceCountryId", DbType.Int64, carrierObj.InvoiceCountryID);
            db.AddInParameter(dbCommand, "@InvoiceState", DbType.String, carrierObj.InvoiceState);
            db.AddInParameter(dbCommand, "@InvoiceZip" , DbType.String , carrierObj.InvoiceZip);
            db.AddInParameter(dbCommand, "@MainAddress1", DbType.String, carrierObj.MainAddress1);
            db.AddInParameter(dbCommand, "@MainAddress2", DbType.String, carrierObj.MainAddress2);
            db.AddInParameter(dbCommand, "@MainAddress3", DbType.String, carrierObj.MainAddress3);
            db.AddInParameter(dbCommand, "@MainCity", DbType.String, carrierObj.MainCity);
            db.AddInParameter(dbCommand, "@MainCountryId", DbType.Int64, carrierObj.MainCountryID);
            db.AddInParameter(dbCommand, "@MainState", DbType.String, carrierObj.MainState);
                    
            db.AddInParameter(dbCommand, "@PropertyID", DbType.String, carrierObj.PropertyID);
            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, carrierObj.ZipCode);
        }
    }
}
