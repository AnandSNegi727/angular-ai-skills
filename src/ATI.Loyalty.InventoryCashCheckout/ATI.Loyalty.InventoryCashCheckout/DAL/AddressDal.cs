using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using ATI.Loyalty.Common.Shared;
using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.Entities;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace GiftPointsRedemptionClient.DAL
{
    /// <summary>
    /// Player Address Data Access Layer
    /// </summary>
    public static class AddressDal
    {
        #region Variables, Properties & Objects
        static readonly DatabaseProviderFactory factory = new DatabaseProviderFactory();
        static readonly Database Db = factory.Create(GlobalConstants.OasisLoyaltyDB);
        #endregion

        /// <summary>
        /// Get All Previous Shipping Address
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static List<ShippingAddress> Get(long? playerId = null, long? id = null)
        {
            var shippingAddList = new List<ShippingAddress>();
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("AWA.USP_UC_PL_ShippingAddress_GetAll");

                if (id != null)
                    Db.AddInParameter(dbCommand, "@ID", DbType.Int64, id);
                if (playerId != null)
                    Db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);

                var reader = Db.ExecuteReader(dbCommand);
                while (reader.Read())
                {
                    var shippingAdd = new ShippingAddress();
                    SetObject(reader, shippingAdd);
                    shippingAddList.Add(shippingAdd);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                shippingAddList = new List<ShippingAddress>();
                ErrorLoggerDal.ErrorLog("Get", "GiftPointsRedemptionClient.AddressDal", ex.Message);
            }
            return shippingAddList;
        }

        /// <summary>
        /// Load address from reader to add in Player Address List with safe data validation
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="shippingAdd"></param>
        private static void SetObject(IDataReader reader, ShippingAddress shippingAdd)
        {
            shippingAdd.Id = reader.ToInt64("ID", 0);
            shippingAdd.PlayerId = reader.ToInt64("PlayerID", 0);
            shippingAdd.Address1 = reader.ToString("Address1", string.Empty);
            shippingAdd.Address2 = reader.ToString("Address2", string.Empty);
            shippingAdd.Address3 = reader.ToString("Address3", string.Empty);
            shippingAdd.City = reader.ToString("City", string.Empty);
            shippingAdd.State = reader.ToString("State", string.Empty);
            shippingAdd.Country = reader.ToString("Country", string.Empty);
            shippingAdd.Email = reader.ToString("Email", string.Empty);
            shippingAdd.PhoneNumber = reader.ToString("PhoneNumber", string.Empty);
            shippingAdd.PostalCode = reader.ToString("PostalCode", string.Empty);
            shippingAdd.CreatedBy = reader.ToString("CreatedBy", string.Empty);
            shippingAdd.Updatedby = reader.ToString("Updatedby", string.Empty);
            shippingAdd.CreatedDate = reader.ToDateTime("CreatedDate", null);
            shippingAdd.UpdatedDate = reader.ToDateTime("UpdatedDate", null);
            shippingAdd.CreatedBy = reader.ToString("CreatedBy",string.Empty);

        }

        /// <summary>
        /// Save or Update player address
        /// </summary>
        /// <param name="shippingAddress"></param>
        /// <returns></returns>
        public static long SaveOrUpdate(ShippingAddress shippingAddress)
        {
            long returnVal = 0;
            if (shippingAddress != null)
            {
                try
                {
                    DbCommand dbCommand = Db.GetStoredProcCommand("AWA.USP_UC_PL_ShippingAddress_InsUpd");
                    Db.AddInParameter(dbCommand, "@ID", DbType.Int64, shippingAddress.Id);
                    Db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, shippingAddress.PlayerId);
                    Db.AddInParameter(dbCommand, "@Address1", DbType.String, shippingAddress.Address1);
                    Db.AddInParameter(dbCommand, "@Address2", DbType.String, shippingAddress.Address2);
                    Db.AddInParameter(dbCommand, "@Address3", DbType.String, shippingAddress.Address3);
                    Db.AddInParameter(dbCommand, "@City", DbType.String, shippingAddress.City);
                    Db.AddInParameter(dbCommand, "@State", DbType.String, shippingAddress.State);
                    Db.AddInParameter(dbCommand, "@Country", DbType.String, shippingAddress.Country);
                    Db.AddInParameter(dbCommand, "@PostalCode", DbType.String, shippingAddress.PostalCode);
                    Db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, shippingAddress.PhoneNumber);
                    Db.AddInParameter(dbCommand, "@Email", DbType.String, shippingAddress.Email);
                    Db.AddInParameter(dbCommand, "@Active", DbType.Boolean, shippingAddress.Active);
                    Db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, shippingAddress.CreatedBy);
                    Db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, shippingAddress.CreatedDate);
                    Db.AddInParameter(dbCommand, "@Updatedby", DbType.String, shippingAddress.Updatedby);
                    Db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, shippingAddress.UpdatedDate);


                    var reader = Db.ExecuteReader(dbCommand);
                    while (reader.Read())
                    {
                        returnVal = reader.ToInt64("RESULT",0);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    returnVal = 0;
                    ErrorLoggerDal.ErrorLog("SaveOrUpdate", "GiftPointsRedemptionClient.AddressDal", ex.Message);
                }
            }
            return returnVal;
        }
    }
}