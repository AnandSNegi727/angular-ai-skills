using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BUSINESS.DAL;
using System.Data;
using Entity;
using BUSINESS.Interfaces;

namespace BUSINESS.Manager
{
    public class DiscountManager
    {
        #region Private Variable
        private readonly IDiscountPromotionDAL _discountPromoDal = null;
        #endregion

        #region Constructors
        public DiscountManager()
        {
            _discountPromoDal = new DiscountPromotionDAL();
        }
        public DiscountManager(IDiscountPromotionDAL discountPromoDal)
        {
            _discountPromoDal = discountPromoDal;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Gets the discount history.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="DiscountHistoryID">The discount history identifier.</param>
        /// <returns></returns>
        public List<DiscountDetail> GetDiscountHistory(string universalPlayerID, long DiscountHistoryID)
        {
            return _discountPromoDal.GetDiscountHistory(universalPlayerID, DiscountHistoryID);
        }

        /// <summary>
        /// Gets all discount locations.
        /// </summary>
        /// <param name="discountID">The discount identifier.</param>
        /// <returns></returns>
        public List<Property> GetAllDiscountLocations(long? discountID = null)
        {
            return _discountPromoDal.GetAllDiscountLocations(discountID);
        }

        /// <summary>
        /// Gets the discount property mapping.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        public List<Property> GetDiscountPropertyMapping(long DiscountID)
        {
            return _discountPromoDal.GetDiscountPropertyMapping(DiscountID);
        }

        /// <summary>
        /// Gets the list query.
        /// </summary>
        /// <param name="DiscountCriteriaID">The discount criteria identifier.</param>
        /// <param name="criteriatype">The criteriatype.</param>
        /// <returns></returns>
        public Dictionary<int, string> GetListQuery(long DiscountCriteriaID, string criteriatype = null)
        {
            return _discountPromoDal.GetListQuery(DiscountCriteriaID, criteriatype);
        }

        /// <summary>
        /// Deletes the criteria value.
        /// </summary>
        /// <param name="DiscountCiteriaID">The discount citeria identifier.</param>
        /// <param name="DiscountID">The discount identifier.</param>
        public void DeleteCriteriaValue(long DiscountCiteriaID, long DiscountID, string UpdatedBy)
        {
            _discountPromoDal.DeleteCriteriaValue(DiscountCiteriaID, DiscountID, UpdatedBy);
        }

        /// <summary>
        /// Gets the alldiscount group.
        /// </summary>
        /// <param name="TerminalGroupID">The terminal group identifier.</param>
        /// <returns></returns>
        public List<TerminalGroup> GetAlldiscountGroup(long? TerminalGroupID)
        {
            return _discountPromoDal.GetAlldiscountGroup(TerminalGroupID);
        }

        /// <summary>
        /// Inserts the group discount mapping.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <param name="GroupIDs">The group i ds.</param>
        public void InsertGroupDiscountMapping(long DiscountID, string GroupIDs)
        {
            _discountPromoDal.InsertGroupDiscountMapping(DiscountID, GroupIDs);
        }

        /// <summary>
        /// Gets the group discount mapping.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        public DataTable GetGroupDiscountMapping(long DiscountID)
        {
            return _discountPromoDal.GetGroupDiscountMapping(DiscountID);
        }

        /// <summary>
        /// Creates the discount promotion.
        /// </summary>
        /// <param name="objPromo">The object promo.</param>
        public int CreateDiscountPromotion(DiscountPromotion objPromo)
        {
           return _discountPromoDal.CreateDiscountPromotion(objPromo);
        }

        /// <summary>
        /// Updates the discount promotion.
        /// </summary>
        /// <param name="objPromo">The object promo.</param>
        public int UpdateDiscountPromotion(DiscountPromotion objPromo)
        {
           return _discountPromoDal.UpdateDiscountPromotion(objPromo);
        }

        /// <summary>
        /// Gets the discount promotion detail.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        public DiscountPromotion GetDiscountPromotionDetail(long DiscountID)
        {
            return _discountPromoDal.GetDiscountPromotionDetail(DiscountID);
        }

        /// <summary>
        /// Gets the available discount.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        public List<DiscountDetail> GetAvailableDiscount(string universalPlayerID)
        {
            return _discountPromoDal.GetAvailableDiscounts(universalPlayerID);
        }

        /// <summary>
        /// Gets the discount criteria list.
        /// </summary>
        /// <returns></returns>
        public DataTable GetDiscountCriteriaList()
        {
            return _discountPromoDal.GetDiscountCriteriaList();
        }

        /// <summary>
        /// Gets the discount criteria by discount identifier.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        public DataTable GetDiscountCriteriaByDiscountID(long DiscountID)
        {
            return _discountPromoDal.GetDiscountCriteriByDiscountID(DiscountID);
        }
        #endregion
    }
}
