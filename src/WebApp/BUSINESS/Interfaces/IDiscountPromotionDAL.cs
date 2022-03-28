using Entity;
using System.Collections.Generic;
using System.Data;

namespace BUSINESS.Interfaces
{
    public interface IDiscountPromotionDAL
    {
        /// <summary>
        /// Gets the discount history.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="DiscountHistoryID">The discount history identifier.</param>
        /// <returns></returns>
        List<DiscountDetail> GetDiscountHistory(string PlayerID, long DiscountHistoryID);

        /// <summary>
        /// Inserts the group discount mapping.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <param name="GroupIDs">The group i ds.</param>
        void InsertGroupDiscountMapping(long DiscountID, string GroupIDs);

        /// <summary>
        /// Gets the group discount mapping.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        DataTable GetGroupDiscountMapping(long DiscountID);

        /// <summary>
        /// Gets the alldiscount group.
        /// </summary>
        /// <param name="TerminalGroupID">The terminal group identifier.</param>
        /// <returns></returns>
        List<TerminalGroup> GetAlldiscountGroup(long? TerminalGroupID);

        /// <summary>
        /// Gets the list query.
        /// </summary>
        /// <param name="DiscountCriteriaID">The discount criteria identifier.</param>
        /// <param name="criteriatype">The criteria type.</param>
        /// <returns></returns>
        Dictionary<int, string> GetListQuery(long DiscountCriteriaID, string criteriatype = null);

        /// <summary>
        /// Deletes the criteria value.
        /// </summary>
        /// <param name="DiscountCiteriaID">The discount citeria identifier.</param>
        /// <param name="DiscountID">The discount identifier.</param>
        void DeleteCriteriaValue(long DiscountCiteriaID, long DiscountID, string UpdatedBy);

        /// <summary>
        /// Creates the discount promotion.
        /// </summary>
        /// <param name="objPromo">The object promo.</param>
        int CreateDiscountPromotion(DiscountPromotion objPromo);

        /// <summary>
        /// Updates the discount promotion.
        /// </summary>
        /// <param name="objPromo">The object promo.</param>
        int UpdateDiscountPromotion(DiscountPromotion objPromo);

        /// <summary>
        /// Gets the discount promotion detail.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        DiscountPromotion GetDiscountPromotionDetail(long DiscountID);

        /// <summary>
        /// Gets the available discounts.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        List<DiscountDetail> GetAvailableDiscounts(string PlayerID);

        /// <summary>
        /// Gets all discount locations.
        /// </summary>
        /// <param name="discountID">The discount identifier.</param>
        /// <returns></returns>
        List<Property> GetAllDiscountLocations(long? discountID = null);

        /// <summary>
        /// Gets the discount property mapping.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        List<Property> GetDiscountPropertyMapping(long DiscountID);

        /// <summary>
        /// Gets the discount criteria list.
        /// </summary>
        /// <returns></returns>
        DataTable GetDiscountCriteriaList();

        /// <summary>
        /// Gets the discount criteria by discount identifier.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        DataTable GetDiscountCriteriByDiscountID(long DiscountID);
    }
}
