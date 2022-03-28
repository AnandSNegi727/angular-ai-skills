using System.Collections.Generic;
using System.Data;
using BUSINESS.DAL;
using Entity;
using BUSINESS.Interfaces;

namespace BUSINESS.Manager
{
    /// <summary>
    /// 
    /// </summary>
    public class OfferTypeManager
    {
        #region private variables
        /// <summary>
        /// The offer type dal
        /// </summary>
        private readonly IOfferTypeDAL _offerTypeDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="OfferTypeManager" /> class.
        /// </summary>
        public OfferTypeManager()
        {
            _offerTypeDAL = new OfferTypeDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OfferTypeManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public OfferTypeManager(IOfferTypeDAL _dbop)
        {
            _offerTypeDAL = _dbop;
        }
        #endregion
        /// <summary>
        /// Gets the offer type list data.
        /// </summary>
        /// <param name="offerTypeName">Name of the offer type.</param>
        /// <param name="active">The active.</param>
        /// <returns></returns>
        public DataSet GetOfferTypeListData(string offerTypeName, bool? active)
        {
            return _offerTypeDAL.GetOfferTypeListData(offerTypeName, active);
        }

        /// <summary>
        /// Inserts the type of the offer.
        /// </summary>
        /// <param name="offerType">Type of the offer.</param>
        /// <returns></returns>
        public long InsertOfferType(OfferType offerType)
        {
            return _offerTypeDAL.InsertOfferType(offerType);
        }

        /// <summary>
        /// Updates the type of the offer.
        /// </summary>
        /// <param name="offerType">Type of the offer.</param>
        /// <returns></returns>
        public long UpdateOfferType(OfferType offerType)
        {
            return _offerTypeDAL.UpdateOfferType(offerType);
        }

        /// <summary>
        /// Gets the type of the offer.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public List<OfferType> GetOfferType(OfferType objEntity)
        {
            return _offerTypeDAL.GetOfferType(objEntity);
        }

        /// <summary>
        /// Gets the type of the offer sub.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public List<OfferSubType> GetOfferSubType(OfferSubType objEntity)
        {
            return _offerTypeDAL.GetOfferSubType(objEntity);
        }

        /// <summary>
        /// Inserts the type of the offer sub.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long InsertOfferSubType(OfferSubType objEntity)
        {
            return _offerTypeDAL.InsertOfferSubType(objEntity);
        }

        /// <summary>
        /// Updates the type of the offer sub.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long UpdateOfferSubType(OfferSubType objEntity)
        {
            return _offerTypeDAL.UpdateOfferSubType(objEntity);
        }
    }
}
