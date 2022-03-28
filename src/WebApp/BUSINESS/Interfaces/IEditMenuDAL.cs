using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface IEditMenuDAL
    {
        /// <summary>
        /// Gets the zero level menu items.
        /// </summary>
        /// <returns></returns>
        DataSet getZeroLevelMenuItems();

        /// <summary>
        /// Gets the first level menu items.
        /// </summary>
        /// <returns></returns>
        DataSet getFirstLevelMenuItems();

        /// <summary>
        /// Gets the second level menu items.
        /// </summary>
        /// <returns></returns>
        DataSet getSecondLevelMenuItems();

        /// <summary>
        /// Gets the function list.
        /// </summary>
        /// <returns></returns>
        DataSet getFunctionList();

        /// <summary>
        /// Adds the menu item.
        /// </summary>
        /// <param name="ParentAccessMenuId">The parent access menu identifier.</param>
        /// <param name="MenuId">The menu identifier.</param>
        /// <param name="MenuName">Name of the menu.</param>
        /// <param name="MenuDesc">The menu desc.</param>
        /// <param name="SortOrder">The sort order.</param>
        /// <param name="FunctionId">The function identifier.</param>
        /// <param name="Active">if set to <c>true</c> [active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        bool AddMenuItem(string ParentAccessMenuId, string MenuId, string MenuName, string MenuDesc, string SortOrder, string FunctionId, bool Active, string CreatedBy, long? CustomContentID);

        /// <summary>
        /// Edits the menu item.
        /// </summary>
        /// <param name="ParentAccessMenuId">The parent access menu identifier.</param>
        /// <param name="AccessMenuId">The access menu identifier.</param>
        /// <param name="MenuId">The menu identifier.</param>
        /// <param name="MenuName">Name of the menu.</param>
        /// <param name="MenuDesc">The menu desc.</param>
        /// <param name="SortOrder">The sort order.</param>
        /// <param name="FunctionId">The function identifier.</param>
        /// <param name="Active">if set to <c>true</c> [active].</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <param name="Status">The status.</param>
        /// <returns></returns>
        bool EditMenuItem(string ParentAccessMenuId, string AccessMenuId, string MenuId, string MenuName, string MenuDesc, string SortOrder, string FunctionId, bool Active, string UpdatedBy, string CreatedBy, string CreatedDate, string Status, long? CustomContentID);

        /// <summary>
        /// Get Custome Content List
        /// </summary>
        /// <returns></returns>
        DataSet getCustomContentList();
    }
}
