using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.BUSINESS
{
    public class EditMenuManager
    {
        /// <summary>
        /// The edit menu dal
        /// </summary>
        private readonly IEditMenuDAL _editMenuDAL = null;

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="EditMenuManager"/> class.
        /// </summary>
        public EditMenuManager()
        {
            _editMenuDAL = new EditMenuDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EditMenuManager"/> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public EditMenuManager(IEditMenuDAL _dbop)
        {
            _editMenuDAL = _dbop;
        }

        #endregion
        #region GET ZERO LEVEL MENU ITEMS

        /// <summary>
        /// Gets the zero level menu items.
        /// </summary>
        /// <returns></returns>
        public DataSet getZeroLevelMenuItems()
        {
            return _editMenuDAL.getZeroLevelMenuItems();
        }

        #endregion

        #region GET FIRST LEVEL MENU ITEMS

        /// <summary>
        /// Gets the first level menu items.
        /// </summary>
        /// <returns></returns>
        public DataSet getFirstLevelMenuItems()
        {
            return _editMenuDAL.getFirstLevelMenuItems();
        }

        #endregion

        #region GET SECOND LEVEL MENU ITEMS

        /// <summary>
        /// Gets the second level menu items.
        /// </summary>
        /// <returns></returns>
        public DataSet getSecondLevelMenuItems()
        {
            return _editMenuDAL.getSecondLevelMenuItems();
        }

        #endregion

        #region GET FUNCTION LIST

        /// <summary>
        /// Gets the function list.
        /// </summary>
        /// <returns></returns>
        public DataSet getFunctionList()
        {
            return _editMenuDAL.getFunctionList();
        }

        #endregion

        #region ADD MENU ITEM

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
        public bool AddMenuItem(string ParentAccessMenuId, string MenuId, string MenuName, string MenuDesc, string SortOrder, string FunctionId, bool Active, string CreatedBy, long? CustomContentID)
        {
            return _editMenuDAL.AddMenuItem(ParentAccessMenuId, MenuId, MenuName, MenuDesc, SortOrder, FunctionId, Active, CreatedBy, CustomContentID);
        }

        #endregion

        #region EDIT MENU ITEM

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
        public bool EditMenuItem(string ParentAccessMenuId, string AccessMenuId, string MenuId, string MenuName, string MenuDesc, string SortOrder, string FunctionId, bool Active, string UpdatedBy, string CreatedBy, string CreatedDate, string Status, long? CustomContentID)
        {
            return _editMenuDAL.EditMenuItem(ParentAccessMenuId, AccessMenuId, MenuId, MenuName, MenuDesc, SortOrder, FunctionId, Active, UpdatedBy, CreatedBy, CreatedDate, Status, CustomContentID);
        }

        #endregion

        #region GET CUSTOM CONTENT
        /// <summary>
        /// Get Custome Content List
        /// </summary>
        /// <returns></returns>
        public DataSet getCustomContentList()
        {
            return _editMenuDAL.getCustomContentList();
        }

        #endregion

    }
}
