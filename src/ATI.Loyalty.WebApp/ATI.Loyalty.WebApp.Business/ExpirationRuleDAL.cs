using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Reflection;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Business;
using Ati.Buckets.Models.BO.Cache.ExpirationRules;

namespace BUSINESS
{
    public static class MyExtensions
    {
        public static IEnumerable<T> AsEnumerable<T>(this DataTable table) where T : new()
        {
            //check for table availability
            if (table == null)
                throw new NullReferenceException("DataTable");

            //grab property length
            int propertiesLength = typeof(T).GetProperties().Length;

            //if no properties stop
            if (propertiesLength == 0)
                throw new NullReferenceException("Properties");

            //create list to hold object T values
            var objList = new List<T>();

            //iterate thru rows of the datatable
            foreach (DataRow row in table.Rows)
            {
                //create a new instance of our object T
                var obj = new T();

                //grab properties of object T
                PropertyInfo[] objProperties = obj.GetType().GetProperties();

                //iterate thru and populate property values
                for (int i = 0; i < propertiesLength; i++)
                {
                    //grab current property
                    PropertyInfo property = objProperties[i];

                    //check datatable to see if datacolumn exists
                    if (table.Columns.Contains(property.Name))
                    {
                        //get row cell value
                        object objValue = row[property.Name];

                        //check for nullable property type and handle
                        var propertyType = property.PropertyType;
                        if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                            propertyType = propertyType.GetGenericArguments()[0];

                        //set property value
                        if (objValue != DBNull.Value)
                            objProperties[i].SetValue(obj, Convert.ChangeType(objValue, propertyType, System.Globalization.CultureInfo.CurrentCulture), null);
                    }
                }

                //add to obj list
                objList.Add(obj);
            }

            return objList;
        }
    }

