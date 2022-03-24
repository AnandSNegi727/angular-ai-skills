using BUSINESS.DAL;
using BUSINESS.Interfaces;
using Entity;
using HA.Flex.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.Manager
{
    public class VoidPlayerRatingManager
    {
        #region Variable Declaration
        private readonly IVoidPlayerRatingDal _voidRatingDal;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="VoidPlayerRatingManager"/> class.
        /// </summary>
        public VoidPlayerRatingManager()
        {
            _voidRatingDal = new VoidPlayerRatingDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VoidPlayerRatingManager"/> class.
        /// </summary>
        /// <param name="voidRatingDal">The void rating dal.</param>
        public VoidPlayerRatingManager(IVoidPlayerRatingDal voidRatingDal)
        {
            _voidRatingDal = voidRatingDal;
        }
        #endregion

        /// <summary>
        /// Gets all properties.
        /// </summary>
        /// <param name="active">The active.</param>
        /// <returns></returns>
        public List<Property> GetAllProperties(bool? active = null)
        {
            return _voidRatingDal.GetAllProperties(active);
        }

        /// <summary>
        /// Gets the rating type list.
        /// </summary>
        /// <returns></returns>
        public List<LookupInfo> GetRatingTypeList()
        {
            return _voidRatingDal.GetRatingTypeList();
        }

        /// <summary>
        /// Gets the void player rating.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="RatingTypeId">The rating type identifier.</param>
        /// <param name="FromDate">From date.</param>
        /// <param name="ToDate">To date.</param>
        /// <returns></returns>
        public List<VoidPlayerRating> GetVoidPlayerRating(string PlayerID = null, long? PropertyID = null, long? RatingTypeId = null, string FromDate = null, string ToDate = null)
        {
            return _voidRatingDal.GetVoidPlayerRating(PlayerID, PropertyID, RatingTypeId, FromDate, ToDate);
        }

        /// <summary>
        /// Binds the rating details by rating identifier.
        /// </summary>
        /// <param name="RatingId">The rating identifier.</param>
        /// <returns></returns>
        public DataSet BindRatingDetailsByRatingId(long RatingId)
        {
            return _voidRatingDal.BindRatingDetailsByRatingId(RatingId);
        }
        /// <summary>
        /// Voids the rating.
        /// </summary>
        /// <param name="RatingId">The rating identifier.</param>
        /// <param name="strUserName">Name of the string user.</param>
        /// <returns></returns>
        public long VoidRating(long RatingId, string strUserName)
        {

            return _voidRatingDal.VoidRating(RatingId, strUserName);
        }

        /// <summary>
        /// Gets the player identifier.
        /// </summary>
        /// <param name="UniversalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        public long GetPlayerID(string UniversalPlayerID)
        {
            return _voidRatingDal.GetPlayerID(UniversalPlayerID);
        }
    }
}
