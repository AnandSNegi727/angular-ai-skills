using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using Entity;
using System.Data;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using HA.HALo.WebApp.Entity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IEarningRulesTestDAL" />
    public partial class EarningRulesTestDAL: IEarningRulesTestDAL
    {
        #region GetAllProperty
        /// <summary>
        /// Gets all property.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllProperty()
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_Get");
            //db.AddInParameter(dbCommand, "@ConfigID", DbType.String);
            dsProperty = db.ExecuteDataSet(dbCommand);

            return dsProperty;

        }
        #endregion

        #region GetAllGameTypes

        /// <summary>
        /// Gets all game types.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllGameTypes()
        {
            DataSet dsGameTypes = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_GameType_Get");
            db.AddInParameter(dbCommand, "EarningRuleID", 0);
            dsGameTypes = db.ExecuteDataSet(dbCommand);

            return dsGameTypes;

        }

        #endregion

        #region GetAllRateTypes

        /// <summary>
        /// Gets all rate types.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllRateTypes()
        {
            DataSet dsRateTypes = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_RatingType_Get");
            db.AddInParameter(dbCommand, "EarningRuleID", 0);
            dsRateTypes = db.ExecuteDataSet(dbCommand);

            return dsRateTypes;

        }
        #endregion

        /// <summary>
        /// Inserts the earning rules.
        /// </summary>
        /// <param name="objEarningRuleInfo">The object earning rule information.</param>
        public void InsertEarningRules(EarningRuleInfo objEarningRuleInfo)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            int ret = 0;

            string strGametypeids = string.Empty;
            string strRatetypeids = string.Empty;
            string strPropertyids = string.Empty;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_EarningRule_InsAll");
            try
            {
                List<PopupManagerInfo> lstRateTypeInfo = objEarningRuleInfo.EarningRuleRateTypeInfo;
                List<EarningRulePropertyInfo> lstPropertyInfo = objEarningRuleInfo.EarningRulePropertyInfo;
                List<PopupManagerInfo> lstGameTypeInfo = objEarningRuleInfo.EarningRuleGameTypeInfo;

                if(objEarningRuleInfo.EarningRuleID!=0)
                    db.AddInParameter(dbCommand, "EarningRuleID", DbType.Int64, objEarningRuleInfo.EarningRuleID);
                db.AddInParameter(dbCommand, "EarningRuleName", DbType.String, objEarningRuleInfo.EarningRuleName);
                db.AddInParameter(dbCommand, "Active", DbType.Boolean, objEarningRuleInfo.Active);
                db.AddInParameter(dbCommand, "BucketID", DbType.Int64, objEarningRuleInfo.BucketID);
                db.AddInParameter(dbCommand, "CreatedBy", DbType.String, objEarningRuleInfo.CreatedBy);
                db.AddInParameter(dbCommand, "EarningRuleDesc", DbType.String, objEarningRuleInfo.EarningRuleDesc);
                db.AddInParameter(dbCommand, "EarningRuleStartDate", DbType.DateTime, objEarningRuleInfo.EarningRuleStartDate);
                db.AddInParameter(dbCommand, "EarningRuleEndDate", DbType.DateTime, objEarningRuleInfo.EarningRuleEndDate);
                db.AddInParameter(dbCommand, "EarningBasisID", DbType.Int64, objEarningRuleInfo.EarningBasisID);
                db.AddInParameter(dbCommand, "EarningBasisValue", DbType.Decimal, objEarningRuleInfo.EarningBasisValue);
                db.AddInParameter(dbCommand, "EarningRate", DbType.Decimal, objEarningRuleInfo.EarningRate);

                db.AddInParameter(dbCommand, "SortOrder", DbType.Int32, objEarningRuleInfo.SortOrder);
                db.AddInParameter(dbCommand, "Combinabale", DbType.Boolean, objEarningRuleInfo.Combinable);

                if (lstRateTypeInfo != null)
                {
                    for (int i = 0; i < objEarningRuleInfo.EarningRuleRateTypeInfo.Count; i++)
                    {
                        strRatetypeids = strRatetypeids + lstRateTypeInfo[i].Id + ',';
                    }
                }
                if (lstPropertyInfo != null)
                {
                    for (int i = 0; i < objEarningRuleInfo.EarningRulePropertyInfo.Count; i++)
                    {
                        strPropertyids = strPropertyids + lstPropertyInfo[i].PropertyID.ToString() + ',';
                    }
                }
                if (lstGameTypeInfo != null)
                {
                    for (int i = 0; i < objEarningRuleInfo.EarningRuleGameTypeInfo.Count; i++)
                    {
                        strGametypeids = strGametypeids + lstGameTypeInfo[i].Id.ToString() + ',';
                    }
                }

                if (!string.IsNullOrEmpty(strRatetypeids))
                    db.AddInParameter(dbCommand, "RatingTypeID", DbType.String, strRatetypeids.Remove(strRatetypeids.Length-1));
                if (!string.IsNullOrEmpty(strGametypeids))
                    db.AddInParameter(dbCommand, "GameTypeID", DbType.String, strGametypeids.Remove(strGametypeids.Length - 1));
                if (!string.IsNullOrEmpty(strPropertyids))
                    db.AddInParameter(dbCommand, "PropertyID", DbType.String, strPropertyids.Remove(strPropertyids.Length - 1));               

               
                ret = db.ExecuteNonQuery(dbCommand);


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