    public class ExpirationRuleDAL
    {
        public List<Ati.Buckets.Models.BO.ExpirationRule> GetExpirationRuleList(long? balanceExpirationRuleId)
        {
            try
            {
                ExpirationRulesBucketManager objExpirationRulesBucketManager = new ExpirationRulesBucketManager();
                DataSet dsExpirationRules = new DataSet();
                dsExpirationRules = objExpirationRulesBucketManager.GetExpirationRules();
                List<Ati.Buckets.Models.BO.ExpirationRule> myList = (List<Ati.Buckets.Models.BO.ExpirationRule>)dsExpirationRules.Tables[0].AsEnumerable<Ati.Buckets.Models.BO.ExpirationRule>();
                if (balanceExpirationRuleId == null)
                    return myList;
                else
                    return myList.FindAll(x => x.BalanceExpirationRuleId == balanceExpirationRuleId);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExpirationRuleList", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }

        public List<BucketSeedingRange> GetSeedBuckeRanges(short balanceExpirationRuleID)
        {
            try
            {
                ExpirationRulesBucketManager objExpirationRulesBucketManager = new ExpirationRulesBucketManager();
                DataSet dsExpirationRules = new DataSet();
                List<BucketSeedingRange> bucketSeedingRange = objExpirationRulesBucketManager.GetSeedBuckeRanges(balanceExpirationRuleID);
                return bucketSeedingRange;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExpirationRuleList", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }

        public Ati.Buckets.Models.BO.ExpirationSchedule GetExpirationSchedule(long balanceExpirationRuleId)
        {
            try
            {
                ExpirationRulesBucketManager objExpirationRulesBucketManager = new ExpirationRulesBucketManager();
                DataSet dsExpirationRules = new DataSet();
                dsExpirationRules = objExpirationRulesBucketManager.GetExpirationSchedule(balanceExpirationRuleId);
                List<Ati.Buckets.Models.BO.ExpirationSchedule> expirationSchedule = (List<Ati.Buckets.Models.BO.ExpirationSchedule>)dsExpirationRules.Tables[0].AsEnumerable<Ati.Buckets.Models.BO.ExpirationSchedule>();
                return expirationSchedule != null && expirationSchedule.Any() ? expirationSchedule[0] : null;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExpirationRuleList", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }
        public List<ExpirationLookup> GetExpirationLookup()
        {
            try
            {
                ExpirationRulesDAL ObjExpiration = new ExpirationRulesDAL();
                DataSet ds = ObjExpiration.GetDateTypeInfo();
                List<ExpirationLookup> myList = (List<ExpirationLookup>)ds.Tables[0].AsEnumerable<ExpirationLookup>();
                return myList;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExpirationLookup", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }
        public List<ExpireMethodLookup> GetExpireMethodLookup()
        {
            try
            {
                ExpirationRulesBucketManager objExpirationRulesBucketManager = new ExpirationRulesBucketManager();
                DataSet ds = objExpirationRulesBucketManager.GetExpirationMethod();
                List<ExpireMethodLookup> myList = (List<ExpireMethodLookup>)ds.Tables[0].AsEnumerable<ExpireMethodLookup>();
                return myList;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExpireMethodLookup", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }
        public List<ExpirationRuleType> GetExpirationRuleType()
        {
            try
            {
                ExpirationRulesDAL ObjExpiration = new ExpirationRulesDAL();
                DataSet ds = ObjExpiration.ExpirationRuleTypes();
                List<ExpirationRuleType> myList = (List<ExpirationRuleType>)ds.Tables[0].AsEnumerable<ExpirationRuleType>();
                return myList;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExpirationLookup", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }
        public List<ExpirationScheduleType> GetExpirationScheduleTypes()
        {
            try
            {
                ExpirationRulesDAL ObjExpiration = new ExpirationRulesDAL();
                DataSet ds = ObjExpiration.ExpirationScheduleTypes();
                List<ExpirationScheduleType> myList = (List<ExpirationScheduleType>)ds.Tables[0].AsEnumerable<ExpirationScheduleType>();
                return myList;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExpirationLookup", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }
        public List<SeedingTypes> GetSeedingTypes()
        {
            try
            {
                ExpirationRulesDAL ObjExpiration = new ExpirationRulesDAL();
                DataSet ds = ObjExpiration.GetSeedingTypes();
                List<SeedingTypes> myList = (List<SeedingTypes>)ds.Tables[0].AsEnumerable<SeedingTypes>();
                return myList;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSeedingTypes", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }

        public int SaveExpirationRule(Ati.Buckets.Models.BO.ExpirationRule expirationRule,DataTable dtPlayers, int userId, long menuId, bool IsUpdate, DateTime ScheduleDate)
        {
            int result = 0;
           
            ExpirationRulesBucketManager objExpirationRulesBucketManager = new ExpirationRulesBucketManager(); 
            ExpirationRulesDAL ObjExpiration = new ExpirationRulesDAL();
            try
            {
                short balanceRuleExpirationId = objExpirationRulesBucketManager.InsertExpirationRule(expirationRule, userId, menuId, IsUpdate);
                if (balanceRuleExpirationId > 0)
                {
                    expirationRule.ExpirationSchedule.BalanceExpirationRuleId = balanceRuleExpirationId;
                    var scheduleTypes = GetExpirationScheduleTypes();

                    var currentScheduleType = scheduleTypes?
                            .FirstOrDefault(x => x.ScheduleTypeID == expirationRule.ExpirationSchedule.ScheduleTypeID);

                    // If the name is not "Fixed", then assign ScheduleDate
                    if (currentScheduleType != null &&
                        !string.Equals(currentScheduleType.ScheduleTypeName,
                                       Ati.Buckets.Models.Enums.ExpirationScheduleTypesEnum.Fixed.ToString(),
                                       StringComparison.OrdinalIgnoreCase))
                    {
                        expirationRule.ExpirationSchedule.ScheduleDate = ScheduleDate;
                    }
                    long balanceScheduleRuleId = objExpirationRulesBucketManager.InsertExpirationSchedule(expirationRule.ExpirationSchedule, userId, menuId, IsUpdate);

                    if (expirationRule.ExpirationBucketSeeding != null) 
                    {
                        expirationRule.ExpirationBucketSeeding.BalanceExpirationRuleID = balanceRuleExpirationId;
                        short resultId = objExpirationRulesBucketManager.InsertExpirationBucketSeeding(expirationRule.ExpirationBucketSeeding, userId, menuId
                            , expirationRule.ExpirationBucketSeeding.BucketSeedingID > 0);

                        if (expirationRule.ExpirationBucketSeeding.ConfigureExpirationRange.Count > 0)
                        {
                            resultId = objExpirationRulesBucketManager.InsertExpirationConfigRange(expirationRule.ExpirationBucketSeeding, userId, menuId, IsUpdate);
                        }
                        if (dtPlayers != null && dtPlayers.Rows.Count > 0)
                        {
                            int id = 0;
                            id = objExpirationRulesBucketManager.BucketSeedingDeletePlayers(balanceRuleExpirationId, dtPlayers);
                            id = ObjExpiration.BulkInsertPlayers(dtPlayers, balanceRuleExpirationId, userId);
                        }
                    }
                   

                }
                else if (balanceRuleExpirationId == -100)
                {
                    result = 1;
                }
                else
                {
                    result = 2;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SaveExpirationRule", "ExpirationRuleDAL", ex.Message);
                result = 3;
            }

            return result;
        }
        public List<ExpirationRuleTransactionTypeInfo> GetInitialExcludedExpirationRuleTransactionTypeInfoList()
        {
            try
            {
                ExpirationRulesAssosciateTransTypeManager _expirationRulesAssociatemgr = new ExpirationRulesAssosciateTransTypeManager();
                DataSet ds = _expirationRulesAssociatemgr.GetAllTransactionsWithoutExpRule(0);
                List<ExpirationRuleTransactionTypeInfo> myList = (List<ExpirationRuleTransactionTypeInfo>)ds.Tables[0].AsEnumerable<ExpirationRuleTransactionTypeInfo>();
                return myList;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetInitialExcludedExpirationRuleTransactionTypeInfoList", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }
        public List<ExpirationRuleTransactionTypeInfo> GetExpirationRuleTransactionTypeInfoList(long ID)
        {
            ExpirationRulesAssosciateTransTypeManager _expirationRulesAssociatemgr = new ExpirationRulesAssosciateTransTypeManager();
            try
            {
                DataSet ds = _expirationRulesAssociatemgr.GetAllTransactionsByExpRuleId(ID);
                List<ExpirationRuleTransactionTypeInfo> myList = (List<ExpirationRuleTransactionTypeInfo>)ds.Tables[0].AsEnumerable<ExpirationRuleTransactionTypeInfo>();
                return myList;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExpirationRuleTransactionTypeInfoList", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }

        public Ati.Buckets.Models.BO.ExpirationBucketSeeding GetBucketExpirationSeeding(long balanceExpirationRuleId)
        {
            try
            {
                ExpirationRulesBucketManager objExpirationRulesBucketManager = new ExpirationRulesBucketManager();
                DataSet dsExpirationRules = new DataSet();
                dsExpirationRules = objExpirationRulesBucketManager.GetBucketExpirationSeeding(balanceExpirationRuleId);
                List<Ati.Buckets.Models.BO.ExpirationBucketSeeding> expirationBucketSeeding = (List<Ati.Buckets.Models.BO.ExpirationBucketSeeding>)dsExpirationRules.Tables[0].AsEnumerable<Ati.Buckets.Models.BO.ExpirationBucketSeeding>();
                return expirationBucketSeeding != null && expirationBucketSeeding.Any() ? expirationBucketSeeding[0] : null;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketExpirationSeeding", "ExpirationRuleDAL", ex.Message);
            }
            return null;
        }        
    }

    public class ExpirationRule
    {
        //public long ExpirationRuleID { set; get; }
        //public string ExpirationRuleName { set; get; }
        //public bool Active { set; get; }
        public string Name { get { return this.ExpirationRuleName; } }
        public long ID { get { return this.ExpirationRuleID; } }
        public long ExpirationRuleID
        {
            get;
            set;
        }
        public string ExpirationRuleName
        {
            get;
            set;
        }
        public string ExpirationRuleDesc
        {
            get;
            set;
        }
        public long ExpireMethodID
        {
            get;
            set;
        }
        public bool Active
        {
            get;
            set;
        }
        public DateTime CreatedDate
        {
            get;
            set;
        }
        public string CreatedBy
        {
            get;
            set;
        }
        public DateTime UpdatedDate
        {
            get;
            set;
        }
        public string UpdatedBy
        {
            get;
            set;
        }
        public long BucketID
        {
            get;
            set;
        }
        public long BucketTypeID
        {
            get;
            set;
        }
        public long RangeTimePeriodID
        {
            get;
            set;
        }
        public int RangeTimePeriodValue
        {
            get;
            set;
        }
        public string RangeTimePeriodName
        {
            get;
            set;
        }
        public long FrequencyTimePeriodID
        {
            get;
            set;
        }
        public int FrequencyTimePeriodValue
        {
            get;
            set;
        }

        bool ScheduleB = false, ScheduleM = false, ScheduleE = false;
        public bool ScheduleBeginning
        {
            get { return ScheduleB; }
            set { ScheduleB = value; }
        }
        public bool ScheduleMiddle
        {
            get { return ScheduleM; }
            set { ScheduleM = value; }
        }
        public bool ScheduleEnd
        {
            get { return ScheduleE; }
            set { ScheduleE = value; }
        }
        public long ScheduleTimePeriodID
        {
            get;
            set;
        }
        public int ScheduleTimePeriodValue
        {
            get;
            set;
        }
        public string ScheduleTimePeriodName
        {
            get;
            set;
        }
        public int ScheduleStartTime
        {
            get;
            set;
        }

        bool SkipMon = false, SkipTue = false, SkipWed = false, SkipThu = false, SkipFri = false;
        bool SkipSat = false, SkipSun = false;

        public bool SkipMonday
        { get { return SkipMon; } set { SkipMon = value; } }

        public bool SkipTuesday
        { get { return SkipTue; } set { SkipTue = value; } }

        public bool SkipWednesday
        { get { return SkipWed; } set { SkipWed = value; } }

        public bool SkipThursday
        { get { return SkipThu; } set { SkipThu = value; } }

        public bool SkipFriday
        { get { return SkipFri; } set { SkipFri = value; } }

        public bool SkipSaturday
        { get { return SkipSat; } set { SkipSat = value; } }

        public bool SkipSunday
        { get { return SkipSun; } set { SkipSun = value; } }

        bool Inactivity = false;
        public bool PlayerInactivity
        { get { return Inactivity; } set { Inactivity = value; } }

        public long PlayerInactivityPeriodID
        {
            get;
            set;
        }
        public int PlayerInactivityPeriodValue
        {
            get;
            set;
        }
    }
    public class ExpirationLookup
    {
        public long DateTypeID { set; get; }
        public string DateTypeDesc { set; get; }
        public string Name { get { return this.DateTypeDesc; } }
        public long ID { get { return this.DateTypeID; } }
    }
    public class ExpireMethodLookup
    {
        public long ExpireMethodID { set; get; }
        public string ExpireMethod { set; get; }
        public string Name { get { return this.ExpireMethod; } }
        public long ID { get { return this.ExpireMethodID; } }
    }
    public class BucketLookup
    {
        public long BucketID { set; get; }
        public string BucketTypeDesc { set; get; }
        public string Name { get { return this.BucketTypeDesc; } }
        public long ID { get { return this.BucketID; } }
        public long BucketTypeID { set; get; }
    }

    [Serializable]
    public class ExpirationRuleType
    {
        public long ExpirationRuleTypeID { set; get; }
        public string ExpirationRuleTypeName { set; get; }
    }

    [Serializable]
    public class ExpirationScheduleType
    {
        public long ScheduleTypeID { set; get; }
        public string ScheduleTypeName { set; get; }
    }

    [Serializable]
    public class SeedingTypes
    {
        public byte BucketSeedingTypeID { set; get; }
        public string BucketSeedingType { set; get; }
    }
    [Serializable]
    public class BucketSeedingRange
    {
        public short BucketSeedingRuleID { set; get; }
        public short BalanceExpirationRuleID { set; get; }
        public long TierID { get; set; }
        public int MinValue { get; set; }
        public int MaxValue { get; set; }
        public string BucketSeedingCriteria { get; set; }
        public decimal CriteriaValue { get; set; }
        public int CarryOverValue { get; set; }
        public string TierName { get; set; }
        public string CriteriaName { get; set; }
        public short TempBucketSeedingRuleID { set; get; }
        public string MinMaxValue { get; set; }
        public string GrdCarryOverValue { get; set; }
        public string GrdCriteriaValue { get; set; }

    }

}
