using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;
using System.Data;
using System.Reflection;
using BUSINESS.Utitlity;
using ATI.Loyalty.Common.Shared.Utilities;

namespace BUSINESS.DAL
{
    /// <summary>
    /// 
    /// </summary>
    public class TransportationOffersDAL
    {
        /// <summary>
        /// Gets the active bucket award offer.
        /// </summary>
        /// <returns></returns>
        public List<TransportationOffer> GetActiveBucketAwardOffer()
        {
            List<TransportationOffer> listTransportationOffer = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetAllActiveBucketAward]");

            try
            {
                using (DataSet dataSet = db.ExecuteDataSet(dbCommand))
                {
                    listTransportationOffer = new List<TransportationOffer>();
                    if (dataSet != null)
                    {
                        listTransportationOffer = ConversionHelper.ConvertDataTableToList<TransportationOffer>(dataSet.Tables[0]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketAwardOffer", "TransportationOffersDAL", ex.Message);
            }
            return listTransportationOffer;
        }

        /// <summary>
        /// Gets the active comp items.
        /// </summary>
        /// <returns></returns>
        public List<TransportationOffer> GetActiveCompItems()
        {
            List<TransportationOffer> listTransportationOffer = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("usp_UC_X_CompItem_GetAll");

            try
            {
                using (System.Data.IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    listTransportationOffer = new List<TransportationOffer>();
                    if (dataReader != null)
                    {
                        bool isActive = false;
                        while (dataReader.Read())
                        {
                            if (dataReader["Active"] != DBNull.Value && bool.TryParse(dataReader["Active"].ToString(), out isActive) && isActive)
                            {
                                TransportationOffer offer = new TransportationOffer
                                {
                                    OfferID = dataReader["CompItemID"] == DBNull.Value ? 0 : Convert.ToInt64(dataReader["CompItemID"].ToString()),
                                    OfferName = dataReader["CompName"] == DBNull.Value ? string.Empty : dataReader["CompName"].ToString(),
                                    OfferType = "C"
                                };
                                listTransportationOffer.Add(offer);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetActiveCompItems", "TransportationOffersDAL", ex.Message);
            }
            return listTransportationOffer;
        }
    }
}
