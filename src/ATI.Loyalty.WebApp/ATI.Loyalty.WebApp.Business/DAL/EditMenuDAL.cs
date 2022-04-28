using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using BUSINESS.Interfaces;

namespace HA.HALo.WebApp.BUSINESS
{
    public class EditMenuDAL: IEditMenuDAL
    {

        #region GET ZERO LEVEL MENU ITEMS

        /// <summary>
        /// Gets the zero level menu items.
        /// </summary>
        /// <returns></returns>
        public DataSet getZeroLevelMenuItems()
        {
            DataSet dsLevelZero = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_AccessMenuParent_Get");
            try
            {
                dsLevelZero = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsLevelZero;
        }

        #endregion

        #region GET FIRST LEVEL MENU ITEMS

        /// <summary>
        /// Gets the first level menu items.
        /// </summary>
        /// <returns></returns>
        public DataSet getFirstLevelMenuItems()
        {
            DataSet dsLevelOne = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_AccessMenuChild1_Get");
            try
            {
                dsLevelOne = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsLevelOne;
        }

        #endregion

        #region GET SECOND LEVEL MENU ITEMS

        /// <summary>
        /// Gets the second level menu items.
        /// </summary>
        /// <returns></returns>
        public DataSet getSecondLevelMenuItems()
        {
            DataSet dsLevelTwo = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_AccessMenuChild2_Get");
            try
            {
                dsLevelTwo = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsLevelTwo;
        }

        #endregion

        #region GET FUNCTION LIST

        /// <summary>
        /// Gets the function list.
        /// </summary>
        /// <returns></returns>
        public DataSet getFunctionList()
        {
            DataSet dsFunctionList = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Function_Get");
            try
            {
                dsFunctionList = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
                //throw ex;
            }

            return dsFunctionList;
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
            int res = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_AccessMenu_InsertByCode");
            //db.AddInParameter(dbCommand, "@AccessMenuID", DbType.Int64, Convert.ToInt64(AccessMenuId));
            if (FunctionId != "0" && FunctionId != "")
            {
                db.AddInParameter(dbCommand, "@FunctionID", DbType.Int64, Convert.ToInt64(FunctionId));
            }
            if (ParentAccessMenuId != "0" && ParentAccessMenuId != "")
            {
                db.AddInParameter(dbCommand, "@ParentAccessMenuID", DbType.Int64, Convert.ToInt64(ParentAccessMenuId));
            }
            //if (MenuId != string.Empty && MenuId != "0")
            //{
            //    db.AddInParameter(dbCommand, "@MenuId", DbType.Int64, Convert.ToInt64(MenuId));
            //}
            db.AddInParameter(dbCommand, "@ActiveFlag", DbType.Boolean, Active);
            //db.AddInParameter(dbCommand, "@SortOrder", DbType.Int32, Convert.ToInt32(SortOrder));
            db.AddInParameter(dbCommand, "@MenuName", DbType.String, MenuName);
            db.AddInParameter(dbCommand, "@MenuDescription", DbType.String, MenuDesc);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, CreatedBy);
            db.AddInParameter(dbCommand, "@Status", DbType.String, "A");
            db.AddInParameter(dbCommand, "@CustomContentID", DbType.Int64, CustomContentID);
            try
            {
                res = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception)
            {
                //throw ex;
            }
            return res > 0;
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
            int res = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_AccessMenu_UpdateByCode");
            db.AddInParameter(dbCommand, "@AccessMenuID", DbType.Int64, Convert.ToInt64(AccessMenuId));
            if (FunctionId != "0" && FunctionId != "")
            {
                db.AddInParameter(dbCommand, "@FunctionID", DbType.Int64, Convert.ToInt64(FunctionId));
            }
            if (ParentAccessMenuId != "0" && ParentAccessMenuId != "")
            {
                db.AddInParameter(dbCommand, "@ParentAccessMenuID", DbType.Int64, Convert.ToInt64(ParentAccessMenuId));
            }
            if (MenuId != string.Empty && MenuId != "0")
            {
                db.AddInParameter(dbCommand, "@MenuId", DbType.Int64, Convert.ToInt64(MenuId));
            }
            db.AddInParameter(dbCommand, "@ActiveFlag", DbType.Boolean, Active);
            db.AddInParameter(dbCommand, "@SortOrder", DbType.Int32, Convert.ToInt32(SortOrder));
            db.AddInParameter(dbCommand, "@MenuName", DbType.String, MenuName);
            db.AddInParameter(dbCommand, "@MenuDescription", DbType.String, MenuDesc);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, UpdatedBy);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, CreatedBy);
            db.AddInParameter(dbCommand, "@CustomContentID", DbType.Int64, CustomContentID);
            if (CreatedDate != "")
            {
                db.AddInParameter(dbCommand, "@CreatedDate", DbType.String, Convert.ToDateTime(CreatedDate));
            }
            if (Status != string.Empty)
            {
                db.AddInParameter(dbCommand, "@Status", DbType.String, Status);
            }
            try
            {
                res = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception)
            {
                //throw ex;
            }
            return res > 0;
        }

        #endregion

        #region GET CUSTOM CONTENT
        /// <summary>
        /// Get Custom Content
        /// </summary>
        /// <returns></returns>
        public DataSet getCustomContentList()
        {
            DataSet dsCustonContentList = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_CustomContent_Get");
            try
            {
                dsCustonContentList = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
                //throw ex;
            }
            return dsCustonContentList;
        }

        #endregion
    }
}
