using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using ATI.Loyalty.Common.Authentication;
using Microsoft.Practices.EnterpriseLibrary.Data;
using BulkCardPrintCardPrint.Common;
using BulkCardPrintCardPrint.Entities;

namespace BulkCardPrintCardPrint.DAL
{
    public static class PropertyDAL
    {
        public static List<Property> Get(string propertyId)
        {
            List<Property> result = new List<Property>();
            Property property = null;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_GetActive");

            if (propertyId != null)
            {
                db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, propertyId);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        property = new Property
                        {
                            PropertyId = DataParser.GetSafeLong(dataReader, "PropertyID", 0),
                            PropertyCode = DataParser.GetSafeString(dataReader, "CorpProp", ""),
                            Name = DataParser.GetSafeString(dataReader, "PropertyName", "")
                        };

                        result.Add(property);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Get", "BulkCardPrintCardPrint.PropertyDAL", ex.Message);
                return null;
            }
            return result;
        }
    }
}