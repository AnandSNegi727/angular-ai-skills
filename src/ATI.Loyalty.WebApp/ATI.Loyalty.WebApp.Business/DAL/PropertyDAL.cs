using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using System.Reflection;

namespace BUSINESS.DAL
{
    public class PropertyDAL: IPropertyDAL
    {
        /// <summary>
        /// Gets all property.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <returns></returns>
        public DataSet GetAllProperty(int ruleID)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_ListByRuleID_Get");
            if (ruleID != 0)
            {
                db.AddInParameter(dbCommand, "@RuleID", DbType.Int32, ruleID);
            }
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return dsProperty;

        }

        /// <summary>
        /// Gets the non property play property.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="strPropertyList">The string property list.</param>
        /// <param name="blGlobal">if set to <c>true</c> [bl global].</param>
        /// <returns></returns>
        public DataSet GetNonPropPlayProperty(long? playerID, string strPropertyList, bool blGlobal)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_NotPlayed_Properties_Universal_Player_ID_Get");
            if (playerID != null)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            }
            db.AddInParameter(dbCommand, "PropertyList", DbType.String, strPropertyList);
            db.AddInParameter(dbCommand, "Global", DbType.Boolean, blGlobal);
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
                if (dsProperty != null && dsProperty.Tables.Count > 0 && dsProperty.Tables[0] != null)
                {
                    DataView dvProperty = dsProperty.Tables[0].DefaultView;
                    dvProperty.Sort = "PropertyName ASC";
                    dsProperty = new DataSet();
                    dsProperty.Tables.Add(dvProperty.ToTable());
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return dsProperty;

        }

        /// <summary>
        /// Gets the property by rule identifier.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyByRuleID(int ruleID)
        {
            DataSet dsRightProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EarningRulePropertyXRef_Get");
            if (ruleID != 0)
            {
                db.AddInParameter(dbCommand, "@EarningRuleID", DbType.Int32, ruleID);
            }

            try
            {
                dsRightProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return dsRightProperty;

        }

        public List<Property> GetAllProperties(bool global)
        {
            List<Property> lstProperties = new List<Property>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Property_Get");
            db.AddInParameter(dbCommand, "@Global", DbType.Boolean, global);

            try
            {
                using (DataSet dsProperty = db.ExecuteDataSet(dbCommand))
                {
                    if (dsProperty != null && dsProperty.Tables != null && dsProperty.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsProperty.Tables[0].Rows)
                        {
                            lstProperties.Add(new Property()
                            {
                                PropertyID = row["PropertyID"] == DBNull.Value ? 0 : Convert.ToInt64(row["PropertyID"]),
                                PropertyName = row["PropertyName"] == DBNull.Value ? string.Empty : Convert.ToString(row["PropertyName"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return lstProperties;
        }

        /// <summary>
        /// Retrieves the list of player flag related properties
        /// </summary>
        /// <param name="playerId">Passed in player ID of which we need to retrive list of related properties</param>
        /// <param name="playerFlagTypeName">Passed in player flag type for which we need the list of properties</param>
        /// <returns>list of properties related to the passed in player</returns>

        public List<Property> GetAllPlayerRelatedProperties(long playerID, string playerFlagTypeName)
        {
            List<Property> lstProperties = new List<Property>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayerFlagProperties_sel");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            db.AddInParameter(dbCommand, "@FlagTypeName", DbType.String, playerFlagTypeName);
            try
            {
                using (DataSet dsProperty = db.ExecuteDataSet(dbCommand))
                {
                    if (dsProperty != null && dsProperty.Tables != null && dsProperty.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsProperty.Tables[0].Rows)
                        {
                            lstProperties.Add(new Property()
                            {
                                PropertyName = row["PropertyName"] == DBNull.Value ? string.Empty : Convert.ToString(row["PropertyName"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return lstProperties;
        }

        #region Property Image Methods
        /// <summary>
        /// Inserts the property image.
        /// </summary>
        /// <param name="objPropertyImage">The object property image.</param>
        /// <returns></returns>
        public long InsertPropertyImage(PropertyImage objPropertyImage)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_PropertyImage_Insert");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, objPropertyImage.PropertyId);
            db.AddInParameter(dbCommand, "@PropertyImage", DbType.Binary, objPropertyImage.PropImage);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objPropertyImage.CreatedBy);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objPropertyImage.UpdatedBy);
            try
            {
                var obj = db.ExecuteNonQuery(dbCommand);
                saved = (long)obj;
            }
            catch (Exception)
            {
                saved = 0;
            }
            return saved;
        }

        /// <summary>
        /// Gets the property image by property identifier.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        public PropertyImage GetPropertyImageByPropertyID(long propertyId)
        {
            PropertyImage objPropertyImage = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("UC_X_PropertyImage_GetByKey");

            db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        objPropertyImage = new PropertyImage()
                        {
                            PropertyImageId = reader.GetInt64(reader.GetOrdinal("PropertyImageId")),
                            PropertyId = DataParser.GetSafeLong(reader, "PropertyId", 0),
                            PropImage = DataParser.GetSafeBytes(reader, "PropertyImage", null),
                        };
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }
            return objPropertyImage;
        }


        /// <summary>
        /// Gets all list property.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllListProperty()
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_List_GetAll");
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllListProperty", "PropertyDAL", ex.Message);
            }

            return dsProperty;
        }
        #endregion
    }
}