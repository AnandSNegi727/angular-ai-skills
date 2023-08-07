using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using ATI.Loyalty.Common.Authentication;
using Microsoft.Practices.EnterpriseLibrary.Data;
using BulkCardPrint.Common;
using BulkCardPrint.Entities;
using System.Reflection;

namespace BulkCardPrint.DAL
{
    public static class StateDAL
    {
        public static List<States> Get()
        {
            var result = new List<States>();
            long countryCodeMasterId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CountryCodeMaster_GetAll");

            db.AddInParameter(dbCommand, "@CountryCode", DbType.String, "USA");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        countryCodeMasterId = DataParser.GetSafeLong(dataReader, "CountryCodeMasterId", 0);
                    }
                }
                
                dbCommand = db.GetStoredProcCommand("usp_UC_X_StateCode_GetAll");

                db.AddInParameter(dbCommand, "@CountryCodeMasterID", DbType.Int64, countryCodeMasterId);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);


                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var objListItem = new States
                        {
                            StateCodeId = DataParser.GetSafeLong(dataReader, "StateCodeId", 0),
                            StateCode = DataParser.GetSafeString(dataReader, "StateCode", string.Empty)
                        };
                        result.Add(objListItem);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.StateDAL", ex.Message);
                return null;
            }
            return result;
        }
    }
}