using Entity;
using HA.Flex.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.Interfaces
{
    public interface IVoidPlayerRatingDal
    {
        /// <summary>
        /// Gets the rating type list.
        /// </summary>
        /// <returns></returns>
        List<LookupInfo> GetRatingTypeList();
        /// <summary>
        /// Gets all properties.
        /// </summary>
        /// <param name="active">The active.</param>
        /// <returns></returns>
        List<Entity.Property> GetAllProperties(bool? active = null);
        /// <summary>
        /// Gets the void player rating.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="RatingTypeId">The rating type identifier.</param>
        /// <param name="FromDate">From date.</param>
        /// <param name="ToDate">To date.</param>
        /// <returns></returns>
        List<VoidPlayerRating> GetVoidPlayerRating(string PlayerID = null, long? PropertyID = null, long? RatingTypeId = null, string FromDate = null, string ToDate = null);
        /// <summary>
        /// Voids the rating.
        /// </summary>
        /// <param name="RatingId">The rating identifier.</param>
        /// <param name="strUserName">Name of the string user.</param>
        /// <returns></returns>
        long VoidRating(long RatingId, string strUserName);
        /// <summary>
        /// Binds the rating details by rating identifier.
        /// </summary>
        /// <param name="RatingId">The rating identifier.</param>
        /// <returns></returns>
        DataSet BindRatingDetailsByRatingId(long RatingId);
        /// <summary>
        /// Gets the player identifier.
        /// </summary>
        /// <param name="UniversalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        long GetPlayerID(string UniversalPlayerID);
    }
}
