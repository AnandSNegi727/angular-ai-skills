using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.NetworkSubnet;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace BUSINESS.DAL
{
    public class PropertyNetworkRangeDAL : IPropertyNetworkRangeDAL
    {
        #region PropertyNetworkRange Region for get data
        public List<PropertyNetworkSubnetConfig> PropertyNetworkSubnetConfig_GET(long propertyID, bool visibility = true)
        {
            var lstIPRange = new List<PropertyNetworkSubnetConfig>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_PropertyNetworkSubnetConfig_GET]");

            if (propertyID > 0)
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.String, propertyID);
            }

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        var data = new PropertyNetworkSubnetConfig
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID")),
                            FromNetworkAddress = DecryptIPAddress(DataParser.GetSafeString(reader, "FromNetworkAddress", string.Empty)),
                            ToNetworkAddress = DecryptIPAddress(DataParser.GetSafeString(reader, "ToNetworkAddress", string.Empty)),
                            CreatedDate = DataParser.GetSafeString(reader, "CreatedDate", string.Empty),
                            FieldVisibility = visibility,
                        };

                        lstIPRange.Add(data);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PropertyNetworkSubnetConfig_GET", "PropertyNetworkRangeDAL", ex.Message);
            }
            return lstIPRange;
        }

        public string DecryptIPAddress(string IP)
        {
            try
            {
                string[] Octets = IP.Split('.');
                string decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                string DecryptedAddress = HA.HALo.WebApp.Business.EncryptionUtil.Decrypt(Octets[0], decryptionKey) + "." + HA.HALo.WebApp.Business.EncryptionUtil.Decrypt(Octets[1], decryptionKey) + "." + HA.HALo.WebApp.Business.EncryptionUtil.Decrypt(Octets[2], decryptionKey) + ".XXX";
                return DecryptedAddress;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DecryptIPAddress", "PropertyNetworkRangeDAL", ex.Message);
                return IP;
            }
        }
        public string DecryptOctets(string ipOctet)
        {
            try
            {

                string decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                string DecryptedAddress = HA.HALo.WebApp.Business.EncryptionUtil.Decrypt(ipOctet, decryptionKey);
                return DecryptedAddress;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DecryptIPAddress", "PropertyNetworkRangeDAL", ex.Message);
                return ipOctet;
            }
        }

        public DataSet GetAllPropertyByName(string name = null, string propList = null)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_Property_GetByName]");
            if (!string.IsNullOrEmpty(name))
            {
                db.AddInParameter(dbCommand, "@Name", DbType.String, name);
            }
            if (!string.IsNullOrEmpty(propList))
            {
                db.AddInParameter(dbCommand, "@PropertyList", DbType.String, propList);
            }
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllPropertyByName", "PropertyNetworkRangeDAL", ex.Message);
            }
            return dsProperty;

        }

        public long UpdateNetworkRange(long ID, string UpdatedBy)
        {
            long result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_PropertyNetworkSubnetConfig_UPDATE]");
            try
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
                result = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateNetworkRange", "PropertyNetworkRangeDAL", ex.Message);
                return 0;
            }
            return result;
        }

        public long InsertNetworkRange(long PropertyID, string FromOctet1, string FromOctet2, string FromOctet3, string ToOctet1, string ToOctet2, string ToOctet3, string AddedBy)
        {
            try
            {

                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_PropertyNetworkSubnetConfig_INSERT]");
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, "@FromOctet1", DbType.String, FromOctet1);
                db.AddInParameter(dbCommand, "@FromOctet2", DbType.String, FromOctet2);
                db.AddInParameter(dbCommand, "@FromOctet3", DbType.String, FromOctet3);
                db.AddInParameter(dbCommand, "@ToOctet1", DbType.String, ToOctet1);
                db.AddInParameter(dbCommand, "@ToOctet2", DbType.String, ToOctet2);
                db.AddInParameter(dbCommand, "@ToOctet3", DbType.String, ToOctet3);
                db.AddInParameter(dbCommand, "@AddedBy", DbType.String, AddedBy);

                long iret = -1;
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertReturnPrize", "PropertyNetworkRangeDAL", ex.Message);
                return -1;
            }
        }

        #endregion 
    }
}
