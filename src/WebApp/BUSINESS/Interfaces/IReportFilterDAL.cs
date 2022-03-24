using System.Data;


namespace BUSINESS.Interfaces
{
    public interface IReportFilterDAL
    {

        /// <summary>
        /// Gets the Filters by PropertyID.
        /// </summary>
        /// <param name="propertyID">The rule identifier.</param>
        /// <returns></returns>
        DataSet GetReportFilterByReportID(long propertyID);
      
    }
}
