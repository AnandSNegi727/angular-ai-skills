using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;

namespace ATI.Loyalty.WebApp.Business
{
    public class EarningRuleManager
    {
        private EarningRuleDAL Obj;

        public EarningRuleManager()
        {
            Obj = new EarningRuleDAL();
        }

        //public List<PopupManagerInfo> ReadEarningBasisInfo()
        //{
        //    List<PopupManagerInfo> lstEarningBasisInfo = new List<PopupManagerInfo>();
        //    IDataReader dataReader = Obj.GetEarningBasisInfo();
        //    if (dataReader != null)
        //    {
        //        while (dataReader.Read())
        //        {
        //            PopupManagerInfo objEarningBasisInfo = new PopupManagerInfo();
        //            objEarningBasisInfo.Id = DataParser.GetSafeLong(dataReader, "EarningBasisID ", 0);
        //            objEarningBasisInfo.Name = DataParser.GetSafeString(dataReader, "EarningBasisName", string.Empty);
        //            lstEarningBasisInfo.Add(objEarningBasisInfo);
        //        }
        //    }
        //    return lstEarningBasisInfo;
        //}

        //public List<PopupManagerInfo> ReadRatingTypeInfo(long ln_EarningRuleID)
        //{
        //    List<PopupManagerInfo> lstRatingTypeInfo = new List<PopupManagerInfo>();
        //    IDataReader dataReader = Obj.GetRatingTypeInfo(ln_EarningRuleID);
        //    if (dataReader != null)
        //    {
        //        while (dataReader.Read())
        //        {
        //            PopupManagerInfo objRatingTypeInfo = new PopupManagerInfo();
        //            objRatingTypeInfo.Id = DataParser.GetSafeLong(dataReader, "RatingTypeID ", 0);
        //            objRatingTypeInfo.Name = DataParser.GetSafeString(dataReader, "RatingTypeName", string.Empty);
        //            lstRatingTypeInfo.Add(objRatingTypeInfo);
        //        }
        //    }
        //    return lstRatingTypeInfo;
        //}

        //public List<PopupManagerInfo> ReadGameTypeInfo(long ln_EarningRuleID)
        //{
        //    List<PopupManagerInfo> lstGameTypeInfo = new List<PopupManagerInfo>();
        //    IDataReader dataReader = Obj.GetGameTypeInfo(ln_EarningRuleID);
        //    if (dataReader != null)
        //    {
        //        while (dataReader.Read())
        //        {
        //            PopupManagerInfo objGameTypeInfo = new PopupManagerInfo();
        //            objGameTypeInfo.Id = DataParser.GetSafeLong(dataReader, "GameTypeID ", 0);
        //            objGameTypeInfo.Name = DataParser.GetSafeString(dataReader, "GameTypeName", string.Empty);
        //            lstGameTypeInfo.Add(objGameTypeInfo);
        //        }
        //    }
        //    return lstGameTypeInfo;
        //}

        //public List<EarningRulePropertyInfo> ReadEarnRuleProperty()
        //{
        //    List<EarningRulePropertyInfo> lstEarningRuleInfo = new List<EarningRulePropertyInfo>();
        //    IDataReader dataReader = EarningRuleDAL.GetEarningRuleByID();
        //    if (dataReader != null)
        //    {
        //        while (dataReader.Read())
        //        {
        //            EarningRulePropertyInfo objEarningRulePropertyInfo = new EarningRulePropertyInfo();
        //            objEarningRulePropertyInfo.PropertyID = DataParser.GetSafeLong(dataReader, "GameTypeID ", 0);
        //            objEarningRulePropertyInfo.PropertyName = DataParser.GetSafeString(dataReader, "GameTypeName", string.Empty);
        //           // lstEarningRuleInfo.Add(objEarningRulePropertyInfo);
        //            lstEarningRuleInfo.Add(objEarningRulePropertyInfo);
        //        }
        //    }
        //    return lstEarningRuleInfo;
        //}

        
    }
}
