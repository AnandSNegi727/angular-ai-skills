using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entity;
using System.Data;
using HA.Flex.DAL;
using System.Data.Common;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class PreferenceDAL
    {
        #region Variables, Properties & Objects

        private readonly Database _db;
        private readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public PreferenceDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region Insert Update Delete

        //public long InsertPreference(PreferenceEntity entity)
        //{
        //    long saved = 0;
        //    DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_Preference_Insert");
        //    _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, entity.PlayerID);
        //    _db.AddInParameter(dbCommand, "@Preference", DbType.AnsiString, entity.Preference);
        //    _db.AddInParameter(dbCommand, "@PreferenceCategoryID", DbType.Int64, entity.PreferenceCategoryID);
        //    _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, entity.PropertyId);
        //    _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
        //    _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);

        //    try
        //    {
        //        var obj = _db.ExecuteScalar(dbCommand);
        //        if (obj != null)
        //        {
        //            saved = (long)obj;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.InsertLog("PreferenceDAL", "InsertPreference", ex);
        //        saved = 0;
        //    }
        //    return saved;

        //}


        public DataSet GetPreferencePreview(long PlayerID, long? PropertyID, long? PreferenceCategoryID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PreferencePreview_Get");
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, "@PreferenceCategoryID", DbType.Int64, PreferenceCategoryID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PreferenceDAL", "GetPreferencePreview", ex);
            }
            return ds;
  
        }

        public DataSet GetPreferenceByID(long PreferenceID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Preference_GetByID");
                db.AddInParameter(dbCommand, "@PreferenceID", DbType.Int64, PreferenceID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PreferenceDAL", "GetPreferenceByID", ex);
            }
            return ds;
  
        }

        #endregion

        #region Get

        public List<PreferenceProperty> ADGroupUserPropertyAccess(string groupList)
        {
            List<PreferenceProperty> lstProperty = new List<PreferenceProperty>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            //DataSet DSProperty = new DataSet();
            dbCommand = db.GetStoredProcCommand("USP_UC_X_ADGROUP_GETUSERPROPACCESS");
            db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, groupList);
             
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                while (reader.Read())
                {
                    var _Property = new PreferenceProperty
                    {
                        PropertyID = Convert.ToInt64(DataParser.GetSafeInt(reader, "PropertyID", 0)),
                        PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty)
                    };
                    lstProperty.Add(_Property);
                }
            }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstProperty;
        }

        public List<PreferenceProperty> GetAllActiveProperty()
        {
            List<PreferenceProperty> lstProperty = new List<PreferenceProperty>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetAll");
                db.AddInParameter(dbCommand, "@active", DbType.Boolean, true);
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var _Property = new PreferenceProperty
                        {
                            PropertyID = DataParser.GetSafeLong(reader, "PropertyID", 0),
                            PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty)
                        };
                        lstProperty.Add(_Property);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PreferenceDAL", "GetAllActiveProperty", ex);
            }
            return lstProperty;
        }

        public DataSet GetCategoryByPropertyID(long? PropertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PreferenceCategory_GetByPropertyID");
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PreferenceDAL", "GetCategoryByPropertyID", ex);
            }
            return ds;

        }

        public DataSet GetPreferenceEntryByKey(long ID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PreferenceEntry_GetByKey");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PreferenceDAL", "GetPreferenceEntryByKey", ex.Message);
            }
            return ds;
        }

        public DataSet GetByKey(long ID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Preference_GetByKey");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PreferenceDAL", "GetByKey", ex.Message);
            }
            return ds;
        }

        public DataSet GetActive(long PlayerID, long? PropertyID,long? PreferenceCategoryID,string GroupList, string User, bool ADGroup = false)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Preference_GetActive");
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                _db.AddInParameter(dbCommand, "@PreferenceCategoryID", DbType.Int64, PreferenceCategoryID);
                _db.AddInParameter(dbCommand, "@ADGroup", DbType.Boolean, ADGroup);
                _db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, GroupList);
                
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PreferenceDAL", "GetActive", ex.Message);
            }
            return ds;
        }

        public DataSet GetPreferenceEntryByPreference(long PreferenceID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PreferenceEntry_GetByPreference");
                _db.AddInParameter(dbCommand, "@PreferenceID", DbType.Int64, PreferenceID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PreferenceDAL", "GetPreferenceEntryByPreference", ex.Message);
            }
            return ds;
        }

        #endregion

        #region Insert/Update/Delete

        public long UpdatePreferenceEntry(CurrentPreferenceDetails Preferencesentry)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_PreferenceEntry_Update");
            _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, Preferencesentry.UpdatedDate);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Preferencesentry.Active);
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, Preferencesentry.PreferenceEntryID);
            _db.AddInParameter(dbCommand, "@PreferenceID", DbType.Int64, Preferencesentry.PreferenceID);
            _db.AddInParameter(dbCommand, "@Preference", DbType.AnsiString, Preferencesentry.Preference);
            _db.AddInParameter(dbCommand, "@User", DbType.AnsiString, Preferencesentry.UpdatedBy);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, Preferencesentry.UpdatedBy);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PreferenceDAL", "UpdatePreferenceEntry", ex);
                saved = 0;
            }
            return saved;
        }

        public long Update_Preference(CurrentPreferenceDetails Preference,long? PreferenceCategoryID, bool isOriginal)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_Preference_Update");
            _db.AddInParameter(dbCommand, "@PreferenceCategoryID", DbType.Int64, PreferenceCategoryID);
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, Preference.PreferenceID);
            _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, Preference.PropertyID);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, Preference.UpdatedBy);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Preference.Active);
            if (isOriginal)
            {
                _db.AddInParameter(dbCommand, "@PreferenceEntryID", DbType.Int64, Preference.PreferenceEntryID);
                _db.AddInParameter(dbCommand, "@User", DbType.AnsiString, Preference.User);
                _db.AddInParameter(dbCommand, "@Preference", DbType.AnsiString, Preference.Preference);
            }

            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PreferenceDAL", "Update_Preference", ex);
                saved = 0;
            }
            return saved;
        }

        public long InsertPreferenceEntry(PreferenceEntryEntity entity)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_PreferenceEntry_Insert");
            _db.AddInParameter(dbCommand, "@PreferenceID", DbType.Int64, entity.PreferenceID);
            _db.AddInParameter(dbCommand, "@Preference", DbType.AnsiString, entity.Preference);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, entity.CreatedBy);
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            _db.AddInParameter(dbCommand, "@PreferenceEntryDate", DbType.DateTime, DateTime.Now);
            _db.AddInParameter(dbCommand, "@User", DbType.AnsiString, entity.CreatedBy);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PreferenceDAL", "InsertPreferenceEntry", ex);
                saved = 0;
            }
            return saved;
        }

        public long Create_Preference(PreferenceEntity preferenceEntity, string User, string Preference)
        {
            long saved = 1;

            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_Preference_Create");
            _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, preferenceEntity.PlayerID);
            _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, preferenceEntity.PropertyID);
            _db.AddInParameter(dbCommand, "@PreferenceCategoryID", DbType.Int64, preferenceEntity.PreferenceCategoryID);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, preferenceEntity.CreatedBy);
            _db.AddInParameter(dbCommand, "@User", DbType.AnsiString, User);
            _db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            _db.AddInParameter(dbCommand, "@Preference", DbType.AnsiString, Preference);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PreferenceDAL", "Create_Preference", ex);
                saved = 0;
            }
            return saved;
        }
        #endregion

    }
}
