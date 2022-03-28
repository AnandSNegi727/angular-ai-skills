using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IOfferTypeDAL
    {

        /// <summary>
        /// Gets the offer type list data.
        /// </summary>
        /// <param name="OfferTypeName">Name of the offer type.</param>
        /// <param name="Active">The active.</param>
        /// <returns></returns>
        DataSet GetOfferTypeListData(string OfferTypeName, bool? Active);
        /// <summary>
        /// Inserts the type of the offer.
        /// </summary>
        /// <param name="offerType">Type of the offer.</param>
        /// <returns></returns>
        long InsertOfferType(OfferType offerType);
        /// <summary>
        /// Updates the type of the offer.
        /// </summary>
        /// <param name="offerType">Type of the offer.</param>
        /// <returns></returns>
        long UpdateOfferType(OfferType offerType);

        /// <summary>
        /// Gets the type of the offer.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        List<OfferType> GetOfferType(OfferType objEntity);

        /// <summary>
        /// Gets the type of the offer sub.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        List<OfferSubType> GetOfferSubType(OfferSubType objEntity);

        /// <summary>
        /// Inserts the type of the offer sub.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        long InsertOfferSubType(OfferSubType objEntity);

        /// <summary>
        /// Updates the type of the offer sub.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        long UpdateOfferSubType(OfferSubType objEntity);



    }
}
