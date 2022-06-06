using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Reflection;
using BUSINESS.Manager;
using ATI.Loyalty.Rewards.DAL;
using Ati.Buckets.Models.BO;

namespace BUSINESS.DAL
{
    public static class MyExtensions
    {
        public static IEnumerable<T> AsEnumerable<T>(this DataTable table) where T : new()
        {
            //check for table availability
            if (table == null)
                throw new NullReferenceException("DataTable");

            //grab property length
            int propertiesLength = typeof(T).GetProperties().Length;

            //if no properties stop
            if (propertiesLength == 0)
                throw new NullReferenceException("Properties");

            //create list to hold object T values
            var objList = new List<T>();

            //iterate thru rows of the datatable
            foreach (DataRow row in table.Rows)
            {
                //create a new instance of our object T
                var obj = new T();

                //grab properties of object T
                PropertyInfo[] objProperties = obj.GetType().GetProperties();

                //iterate thru and populate property values
                for (int i = 0; i < propertiesLength; i++)
                {
                    //grab current property
                    PropertyInfo property = objProperties[i];

                    //check datatable to see if datacolumn exists
                    if (table.Columns.Contains(property.Name))
                    {
                        //get row cell value
                        object objValue = row[property.Name];

                        //check for nullable property type and handle
                        var propertyType = property.PropertyType;
                        if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                            propertyType = propertyType.GetGenericArguments()[0];

                        //set property value
                        if (objValue != DBNull.Value)
                            objProperties[i].SetValue(obj, Convert.ChangeType(objValue, propertyType, System.Globalization.CultureInfo.CurrentCulture), null);
                    }
                }

                //add to obj list
                objList.Add(obj);
            }

            return objList;
        }
    }
    public class BalanceExpirationDAL
    {
        private readonly LogDAL _logger;
        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceExpirationDAL"/> class.
        /// </summary>
        public BalanceExpirationDAL()
        {
            _logger = new LogDAL();
        }

        /// <summary>
        /// Save and upadate balance expiration exceptions
        /// </summary>
        /// <param name="balanceExpirations">Balance expiration exceptions details</param>
        /// <returns>result, save or update</returns>
        public int ApplyExceptions(BalanceExpiration balanceExpirations)
        {
            int result = 0;
            try
            {
                BalanceExpirationManager balanceExpirationManager = new BalanceExpirationManager();
                result = balanceExpirationManager.ApplyExceptions(balanceExpirations);
            }
            catch (Exception ex)
            {

                _logger.InsertLog("ApplyExceptions", this.GetType().Name, ex);
            }
            return result;
        }
        /// <summary>
        /// Return list of balance expiration exceptions by playerId
        /// </summary>
        /// <param name="PlayerId">Player id.</param>        
        /// <returns>List typeOf BalanceExpiration</returns>
        public List<BalanceExpiration> GetExceptions(long PlayerId)
        {
            List<BalanceExpiration> lstBoBalanceExpiration = new List<BalanceExpiration>();
            try
            {
                BalanceExpirationManager balanceExpirationManager = new BalanceExpirationManager();
                lstBoBalanceExpiration = balanceExpirationManager.GetExceptions(PlayerId);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("GetExceptions", this.GetType().Name, ex);
            }
            return lstBoBalanceExpiration;

        }

    }
    public class Buckets
    {
        public string DisplayName { get; set; }
        public string Id { get; set; }
    }
   
}
