using System;
using System.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    /// <summary>
    /// AddressDAL
    /// </summary>
    public class AddressDAL
    {
        /// <summary>
        /// Gets the specified Address.
        /// </summary>
        /// <returns>
        /// Address
        /// </returns>
        public Address GetAddressByID(long ID)
        {
            Address address = default(Address);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetAddress]");
                db.AddInParameter(dbCommand, "@AddressID", DbType.Int64, ID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        address = new Address();
                        address.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                        address.Address1 = DataParser.GetSafeString(dataReader, "Address1", string.Empty);
                        address.Address2 = DataParser.GetSafeString(dataReader, "Address2", string.Empty);
                        address.Address3 = DataParser.GetSafeString(dataReader, "Address3", string.Empty);
                        address.City = DataParser.GetSafeString(dataReader, "City", string.Empty);
                        address.State = DataParser.GetSafeString(dataReader, "State", string.Empty);
                        address.CountryID = DataParser.GetSafeLong(dataReader, "CountryID", 0);
                        address.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                        address.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                        address.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                        address.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                        address.ZipCode = DataParser.GetSafeString(dataReader, "ZipCode", string.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAddressByID", "AddressDAL", ex.Message);
            }
            return address;
        }

        /// <summary>
        /// Inserts the specified Address.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long InsertAddress(Address address)
        {
            long addressID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertAddress]");
                PopulateCommandParams(address, db, dbCommand);
                addressID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertAddress", "AddressDAL", ex.Message);
            }
            return addressID;
        }

        /// <summary>
        /// Updates the specified Address.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateAddress(Address address)
        {
            long addressID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateAddress]");
                PopulateCommandParams(address, db, dbCommand);
                addressID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateAddress", "AddressDAL", ex.Message);
            }
            return addressID;
        }

        private void PopulateCommandParams(Address address, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, address.ID);
            db.AddInParameter(dbCommand, "@Address1", DbType.String, address.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, address.Address2);
            db.AddInParameter(dbCommand, "@Address3", DbType.String, address.Address3);
            db.AddInParameter(dbCommand, "@City", DbType.String, address.City);
            db.AddInParameter(dbCommand, "@State", DbType.String, address.State);
            db.AddInParameter(dbCommand, "@CountryID", DbType.Int64, address.CountryID);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, address.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, address.CreatedDate);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, address.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, address.UpdatedDate);
            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, address.ZipCode);
        }
    }
}
