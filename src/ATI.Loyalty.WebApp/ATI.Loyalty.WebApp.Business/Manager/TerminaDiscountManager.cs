using ATI.Loyalty.Rewards.DAL;
using BUSINESS.DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BUSINESS.Manager
{
    public class TerminalDiscountManager
    {


        #region Terminal Groups

        public static List<LookupInfo> GetPropertyList(string PropertyIDs)
        {
            return TerminalDiscountDAL.GetPropertyList(PropertyIDs);
        }
        #endregion
        #region Terminal Offer Mapping

        public static List<LookupInfo> GetActiveDiscountsByPropertyId(long? propertyId = null)
        {
            return TerminalDiscountDAL.GetActiveDiscountsByPropertyId(propertyId);
        }

        public static List<LookupInfo> GetAllActiveDiscounts(DateTime? startDate = null, DateTime? endDate = null)
        {
            return TerminalDiscountDAL.GetActiveDiscountsForNullPropertyID(startDate, endDate);
        }
        public static List<TerminalGroupDiscount> GetTerminalDiscountGroupsByID(long propertyId, long discountID)
        {
            return TerminalDiscountDAL.GetTerminalDiscountGroupsByID(propertyId, discountID);
        }

        public static List<TerminalGroupDiscount> GetActiveTerminalGroupListData(long PropertyID)
        {
            return TerminalDiscountDAL.GetTerminalGroupListData(PropertyID).ToList();
        }

        /// <summary>
        /// Inserts the terminal groups.
        /// </summary>
        /// <param name="discountId">The discount identifier.</param>
        /// <param name="terminalGroupIds">The terminal group ids.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="successCode">The success code.</param>
        /// <param name="successMessage">The success message.</param>
        public static void InsertTerminalGroups(long discountId, string terminalGroupIds, string updatedBy, out long successCode, out string successMessage)
        {
            TerminalDiscountDAL.InsertTerminalGroups(discountId, terminalGroupIds, updatedBy, out successCode, out successMessage);
        }

        public static List<TerminalGroupDiscount> GetTerminalGroupsByPropertyID(long PropertyID)
        {
            return TerminalDiscountDAL.GetTerminalGroupsByPropertyID(PropertyID);
        }

        public static List<TerminalGroup> GetTerminalGroupsByPropertyIDs(string PropertyIDs)
        {
            return TerminalDiscountDAL.GetTerminalGroupsByPropertyIDs(PropertyIDs);
        }

        public static List<DiscountGroup> GetActiveDiscountGroupListData(long TerminalGroupID, long PropertyID)
        {
            return TerminalDiscountDAL.GetActiveDiscountGroupListData(TerminalGroupID, PropertyID);
        }

        /// <summary>
        /// Inserts the discount terminal groups.
        /// </summary>
        /// <param name="terminalGroupId">The terminal group identifier.</param>
        /// <param name="discountIds">The discount ids.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="successCode">The success code.</param>
        /// <param name="successMessage">The success message.</param>
        public static void InsertDiscountTerminalGroups(long terminalGroupId, string discountIds, string updatedBy, out long successCode, out string successMessage)
        {
            TerminalDiscountDAL.InsertDiscountTerminalGroups(terminalGroupId, discountIds, updatedBy, out successCode, out successMessage);
        }
        public static List<DiscountGroup> GetDiscountTerminalGroupListData(long PropertyID)
        {
            return TerminalDiscountDAL.GetDiscountTerminalGroupListData(PropertyID).ToList();
        }
        #endregion
    }
}
